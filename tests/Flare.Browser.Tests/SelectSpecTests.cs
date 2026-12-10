using Flare.Css;
using Flare.Theme.LiquidGlass;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Material selection: the trigger keeps the field step, and the open popup is the theme's
/// menu surface - the Expressive 16/44/4 panel or the baseline 4/48/0 one - while the selected row
/// takes the theme's selected list paint.</summary>
public sealed class SelectSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("md3-expressive", "16px", "44px", "4px", 56, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    [InlineData("md3", "4px", "48px", "0px", 40, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    [InlineData("md2", "4px", "48px", "0px", 36, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    [InlineData("fluent2", "4px", "0px", "0px", 32, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    [InlineData("aero", "2px", "48px", "0px", 28, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    // Liquid Glass draws its popup with a composite glass frame (tint + rim + float shadow), so the
    // shadow is not one menu token; the panel fill is the theme's content tint.
    [InlineData("liquid-glass", "6px", "48px", "0px", 44, LiquidGlassCssVars.ContentTint, "")]
    [InlineData("visualstudio", "6px", "22px", "4px", 28, Css.Tokens.MenuPanel.Bg, Css.Tokens.MenuPanel.Shadow)]
    public async Task SelectPopupUsesTheThemeMenuSurface(
        string theme, string panelRadius, string itemHeight, string itemRadius, int triggerHeight,
        string panelBgToken, string panelShadowToken)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync($"localStorage.setItem('flare-theme', '{theme}');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/select-spec");
        var trigger = $"#spec-select .{Css.Classes.Select.Control}";
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme(theme)} {trigger}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        await page.Locator(trigger).ClickAsync();
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Listbox.Root}", new() { State = WaitForSelectorState.Visible });
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        var panel = $".{Css.Classes.Listbox.Root}";
        var option = $".{Css.Classes.Listbox.Option}";
        var selected = $".{Css.Classes.Listbox.OptionSelected}";
        // The selected row's fill transitions in after the popup mounts; read it once it has landed.
        await page.WaitForFunctionAsync(
            """
            ([sel, token]) => {
              const el = document.querySelector(sel);
              const probe = (v) => {
                const p = document.createElement('span');
                p.style.color = v;
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              const expected = probe(getComputedStyle(el).getPropertyValue(token).trim());
              return probe(getComputedStyle(el).backgroundColor) === expected;
            }
            """,
            new[] { selected, Css.Tokens.ListField.ItemSelectedBg });
        var values = await page.EvaluateAsync<string[]>(
            """
            ([panelSel, optionSel, selectedSel, triggerSel, radiusName, bgName, shadowName,
              heightName, itemRadiusName, selectedBgName, selectedColorName]) => {
              const panelEl = document.querySelector(panelSel);
              const ps = getComputedStyle(panelEl);
              // The ends mirror the panel with the larger end radius, so read a middle row for the
              // item's own radius.
              const options = document.querySelectorAll(optionSel);
              const optionEl = options[1] ?? options[0];
              const os = getComputedStyle(optionEl);
              const selectedEl = document.querySelector(selectedSel);
              const ss = getComputedStyle(selectedEl);
              const probe = (name, property) => {
                const p = document.createElement('span');
                p.style[property] = getComputedStyle(panelEl).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const v = getComputedStyle(p)[property];
                p.remove();
                return v;
              };
              // r/g/b colours serialize as rgb() or rgba(..., 1) depending on the transition state;
              // reparse both sides so the comparison is about the colour, not its spelling.
              const norm = (v) => {
                const q = document.createElement('span');
                q.style.color = v;
                document.body.appendChild(q);
                const c = getComputedStyle(q).color;
                q.remove();
                return c;
              };
              return [
                ps.borderRadius, probe(radiusName, 'borderRadius'),
                norm(ps.backgroundColor), norm(probe(bgName, 'color')),
                ps.boxShadow, probe(shadowName, 'boxShadow'),
                os.minHeight, probe(heightName, 'minHeight'),
                os.borderRadius, probe(itemRadiusName, 'borderRadius'),
                norm(ss.backgroundColor), norm(probe(selectedBgName, 'color')),
                norm(ss.color), norm(probe(selectedColorName, 'color')),
                document.querySelector(triggerSel).getBoundingClientRect().height
              ];
            }
            """,
            new[]
            {
                panel, option, selected, trigger,
                Css.Tokens.MenuPanel.Radius, panelBgToken, panelShadowToken,
                Css.Tokens.MenuPanel.ItemHeight, Css.Tokens.MenuPanel.ItemRadius,
                Css.Tokens.ListField.ItemSelectedBg, Css.Tokens.ListField.ItemSelectedColor,
            });

        Assert.Equal(values[1], values[0]);   // panel radius = the theme's menu panel radius
        Assert.Equal(values[3], values[2]);   // panel fill = the theme's menu panel fill
        if (!string.IsNullOrEmpty(panelShadowToken))
        {
            Assert.Equal(values[5], values[4]); // panel shadow = the theme's menu panel shadow
        }
        Assert.Equal(values[7], values[6]);   // row height = the theme's menu item height
        Assert.Equal(values[9], values[8]);   // row radius = the theme's menu item radius
        Assert.Equal(values[11], values[10]); // selected fill = the theme's selected list row
        Assert.Equal(values[13], values[12]); // selected text = the theme's selected list row

        Assert.Equal(panelRadius, values[0]);
        Assert.Equal(itemHeight, values[6]);
        Assert.Equal(itemRadius, values[8]);
        Assert.InRange(double.Parse(values[14]), triggerHeight - 0.5, triggerHeight + 0.5);
    }
}
