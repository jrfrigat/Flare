using Flare.Abstractions;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>Verifies the button tokens the specification audit added: the Expressive rounded square and
/// the icon-button narrow/wide spaces, plus the defaults that keep every other theme unchanged.</summary>
public sealed class ButtonSpecTokensTests
{
    [Fact]
    public void Expressive_ExplicitSquare_IsARoundedSquarePerSize()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.75rem", flat[Css.Tokens.Button.SquareRadius.Xs]);  // 12dp
        Assert.Equal("0.75rem", flat[Css.Tokens.Button.SquareRadius.Sm]);  // 12dp
        Assert.Equal("1rem", flat[Css.Tokens.Button.SquareRadius.Md]);     // 16dp
        Assert.Equal("1.75rem", flat[Css.Tokens.Button.SquareRadius.Lg]);  // 28dp
        Assert.Equal("1.75rem", flat[Css.Tokens.Button.SquareRadius.Xl]);  // 28dp
    }

    [Fact]
    public void Expressive_IconButtonNarrowAndWideSpaces_FollowTheMeasurementScale()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.25rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Xs]);  // 4dp
        Assert.Equal("0.75rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Md]);  // 12dp
        Assert.Equal("2rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Xl]);     // 32dp
        Assert.Equal("0.625rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Xs]);   // 10dp
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Md]);     // 24dp
        Assert.Equal("4.5rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Xl]);     // 72dp
    }

    [Fact]
    public void OtherThemes_KeepSharpSquaresAndCentredIconWidths()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Shape.None})", flat[Css.Tokens.Button.SquareRadius.Md]);
        Assert.StartsWith("calc(", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Md]);
        Assert.StartsWith("calc(", flat[Css.Tokens.Button.IconOnlyWideSpace.Md]);
    }
}
