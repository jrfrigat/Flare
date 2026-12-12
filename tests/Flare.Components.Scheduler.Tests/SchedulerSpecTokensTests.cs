using Flare.Abstractions;
using Flare.Components.Scheduler;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using SchedulerNames = Flare.Css.Tokens.Scheduler;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The scheduler's per-theme contracts: the package defaults name the theme's base roles, and each
/// theme gives those roles the values the calendar's language expects.
/// </summary>
public sealed class SchedulerSpecTokensTests
{
    [Fact]
    public void Md3Expressive_SchedulerUsesTheExpressiveRoleMap() => AssertMaterialScheduler(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_SchedulerUsesTheMaterialRoleMap() => AssertMaterialScheduler(new MaterialDesign3Theme());

    [Fact]
    public void Md2_SchedulerUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var scheduler = new SchedulerTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), scheduler[SchedulerNames.Color]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);

        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#212121", colors.OnSurface);
        Assert.Equal("#FAFAFA", colors.SurfaceContainerLow);
        Assert.Equal("#F5F5F5", colors.SurfaceContainer);
        Assert.Equal("#3700B3", colors.PrimaryContainer);
        Assert.Equal("#FFFFFF", colors.OnPrimaryContainer);
        // The hover and today tone are M2's secondaryVariant teal.
        Assert.Equal("#018786", colors.SecondaryContainer);
        Assert.Equal("#E0E0E0", colors.OutlineVariant);
        Assert.Equal("#B00020", colors.Error);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void Fluent2_SchedulerUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var scheduler = new SchedulerTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EBEBEB", palette.Light.SurfaceContainer);
        Assert.Equal("#CFE4F7", palette.Light.PrimaryContainer);
        Assert.Equal("#003966", palette.Light.OnPrimaryContainer);
        Assert.Equal("#EBEBEB", palette.Light.SecondaryContainer);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#B10E1C", palette.Light.Error);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        // Fluent's own panels are background1; the dark surface is darker than it.
        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.NeutralBg1]);
    }

    [Fact]
    public void Aero_SchedulerUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var scheduler = new SchedulerTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);

        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#F4F7FB", colors.SurfaceContainerLow);
        Assert.Equal("#E9EFF5", colors.SurfaceContainer);
        Assert.Equal("#CFE3F7", colors.PrimaryContainer);
        Assert.Equal("#0A3D70", colors.OnPrimaryContainer);
        Assert.Equal("#EAEAEA", colors.SecondaryContainer);
        Assert.Equal("#BCC7D2", colors.OutlineVariant);
        Assert.Equal("#C42B1C", colors.Error);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void LiquidGlass_SchedulerUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var scheduler = new SchedulerTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);

        Assert.Equal("#FFFFFF", colors.Surface);
        Assert.Equal("#FBFBFD", colors.SurfaceContainerLow);
        Assert.Equal("#F2F2F7", colors.SurfaceContainer);
        Assert.Equal("#D6E9FF", colors.PrimaryContainer);
        Assert.Equal("#003E80", colors.OnPrimaryContainer);
        Assert.Equal("#E9E9EB", colors.SecondaryContainer);
        Assert.Equal("#E5E5EA", colors.OutlineVariant);
        Assert.Equal("#FF3B30", colors.Error);
        Assert.Equal("14px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("10px", flat[Flare.Css.Tokens.Shape.Small]);
    }

    [Fact]
    public void VisualStudio_SchedulerUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var scheduler = new SchedulerTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F7", palette.Light.SurfaceContainerLow);
        Assert.Equal("#EEEEF2", palette.Light.SurfaceContainer);
        Assert.Equal("#CFE4FB", palette.Light.PrimaryContainer);
        Assert.Equal("#003A70", palette.Light.OnPrimaryContainer);
        Assert.Equal("#E9E9EC", palette.Light.SecondaryContainer);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("#C42B1C", palette.Light.Error);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        // The dark shell keeps the same role ladder on the IDE chrome.
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
        Assert.Equal("#262626", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#2C2C2C", palette.Dark.SurfaceContainer);
        Assert.Equal("#3B3168", palette.Dark.PrimaryContainer);
        Assert.Equal("#E8E2FF", palette.Dark.OnPrimaryContainer);
        Assert.Equal("#3D3D3D", palette.Dark.SecondaryContainer);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
        Assert.Equal("#E8897C", palette.Dark.Error);
    }

    private static void AssertMaterialScheduler(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var colors = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId).Light;
        var scheduler = new SchedulerTokens().FlattenTokens();

        // The scheduler's own defaults are the base roles themselves.
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), scheduler[SchedulerNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), scheduler[SchedulerNames.Color]);
        Assert.Equal(Var(Flare.Css.Tokens.Border.Divider), scheduler[SchedulerNames.Border]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), scheduler[SchedulerNames.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), scheduler[SchedulerNames.Padding]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.HeaderSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.AllDaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.PrimaryContainer), scheduler[SchedulerNames.EventSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimaryContainer), scheduler[SchedulerNames.EventColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.EventHoverSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.EventBorder]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), scheduler[SchedulerNames.EventRadius]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), scheduler[SchedulerNames.SlotLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), scheduler[SchedulerNames.MajorLine]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SecondaryContainer), scheduler[SchedulerNames.TodaySurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.OutsideHoursSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), scheduler[SchedulerNames.WeekendSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), scheduler[SchedulerNames.NowColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Vars.FocusRing), scheduler[SchedulerNames.SelectedOutline]);
        Assert.Equal(Var(Flare.Css.Tokens.Border.WidthEmphasis), scheduler[SchedulerNames.NowWidth]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), scheduler[SchedulerNames.ResourceHeaderSurface]);

        // The Material values those roles resolve to.
        Assert.Equal("#FEF7FF", colors.Surface);
        Assert.Equal("#1D1B20", colors.OnSurface);
        Assert.Equal("#F7F2FA", colors.SurfaceContainerLow);
        Assert.Equal("#F3EDF7", colors.SurfaceContainer);
        Assert.Equal("#EADDFF", colors.PrimaryContainer);
        Assert.Equal("#4F378B", colors.OnPrimaryContainer);
        Assert.Equal("#E8DEF8", colors.SecondaryContainer);
        Assert.Equal("#CAC4D0", colors.OutlineVariant);
        Assert.Equal("#B3261E", colors.Error);
        Assert.Equal("12px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("8px", flat[Flare.Css.Tokens.Shape.Small]);
    }
}
