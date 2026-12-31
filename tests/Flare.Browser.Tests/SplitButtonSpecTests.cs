using Flare.Css;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>The Expressive split button widens only its seam corners on hover and press - 8/12/12/20/20
/// by size - while the outer end stays the height/2 pill, and the main button's seam padding is trimmed
/// at the two smallest steps (12/10 at xs, 16/12 at sm).</summary>
public sealed class SplitButtonSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static readonly string MdMain = $"#split-md .{Css.Classes.SplitButton.Main}";
    private static readonly string XsMain = $"#split-xs .{Css.Classes.SplitButton.Main}";

    [Fact]
    public async Task ExpressiveSeamCornersFollowTheSpecRamp()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/split-button-spec");
        await page.WaitForSelectorAsync(MdMain);
        await BrowserReady.WaitAsync(page);
        // The theme application animates the outer corner to the container shape (56 / 2 = 28).
        await WaitForCornerAsync(page, MdMain, "borderTopLeftRadius", 28);

        var rest = await page.EvaluateAsync<double[]>("""
            ([mdSel, xsSel]) => {
              const md = getComputedStyle(document.querySelector(mdSel));
              const xs = getComputedStyle(document.querySelector(xsSel));
              return [parseFloat(md.borderTopRightRadius), parseFloat(md.borderTopLeftRadius),
                      parseFloat(xs.paddingLeft), parseFloat(xs.paddingRight),
                      parseFloat(xs.borderTopRightRadius)];
            }
            """, new[] { MdMain, XsMain });

        Assert.InRange(rest[0], 3.4, 4.6);    // seam at rest = 4
        Assert.InRange(rest[1], 27.4, 28.6);  // outer end = height / 2
        Assert.InRange(rest[2], 11.4, 12.6);  // main leading space at xs = 12
        Assert.InRange(rest[3], 9.4, 10.6);   // seam-side space at xs = 10
        Assert.InRange(rest[4], 3.4, 4.6);    // xs seam at rest = 4

        await page.Locator(MdMain).HoverAsync();
        await WaitForCornerAsync(page, MdMain, "borderTopRightRadius", 12);
        var hovered = await ReadCorners(page, MdMain);
        Assert.InRange(hovered[0], 11.4, 12.6);  // md seam on hover = 12
        Assert.InRange(hovered[1], 27.4, 28.6);  // outer end stays round

        await page.Mouse.DownAsync();
        try
        {
            await WaitForCornerAsync(page, MdMain, "borderTopRightRadius", 12);
            var pressed = await ReadCorners(page, MdMain);
            Assert.InRange(pressed[0], 11.4, 12.6);  // md seam on press = 12
            Assert.InRange(pressed[1], 27.4, 28.6);  // outer end stays round
        }
        finally
        {
            await page.Mouse.UpAsync();
        }

        await page.Locator(XsMain).HoverAsync();
        await WaitForCornerAsync(page, XsMain, "borderTopRightRadius", 8);
        var xsHovered = await ReadCorners(page, XsMain);
        Assert.InRange(xsHovered[0], 7.4, 8.6);   // xs seam on hover = 8
        Assert.InRange(xsHovered[1], 15.4, 16.6); // outer end = height / 2
    }

    /// <summary>A composed button is a FlareButton: a menu button, a split button's trigger and the
    /// split button's main action all take the variant's paint from the base button, in every theme.</summary>
    [Fact]
    public async Task ComposedButtonsInheritTheBaseButtonPaint()
    {
        await AssertInheritanceAsync("md3-expressive", "md3-violet");
        await AssertInheritanceAsync("fluent2", "fluent-blue");
    }

    private async Task AssertInheritanceAsync(string theme, string palette)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync(
            $"localStorage.setItem('flare-theme', '{theme}'); localStorage.setItem('flare-palette', '{palette}');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/split-button-spec");
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme(theme)}.{Css.Classes.Theme.ForPalette(palette)} #button-filled");
        await BrowserReady.WaitAsync(page);
        // The theme applies after the first render, so the paint transitions into place. Wait until the
        // plain filled button, the menu button and both split halves all carry the variant's own primary
        // fill and on-primary content.
        await page.WaitForFunctionAsync("""
            () => {
              const norm = (v) => {
                const p = document.createElement('span');
                p.style.color = v;
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              const css = (sel) => getComputedStyle(document.querySelector(sel));
              const base = css('#button-filled');
              const menu = css('#menu-filled .flare-menu-button__button');
              const main = css('#split-md .flare-split-btn__main');
              const trigger = css('#split-md .flare-split-btn__trigger');
              const primary = norm(main.getPropertyValue('--flare-color-primary').trim());
              const onPrimary = norm(main.getPropertyValue('--flare-color-on-primary').trim());
              return [base, menu, main, trigger].every(s => norm(s.backgroundColor) === primary)
                  && [base, menu, main, trigger].every(s => norm(s.color) === onPrimary);
            }
            """);
    }

    // A spring-shaped radius overshoots its target before settling; the value is ready only once the
    // element's own transitions have finished.
    private static Task WaitForCornerAsync(IPage page, string selector, string property, double expected) =>
        page.WaitForFunctionAsync("""
            ([sel, prop, expected]) => {
                const el = document.querySelector(sel);
                if (!el || el.getAnimations().some(a => a.playState === 'running')) return false;
                return Math.abs(parseFloat(getComputedStyle(el)[prop]) - expected) <= 0.05;
            }
            """, new object[] { selector, property, expected });

    private static async Task<double[]> ReadCorners(IPage page, string selector) =>
        await page.EvaluateAsync<double[]>("""
            sel => {
              const cs = getComputedStyle(document.querySelector(sel));
              return [parseFloat(cs.borderTopRightRadius), parseFloat(cs.borderTopLeftRadius)];
            }
            """, selector);
}
