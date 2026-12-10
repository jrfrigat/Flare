using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>
/// The carousel's per-theme contracts: the M3 item container shape and colour, and the language
/// each theme gives the arrows and dots Flare adds around the slides.
/// </summary>
public sealed class CarouselSpecTokensTests
{
    [Fact]
    public void Md3_CarouselIsTheSurfaceItemAtFullPageSize()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // The Material carousel item is a `surface` container with a 28dp corner; Flare shows one
        // slide per page, so the shape lands on the outer viewport.
        Assert.Equal($"var({Css.Tokens.Shape.ExtraLarge})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("28px", flat[Css.Tokens.Shape.ExtraLarge]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CarouselField.Background]);

        // Arrows are a Flare extension and stay flat like M3 surfaces.
        Assert.Equal("0", flat[Css.Tokens.CarouselField.ArrowBlur]);
    }

    [Fact]
    public void Md3Expressive_CarouselKeepsTheSameSurfaceItem()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        // The carousel item table is the same in Expressive; the theme inherits the MD3 record and
        // only its motion tokens differ.
        Assert.Equal($"var({Css.Tokens.Shape.ExtraLarge})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("28px", flat[Css.Tokens.Shape.ExtraLarge]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal("0", flat[Css.Tokens.CarouselField.ArrowBlur]);
    }

    [Fact]
    public void Md2_CarouselIsTheFlatM2Surface()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // M2 has no carousel: Flare's extension sits on the plain surface with the theme's 4px
        // small/medium shape and flat arrows.
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.Medium]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal("0", flat[Css.Tokens.CarouselField.ArrowBlur]);
    }
}
