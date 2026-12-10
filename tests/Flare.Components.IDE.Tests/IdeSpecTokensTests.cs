using Flare.Abstractions;
using Flare.Components.IDE;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using IdeNames = Flare.Css.Tokens.Ide.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The IDE chrome's per-theme contracts: the package defaults name the theme's base roles, and each
/// theme gives those roles the values the chrome's language expects.
/// </summary>
public sealed class IdeSpecTokensTests
{
    [Fact]
    public void Md3Expressive_IdeChromeUsesTheExpressiveRoleMap() => AssertMaterialIde(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_IdeChromeUsesTheMaterialRoleMap() => AssertMaterialIde(new MaterialDesign3Theme());

    [Fact]
    public void Md2_IdeChromeUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceVariant);
        Assert.Equal("#212121", palette.Light.OnSurface);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("#6200EE", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark M2 scheme keeps the flat palette and swaps in the dark tones.
        Assert.Equal("#121212", palette.Dark.Surface);
        Assert.Equal("#2C2C2C", palette.Dark.SurfaceVariant);
        Assert.Equal("#E0E0E0", palette.Dark.OnSurface);
        Assert.Equal("#BDBDBD", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#BB86FC", palette.Dark.Primary);
        Assert.Equal("#000000", palette.Dark.OnPrimary);
        Assert.Equal("#3A3A3A", palette.Dark.OutlineVariant);
    }

    [Fact]
    public void Fluent2_IdeChromeUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceVariant);
        Assert.Equal("#242424", palette.Light.OnSurface);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("#0F6CBD", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#2A2A2A", palette.Dark.SurfaceVariant);
        Assert.Equal("#F0F0F0", palette.Dark.OnSurface);
        Assert.Equal("#ADADAD", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#479EF5", palette.Dark.Primary);
        Assert.Equal("#00224A", palette.Dark.OnPrimary);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
    }

    [Fact]
    public void Aero_IdeChromeUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#E6ECF2", palette.Light.SurfaceVariant);
        Assert.Equal("#1F1F1F", palette.Light.OnSurface);
        Assert.Equal("#44505C", palette.Light.OnSurfaceVariant);
        Assert.Equal("#2A72C9", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#BCC7D2", palette.Light.OutlineVariant);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.6875rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark glass scheme keeps the same roles on the deep chrome.
        Assert.Equal("#1E242B", palette.Dark.Surface);
        Assert.Equal("#2A323B", palette.Dark.SurfaceVariant);
        Assert.Equal("#E6EBF0", palette.Dark.OnSurface);
        Assert.Equal("#AEB9C4", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#5B9BE0", palette.Dark.Primary);
        Assert.Equal("#06243F", palette.Dark.OnPrimary);
        Assert.Equal("#3A434D", palette.Dark.OutlineVariant);
    }

    [Fact]
    public void LiquidGlass_IdeChromeUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#F2F2F7", palette.Light.SurfaceVariant);
        Assert.Equal("#1C1C1E", palette.Light.OnSurface);
        Assert.Equal("#6C6C70", palette.Light.OnSurfaceVariant);
        Assert.Equal("#007AFF", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#E5E5EA", palette.Light.OutlineVariant);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.8125rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark glass scheme flips the on-surface pair.
        Assert.Equal("#1C1C1E", palette.Dark.Surface);
        Assert.Equal("#2C2C2E", palette.Dark.SurfaceVariant);
        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#AEAEB2", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#0A84FF", palette.Dark.Primary);
        Assert.Equal("#FFFFFF", palette.Dark.OnPrimary);
        Assert.Equal("#38383A", palette.Dark.OutlineVariant);
    }

    [Fact]
    public void VisualStudio_IdeChromeUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#EEEEF2", palette.Light.SurfaceVariant);
        Assert.Equal("#1E1E1E", palette.Light.OnSurface);
        Assert.Equal("#6B6B6B", palette.Light.OnSurfaceVariant);
        Assert.Equal("#005FB8", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.6875rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark shell keeps the same role ladder on the IDE chrome.
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
        Assert.Equal("#282828", palette.Dark.SurfaceVariant);
        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#CCCCCC", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#9184EE", palette.Dark.Primary);
        Assert.Equal("#1C1C1C", palette.Dark.OnPrimary);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
    }

    private static void AssertMaterialIde(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var ide = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), ide[IdeNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceVariant), ide[IdeNames.SurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), ide[IdeNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), ide[IdeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), ide[IdeNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), ide[IdeNames.OnPrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), ide[IdeNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), ide[IdeNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), ide[IdeNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), ide[IdeNames.TypescaleBodyMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Size), ide[IdeNames.TypescaleLabelSmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelSmall.Weight), ide[IdeNames.TypescaleLabelSmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), ide[IdeNames.TypescaleLabelLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), ide[IdeNames.RibbonIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", ide[IdeNames.ToolPanelTitleTracking]);

        Assert.Equal("#FEF7FF", palette.Light.Surface);
        Assert.Equal("#E7E0EC", palette.Light.SurfaceVariant);
        Assert.Equal("#1D1B20", palette.Light.OnSurface);
        Assert.Equal("#49454F", palette.Light.OnSurfaceVariant);
        Assert.Equal("#6750A4", palette.Light.Primary);
        Assert.Equal("#FFFFFF", palette.Light.OnPrimary);
        Assert.Equal("#CAC4D0", palette.Light.OutlineVariant);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        Assert.Equal("#141218", palette.Dark.Surface);
        Assert.Equal("#49454F", palette.Dark.SurfaceVariant);
        Assert.Equal("#E6E0E9", palette.Dark.OnSurface);
        Assert.Equal("#CAC4D0", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#D0BCFF", palette.Dark.Primary);
        Assert.Equal("#381E72", palette.Dark.OnPrimary);
        Assert.Equal("#49454F", palette.Dark.OutlineVariant);
    }
}
