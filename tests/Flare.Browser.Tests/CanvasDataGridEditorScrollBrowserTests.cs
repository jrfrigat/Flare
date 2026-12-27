using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Scrolling a canvas grid while an overlay editor is open: the editor is clipped with the cell and
/// keeps DOM focus, it does not commit or close through blur, and scrolling back restores it intact.
/// </summary>
public sealed class CanvasDataGridEditorScrollBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private sealed record Metrics(double Left, double Top, double HeaderHeight, double FilterHeight, double RowHeight);

    private sealed record EditorState(bool Exists, string Visibility, string ClipPath, bool Focused);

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

    private static (double X, double Y) CellPoint(Metrics metrics, int columnLeft, int columnWidth, int row)
        => (metrics.Left + columnLeft + columnWidth / 2.0,
            metrics.Top + metrics.HeaderHeight + metrics.FilterHeight + row * metrics.RowHeight + metrics.RowHeight / 2.0);

    private static string CelSelector(int row, int col)
        => $"#canvas-grid [data-flare-cgd-editor-cell][data-flare-cgd-edit-row=\"{row}\"][data-flare-cgd-edit-col=\"{col}\"]";

    private static async Task<EditorState> EditorStateAsync(IPage page, int row, int col)
    {
        var json = await page.EvaluateAsync<string>("""
            ([row, col]) => {
                const cell = document.querySelector(
                    '#canvas-grid [data-flare-cgd-editor-cell][data-flare-cgd-edit-row="' + row + '"][data-flare-cgd-edit-col="' + col + '"]');
                if (!cell) return JSON.stringify({ exists: false, visibility: '', clipPath: '', focused: false });
                const control = cell.querySelector('input:not([type="hidden"]), textarea, select, [role="combobox"]');
                const cs = getComputedStyle(cell);
                return JSON.stringify({
                    exists: true,
                    visibility: cs.visibility,
                    clipPath: cs.clipPath || '',
                    focused: !!control && document.activeElement === control,
                });
            }
            """, new object[] { row, col });
        return System.Text.Json.JsonSerializer.Deserialize<EditorState>(json, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        })!;
    }

    private static async Task<EditorState> WaitEditorStateAsync(IPage page, int row, int col, Func<EditorState, bool> predicate, string description)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        EditorState state;
        do
        {
            state = await EditorStateAsync(page, row, col);
            if (predicate(state)) return state;
            await Task.Delay(50);
        }
        while (DateTime.UtcNow < deadline);
        Assert.Fail($"Timed out waiting for {description}: exists={state.Exists}, visibility={state.Visibility}, clipPath={state.ClipPath}, focused={state.Focused}.");
        return state;
    }

    private static async Task NextFramesAsync(IPage page)
        => await page.EvaluateAsync("() => new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)))");

    private static async Task SetScrollTopAsync(IPage page, double value)
    {
        await page.EvaluateAsync(
            "(v) => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollTop = v; }", value);
        await NextFramesAsync(page);
    }

    [Fact]
    public async Task CellEditorKeepsFocusAndDoesNotCommitWhenScrolledOutVertically()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        var input = page.Locator(CelSelector(0, 1) + " input");
        await Expect(input).ToBeVisibleAsync();
        await WaitEditorStateAsync(page, 0, 1, s => s.Focused, "the editor to take focus");
        await input.FillAsync("Keep me");

        // Scroll the edited row above the body: the editor is clipped, stays focused and does not commit.
        await SetScrollTopAsync(page, 200);
        var clipped = await WaitEditorStateAsync(page, 0, 1,
            s => s.ClipPath.StartsWith("inset(", StringComparison.Ordinal), "the scrolled-out editor to be clipped");
        Assert.Equal("visible", clipped.Visibility);
        Assert.True(clipped.Focused, "Scrolling the edited row out of view must not blur the editor.");
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");

        // Scroll back: the same editor is visible and focused, with the typed text intact.
        await SetScrollTopAsync(page, 0);
        await Expect(input).ToBeVisibleAsync();
        var restored = await WaitEditorStateAsync(page, 0, 1, s => s.Focused && s.ClipPath == "none", "the editor to return unclipped");
        Assert.Equal("visible", restored.Visibility);
        Assert.Equal("Keep me", await input.InputValueAsync());
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");

        // Escape cancels the edit: nothing was committed by the scroll.
        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");
    }

    [Fact]
    public async Task CellEditorKeepsFocusAndDoesNotCommitWhenScrolledUnderAFrozenColumn()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        var input = page.Locator(CelSelector(0, 1) + " input");
        await Expect(input).ToBeVisibleAsync();
        await WaitEditorStateAsync(page, 0, 1, s => s.Focused, "the editor to take focus");
        await input.FillAsync("Under frozen");

        // Narrow the grid so the columns overflow horizontally, then scroll Name partly under the
        // frozen # column: the visible part keeps focus and is clipped on the left.
        await page.EvaluateAsync("() => { document.querySelector('#canvas-grid').style.inlineSize = '220px'; }");
        await page.WaitForFunctionAsync(
            "() => { const c = document.querySelector('#canvas-grid [data-flare-cgd-canvas]'); return c && c.getBoundingClientRect().width < 260; }");
        await NextFramesAsync(page);
        await page.EvaluateAsync(
            "() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 150; }");
        await NextFramesAsync(page);
        var partial = await WaitEditorStateAsync(page, 0, 1,
            s => s.ClipPath.StartsWith("inset(", StringComparison.Ordinal) && s.ClipPath.Contains("150px"),
            "the editor to clip under the frozen column");
        Assert.Equal("visible", partial.Visibility);
        Assert.True(partial.Focused, "Scrolling the edited cell under a frozen column must not blur the editor.");
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");

        // Scroll further so the cell is fully hidden by the frozen column: still the same focused editor.
        await page.EvaluateAsync(
            "() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 300; }");
        await NextFramesAsync(page);
        var hidden = await WaitEditorStateAsync(page, 0, 1, s => s.ClipPath.Contains("100%"), "the fully clipped editor");
        Assert.Equal("visible", hidden.Visibility);
        Assert.True(hidden.Focused, "A fully clipped editor must keep focus.");
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");

        // Restore the layout: the editor comes back unclipped, focused and with its typed text.
        await page.EvaluateAsync(
            "() => { const s = document.querySelector('#canvas-grid [data-flare-cgd-scroller]'); s.scrollLeft = 0; document.querySelector('#canvas-grid').style.inlineSize = '600px'; }");
        await Expect(input).ToBeVisibleAsync();
        var restored = await WaitEditorStateAsync(page, 0, 1, s => s.Focused && s.ClipPath == "none", "the editor to return unclipped");
        Assert.Equal("visible", restored.Visibility);
        Assert.Equal("Under frozen", await input.InputValueAsync());
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");

        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await Expect(page.Locator("#last-edit")).ToHaveTextAsync("");
    }

    [Fact]
    public async Task InlineEditorKeepsFocusAndDoesNotSaveWhenScrolledOut()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-inline");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(3);
        var input = page.Locator(CelSelector(0, 1) + " input");
        await WaitEditorStateAsync(page, 0, 1, s => s.Focused, "the inline editor to take focus");
        await input.FillAsync("Keep inline");

        await SetScrollTopAsync(page, 200);
        var clipped = await WaitEditorStateAsync(page, 0, 1,
            s => s.ClipPath.StartsWith("inset(", StringComparison.Ordinal), "the inline editor to be clipped");
        Assert.Equal("visible", clipped.Visibility);
        Assert.True(clipped.Focused, "Scrolling an inline row out of view must not blur its editor.");
        await Expect(page.Locator("#last-row")).ToHaveTextAsync("");

        await SetScrollTopAsync(page, 0);
        await Expect(input).ToBeVisibleAsync();
        var restored = await WaitEditorStateAsync(page, 0, 1, s => s.Focused && s.ClipPath == "none", "the inline editor to return unclipped");
        Assert.Equal("visible", restored.Visibility);
        Assert.Equal("Keep inline", await input.InputValueAsync());
        await Expect(page.Locator("#last-row")).ToHaveTextAsync("");

        await page.Locator("#canvas-grid .flare-canvas-grid__editor-bar button").First.ClickAsync();
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await Expect(page.Locator("#last-row")).ToHaveTextAsync("cancelled:30");
    }

    [Fact]
    public async Task BatchEditorKeepsFocusAndDoesNotSaveWhenScrolledOut()
    {
        var (context, page) = await OpenAsync("/canvas-datagrid-batch");
        await using var _ = context;

        var metrics = await MetricsAsync(page);
        var point = CellPoint(metrics, 56, 180, 0);
        await page.Mouse.DblClickAsync((float)point.X, (float)point.Y);
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(3);
        var input = page.Locator(CelSelector(0, 1) + " input");
        await WaitEditorStateAsync(page, 0, 1, s => s.Focused, "the batch editor to take focus");
        await input.FillAsync("Keep batch");

        await SetScrollTopAsync(page, 200);
        var clipped = await WaitEditorStateAsync(page, 0, 1,
            s => s.ClipPath.StartsWith("inset(", StringComparison.Ordinal), "the batch editor to be clipped");
        Assert.Equal("visible", clipped.Visibility);
        Assert.True(clipped.Focused, "Scrolling a batch row out of view must not blur its editor.");
        await Expect(page.Locator("#last-batch")).ToHaveTextAsync("");

        await SetScrollTopAsync(page, 0);
        await Expect(input).ToBeVisibleAsync();
        var restored = await WaitEditorStateAsync(page, 0, 1, s => s.Focused && s.ClipPath == "none", "the batch editor to return unclipped");
        Assert.Equal("visible", restored.Visibility);
        Assert.Equal("Keep batch", await input.InputValueAsync());
        await Expect(page.Locator("#last-batch")).ToHaveTextAsync("");

        await page.Locator("#canvas-grid [data-flare-cgd-batch-bar] button").First.ClickAsync();
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-editor-cell]")).ToHaveCountAsync(0);
        await Expect(page.Locator("#last-batch")).ToHaveTextAsync("cancelled");
    }
}
