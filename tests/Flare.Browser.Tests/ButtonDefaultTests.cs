using Flare.Css;
using Flare.Theme.FluentUI2.Tokens;
using Microsoft.Playwright;
using static Flare.Css.Tokens.Vars;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The plain FlareButton is the theme's ordinary button (ButtonVariant.Default), not an explicit
/// Filled one. Each theme decides its paint; an explicit Color still wins, and an explicit variant
/// keeps its own look. Verified in a real browser because the answer is a cascade of theme tokens,
/// state layers and variant rules that no unit test can compose.
/// </summary>
public sealed class ButtonDefaultTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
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
    public async Task TheDefaultVariantTakesTheThemesOrdinaryButtonPaint(string theme, string mode)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/button-default/{theme}/{mode}");

        var root = page.Locator($".button-default.{Css.Classes.Theme.ForTheme(theme)}.{Css.Classes.Theme.Mode(mode == "dark")}");
        await Expect(root).ToBeVisibleAsync();
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            """
            tokens => tokens.every(token =>
                Boolean(getComputedStyle(document.querySelector('.button-default')).getPropertyValue(token).trim()))
            """,
            new[] { Css.Tokens.Button.DefaultContainer, Css.Tokens.Button.DefaultContent });

        var plain = root.Locator("#plain");
        Assert.True(await plain.EvaluateAsync<bool>($"el => el.classList.contains('{Css.Classes.Button.Default}')"));

        // The ordinary button is the theme's own pair, not the explicit Filled pair.
        await Expect(plain).ToHaveCSSAsync(
            "background-color", await ResolveFillAsync(plain, theme, Var(Css.Tokens.Button.DefaultContainer)));
        await Expect(plain).ToHaveCSSAsync(
            "color", await ResolveColorAsync(plain, Var(Css.Tokens.Button.DefaultContent)));
        await Expect(root.Locator("#plain-icon").Locator($".{Css.Classes.Icon.Root}"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(plain, Var(Css.Tokens.Button.DefaultContent)));

        // Explicit Text without a colour is the theme's neutral text role; an explicit Color wins.
        var text = root.Locator("#text");
        var neutralText = await ResolveColorAsync(text, Var(Css.Tokens.Button.TextContent));
        var primary = await ResolveColorAsync(root, Var(Css.Tokens.Color.Primary));
        await Expect(text).ToHaveCSSAsync("color", neutralText);
        // Fluent and Visual Studio name a neutral chrome role for an uncoloured command; the Material
        // languages keep the accent as their established text-button colour.
        if (theme is "fluent2" or "visualstudio")
            Assert.NotEqual(primary, neutralText);
        else
            Assert.Equal(primary, neutralText);
        await Expect(root.Locator("#text-on-surface"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(root, Var(Css.Tokens.Color.OnSurface)));
        await Expect(root.Locator("#text-primary"))
            .ToHaveCSSAsync("color", primary);

        // Fluent's ordinary button is the neutral Secondary pair, so it must not resolve to the Filled
        // pair; every other theme keeps its established filled default. Visual Studio's ordinary and
        // filled commands share the same neutral well, so equality there is the intended answer.
        var defaultFill = await ResolveColorAsync(plain, Var(Css.Tokens.Button.DefaultContainer));
        var filledFill = await ResolveColorAsync(root, Var(Css.Tokens.Button.FilledContainer));
        if (theme == "fluent2")
            Assert.NotEqual(filledFill, defaultFill);
        else
            Assert.Equal(filledFill, defaultFill);

        // Explicit Filled keeps the filled pair, with and without a colour role.
        await Expect(root.Locator("#filled")).ToHaveCSSAsync(
            "background-color",
            await ResolveFillAsync(root.Locator("#filled"), theme, Var(Css.Tokens.Button.FilledContainer)));
        await Expect(root.Locator("#filled-primary")).ToHaveCSSAsync(
            "background-color",
            await ResolveFillAsync(root.Locator("#filled-primary"), theme, Var(Css.Tokens.Color.Primary)));

        // Keyboard focus: the first Tab reaches the first button and shows a ring - an outline in most
        // themes, the Liquid Glass glow shadow in its own.
        await page.EvaluateAsync("() => document.activeElement?.blur()");
        await page.Keyboard.PressAsync("Tab");
        Assert.Equal("plain", await page.EvaluateAsync<string>("() => document.activeElement?.id"));
        Assert.True(await plain.EvaluateAsync<bool>("el => el.matches(':focus-visible')"));
        var ring = await plain.EvaluateAsync<string[]>(
            "el => { const s = getComputedStyle(el); return [s.outlineStyle, s.boxShadow]; }");
        Assert.True(ring[0] != "none" || ring[1] != "none", "The keyboard-focused button shows no ring.");
        await plain.EvaluateAsync("el => el.blur()");

        // Hover and press: every theme lights the state layer or repaints the control, and the pressed
        // state differs from the hovered one. Polling because the state change is a transition.
        await page.Mouse.MoveAsync(0, 0);
        var rest = await SnapshotAsync(plain);
        await plain.HoverAsync();
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#plain'), '::before').opacity === '1'");
        var hovered = await SnapshotAsync(plain);
        Assert.True(hovered != rest, "Hover did not change the button's paint.");

        var pressed = hovered;
        var deadline = DateTime.UtcNow.AddSeconds(2);
        await page.Mouse.DownAsync();
        while (pressed == hovered && DateTime.UtcNow < deadline)
        {
            pressed = await SnapshotAsync(plain);
            if (pressed == hovered) await Task.Delay(50, TestContext.Current.CancellationToken);
        }

        await page.Mouse.UpAsync();
        Assert.True(pressed != hovered, "Press did not change the button's paint.");
    }

    [Fact]
    public async Task CopyFeedbackKeepsTheDefaultButtonForeground()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            Permissions = ["clipboard-read", "clipboard-write"],
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/button-default/md3/light");
        await BrowserReady.WaitAsync(page);

        var button = page.Locator("#copy-default");
        var foreground = await ResolveColorAsync(button, Var(Css.Tokens.Button.DefaultContent));
        await Expect(button).ToHaveCSSAsync("color", foreground);
        var icon = button.Locator($".{Css.Classes.Icon.Root}");
        var initialMarkup = await icon.InnerHTMLAsync();

        await button.ClickAsync();

        var copied = page.Locator($"#copy-default.{Css.Classes.Clipboard.Copied}");
        await Expect(copied).ToHaveCSSAsync("color", foreground);
        Assert.NotEqual(initialMarkup, await icon.InnerHTMLAsync());
        Assert.Equal("Copied value", await page.EvaluateAsync<string>("() => navigator.clipboard.readText()"));
    }

    // TASK-1389: Fluent UI 2's ordinary (secondary) and outlined buttons firm up the stroke on hover
    // and press - colorNeutralStroke1Hover/Pressed, the theme's stroke roles. The strokes are button
    // tokens now, and the theme assigns the roles unchanged, so the computed colours stay as before.
    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    public async Task Fluent_HoverAndPressBordersTakeTheNeutralStrokeRoles(string mode)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/button-default/fluent2/{mode}");

        var root = page.Locator($".button-default.{Css.Classes.Theme.ForTheme("fluent2")}.{Css.Classes.Theme.Mode(mode == "dark")}");
        await Expect(root).ToBeVisibleAsync();
        await BrowserReady.WaitAsync(page);
        var hoverBorder = await ResolveColorAsync(root, $"var({FluentCssVars.StrokeHover})");
        var pressedBorder = await ResolveColorAsync(root, $"var({FluentCssVars.StrokePressed})");

        foreach (var id in new[] { "plain", "outlined" })
            await AssertBorderStatesAsync(page, root.Locator($"#{id}"), hoverBorder, pressedBorder);
    }

    // An explicit Color still wins over the token: Fluent's outlined button used to drop its coloured
    // border on hover and press because the theme rule read the neutral stroke directly.
    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    public async Task Fluent_OutlinedWithColorKeepsItsBorderOnHoverAndPress(string mode)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/button-default/fluent2/{mode}");

        var root = page.Locator($".button-default.{Css.Classes.Theme.ForTheme("fluent2")}.{Css.Classes.Theme.Mode(mode == "dark")}");
        await Expect(root).ToBeVisibleAsync();
        await BrowserReady.WaitAsync(page);
        var error = await ResolveColorAsync(root, Var(Css.Tokens.Color.Error));
        var button = root.Locator("#outlined-error");

        await page.Mouse.MoveAsync(0, 0);
        await Expect(button).ToHaveCSSAsync("border-top-color", error);
        await AssertBorderStatesAsync(page, button, error, error);
    }

    // A theme derived from Fluent UI 2 that repaints the ordinary button as a filled primary command
    // keeps its own border on hover and press through the button tokens; before they existed the
    // Fluent rule put the neutral stroke on it.
    [Fact]
    public async Task DerivedTheme_KeepsItsOrdinaryBorderOnHoverAndPress()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/button-default/derived-default/light");

        var root = page.Locator($".button-default.{Css.Classes.Theme.ForTheme("derived-default")}");
        await Expect(root).ToBeVisibleAsync();
        await BrowserReady.WaitAsync(page);
        var primary = await ResolveColorAsync(root, Var(Css.Tokens.Color.Primary));
        var plain = root.Locator("#plain");

        await Expect(plain).ToHaveCSSAsync("background-color", primary);
        await page.Mouse.MoveAsync(0, 0);
        await Expect(plain).ToHaveCSSAsync("border-top-color", primary);
        await AssertBorderStatesAsync(page, plain, primary, primary);
    }

    private static async Task AssertBorderStatesAsync(IPage page, ILocator button, string hoverBorder, string pressedBorder)
    {
        await page.Mouse.MoveAsync(0, 0);
        await button.HoverAsync();
        await WaitForBorderAsync(button, hoverBorder, "hover");
        await page.Mouse.DownAsync();
        await WaitForBorderAsync(button, pressedBorder, "press");
        await page.Mouse.UpAsync();
        await page.Mouse.MoveAsync(0, 0);
    }

    private static async Task WaitForBorderAsync(ILocator button, string expected, string state)
    {
        var deadline = DateTime.UtcNow.AddSeconds(3);
        string actual;
        while ((actual = await button.EvaluateAsync<string>("el => getComputedStyle(el).borderTopColor")) != expected
               && DateTime.UtcNow < deadline)
            await Task.Delay(50, TestContext.Current.CancellationToken);
        Assert.True(actual == expected, $"The border on {state} is {actual}, expected {expected}.");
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

    // Everything a state can repaint, the state layer included; one string so the comparison is exact.
    private static Task<string> SnapshotAsync(ILocator element) =>
        element.EvaluateAsync<string>(
            """
            el => {
                const s = getComputedStyle(el);
                const b = getComputedStyle(el, '::before');
                return [
                    s.backgroundColor, s.backgroundImage, s.borderTopColor, s.boxShadow, s.filter,
                    s.borderTopLeftRadius, b.backgroundColor, b.opacity, b.transform
                ].join('|');
            }
            """);
}
