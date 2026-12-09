using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// The Expressive explicit square is a ROUNDED square (12/12/16/28/28), not the sharp zero radius of
/// the other themes, and an icon-only button's narrow/wide widths are the glyph plus twice the spec's
/// per-side space around the same size height.
/// </summary>
public sealed class ButtonSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ExpressiveSquareIsRounded_AndIconWidthsFollowTheSpaces()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/button-spec");
        await page.WaitForSelectorAsync("#btn-square-md");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The button's border-radius is transitioned, so the theme application animates it from its
        // pre-theme value. Wait until the square sits on its spec radius before reading the rest.
        await page.WaitForFunctionAsync("""
            () => Math.abs(parseFloat(getComputedStyle(document.querySelector('#btn-square-md')).borderTopLeftRadius) - 16) < 0.6
            """);

        var values = await page.EvaluateAsync<double[]>("""
            () => ['#btn-square-xs', '#btn-square-md', '#icon-default-md', '#icon-narrow-md', '#icon-wide-md']
              .map(s => {
                const el = document.querySelector(s);
                const rect = el.getBoundingClientRect();
                return [parseFloat(getComputedStyle(el).borderTopLeftRadius), rect.width, rect.height];
              })
              .flat()
            """);

        AssertClose(12, values[0]);   // square Xs radius
        AssertClose(16, values[3]);   // square Md radius
        AssertClose(56, values[7]);   // default icon-only square (Md)
        AssertClose(56, values[8]);
        AssertClose(48, values[10]);  // narrow = 24 glyph + 2 * 12
        AssertClose(56, values[11]);  // the size height is unchanged by the width
        AssertClose(72, values[13]);  // wide = 24 glyph + 2 * 24
    }

    private static void AssertClose(double expected, double actual) =>
        Assert.InRange(actual, expected - 0.6, expected + 0.6);
}
