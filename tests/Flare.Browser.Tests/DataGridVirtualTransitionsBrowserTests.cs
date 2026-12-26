using System.Text.Json;
using Flare.Css.Classes;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// Empty sets and live transitions for the scroll-driven virtual window. A grid with zero rows must
/// stay still (no blink loop, zero-height spacers, no rows); emptying, refilling and growing a
/// variable-height grid from buttons must keep the viewport covered after each transition.
/// </summary>
public sealed class DataGridVirtualTransitionsBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record GridProbe(int Rows, string Total, string BeforeStyle, string AfterStyle, bool Covers, bool Contiguous, int WindowStart, int WindowEnd, int DistinctHeights);

    private const string ProbeScript = """
        (args) => {
            const [selector, wrapperClass, rowClass] = args;
            const grid = document.querySelector(selector);
            if (!grid) return '';
            const wrapper = grid.querySelector('.' + wrapperClass);
            const body = wrapper ? wrapper.querySelector('table > tbody') : null;
            const before = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]') : null;
            const after = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="after"]') : null;
            const rows = body ? [...body.querySelectorAll(':scope > tr.' + rowClass)] : [];
            let covers = false;
            let contiguous = true;
            let start = -1;
            const heights = new Set();
            if (wrapper && before && rows.length > 0) {
                start = Number(before.dataset.flareWindowStart || '0');
                const rect = wrapper.getBoundingClientRect();
                const head = wrapper.querySelector('thead');
                const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
                const first = rows[0].getBoundingClientRect();
                const last = rows[rows.length - 1].getBoundingClientRect();
                covers = first.top <= topBound + 1 && last.bottom >= rect.bottom - 1;
                for (let i = 0; i < rows.length; i++) {
                    const aria = Number(rows[i].getAttribute('aria-rowindex') || '0');
                    if (aria !== start + i + 2) contiguous = false;
                    heights.add(Math.round(rows[i].getBoundingClientRect().height));
                }
            }
            return JSON.stringify({
                rows: rows.length,
                total: before ? (before.dataset.flareWindowTotal || '') : '',
                beforeStyle: before ? (before.getAttribute('style') || '') : '',
                afterStyle: after ? (after.getAttribute('style') || '') : '',
                covers,
                contiguous,
                start,
                end: rows.length > 0 ? start + rows.length : 0,
                heights: heights.size,
            });
        }
        """;

    private const string SettleScript = """
        (args) => {
            const [selector, wrapperClass, rowClass] = args;
            const grid = document.querySelector(selector);
            if (!grid) return false;
            const wrapper = grid.querySelector('.' + wrapperClass);
            if (!wrapper) return false;
            const body = wrapper.querySelector('table > tbody');
            if (!body) return false;
            const before = body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]');
            if (!before) return false;
            const rows = body.querySelectorAll(':scope > tr.' + rowClass);
            if (rows.length === 0) return false;
            const rect = wrapper.getBoundingClientRect();
            const head = wrapper.querySelector('thead');
            const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
            const first = rows[0].getBoundingClientRect();
            const last = rows[rows.length - 1].getBoundingClientRect();
            const covers = first.top <= topBound + 1 && last.bottom >= rect.bottom - 1;
            const snapshot = [
                wrapper.scrollTop, wrapper.scrollHeight, rows.length,
                before.dataset.flareWindowStart, before.dataset.flareWindowRevision,
                before.dataset.flareWindowTotal,
            ].join('|');
            if (window.__transitionSnapshot !== snapshot || !covers) {
                window.__transitionSnapshot = snapshot;
                window.__transitionStable = 0;
                return false;
            }
            window.__transitionStable = (window.__transitionStable || 0) + 1;
            return window.__transitionStable >= 4;
        }
        """;

    private const string IdleMutationScript = """
        (args) => new Promise(resolve => {
            const [selector, ms] = args;
            const grid = document.querySelector(selector);
            if (!grid) { resolve(-1); return; }
            const body = grid.querySelector('table > tbody');
            if (!body) { resolve(-1); return; }
            let count = 0;
            const observer = new MutationObserver(records => { count += records.length; });
            observer.observe(body, { childList: true, subtree: true, attributes: true, characterData: true });
            setTimeout(() => { observer.disconnect(); resolve(count); }, ms);
        })
        """;

    private static string[] Args(string selector) => [selector, DataGrid.Wrapper, DataGrid.Row];

    private static Task ResetSettleAsync(IPage page) =>
        page.EvaluateAsync("() => { window.__transitionSnapshot = ''; window.__transitionStable = 0; }");

    private static Task WaitSettledAsync(IPage page, string selector) =>
        page.WaitForFunctionAsync(SettleScript, Args(selector), new() { Timeout = 20_000 });

    private static Task WaitTotalAsync(IPage page, string selector, string total) =>
        page.WaitForFunctionAsync(
            "(args) => { const [selector, total] = args; const grid = document.querySelector(selector); if (!grid) return false;"
            + " const before = grid.querySelector('tr[data-flare-virtual-spacer=\"before\"]');"
            + " return !!before && before.dataset.flareWindowTotal === total; }",
            new object[] { selector, total }, new() { Timeout = 20_000 });

    private static async Task<GridProbe> ProbeAsync(IPage page, string selector)
    {
        var json = await page.EvaluateAsync<string>(ProbeScript, Args(selector));
        Assert.NotEmpty(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new GridProbe(
            root.GetProperty("rows").GetInt32(),
            root.GetProperty("total").GetString() ?? "",
            root.GetProperty("beforeStyle").GetString() ?? "",
            root.GetProperty("afterStyle").GetString() ?? "",
            root.GetProperty("covers").GetBoolean(),
            root.GetProperty("contiguous").GetBoolean(),
            root.GetProperty("start").GetInt32(),
            root.GetProperty("end").GetInt32(),
            root.GetProperty("heights").GetInt32());
    }

    private static Task<int> CountIdleMutationsAsync(IPage page, string selector, int milliseconds) =>
        page.EvaluateAsync<int>(IdleMutationScript, new object[] { selector, milliseconds });

    [Fact]
    public async Task EmptySetAndTransitions_StayStillAndCoveredWithoutFlicker()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1200, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-virtual-transitions");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.WaitForFunctionAsync("() => !!document.getElementById('flare-theme-static')");
        await page.WaitForSelectorAsync("#empty-grid tbody tr[data-flare-virtual-spacer='before']",
            new() { State = WaitForSelectorState.Attached });

        // Static empty grid: no rows, zero-height spacers, and no idle DOM churn (the blink defect).
        var empty = await ProbeAsync(page, "#empty-grid");
        Assert.Equal(0, empty.Rows);
        Assert.Equal("0", empty.Total);
        Assert.Contains("height:0px", empty.BeforeStyle, StringComparison.Ordinal);
        Assert.Contains("height:0px", empty.AfterStyle, StringComparison.Ordinal);
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#empty-grid", 600));

        // The toggle grid starts filled and covered; emptying it from the button leaves a still grid.
        await page.WaitForSelectorAsync($"#toggle-grid tbody tr.{DataGrid.Row}");
        await WaitSettledAsync(page, "#toggle-grid");
        await page.ClickAsync("#toggle-empty");
        await WaitTotalAsync(page, "#toggle-grid", "0");
        var emptied = await ProbeAsync(page, "#toggle-grid");
        Assert.Equal(0, emptied.Rows);
        Assert.Contains("height:0px", emptied.BeforeStyle, StringComparison.Ordinal);
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#toggle-grid", 600));

        // Refill: variable-height rows come back, the window settles covered and contiguous.
        await page.ClickAsync("#toggle-fill");
        await WaitTotalAsync(page, "#toggle-grid", "1000");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#toggle-grid");
        var filled = await ProbeAsync(page, "#toggle-grid");
        Assert.True(filled.Covers, "The refilled grid does not cover the viewport.");
        Assert.True(filled.Contiguous, "The refilled grid has non-contiguous row indexes.");
        Assert.True(filled.Rows is >= 1 and <= 90, $"Row count out of bounds after refill: {filled.Rows}.");
        Assert.True(filled.DistinctHeights >= 3, $"Expected wrapped rows of at least 3 heights, saw {filled.DistinctHeights}.");
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#toggle-grid", 500));

        // Grow the set live while scrolled: appended rows increase the total and coverage survives.
        await page.EvaluateAsync(
            "(args) => { const [selector, wrapperClass] = args; const w = document.querySelector(selector + ' .' + wrapperClass); w.scrollTop = w.scrollHeight * 0.4; }",
            new object[] { "#toggle-grid", DataGrid.Wrapper });
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#toggle-grid");
        await page.ClickAsync("#toggle-append");
        await WaitTotalAsync(page, "#toggle-grid", "1040");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#toggle-grid");
        var appended = await ProbeAsync(page, "#toggle-grid");
        Assert.True(appended.Covers, "The grid does not cover the viewport after appending rows.");
        Assert.True(appended.Contiguous, "The grid has non-contiguous row indexes after appending rows.");
        Assert.True(appended.WindowEnd <= 1040, $"The window end {appended.WindowEnd} is beyond the grown set.");

        // Emptying while scrolled and refilling again stays covered, with no idle churn while empty.
        await page.ClickAsync("#toggle-empty");
        await WaitTotalAsync(page, "#toggle-grid", "0");
        Assert.Equal(0, (await ProbeAsync(page, "#toggle-grid")).Rows);
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#toggle-grid", 600));
        await page.ClickAsync("#toggle-fill");
        await WaitTotalAsync(page, "#toggle-grid", "1000");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#toggle-grid");
        Assert.True((await ProbeAsync(page, "#toggle-grid")).Covers, "The grid does not cover the viewport after the second refill.");

        Assert.Empty(errors);
    }
}
