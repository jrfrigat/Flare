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
}
