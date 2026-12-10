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
/// The presentation family's M3 Expressive contracts: the list heights the spec names, the
/// Expressive chart treatment and the geometry Flare's own data surfaces state for the family.
/// </summary>
public sealed class PresentationSpecTokensTests
{
    [Fact]
    public void Md3Expressive_ListMatchesTheSpec()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);
        Assert.Equal("4.5rem", flat[Css.Tokens.ListField.ItemHeightTwoLine]);
        Assert.Equal("3rem", flat[Css.Tokens.ListField.ItemHeightDense]);
        // The Expressive row rests at 4dp and rounds to 12/16dp through its states.
        Assert.Equal($"var({Css.Tokens.Shape.ExtraSmall})", flat[Css.Tokens.ListField.ItemRadius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.ListField.ItemRadiusHover]);
        Assert.Equal("12px", flat[Css.Tokens.Shape.Medium]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.ListField.ItemRadiusSelected]);
        Assert.Equal("16px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal("1.5rem", flat[Css.Tokens.ListField.ItemIconSize]);
    }

    [Fact]
    public void Md3Expressive_ChartsCarryTheExpressiveTreatment()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("3", flat[Css.Tokens.Chart.LineWidth]);
        Assert.Equal("3.5", flat[Css.Tokens.Chart.PointRadius]);
        Assert.Equal("6", flat[Css.Tokens.Chart.BarRadius]);
        Assert.Equal("4", flat[Css.Tokens.Chart.CellRadius]);
        Assert.Equal("0.4", flat[Css.Tokens.Chart.AreaOpacity]);
        Assert.Equal("0.75rem", flat[Css.Tokens.Chart.LegendDotSize]);
    }

    [Fact]
    public void Md3_PresentationKeepsTheBaselineDataSurfaces()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);
        Assert.Equal("4.5rem", flat[Css.Tokens.ListField.ItemHeightTwoLine]);
        Assert.Equal("0", flat[Css.Tokens.ListField.ItemRadius]);

        // The baseline mark set; the Expressive treatment lives in the Expressive theme.
        Assert.Equal("2", flat[Css.Tokens.Chart.LineWidth]);
        Assert.Equal("2.5", flat[Css.Tokens.Chart.PointRadius]);
        Assert.Equal("2", flat[Css.Tokens.Chart.BarRadius]);
        Assert.Equal("2", flat[Css.Tokens.Chart.CellRadius]);
        Assert.Equal("0.35", flat[Css.Tokens.Chart.AreaOpacity]);
        Assert.Equal("0.625rem", flat[Css.Tokens.Chart.LegendDotSize]);
    }

    [Fact]
    public void Md2_PresentationMatchesTheM2Spec()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        Assert.Equal("48px", flat[Css.Tokens.ListField.ItemHeight]);
        Assert.Equal("64px", flat[Css.Tokens.ListField.ItemHeightTwoLine]);
        Assert.Equal("2.5rem", flat[Css.Tokens.ListField.ItemHeightDense]);
        Assert.Equal("3.75rem", flat[Css.Tokens.ListField.ItemHeightTwoLineDense]);
        Assert.Equal("0", flat[Css.Tokens.ListField.ItemRadius]);
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 12%, transparent)", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.ListField.ItemSelectedColor]);

        Assert.Equal("2", flat[Css.Tokens.Chart.LineWidth]);
        Assert.Equal("2.5", flat[Css.Tokens.Chart.PointRadius]);
        Assert.Equal("2", flat[Css.Tokens.Chart.BarRadius]);
        Assert.Equal("0.35", flat[Css.Tokens.Chart.AreaOpacity]);
        Assert.Equal("1.125rem", flat[Css.Tokens.DataGridField.SortIconSize]);
    }

    [Fact]
    public void Fluent2_PresentationMatchesTheFluentSpec()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);
        Assert.Equal("4.5rem", flat[Css.Tokens.ListField.ItemHeightTwoLine]);
        Assert.Equal("0", flat[Css.Tokens.ListField.ItemRadius]);
        Assert.Equal("1.25rem", flat[Css.Tokens.ListField.ItemIconSize]);
        Assert.Equal("var(--flare-fluent-selected-bg, #EBEBEB)", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal("var(--flare-fluent-selected-fg, #242424)", flat[Css.Tokens.ListField.ItemSelectedColor]);

        Assert.Equal("1.125rem", flat[Css.Tokens.DataGridField.SortIconSize]);
        Assert.Equal("4px", flat[Css.Tokens.DataGridField.ResizeHandleWidth]);
        // Fluent draws thinner and squarer than Material.
        Assert.Equal("1.5", flat[Css.Tokens.Chart.LineWidth]);
        Assert.Equal("2", flat[Css.Tokens.Chart.PointRadius]);
        Assert.Equal("1", flat[Css.Tokens.Chart.BarRadius]);
        Assert.Equal("butt", flat[Css.Tokens.Chart.LineCap]);
    }

    [Fact]
    public void Aero_PresentationMatchesTheThemeLanguage()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // The selected row is the accent pair; the list geometry is the inherited M3 row.
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnPrimary})", flat[Css.Tokens.ListField.ItemSelectedColor]);
        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);

        Assert.Equal("1.125rem", flat[Css.Tokens.DataGridField.SortIconSize]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Tree.ToggleSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Tree.IconSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Timeline.DotSize]);
        Assert.Equal("2rem", flat[Css.Tokens.Stepper.CircleSize]);
        Assert.Equal("2", flat[Css.Tokens.Chart.LineWidth]);
    }

    [Fact]
    public void LiquidGlass_PresentationMatchesTheGlassLanguage()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.State.SelectedLayer})", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.ListField.ItemSelectedColor]);
        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);

        Assert.Equal("1.5rem", flat[Css.Tokens.Tree.ToggleSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Tree.IconSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Timeline.DotSize]);
        Assert.Equal("2rem", flat[Css.Tokens.Stepper.CircleSize]);
        Assert.Equal("2", flat[Css.Tokens.Chart.LineWidth]);
    }

    [Fact]
    public void VisualStudio_PresentationUsesTheIDESurfaces()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.ListField.ItemSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnPrimary})", flat[Css.Tokens.ListField.ItemSelectedColor]);
        Assert.Equal("3.5rem", flat[Css.Tokens.ListField.ItemHeight]);

        Assert.Equal("1.5rem", flat[Css.Tokens.Tree.ToggleSize]);
        Assert.Equal("1rem", flat[Css.Tokens.Tree.IconSize]);
        Assert.Equal("1.125rem", flat[Css.Tokens.DataGridField.SortIconSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Timeline.DotSize]);
        Assert.Equal("2rem", flat[Css.Tokens.Stepper.CircleSize]);
        Assert.Equal("1.5", flat[Css.Tokens.Chart.LineWidth]);
        Assert.Equal("butt", flat[Css.Tokens.Chart.LineCap]);
    }

    [Fact]
    public void Md3Expressive_DataSurfacesKeepTheirGeometry()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("1.25rem", flat[Css.Tokens.Timeline.DotSize]);
        Assert.Equal("0.75rem", flat[Css.Tokens.Timeline.DotIconSize]);
        Assert.Equal("2rem", flat[Css.Tokens.Timeline.ConnectorWidth]);
        Assert.Equal("2rem", flat[Css.Tokens.Stepper.CircleSize]);
        Assert.Equal("1.125rem", flat[Css.Tokens.Stepper.CircleIconSize]);
        Assert.Equal("2px", flat[Css.Tokens.Stepper.ConnectorThickness]);
        Assert.Equal("5rem", flat[Css.Tokens.Stepper.StepMinWidth]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Tree.ToggleSize]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Tree.IconSize]);
        Assert.Equal("1.125rem", flat[Css.Tokens.DataGridField.SortIconSize]);
        Assert.Equal("4px", flat[Css.Tokens.DataGridField.ResizeHandleWidth]);
        Assert.Equal("55%", flat[Css.Tokens.DataGridField.LoadingVeilPct]);
        Assert.Equal("0.6", flat[Css.Tokens.DataGridField.LoadingDim]);
    }
}
