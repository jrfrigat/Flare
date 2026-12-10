using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Divider insets are the theme's, not a spacing step baked into the rule: Material insets
/// 16px, and the plain full-bleed variant stays flush on both edges.</summary>
public sealed class LayoutSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task DividerInsetsComeFromTheThemesTokens()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/layout-spec");
        await page.WaitForSelectorAsync("#inset-divider");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The insets exist only once the theme has emitted its tokens; before that the var() resolves
        // to the property's initial value.
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#inset-divider')).marginInlineStart === '16px'");

        var edges = await page.EvaluateAsync<double[]>(
            """
            () => ['#full-divider', '#inset-divider', '#middle-divider'].flatMap(selector => {
                const style = getComputedStyle(document.querySelector(selector));
                return [parseFloat(style.marginInlineStart), parseFloat(style.marginInlineEnd)];
            })
            """);

        Assert.Equal(new double[] { 0, 0, 16, 0, 16, 16 }, edges);
    }
}
