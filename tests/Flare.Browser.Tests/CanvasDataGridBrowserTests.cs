using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The canvas data grid in a real browser: it draws cells, sorts and filters through the .NET side,
/// selects and edits cells, resizes columns with the pointer and scrolls through the window. The
/// probe-style check compares its computed styles with a DOM FlareDataGrid carrying the same modifiers.
/// </summary>
public sealed class CanvasDataGridBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record Geometry(
        double CanvasWidth, double CanvasHeight, double HeaderHeight, double RowHeight,
        double ScrollerLeft, double ScrollerTop, double ScrollHeight,
        FilterCell[] Filters, string ActiveText, string? ActiveRow, string? ActiveCol, string RowCount);

    private sealed record FilterCell(int Col, double Left, double Top, double Width, double Height, bool Visible);

    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync(string route = "/canvas-datagrid", bool waitFilters = true)
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}{route}");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        // The renderer positions the filter strip and sizes the spacer on its first frame, so the
        // inline left offset is the signal that the grid is laid out, not just styled.
        var filterCheck = waitFilters
            ? " const f = document.querySelector('#canvas-grid .flare-canvas-grid__filter-cell');" +
              " if (!(f && f.style.left !== '')) return false;"
            : "";
        await page.WaitForFunctionAsync(
            "() => { const c = document.querySelector('#canvas-grid [data-flare-cgd-canvas]');" +
            " const s = document.querySelector('#canvas-grid [data-flare-cgd-spacer]');" +
            " if (!(c && c.width > 50 && c.height > 50 && s.style.height !== '')) return false;" +
            filterCheck +
            " return true; }");
        return (context, page);
    }

    private static async Task<Geometry> GeometryAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const scrollerRect = scroller.getBoundingClientRect();
                const filters = [...host.querySelectorAll('.flare-canvas-grid__filter-cell')].map(e => {
                    const r = e.getBoundingClientRect();
                    return { col: Number(e.getAttribute('data-flare-cgd-col')), left: r.left, top: r.top, width: r.width, height: r.height, visible: getComputedStyle(e).visibility === 'visible' };
                });
                const row = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect();
                const active = host.querySelector('[data-flare-cgd-active]');
                return JSON.stringify({
                    canvasWidth: canvas.width, canvasHeight: canvas.height,
                    headerHeight: th.height, rowHeight: row.height,
                    scrollerLeft: scrollerRect.left, scrollerTop: scrollerRect.top,
                    scrollHeight: scroller.scrollHeight,
                    filters,
                    activeText: active.textContent || '',
                    activeRow: active.getAttribute('aria-rowindex'),
                    activeCol: active.getAttribute('aria-colindex'),
                    rowCount: scroller.getAttribute('aria-rowcount') || '',
                });
            }
            """);
        return System.Text.Json.JsonSerializer.Deserialize<Geometry>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    private static FilterCell FilterFor(Geometry geometry, int col)
        => Assert.Single(geometry.Filters, f => f.Col == col);

    // Center of a body cell in a filtered column: the filter field sits above the body at the
    // column's own x and width, so its rectangle is the column's ruler.
    private static (double X, double Y) CellPoint(Geometry geometry, int col, int row)
    {
        var cell = FilterFor(geometry, col);
        return (cell.Left + cell.Width / 2, cell.Top + cell.Height + row * geometry.RowHeight + geometry.RowHeight / 2);
    }

    private static (double X, double Y) HeaderPoint(Geometry geometry, int col)
    {
        var cell = FilterFor(geometry, col);
        return (cell.Left + cell.Width / 2, cell.Top - geometry.HeaderHeight / 2);
    }

    private static async Task WaitActiveAsync(IPage page, string text, string? rowIndex = null)
    {
        var wanted = System.Text.Json.JsonSerializer.Serialize(text);
        var row = rowIndex is null ? "true" : "el.getAttribute('aria-rowindex') === " + System.Text.Json.JsonSerializer.Serialize(rowIndex);
        await page.WaitForFunctionAsync(
            $"() => {{ const el = document.querySelector('#canvas-grid [data-flare-cgd-active]'); return el && el.textContent === {wanted} && {row}; }}");
    }

    [Fact]
    public async Task DrawsCellsOnCanvasAndClickingSelectsTheCell()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        Assert.True(geometry.CanvasWidth > 50);
        Assert.True(geometry.CanvasHeight > 50);
        Assert.True(geometry.HeaderHeight > 0);
        Assert.True(geometry.RowHeight > 0);
        Assert.True(geometry.Filters.Length >= 2);

        // The canvas is painted: header and body pixels differ.
        var pixels = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const ctx = canvas.getContext('2d');
                const dpr = canvas.width / parseFloat(canvas.style.width);
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const row = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                const filter = host.querySelector('.flare-canvas-grid__filter-cell').getBoundingClientRect().height;
                const p1 = [...ctx.getImageData(Math.round(100 * dpr), Math.round((th / 2) * dpr), 1, 1).data];
                const p2 = [...ctx.getImageData(Math.round(100 * dpr), Math.round((th + filter + row / 2) * dpr), 1, 1).data];
                return JSON.stringify({ p1, p2 });
            }
            """);
        using var pixelDocument = System.Text.Json.JsonDocument.Parse(pixels);
        var headerPixel = pixelDocument.RootElement.GetProperty("p1").EnumerateArray().Select(v => v.GetInt32()).ToArray();
        var bodyPixel = pixelDocument.RootElement.GetProperty("p2").EnumerateArray().Select(v => v.GetInt32()).ToArray();
        Assert.Equal(255, headerPixel[3]);
        Assert.Equal(255, bodyPixel[3]);
        Assert.True(headerPixel[0] + headerPixel[1] + headerPixel[2] > 30, "The header pixel is black - the canvas is not painted.");
        Assert.NotEqual(headerPixel, bodyPixel);

        var (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.ClickAsync((float)x, (float)y);
        await WaitActiveAsync(page, "Row 60", "2");
        geometry = await GeometryAsync(page);
        Assert.Equal("2", geometry.ActiveCol);

        var (x2, y2) = CellPoint(geometry, 1, 2);
        await page.Mouse.ClickAsync((float)x2, (float)y2);
        await WaitActiveAsync(page, "Row 58", "4");
    }

    [Fact]
    public async Task HeaderClickSortsAscendingThenDescending()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        var (hx, hy) = HeaderPoint(geometry, 1);
        await page.Mouse.ClickAsync((float)hx, (float)hy);
        await Expect(page.Locator("#last-sort")).ToHaveTextAsync("name:Ascending");

        // Sorting resets the scroll and pulls a new window; the active cell text updates when the
        // refreshed window lands, so waiting on it proves the sorted rows arrived.
        geometry = await GeometryAsync(page);
        var (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.ClickAsync((float)x, (float)y);
        await WaitActiveAsync(page, "Row 01", "2");

        await page.Mouse.ClickAsync((float)hx, (float)hy);
        await Expect(page.Locator("#last-sort")).ToHaveTextAsync("name:Descending");
        geometry = await GeometryAsync(page);
        (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.ClickAsync((float)x, (float)y);
        await WaitActiveAsync(page, "Row 60", "2");
    }

    [Fact]
    public async Task FilterFieldNarrowsRowsAndUpdatesTheWindow()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        var nameCell = FilterFor(geometry, 1);
        var input = page.Locator("#canvas-grid .flare-canvas-grid__filter-cell[data-flare-cgd-col=\"1\"] input");
        await input.FillAsync("Row 0");
        await Expect(page.Locator("#last-filter")).ToHaveTextAsync("name:Row 0");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-scroller]")).ToHaveAttributeAsync("aria-rowcount", "9");

        geometry = await GeometryAsync(page);
        var (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.ClickAsync((float)x, (float)y);
        await WaitActiveAsync(page, "Row 09", "2");
    }

    [Fact]
    public async Task DoubleClickEditsACellThroughTheTypedOverlayEditor()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        var (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.DblClickAsync((float)x, (float)y);

        var editor = page.Locator("#canvas-grid [data-flare-cgd-editor-cell] input");
        await Expect(editor).ToBeVisibleAsync();
        Assert.Equal("Row 60", await editor.InputValueAsync());
        await editor.FillAsync("Changed");
        await editor.PressAsync("Enter");

        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("name=Changed (Row 60->Changed)");
        // Enter commits and moves the cell editor to the next row's same column.
        var nextEditor = page.Locator("#canvas-grid [data-flare-cgd-editor-cell][data-flare-cgd-edit-row=\"1\"] input");
        await Expect(nextEditor).ToBeVisibleAsync();
        await nextEditor.PressAsync("Escape");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await page.Keyboard.PressAsync("ArrowUp");
        await WaitActiveAsync(page, "Changed", "2");
    }

    [Fact]
    public async Task ClickingAnotherCellCommitsTheOpenCellEditorAndKeepsTheNewSelection()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        var (x, y) = CellPoint(geometry, 1, 0);
        await page.Mouse.DblClickAsync((float)x, (float)y);
        var editor = page.Locator("#canvas-grid [data-flare-cgd-editor-cell] input");
        await Expect(editor).ToBeVisibleAsync();
        await editor.FillAsync("Blurred");

        var (x2, y2) = CellPoint(geometry, 1, 2);
        await page.Mouse.ClickAsync((float)x2, (float)y2);

        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("name=Blurred (Row 60->Blurred)");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await WaitActiveAsync(page, "Row 58", "4");
    }

    [Fact]
    public async Task DraggingTheHeaderHandleResizesTheColumn()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        var before = FilterFor(geometry, 1);
        var y = before.Top - geometry.HeaderHeight / 2;
        var handleX = before.Left + before.Width - 1;

        await page.Mouse.MoveAsync((float)handleX, (float)y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync((float)(handleX + 40), (float)y, new() { Steps = 4 });
        await page.Mouse.UpAsync();

        await page.WaitForFunctionAsync(
            "() => { const f = document.querySelector('#canvas-grid .flare-canvas-grid__filter-cell[data-flare-cgd-col=\"1\"]');" +
            " return f && Math.abs(f.getBoundingClientRect().width - 220) < 2; }");
        geometry = await GeometryAsync(page);
        var after = FilterFor(geometry, 1);
        Assert.InRange(after.Width, 219, 221);
        // The next column moved right by the same drag distance.
        var role = FilterFor(geometry, 2);
        Assert.Equal(before.Left + before.Width + 40, role.Left, 1);
    }

    [Fact]
    public async Task LargeScrollKeepsTheWindowAndOffersCells()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var geometry = await GeometryAsync(page);
        Assert.True(geometry.ScrollHeight > 1500);

        // Scroll down 20 rows and right past the Name column; the visible top row must arrive.
        await page.EvaluateAsync(
            "() => { const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]'); s.scrollTop = 20 * " +
            "parseFloat(document.querySelector('#canvas-grid [data-probe=\"rowNormal\"]').getBoundingClientRect().height); }");
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollTop > 100");
        geometry = await GeometryAsync(page);
        var role = FilterFor(geometry, 2);
        var y = role.Top + role.Height + geometry.RowHeight / 2;
        await page.Mouse.ClickAsync((float)(role.Left + role.Width / 2), (float)y);
        await WaitActiveAsync(page, "Editor", null);
    }

    [Fact]
    public async Task LargeDataSet_ReachesFarRowsAndTheRightmostColumn()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-large", waitFilters: false);
        await using var _ = context;

        var scroller = page.Locator("#canvas-grid [data-flare-cgd-scroller]");
        Assert.Equal("200000", await scroller.GetAttributeAsync("aria-rowcount"));

        var metricsJson = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const s = host.querySelector('[data-flare-cgd-scroller]');
                const r = s.getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const rh = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                return JSON.stringify({ left: r.left, top: r.top, cw: s.clientWidth, sh: s.scrollHeight, th, rh });
            }
            """);
        using var metrics = System.Text.Json.JsonDocument.Parse(metricsJson);
        var m = metrics.RootElement;
        double left = m.GetProperty("left").GetDouble();
        double top = m.GetProperty("top").GetDouble();
        double clientWidth = m.GetProperty("cw").GetDouble();
        double rowHeight = m.GetProperty("rh").GetDouble();
        double headerHeight = m.GetProperty("th").GetDouble();
        Assert.True(m.GetProperty("sh").GetDouble() > 5_000_000);

        await page.EvaluateAsync(
            "top => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollTop = top; }",
            150_000 * rowHeight);
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollTop > 1000000");

        // Column 1 starts right after the 60px frozen ordinal column and is 120px wide.
        await page.Mouse.ClickAsync((float)(left + 120), (float)(top + headerHeight + rowHeight / 2));
        await WaitActiveAsync(page, "150001:0", "150002");

        await page.EvaluateAsync(
            "() => { const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]'); s.scrollLeft = s.scrollWidth; }");
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft > 1000");
        await page.Mouse.ClickAsync((float)(left + clientWidth - 8), (float)(top + headerHeight + rowHeight / 2));
        await WaitActiveAsync(page, "150001:38", "150002");
    }

    [Fact]
    public async Task ProbeResolvesTheSameTokensAsTheDomGrid()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#reference-grid tbody td')).borderBottomStyle !== 'none'");
        var styles = await page.EvaluateAsync<string>("""
            () => {
                const probe = document.querySelector('#canvas-grid [data-flare-cgd-probe]');
                const ref = document.querySelector('#reference-grid');
                const probeTh = probe.querySelector('[data-probe="th"]');
                const refTh = ref.querySelector('thead th.flare-datagrid__th');
                const probeTd = probe.querySelector('[data-probe="cell"]');
                const refTd = ref.querySelector('tbody td.flare-datagrid__td');
                const cs = getComputedStyle;
                return JSON.stringify({
                    probeThH: probeTh.getBoundingClientRect().height,
                    refThH: refTh.getBoundingClientRect().height,
                    probeFont: cs(probeTd).fontSize,
                    refFont: cs(refTd).fontSize,
                    probeThBg: cs(probeTh).backgroundColor,
                    refThBg: cs(refTh).backgroundColor,
                    probeTdColor: cs(probeTd).color,
                    refTdColor: cs(refTd).color,
                    probePadL: cs(probeTd).paddingLeft,
                    refPadL: cs(refTd).paddingLeft,
                });
            }
            """);
        using var document = System.Text.Json.JsonDocument.Parse(styles);
        var root = document.RootElement;
        double Get(string name) => root.GetProperty(name).GetDouble();
        string GetString(string name) => root.GetProperty(name).GetString() ?? "";

        Assert.Equal(Get("refThH"), Get("probeThH"), 1);
        Assert.Equal(GetString("refFont"), GetString("probeFont"));
        Assert.Equal(GetString("refThBg"), GetString("probeThBg"));
        Assert.Equal(GetString("refTdColor"), GetString("probeTdColor"));
        Assert.Equal(GetString("refPadL"), GetString("probePadL"));
    }
}
