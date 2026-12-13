using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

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

    [Fact]
    public async Task FluentCardKeepsTheOutlineAppearanceAndChangesOnlyItsStroke()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync(
            "localStorage.setItem('flare-theme', 'fluent2');" +
            "localStorage.setItem('flare-palette', 'fluent-blue');" +
            "localStorage.setItem('flare-mode', 'light');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/card-activation");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("fluent2")} #selectable-card");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        var card = page.Locator("#selectable-card");
        // The medium Fluent card is 4px; the outline appearance has no container and a stroke1 frame.
        await Expect(card).ToHaveCSSAsync("border-top-left-radius", "4px");
        await Expect(card).ToHaveCSSAsync("border-top-color", "rgb(209, 209, 209)");

        await card.HoverAsync();
        await Expect(card).ToHaveCSSAsync("border-top-color", "rgb(199, 199, 199)");
        // The outline appearance paints no state wash; only the stroke moves.
        var hoverLayer = await page.EvaluateAsync<string>(
            "() => getComputedStyle(document.querySelector('#selectable-card'), '::after').backgroundColor");
        Assert.Equal("rgba(0, 0, 0, 0)", hoverLayer);

        var box = await card.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        try
        {
            await Expect(card).ToHaveCSSAsync("border-top-color", "rgb(179, 179, 179)");
        }
        finally
        {
            await page.Mouse.UpAsync();
        }
    }

    [Fact]
    public async Task AeroCardKeepsItsGlossOnHoverAndPress()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'aero');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/card-activation");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("aero")} #selectable-card");
        // Resolve the theme's gloss once, on a probe, so the comparison is against the value the
        // theme emits rather than a literal whose computed form may differ.
        var gloss = await page.EvaluateAsync<string>(
            """
            () => {
                const probe = document.createElement('div');
                probe.style.boxShadow = 'var(--flare-aero-card-gloss)';
                document.body.appendChild(probe);
                const value = getComputedStyle(probe).boxShadow;
                probe.remove();
                return value;
            }
            """);

        var settled = "expected => getComputedStyle(document.querySelector('#selectable-card')).boxShadow === expected";
        // The card animates into its resting shadow on mount; read it once that transition has landed.
        await page.WaitForFunctionAsync(settled, gloss);

        var card = page.Locator("#selectable-card");
        await card.HoverAsync();
        await page.WaitForFunctionAsync(settled, gloss);

        var box = await card.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        try
        {
            await page.WaitForFunctionAsync(settled, gloss);
        }
        finally
        {
            await page.Mouse.UpAsync();
        }
    }

    [Fact]
    public async Task LiquidGlassCardKeepsItsGlassAndATextCardStaysBare()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'liquid-glass');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/card-activation");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("liquid-glass")} #selectable-card");

        var glass = await page.EvaluateAsync<string>(
            """
            () => {
                const probe = document.createElement('div');
                probe.style.boxShadow = 'var(--flare-liquid-card-glass)';
                document.body.appendChild(probe);
                const value = getComputedStyle(probe).boxShadow;
                probe.remove();
                return value;
            }
            """);
        var settled = "expected => getComputedStyle(document.querySelector('#selectable-card')).boxShadow === expected";
        await page.WaitForFunctionAsync(settled, glass);

        var card = page.Locator("#selectable-card");
        await card.HoverAsync();
        await page.WaitForFunctionAsync(settled, glass);

        var box = await card.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        try
        {
            await page.WaitForFunctionAsync(settled, glass);
        }
        finally
        {
            await page.Mouse.UpAsync();
        }

        // The release toggled the card selected; the glass rule must not swallow the accent ring.
        var selectedClass = Css.Classes.Card.Selected;
        await page.WaitForFunctionAsync(
            $"() => document.querySelector('#selectable-card').classList.contains('{selectedClass}')");
        var primary = await card.EvaluateAsync<string>(
            """
            el => {
                const probe = document.createElement('span');
                probe.style.color = 'var(--flare-color-primary)';
                el.appendChild(probe);
                const value = getComputedStyle(probe).color;
                probe.remove();
                return value;
            }
            """);
        await Expect(card).ToHaveCSSAsync("border-top-color", primary);

        // The text variant is a Flare extension with no container; the glass material must not paint
        // a tint, an edge or a shadow on it.
        var text = page.Locator("#text-card");
        await Expect(text).ToHaveCSSAsync("background-color", "rgba(0, 0, 0, 0)");
        await Expect(text).ToHaveCSSAsync("box-shadow", "none");
        await Expect(text).ToHaveCSSAsync("border-top-width", "0px");
    }

    [Fact]
    public async Task VisualStudioCardIsFlatAndItsSplitterHoverIsNeutral()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'visualstudio');");

        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/card-activation");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("visualstudio")} #selectable-card");

        var card = page.Locator("#selectable-card");
        await Expect(card).ToHaveCSSAsync("border-top-left-radius", "4px");
        await Expect(card).ToHaveCSSAsync("box-shadow", "none");
        await card.HoverAsync();
        await Expect(card).ToHaveCSSAsync("box-shadow", "none");

        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("visualstudio")} #splitter-row [role=separator]");
        var splitter = page.Locator("#splitter-row [role='separator']");
        await splitter.HoverAsync();
        var chromeHover = await splitter.EvaluateAsync<string>(
            """
            el => {
                const probe = document.createElement('span');
                probe.style.color = 'var(--flare-vs-chrome-hover)';
                el.appendChild(probe);
                const value = getComputedStyle(probe).color;
                probe.remove();
                return value;
            }
            """);
        await page.WaitForFunctionAsync(
            "expected => getComputedStyle(document.querySelector('#splitter-row [role=separator]')).backgroundColor === expected",
            chromeHover);
    }

    [Fact]
    public async Task FluentDividerDrawsItsStroke2LineAtTheTwelvePixelInset()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync(
            "localStorage.setItem('flare-theme', 'fluent2');" +
            "localStorage.setItem('flare-palette', 'fluent-blue');" +
            "localStorage.setItem('flare-mode', 'light');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/layout-spec");
        await page.WaitForSelectorAsync("#inset-divider");
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#inset-divider'))?.marginInlineStart === '12px'");

        // colorNeutralStroke2 is #E0E0E0 in the light theme; the line is the theme's thin stroke.
        var full = page.Locator("#full-divider");
        await Expect(full).ToHaveCSSAsync("border-top-color", "rgb(224, 224, 224)");
        await Expect(full).ToHaveCSSAsync("border-top-width", "1px");
    }
}
