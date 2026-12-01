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
    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/popover-resize");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.Locator("#popover-anchor").ClickAsync();
        return (context, page);
    }

    private static ILocator Paper(IPage page) => page.Locator($".{Popover.Paper}");

    private static ILocator Grip(IPage page) => Paper(page).Locator($".{Popover.Resizer}");

    [Fact]
    public async Task Grip_GrowsThePanel_AndKeepsItOpen()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        var grip = Grip(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(grip).ToBeVisibleAsync();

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
        await page.WaitForTimeoutAsync(300);

        await Expect(paper).ToBeVisibleAsync(); // the drag is not an outside click
        var after = await paper.BoundingBoxAsync();
        Assert.NotNull(after);
        Assert.True(after!.Width > before!.Width + 80, $"width {before.Width} -> {after.Width}");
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

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await grip.FocusAsync();
        for (var i = 0; i < 5; i++) await page.Keyboard.PressAsync("ArrowRight");
        for (var i = 0; i < 3; i++) await page.Keyboard.PressAsync("ArrowDown");
        await page.WaitForTimeoutAsync(300);

        var after = await paper.BoundingBoxAsync();
        Assert.NotNull(after);
        Assert.True(after!.Width >= before!.Width + 70, $"width {before.Width} -> {after.Width}");
        Assert.True(after.Height >= before.Height + 40, $"height {before.Height} -> {after.Height}");
    }

    [Fact]
    public async Task APlacementAfterTheResize_KeepsTheChosenWidth()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;
        var paper = Paper(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 10; i++) await page.Keyboard.PressAsync("ArrowRight");
        await page.WaitForTimeoutAsync(250);
        var resized = await paper.BoundingBoxAsync();
        Assert.NotNull(resized);
        Assert.True(resized!.Width >= before!.Width + 100,
            $"the keyboard did not widen the panel: {before.Width} -> {resized.Width}");

        // A window resize re-runs placement; MatchAnchorWidth must not rewrite the user's width.
        await page.SetViewportSizeAsync(980, 760);
        await page.WaitForTimeoutAsync(400);
        var replacied = await paper.BoundingBoxAsync();
        Assert.NotNull(replacied);
        Assert.InRange(replacied!.Width, resized!.Width - 2, resized.Width + 2);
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

        var before = await paper.BoundingBoxAsync();
        Assert.NotNull(before);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 4; i++) await page.Keyboard.PressAsync("ArrowRight");
        await page.WaitForTimeoutAsync(200);
        var first = await paper.BoundingBoxAsync();
        Assert.NotNull(first);
        Assert.True(first!.Width > before!.Width + 30, $"the first open did not resize: {before.Width} -> {first.Width}");

        await page.Keyboard.PressAsync("Escape");
        await Expect(paper).ToHaveCountAsync(0);
        await page.Locator("#popover-anchor").ClickAsync();
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(Grip(page)).ToBeVisibleAsync();

        var reopened = await paper.BoundingBoxAsync();
        Assert.NotNull(reopened);
        await Grip(page).FocusAsync();
        for (var i = 0; i < 4; i++) await page.Keyboard.PressAsync("ArrowRight");
        await page.WaitForTimeoutAsync(200);
        var second = await paper.BoundingBoxAsync();
        Assert.NotNull(second);
        Assert.True(second!.Width > reopened!.Width + 30,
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
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.Locator("#popover-anchor-capped").ClickAsync();
        var paper = Paper(page);
        await Expect(paper).ToHaveAttributeAsync("data-flare-placed", "");

        var handle = await Grip(page).BoundingBoxAsync();
        Assert.NotNull(handle);
        var x = handle!.X + handle.Width / 2;
        var y = handle.Y + handle.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x + 500, y, new() { Steps = 12 });
        await page.Mouse.UpAsync();
        await page.WaitForTimeoutAsync(300);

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
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.Locator("#popover-anchor-plain").ClickAsync();
        await Expect(Paper(page)).ToBeVisibleAsync();
        await Expect(Grip(page)).ToHaveCountAsync(0);
    }
}
