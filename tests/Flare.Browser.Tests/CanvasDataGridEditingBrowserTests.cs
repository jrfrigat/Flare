using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Inline, batch and cell editing in a real browser: double-click opens typed Flare editors
/// positioned over the drawn cells, the underlying canvas stops drawing the old cell content, the
/// edited row carries the theme's editing background, the row actions and the batch toolbar save or
/// cancel through the grid callbacks, and the refreshed window shows the written values.
/// </summary>
public sealed class CanvasDataGridEditingBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record Metrics(double Left, double Top, double HeaderHeight, double FilterHeight, double RowHeight);

    // What the canvas paints inside one body cell: the modal colour (the cell background) and how
    // many pixels differ from it (text or icon ink). ProbeBackground is the resolved editing-row
    // colour of the hidden probe cell, when the probe carries it.
    private sealed record CellInk(int Ink, int Total, int[] Background, int[]? ProbeBackground, bool ProbeRowEditing);

    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync(string route)
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}{route}");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            "() => { const c = document.querySelector('#canvas-grid [data-flare-cgd-canvas]');" +
            " const s = document.querySelector('#canvas-grid [data-flare-cgd-spacer]');" +
            " return c && c.width > 50 && c.height > 50 && s.style.height !== ''; }");
        return (context, page);
    }

    private static async Task<Metrics> MetricsAsync(IPage page)
    {
        var json = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const r = scroller.getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const rh = host.querySelector('[data-probe="rowNormal"]').getBoundingClientRect().height;
                const filters = host.querySelector('[data-flare-cgd-filters]');
                const cells = filters ? [...filters.children] : [];
                const fh = cells.length > 0 ? Math.max(...cells.map((c) => c.offsetHeight || 0)) : 0;
                return JSON.stringify({ left: r.left, top: r.top, headerHeight: th, filterHeight: fh, rowHeight: rh });
            }
            """);
        return System.Text.Json.JsonSerializer.Deserialize<Metrics>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    // Column offsets in the edit screens: # 56px, Name 180px, Role 130px, Score 100px.
    private static (double X, double Y) CellPoint(Metrics metrics, int columnLeft, int columnWidth, int row)
        => (metrics.Left + columnLeft + columnWidth / 2.0,
            metrics.Top + metrics.HeaderHeight + metrics.FilterHeight + row * metrics.RowHeight + metrics.RowHeight / 2.0);

    private static async Task<CellInk> CellInkAsync(IPage page, Metrics metrics, int columnLeft, int columnWidth, int row)
    {
        var left = metrics.Left + columnLeft;
        var top = metrics.Top + metrics.HeaderHeight + metrics.FilterHeight + row * metrics.RowHeight;
        var json = await page.EvaluateAsync<string>("""
            ([left, top, width, height]) => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const canvas = host.querySelector('[data-flare-cgd-canvas]');
                const rect = canvas.getBoundingClientRect();
                const dpr = canvas.width / parseFloat(canvas.style.width);
                const pad = 5;
                let x = Math.max(0, Math.round((left - rect.left + pad) * dpr));
                let y = Math.max(0, Math.round((top - rect.top + pad) * dpr));
                let w = Math.max(0, Math.round((width - 2 * pad) * dpr));
                let h = Math.max(0, Math.round((height - 2 * pad) * dpr));
                if (x + w > canvas.width) w = canvas.width - x;
                if (y + h > canvas.height) h = canvas.height - y;
                if (w <= 0 || h <= 0) {
                    return JSON.stringify({ ink: 0, total: 0, background: [0, 0, 0], probeBackground: null, probeRowEditing: false });
                }
                const data = canvas.getContext('2d').getImageData(x, y, w, h).data;
                const counts = new Map();
                const total = w * h;
                for (let i = 0; i < data.length; i += 4) {
                    const key = (data[i] << 16) | (data[i + 1] << 8) | data[i + 2];
                    counts.set(key, (counts.get(key) || 0) + 1);
                }
                let bg = 0;
                let bgCount = -1;
                for (const [key, count] of counts) if (count > bgCount) { bgCount = count; bg = key; }
                const parseColor = (s) => {
                    if (!s) return null;
                    let m = /^rgba?\(([^)]+)\)$/.exec(s.trim());
                    if (m) {
                        const p = m[1].split(/[ ,\/]+/).filter(Boolean).map(Number);
                        return [Math.round(p[0]), Math.round(p[1]), Math.round(p[2]), p.length > 3 ? p[3] : 1];
                    }
                    m = /^color\(srgb\s+([\d.]+)\s+([\d.]+)\s+([\d.]+)(?:\s*\/\s*([\d.]+))?\)$/.exec(s.trim());
                    if (m) return [Math.round(Number(m[1]) * 255), Math.round(Number(m[2]) * 255), Math.round(Number(m[3]) * 255), m[4] === undefined ? 1 : Number(m[4])];
                    return null;
                };
                const probe = host.querySelector('[data-probe="rowEditing"]');
                const probeBackground = probe ? parseColor(getComputedStyle(probe).backgroundColor) : null;
                const probeRowEditing = !!(probe && probe.closest('tr') && probe.closest('tr').classList.contains('flare-datagrid__row--editing'));
                return JSON.stringify({
                    ink: total - bgCount,
                    total,
                    background: [(bg >> 16) & 255, (bg >> 8) & 255, bg & 255],
                    probeBackground,
                    probeRowEditing,
                });
            }
            """, new object[] { left, top, (double)columnWidth, metrics.RowHeight });
        return System.Text.Json.JsonSerializer.Deserialize<CellInk>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    private static async Task<CellInk> WaitForInkAsync(IPage page, Metrics metrics, int columnLeft, int columnWidth, int row, bool expectInk)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        var ink = await CellInkAsync(page, metrics, columnLeft, columnWidth, row);
        while ((ink.Ink > 20) != expectInk && DateTime.UtcNow < deadline)
        {
            await Task.Delay(50);
            ink = await CellInkAsync(page, metrics, columnLeft, columnWidth, row);
        }
        Assert.True((ink.Ink > 20) == expectInk,
            $"Expected {(expectInk ? "cell ink" : "no cell ink")} in cell [{columnLeft}..{columnLeft + columnWidth}, row {row}], "
            + $"but measured {ink.Ink} of {ink.Total} pixels.");
        return ink;
    }

    private static string CellSelector(int row, int col)
        => $"#canvas-grid [data-flare-cgd-editor-cell][data-flare-cgd-edit-row=\"{row}\"][data-flare-cgd-edit-col=\"{col}\"]";

    private static async Task WaitActiveTextAsync(IPage page, string text)
    {
        var wanted = System.Text.Json.JsonSerializer.Serialize(text);
        await page.WaitForFunctionAsync(
            $"() => {{ const el = document.querySelector('#canvas-grid [data-flare-cgd-active]'); return el && el.textContent === {wanted}; }}");
    }

    [Fact]
    public async Task InlineRowEditOpensAlignedEditorsSavesValuesAndCanBeCancelled()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-inline");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        // Rows are descending: row 0 is Row 30, in the Name column (56..236px).
        var namePoint = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)namePoint.X, (float)namePoint.Y);

        var editors = page.Locator("#canvas-grid [data-flare-cgd-editor-cell]");
        await Expect(editors).ToHaveCountAsync(3);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-bar]")).ToBeVisibleAsync();
        // The renderer positions the overlay editors on its next paint after Blazor inserts them.
        await page.WaitForFunctionAsync("""
            sel => { const el = document.querySelector(sel);
                return !!el && el.style.left !== '' && el.style.width !== '' && el.style.visibility === 'visible'; }
            """, CellSelector(0, 1));

        var firstBox = await page.Locator(CellSelector(0, 1)).BoundingBoxAsync();
        Assert.NotNull(firstBox);
        Assert.InRange(firstBox!.X, metrics.Left + 54, metrics.Left + 58);
        Assert.InRange(firstBox.Y, metrics.Top + metrics.HeaderHeight - 2, metrics.Top + metrics.HeaderHeight + 2);
        Assert.InRange(firstBox.Width, 178, 182);
        Assert.InRange(firstBox.Height, metrics.RowHeight - 2, metrics.RowHeight + 2);

        await page.Locator(CellSelector(0, 1) + " input").FillAsync("Edited");
        await page.Locator(CellSelector(0, 2) + " input").FillAsync("Lead");
        await page.Locator(CellSelector(0, 3) + " input").FillAsync("42");
        await page.Locator("#canvas-grid .flare-canvas-grid__editor-bar button").Last.ClickAsync();

        await Expect(page.Locator("#last-row")).ToHaveTextAsync("saved:30:Edited:Lead:42");
        await Expect(editors).ToHaveCountAsync(0);

        await page.Mouse.ClickAsync((float)namePoint.X, (float)namePoint.Y);
        await WaitActiveTextAsync(page, "Edited");

        // Cancelling keeps the saved values.
        await page.Mouse.DblClickAsync((float)namePoint.X, (float)namePoint.Y);
        await Expect(page.Locator(CellSelector(0, 1) + " input")).ToHaveValueAsync("Edited");
        await page.Locator(CellSelector(0, 1) + " input").FillAsync("Discarded");
        await page.Locator("#canvas-grid .flare-canvas-grid__editor-bar button").First.ClickAsync();

        await Expect(page.Locator("#last-row")).ToHaveTextAsync("cancelled:30");
        await Expect(editors).ToHaveCountAsync(0);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-bar]")).ToHaveCountAsync(0);
        await page.Mouse.ClickAsync((float)namePoint.X, (float)namePoint.Y);
        await WaitActiveTextAsync(page, "Edited");
    }

    [Fact]
    public async Task BatchEditSavesSeveralRowsTogether()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-batch");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var nameRow0 = CellPoint(metrics, 56, 180, 0);
        var nameRow2 = CellPoint(metrics, 56, 180, 2);
        await page.Mouse.DblClickAsync((float)nameRow0.X, (float)nameRow0.Y);
        await page.Mouse.DblClickAsync((float)nameRow2.X, (float)nameRow2.Y);

        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(6);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-batch-bar]")).ToBeVisibleAsync();
        await Expect(page.Locator("#canvas-grid .flare-canvas-grid__batch-count")).ToContainTextAsync("2");

        await page.Locator(CellSelector(0, 1) + " input").FillAsync("Alpha");
        await page.Locator(CellSelector(2, 1) + " input").FillAsync("Gamma");
        await page.Locator("#canvas-grid [data-flare-cgd-batch-bar] button").Last.ClickAsync();

        await Expect(page.Locator("#last-batch")).ToHaveTextAsync("saved:28=Gamma;30=Alpha");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-batch-bar]")).ToHaveCountAsync(0);

        await page.Mouse.ClickAsync((float)nameRow0.X, (float)nameRow0.Y);
        await WaitActiveTextAsync(page, "Alpha");
    }

    [Fact]
    public async Task BatchEditCanRemoveARowAndCancelTheRest()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-batch");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var nameRow0 = CellPoint(metrics, 56, 180, 0);
        var nameRow1 = CellPoint(metrics, 56, 180, 1);
        await page.Mouse.DblClickAsync((float)nameRow0.X, (float)nameRow0.Y);
        await page.Mouse.DblClickAsync((float)nameRow1.X, (float)nameRow1.Y);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(6);

        // The per-row close action sits after the last column, like the DOM grid's actions column;
        // the next frame widens the scroll extent by the action slot, then scrolling to the end
        // reveals it, and it removes only that row from the batch.
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollWidth > 500");
        await page.EvaluateAsync(
            "() => { const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]'); s.scrollLeft = s.scrollWidth; }");
        var close = page.Locator("#canvas-grid [data-flare-cgd-edit-actions] button").First;
        await Expect(close).ToBeVisibleAsync();
        await close.ClickAsync();
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(3);
        await Expect(page.Locator("#canvas-grid .flare-canvas-grid__batch-count")).ToContainTextAsync("1");
        await page.EvaluateAsync(
            "() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 0; }");

        await page.Locator(CellSelector(1, 1) + " input").FillAsync("Bad");
        await page.Locator("#canvas-grid [data-flare-cgd-batch-bar] button").First.ClickAsync();
        await Expect(page.Locator("#last-batch")).ToHaveTextAsync("cancelled");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);

        await page.Mouse.ClickAsync((float)nameRow1.X, (float)nameRow1.Y);
        await WaitActiveTextAsync(page, "Row 29");
    }

    [Fact]
    public async Task CellEditorHidesTheOldCellContentOnCanvas()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var before = await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: true);
        Assert.True(before.Ink > 20);

        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        var editor = page.Locator(CellSelector(0, 1) + " input");
        await Expect(editor).ToBeVisibleAsync();

        await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: false);
        // A neighbouring cell without an editor keeps drawing its text.
        await WaitForInkAsync(page, metrics, 236, 140, 0, expectInk: true);

        // Scrolling redraws the grid each frame; the mask stays in sync and the editor stays open.
        await page.EvaluateAsync("""
            async () => {
                const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]');
                s.scrollTop = 10;
                await new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));
                s.scrollTop = 0;
                await new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));
            }
            """);
        await Expect(editor).ToBeVisibleAsync();
        await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: false);

        // Enter commits and moves the editor to the next row; the mask follows the new cell.
        await editor.PressAsync("Enter");
        await Expect(page.Locator(CellSelector(1, 1) + " input")).ToBeVisibleAsync();
        await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: true);
        await WaitForInkAsync(page, metrics, 56, 180, 1, expectInk: false);

        // Escape closes the editor; the canvas draws the cell content again.
        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await WaitForInkAsync(page, metrics, 56, 180, 1, expectInk: true);
    }

    [Fact]
    public async Task InlineRowEditorHidesRowContentAndPaintsTheEditingRowBackground()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-inline");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var normalRow = await WaitForInkAsync(page, metrics, 56, 180, 1, expectInk: true);

        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(3);

        // Every editable cell of the edited row loses its old content (text and number editors).
        var name = await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: false);
        await WaitForInkAsync(page, metrics, 236, 130, 0, expectInk: false);
        await WaitForInkAsync(page, metrics, 366, 100, 0, expectInk: false);
        // The frozen # column is not editable and keeps its number, on the same editing-row background.
        var idEdited = await WaitForInkAsync(page, metrics, 0, 56, 0, expectInk: true);

        // The edited row carries the theme's editing-row background, unlike the row next to it.
        Assert.NotEqual(normalRow.Background, name.Background);
        Assert.Equal(name.Background, idEdited.Background);
        Assert.True(name.ProbeRowEditing, "The probe must wear the DataGrid editing-row class.");
        Assert.NotNull(name.ProbeBackground);
        Assert.Equal(1, name.ProbeBackground![3]);
        Assert.Equal(name.Background, name.ProbeBackground.Take(3).ToArray());

        // Cancel restores the row text and its normal background.
        await page.Locator("#canvas-grid .flare-canvas-grid__editor-bar button").First.ClickAsync();
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        var restored = await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: true);
        Assert.Equal(normalRow.Background, restored.Background);
    }

    [Fact]
    public async Task BatchEditorsHideOldContentOnEveryEditedRow()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-batch");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var normalRow = await WaitForInkAsync(page, metrics, 56, 180, 1, expectInk: true);

        var row0 = CellPoint(metrics, 56, 180, 0);
        var row2 = CellPoint(metrics, 56, 180, 2);
        await page.Mouse.DblClickAsync((float)row0.X, (float)row0.Y);
        await page.Mouse.DblClickAsync((float)row2.X, (float)row2.Y);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(6);

        var edited0 = await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: false);
        var edited2 = await WaitForInkAsync(page, metrics, 56, 180, 2, expectInk: false);
        Assert.NotEqual(normalRow.Background, edited0.Background);
        Assert.Equal(edited0.Background, edited2.Background);
        // The row between the two edited ones stays untouched; the frozen # column keeps its number.
        await WaitForInkAsync(page, metrics, 56, 180, 1, expectInk: true);
        await WaitForInkAsync(page, metrics, 0, 56, 0, expectInk: true);

        await page.Locator("#canvas-grid [data-flare-cgd-batch-bar] button").First.ClickAsync();
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await WaitForInkAsync(page, metrics, 56, 180, 0, expectInk: true);
        await WaitForInkAsync(page, metrics, 56, 180, 2, expectInk: true);
    }
}
