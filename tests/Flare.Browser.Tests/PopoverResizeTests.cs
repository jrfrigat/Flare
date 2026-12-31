using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The opt-in resize grip of FlarePopover: pointer and keyboard resize, viewport clamping, the panel
/// staying anchored and open, and the placement engine not undoing a width the user chose.
/// </summary>
public sealed class PopoverResizeTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static readonly string PaperSelector = $".{Popover.Paper}";
    private static readonly string GripSelector = $".{Popover.Paper} .{Popover.Resizer}";

    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/popover-resize");
        await BrowserReady.WaitAsync(page);
        await page.Locator("#popover-anchor").ClickAsync();
        return (context, page);
    }

    private static ILocator Paper(IPage page) => page.Locator(PaperSelector);

    private static ILocator Grip(IPage page) => Paper(page).Locator($".{Popover.Resizer}");

    private static Task WaitForPaperSizeAsync(IPage page, double width, double height) =>
        page.WaitForFunctionAsync("""
            ([sel, w, h]) => {
                const el = document.querySelector(sel);
                if (!el) return false;
                const r = el.getBoundingClientRect();
                return r.width >= w && r.height >= h;
            }
            """, new object[] { PaperSelector, width, height });

    private static Task WaitForPaperWidthAsync(IPage page, double width) =>
        page.WaitForFunctionAsync("""
            ([sel, w]) => {
                const el = document.querySelector(sel);
                return !!el && el.getBoundingClientRect().width >= w;
            }
            """, new object[] { PaperSelector, width });

    [Fact]
    public async Task Grip_GrowsThePanel_AndKeepsItOpen()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        var grip = Grip(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await Expect(grip).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, GripSelector, "pointerdown");

        var before = await paper.BoundingBoxAsync();
        var handle = await grip.BoundingBoxAsync();
        Assert.NotNull(before);
        Assert.NotNull(handle);
        var x = handle!.X + handle.Width / 2;
        var y = handle.Y + handle.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x + 160, y + 120, new() { Steps = 12 });
        await page.Mouse.UpAsync();
        await WaitForPaperSizeAsync(page, before!.Width + 80d, before.Height + 50d);

        await Expect(paper).ToBeVisibleAsync(); // the drag is not an outside click
        var after = await paper.BoundingBoxAsync();
        Assert.NotNull(after);
        Assert.True(after!.Width > before.Width + 80, $"width {before.Width} -> {after.Width}");
        Assert.True(after.Height > before.Height + 50, $"height {before.Height} -> {after.Height}");
        Assert.True(after.X >= 0 && after.Y >= 0, $"the panel left the top-left corner: {after.X:0.#},{after.Y:0.#}");
        Assert.True(after.X + after.Width <= 1000 - 4, $"the panel left the right edge: {after.X + after.Width:0.#}");
        Assert.True(after.Y + after.Height <= 800 - 4, $"the panel left the bottom edge: {after.Y + after.Height:0.#}");
    }

    [Fact]
    public async Task KeyboardArrows_ResizeTheFocusedGrip()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        var grip = Grip(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await ListenerWait.ForAsync(page, GripSelector, "keydown");

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await grip.FocusAsync();
        await Expect(grip).ToBeFocusedAsync();
        for (var i = 0; i < 5; i++) await page.Keyboard.PressAsync("ArrowRight");
        for (var i = 0; i < 3; i++) await page.Keyboard.PressAsync("ArrowDown");
        await WaitForPaperSizeAsync(page, before!.Width + 70d, before.Height + 40d);

        var after = await paper.BoundingBoxAsync();
        Assert.NotNull(after);
        Assert.True(after!.Width >= before.Width + 70, $"width {before.Width} -> {after.Width}");
        Assert.True(after.Height >= before.Height + 40, $"height {before.Height} -> {after.Height}");
    }

    [Fact]
    public async Task APlacementAfterTheResize_KeepsTheChosenWidth()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await ListenerWait.ForAsync(page, GripSelector, "keydown");

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 10; i++) await page.Keyboard.PressAsync("ArrowRight");
        await WaitForPaperWidthAsync(page, before!.Width + 100d);
        var resized = await paper.BoundingBoxAsync();
        Assert.NotNull(resized);
        Assert.True(resized!.Width >= before.Width + 100,
            $"the keyboard did not widen the panel: {before.Width} -> {resized.Width}");

        // A window resize re-runs placement; MatchAnchorWidth must not rewrite the user's width.
        await page.SetViewportSizeAsync(980, 760);
        await page.WaitForFunctionAsync("""
            ([sel, width, vw, vh]) => {
                const el = document.querySelector(sel);
                if (!el) return false;
                const r = el.getBoundingClientRect();
                return Math.abs(r.width - width) <= 2 && r.x >= -1 && r.y >= -1
                    && r.right <= vw + 1 && r.bottom <= vh + 1;
            }
            """, new object[] { PaperSelector, (double)resized.Width, 980d, 760d });
        var replacied = await paper.BoundingBoxAsync();
        Assert.NotNull(replacied);
        Assert.InRange(replacied!.Width, resized.Width - 2, resized.Width + 2);
        Assert.True(replacied.X >= 0 && replacied.Y >= 0);
        Assert.True(replacied.X + replacied.Width <= 980 - 4);
        Assert.True(replacied.Y + replacied.Height <= 760 - 4);
    }

    [Fact]
    public async Task Reopening_RegistersTheGripAgain()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await ListenerWait.ForAsync(page, GripSelector, "keydown");

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 4; i++) await page.Keyboard.PressAsync("ArrowRight");
        await WaitForPaperWidthAsync(page, before!.Width + 30d);
        var first = await paper.BoundingBoxAsync();
        Assert.NotNull(first);
        Assert.True(first!.Width > before.Width + 30, $"the first open did not resize: {before.Width} -> {first.Width}");

        await page.Keyboard.PressAsync("Escape");
        await Expect(paper).ToHaveCountAsync(0);
        await page.Locator("#popover-anchor").ClickAsync();
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await Expect(Grip(page)).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, GripSelector, "keydown");

        var reopened = await paper.BoundingBoxAsync();
        Assert.NotNull(reopened);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 4; i++) await page.Keyboard.PressAsync("ArrowRight");
        await WaitForPaperWidthAsync(page, reopened!.Width + 30d);
        var second = await paper.BoundingBoxAsync();
        Assert.NotNull(second);
        Assert.True(second!.Width > reopened.Width + 30,
            $"the reopened panel did not resize: {reopened.Width} -> {second.Width}");
    }

    [Fact]
    public async Task MaxWidth_CapsTheResize()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/popover-resize");
        await BrowserReady.WaitAsync(page);
        await page.Locator("#popover-anchor-capped").ClickAsync();
        var paper = Paper(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(paper).Not.ToHaveAttributeAsync("data-flare-popover-pending", string.Empty);
        await ListenerWait.ForAsync(page, GripSelector, "pointerdown");

        var before = await paper.BoundingBoxAsync();
        var handle = await Grip(page).BoundingBoxAsync();
        Assert.NotNull(before);
        Assert.NotNull(handle);
        var x = handle!.X + handle.Width / 2;
        var y = handle.Y + handle.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x + 500, y, new() { Steps = 12 });
        await page.Mouse.UpAsync();
        await WaitForPaperWidthAsync(page, Math.Min(before!.Width + 40d, 300d));

        var resized = await paper.BoundingBoxAsync();
        Assert.NotNull(resized);
        Assert.InRange(resized!.Width, 200, 320 + 1); // MaxWidth is 20rem = 320px
    }

    [Fact]
    public async Task NoGrip_WhenResizableIsOff()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/popover-resize");
        await BrowserReady.WaitAsync(page);
        await page.Locator("#popover-anchor-plain").ClickAsync();
        await Expect(Paper(page)).ToBeVisibleAsync();
        await Expect(Grip(page)).ToHaveCountAsync(0);
    }
}
