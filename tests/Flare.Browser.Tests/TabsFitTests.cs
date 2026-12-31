using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// FlareTabs.Overflow = Fit: the bar never scrolls and a tab that has an icon goes compact when its
/// share of the width is too narrow for text. The label of an iconless tab stays, and the accessible
/// name of a compact tab remains on the tab.
/// </summary>
public sealed class TabsFitTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task NarrowBarCompactsOnlyTheTabsWithAnIcon()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-fit");

        await BrowserReady.WaitAsync(page);
        var tabs = page.Locator("#narrow-frame [role=tab]");
        await Expect(tabs).ToHaveCountAsync(3);
        await Expect(tabs.Nth(0)).ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);
        await Expect(tabs.Nth(1)).ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);
        await Expect(tabs.Nth(2)).Not.ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);

        // The compact label is clipped into the visually-hidden recipe, not removed: the name lives on.
        await Expect(tabs.Nth(0).Locator($".{Css.Classes.Tabs.Label}")).ToHaveCSSAsync("position", "absolute");
        await Expect(tabs.Nth(0)).ToHaveAttributeAsync("aria-label", "Alpha report");
        await Expect(tabs.Nth(2).Locator($".{Css.Classes.Tabs.Label}")).ToHaveCSSAsync("position", "static");
    }

    [Fact]
    public async Task WideBarKeepsEveryLabel()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-fit");

        await BrowserReady.WaitAsync(page);
        var tabs = page.Locator("#wide-frame [role=tab]");
        await Expect(tabs).ToHaveCountAsync(3);
        foreach (var index in new[] { 0, 1, 2 })
            await Expect(tabs.Nth(index)).Not.ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);
    }

    [Fact]
    public async Task ResizingReappliesTheCompactState()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-fit");

        await BrowserReady.WaitAsync(page);
        var tab = page.Locator("#wide-frame [role=tab]").First;
        await Expect(tab).Not.ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);

        await page.Locator("#wide-frame").EvaluateAsync("el => el.style.width = '120px'");
        await Expect(tab).ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);

        await page.Locator("#wide-frame").EvaluateAsync("el => el.style.width = '800px'");
        await Expect(tab).Not.ToHaveAttributeAsync("data-flare-tab-compact", string.Empty);
    }
}
