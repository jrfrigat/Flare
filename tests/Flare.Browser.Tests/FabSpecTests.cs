using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>The Expressive FAB keeps the spec's three container sizes and gives the extended FAB its
/// own large redline: a 96dp container with 28dp side insets, a 16dp icon-label gap and a
/// headline-small label. A press settles back onto the resting shadow rather than staying lifted.</summary>
public sealed class FabSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ExpressiveFabSizesAndExtendedRedlines()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/fab-spec");
        await page.WaitForSelectorAsync("#fab-square-md");
        await BrowserReady.WaitAsync(page);
        // The FAB's radius is transitioned with the Expressive morph, so the theme application
        // animates it from its pre-theme value. Wait until the baseline step sits on its radius.
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#fab-square-md'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
            """);

        var boxes = await page.EvaluateAsync<double[]>("""
            () => ['#fab-square-sm', '#fab-square-md', '#fab-square-lg', '#fab-ext-md', '#fab-ext-lg']
              .map(s => {
                const el = document.querySelector(s);
                const cs = getComputedStyle(el);
                const rect = el.getBoundingClientRect();
                return [rect.width, rect.height, parseFloat(cs.borderTopLeftRadius),
                        parseFloat(cs.paddingLeft), parseFloat(cs.columnGap)];
              })
              .flat()
            """);

        // Small, baseline and large square FABs: 40/56/96 with 24/24/36 glyphs.
        AssertClose(40, boxes[0]);
        AssertClose(40, boxes[1]);
        AssertClose(12, boxes[2]);    // corner medium
        AssertClose(8, boxes[3]);     // padding sm
        AssertClose(56, boxes[5]);
        AssertClose(56, boxes[6]);
        AssertClose(16, boxes[7]);    // corner large
        AssertClose(16, boxes[8]);    // padding md
        AssertClose(96, boxes[10]);
        AssertClose(96, boxes[11]);
        AssertClose(28, boxes[12]);   // corner extra large
        AssertClose(30, boxes[13]);   // padding lg

        // Extended baseline stays the 56dp extended container with the spec's 8dp gap.
        AssertClose(56, boxes[16]);
        AssertClose(16, boxes[17]);
        AssertClose(16, boxes[18]);
        AssertClose(8, boxes[19]);

        // Extended large: 36dp glyph plus 30dp block padding, 28dp insets and a 16dp gap.
        AssertClose(96, boxes[21]);
        AssertClose(28, boxes[22]);
        AssertClose(28, boxes[23]);
        AssertClose(16, boxes[24]);

        var labels = await page.EvaluateAsync<double[]>("""
            () => ['#fab-ext-md .flare-fab__label', '#fab-ext-lg .flare-fab__label']
              .map(s => {
                const cs = getComputedStyle(document.querySelector(s));
                return [parseFloat(cs.fontSize), parseFloat(cs.fontWeight)];
              })
              .flat()
            """);

        AssertClose(16, labels[0]);   // title-medium
        AssertClose(500, labels[1]);
        AssertClose(24, labels[2]);   // headline-small
        AssertClose(400, labels[3]);
    }

    [Fact]
    public async Task PressedFabSettlesBackToItsRestingShadow()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/fab-spec");
        await page.WaitForSelectorAsync("#fab-square-md");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#fab-square-md'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
            """);

        var rest = await page.EvaluateAsync<string>(
            "() => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow");

        await page.Locator("#fab-square-md").HoverAsync();
        await page.WaitForFunctionAsync("""
            rest => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow !== rest
            """, rest);

        await page.Mouse.DownAsync();
        try
        {
            await page.WaitForFunctionAsync("""
                rest => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow === rest
                """, rest);
        }
        finally
        {
            await page.Mouse.UpAsync();
        }
    }

    private static void AssertClose(double expected, double actual) =>
        Assert.InRange(actual, expected - 0.6, expected + 0.6);
}
