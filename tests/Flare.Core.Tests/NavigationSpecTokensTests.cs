using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>The navigation family's token contracts: pagination page buttons are controls and follow
/// the same Xs..Xl ladder as buttons and fields, and the tab strip's scroll shadow is theme geometry
/// rather than a literal in the core stylesheet.</summary>
public sealed class NavigationSpecTokensTests
{
    [Fact]
    public void Md3Expressive_PaginationSquaresFollowTheButtonLadder()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("2rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("2.5rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("3.5rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("6rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("8.5rem", flat[Css.Tokens.Pagination.Size.Xl]);
    }

    [Fact]
    public void Md3_PaginationSquaresFollowTheBaselineButtonLadder()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal("2rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("2.5rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("3rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("3.5rem", flat[Css.Tokens.Pagination.Size.Xl]);
    }

    [Fact]
    public void Md3_InactiveTabRisesToOnSurfaceUnderThePointer()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.Tabs.InactiveHoverColor]);
    }

    [Fact]
    public void Md2_PaginationAndBottomNavigationUseTheM2Values()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        Assert.Equal("1.75rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("2rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("2.75rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("3.25rem", flat[Css.Tokens.Pagination.Size.Xl]);

        // The M2 bottom navigation is a 56dp bar with a primary active tint and no pill.
        Assert.Equal("3.5rem", flat[Css.Tokens.BottomNavField.BarHeight]);
        Assert.Equal("transparent", flat[Css.Tokens.BottomNavField.IndicatorBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.BottomNavField.ActiveColor]);
    }

    [Fact]
    public void Tabs_ScrollShadowReachAndBlurComeFromTheSpacingScale()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Spacing.S2})", flat[Css.Tokens.Tabs.ScrollShadowOffset]);
        Assert.Equal($"var({Css.Tokens.Spacing.S3})", flat[Css.Tokens.Tabs.ScrollShadowBlur]);
    }
}
