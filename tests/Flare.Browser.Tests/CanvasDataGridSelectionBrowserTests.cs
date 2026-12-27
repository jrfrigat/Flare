using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Cell selection and clipboard shortcuts in a real browser, ported from FlareDataGrid: Ctrl+A,
/// Ctrl+C, Ctrl+Shift+C with headers, Ctrl+V paste, Escape clearing the range, and boolean columns
/// painted as check-box icons in the theme's primary and outline colors.
/// </summary>
public sealed class CanvasDataGridSelectionBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record Metrics(
        double ScrollerLeft, double ScrollerTop, double HeaderHeight, double RowHeight,
        double FilterLeft, double FilterTop, double FilterHeight);

    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        await context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/canvas-datagrid");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.WaitForFunctionAsync(
            "() => { const c = document.querySelector('#canvas-grid [data-flare-cgd-canvas]');" +
            " const s = document.querySelector('#canvas-grid [data-flare-cgd-spacer]');" +
            " const f = document.querySelector('#canvas-grid .flare-canvas-grid__filter-cell');" +
            " return c && c.width > 50 && c.height > 50 && s.style.height !== '' && f && f.style.left !== ''; }");
        return (context, page);
    }

    private static async Task<Metrics> MetricsAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const s = scroller.getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const rh = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                const f = host.querySelector('.flare-canvas-grid__filter-cell[data-flare-cgd-col="1"]').getBoundingClientRect();
                return JSON.stringify({
                    scrollerLeft: s.left, scrollerTop: s.top, headerHeight: th, rowHeight: rh,
                    filterLeft: f.left, filterTop: f.top, filterHeight: f.height,
                });
            }
            """);
        return System.Text.Json.JsonSerializer.Deserialize<Metrics>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    // Column starts relative to the Name column's left edge: Name 180px, Role 140px, Score 110px,
    // Active 90px. The frozen # column sits 56px before Name.
    private static (double X, double Y) CellPoint(Metrics m, int columnOffset, int columnWidth, int row)
        => (m.FilterLeft + columnOffset + columnWidth / 2.0,
            m.FilterTop + m.FilterHeight + row * m.RowHeight + m.RowHeight / 2.0);

    private static Task<string> WaitClipboardAsync(IPage page, string prefix)
        => page.EvaluateAsync<string>("""
            async (prefix) => {
                for (let i = 0; i < 100; i++) {
                    const text = await navigator.clipboard.readText();
                    if (text.startsWith(prefix)) return text;
                    await new Promise(resolve => setTimeout(resolve, 40));
                }
                return await navigator.clipboard.readText();
            }
            """, prefix);

    private static async Task WaitActiveAsync(IPage page, string text, string? rowIndex = null)
    {
        var wanted = System.Text.Json.JsonSerializer.Serialize(text);
        var row = rowIndex is null ? "true" : "el.getAttribute('aria-rowindex') === " + System.Text.Json.JsonSerializer.Serialize(rowIndex);
        await page.WaitForFunctionAsync(
            $"() => {{ const el = document.querySelector('#canvas-grid [data-flare-cgd-active]'); return el && el.textContent === {wanted} && {row}; }}");
    }

    [Fact]
    public async Task SelectionShortcutsCopyWithAndWithoutHeadersPasteAndEscape()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var m = await MetricsAsync(page);

        var namePoint = CellPoint(m, 0, 180, 0);
        await page.Mouse.ClickAsync((float)namePoint.X, (float)namePoint.Y);
        await WaitActiveAsync(page, "Row 60", "2");

        // Ctrl+A selects every filtered row and selectable column; Ctrl+Shift+C copies with headers.
        await page.Keyboard.PressAsync("Control+a");
        await page.Keyboard.PressAsync("Control+Shift+c");
        var withHeaders = await WaitClipboardAsync(page, "Name\tRole\tScore\tActive\n");
        Assert.Contains("Row 60\tEditor\t90\ttrue", withHeaders);
        Assert.Equal(61, withHeaders.TrimEnd('\n').Split('\n').Length);
        Assert.DoesNotContain("ID\t", withHeaders);

        // Plain Ctrl+C copies the same range without the header row.
        await page.Keyboard.PressAsync("Control+c");
        var plain = await WaitClipboardAsync(page, "Row 60\tEditor\t90\ttrue\n");
        Assert.Equal(60, plain.TrimEnd('\n').Split('\n').Length);

        // Escape clears the selection and the active cell mirror.
        await page.Keyboard.PressAsync("Escape");
        await page.WaitForFunctionAsync(
            "() => { const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]');" +
            " const a = document.querySelector('#canvas-grid [data-flare-cgd-active]');" +
            " return !s.hasAttribute('aria-activedescendant') && a.textContent === ''; }");

        // Ctrl+V pastes a TSV block starting at the selected cell into the columns' SetValue setters.
        await page.EvaluateAsync(
            "text => navigator.clipboard.writeText(text)", "Pasted\tLead\nSecond\tViewer");
        await page.Mouse.ClickAsync((float)namePoint.X, (float)namePoint.Y);
        await page.Keyboard.PressAsync("Control+v");
        await WaitActiveAsync(page, "Pasted", "2");

        var rolePoint = CellPoint(m, 180, 140, 0);
        await page.Mouse.ClickAsync((float)rolePoint.X, (float)rolePoint.Y);
        await WaitActiveAsync(page, "Lead", "2");
        var nameRow1 = CellPoint(m, 0, 180, 1);
        await page.Mouse.ClickAsync((float)nameRow1.X, (float)nameRow1.Y);
        await WaitActiveAsync(page, "Second", "3");
        var roleRow1 = CellPoint(m, 180, 140, 1);
        await page.Mouse.ClickAsync((float)roleRow1.X, (float)roleRow1.Y);
        await WaitActiveAsync(page, "Viewer", "3");
    }

    [Fact]
    public async Task BooleanColumnDrawsCheckboxIconsInTheTokenColors()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var m = await MetricsAsync(page);

        var pixels = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const ctx = canvas.getContext('2d');
                const dpr = canvas.width / parseFloat(canvas.style.width);
                const s = scroller.getBoundingClientRect();
                const f = host.querySelector('.flare-canvas-grid__filter-cell[data-flare-cgd-col="1"]').getBoundingClientRect();
                const rh = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                const x0 = f.left + 430 - s.left; // Active column starts after Name 180 + Role 140 + Score 110.
                const bodyTop = f.top + f.height - s.top;
                const resolve = (css) => {
                    const c = document.createElement('canvas');
                    c.width = 1; c.height = 1;
                    const cx = c.getContext('2d');
                    cx.fillStyle = css;
                    cx.fillRect(0, 0, 1, 1);
                    const d = cx.getImageData(0, 0, 1, 1).data;
                    return d[0] + ',' + d[1] + ',' + d[2];
                };
                const on = resolve(getComputedStyle(host.querySelector('[data-probe="boolOn"]')).color);
                const off = resolve(getComputedStyle(host.querySelector('[data-probe="boolOff"]')).color);
                const count = (row, rgb) => {
                    const sx = Math.round(x0 * dpr);
                    const sy = Math.round((bodyTop + row * rh) * dpr);
                    const sw = Math.round(90 * dpr);
                    const sh = Math.round(rh * dpr);
                    const data = ctx.getImageData(sx, sy, sw, sh).data;
                    let n = 0;
                    for (let i = 0; i < data.length; i += 4) {
                        if (data[i] + ',' + data[i + 1] + ',' + data[i + 2] === rgb && data[i + 3] === 255) n++;
                    }
                    return n;
                };
                return JSON.stringify({
                    on, off,
                    row0On: count(0, on), row0Off: count(0, off),
                    row1On: count(1, on), row1Off: count(1, off),
                });
            }
            """);
        using var document = System.Text.Json.JsonDocument.Parse(pixels);
        var root = document.RootElement;
        int Get(string name) => root.GetProperty(name).GetInt32();
        Assert.NotEqual(root.GetProperty("on").GetString(), root.GetProperty("off").GetString());
        // Row 60 is active (filled primary icon); row 59 is inactive (outlined icon).
        Assert.True(Get("row0On") >= 20, "The checked icon was not painted in the primary color: " + pixels);
        Assert.True(Get("row0Off") <= 2, "The checked cell painted the unchecked icon color: " + pixels);
        Assert.True(Get("row1Off") >= 20, "The unchecked icon was not painted in the outline color: " + pixels);
        Assert.True(Get("row1On") <= 2, "The unchecked cell painted the checked icon color: " + pixels);
        Assert.True(m.RowHeight > 0);
    }
}
