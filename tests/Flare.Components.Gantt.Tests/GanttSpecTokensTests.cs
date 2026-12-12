using Flare.Abstractions;
using Flare.Components.Gantt;
using Flare.Css.Tokens.Gantt;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;
using Flare.Theme.VisualStudio;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The Gantt's per-theme contracts: the package defaults name the theme's base roles, and each
/// theme gives those roles the values the chart's language expects.
/// </summary>
public sealed class GanttSpecTokensTests
{
    [Fact]
    public void Md3Expressive_ChartUsesTheExpressiveRoleMap() => AssertMaterialChart(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_ChartUsesTheMaterialRoleMap() => AssertMaterialChart(new MaterialDesign3Theme());

    [Fact]
    public void Md2_ChartUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var chart = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#FAFAFA", colors.SurfaceContainerLow);
        Assert.Equal("#F5F5F5", colors.SurfaceContainer);
        Assert.Equal("#E0E0E0", colors.OutlineVariant);
        Assert.Equal("#6200EE", colors.Primary);
        Assert.Equal("#FFFFFF", colors.OnPrimary);
        Assert.Equal("#616161", colors.OnSurfaceVariant);
        // The selection ring uses the M2 secondaryVariant tone, not the accent.
        Assert.Equal("#018786", colors.Tertiary);
        Assert.Equal("#B00020", colors.Error);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
    }

    [Fact]
    public void Fluent2_ChartUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var chart = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EBEBEB", palette.Light.SurfaceContainer);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#0F6CBD", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("#8764B8", palette.Light.Tertiary);
        Assert.Equal("#B10E1C", palette.Light.Error);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // Fluent's own panels are background1; the dark surface is darker than it.
        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.NeutralBg1]);
    }

    [Fact]
    public void Aero_ChartUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var chart = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        // The glass ladder, the era's accent and the compact 3px chrome corner.
        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#F4F7FB", colors.SurfaceContainerLow);
        Assert.Equal("#E9EFF5", colors.SurfaceContainer);
        Assert.Equal("#BCC7D2", colors.OutlineVariant);
        Assert.Equal("#2A72C9", colors.Primary);
        Assert.Equal("#FFFFFF", colors.OnPrimary);
        Assert.Equal("#44505C", colors.OnSurfaceVariant);
        Assert.Equal("#7A5BA6", colors.Tertiary);
        Assert.Equal("#C42B1C", colors.Error);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
    }

    [Fact]
    public void LiquidGlass_ChartUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var chart = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        // The iOS palette with the continuous corners: 14px root, 10px bars, 6px summaries.
        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#FBFBFD", colors.SurfaceContainerLow);
        Assert.Equal("#F2F2F7", colors.SurfaceContainer);
        Assert.Equal("#E5E5EA", colors.OutlineVariant);
        Assert.Equal("#007AFF", colors.Primary);
        Assert.Equal("#FFFFFF", colors.OnPrimary);
        Assert.Equal("#6C6C70", colors.OnSurfaceVariant);
        Assert.Equal("#AF52DE", colors.Tertiary);
        Assert.Equal("#FF3B30", colors.Error);
        Assert.Equal("14px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("10px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
    }

    [Fact]
    public void VisualStudio_ChartUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var chart = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        // The light IDE: the neutral container ladder, the blue accent and the VS purple selection.
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F7", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EEEEF2", palette.Light.SurfaceContainer);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("#005FB8", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#6B6B6B", palette.Light.OnSurfaceVariant);
        Assert.Equal("#68217A", palette.Light.Tertiary);
        Assert.Equal("#C42B1C", palette.Light.Error);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark shell keeps the same ladder.
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
        Assert.Equal("#262626", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#2C2C2C", palette.Dark.SurfaceContainer);
    }

    private static void AssertMaterialChart(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var chart = new GanttTokens().FlattenTokens();

        // The chart's own defaults are the base roles themselves.
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.HeaderBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), chart[Vars.CellBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), chart[Vars.HoverBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), chart[Vars.Line]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), chart[Vars.BarBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), chart[Vars.BarFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), chart[Vars.SummaryBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), chart[Vars.SummaryFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), chart[Vars.Selected]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), chart[Vars.Critical]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnError), chart[Vars.MarkerFg]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), chart[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), chart[Vars.BarRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), chart[Vars.SummaryRadius]);

        // The Material values those roles resolve to.
        Assert.Equal("#FEF7FF", colors.Surface);
        Assert.Equal("#F7F2FA", colors.SurfaceContainerLow);
        Assert.Equal("#F3EDF7", colors.SurfaceContainer);
        Assert.Equal("#CAC4D0", colors.OutlineVariant);
        Assert.Equal("#6750A4", colors.Primary);
        Assert.Equal("#FFFFFF", colors.OnPrimary);
        Assert.Equal("#49454F", colors.OnSurfaceVariant);
        Assert.Equal("#7D5260", colors.Tertiary);
        Assert.Equal("#B3261E", colors.Error);
        Assert.Equal("12px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("8px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
    }
}
