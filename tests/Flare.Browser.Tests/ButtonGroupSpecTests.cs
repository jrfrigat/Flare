using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Button-group geometry is theme-owned. Material 3 follows the M3 button-group spec - a 2dp connected
/// seam, the 18/12/8/8/8 standard gap ramp, the interior-corner ramp, capsule ends and selected
/// segments - while Aero and Liquid Glass keep their shared-border segmented look. These tests read the
/// computed values from a real browser so a token edit cannot silently drift either.
/// </summary>
public sealed class ButtonGroupSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static async Task<IPage> OpenAsync(IBrowserContext context, BrowserFixture fixture, string theme)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/button-group");
        await Expect(page.Locator("#connected")).ToBeVisibleAsync();
        await page.Locator($"#{theme}").ClickAsync();
        await Expect(page.Locator($".{Css.Classes.Theme.Root}"))
            .ToHaveClassAsync(new Regex(Regex.Escape(Css.Classes.Theme.ForTheme(theme))));
        // The token bundle arrives with the theme stylesheet; a read before it resolves is the previous
        // theme's value. The inner radius is non-zero in every theme, unlike a gap. The name travels as
        // an argument so the guard against spelling a registry name in a test stays satisfied.
        await page.WaitForFunctionAsync(
            "name => getComputedStyle(document.documentElement).getPropertyValue(name).trim().length > 0",
            Css.Tokens.ButtonGroup.ConnectedInnerRadius.Md);
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        return page;
    }

    private static Task<double> CssAsync(ILocator element, string property) =>
        element.EvaluateAsync<double>($"el => parseFloat(getComputedStyle(el).{property})");

    private static async Task<(double Gap, double RestInner, double Selected, double FirstEnd, double Height)> ConnectedAsync(IPage page) =>
        (await CssAsync(page.Locator("#connected"), "columnGap"),
         await CssAsync(page.Locator("#seg-table"), "borderTopLeftRadius"),
         await CssAsync(page.Locator("#seg-grid"), "borderTopLeftRadius"),
         await CssAsync(page.Locator("#seg-list"), "borderTopLeftRadius"),
         await page.Locator("#seg-grid").EvaluateAsync<double>("el => el.getBoundingClientRect().height"));

    private static Task<double> StandardGapAsync(IPage page, string id) =>
        CssAsync(page.Locator($"#{id}"), "columnGap");

    private static void AssertNear(double expected, double actual, string what) =>
        Assert.True(Math.Abs(expected - actual) < 0.6, $"{what}: expected {expected}, got {actual}");

    [Fact]
    public async Task Material3_FollowsTheM3ButtonGroupSpec()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context, fixture, "md3");

        var v = await ConnectedAsync(page);
        AssertNear(2, v.Gap, "md3 connected gap");
        AssertNear(8, v.RestInner, "md3 md interior corner");
        AssertNear(v.Height / 2, v.Selected, "md3 selected segment radius");
        AssertNear(v.Height / 2, v.FirstEnd, "md3 first segment end");
        AssertNear(18, await StandardGapAsync(page, "standard-xs"), "md3 standard xs gap");
        AssertNear(12, await StandardGapAsync(page, "standard-sm"), "md3 standard sm gap");
        AssertNear(8, await StandardGapAsync(page, "standard-md"), "md3 standard md gap");
    }

    [Fact]
    public async Task Material3Expressive_KeepsTheSameSpecGeometry()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context, fixture, "md3-expressive");

        var v = await ConnectedAsync(page);
        AssertNear(2, v.Gap, "md3e connected gap");
        AssertNear(8, v.RestInner, "md3e md interior corner");
        AssertNear(v.Height / 2, v.Selected, "md3e selected segment radius");
        AssertNear(v.Height / 2, v.FirstEnd, "md3e first segment end");
        AssertNear(18, await StandardGapAsync(page, "standard-xs"), "md3e standard xs gap");
        AssertNear(12, await StandardGapAsync(page, "standard-sm"), "md3e standard sm gap");
        AssertNear(8, await StandardGapAsync(page, "standard-md"), "md3e standard md gap");
    }

    // These themes deliberately keep the 0-gap shared-border segmented control they had before the
    // Material group tokens moved to the button-group spec; their ends use the theme's small shape.
    [Theory]
    [InlineData("aero", 3)]
    [InlineData("liquid-glass", 10)]
    public async Task SharedBorderThemes_KeepTheirSegmentedLook(string theme, double smallShape)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context, fixture, theme);

        var v = await ConnectedAsync(page);
        AssertNear(0, v.Gap, $"{theme} connected gap");
        AssertNear(0, v.RestInner, $"{theme} interior corner");
        AssertNear(smallShape, v.Selected, $"{theme} selected segment radius");
        AssertNear(smallShape, v.FirstEnd, $"{theme} first segment end");
        AssertNear(8, await StandardGapAsync(page, "standard-xs"), $"{theme} standard xs gap");
        AssertNear(8, await StandardGapAsync(page, "standard-sm"), $"{theme} standard sm gap");
        AssertNear(8, await StandardGapAsync(page, "standard-md"), $"{theme} standard md gap");
    }
}
