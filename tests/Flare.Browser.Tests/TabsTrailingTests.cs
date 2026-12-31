using Flare.Css;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>The bar-trailing slot belongs to the scrolling tab run, not to the header-end zone.</summary>
public sealed class TabsTrailingTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static readonly string Measure = $$"""
        () => {
            const tabs = document.querySelector('.{{Css.Classes.Tabs.Root}}');
            const list = tabs.querySelector('[role=tablist]');
            const strip = tabs.querySelector('[data-flare-scroller-bar]');
            const trailing = tabs.querySelector('.{{Css.Classes.Scroller.Trailing}}');
            const last = tabs.querySelectorAll('[role=tab]')[2];
            const l = last.getBoundingClientRect();
            const t = trailing.getBoundingClientRect();
            return [strip.contains(trailing) ? 1 : 0, list.contains(trailing) ? 1 : 0,
                t.left >= l.right - 1 && t.left - l.right < 32 ? 1 : 0];
        }
        """;

    [Fact]
    public async Task TrailingContentFollowsTheLastTabInsideTheScrollStrip()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 900, Height = 600 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-trailing");
        await BrowserReady.WaitAsync(page);
        await Expect(page.Locator("#add-view")).ToBeVisibleAsync();

        var result = await page.EvaluateAsync<int[]>(Measure);

        Assert.Equal(1, result[0]);
        Assert.Equal(0, result[1]);
        Assert.Equal(1, result[2]);
    }

    [Fact]
    public async Task TrailingContentStaysInTheStripWhenTheTabsOverflow()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 900, Height = 600 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/tabs-trailing");
        await BrowserReady.WaitAsync(page);
        await Expect(page.Locator("#add-view")).ToBeVisibleAsync();

        await page.EvaluateAsync("() => document.getElementById('host').style.inlineSize = '180px'");
        await page.WaitForTimeoutAsync(250);

        Assert.Equal(1, await page.EvaluateAsync<int>(
            $"() => document.querySelector('[data-flare-scroller-bar]').contains(document.querySelector('.{Css.Classes.Scroller.Trailing}')) ? 1 : 0"));
    }
}
