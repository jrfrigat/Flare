using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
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

    [Fact]
    public void Fluent2_CarouselTakesTheNeutralNavAndAlphaChrome()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // react-carousel v9: no root container; arrows on the 50% neutral alpha background (equal
        // to colorNeutralBackgroundAlpha in both modes) with foreground2 glyphs and no frame.
        Assert.Equal("transparent", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.Surface}) 50%, transparent)",
            flat[Css.Tokens.CarouselField.ArrowBackground]);
        Assert.Equal($"var(--flare-fluent-carousel-arrow-fg, var({Css.Tokens.Color.OnSurface}))",
            flat[Css.Tokens.CarouselField.ArrowColor]);
        Assert.Equal("none", flat[Css.Tokens.CarouselField.ArrowBorder]);

        // Dots: neutral foreground1 at 60%, selected 16px with a 4px corner.
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 60%, transparent)",
            flat[Css.Tokens.CarouselField.DotBackground]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.CarouselField.DotActiveWidth]);
        Assert.Equal("1rem", flat[Css.Tokens.Spacing.S8]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.CarouselField.DotActiveBackground]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.CarouselField.DotActiveRadius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.Small]);

        // State washes: 75% hover and full press on the inactive dot, 65% press on the selected one.
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 75%, transparent)",
            flat[Css.Tokens.CarouselField.DotBackgroundHover]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.CarouselField.DotBackgroundPressed]);
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 65%, transparent)",
            flat[Css.Tokens.CarouselField.DotActiveBackgroundPressed]);
    }

    [Fact]
    public void Aero_CarouselIsTheFlatGlassPanel()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // Aero has no carousel: Flare's extension takes the flat glass panel - the surface plane
        // with the compact 4px corner - and keeps the glass blur behind the arrow frame.
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal("4px", flat[Css.Tokens.CarouselField.ArrowBlur]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.CarouselField.DotActiveBackground]);
    }

    [Fact]
    public void LiquidGlass_CarouselKeepsTheGlassCardSurface()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // The glass card radius (20px) on the surface plane; the theme avoids backdrop-filter, so
        // the arrow keeps its translucent wash with no blur.
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("20px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal("0", flat[Css.Tokens.CarouselField.ArrowBlur]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.CarouselField.DotActiveBackground]);
    }

    [Fact]
    public void VisualStudio_CarouselUsesTheToolWindowChrome()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // The panel is the measured tool-window surface; arrows are compact chrome controls in the
        // chrome outline and text, and the selected dot takes the accent.
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.CarouselField.Radius]);
        Assert.Equal("6px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal("var(--flare-vs-chrome-tool-window)", flat[Css.Tokens.CarouselField.Background]);
        Assert.Equal($"var({Css.Tokens.Spacing.S16})", flat[Css.Tokens.CarouselField.ArrowSize]);
        Assert.Equal("var(--flare-vs-chrome-text)", flat[Css.Tokens.CarouselField.ArrowColor]);
        Assert.Equal("1px solid var(--flare-vs-chrome-outline)", flat[Css.Tokens.CarouselField.ArrowBorder]);
        Assert.Equal("0", flat[Css.Tokens.CarouselField.ArrowBlur]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.CarouselField.DotActiveBackground]);
    }
}
