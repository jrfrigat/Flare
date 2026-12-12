using Flare.Abstractions;
using Flare.Components.Media;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.Aero;
using Flare.Theme.LiquidGlass;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using MediaNames = Flare.Css.Tokens.Media.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The media components' per-theme contracts: the package defaults name the theme's base roles, and
/// each theme gives those roles the values the player's and the signature pad's language expects.
/// </summary>
public sealed class MediaSpecTokensTests
{
    [Fact]
    public void Md3Expressive_MediaUsesTheExpressiveRoleMap() => AssertMaterialMedia(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_MediaUsesTheMaterialRoleMap() => AssertMaterialMedia(new MaterialDesign3Theme());

    [Fact]
    public void Md2_MediaUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#323232", palette.Light.InverseSurface);
        Assert.Equal("#FFFFFF", palette.Light.InverseOnSurface);
        Assert.Equal("#6200EE", palette.Light.Primary);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainer);
        Assert.Equal("#212121", palette.Light.OnSurface);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#757575", palette.Light.Outline);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark M2 scheme keeps the flat palette and flips the inverse pair.
        Assert.Equal("#E0E0E0", palette.Dark.InverseSurface);
        Assert.Equal("#121212", palette.Dark.InverseOnSurface);
        Assert.Equal("#BB86FC", palette.Dark.Primary);
        Assert.Equal("#242424", palette.Dark.SurfaceContainer);
        Assert.Equal("#3A3A3A", palette.Dark.OutlineVariant);
        Assert.Equal("#8A8A8A", palette.Dark.Outline);
        Assert.Equal("#121212", palette.Dark.Surface);
    }

    [Fact]
    public void Fluent2_MediaUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#292929", palette.Light.InverseSurface);
        Assert.Equal("#F5F5F5", palette.Light.InverseOnSurface);
        Assert.Equal("#0F6CBD", palette.Light.Primary);
        Assert.Equal("#EBEBEB", palette.Light.SurfaceContainer);
        Assert.Equal("#242424", palette.Light.OnSurface);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#D1D1D1", palette.Light.Outline);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // Fluent's own panels are background1; the dark surface is darker than it.
        Assert.Equal("#F0F0F0", palette.Dark.InverseSurface);
        Assert.Equal("#1A1A1A", palette.Dark.InverseOnSurface);
        Assert.Equal("#479EF5", palette.Dark.Primary);
        Assert.Equal("#2A2A2A", palette.Dark.SurfaceContainer);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
        Assert.Equal("#4A4A4A", palette.Dark.Outline);
        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.NeutralBg1]);
    }

    [Fact]
    public void Aero_MediaUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#2A2F35", palette.Light.InverseSurface);
        Assert.Equal("#F0F3F7", palette.Light.InverseOnSurface);
        Assert.Equal("#2A72C9", palette.Light.Primary);
        Assert.Equal("#E9EFF5", palette.Light.SurfaceContainer);
        Assert.Equal("#1F1F1F", palette.Light.OnSurface);
        Assert.Equal("#BCC7D2", palette.Light.OutlineVariant);
        Assert.Equal("#8A97A4", palette.Light.Outline);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark glass scheme keeps the same roles on the deep chrome.
        Assert.Equal("#E6EBF0", palette.Dark.InverseSurface);
        Assert.Equal("#1E242B", palette.Dark.InverseOnSurface);
        Assert.Equal("#5B9BE0", palette.Dark.Primary);
        Assert.Equal("#28313A", palette.Dark.SurfaceContainer);
        Assert.Equal("#3A434D", palette.Dark.OutlineVariant);
        Assert.Equal("#56616C", palette.Dark.Outline);
        Assert.Equal("#1E242B", palette.Dark.Surface);
    }

    [Fact]
    public void LiquidGlass_MediaUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#2C2C2E", palette.Light.InverseSurface);
        Assert.Equal("#F2F2F7", palette.Light.InverseOnSurface);
        Assert.Equal("#007AFF", palette.Light.Primary);
        Assert.Equal("#F2F2F7", palette.Light.SurfaceContainer);
        Assert.Equal("#1C1C1E", palette.Light.OnSurface);
        Assert.Equal("#E5E5EA", palette.Light.OutlineVariant);
        Assert.Equal("#C6C6C8", palette.Light.Outline);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("14px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("10px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark glass scheme flips the inverse pair.
        Assert.Equal("#F2F2F7", palette.Dark.InverseSurface);
        Assert.Equal("#1C1C1E", palette.Dark.InverseOnSurface);
        Assert.Equal("#0A84FF", palette.Dark.Primary);
        Assert.Equal("#1C1C1E", palette.Dark.SurfaceContainer);
        Assert.Equal("#38383A", palette.Dark.OutlineVariant);
        Assert.Equal("#48484A", palette.Dark.Outline);
        Assert.Equal("#1C1C1E", palette.Dark.Surface);
    }

    [Fact]
    public void VisualStudio_MediaUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#2D2D30", palette.Light.InverseSurface);
        Assert.Equal("#F1F1F1", palette.Light.InverseOnSurface);
        Assert.Equal("#005FB8", palette.Light.Primary);
        Assert.Equal("#EEEEF2", palette.Light.SurfaceContainer);
        Assert.Equal("#1E1E1E", palette.Light.OnSurface);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("#CCCEDB", palette.Light.Outline);
        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark shell keeps the same role ladder on the IDE chrome.
        Assert.Equal("#F1F1F1", palette.Dark.InverseSurface);
        Assert.Equal("#1C1C1C", palette.Dark.InverseOnSurface);
        Assert.Equal("#9184EE", palette.Dark.Primary);
        Assert.Equal("#2C2C2C", palette.Dark.SurfaceContainer);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
        Assert.Equal("#454545", palette.Dark.Outline);
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
    }

    private static void AssertMaterialMedia(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var media = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseSurface), media[MediaNames.InverseSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.InverseOnSurface), media[MediaNames.InverseOnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), media[MediaNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), media[MediaNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), media[MediaNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), media[MediaNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), media[MediaNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), media[MediaNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), media[MediaNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), media[MediaNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), media[MediaNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), media[MediaNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), media[MediaNames.TypescaleBodySmallWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), media[MediaNames.Spacing4]);

        Assert.Equal("#322F35", palette.Light.InverseSurface);
        Assert.Equal("#F5EFF7", palette.Light.InverseOnSurface);
        Assert.Equal("#6750A4", palette.Light.Primary);
        Assert.Equal("#F3EDF7", palette.Light.SurfaceContainer);
        Assert.Equal("#1D1B20", palette.Light.OnSurface);
        Assert.Equal("#CAC4D0", palette.Light.OutlineVariant);
        Assert.Equal("#79747E", palette.Light.Outline);
        Assert.Equal("#FEF7FF", palette.Light.Surface);
        Assert.Equal("12px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("8px", flat[Flare.Css.Tokens.Shape.Small]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);

        // The dark scheme flips the inverse pair.
        Assert.Equal("#E6E0E9", palette.Dark.InverseSurface);
        Assert.Equal("#322F35", palette.Dark.InverseOnSurface);
        Assert.Equal("#D0BCFF", palette.Dark.Primary);
        Assert.Equal("#211F26", palette.Dark.SurfaceContainer);
        Assert.Equal("#49454F", palette.Dark.OutlineVariant);
        Assert.Equal("#938F99", palette.Dark.Outline);
        Assert.Equal("#141218", palette.Dark.Surface);
    }
}
