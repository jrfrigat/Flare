using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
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
        Assert.Equal($"var({Css.Tokens.Tabs.IndicatorColor})", flat[Css.Tokens.Tabs.HoverIndicatorColor]);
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
    public void Fluent2_PaginationSquaresFollowTheCompactButtonLadder()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal("1.5rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("2rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("2.5rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("3rem", flat[Css.Tokens.Pagination.Size.Xl]);
    }

    [Fact]
    public void Fluent2_TabIndicatorIsTheBrandStrokeWhileTheLabelStaysNeutral()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal($"var(--flare-fluent-tab-selected-fg, var({Css.Tokens.Color.OnSurface}))", flat[Css.Tokens.Tabs.ActiveColor]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Tabs.IndicatorColor]);
    }

    [Fact]
    public void Fluent2_AppBarAndItsShellRegionSitOnBackground1()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal($"var(--flare-fluent-appbar-bg, var({Css.Tokens.Color.Surface}))", flat[Css.Tokens.AppBarField.Bg]);
        Assert.Equal($"var(--flare-fluent-appbar-bg, var({Css.Tokens.Color.Surface}))", flat[Css.Tokens.LayoutField.AppBarBg]);
        // The theme names a role, so a foreign palette follows it; the exact Fluent value belongs to
        // the Fluent palettes.
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainerHigh})", FluentUI2Tokens.Extended[FluentCssVars.AppBarBg]);
        Assert.Equal("#FFFFFF", Fluent2Palettes.Blue.Tokens![FluentCssVars.AppBarBg]);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.AppBarBg]);
    }

    [Fact]
    public void VisualStudio_AppBarDoesNotReadAFluentPrivateVariable()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.AppBarField.Bg]);
        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.LayoutField.AppBarBg]);
    }

    [Fact]
    public void VisualStudio_PaginationFollowsTheControlGrid()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // Page squares are controls: the same 24/24/28/36/44 ramp as buttons and fields, not the
        // Fluent record's sizes the theme otherwise inherits.
        Assert.Equal("1.5rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("1.75rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("2.75rem", flat[Css.Tokens.Pagination.Size.Xl]);
    }

    [Fact]
    public void Aero_NavigationUsesTheCompactChromeScale()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // Pagination squares are controls and follow the same compact ramp as buttons and fields.
        Assert.Equal("1.375rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("1.75rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("2.75rem", flat[Css.Tokens.Pagination.Size.Xl]);

        // The command bar and the shell's bar region share one compact height.
        Assert.Equal("2.5rem", flat[Css.Tokens.AppBarField.Height]);
        Assert.Equal("2rem", flat[Css.Tokens.AppBarField.HeightDense]);
        Assert.Equal("2.5rem", flat[Css.Tokens.LayoutField.AppBarHeight]);
        Assert.Equal("2rem", flat[Css.Tokens.LayoutField.AppBarHeightDense]);

        // A 16px tab glyph against the theme's 12px label, not the Material 24px icon.
        Assert.Equal("1rem", flat[Css.Tokens.Tabs.IconSize]);

        // The flat bottom bar marks the selected item with the accent, not the Material pill.
        Assert.Equal("3.5rem", flat[Css.Tokens.BottomNavField.BarHeight]);
        Assert.Equal("none", flat[Css.Tokens.BottomNavField.IndicatorBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.BottomNavField.ActiveColor]);
        Assert.Equal("600", flat[Css.Tokens.BottomNavField.LabelFontWeightActive]);
    }

    [Fact]
    public void LiquidGlass_PaginationAndTabBarUseTheIOSScale()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        Assert.Equal("1.75rem", flat[Css.Tokens.Pagination.Size.Xs]);
        Assert.Equal("2.25rem", flat[Css.Tokens.Pagination.Size.Sm]);
        Assert.Equal("2.75rem", flat[Css.Tokens.Pagination.Size.Md]);
        Assert.Equal("3.25rem", flat[Css.Tokens.Pagination.Size.Lg]);
        Assert.Equal("3.75rem", flat[Css.Tokens.Pagination.Size.Xl]);

        // The iOS tab bar: 64px of content, the accent on the selected item, no Material pill, and the
        // safe area still reserved beneath the bar.
        Assert.Equal("4rem", flat[Css.Tokens.BottomNavField.BarHeight]);
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.Surface}) 90%, transparent)", flat[Css.Tokens.BottomNavField.BarBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.BottomNavField.ActiveColor]);
        Assert.Equal("none", flat[Css.Tokens.BottomNavField.IndicatorBg]);
        Assert.Equal("env(safe-area-inset-bottom, 0px)", flat[Css.Tokens.BottomNavField.SafeAreaPadding]);
    }

    [Fact]
    public void Tabs_ScrollShadowReachAndBlurComeFromTheSpacingScale()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Spacing.S2})", flat[Css.Tokens.Tabs.ScrollShadowOffset]);
        Assert.Equal($"var({Css.Tokens.Spacing.S3})", flat[Css.Tokens.Tabs.ScrollShadowBlur]);
    }
}
