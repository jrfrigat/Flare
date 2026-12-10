using Flare.Theme.FluentUI2;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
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
    public void Md3Expressive_CardPressedLayerIsTheSharedPressedStateLayer()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.State.PressedLayer})", flat[Css.Tokens.CardField.PressedStateLayer]);
    }
}
