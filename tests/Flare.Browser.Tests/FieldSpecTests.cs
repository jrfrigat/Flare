using Flare.Css;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Material field probes: the default step reads BodyLarge with the spec field's 16dp inset,
/// and the explicit outlined variant recolours its whole frame on hover, error-hover and when it is
/// disabled - the bottom indicator alone is a filled-field state.</summary>
public sealed class FieldSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("md3-expressive", 56)]
    [InlineData("md3", 40)]
    [InlineData("md2", 36)]
    public async Task MdFieldUsesBodyLargeAndTheSpecInset(string theme, int height)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync($"localStorage.setItem('flare-theme', '{theme}');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var control = $"#field-md .{Css.Classes.Input.Control}";
        var well = $"#field-md .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme(theme)} {control}");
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
        Assert.Equal("16px", values[1]); // the spec field's 16dp inline inset
        Assert.Equal($"{height}px", values[2]);
    }

    [Theory]
    [InlineData("md3-expressive")]
    [InlineData("md3")]
    [InlineData("md2")]
    public async Task OutlinedFieldRecoloursTheWholeFrameOnHoverAndWhenDisabled(string theme)
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync($"localStorage.setItem('flare-theme', '{theme}');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var frame = $"#field-outlined .{Css.Classes.Input.Field}";
        var disabledFrame = $"#field-outlined-disabled .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme(theme)} {frame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        var rested = await ReadFrameAsync(page, frame, Css.Tokens.InputField.HoverBorderBottomColor);

        await page.Locator(frame).HoverAsync();
        await WaitForFrameAsync(page, frame, Css.Tokens.InputField.HoverBorderBottomColor);
        var hovered = await ReadFrameAsync(page, frame, Css.Tokens.InputField.HoverBorderBottomColor);
        Assert.All(hovered[..4], color => Assert.Equal(hovered[4], color));
        Assert.NotEqual(rested[0], hovered[0]);

        var errorFrame = $"#field-outlined-error .{Css.Classes.Input.Field}";
        await page.Locator(errorFrame).HoverAsync();
        await WaitForFrameAsync(page, errorFrame, Css.Tokens.InputField.ErrorHoverIndicator);
        var errored = await ReadFrameAsync(page, errorFrame, Css.Tokens.InputField.ErrorHoverIndicator);
        Assert.All(errored[..4], color => Assert.Equal(errored[4], color));

        await WaitForFrameAsync(page, disabledFrame, Css.Tokens.InputField.Outlined.DisabledBorderColor);
        var disabled = await ReadFrameAsync(
            page, disabledFrame, Css.Tokens.InputField.Outlined.DisabledBorderColor);
        Assert.All(disabled[..4], color => Assert.Equal(disabled[4], color));
    }

    private static Task WaitForFrameAsync(IPage page, string selector, string token) =>
        page.WaitForFunctionAsync(
            """
            ([sel, name]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(name).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return s.borderTopColor === expected && s.borderRightColor === expected
                  && s.borderBottomColor === expected && s.borderLeftColor === expected;
            }
            """,
            new[] { selector, token });

    private static Task<string[]> ReadFrameAsync(IPage page, string selector, string token) =>
        page.EvaluateAsync<string[]>(
            """
            ([sel, name]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(name).trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor, expected];
            }
            """,
            new[] { selector, token });
}
