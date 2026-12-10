using Flare.Theme.FluentUI2;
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
