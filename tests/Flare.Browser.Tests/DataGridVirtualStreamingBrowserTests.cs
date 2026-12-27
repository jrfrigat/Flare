using System.Text.Json;
using Flare.Css.Classes;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// Quas-like streaming for the scroll-driven virtual window: each batch replaces the Items array
/// with the previous rows at the same positions plus new rows appended. Appending while scrolled
/// must keep the visible rows, the window and the scroll offset in place without flashing the top
/// of the set; clearing and refilling must stay covered and still; a full replacement must bump the
/// revision and resettle around the same scroll position.
/// </summary>
public sealed class DataGridVirtualStreamingBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record StreamState(
        double ScrollTop,
        double ScrollHeight,
        int FirstVisible,
        int WindowStart,
        int WindowEnd,
        int RowCount,
        int Total,
        bool Contiguous,
        bool Covers,
        string FirstText);

    private sealed record Frame(int Start, int Total, int Rows, double ScrollHeight, double ScrollTop, bool Covers, string FirstText);

    private const string StateScript = """
        (args) => {
            const [selector, wrapperClass, rowClass] = args;
            const wrapper = document.querySelector(selector + ' .' + wrapperClass);
            if (!wrapper) return '';
            const body = wrapper.querySelector('table > tbody');
            const before = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]') : null;
            const rows = body ? [...body.querySelectorAll(':scope > tr.' + rowClass)] : [];
            const rect = wrapper.getBoundingClientRect();
            const head = wrapper.querySelector('thead');
            const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
            const start = before ? Number(before.dataset.flareWindowStart || '0') : 0;
            let firstVisible = -1;
            let contiguous = true;
            for (let i = 0; i < rows.length; i++) {
                const r = rows[i].getBoundingClientRect();
                const index = start + i;
                if (r.height > 0 && firstVisible < 0 && r.bottom > rect.top + 0.5) firstVisible = index;
                const aria = Number(rows[i].getAttribute('aria-rowindex') || '0');
                if (aria !== index + 2) contiguous = false;
            }
            const first = rows.length ? rows[0].getBoundingClientRect() : null;
            const last = rows.length ? rows[rows.length - 1].getBoundingClientRect() : null;
            const covers = !!first && !!last && first.top <= topBound + 1 && last.bottom >= rect.bottom - 1;
            const at = firstVisible >= start ? firstVisible - start : -1;
            const cellText = r => r ? (r.querySelector('td')?.textContent || '').trim() : '';
            return JSON.stringify({
                scrollTop: wrapper.scrollTop,
                scrollHeight: wrapper.scrollHeight,
                firstVisible,
                start,
                end: start + rows.length,
                count: rows.length,
                total: before ? Number(before.dataset.flareWindowTotal || '0') : 0,
                contiguous,
                covers,
                firstText: cellText(rows[at]),
            });
        }
        """;

    private const string SettleScript = """
        (args) => {
            const [selector, wrapperClass, rowClass] = args;
            const wrapper = document.querySelector(selector + ' .' + wrapperClass);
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
            if (window.__streamSnapshot !== snapshot || !covers) {
                window.__streamSnapshot = snapshot;
                window.__streamStable = 0;
                return false;
            }
            window.__streamStable = (window.__streamStable || 0) + 1;
            return window.__streamStable >= 4;
        }
        """;

    private const string RecorderStartScript = """
        (args) => {
            const [selector, wrapperClass, rowClass] = args;
            window.__streamFrames = [];
            window.__streamStop = false;
            const tick = () => {
                if (window.__streamStop) return;
                const wrapper = document.querySelector(selector + ' .' + wrapperClass);
                const body = wrapper ? wrapper.querySelector('table > tbody') : null;
                const before = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]') : null;
                const rows = body ? [...body.querySelectorAll(':scope > tr.' + rowClass)] : [];
                let covers = false;
                let firstText = '';
                if (wrapper && rows.length > 0) {
                    const rect = wrapper.getBoundingClientRect();
                    const head = wrapper.querySelector('thead');
                    const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
                    const first = rows[0].getBoundingClientRect();
                    const last = rows[rows.length - 1].getBoundingClientRect();
                    covers = first.top <= topBound + 1 && last.bottom >= rect.bottom - 1;
                    for (const row of rows) {
                        const r = row.getBoundingClientRect();
                        if (r.bottom > rect.top + 0.5) {
                            firstText = (row.querySelector('td')?.textContent || '').trim();
                            break;
                        }
                    }
                }
                window.__streamFrames.push({
                    start: before ? Number(before.dataset.flareWindowStart || '0') : -1,
                    total: before ? Number(before.dataset.flareWindowTotal || '0') : -1,
                    rows: rows.length,
                    scrollHeight: wrapper ? wrapper.scrollHeight : 0,
                    scrollTop: wrapper ? wrapper.scrollTop : 0,
                    covers,
                    firstText,
                });
                requestAnimationFrame(tick);
            };
            requestAnimationFrame(tick);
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
        page.EvaluateAsync("() => { window.__streamSnapshot = ''; window.__streamStable = 0; }");

    private static Task WaitSettledAsync(IPage page, string selector) =>
        page.WaitForFunctionAsync(SettleScript, Args(selector), new() { Timeout = 20_000 });

    private static Task WaitTotalAsync(IPage page, string selector, string total) =>
        page.WaitForFunctionAsync(
            "(args) => { const [selector, total] = args; const grid = document.querySelector(selector); if (!grid) return false;"
            + " const before = grid.querySelector('tr[data-flare-virtual-spacer=\"before\"]');"
            + " return !!before && before.dataset.flareWindowTotal === total; }",
            new object[] { selector, total }, new() { Timeout = 20_000 });

    private static async Task<StreamState> ReadStateAsync(IPage page, string selector)
    {
        var json = await page.EvaluateAsync<string>(StateScript, Args(selector));
        Assert.NotEmpty(json);
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;
        return new StreamState(
            root.GetProperty("scrollTop").GetDouble(),
            root.GetProperty("scrollHeight").GetDouble(),
            root.GetProperty("firstVisible").GetInt32(),
            root.GetProperty("start").GetInt32(),
            root.GetProperty("end").GetInt32(),
            root.GetProperty("count").GetInt32(),
            root.GetProperty("total").GetInt32(),
            root.GetProperty("contiguous").GetBoolean(),
            root.GetProperty("covers").GetBoolean(),
            root.GetProperty("firstText").GetString() ?? "");
    }

    private static Task StartRecorderAsync(IPage page, string selector) =>
        page.EvaluateAsync(RecorderStartScript, Args(selector));

    private static async Task<Frame[]> StopRecorderAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>("() => { window.__streamStop = true; return JSON.stringify(window.__streamFrames || []); }");
        Assert.NotEmpty(json);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.EnumerateArray().Select(x => new Frame(
            x.GetProperty("start").GetInt32(),
            x.GetProperty("total").GetInt32(),
            x.GetProperty("rows").GetInt32(),
            x.GetProperty("scrollHeight").GetDouble(),
            x.GetProperty("scrollTop").GetDouble(),
            x.GetProperty("covers").GetBoolean(),
            x.GetProperty("firstText").GetString() ?? "")).ToArray();
    }

    private static Task<int> CountIdleMutationsAsync(IPage page, string selector, int milliseconds) =>
        page.EvaluateAsync<int>(IdleMutationScript, new object[] { selector, milliseconds });

    private static async Task ScrollToFractionAsync(IPage page, string selector, double fraction)
    {
        await page.EvaluateAsync(
            "(args) => { const [selector, fraction, wrapperClass] = args; const w = document.querySelector(selector + ' .' + wrapperClass);"
            + " w.scrollTop = w.scrollHeight * fraction; }",
            new object[] { selector, fraction, DataGrid.Wrapper });
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, selector);
    }

    private static async Task OpenAsync(IPage page, BrowserFixture fixture, string selector)
    {
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-virtual-streaming");
        await page.WaitForFunctionAsync("() => !!document.getElementById('flare-theme-static')");
        await BrowserFonts.WaitAsync(page.Locator(selector));
        await page.WaitForSelectorAsync($"{selector} tbody tr.{DataGrid.Row}");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, selector);
    }

    private static void AssertFramesCovered(Frame[] frames, double minScrollTop, string context)
    {
        Assert.NotEmpty(frames);
        foreach (var frame in frames)
        {
            var detail = $"{context}: frame start={frame.Start}, total={frame.Total}, rows={frame.Rows}, "
                + $"scrollHeight={frame.ScrollHeight}, scrollTop={frame.ScrollTop}, text='{frame.FirstText}'.";
            Assert.True(frame.Rows > 0, $"{detail} The grid had no rows during the transition.");
            Assert.True(frame.Covers, $"{detail} The viewport was uncovered during the transition.");
            if (minScrollTop > 0)
                Assert.True(frame.Start > 0, $"{detail} The window jumped back to the top while scrolled.");
        }
    }

    [Fact]
    public async Task AppendWhileScrolled_KeepsTheWindowAndVisibleRowsWithoutTopFlash()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-grid");
        Assert.True(before.FirstVisible > 100, $"Expected to be scrolled well into the set, got firstVisible={before.FirstVisible}.");
        Assert.True(before.WindowStart > 0, "Expected a non-zero window start after scrolling.");
        Assert.True(before.Covers, "The grid does not cover the viewport before the append.");

        await StartRecorderAsync(page, "#stream-grid");
        await page.ClickAsync("#stream-append");
        await WaitTotalAsync(page, "#stream-grid", "1100");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(1100, after.Total);
        Assert.True(after.Covers, "The grid does not cover the viewport after the append.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the append.");
        Assert.Equal(before.FirstVisible, after.FirstVisible);
        Assert.Equal(before.FirstText, after.FirstText);
        Assert.Equal(before.WindowStart, after.WindowStart);
        Assert.Equal(before.WindowEnd, after.WindowEnd);
        Assert.True(Math.Abs(after.ScrollTop - before.ScrollTop) <= 1,
            $"scrollTop moved from {before.ScrollTop} to {after.ScrollTop}.");
        Assert.True(after.ScrollHeight > before.ScrollHeight + 100 * 20,
            $"scrollHeight did not grow for the appended rows: {before.ScrollHeight} -> {after.ScrollHeight}.");
        Assert.True(after.ScrollHeight < before.ScrollHeight + 100 * 80,
            $"scrollHeight grew too much for the appended rows: {before.ScrollHeight} -> {after.ScrollHeight}.");
        AssertFramesCovered(frames, before.ScrollTop, "append");
        Assert.Empty(errors);
    }

    [Fact]
    public async Task ShrinkWhileScrolled_KeepsTheWindowAndCoverage()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-grid");
        Assert.True(before.FirstVisible > 300, $"Expected to be scrolled into the set, got firstVisible={before.FirstVisible}.");

        await StartRecorderAsync(page, "#stream-grid");
        await page.ClickAsync("#stream-shrink");
        await WaitTotalAsync(page, "#stream-grid", "450");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(450, after.Total);
        Assert.True(after.Covers, "The grid does not cover the viewport after shrinking.");
        Assert.True(after.Contiguous, "The grid has non-contiguous row indexes after shrinking.");
        Assert.True(after.FirstVisible > 300, $"Expected the scroll position to stay in place, got firstVisible={after.FirstVisible}.");
        Assert.StartsWith($"Row {after.FirstVisible + 1:0000}", after.FirstText, StringComparison.Ordinal);
        AssertFramesCovered(frames, before.ScrollTop, "shrink");
        Assert.Empty(errors);
    }

    [Fact]
    public async Task RepeatedAppends_KeepTheWindowCoveredAndTheVisibleRowsInPlace()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-grid");
        Assert.True(before.FirstVisible > 200, $"Expected to be scrolled into the set, got firstVisible={before.FirstVisible}.");

        await StartRecorderAsync(page, "#stream-grid");
        for (var batch = 1; batch <= 5; batch++)
        {
            await page.ClickAsync("#stream-append");
            await WaitTotalAsync(page, "#stream-grid", (1000 + batch * 100).ToString());
        }
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(1500, after.Total);
        Assert.True(after.Covers, "The grid does not cover the viewport after the appends.");
        Assert.True(after.Contiguous, "The grid has non-contiguous row indexes after the appends.");
        Assert.Equal(before.FirstVisible, after.FirstVisible);
        Assert.Equal(before.FirstText, after.FirstText);
        Assert.Equal(before.WindowStart, after.WindowStart);
        Assert.True(Math.Abs(after.ScrollTop - before.ScrollTop) <= 1,
            $"scrollTop moved from {before.ScrollTop} to {after.ScrollTop}.");
        AssertFramesCovered(frames, before.ScrollTop, "repeated append");
        Assert.Empty(errors);
    }

    [Fact]
    public async Task ClearAndRefill_StayStillAndRestartCoveredAtTheTop()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);

        await page.ClickAsync("#stream-clear");
        await WaitTotalAsync(page, "#stream-grid", "0");
        var emptied = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(0, emptied.Total);
        Assert.Equal(0, emptied.RowCount);
        Assert.Contains("height:0px", await page.Locator("#stream-grid tr[data-flare-virtual-spacer='before']").GetAttributeAsync("style") ?? "", StringComparison.Ordinal);
        Assert.Contains("height:0px", await page.Locator("#stream-grid tr[data-flare-virtual-spacer='after']").GetAttributeAsync("style") ?? "", StringComparison.Ordinal);
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#stream-grid", 600));

        await page.ClickAsync("#stream-append");
        await WaitTotalAsync(page, "#stream-grid", "100");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var filled = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(100, filled.Total);
        Assert.True(filled.Covers, "The refilled grid does not cover the viewport.");
        Assert.True(filled.Contiguous, "The refilled grid has non-contiguous row indexes.");
        Assert.Equal(0, filled.WindowStart);
        Assert.Equal(0, filled.FirstVisible);
        Assert.StartsWith("Row 1001", filled.FirstText, StringComparison.Ordinal);
        Assert.Equal(0, await CountIdleMutationsAsync(page, "#stream-grid", 500));
        Assert.Empty(errors);
    }

    [Fact]
    public async Task VariableHeightAppendWhileScrolled_KeepsTheWindowAndCoverage()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-var-grid");
        await ScrollToFractionAsync(page, "#stream-var-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-var-grid");
        Assert.True(before.FirstVisible > 100, $"Expected to be scrolled into the set, got firstVisible={before.FirstVisible}.");
        Assert.True(before.WindowStart > 0, "Expected a non-zero window start after scrolling.");
        Assert.True(before.Covers, "The variable grid does not cover the viewport before the append.");

        await StartRecorderAsync(page, "#stream-var-grid");
        await page.ClickAsync("#stream-var-append");
        await WaitTotalAsync(page, "#stream-var-grid", "1040");
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-var-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-var-grid");
        Assert.Equal(1040, after.Total);
        Assert.True(after.Covers, "The variable grid does not cover the viewport after the append.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the append.");
        Assert.Equal(before.FirstVisible, after.FirstVisible);
        Assert.Equal(before.FirstText, after.FirstText);
        Assert.Equal(before.WindowStart, after.WindowStart);
        Assert.Equal(before.WindowEnd, after.WindowEnd);
        Assert.True(Math.Abs(after.ScrollTop - before.ScrollTop) <= 1,
            $"scrollTop moved from {before.ScrollTop} to {after.ScrollTop}.");
        Assert.True(after.ScrollHeight > before.ScrollHeight + 40 * 20,
            $"scrollHeight did not grow for the appended rows: {before.ScrollHeight} -> {after.ScrollHeight}.");
        Assert.True(after.ScrollHeight < before.ScrollHeight + 40 * 90,
            $"scrollHeight grew too much for the appended rows: {before.ScrollHeight} -> {after.ScrollHeight}.");
        AssertFramesCovered(frames, before.ScrollTop, "variable append");
        Assert.Empty(errors);
    }

    [Fact]
    public async Task ReplaceWhileScrolled_ResettlesWithoutTopFlash()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-grid");
        Assert.True(before.WindowStart > 0, "Expected a non-zero window start after scrolling.");

        await StartRecorderAsync(page, "#stream-grid");
        await page.ClickAsync("#stream-replace");
        await page.WaitForFunctionAsync(
            "(args) => { const [selector, rowClass] = args; const row = document.querySelector(selector + ' tbody tr.' + rowClass + ' td'); return !!row && row.textContent.trim().startsWith('New '); }",
            new object[] { "#stream-grid", DataGrid.Row }, new() { Timeout = 20_000 });
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(1000, after.Total);
        Assert.True(after.Covers, "The grid does not cover the viewport after the replace.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the replace.");
        Assert.Equal(before.FirstVisible, after.FirstVisible);
        Assert.True(Math.Abs(after.ScrollTop - before.ScrollTop) <= 1,
            $"scrollTop moved from {before.ScrollTop} to {after.ScrollTop}.");
        Assert.StartsWith($"New {after.FirstVisible + 1:0000}", after.FirstText, StringComparison.Ordinal);
        AssertFramesCovered(frames, before.ScrollTop, "replace");
        Assert.Empty(errors);
    }

    [Fact]
    public async Task DenseChangeWhileScrolled_RescalesTheExtentAndKeepsTheTopRowAnchored()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        var errors = new List<string>();
        page.PageError += (_, error) => errors.Add(error);
        await OpenAsync(page, fixture, "#stream-grid");
        await ScrollToFractionAsync(page, "#stream-grid", 0.4);
        var before = await ReadStateAsync(page, "#stream-grid");
        Assert.True(before.WindowStart > 0, "Expected a non-zero window start after scrolling.");

        await StartRecorderAsync(page, "#stream-grid");
        await page.ClickAsync("#stream-toggle-dense");
        var minHeight = (before.ScrollHeight * 1.15).ToString("R", System.Globalization.CultureInfo.InvariantCulture);
        await page.WaitForFunctionAsync(
            $"(args) => {{ const [selector, cls] = args; const w = document.querySelector(selector + ' .' + cls); return !!w && w.scrollHeight > {minHeight}; }}",
            new object[] { "#stream-grid", DataGrid.Wrapper }, new() { Timeout = 20_000 });
        await ResetSettleAsync(page);
        await WaitSettledAsync(page, "#stream-grid");
        var frames = await StopRecorderAsync(page);

        var after = await ReadStateAsync(page, "#stream-grid");
        Assert.Equal(1000, after.Total);
        Assert.True(after.Covers, "The grid does not cover the viewport after the density change.");
        Assert.True(after.Contiguous, "Rendered row indexes are not contiguous after the density change.");
        Assert.Equal(before.FirstVisible, after.FirstVisible);
        Assert.Equal(before.FirstText, after.FirstText);
        Assert.True(after.ScrollHeight > before.ScrollHeight * 1.15,
            $"The scroll extent did not grow with the taller rows: {before.ScrollHeight} -> {after.ScrollHeight}.");
        Assert.True(after.ScrollHeight < before.ScrollHeight * 1.6,
            $"The scroll extent grew too much: {before.ScrollHeight} -> {after.ScrollHeight}.");
        AssertFramesCovered(frames, before.ScrollTop, "dense change");

        var fling = await VirtualWindowProbe.FlingAsync(page, "#stream-grid", DataGrid.Wrapper, DataGrid.Row, 30, 120);
        Assert.Equal(0, fling.Uncovered);
        Assert.True(fling.MaxScrollHeight - fling.MinScrollHeight <= 2.5,
            $"scrollHeight moved by {fling.MaxScrollHeight - fling.MinScrollHeight}px after the density change.");
        Assert.Empty(errors);
    }
}
