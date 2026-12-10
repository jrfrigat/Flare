using Flare.Abstractions;
using Flare.Components.Barcode;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.Aero;
using Flare.Theme.LiquidGlass;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using BarcodeNames = Flare.Css.Tokens.Barcode.Vars;
using BarcodeSurface = Flare.Css.Tokens.Barcode.Surface;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The barcode's per-theme contracts: the symbol stays scan-safe black on white in every theme,
/// while its quiet fallback takes the theme's surface roles and the caption its type scale.
/// </summary>
public sealed class BarcodeSpecTokensTests
{
    [Fact]
    public void Md3Expressive_BarcodeUsesTheExpressiveRoleMap() => AssertMaterialBarcode(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_BarcodeUsesTheMaterialRoleMap() => AssertMaterialBarcode(new MaterialDesign3Theme());

    [Fact]
    public void Md2_BarcodeUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#F5F5F5", palette.Light.SurfaceContainer);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        // The dark M2 scheme keeps the flat palette.
        Assert.Equal("#242424", palette.Dark.SurfaceContainer);
        Assert.Equal("#BDBDBD", palette.Dark.OnSurfaceVariant);
    }

    [Fact]
    public void Fluent2_BarcodeUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#EBEBEB", palette.Light.SurfaceContainer);
        Assert.Equal("#616161", palette.Light.OnSurfaceVariant);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        Assert.Equal("#2A2A2A", palette.Dark.SurfaceContainer);
        Assert.Equal("#ADADAD", palette.Dark.OnSurfaceVariant);
    }

    [Fact]
    public void Aero_BarcodeUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#E9EFF5", palette.Light.SurfaceContainer);
        Assert.Equal("#44505C", palette.Light.OnSurfaceVariant);
        Assert.Equal("3px", flat[Flare.Css.Tokens.Shape.Small]);

        Assert.Equal("#28313A", palette.Dark.SurfaceContainer);
        Assert.Equal("#AEB9C4", palette.Dark.OnSurfaceVariant);
    }

    [Fact]
    public void LiquidGlass_BarcodeUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#F2F2F7", palette.Light.SurfaceContainer);
        Assert.Equal("#6C6C70", palette.Light.OnSurfaceVariant);
        Assert.Equal("10px", flat[Flare.Css.Tokens.Shape.Small]);

        Assert.Equal("#1C1C1E", palette.Dark.SurfaceContainer);
        Assert.Equal("#AEAEB2", palette.Dark.OnSurfaceVariant);
    }

    [Fact]
    public void VisualStudio_BarcodeUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#EEEEF2", palette.Light.SurfaceContainer);
        Assert.Equal("#6B6B6B", palette.Light.OnSurfaceVariant);
        Assert.Equal("4px", flat[Flare.Css.Tokens.Shape.Small]);

        Assert.Equal("#2C2C2C", palette.Dark.SurfaceContainer);
        Assert.Equal("#CCCCCC", palette.Dark.OnSurfaceVariant);
    }

    private static void AssertMaterialBarcode(ITheme theme)
    {
        var flat = theme.Design.FlattenDesign();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);
        var barcode = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), barcode[BarcodeNames.SurfaceContainer]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), barcode[BarcodeNames.OnSurfaceVariant]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Small), barcode[BarcodeNames.ShapeSmall]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), barcode[BarcodeNames.Spacing2]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S4), barcode[BarcodeNames.Spacing4]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelMedium.Size), barcode[BarcodeNames.TypescaleLabelMediumSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), barcode[BarcodeNames.TypescaleBodySmallSize]);

        // The symbol is scan-safe whatever the palette says.
        Assert.Equal("#000", barcode[BarcodeSurface.Bar]);
        Assert.Equal("#fff", barcode[BarcodeSurface.Ground]);

        Assert.Equal("#F3EDF7", palette.Light.SurfaceContainer);
        Assert.Equal("#49454F", palette.Light.OnSurfaceVariant);
        Assert.Equal("8px", flat[Flare.Css.Tokens.Shape.Small]);

        Assert.Equal("#211F26", palette.Dark.SurfaceContainer);
        Assert.Equal("#CAC4D0", palette.Dark.OnSurfaceVariant);
    }
}
