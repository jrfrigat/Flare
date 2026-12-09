using Flare.Abstractions;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>Verifies the FAB tokens the Expressive specification audit added: the extended large
/// redline, the label ramp of the extended FAB, and the label-large defaults that leave a theme
/// without its own FAB redline unchanged.</summary>
public sealed class FabSpecTokensTests
{
    [Fact]
    public void Expressive_ExtendedFabRampsToTheLargeRedline()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.5rem", flat[Css.Tokens.Fab.Gap]);                       // 8dp, small/baseline
        Assert.Equal("1rem", flat[Css.Tokens.Fab.GapLg]);                       // 16dp
        Assert.Equal("1.875rem", flat[Css.Tokens.Fab.ExtendedPaddingBlockLg]);   // 30dp
        Assert.Equal("1.75rem", flat[Css.Tokens.Fab.ExtendedPaddingInlineLg]);   // 28dp
    }

    [Fact]
    public void Expressive_ExtendedFabLabelsRampWithTheSize()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        // Small/baseline extended label: title-medium, 16dp/500.
        Assert.Equal("1rem", flat[Css.Tokens.Fab.Label.Md.Size]);
        Assert.Equal("500", flat[Css.Tokens.Fab.Label.Md.Weight]);
        // Large extended label: headline-small, 24dp/400.
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.Label.Lg.Size]);
        Assert.Equal("400", flat[Css.Tokens.Fab.Label.Lg.Weight]);
    }

    [Fact]
    public void FabLabel_DefaultsToTheThemeLabelLarge()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Typography.LabelLarge.Size})", flat[Css.Tokens.Fab.Label.Md.Size]);
        Assert.Equal($"var({Css.Tokens.Typography.LabelLarge.Weight})", flat[Css.Tokens.Fab.Label.Lg.Weight]);
        Assert.Equal($"var({Css.Tokens.Typography.LabelLarge.Spacing})", flat[Css.Tokens.Fab.Label.Sm.Spacing]);
    }

    [Fact]
    public void FabPressedShadow_DefaultsToTheRestingShadow()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void Md3_MatchesTheBaselineFabRedline()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // Square steps: 40/56/96 containers, 24/24/36 glyphs and 12/16/28 corners.
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.Fab.Padding.Sm]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.Fab.Padding.Md]);
        Assert.Equal("1.875rem", flat[Css.Tokens.Fab.Padding.Lg]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.Fab.Radius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.Fab.Radius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.ExtraLarge})", flat[Css.Tokens.Fab.Radius.Lg]);

        // Extended FAB: 16dp insets and the spec's 8dp icon-label gap around a 24dp glyph.
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.Fab.Gap]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.Fab.ExtendedPaddingBlock]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.Fab.ExtendedPaddingInline]);

        // Elevation: rest 3, hover 4, pressed back to rest.
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void Md2_MatchesTheMiniRegularAndExtendedFabs()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // Mini 40 and regular 56 around a 24dp glyph, drawn as a circle.
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal("9999px", flat[Css.Tokens.Fab.Radius.Md]);

        // Extended: 12dp block and 20dp inline padding, 12dp icon-label gap.
        Assert.Equal($"var({Css.Tokens.Spacing.S6})", flat[Css.Tokens.Fab.ExtendedPaddingBlock]);
        Assert.Equal($"var({Css.Tokens.Spacing.S10})", flat[Css.Tokens.Fab.ExtendedPaddingInline]);
        Assert.Equal($"var({Css.Tokens.Spacing.S6})", flat[Css.Tokens.Fab.Gap]);

        // Accent fill and the 6/8/12 elevation states.
        Assert.Equal($"var({Css.Tokens.Color.Secondary})", flat[Css.Tokens.Fab.Container]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondary})", flat[Css.Tokens.Fab.Content]);
        Assert.StartsWith("0 3px 5px", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level5})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void Fluent_LocksTheDocumentedFabExtension()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Fluent has no FAB: the extension borrows its glyph sizes and 4/6/8 corners.
        Assert.Equal("1.25rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Fab.Radius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.Fab.Radius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.Fab.Radius.Lg]);
        Assert.Equal("1.75rem", flat[Css.Tokens.Fab.Padding.Lg]);

        // It fills with the theme's primary container and uses the Fluent elevation scale.
        Assert.Equal($"var({Css.Tokens.Color.PrimaryContainer})", flat[Css.Tokens.Fab.Container]);
        Assert.Equal($"var({Css.Tokens.Color.OnPrimaryContainer})", flat[Css.Tokens.Fab.Content]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void Aero_LocksTheDocumentedFabShape()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // The theme's constant corners and the Material 3 ladder it extends.
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Fab.Radius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.Fab.Radius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.Fab.Radius.Lg]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal("1.875rem", flat[Css.Tokens.Fab.Padding.Lg]);
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.Fab.Gap]);

        // The raised gloss rests on the theme's elevation scale; a press settles back to it.
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void LiquidGlass_LocksTheGlassFabShape()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // Fully round at every square step, a capsule when extended.
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.Fab.Radius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.Fab.Radius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.Fab.Radius.Lg]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.Fab.Gap]);

        // The sheen rests on the theme's elevation scale; a press settles back to it.
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }

    [Fact]
    public void VisualStudio_LocksTheDenseFabExtension()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // The Fluent extension's glyphs and gap with the theme's dense 4/4/6 corners.
        Assert.Equal("1.25rem", flat[Css.Tokens.Fab.IconSize.Sm]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Fab.IconSize.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Fab.IconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Fab.Radius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.Fab.Radius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.Fab.Radius.Lg]);
        Assert.Equal("1.75rem", flat[Css.Tokens.Fab.Padding.Lg]);
        Assert.Equal($"var({Css.Tokens.Spacing.S6})", flat[Css.Tokens.Fab.Gap]);

        // Rest and hover follow the elevation scale; a press settles back to rest.
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.Fab.Shadow]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level4})", flat[Css.Tokens.Fab.HoverShadow]);
        Assert.Equal($"var({Css.Tokens.Fab.Shadow})", flat[Css.Tokens.Fab.PressedShadow]);
    }
}
