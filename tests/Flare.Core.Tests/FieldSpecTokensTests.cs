using Flare.Theme.FluentUI2;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>The outlined field's disabled frame has its own colour: Material draws it at 12% on-surface,
/// lighter than the filled field's 38% indicator. Both Material themes share the value.</summary>
public sealed class FieldSpecTokensTests
{
    private static string ExpectedDisabledFrame() =>
        $"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 12%, transparent)";

    [Fact]
    public void Md3_OutlinedDisabledFrameUsesTheTwelvePercentOutline()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal(ExpectedDisabledFrame(), flat[Css.Tokens.InputField.Outlined.DisabledBorderColor]);
    }

    [Fact]
    public void Expressive_InheritsTheMd3OutlinedDisabledFrame()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal(ExpectedDisabledFrame(), flat[Css.Tokens.InputField.Outlined.DisabledBorderColor]);
    }

    [Fact]
    public void Md2_UsesTheMaterialTwoWashAndFrameValues()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();
        var onSurface = $"var({Css.Tokens.Color.OnSurface})";
        var surface = $"var({Css.Tokens.Color.Surface})";

        Assert.Equal($"color-mix(in srgb, {onSurface} 4%, {surface})", flat[Css.Tokens.InputField.FilledBg]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 4%, {surface})", flat[Css.Tokens.InputField.Filled.Bg]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 2%, {surface})", flat[Css.Tokens.InputField.DisabledBg]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 42%, transparent)", flat[Css.Tokens.InputField.BorderBottomColor]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 87%, transparent)", flat[Css.Tokens.InputField.HoverBorderBottomColor]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 38%, transparent)", flat[Css.Tokens.InputField.Outlined.BorderColor]);
        Assert.Equal($"color-mix(in srgb, {onSurface} 6%, transparent)", flat[Css.Tokens.InputField.Outlined.DisabledBorderColor]);
        Assert.StartsWith("inset 0 -2px", flat[Css.Tokens.InputField.FocusRing]);
        Assert.Equal($"var({Css.Tokens.Color.Error})", flat[Css.Tokens.InputField.ErrorHoverIndicator]);
    }

    [Fact]
    public void Fluent_FieldsKeepTheV9OutlineStates()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();
        var accessible = $"var({Css.Tokens.Color.OnSurfaceVariant})";

        Assert.Equal(accessible, flat[Css.Tokens.InputField.BorderBottomColor]);
        Assert.Equal(accessible, flat[Css.Tokens.InputField.Outlined.BorderBottomColor]);
        Assert.Equal($"var({Css.Tokens.Color.Error})", flat[Css.Tokens.InputField.ErrorHoverIndicator]);
        // The invalid field keeps the brand focus bar; it is not replaced by a red ring.
        Assert.StartsWith("inset 0 -2px", flat[Css.Tokens.InputField.ErrorFocusRing]);
        Assert.StartsWith("inset 0 -2px", flat[Css.Tokens.InputField.Filled.ErrorFocusRing]);
        Assert.StartsWith("inset 0 -2px", flat[Css.Tokens.InputField.Outlined.ErrorFocusRing]);
    }
}
