using Flare.Css;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2.Tokens;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Field probes against the family specs: the default step carries the theme's own input text
/// size and inset, the explicit outlined variant recolours its whole frame on hover, error-hover and
/// when disabled, and Fluent's outline appearance keeps its two-tone stroke.</summary>
public sealed class FieldSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("md3-expressive", 56, 16, 16)]
    [InlineData("md3", 40, 16, 16)]
    [InlineData("md2", 36, 16, 16)]
    [InlineData("fluent2", 32, 14, 12)]
    public async Task MdFieldUsesTheThemesTextAndInset(string theme, int height, int fontSize, int padding)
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
            $"sel => getComputedStyle(document.querySelector(sel)).fontSize === '{fontSize}px'", control);

        var values = await page.EvaluateAsync<string[]>(
            """
            ([controlSel, wellSel]) => {
              const text = getComputedStyle(document.querySelector(controlSel));
              const field = getComputedStyle(document.querySelector(wellSel));
              return [text.fontSize, text.paddingLeft, field.height];
            }
            """,
            new[] { control, well });

        Assert.Equal($"{fontSize}px", values[0]);
        Assert.Equal($"{padding}px", values[1]);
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

    [Fact]
    public async Task FluentFieldKeepsTheTwoToneOutline()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'fluent2');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var frame = $"#field-outlined .{Css.Classes.Input.Field}";
        var disabledFrame = $"#field-outlined-disabled .{Css.Classes.Input.Field}";
        var errorFrame = $"#field-outlined-error .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("fluent2")} {frame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        // Resting outline: neutral sides and the darker accessible bottom edge. The theme lands after
        // the first render, so wait for the resting frame to settle on its tokens.
        await WaitForFramePairAsync(
            page, frame, Css.Tokens.Color.Outline, Css.Tokens.Color.OnSurfaceVariant);
        var resting = await ReadFramePairAsync(
            page, frame, Css.Tokens.Color.Outline, Css.Tokens.Color.OnSurfaceVariant);
        Assert.Equal(resting[4], resting[0]);
        Assert.Equal(resting[5], resting[2]);

        // Hover moves each half to its own v9 step.
        await page.Locator(frame).HoverAsync();
        await WaitForFramePairAsync(
            page, frame, FluentCssVars.StrokeHover, FluentCssVars.StrokeAccessibleHover);
        var hovered = await ReadFramePairAsync(
            page, frame, FluentCssVars.StrokeHover, FluentCssVars.StrokeAccessibleHover);
        Assert.Equal(hovered[4], hovered[0]);
        Assert.Equal(hovered[5], hovered[2]);

        // Disabled: one stroke on all four sides, on the theme's disabled fill.
        var disabled = await page.EvaluateAsync<string[]>(
            """
            ([sel, borderName, bgName]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = (name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor,
                      s.backgroundColor, probe(borderName), probe(bgName)];
            }
            """,
            new[] { disabledFrame, FluentCssVars.DisabledBorder, FluentCssVars.DisabledBg });
        Assert.All(disabled[..4], color => Assert.Equal(disabled[5], color));
        Assert.Equal(disabled[6], disabled[4]);

        // Invalid: the whole frame is the error colour.
        var error = await ReadFrameAsync(page, errorFrame, Css.Tokens.Color.Error);
        Assert.All(error[..4], color => Assert.Equal(error[4], color));
    }

    [Fact]
    public async Task AeroFieldKeepsTheSunkenFrame()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'aero');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var defaultFrame = $"#field-md .{Css.Classes.Input.Field}";
        var defaultDisabled = $"#field-md-disabled .{Css.Classes.Input.Field}";
        var outlinedFrame = $"#field-outlined .{Css.Classes.Input.Field}";
        var outlinedDisabled = $"#field-outlined-disabled .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("aero")} {defaultFrame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        // Hover answers with the era's light-blue glow around the whole frame.
        await page.Locator(defaultFrame).HoverAsync();
        await WaitForFrameAsync(page, defaultFrame, AeroCssVars.Glow);
        var hovered = await ReadFrameAsync(page, defaultFrame, AeroCssVars.Glow);
        Assert.All(hovered[..4], color => Assert.Equal(hovered[4], color));

        // A disabled well dims all four sides, on the default and the explicit outlined variant.
        await WaitForFrameAsync(page, defaultDisabled, Css.Tokens.InputField.DisabledIndicator);
        var disabled = await ReadFrameAsync(page, defaultDisabled, Css.Tokens.InputField.DisabledIndicator);
        Assert.All(disabled[..4], color => Assert.Equal(disabled[4], color));

        var outlined = await ReadFrameAsync(page, outlinedDisabled, Css.Tokens.InputField.DisabledIndicator);
        Assert.All(outlined[..4], color => Assert.Equal(outlined[4], color));

        // The explicit outlined field takes the same hover glow.
        await page.Locator(outlinedFrame).HoverAsync();
        await WaitForFrameAsync(page, outlinedFrame, AeroCssVars.Glow);
    }

    [Fact]
    public async Task LiquidGlassFieldKeepsTheBorderlessWell()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'liquid-glass');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var defaultFrame = $"#field-md .{Css.Classes.Input.Field}";
        var disabledFrame = $"#field-md-disabled .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme("liquid-glass")} {defaultFrame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        // Hover adds neither a line nor a wash - the sheen and the fill carry the feedback.
        await page.Locator(defaultFrame).HoverAsync();
        await page.WaitForFunctionAsync(
            """
            sel => {
              const s = getComputedStyle(document.querySelector(sel));
              return s.borderBottomColor === 'rgba(0, 0, 0, 0)' && s.backgroundImage === 'none';
            }
            """,
            defaultFrame);

        // Disabled keeps the translucent fill and draws no underline.
        var disabled = await page.EvaluateAsync<string[]>(
            """
            ([sel, fillName]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue(fillName).trim();
              document.body.appendChild(probe);
              const fill = getComputedStyle(probe).color;
              probe.remove();
              return [s.backgroundColor, s.borderBottomColor, fill];
            }
            """,
            new[] { disabledFrame, Css.Tokens.InputField.FilledBg });
        Assert.Equal(disabled[2], disabled[0]);
        Assert.Equal("rgba(0, 0, 0, 0)", disabled[1]);
    }

    [Fact]
    public async Task VisualStudioFieldFirmsTheWholeStroke()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("""
            localStorage.setItem('flare-theme', 'visualstudio');
            localStorage.setItem('flare-palette', 'vs-blue');
            localStorage.setItem('flare-mode', 'dark');
            """);
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/field-spec");
        var frame = $"#field-md .{Css.Classes.Input.Field}";
        var disabledFrame = $"#field-md-disabled .{Css.Classes.Input.Field}";
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme("visualstudio")} {frame}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");

        // Hover firms the whole boxed stroke, not just the bottom edge.
        await page.Locator(frame).HoverAsync();
        await WaitForFrameAsync(page, frame, Css.Tokens.InputField.HoverBorderBottomColor);
        var hovered = await ReadFrameAsync(page, frame, Css.Tokens.InputField.HoverBorderBottomColor);
        Assert.All(hovered[..4], color => Assert.Equal(hovered[4], color));

        // A disabled well takes the shell's divider on all four sides.
        await WaitForFrameAsync(page, disabledFrame, Css.Tokens.InputField.DisabledIndicator);
        var disabled = await ReadFrameAsync(page, disabledFrame, Css.Tokens.InputField.DisabledIndicator);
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

    private static Task WaitForFramePairAsync(
        IPage page, string selector, string topToken, string bottomToken) =>
        page.WaitForFunctionAsync(
            """
            ([sel, topName, bottomName]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = (name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              const top = probe(topName);
              const bottom = probe(bottomName);
              return s.borderTopColor === top && s.borderRightColor === top
                  && s.borderLeftColor === top && s.borderBottomColor === bottom;
            }
            """,
            new[] { selector, topToken, bottomToken });

    private static Task<string[]> ReadFramePairAsync(
        IPage page, string selector, string topToken, string bottomToken) =>
        page.EvaluateAsync<string[]>(
            """
            ([sel, topName, bottomName]) => {
              const el = document.querySelector(sel);
              const s = getComputedStyle(el);
              const probe = (name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              return [s.borderTopColor, s.borderRightColor, s.borderBottomColor, s.borderLeftColor,
                      probe(topName), probe(bottomName)];
            }
            """,
            new[] { selector, topToken, bottomToken });
}
