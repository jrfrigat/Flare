using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// FlareTabs reordering: Alt+Arrow moves the focused tab through the JS keyboard module, and the
/// C# fallback keeps the same key working when the module never registers.
/// </summary>
public sealed class TabsReorderTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static async Task WaitForKeyboardAsync(IPage page)
    {
        await page.WaitForFunctionAsync(
            "() => !document.querySelector('[role=tablist]')?.hasAttribute('data-flare-keyboard-fallback')");
    }

    [Fact]
    public async Task AltArrowMovesTheActiveTab()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-fallback");

        await BrowserReady.WaitAsync(page);
        await WaitForKeyboardAsync(page);

        var first = page.GetByRole(AriaRole.Tab, new() { Name = "One", Exact = true });
        await first.FocusAsync();
        await page.Keyboard.PressAsync("Alt+ArrowRight");

        await Expect(first).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(page.Locator("[role=tab]").First).ToHaveAttributeAsync("aria-label", "Two");
        Assert.Equal(new[] { "Two", "One", "Three" }, await page.Locator("[role=tab]").AllTextContentsAsync());
    }

    [Fact]
    public async Task AltArrowStillWorksWhenTheModuleFails()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.RouteAsync("**/flare-ui.js*", route => route.AbortAsync());
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-fallback");

        await BrowserReady.WaitAsync(page);
        await Expect(page.Locator("[role=tablist]")).ToHaveAttributeAsync("data-flare-keyboard-fallback", "true");

        await page.GetByRole(AriaRole.Tab, new() { Name = "One", Exact = true }).FocusAsync();
        await page.Keyboard.PressAsync("Alt+ArrowRight");

        await Expect(page.Locator("[role=tab]").First).ToHaveAttributeAsync("aria-label", "Two");
        Assert.Equal(new[] { "Two", "One", "Three" }, await page.Locator("[role=tab]").AllTextContentsAsync());
    }

    private const string InitialOrder = "one,two,three,four,five,six,seven,eight";

    private async Task OpenReorderAsync(IPage page)
    {
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-reorder");
        await BrowserReady.WaitAsync(page);
        await ListenerWait.ForAsync(page, $".{Css.Classes.Drag.Context}", "pointerdown");
    }

    private static async Task SendTouchAsync(ICDPSession cdp, string type, double x, double y)
    {
        var points = type == "touchEnd" ? Array.Empty<object>() : new object[] { new { x, y } };
        await cdp.SendAsync("Input.dispatchTouchEvent", new() { ["type"] = type, ["touchPoints"] = points });
    }

    [Fact]
    public async Task TouchSwipeOnATabScrollsTheStripWithoutReordering()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 700 },
            HasTouch = true,
            IsMobile = true,
            Locale = "en-US",
        });
        var page = await context.NewPageAsync();
        await OpenReorderAsync(page);

        var barSelector = $".{Css.Classes.Tabs.Bar}";
        var overflow = await page.EvaluateAsync<double>(
            "(sel) => { const b = document.querySelector(sel); return b ? b.scrollWidth - b.clientWidth : 0; }",
            barSelector);
        Assert.True(overflow > 80, $"The reorder strip should overflow on a phone width, overflow={overflow}.");

        await page.EvaluateAsync("""
            () => {
                window.__dragPreviewSeen = false;
                window.__dragObserver = new MutationObserver(() => {
                    if (document.querySelector('.flare-drag-preview')) window.__dragPreviewSeen = true;
                });
                window.__dragObserver.observe(document.body, { childList: true, subtree: true });
            }
            """);

        var tab = page.GetByRole(AriaRole.Tab, new() { Name = "Activity", Exact = true });
        var box = (await tab.BoundingBoxAsync())!;
        var x = box.X + box.Width * 0.7;
        var y = box.Y + box.Height / 2;
        var cdp = await context.NewCDPSessionAsync(page);
        try
        {
            await SendTouchAsync(cdp, "touchStart", x, y);
            for (var i = 1; i <= 6; i++)
                await SendTouchAsync(cdp, "touchMove", x - 130.0 * i / 6, y);
            await SendTouchAsync(cdp, "touchEnd", 0, 0);
        }
        finally { await cdp.DetachAsync(); }

        await page.WaitForFunctionAsync(
            "(sel) => document.querySelector(sel)?.scrollLeft > 20",
            barSelector, new() { Timeout = 5000 });
        await Expect(page.Locator("#order")).ToHaveTextAsync(InitialOrder);
        var previewSeen = await page.EvaluateAsync<bool>("() => { window.__dragObserver.disconnect(); return !!window.__dragPreviewSeen; }");
        Assert.False(previewSeen, "A horizontal swipe on a tab started a drag instead of scrolling the strip.");
    }

    [Fact]
    public async Task TouchGripDragReordersTheTabWithoutScrollingTheStrip()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 390, Height = 700 },
            HasTouch = true,
            IsMobile = true,
            Locale = "en-US",
        });
        var page = await context.NewPageAsync();
        await OpenReorderAsync(page);

        var grip = page.Locator($"[data-flare-drag='one'] .{Css.Classes.Tabs.Grip}");
        await Expect(grip).ToBeVisibleAsync();
        var target = page.GetByRole(AriaRole.Tab, new() { Name = "Activity", Exact = true });
        var gripBox = (await grip.BoundingBoxAsync())!;
        var targetBox = (await target.BoundingBoxAsync())!;
        var x1 = gripBox.X + gripBox.Width / 2;
        var y1 = gripBox.Y + gripBox.Height / 2;
        var x2 = targetBox.X + targetBox.Width * 0.75;
        var y2 = targetBox.Y + targetBox.Height / 2;
        var barSelector = $".{Css.Classes.Tabs.Bar}";
        var beforeScroll = await page.EvaluateAsync<double>("(sel) => document.querySelector(sel).scrollLeft", barSelector);

        var cdp = await context.NewCDPSessionAsync(page);
        double duringScroll;
        try
        {
            await SendTouchAsync(cdp, "touchStart", x1, y1);
            for (var i = 1; i <= 8; i++)
                await SendTouchAsync(cdp, "touchMove", x1 + (x2 - x1) * i / 8, y1 + (y2 - y1) * i / 8);
            duringScroll = await page.EvaluateAsync<double>("(sel) => document.querySelector(sel).scrollLeft", barSelector);
            await SendTouchAsync(cdp, "touchEnd", 0, 0);
        }
        finally { await cdp.DetachAsync(); }

        Assert.Equal(beforeScroll, duringScroll, tolerance: 1.0);
        await Expect(page.Locator("#order")).ToHaveTextAsync("two,one,three,four,five,six,seven,eight");
        // Moving the tab focuses it and the focused-tab reveal may nudge the strip by a few pixels;
        // the gesture itself must not have scrolled it (checked duringScroll above).
        var afterScroll = await page.EvaluateAsync<double>("(sel) => document.querySelector(sel).scrollLeft", barSelector);
        Assert.True(Math.Abs(afterScroll - beforeScroll) <= 8,
            $"The strip scrolled from {beforeScroll} to {afterScroll} during the reorder.");
    }

    [Fact]
    public async Task MouseDragOnATabStillReorders()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 720 } });
        var page = await context.NewPageAsync();
        await OpenReorderAsync(page);

        var tab = page.GetByRole(AriaRole.Tab, new() { Name = "Overview", Exact = true });
        var target = page.GetByRole(AriaRole.Tab, new() { Name = "Activity", Exact = true });
        var box = (await tab.BoundingBoxAsync())!;
        var targetBox = (await target.BoundingBoxAsync())!;
        var x1 = box.X + box.Width / 2;
        var y1 = box.Y + box.Height / 2;
        var x2 = targetBox.X + targetBox.Width * 0.75;
        var y2 = targetBox.Y + targetBox.Height / 2;

        await page.Mouse.MoveAsync((float)x1, (float)y1);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync((float)(x1 + 8), (float)y1, new() { Steps = 2 });
        await page.Mouse.MoveAsync((float)x2, (float)y2, new() { Steps = 8 });
        await page.Mouse.UpAsync();

        await Expect(page.Locator("#order")).ToHaveTextAsync("two,one,three,four,five,six,seven,eight");
    }
}
