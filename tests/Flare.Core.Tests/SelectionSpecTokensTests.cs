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
}
