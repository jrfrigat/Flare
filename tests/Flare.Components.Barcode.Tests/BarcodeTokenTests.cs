using Flare.Components.Barcode;
using Flare.Theming;
using BarcodeNames = Flare.Css.Tokens.Barcode.Vars;
using BarcodeSurface = Flare.Css.Tokens.Barcode.Surface;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the placeholder size and caption tracking are multiples of
/// base tokens, and the bar/ground pair stays the scan-safe literal in every theme and mode.
/// </summary>
public sealed class BarcodeTokenTests : FlareTestContext
{
    [Fact]
    public void PackageLiteralsComeFromBaseTokensAndBarsStayScanSafe()
    {
        var flat = new BarcodeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S32), flat[BarcodeNames.PlaceholderMinHeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S32)} * 3)", flat[BarcodeNames.PlaceholderMinWidth]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.LabelMedium.Size)} * 0.12)", flat[BarcodeNames.CaptionTracking]);

        Assert.Equal("#000", flat[BarcodeSurface.Bar]);
        Assert.Equal("#fff", flat[BarcodeSurface.Ground]);
    }
}
