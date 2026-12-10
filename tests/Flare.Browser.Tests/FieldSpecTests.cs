using Flare.Css;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>MD3 Expressive field probes: the default step reads BodyLarge with the 56dp field's
/// 16dp inset, and the explicit outlined variant recolours its whole frame on hover and when it is
/// disabled - the bottom indicator alone is a filled-field state.</summary>
public sealed class FieldSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task MdFieldUsesBodyLargeAndTheSpecInset()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'md3-expressive');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var control = $"#field-md .{Css.Classes.Input.Control}";
        var well = $"#field-md .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme("md3-expressive")} {control}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The theme lands after the first render, so the step's text size settles after a paint.
        await page.WaitForFunctionAsync(
            "sel => getComputedStyle(document.querySelector(sel)).fontSize === '16px'", control);

        var values = await page.EvaluateAsync<string[]>(
            """
            ([controlSel, wellSel]) => {
              const text = getComputedStyle(document.querySelector(controlSel));
              const field = getComputedStyle(document.querySelector(wellSel));
              return [text.fontSize, text.paddingLeft, field.height];
            }
            """,
            new[] { control, well });

        Assert.Equal("16px", values[0]); // BodyLarge - the spec's input role at the standard height
        Assert.Equal("16px", values[1]); // the 56dp field's 16dp inline inset
        Assert.Equal("56px", values[2]); // Md is the spec's single field height
    }

    [Fact]
    public async Task OutlinedFieldRecoloursTheWholeFrameOnHoverAndWhenDisabled()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'md3-expressive');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var frame = $"#field-outlined .{Css.Classes.Input.Field}";
        var disabledFrame = $"#field-outlined-disabled .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme("md3-expressive")} {frame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        var rested = await page.EvaluateAsync<string[]>(
            """
            sel => {
              const s = getComputedStyle(document.querySelector(sel));
              return [s.borderTopColor, s.borderLeftColor, s.borderBottomColor];
            }
            """,
            frame);

        await page.Locator(frame).HoverAsync();
        await page.WaitForFunctionAsync(
            """
            ([sel, token]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(token).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return s.borderTopColor === expected && s.borderRightColor === expected
                  && s.borderBottomColor === expected && s.borderLeftColor === expected;
            }
            """,
            new[] { frame, Css.Tokens.Color.OnSurface });

        var hovered = await page.EvaluateAsync<string[]>(
            """
            sel => {
              const s = getComputedStyle(document.querySelector(sel));
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor];
            }
            """,
            frame);
        Assert.All(hovered, color => Assert.Equal(hovered[0], color));
        Assert.NotEqual(rested[0], hovered[0]);

        var errorFrame = $"#field-outlined-error .{Css.Classes.Input.Field}";
        await page.Locator(errorFrame).HoverAsync();
        await page.WaitForFunctionAsync(
            """
            ([sel, token]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(token).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return s.borderTopColor === expected && s.borderRightColor === expected
                  && s.borderBottomColor === expected && s.borderLeftColor === expected;
            }
            """,
            new[] { errorFrame, Css.Tokens.InputField.ErrorHoverIndicator });
        var errored = await page.EvaluateAsync<string[]>(
            """
            ([sel, token]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(token).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor, expected];
            }
            """,
            new[] { errorFrame, Css.Tokens.InputField.ErrorHoverIndicator });
        Assert.Equal(errored[4], errored[0]);
        Assert.Equal(errored[0], errored[1]);
        Assert.Equal(errored[0], errored[2]);
        Assert.Equal(errored[0], errored[3]);

        var disabled = await page.EvaluateAsync<string[]>(
            """
            ([sel, token]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(token).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor, expected];
            }
            """,
            new[] { disabledFrame, Css.Tokens.InputField.DisabledIndicator });
        Assert.Equal(disabled[4], disabled[0]);
        Assert.Equal(disabled[0], disabled[1]);
        Assert.Equal(disabled[0], disabled[2]);
        Assert.Equal(disabled[0], disabled[3]);
    }
}
