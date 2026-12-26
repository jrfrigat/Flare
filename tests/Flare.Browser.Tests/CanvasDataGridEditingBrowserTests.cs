using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Inline and batch editing in a real browser: double-click opens typed Flare editors positioned over
/// the drawn cells, the row actions and the batch toolbar save or cancel through the grid callbacks,
/// and the refreshed window shows the written values.
/// </summary>
public sealed class CanvasDataGridEditingBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record Metrics(double Left, double Top, double HeaderHeight, double RowHeight);

    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync(string route)
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}{route}");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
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
                return JSON.stringify({ left: r.left, top: r.top, headerHeight: th, rowHeight: rh });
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
            metrics.Top + metrics.HeaderHeight + row * metrics.RowHeight + metrics.RowHeight / 2.0);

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
}
