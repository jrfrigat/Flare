using Flare.Abstractions;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.FluentUI2;
using Flare.Theme.Aero;
using Flare.Theme.LiquidGlass;
using Flare.Theme.VisualStudio;
using Flare.Theming;

namespace Flare.Components.Tests;

/// <summary>
/// The QR code's per-theme contracts: the symbol names the theme's on-surface and surface pair
/// through its ForeColor/BackColor parameters, so each palette must supply both roles in both
/// modes.
/// </summary>
public sealed class QrCodeSpecTokensTests
{
    [Fact]
    public void Md3Expressive_QrCodeUsesTheExpressiveRoleMap() => AssertMaterialQrCode(new MaterialDesign3ExpressiveTheme());

    [Fact]
    public void Md3_QrCodeUsesTheMaterialRoleMap() => AssertMaterialQrCode(new MaterialDesign3Theme());

    [Fact]
    public void Md2_QrCodeUsesTheM2RoleMap()
    {
        var theme = new MaterialDesign2Theme();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#212121", palette.Light.OnSurface);
        Assert.Equal("#FFFFFF", palette.Light.Surface);

        // The dark M2 scheme flips the pair; an app that needs dark-on-light passes the colors itself.
        Assert.Equal("#E0E0E0", palette.Dark.OnSurface);
        Assert.Equal("#121212", palette.Dark.Surface);
    }

    [Fact]
    public void Fluent2_QrCodeUsesTheNeutralRoleMap()
    {
        var theme = new FluentUI2Theme();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#242424", palette.Light.OnSurface);
        Assert.Equal("#FFFFFF", palette.Light.Surface);

        Assert.Equal("#F0F0F0", palette.Dark.OnSurface);
        Assert.Equal("#1A1A1A", palette.Dark.Surface);
    }

    [Fact]
    public void Aero_QrCodeUsesTheGlassRoleMap()
    {
        var theme = new AeroTheme();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#1F1F1F", palette.Light.OnSurface);
        Assert.Equal("#FFFFFF", palette.Light.Surface);

        Assert.Equal("#E6EBF0", palette.Dark.OnSurface);
        Assert.Equal("#1E242B", palette.Dark.Surface);
    }

    [Fact]
    public void LiquidGlass_QrCodeUsesTheGlassRoleMap()
    {
        var theme = new LiquidGlassTheme();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#1C1C1E", palette.Light.OnSurface);
        Assert.Equal("#FFFFFF", palette.Light.Surface);

        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#1C1C1E", palette.Dark.Surface);
    }

    [Fact]
    public void VisualStudio_QrCodeUsesTheIDERoleMap()
    {
        var theme = new VisualStudioTheme();
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#1E1E1E", palette.Light.OnSurface);
        Assert.Equal("#FFFFFF", palette.Light.Surface);

        Assert.Equal("#FFFFFF", palette.Dark.OnSurface);
        Assert.Equal("#1E1E1E", palette.Dark.Surface);
    }

    private static void AssertMaterialQrCode(ITheme theme)
    {
        var palette = theme.Palettes.Single(p => p.Id == theme.DefaultPaletteId);

        Assert.Equal("#1D1B20", palette.Light.OnSurface);
        Assert.Equal("#FEF7FF", palette.Light.Surface);

        // The dark scheme flips the pair; an app that needs dark-on-light passes the colors itself.
        Assert.Equal("#E6E0E9", palette.Dark.OnSurface);
        Assert.Equal("#141218", palette.Dark.Surface);
    }
}
