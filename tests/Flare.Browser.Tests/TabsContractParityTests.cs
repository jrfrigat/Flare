using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The tab item is one contract: FlareTabs and every embedded strip render the same
/// <c>flare-tabs__tab</c> item, active modifier and label element, so a theme styles them without
/// knowing which surface they belong to.
/// </summary>
public sealed class TabsContractParityTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("/tabs-fallback")]
    [InlineData("/dock-tab-look")]
    public async Task EveryTabRendersTheSharedItemContract(string url)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}{url}");

        await BrowserReady.WaitAsync(page);
        var tabs = page.Locator("[role=tab]");
        await Expect(tabs.First).ToBeVisibleAsync();
        var count = await tabs.CountAsync();
        Assert.True(count > 0, $"{url} rendered no tabs");
        // The shared item is the element that carries the tab styling: the button itself in
        // FlareTabs, the drag wrapper around the button in the dock. Either way one per tab.
        Assert.Equal(count, await page.Locator($".{Css.Classes.Tabs.TabButton}").CountAsync());
        Assert.Equal(count, await page.Locator($"[role=tab] .{Css.Classes.Tabs.Label}").CountAsync());

        // One selection per tab set; a page may show several independent sets.
        var lists = page.Locator("[role=tablist]");
        var listCount = await lists.CountAsync();
        Assert.True(listCount > 0, $"{url} rendered no tablist");
        for (var i = 0; i < listCount; i++)
        {
            var active = lists.Nth(i).Locator("[role=tab][aria-selected=true]");
            await Expect(active).ToHaveCountAsync(1);
            var activeItem = active.Locator(
                $"xpath=ancestor-or-self::*[contains(concat(' ', normalize-space(@class), ' '), ' {Css.Classes.Tabs.TabActive} ')]");
            await Expect(activeItem).ToHaveCountAsync(1);
        }
    }
}
