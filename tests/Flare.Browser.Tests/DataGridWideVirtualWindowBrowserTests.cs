using System.Globalization;
using System.Text.Json;
using Flare.Css.Classes;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// The wide-grid scenario of STORY-85: 74 columns over 5000 dense rows on Blazor Server. The window
/// must keep the viewport covered during a fast fling, hold its guard band of rows above and below,
/// move in overscan blocks instead of on every row boundary, and keep scrollHeight stable.
/// </summary>
public sealed class DataGridWideVirtualWindowBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private const string Selector = "#wide-grid";

    private sealed record WideState(
        double ScrollTop,
        double ScrollHeight,
        int FirstVisible,
        int WindowStart,
        int WindowEnd,
        int RowCount,
        int Overscan,
        int VisibleCount,
        bool Contiguous,
        bool Covers,
        string FirstText);

    private const string StateScript = """
        (classes) => {
            const wrapper = document.querySelector('#wide-grid .' + classes[0]);
            if (!wrapper) return '';
            const body = wrapper.querySelector('table > tbody');
            const before = body.querySelector('tr[data-flare-virtual-spacer="before"]');
            const rows = [...body.querySelectorAll(':scope > tr.' + classes[1])];
            const rect = wrapper.getBoundingClientRect();
            const head = wrapper.querySelector('thead');
            const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
            const start = Number(before.dataset.flareWindowStart || '0');
            let firstVisible = -1;
            let visibleCount = 0;
            let contiguous = true;
            for (let i = 0; i < rows.length; i++) {
                const r = rows[i].getBoundingClientRect();
                const index = start + i;
                if (r.height > 0 && firstVisible < 0 && r.bottom > rect.top + 0.5) firstVisible = index;
                if (r.height > 0 && r.bottom > topBound + 0.5 && r.top < rect.bottom - 0.5) visibleCount++;
                const aria = Number(rows[i].getAttribute('aria-rowindex') || '0');
                if (aria !== index + 2) contiguous = false;
            }
            const first = rows.length ? rows[0].getBoundingClientRect() : null;
            const last = rows.length ? rows[rows.length - 1].getBoundingClientRect() : null;
            const covers = !!first && !!last && first.top <= topBound + 1 && last.bottom >= rect.bottom - 1;
            const cellText = r => r ? (r.querySelector('td')?.textContent || '').trim() : '';
            return JSON.stringify({
                scrollTop: wrapper.scrollTop,
                scrollHeight: wrapper.scrollHeight,
                firstVisible,
                start,
                end: start + rows.length,
                count: rows.length,
                overscan: Number(before.dataset.flareWindowOverscan || '0'),
                visibleCount,
                contiguous,
                covers,
                firstText: cellText(rows[firstVisible >= start ? firstVisible - start : -1]),
            });
        }
        """;

    private const string SettleScript = """
        (classes) => {
            const wrapper = document.querySelector('#wide-grid .' + classes[0]);
            if (!wrapper) return false;
            const body = wrapper.querySelector('table > tbody');
            if (!body) return false;
            const before = body.querySelector('tr[data-flare-virtual-spacer="before"]');
            if (!before) return false;
            const rows = body.querySelectorAll(':scope > tr.' + classes[1]);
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
            ].join('|');
            if (window.__wideSnapshot !== snapshot || !covers) {
                window.__wideSnapshot = snapshot;
                window.__wideStable = 0;
                return false;
            }
            window.__wideStable = (window.__wideStable || 0) + 1;
            return window.__wideStable >= 4;
        }
        """;

    private static string[] Classes => [DataGrid.Wrapper, DataGrid.Row];

    private static Task ResetSettleAsync(IPage page) =>
        page.EvaluateAsync("() => { window.__wideSnapshot = ''; window.__wideStable = 0; }");

    private static Task WaitSettledAsync(IPage page) =>
        page.WaitForFunctionAsync(SettleScript, Classes, new() { Timeout = 20_000 });

    private static async Task<WideState> ReadStateAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>(StateScript, Classes);
        Assert.NotEmpty(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new WideState(
            root.GetProperty("scrollTop").GetDouble(),
            root.GetProperty("scrollHeight").GetDouble(),
            root.GetProperty("firstVisible").GetInt32(),
            root.GetProperty("start").GetInt32(),
            root.GetProperty("end").GetInt32(),
            root.GetProperty("count").GetInt32(),
            root.GetProperty("overscan").GetInt32(),
            root.GetProperty("visibleCount").GetInt32(),
            root.GetProperty("contiguous").GetBoolean(),
            root.GetProperty("covers").GetBoolean(),
            root.GetProperty("firstText").GetString() ?? "");
    }

    [Fact]
    public async Task WideGrid_FlingKeepsCoverageAndStableScrollHeight_AndShiftsInBlocks()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1400, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-wide-virtual");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.WaitForFunctionAsync("() => !!document.getElementById('flare-theme-static')");
        await BrowserFonts.WaitAsync(page.Locator(Selector));
        await page.WaitForSelectorAsync($"#wide-grid tbody tr.{DataGrid.Row}");
        await WaitSettledAsync(page);

        var initial = await ReadStateAsync(page);
        Assert.Equal(8, initial.Overscan);
        Assert.True(await page.Locator("#wide-grid thead th").CountAsync() >= 74, "Expected at least 74 columns.");
        Assert.True(initial.Covers, "The first window does not cover the viewport.");
        Assert.True(initial.RowCount is >= 1 and <= 200, $"Initial row count out of bounds: {initial.RowCount}.");
        Assert.Equal(0, initial.WindowStart);

        // A fling of 60 frames x 120px: every frame must stay covered and scrollHeight must stay put
        // (uniform rows). The window moves in overscan blocks instead of on every row boundary.
        var fling = await VirtualWindowProbe.FlingAsync(page, Selector, DataGrid.Wrapper, DataGrid.Row, 60, 120);
        Assert.True(fling.Frames == 60, $"Fling ran {fling.Frames} frames.");
        Assert.True(fling.Uncovered == 0, $"The fling left {fling.Uncovered}/{fling.Frames} frames uncovered.");
        Assert.True(fling.WindowShifts <= 24,
            $"The window shifted {fling.WindowShifts} times in {fling.Frames} frames; scrollHeight initial={initial.ScrollHeight}, min={fling.MinScrollHeight}, max={fling.MaxScrollHeight}.");
        Assert.True(fling.MaxScrollHeight - fling.MinScrollHeight <= 2.5,
            $"scrollHeight moved by {fling.MaxScrollHeight - fling.MinScrollHeight}px during the fling (initial={initial.ScrollHeight}, min={fling.MinScrollHeight}, max={fling.MaxScrollHeight}, shifts={fling.WindowShifts}). Notes: {string.Join(" | ", fling.Notes)}");

        await WaitSettledAsync(page);
        var after = await ReadStateAsync(page);
        Assert.True(after.Covers, "The window does not cover the viewport after the fling.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the fling.");
        Assert.True(after.RowCount is >= 1 and <= 200, $"Row count out of bounds after the fling: {after.RowCount}.");
        Assert.True(after.FirstVisible > initial.FirstVisible, "The fling did not advance the visible rows.");
        Assert.StartsWith($"Row {after.FirstVisible + 1:0000}", after.FirstText, StringComparison.Ordinal);

        // Scrolling back up with real wheel events stays covered and keeps the first row moving back.
        await page.Locator("#wide-grid tbody td").First.HoverAsync();
        var previous = after;
        for (var step = 1; step <= 8; step++)
        {
            await ResetSettleAsync(page);
            await page.Mouse.WheelAsync(0, -120);
            var top = previous.ScrollTop.ToString("R", CultureInfo.InvariantCulture);
            await page.WaitForFunctionAsync(
                $"(classes) => {{ const w = document.querySelector('#wide-grid .' + classes[0]); return !!w && w.scrollTop < {top}; }}",
                Classes, new() { Timeout = 5_000 });
            await WaitSettledAsync(page);
            var current = await ReadStateAsync(page);
            Assert.True(current.Covers, $"Wheel step {step}: the window does not cover the viewport.");
            Assert.True(current.Contiguous, $"Wheel step {step}: rendered row indexes are not contiguous.");
            Assert.True(current.FirstVisible <= previous.FirstVisible,
                $"Wheel step {step}: the first visible row moved forward ({previous.FirstVisible} -> {current.FirstVisible}).");
            Assert.True(Math.Abs(current.ScrollHeight - initial.ScrollHeight) <= 2.5,
                $"Wheel step {step}: scrollHeight changed from {initial.ScrollHeight} to {current.ScrollHeight}.");
            previous = current;
        }

        Assert.Empty(errors);
    }

    [Fact]
    public async Task WideGrid_LargeOverscan_KeepsTheWindowCappedAndTheFlingCovered()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1400, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-wide-virtual?overscan=50");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.WaitForFunctionAsync("() => !!document.getElementById('flare-theme-static')");
        await BrowserFonts.WaitAsync(page.Locator(Selector));
        await page.WaitForSelectorAsync($"#wide-grid tbody tr.{DataGrid.Row}");
        await WaitSettledAsync(page);

        var initial = await ReadStateAsync(page);
        Assert.Equal(50, initial.Overscan);
        Assert.True(initial.Covers, "The first window does not cover the viewport.");
        // The first window renders the visible rows plus one overscan below, not guard+overscan.
        Assert.True(initial.RowCount <= initial.VisibleCount + 50 + 8,
            $"Initial row count {initial.RowCount} exceeds visible {initial.VisibleCount} + overscan 50.");

        var fling = await VirtualWindowProbe.FlingAsync(page, Selector, DataGrid.Wrapper, DataGrid.Row, 60, 120);
        Assert.Equal(60, fling.Frames);
        Assert.True(fling.Uncovered == 0,
            $"The fling left {fling.Uncovered}/{fling.Frames} frames uncovered. Notes: {string.Join(" | ", fling.Notes)}");
        Assert.True(fling.WindowShifts < fling.Frames,
            $"The window shifted {fling.WindowShifts} times in {fling.Frames} frames.");
        // Recentring holds overscan 50 on each side (visible + 100 rows); the old guard+overscan
        // margin rendered visible + 200 rows.
        Assert.True(fling.MaxRows <= initial.VisibleCount + 100 + 8,
            $"The window grew to {fling.MaxRows} rows for {initial.VisibleCount} visible rows at overscan 50.");
        Assert.True(fling.MaxScrollHeight - fling.MinScrollHeight <= 2.5,
            $"scrollHeight moved by {fling.MaxScrollHeight - fling.MinScrollHeight}px during the fling.");

        await WaitSettledAsync(page);
        var after = await ReadStateAsync(page);
        Assert.True(after.Covers, "The window does not cover the viewport after the fling.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the fling.");
        Assert.True(after.FirstVisible > initial.FirstVisible, "The fling did not advance the visible rows.");
        Assert.Empty(errors);
    }
}
