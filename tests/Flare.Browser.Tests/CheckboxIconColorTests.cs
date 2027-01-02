using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Custom checkbox icons inherit the checkbox Color only while active; an unchecked icon stays the
/// neutral on-surface-variant role and an explicit FlareIconView Color overrides the checkbox color.
/// </summary>
public sealed class CheckboxIconColorTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task CustomIconColorsFollowCheckboxStateAndExplicitIconColor()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/checkbox-icon-color");
        await BrowserReady.WaitAsync(page);
        await Expect(page.Locator($"#cb-default .{Css.Classes.Icon.Root}")).ToBeVisibleAsync();

        var primary = await ResolveTokenAsync(page, Css.Tokens.Color.Primary);
        var secondary = await ResolveTokenAsync(page, Css.Tokens.Color.Secondary);
        var error = await ResolveTokenAsync(page, Css.Tokens.Color.Error);
        var neutral = await ResolveTokenAsync(page, Css.Tokens.Color.OnSurfaceVariant);

        var icon = $".{Css.Classes.Icon.Root}";
        Assert.Equal(primary, await IconColorAsync(page, $"#cb-default {icon}"));
        Assert.Equal(neutral, await IconColorAsync(page, $"#cb-default-unchecked {icon}"));
        Assert.Equal(secondary, await IconColorAsync(page, $"#cb-secondary-checked {icon}"));
        Assert.Equal(neutral, await IconColorAsync(page, $"#cb-secondary-unchecked {icon}"));
        Assert.Equal("rgb(255, 0, 0)", await IconColorAsync(page, $"#cb-custom-checked {icon}"));
        Assert.Equal(error, await IconColorAsync(page, $"#cb-explicit {icon}"));
    }

    private static Task<string> IconColorAsync(IPage page, string selector) =>
        page.EvaluateAsync<string>(
            "selector => getComputedStyle(document.querySelector(selector)).color",
            selector);

    private static Task<string> ResolveTokenAsync(IPage page, string token) =>
        page.EvaluateAsync<string>(
            """
            token => {
                const el = document.createElement('span');
                el.style.color = `var(${token})`;
                document.querySelector('main').appendChild(el);
                const color = getComputedStyle(el).color;
                el.remove();
                return color;
            }
            """,
            token);
}
