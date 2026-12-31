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
        await BrowserReady.WaitAsync(page);
        // The button's border-radius is transitioned, so the theme application animates it from its
        // pre-theme value. Wait until the square sits on its spec radius before reading the rest.
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#btn-square-md'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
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

    [Fact]
    public async Task Fluent_MatchesTheOfficialSizeRampAndKeepsSubtlePaddingEqual()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync(fixture.BaseUrl);
        await page.EvaluateAsync("() => localStorage.setItem('flare-theme', 'fluent2')");
        await page.GotoAsync($"{fixture.BaseUrl}/button-spec");
        await page.WaitForSelectorAsync(".flare-theme-fluent2 #btn-fluent-sm");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync("""
            () => {
              const el = document.querySelector('#btn-fluent-lg');
              return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 4) < 0.6;
            }
            """);

        var values = await page.EvaluateAsync<double[]>("""
            () => ['#btn-fluent-sm', '#btn-fluent-sm-text', '#btn-fluent-lg']
              .map(s => {
                const cs = getComputedStyle(document.querySelector(s));
                return [parseFloat(cs.minWidth), parseFloat(cs.fontSize), parseFloat(cs.fontWeight),
                        parseFloat(cs.paddingLeft), parseFloat(cs.borderTopLeftRadius)];
              })
              .flat()
            """);

        Assert.InRange(values[0], 63.4, 64.6);   // small min width 64
        Assert.InRange(values[1], 11.4, 12.6);   // small label 12
        Assert.InRange(values[2], 399, 401);     // regular
        Assert.InRange(values[8], values[3] - 0.2, values[3] + 0.2); // subtle keeps the size padding
        Assert.InRange(values[10], 95.4, 96.6);  // large min width 96
        Assert.InRange(values[11], 15.4, 16.6);  // large label 16
        Assert.InRange(values[12], 599, 601);    // semibold
        Assert.InRange(values[14], 3.4, 4.6);    // large radius medium (4)
    }

    private static void AssertClose(double expected, double actual) =>
        Assert.InRange(actual, expected - 0.6, expected + 0.6);
}
