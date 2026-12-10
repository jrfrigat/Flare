using Flare.Abstractions;
using Flare.Components.RichTextEditor;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.VisualStudio;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;
using RteNames = Flare.Css.Tokens.RichTextEditor.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The rich text editor's per-theme contracts: the package defaults name the theme's base roles, and
/// each theme gives those roles the values the editor's language expects.
/// </summary>
public sealed class RichTextEditorSpecTokensTests
{
    [Fact]
    public void Md3Expressive_RichTextEditorUsesTheExpressiveRoleMap() => AssertMaterialRichTextEditor(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_RichTextEditorUsesTheMaterialRoleMap() => AssertMaterialRichTextEditor(new MaterialDesign3Theme());

    [Fact]
    public void Md2_RichTextEditorUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#212121", palette.Light.OnSurface);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("#FAFAFA", palette.Light.SurfaceContainerLow);
        Assert.Equal("#757575", palette.Light.Outline);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#6200EE", palette.Light.Primary);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("1rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark M2 scheme keeps the flat palette and swaps in the dark tones.
        Assert.Equal("#121212", palette.Dark.Surface);
        Assert.Equal("#E0E0E0", palette.Dark.OnSurface);
        Assert.Equal("#BDBDBD", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#1E1E1E", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#8A8A8A", palette.Dark.Outline);
        Assert.Equal("#3A3A3A", palette.Dark.OutlineVariant);
        Assert.Equal("#BB86FC", palette.Dark.Primary);
    }

    [Fact]
    public void Fluent2_RichTextEditorUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#242424", palette.Light.OnSurface);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainerLow);
        Assert.Equal("#D1D1D1", palette.Light.Outline);
        Assert.Equal("#E0E0E0", palette.Light.OutlineVariant);
        Assert.Equal("#0F6CBD", palette.Light.Primary);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("1rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        Assert.Equal("#1A1A1A", palette.Dark.Surface);
        Assert.Equal("#F0F0F0", palette.Dark.OnSurface);
        Assert.Equal("#ADADAD", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#222222", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#4A4A4A", palette.Dark.Outline);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
        Assert.Equal("#479EF5", palette.Dark.Primary);
    }

    [Fact]
    public void Aero_RichTextEditorUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#1F1F1F", palette.Light.OnSurface);
        Assert.Equal("#44505C", palette.Light.OnSurfaceVariant);
        Assert.Equal("#F4F7FB", palette.Light.SurfaceContainerLow);
        Assert.Equal("#8A97A4", palette.Light.Outline);
        Assert.Equal("#BCC7D2", palette.Light.OutlineVariant);
        Assert.Equal("#2A72C9", palette.Light.Primary);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.8125rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.6875rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark glass scheme keeps the same roles on the deep chrome.
        Assert.Equal("#1E242B", palette.Dark.Surface);
        Assert.Equal("#E6EBF0", palette.Dark.OnSurface);
        Assert.Equal("#AEB9C4", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#222A31", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#56616C", palette.Dark.Outline);
        Assert.Equal("#3A434D", palette.Dark.OutlineVariant);
        Assert.Equal("#5B9BE0", palette.Dark.Primary);
    }

    [Fact]
    public void LiquidGlass_RichTextEditorUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#1C1C1E", palette.Light.OnSurface);
        Assert.Equal("#6C6C70", palette.Light.OnSurfaceVariant);
        Assert.Equal("#FBFBFD", palette.Light.SurfaceContainerLow);
        Assert.Equal("#C6C6C8", palette.Light.Outline);
        Assert.Equal("#E5E5EA", palette.Light.OutlineVariant);
        Assert.Equal("#007AFF", palette.Light.Primary);
        Assert.Equal("14px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("6px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.9375rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.8125rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark glass scheme flips the on-surface pair.
        Assert.Equal("#1C1C1E", palette.Dark.Surface);
        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#AEAEB2", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#161618", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#48484A", palette.Dark.Outline);
        Assert.Equal("#38383A", palette.Dark.OutlineVariant);
        Assert.Equal("#0A84FF", palette.Dark.Primary);
    }

    [Fact]
    public void VisualStudio_RichTextEditorUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FFFFFF", palette.Light.Surface);
        Assert.Equal("#1E1E1E", palette.Light.OnSurface);
        Assert.Equal("#6B6B6B", palette.Light.OnSurfaceVariant);
        Assert.Equal("#F5F5F7", palette.Light.SurfaceContainerLow);
        Assert.Equal("#CCCEDB", palette.Light.Outline);
        Assert.Equal("#E4E4E8", palette.Light.OutlineVariant);
        Assert.Equal("#005FB8", palette.Light.Primary);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("2px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("0.8125rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.6875rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        // The dark shell keeps the same role ladder on the IDE chrome.
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#CCCCCC", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#262626", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#454545", palette.Dark.Outline);
        Assert.Equal("#3D3D3D", palette.Dark.OutlineVariant);
        Assert.Equal("#9184EE", palette.Dark.Primary);
    }

    private static void AssertMaterialRichTextEditor(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var rte = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), rte[RteNames.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), rte[RteNames.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), rte[RteNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), rte[RteNames.SurfaceContainerLow]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Outline), rte[RteNames.Outline]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), rte[RteNames.OutlineVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), rte[RteNames.Primary]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), rte[RteNames.ShapeMedium]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraSmall), rte[RteNames.ShapeExtraSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), rte[RteNames.TypescaleBodyLargeSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Weight), rte[RteNames.TypescaleBodyLargeWeight]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), rte[RteNames.TypescaleBodySmallSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Weight), rte[RteNames.TypescaleBodySmallWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", rte[RteNames.LinkInputMinWidth]);

        Assert.Equal("#FEF7FF", palette.Light.Surface);
        Assert.Equal("#1D1B20", palette.Light.OnSurface);
        Assert.Equal("#49454F", palette.Light.OnSurfaceVariant);
        Assert.Equal("#F7F2FA", palette.Light.SurfaceContainerLow);
        Assert.Equal("#79747E", palette.Light.Outline);
        Assert.Equal("#CAC4D0", palette.Light.OutlineVariant);
        Assert.Equal("#6750A4", palette.Light.Primary);
        Assert.Equal("12px", flat[Flare.Css.Tokens.Shape.Medium]);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("1rem", flat[Flare.Css.Tokens.Typography.BodyLarge.Size]);
        Assert.Equal("0.75rem", flat[Flare.Css.Tokens.Typography.BodySmall.Size]);

        Assert.Equal("#141218", palette.Dark.Surface);
        Assert.Equal("#E6E0E9", palette.Dark.OnSurface);
        Assert.Equal("#CAC4D0", palette.Dark.OnSurfaceVariant);
        Assert.Equal("#1D1B20", palette.Dark.SurfaceContainerLow);
        Assert.Equal("#938F99", palette.Dark.Outline);
        Assert.Equal("#49454F", palette.Dark.OutlineVariant);
        Assert.Equal("#D0BCFF", palette.Dark.Primary);
    }
}
