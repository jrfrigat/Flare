using Flare.Css;
using Flare.Theme.LiquidGlass;
using Microsoft.Playwright;
using static Flare.Css.Tokens.Vars;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Menus and IDE command surfaces are neutral chrome by default: a plain FlareButton in a menu bar,
/// toolbar or tool panel takes the active theme's on-surface text on the neutral command well. An
/// explicit Color still wins, and menu items (submenu included) keep neutral labels and icons while
/// disabled and checked states stay distinguishable. A real browser is required - the answer is the
/// product of two scopes, variant tokens and theme state layers.
/// </summary>
public sealed class IdeMenuColorTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    public static TheoryData<string, string> ThemeModes()
    {
        var cases = new TheoryData<string, string>();
        foreach (var theme in new[] { "md2", "md3", "md3-expressive", "fluent2", "aero", "liquid-glass", "visualstudio" })
        {
            cases.Add(theme, "light");
            cases.Add(theme, "dark");
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(ThemeModes))]
    public async Task MenusAndCommandsStayNeutralUnlessColoured(string theme, string mode)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/ide-menu-colors/{theme}/{mode}");


        await BrowserReady.WaitAsync(page);
        var root = page.Locator($".ide-menu-colors.{Css.Classes.Theme.ForTheme(theme)}.{Css.Classes.Theme.Mode(mode == "dark")}");
        await Expect(root).ToBeVisibleAsync();
        await page.WaitForFunctionAsync(
            "token => Boolean(getComputedStyle(document.querySelector('.ide-menu-colors')).getPropertyValue(token).trim())",
            Css.Tokens.Button.DefaultContainer);

        var neutralText = await ResolveColorAsync(root, Var(Css.Tokens.Color.OnSurface));
        var neutralIcon = await ResolveColorAsync(root, Var(Css.Tokens.Color.OnSurfaceVariant));
        var primary = await ResolveColorAsync(root, Var(Css.Tokens.Color.Primary));
        var commandFill = await ResolveFillAsync(root, theme, Var(Css.Tokens.Color.SurfaceContainerHigh));

        // A plain FlareButton is a command: neutral content on the neutral well, not the accent.
        var plainMenu = root.Locator("#plain-menu");
        await Expect(plainMenu).ToHaveCSSAsync("color", neutralText);
        await Expect(plainMenu).ToHaveCSSAsync("background-color", commandFill);
        await Expect(root.Locator("#text-menu")).ToHaveCSSAsync("color", neutralText);
        await Expect(root.Locator("#accent-menu")).ToHaveCSSAsync("color", primary);

        // Toolbar and tool-panel commands take the same paint, whichever surface they sit on.
        foreach (var id in new[] { "#toolbar-plain", "#panel-toolbar-plain", "#panel-plain" })
        {
            await Expect(root.Locator(id)).ToHaveCSSAsync("color", neutralText);
            await Expect(root.Locator(id)).ToHaveCSSAsync("background-color", commandFill);
        }

        await Expect(root.Locator("#toolbar-text")).ToHaveCSSAsync("color", neutralText);
        await Expect(root.Locator("#toolbar-accent")).ToHaveCSSAsync(
            "background-color", await ResolveFillAsync(root, theme, Var(Css.Tokens.Color.Primary)));

        // Keyboard focus: the first Tab reaches the first command and shows a ring; the paint stays
        // neutral underneath it.
        await page.Keyboard.PressAsync("Tab");
        Assert.Equal("plain-menu", await page.EvaluateAsync<string>("() => document.activeElement?.id"));
        Assert.True(await plainMenu.EvaluateAsync<bool>("el => el.matches(':focus-visible')"));
        var ring = await plainMenu.EvaluateAsync<string[]>(
            "el => { const s = getComputedStyle(el); return [s.outlineStyle, s.boxShadow]; }");
        Assert.True(ring[0] != "none" || ring[1] != "none", "The keyboard-focused command shows no ring.");
        await plainMenu.EvaluateAsync("el => el.blur()");

        // Hover lights the state layer.
        await page.Mouse.MoveAsync(0, 0);
        await plainMenu.HoverAsync();
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#plain-menu'), '::before').opacity === '1'");

        // The open menu keeps the title neutral and paints its panel on the theme's menu surface.
        await plainMenu.ClickAsync();
        var panel = page.GetByRole(AriaRole.Menu, new() { Name = "Plain commands" });
        await Expect(panel).ToBeVisibleAsync();
        // Liquid Glass repaints text-bearing floating surfaces with its own content tint over the
        // token background, so the tint is the surface actually on screen there.
        var panelSurface = theme == "liquid-glass"
            ? Var(LiquidGlassCssVars.ContentTint)
            : Var(Css.Tokens.MenuPanel.Bg);
        await Expect(panel).ToHaveCSSAsync("background-color", await ResolveColorAsync(root, panelSurface));
        await Expect(plainMenu).ToHaveCSSAsync("color", neutralText);

        // Items: neutral label and icon by default; an explicit icon colour wins.
        await Expect(root.Locator($"#plain-item .{Css.Classes.Menu.ItemLabel}"))
            .ToHaveCSSAsync("color", neutralText);
        await Expect(root.Locator($"#plain-item .{Css.Classes.Menu.ItemIcon}"))
            .ToHaveCSSAsync("color", neutralIcon);
        await Expect(root.Locator($"#icon-item .{Css.Classes.Menu.ItemIcon}"))
            .ToHaveCSSAsync("color", primary);

        // A disabled item reads as disabled: repainted in the flat languages, faded in the others.
        var disabled = root.Locator("#disabled-item");
        var disabledColor = await disabled.EvaluateAsync<string>("el => getComputedStyle(el).color");
        var disabledOpacity = await disabled.EvaluateAsync<string>("el => getComputedStyle(el).opacity");
        Assert.True(disabledColor != neutralText || disabledOpacity != "1",
            "The disabled item looks enabled.");

        // A checked item paints its check glyph in the theme's check colour.
        await Expect(root.Locator($"#checked-item .{Css.Classes.Menu.ItemCheckIcon}"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(root, Var(Css.Tokens.MenuPanel.ItemCheckColor)));

        // The submenu trigger and its panel keep the same neutral label.
        var submenu = panel.Locator($".{Css.Classes.Menu.Submenu}");
        await Expect(submenu.Locator($".{Css.Classes.Menu.ItemLabel}"))
            .ToHaveCSSAsync("color", neutralText);
        await submenu.HoverAsync();
        var submenuPanel = submenu.Locator($".{Css.Classes.Menu.SubmenuPanel}");
        await Expect(submenuPanel).ToBeVisibleAsync();
        await Expect(submenuPanel.Locator($"#submenu-item .{Css.Classes.Menu.ItemLabel}"))
            .ToHaveCSSAsync("color", neutralText);

        await page.Keyboard.PressAsync("Escape");
    }

    private static Task<string> ResolveFillAsync(ILocator element, string theme, string value) =>
        ResolveColorAsync(element, theme == "liquid-glass"
            ? $"color-mix(in srgb, {value} 88%, transparent)"
            : value);

    // The probe inherits the element's custom properties and colour, so a layer built on currentColor
    // resolves the same way the element's own state layer does.
    private static Task<string> ResolveColorAsync(ILocator element, string value) =>
        element.EvaluateAsync<string>(
            """
            (el, value) => {
                const probe = document.createElement('span');
                probe.style.color = value;
                el.append(probe);
                const color = getComputedStyle(probe).color;
                probe.remove();
                return color;
            }
            """, value);
}
