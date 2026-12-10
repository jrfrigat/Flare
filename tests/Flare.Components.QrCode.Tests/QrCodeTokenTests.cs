using Flare.Components.QrCode;
using Flare.Theming;
using QrCodeNames = Flare.Css.Tokens.QrCode.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the fallback notice size and the icon plate radius are
/// values a theme can set, their defaults are multiples of base tokens, and the symbol's
/// default colors name the theme's on-surface and surface roles.
/// </summary>
public sealed class QrCodeTokenTests : FlareTestContext
{
    [Fact]
    public void PackageLiteralsComeFromBaseTokens()
    {
        var flat = new QrCodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S6), flat[QrCodeNames.FallbackFontSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S3), flat[QrCodeNames.IconRadius]);
    }

    [Fact]
    public void ComponentDefaultsNameTheSurfaceRoles()
    {
        var qr = new FlareQrCode();

        Assert.Equal($"var({Flare.Css.Tokens.Color.OnSurface})", qr.ForeColor);
        Assert.Equal($"var({Flare.Css.Tokens.Color.Surface})", qr.BackColor);
    }
}
