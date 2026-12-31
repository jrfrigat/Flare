using Flare.Css;
using Microsoft.Playwright;
using static Flare.Css.Tokens.Vars;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

public sealed class CommandColorTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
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
    public async Task MenusAndToolCommandsUseNeutralDefaults(string theme, string mode)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        page.SetDefaultTimeout(8000);
        await page.GotoAsync($"{fixture.BaseUrl}/command-colors/{theme}/{mode}");


        await BrowserReady.WaitAsync(page);
        var modeClass = Css.Classes.Theme.Mode(mode == "dark");
        var root = page.Locator($".command-colors.{Css.Classes.Theme.ForTheme(theme)}.{modeClass}");
        await Expect(root).ToBeVisibleAsync();
        await page.WaitForFunctionAsync(
            "token => Boolean(getComputedStyle(document.querySelector('.command-colors')).getPropertyValue(token).trim())",
            Css.Tokens.Button.TextContent);

        // The toolbar has no edge of its own in any theme, and its outer block margin comes from the
        // theme's spacing grid - the dense variant included.
        foreach (var commandId in new[] { "#toolbar-text", "#toolbar-dense-text" })
        {
            var toolbar = root.Locator(commandId).Locator(
                "xpath=ancestor::div[contains(concat(' ', normalize-space(@class), ' '), ' flare-toolbar ')][1]");
            await Expect(toolbar).ToHaveCSSAsync("border-bottom-width", "0px");
            var margins = await toolbar.EvaluateAsync<string[]>(
                "el => { const s = getComputedStyle(el); return [s.marginTop, s.marginBottom]; }");
            Assert.Equal(margins[0], margins[1]);
            Assert.NotEqual("0px", margins[0]);
        }

        var neutralText = await ResolveColorAsync(root, Var(Css.Tokens.Color.OnSurface));
        foreach (var command in new[] { "#menu-bar-command", "#menu-command", "#toolbar-text", "#toolbox-text", "#toolbar-filled", "#toolbox-filled" })
        {
            await Expect(root.Locator(command)).ToHaveCSSAsync("color", neutralText);
        }

        await root.Locator("#menu-bar-command").ClickAsync();
        var openItem = root.GetByRole(AriaRole.Menuitem, new() { Name = "Open" });
        await Expect(openItem).ToHaveCSSAsync("color", neutralText);
        await openItem.ClickAsync();
        await Expect(openItem).ToBeHiddenAsync();

        await root.Locator("#menu-command").ClickAsync();
        await Expect(root.GetByRole(AriaRole.Menuitem, new() { Name = "Refresh" })).ToHaveCSSAsync("color", neutralText);
        var otherMenu = root.GetByRole(AriaRole.Menu, new() { Name = "Other commands" });
        await Expect(otherMenu).Not.ToHaveAttributeAsync("data-flare-menu-pending", string.Empty);
        await page.Keyboard.PressAsync("Escape");
        await otherMenu.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
        await page.Mouse.MoveAsync(0, 0);

        var neutralFill = root.Locator("#neutral-fill-reference");
        foreach (var property in new[] { "background-color", "background-image", "border-top-color", "box-shadow" })
        {
            var expected = await neutralFill.EvaluateAsync<string>(
                "(el, property) => getComputedStyle(el).getPropertyValue(property)", property);
            await Expect(root.Locator("#toolbar-filled")).ToHaveCSSAsync(property, expected);
            await Expect(root.Locator("#toolbox-filled")).ToHaveCSSAsync(property, expected);
        }

        await Expect(root.Locator("#toolbar-primary-text"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(root, Var(Css.Tokens.Color.Primary)));
        await Expect(root.Locator("#toolbar-primary-filled"))
            .ToHaveCSSAsync("background-color", await ResolveFillAsync(root, theme, Var(Css.Tokens.Color.Primary)));
        await Expect(root.Locator("#standalone-text"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(root, Var(Css.Tokens.Button.TextContent)));
        await Expect(root.Locator("#standalone-filled"))
            .ToHaveCSSAsync("background-color", await ResolveFillAsync(root, theme, Var(Css.Tokens.Button.FilledContainer)));

        await root.GetByRole(AriaRole.Button, new() { Name = "More options" }).ClickAsync();
        await Expect(root.Locator("#popover-action"))
            .ToHaveCSSAsync("color", await ResolveColorAsync(root, Var(Css.Tokens.Button.TextContent)));
    }

    private static Task<string> ResolveFillAsync(ILocator root, string theme, string value) =>
        ResolveColorAsync(root, theme == "liquid-glass" ? $"color-mix(in srgb, {value} 88%, transparent)" : value);

    private static Task<string> ResolveColorAsync(ILocator root, string value) =>
        root.EvaluateAsync<string>(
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
