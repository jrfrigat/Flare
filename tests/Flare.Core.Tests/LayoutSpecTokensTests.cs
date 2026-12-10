using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>The layout family's token contracts that both the core CSS and every theme depend on:
/// a divider insets through its own token (16px in Material, 12px in Fluent), and a card's pressed
/// layer is the shared pressed state layer rather than a second hardcoded wash.</summary>
public sealed class LayoutSpecTokensTests
{
    [Fact]
    public void Md3Expressive_DividerInsetsAreTheThemesSixteenPixelStep()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.DividerField.InsetStart]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.DividerField.InsetEnd]);
    }

    [Fact]
    public void Md3_ElevatedHoverIsTheThreeDpLevelAndPressedFollowsTheSharedLayer()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // The spec's 3dp hover is the scale's Level2; the old comment called it "level 3", which would
        // have put it at 6dp if someone had made the value match the wording.
        Assert.Equal($"var({Css.Tokens.Elevation.Level2})", flat[Css.Tokens.CardField.ElevationHover]);
        Assert.Equal($"var({Css.Tokens.State.PressedLayer})", flat[Css.Tokens.CardField.PressedStateLayer]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.DividerField.InsetStart]);
    }

    [Fact]
    public void Md2_ElevatedCardHoversAtFourDpAndDividerInsetFollowsTheSpacingStep()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // 4dp is the spec's desktop hover; 8dp belongs to the picked-up card, which Flare does not model.
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.CardField.ElevationHover]);
        Assert.Equal($"var({Css.Tokens.Spacing.S8})", flat[Css.Tokens.DividerField.InsetStart]);
    }

    [Fact]
    public void Fluent_DividerInsetsAreTheTwelvePixelLiteralOfItsSpec()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal("12px", flat[Css.Tokens.DividerField.InsetStart]);
        Assert.Equal("12px", flat[Css.Tokens.DividerField.InsetEnd]);
    }

    [Fact]
    public void Aero_CardKeepsItsGlassHighlightInEveryInteractiveState()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        var gloss = $"var({AeroCssVars.CardGloss})";
        Assert.Equal(gloss, flat[Css.Tokens.CardField.ElevationHover]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.PressedElevation]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.FilledElevationHover]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.FilledPressedElevation]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.OutlinedElevationHover]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.OutlinedPressedElevation]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.TonalElevationHover]);
        Assert.Equal(gloss, flat[Css.Tokens.CardField.TonalPressedElevation]);
    }

    [Fact]
    public void LiquidGlass_CardCarriesTheGlassMaterialThroughEveryState()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();
        var glass = $"var({LiquidGlassCssVars.CardGlass})";

        string[] states =
        [
            Css.Tokens.CardField.Elevation,
            Css.Tokens.CardField.ElevationHover,
            Css.Tokens.CardField.PressedElevation,
            Css.Tokens.CardField.FilledElevation,
            Css.Tokens.CardField.FilledElevationHover,
            Css.Tokens.CardField.FilledPressedElevation,
            Css.Tokens.CardField.OutlinedElevation,
            Css.Tokens.CardField.OutlinedElevationHover,
            Css.Tokens.CardField.OutlinedPressedElevation,
            Css.Tokens.CardField.TonalElevation,
            Css.Tokens.CardField.TonalElevationHover,
            Css.Tokens.CardField.TonalPressedElevation,
        ];
        foreach (var state in states)
            Assert.Equal(glass, flat[state]);

        var edge = $"1px solid var({LiquidGlassCssVars.Edge})";
        Assert.Equal(edge, flat[Css.Tokens.CardField.OutlinedBorder]);
        Assert.Equal(edge, flat[Css.Tokens.CardField.OutlinedBorderHover]);
        Assert.Equal(edge, flat[Css.Tokens.CardField.OutlinedBorderPressed]);
        // The text variant has no container, so it keeps the flat level and never the glass.
        Assert.Equal($"var({Css.Tokens.Elevation.Level0})", flat[Css.Tokens.CardField.TextElevation]);
    }

    [Fact]
    public void Fluent_CardTakesItsSizesStatesAndStroke()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Shape.ExtraSmall})", flat[Css.Tokens.CardField.RadiusSm]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.CardField.Radius]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.CardField.RadiusLg]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.CardField.FilledElevationHover]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.CardField.FilledPressedElevation]);
        Assert.Equal("transparent", flat[Css.Tokens.CardField.OutlinedBg]);
        Assert.Equal($"var({FluentCssVars.CardBg})", flat[Css.Tokens.CardField.ElevatedBg]);
        Assert.Equal($"var({FluentCssVars.CardAltBg})", flat[Css.Tokens.CardField.TonalBg]);
        Assert.Equal($"1px solid var({FluentCssVars.Stroke})", flat[Css.Tokens.CardField.OutlinedBorder]);
        Assert.Equal($"1px solid var({FluentCssVars.StrokeHover})", flat[Css.Tokens.CardField.OutlinedBorderHover]);
        Assert.Equal($"1px solid var({FluentCssVars.StrokePressed})", flat[Css.Tokens.CardField.OutlinedBorderPressed]);
        Assert.Equal(
            $"var({FluentCssVars.StrokeWidthThin}) solid var({FluentCssVars.Stroke2})",
            flat[Css.Tokens.DividerField.Line]);
        Assert.Equal($"var({FluentCssVars.Stroke2})", flat[Css.Tokens.DividerField.Color]);
    }

    [Fact]
    public void VisualStudio_PinsTheInheritedFluentCardAndDividerSlots()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        Assert.Equal("none", flat[Css.Tokens.CardField.PressedElevation]);
        Assert.Equal("none", flat[Css.Tokens.CardField.FilledPressedElevation]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.CardField.RadiusSm]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.CardField.RadiusLg]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.CardField.OutlinedBg]);
        Assert.Equal($"var({Css.Tokens.Border.Divider})", flat[Css.Tokens.DividerField.Line]);
        Assert.Equal($"var({Css.Tokens.Color.OutlineVariant})", flat[Css.Tokens.DividerField.Color]);
        // The splitter answers hover with the IDE's neutral chrome, not the Fluent accent wash.
        Assert.Equal($"var({VisualStudioCssVars.ChromeHover})", flat[Css.Tokens.Splitter.HoverColor]);
    }

    [Fact]
    public void Md3Expressive_CardPressedLayerIsTheSharedPressedStateLayer()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.State.PressedLayer})", flat[Css.Tokens.CardField.PressedStateLayer]);
    }
}
