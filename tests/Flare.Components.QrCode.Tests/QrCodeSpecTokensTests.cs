using Flare.Abstractions;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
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
