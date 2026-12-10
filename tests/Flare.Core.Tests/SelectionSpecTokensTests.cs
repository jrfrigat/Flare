using Flare.Theme.FluentUI2;
using Flare.Theme.MaterialDesign2;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>The selection popup's selected row takes the theme's selected list pair; MD2 paints it the
/// way MDC does - the primary label over the list's 12% state wash.</summary>
public sealed class SelectionSpecTokensTests
{
    [Fact]
    public void Md2_SelectedListRowUsesTheAccentAndTheTwelvePercentWash()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        Assert.Equal(
            $"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 12%, transparent)",
            flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.ListField.ItemSelectedColor]);
    }

    [Fact]
    public void Fluent_SelectedListRowUsesTheNeutralSelectedPair()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal("var(--flare-fluent-selected-bg, #EBEBEB)", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal("var(--flare-fluent-selected-fg, #242424)", flat[Css.Tokens.ListField.ItemSelectedColor]);
    }
}
