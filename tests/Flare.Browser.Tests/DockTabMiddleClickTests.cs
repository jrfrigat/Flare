using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

public sealed class DockTabMiddleClickTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task MiddleClickClosesAClosableTabAndHonorsTheCloseGuards()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/dock-tab-middle-click");
        await BrowserReady.WaitAsync(page);
        // The dock's capture-phase middle-click listener must be attached before the probe below and
        // before the presses: a press sent while the module is still loading is not suppressed.
        await ListenerWait.ForDocumentAsync(page, "mousedown");
        await Expect(Tab(page, "A")).ToBeVisibleAsync();
        await page.EvaluateAsync("""
            () => {
                window.flareMiddleDefaults = [];
                document.addEventListener('mousedown', event => {
                    if (event.button === 1) window.flareMiddleDefaults.push(event.defaultPrevented);
                });
            }
            """);
        var locked = Tab(page, "Locked");
        var vetoed = Tab(page, "Vetoed");
        var first = Tab(page, "A");

        await locked.ClickAsync(new() { Button = MouseButton.Middle });
        await vetoed.ClickAsync(new() { Button = MouseButton.Middle });
        await Expect(page.Locator("#middle-dock [role=tab]")).ToHaveCountAsync(4);

        await first.ClickAsync(new() { Button = MouseButton.Middle });
        await Expect(first).ToHaveCountAsync(0);
        await Expect(page.Locator("#middle-dock [role=tab]")).ToHaveCountAsync(3);
        await Expect(Tab(page, "B")).ToHaveAttributeAsync("aria-selected", "true");

        var prevented = await page.EvaluateAsync<bool[]>("() => window.flareMiddleDefaults");
        Assert.Equal(3, prevented.Length);
        Assert.All(prevented, Assert.True);
    }

    [Fact]
    public async Task MiddleReleaseOverAnotherTabDoesNotCloseIt()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/dock-tab-middle-click");
        await BrowserReady.WaitAsync(page);
        await ListenerWait.ForDocumentAsync(page, "mousedown");
        var tabA = Tab(page, "A");
        var tabB = Tab(page, "B");
        await Expect(tabB).ToBeVisibleAsync();
        var boxA = await tabA.BoundingBoxAsync();
        var boxB = await tabB.BoundingBoxAsync();
        Assert.NotNull(boxA);
        Assert.NotNull(boxB);

        await page.Mouse.MoveAsync(boxA!.X + boxA.Width / 2, boxA.Y + boxA.Height / 2);
        await page.Mouse.DownAsync(new() { Button = MouseButton.Middle });
        await page.Mouse.MoveAsync(boxB!.X + boxB.Width / 2, boxB.Y + boxB.Height / 2);
        await page.Mouse.UpAsync(new() { Button = MouseButton.Middle });
        await Expect(tabA).ToBeVisibleAsync();
        await Expect(tabB).ToBeVisibleAsync();

        var panel = await page.Locator("#middle-dock [role=tabpanel]:not([hidden])").BoundingBoxAsync();
        Assert.NotNull(panel);
        await page.Mouse.MoveAsync(panel!.X + panel.Width / 2, panel.Y + panel.Height / 2);
        await page.Mouse.DownAsync(new() { Button = MouseButton.Middle });
        await page.Mouse.MoveAsync(boxB.X + boxB.Width / 2, boxB.Y + boxB.Height / 2);
        await page.Mouse.UpAsync(new() { Button = MouseButton.Middle });
        await Expect(tabA).ToBeVisibleAsync();
        await Expect(tabB).ToBeVisibleAsync();
    }

    private static ILocator Tab(IPage page, string name) =>
        page.GetByRole(AriaRole.Tab, new() { Name = name, Exact = true });
}
