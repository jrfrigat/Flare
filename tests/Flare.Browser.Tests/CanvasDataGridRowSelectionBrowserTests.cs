using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// Row selection, trailing frozen columns and CSS width units in a real browser: the synthetic
/// checkbox column (row clicks, select-all tri-state, Space, Ctrl+A, Escape), its painted checked
/// state, a right-pinned column staying in place while scrolling, and rem/percent column sizing.
/// </summary>
public sealed class CanvasDataGridRowSelectionBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record FilterCell(int Col, double Left, double Top, double Width, double Height, string Visibility, string ZIndex);

    private sealed record Metrics(
        double ScrollerLeft, double ScrollerTop, double HeaderHeight, double RowHeight,
        double CssWidth, double SelectWidth, double BodyTop, double RootFont, FilterCell[] Filters);

    private async Task<(IBrowserContext Context, IPage Page, Metrics Metrics)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/canvas-datagrid-selection");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.WaitForFunctionAsync(
            "() => { const c = document.querySelector('#canvas-grid [data-flare-cgd-canvas]');" +
            " const s = document.querySelector('#canvas-grid [data-flare-cgd-spacer]');" +
            " const f = document.querySelector('#canvas-grid .flare-canvas-grid__filter-cell[data-flare-cgd-col=\"2\"]');" +
            " return c && c.width > 50 && c.height > 50 && s.style.height !== '' && f && f.style.left !== ''; }");
        return (context, page, await MetricsAsync(page));
    }

    private static async Task<Metrics> MetricsAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const s = scroller.getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const rh = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                const sel = host.querySelector('[data-probe="selectTh"]').getBoundingClientRect().width;
                const filters = [...host.querySelectorAll('.flare-canvas-grid__filter-cell')].map(e => {
                    const r = e.getBoundingClientRect();
                    const cs = getComputedStyle(e);
                    return {
                        col: Number(e.getAttribute('data-flare-cgd-col')),
                        left: r.left - s.left, top: r.top - s.top, width: r.width, height: r.height,
                        visibility: cs.visibility, zIndex: cs.zIndex,
                    };
                });
                const role = filters.find(f => f.col === 2);
                return JSON.stringify({
                    scrollerLeft: s.left, scrollerTop: s.top,
                    headerHeight: th, rowHeight: rh,
                    cssWidth: parseFloat(canvas.style.width),
                    selectWidth: sel,
                    bodyTop: role.top + role.height,
                    rootFont: parseFloat(getComputedStyle(document.documentElement).fontSize),
                    filters,
                });
            }
            """);
        return System.Text.Json.JsonSerializer.Deserialize<Metrics>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    private static FilterCell Filter(Metrics m, int col) => Assert.Single(m.Filters, f => f.Col == col);

    private static void AssertClose(double expected, double actual, double tolerance, string? what = null)
        => Assert.True(Math.Abs(expected - actual) <= tolerance,
            $"{what ?? "Value"}: expected {expected.ToString(System.Globalization.CultureInfo.InvariantCulture)} " +
            $"within {tolerance.ToString(System.Globalization.CultureInfo.InvariantCulture)} but was " +
            actual.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private static (double X, double Y) SelectPoint(Metrics m, int row)
        => (m.ScrollerLeft + m.SelectWidth / 2, m.ScrollerTop + m.BodyTop + row * m.RowHeight + m.RowHeight / 2);

    private static (double X, double Y) HeaderSelectPoint(Metrics m)
        => (m.ScrollerLeft + m.SelectWidth / 2, m.ScrollerTop + m.HeaderHeight / 2);

    private static (double X, double Y) RowPoint(Metrics m, double relativeX, int row)
        => (m.ScrollerLeft + relativeX, m.ScrollerTop + m.BodyTop + row * m.RowHeight + m.RowHeight / 2);

    private static Task WaitSelectionAsync(IPage page, string expected)
    {
        var wanted = System.Text.Json.JsonSerializer.Serialize(expected);
        return page.WaitForFunctionAsync(
            $"() => {{ const el = document.querySelector('#selection'); return el && el.textContent === {wanted}; }}");
    }

    private static Task WaitActiveAsync(IPage page, string text, string rowIndex, string colIndex)
    {
        var wanted = System.Text.Json.JsonSerializer.Serialize(text);
        var row = System.Text.Json.JsonSerializer.Serialize(rowIndex);
        var col = System.Text.Json.JsonSerializer.Serialize(colIndex);
        return page.WaitForFunctionAsync(
            $"() => {{ const el = document.querySelector('#canvas-grid [data-flare-cgd-active]');" +
            $" return el && el.textContent === {wanted} && el.getAttribute('aria-rowindex') === {row}" +
            $" && el.getAttribute('aria-colindex') === {col}; }}");
    }

    [Fact]
    public async Task RowSelectionColumnTogglesRowsSelectAllSpaceCtrlAAndEscape()
    {
        var (context, page, m) = await OpenAsync();
        await using var _ = context;

        Assert.Equal("7", await page.GetAttributeAsync("#canvas-grid [data-flare-cgd-scroller]", "aria-colcount"));
        Assert.True(m.SelectWidth > 20, "Selection column width was not measured: " + m.SelectWidth);

        // Checkbox clicks toggle individual rows and report their ids through SelectedItemsChanged.
        var row0 = SelectPoint(m, 0);
        await page.Mouse.ClickAsync((float)row0.X, (float)row0.Y);
        await WaitSelectionAsync(page, "30");
        var row2 = SelectPoint(m, 2);
        await page.Mouse.ClickAsync((float)row2.X, (float)row2.Y);
        await WaitSelectionAsync(page, "28,30");
        await page.Mouse.ClickAsync((float)row0.X, (float)row0.Y);
        await WaitSelectionAsync(page, "28");

        // Clicking a body cell toggles the row too, and Space toggles the focused row.
        var nameRow1 = RowPoint(m, m.SelectWidth + 56 + 70, 1);
        await page.Mouse.ClickAsync((float)nameRow1.X, (float)nameRow1.Y);
        await WaitSelectionAsync(page, "28,29");
        await page.Keyboard.PressAsync("Space");
        await WaitSelectionAsync(page, "28");

        // Escape clears row selection; Ctrl+A with cell selection off selects every displayed row.
        await page.Keyboard.PressAsync("Escape");
        await WaitSelectionAsync(page, "");
        await page.Keyboard.PressAsync("Control+a");
        await WaitSelectionAsync(page, string.Join(",", Enumerable.Range(1, 30)));

        // The header checkbox toggles all rows off and back on.
        var header = HeaderSelectPoint(m);
        await page.Mouse.ClickAsync((float)header.X, (float)header.Y);
        await WaitSelectionAsync(page, "");
        await page.Mouse.ClickAsync((float)header.X, (float)header.Y);
        await WaitSelectionAsync(page, string.Join(",", Enumerable.Range(1, 30)));
    }

    [Fact]
    public async Task SelectionColumnPaintsCheckboxesAndSelectedRowLayer()
    {
        var (context, page, m) = await OpenAsync();
        await using var _ = context;

        var row1 = SelectPoint(m, 1);
        await page.Mouse.ClickAsync((float)row1.X, (float)row1.Y);
        await WaitSelectionAsync(page, "29");
        await page.Mouse.MoveAsync(2, 2);

        var probeArg = new { bodyTop = m.BodyTop, rowHeight = m.RowHeight, selectWidth = m.SelectWidth };
        const string probeScript = """
            (m) => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const ctx = canvas.getContext('2d');
                const dpr = canvas.width / parseFloat(canvas.style.width);
                const resolve = (css) => {
                    const c = document.createElement('canvas');
                    c.width = 1; c.height = 1;
                    const cx = c.getContext('2d');
                    cx.fillStyle = css;
                    cx.fillRect(0, 0, 1, 1);
                    const d = cx.getImageData(0, 0, 1, 1).data;
                    return d[0] + ',' + d[1] + ',' + d[2];
                };
                const on = host.querySelector('[data-probe="checkboxOn"] .flare-checkbox__indicator');
                const off = host.querySelector('[data-probe="checkboxOff"] .flare-checkbox__indicator');
                const checkedBg = resolve(getComputedStyle(on).backgroundColor);
                const border = resolve(getComputedStyle(off).borderTopColor);
                const count = (sx, sy, sw, sh, rgb) => {
                    const data = ctx.getImageData(Math.round(sx * dpr), Math.round(sy * dpr),
                        Math.max(1, Math.round(sw * dpr)), Math.max(1, Math.round(sh * dpr))).data;
                    let n = 0;
                    for (let i = 0; i < data.length; i += 4) {
                        if (data[i] + ',' + data[i + 1] + ',' + data[i + 2] === rgb && data[i + 3] === 255) n++;
                    }
                    return n;
                };
                const box = (row) => [
                    0, m.bodyTop + row * m.rowHeight, m.selectWidth, m.rowHeight,
                ];
                const rowPixel = (row) => {
                    const x = Math.round((m.selectWidth + 56 + 20) * dpr);
                    const y = Math.round((m.bodyTop + row * m.rowHeight + m.rowHeight / 2) * dpr);
                    const d = ctx.getImageData(x, y, 1, 1).data;
                    return d[0] + ',' + d[1] + ',' + d[2];
                };
                return JSON.stringify({
                    checkedBg, border,
                    row0Checked: count(...box(0), checkedBg),
                    row1Checked: count(...box(1), checkedBg),
                    row0Border: count(...box(0), border),
                    row0Pixel: rowPixel(0),
                    row1Pixel: rowPixel(1),
                });
            }
            """;
        await page.WaitForFunctionAsync(
            "(arg) => { const probe = " + probeScript + "; const r = JSON.parse(probe(arg));" +
            " return r.row1Checked >= 20 && r.row0Checked <= 2 && r.row0Border >= 8 && r.row0Pixel !== r.row1Pixel; }",
            probeArg);
        var probe = await page.EvaluateAsync<string>(probeScript, probeArg);
        using var document = System.Text.Json.JsonDocument.Parse(probe);
        var root = document.RootElement;
        int Get(string name) => root.GetProperty(name).GetInt32();
        Assert.True(Get("row1Checked") >= 20, "The checked checkbox was not painted: " + probe);
        Assert.True(Get("row0Checked") <= 2, "An unchecked row painted the checked fill: " + probe);
        Assert.True(Get("row0Border") >= 8, "The unchecked box border was not painted: " + probe);
        Assert.NotEqual(root.GetProperty("row0Pixel").GetString(), root.GetProperty("row1Pixel").GetString());

        await page.Keyboard.PressAsync("Escape");
        await WaitSelectionAsync(page, "");
        await page.WaitForFunctionAsync(
            "() => { const host = document.querySelector('#canvas-grid .flare-canvas-grid');" +
            " const canvas = host.querySelector('[data-flare-cgd-canvas]');" +
            " const ctx = canvas.getContext('2d'); const dpr = canvas.width / parseFloat(canvas.style.width);" +
            " const rh = host.querySelector('[data-probe=\"rowNormal\"]').getBoundingClientRect().height;" +
            " const f = host.querySelector('.flare-canvas-grid__filter-cell[data-flare-cgd-col=\"2\"]').getBoundingClientRect();" +
            " const s = host.querySelector('[data-flare-cgd-scroller]').getBoundingClientRect();" +
            " const sel = host.querySelector('[data-probe=\"selectTh\"]').getBoundingClientRect().width;" +
            " const bodyTop = f.top - s.top + f.height;" +
            " const pixel = (row) => { const x = Math.round((sel + 56 + 20) * dpr);" +
            " const y = Math.round((bodyTop + row * rh + rh / 2) * dpr); const d = ctx.getImageData(x, y, 1, 1).data;" +
            " return d[0] + ',' + d[1] + ',' + d[2]; };" +
            " return pixel(1) === pixel(0); }");
    }

    [Fact]
    public async Task TrailingFrozenColumnStaysPinnedAndColumnWidthsResolveUnits()
    {
        var (context, page, m) = await OpenAsync();
        await using var _ = context;

        var role = Filter(m, 2);
        var city = Filter(m, 4);
        var note = Filter(m, 5);
        Assert.True(m.RootFont > 0);
        Assert.True(m.SelectWidth > 30);
        AssertClose(8 * m.RootFont, role.Width, 1.0, "rem column width");
        AssertClose(m.SelectWidth + 56 + 140, role.Left, 1.0, "rem column left");
        AssertClose(0.15 * m.CssWidth, city.Width, 1.0, "percent column width");
        AssertClose(m.SelectWidth + 56 + 140 + 8 * m.RootFont + 90, city.Left, 1.0, "percent column left");
        AssertClose(90, note.Width, 1.0, "trailing column width");
        AssertClose(m.CssWidth - 90, note.Left, 1.0, "trailing column left");
        Assert.Equal("2", note.ZIndex);

        // Click the trailing pinned Note column while the scrolling area is at rest.
        var notePoint = RowPoint(m, m.CssWidth - 45, 0);
        await page.Mouse.ClickAsync((float)notePoint.X, (float)notePoint.Y);
        await WaitActiveAsync(page, "N30", "2", "7");
        await WaitSelectionAsync(page, "30");

        // Scroll the middle columns: they move, the trailing column stays at the right edge.
        await page.EvaluateAsync("() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 60; }");
        var expectedRoleLeft = m.SelectWidth + 56 + 140 - 60;
        await page.WaitForFunctionAsync(
            "() => { const host = document.querySelector('#canvas-grid .flare-canvas-grid');" +
            " const s = host.querySelector('[data-flare-cgd-scroller]').getBoundingClientRect();" +
            " const e = host.querySelector('.flare-canvas-grid__filter-cell[data-flare-cgd-col=\"2\"]');" +
            " return e && Math.abs(e.getBoundingClientRect().left - s.left - " +
            expectedRoleLeft.ToString(System.Globalization.CultureInfo.InvariantCulture) +
            ") < 2; }");

        var scrolled = await MetricsAsync(page);
        var scrolledRole = Filter(scrolled, 2);
        var scrolledNote = Filter(scrolled, 5);
        AssertClose(expectedRoleLeft, scrolledRole.Left, 1.5, "scrolled column left");
        AssertClose(m.CssWidth - 90, scrolledNote.Left, 1.0, "pinned trailing column left");

        // The scrolled-away area no longer receives clicks: the trailing column still wins its band.
        var noteRow1 = RowPoint(scrolled, scrolled.CssWidth - 45, 1);
        await page.Mouse.ClickAsync((float)noteRow1.X, (float)noteRow1.Y);
        await WaitActiveAsync(page, "N29", "3", "7");
        await WaitSelectionAsync(page, "29,30");

        // The leading frozen # column stays pinned above the scrolled Name column and wins the hit.
        var idRow0 = RowPoint(scrolled, scrolled.SelectWidth + 28, 0);
        await page.Mouse.ClickAsync((float)idRow0.X, (float)idRow0.Y);
        await WaitActiveAsync(page, "30", "2", "2");
        await WaitSelectionAsync(page, "29");
    }
}
