using System.Globalization;
using System.Text.Json;
using Flare.Css.Classes;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// The scroll-driven virtual window must follow the scroll position when rows have different heights.
/// Wrapped labels make rows 28-90px tall, so the former window-average geometry re-sized the whole
/// scroll extent on every window shift. Real wheel events check that the first visible row and the
/// scroll position advance monotonically while the scroll height stays put after the first measurement.
/// </summary>
public sealed class DataGridVirtualWindowBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private const int WheelDelta = 120;
    private const int TotalRows = 1000;

    private sealed record WindowState(
        double ScrollTop,
        double ScrollHeight,
        double ClientHeight,
        int FirstVisible,
        int WindowStart,
        int WindowEnd,
        int RowCount,
        int Overscan,
        bool Contiguous,
        bool Covers,
        string FirstVisibleText,
        string LastRowText,
        double[] Heights);

    private const string StateScript = """
        (classes) => {
            const wrapper = document.querySelector('#variable-grid .' + classes[0]);
            if (!wrapper) return '';
            const body = wrapper.querySelector('table > tbody');
            const before = body.querySelector('tr[data-flare-virtual-spacer="before"]');
            const rows = [...body.querySelectorAll(':scope > tr.' + classes[1])];
            const wRect = wrapper.getBoundingClientRect();
            const start = Number(before.dataset.flareWindowStart || '0');
            const overscan = Number(before.dataset.flareWindowOverscan || '0');
            let firstVisible = -1;
            let contiguous = true;
            const heights = [];
            for (let i = 0; i < rows.length; i++) {
                const rect = rows[i].getBoundingClientRect();
                heights.push(Math.round(rect.height * 100) / 100);
                const index = start + i;
                if (rect.height > 0 && firstVisible < 0 && rect.bottom > wRect.top + 0.5) firstVisible = index;
                const aria = Number(rows[i].getAttribute('aria-rowindex') || '0');
                if (aria !== index + 2) contiguous = false;
            }
            const first = rows.length ? rows[0].getBoundingClientRect() : null;
            const last = rows.length ? rows[rows.length - 1].getBoundingClientRect() : null;
            const head = wrapper.querySelector('thead');
            const topBound = Math.max(wRect.top, head ? head.getBoundingClientRect().bottom : wRect.top);
            const covers = !!first && !!last
                && first.top <= topBound + 1 && last.bottom >= wRect.bottom - 1;
            const cellText = row => row ? (row.querySelector('td')?.textContent || '').trim() : '';
            const atTop = firstVisible >= start ? firstVisible - start : -1;
            return JSON.stringify({
                scrollTop: wrapper.scrollTop,
                scrollHeight: wrapper.scrollHeight,
                clientHeight: wrapper.clientHeight,
                firstVisible,
                start,
                end: start + rows.length,
                count: rows.length,
                overscan,
                contiguous,
                covers,
                firstText: cellText(rows[atTop]),
                lastText: cellText(rows[rows.length - 1]),
                heights,
            });
        }
        """;

    private const string SettleScript = """
        (classes) => {
            const wrapper = document.querySelector('#variable-grid .' + classes[0]);
            if (!wrapper) return false;
            const body = wrapper.querySelector('table > tbody');
            if (!body) return false;
            const before = body.querySelector('tr[data-flare-virtual-spacer="before"]');
            if (!before) return false;
            const rows = body.querySelectorAll(':scope > tr.' + classes[1]);
            if (rows.length === 0) return false;
            const wRect = wrapper.getBoundingClientRect();
            const first = rows[0].getBoundingClientRect();
            const last = rows[rows.length - 1].getBoundingClientRect();
            const head = wrapper.querySelector('thead');
            const topBound = Math.max(wRect.top, head ? head.getBoundingClientRect().bottom : wRect.top);
            const covers = first.top <= topBound + 1 && last.bottom >= wRect.bottom - 1;
            const snapshot = [
                wrapper.scrollTop, wrapper.scrollHeight, rows.length,
                before.dataset.flareWindowStart, before.dataset.flareWindowRevision,
            ].join('|');
            if (window.__vwSnapshot !== snapshot || !covers) {
                window.__vwSnapshot = snapshot;
                window.__vwStable = 0;
                return false;
            }
            window.__vwStable = (window.__vwStable || 0) + 1;
            return window.__vwStable >= 4;
        }
        """;

    private static string[] Classes => [DataGrid.Wrapper, DataGrid.Row];

    private static Task ResetSettleAsync(IPage page) =>
        page.EvaluateAsync("() => { window.__vwSnapshot = ''; window.__vwStable = 0; }");

    private static async Task WaitSettledAsync(IPage page)
    {
        await page.WaitForFunctionAsync(SettleScript, Classes, new() { Timeout = 15_000 });
    }

    private static async Task WheelAsync(IPage page, int deltaY, double previousTop)
    {
        await ResetSettleAsync(page);
        await page.Mouse.WheelAsync(0, deltaY);
        var comparison = deltaY > 0 ? ">" : "<";
        var top = previousTop.ToString("R", CultureInfo.InvariantCulture);
        await page.WaitForFunctionAsync(
            $"(classes) => {{ const w = document.querySelector('#variable-grid .' + classes[0]); return !!w && w.scrollTop {comparison} {top}; }}",
            Classes, new() { Timeout = 5_000 });
        await WaitSettledAsync(page);
    }

    private static async Task<WindowState> ReadStateAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(StateScript, Classes);
        Assert.NotEmpty(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new WindowState(
            root.GetProperty("scrollTop").GetDouble(),
            root.GetProperty("scrollHeight").GetDouble(),
            root.GetProperty("clientHeight").GetDouble(),
            root.GetProperty("firstVisible").GetInt32(),
            root.GetProperty("start").GetInt32(),
            root.GetProperty("end").GetInt32(),
            root.GetProperty("count").GetInt32(),
            root.GetProperty("overscan").GetInt32(),
            root.GetProperty("contiguous").GetBoolean(),
            root.GetProperty("covers").GetBoolean(),
            root.GetProperty("firstText").GetString() ?? "",
            root.GetProperty("lastText").GetString() ?? "",
            root.GetProperty("heights").EnumerateArray().Select(h => h.GetDouble()).ToArray());
    }

    private static void AssertWindowSane(WindowState state, string context)
    {
        var detail = $"{context}: scrollTop={state.ScrollTop}, scrollHeight={state.ScrollHeight}, "
            + $"firstVisible={state.FirstVisible}, window=[{state.WindowStart}, {state.WindowEnd}), "
            + $"overscan={state.Overscan}, rows={state.RowCount}, text='{state.FirstVisibleText}', "
            + $"heights=[{string.Join(",", state.Heights.Take(8))}]";
        Assert.True(state.Contiguous, $"{detail}; rendered row indexes are not contiguous.");
        Assert.True(state.Covers, $"{detail}; the rendered window does not cover the viewport.");
        Assert.True(state.RowCount is >= 1 and <= 40, $"{detail}; row count out of bounds.");
        Assert.True(state.FirstVisible >= state.WindowStart && state.FirstVisible < state.WindowEnd,
            $"{detail}; first visible row is outside the window.");
        Assert.True(state.FirstVisible - state.WindowStart <= Math.Min(state.FirstVisible, state.Overscan) + 1,
            $"{detail}; the window start is too far from the first visible row.");
        Assert.True(state.WindowEnd - state.FirstVisible is >= 1 and <= 26, $"{detail}; the window end is out of range.");
        Assert.StartsWith($"Row {state.FirstVisible + 1:0000}", state.FirstVisibleText, StringComparison.Ordinal);
    }

    private static void AssertStep(WindowState previous, WindowState current, int step, bool forward)
    {
        AssertWindowSane(current, $"step {step}");
        if (forward)
        {
            Assert.True(current.ScrollTop > previous.ScrollTop,
                $"Step {step}: scrollTop did not advance ({previous.ScrollTop} -> {current.ScrollTop}).");
            Assert.True(current.FirstVisible > previous.FirstVisible,
                $"Step {step}: the first visible row did not advance ({previous.FirstVisible} -> {current.FirstVisible}).");
            Assert.InRange(current.FirstVisible - previous.FirstVisible, 1, 6);
            Assert.True(current.WindowStart >= previous.WindowStart,
                $"Step {step}: the window start went back ({previous.WindowStart} -> {current.WindowStart}).");
        }
        else
        {
            Assert.True(current.ScrollTop < previous.ScrollTop,
                $"Step {step}: scrollTop did not move back ({previous.ScrollTop} -> {current.ScrollTop}).");
            Assert.True(current.FirstVisible <= previous.FirstVisible,
                $"Step {step}: the first visible row moved forward ({previous.FirstVisible} -> {current.FirstVisible}).");
            Assert.InRange(previous.FirstVisible - current.FirstVisible, 1, 6);
            Assert.True(current.WindowStart <= previous.WindowStart,
                $"Step {step}: the window start moved forward ({previous.WindowStart} -> {current.WindowStart}).");
        }
    }

    [Fact]
    public async Task WheelScroll_KeepsVariableHeightRowsAndTheScrollHeightStable()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-virtual-window");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.WaitForSelectorAsync($"#variable-grid tbody tr.{DataGrid.Row}");
        await WaitSettledAsync(page);

        var initial = await ReadStateAsync(page);
        var heights = initial.Heights.Distinct().Count();
        Assert.True(heights >= 3, $"Expected wrapped rows of at least 3 heights, saw {heights}.");
        var maxRowHeight = initial.Heights.Max();
        Assert.True(maxRowHeight < WheelDelta, $"A row is {maxRowHeight}px tall, so one wheel step may not cross a row boundary.");
        var initialScrollHeight = initial.ScrollHeight;

        await page.Locator("#variable-grid tbody td").First.HoverAsync();

        // Forward: every wheel step advances the position and the first visible row monotonically.
        var previous = initial;
        for (var step = 1; step <= 14; step++)
        {
            await WheelAsync(page, WheelDelta, previous.ScrollTop);
            var current = await ReadStateAsync(page);
            AssertStep(previous, current, step, forward: true);
            maxRowHeight = Math.Max(maxRowHeight, current.Heights.Max());
            Assert.True(Math.Abs(current.ScrollHeight - initialScrollHeight) <= initialScrollHeight * 0.01,
                $"Step {step}: scrollHeight jumped from {initialScrollHeight} to {current.ScrollHeight}.");
            Assert.True(Math.Abs(current.ScrollHeight - previous.ScrollHeight) <= maxRowHeight + 4,
                $"Step {step}: scrollHeight changed by {current.ScrollHeight - previous.ScrollHeight}px in one wheel event.");
            previous = current;
        }

        // The bottom of the set stays reachable and shows the last row.
        await ResetSettleAsync(page);
        await page.EvaluateAsync("(classes) => { const w = document.querySelector('#variable-grid .' + classes[0]); w.scrollTop = w.scrollHeight; }", Classes);
        await WaitSettledAsync(page);
        var bottom = await ReadStateAsync(page);
        AssertWindowSane(bottom, "bottom");
        Assert.Equal(TotalRows, bottom.WindowEnd);
        Assert.Contains($"Row {TotalRows:0000}", bottom.LastRowText, StringComparison.Ordinal);

        // A jump into unmeasured rows, then scrolling up: the anchor keeps the rows steady and the
        // first visible row moves monotonically back.
        await ResetSettleAsync(page);
        await page.EvaluateAsync("(classes) => { const w = document.querySelector('#variable-grid .' + classes[0]); w.scrollTop = w.scrollHeight * 0.5; }", Classes);
        await WaitSettledAsync(page);
        previous = await ReadStateAsync(page);
        AssertWindowSane(previous, "jump");
        for (var step = 1; step <= 8; step++)
        {
            await WheelAsync(page, -WheelDelta, previous.ScrollTop);
            var current = await ReadStateAsync(page);
            AssertStep(previous, current, step, forward: false);
            maxRowHeight = Math.Max(maxRowHeight, current.Heights.Max());
            Assert.True(Math.Abs(current.ScrollHeight - initialScrollHeight) <= initialScrollHeight * 0.01,
                $"Up step {step}: scrollHeight jumped from {initialScrollHeight} to {current.ScrollHeight}.");
            previous = current;
        }

        // Back at the top the first row is rendered and the window starts at zero.
        await ResetSettleAsync(page);
        await page.EvaluateAsync("(classes) => { const w = document.querySelector('#variable-grid .' + classes[0]); w.scrollTop = 0; }", Classes);
        await WaitSettledAsync(page);
        var top = await ReadStateAsync(page);
        AssertWindowSane(top, "top");
        Assert.Equal(0, top.FirstVisible);
        Assert.Equal(0, top.WindowStart);
        Assert.StartsWith("Row 0001", top.FirstVisibleText, StringComparison.Ordinal);
    }
}
