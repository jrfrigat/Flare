using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theming;

namespace Flare.Core.Tests;

/// <summary>
/// The feedback family's M3 contracts: the overlay surfaces and typography the spec names, the
/// status containers the themes' extensions borrow, and the progress ramp with its baseline and
/// Expressive timings. Pinned so a token edit cannot drift them silently.
/// </summary>
public sealed class FeedbackSpecTokensTests
{
    [Fact]
    public void Md3Expressive_DialogIsTheM3Surface()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainerHigh})", flat[Css.Tokens.DialogPanel.Bg]);
        Assert.Equal($"var({Css.Tokens.Shape.ExtraLarge})", flat[Css.Tokens.DialogPanel.Radius]);
        Assert.Equal("28px", flat[Css.Tokens.Shape.ExtraLarge]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.DialogPanel.Shadow]);
    }

    [Fact]
    public void Md3Expressive_SnackbarIsTheInverseSurfaceBar()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.InverseSurface})", flat[Css.Tokens.SnackbarPanel.Bg]);
        Assert.Equal($"var({Css.Tokens.Color.InversePrimary})", flat[Css.Tokens.SnackbarPanel.ActionColor]);
        Assert.Equal($"var({Css.Tokens.Shape.ExtraSmall})", flat[Css.Tokens.SnackbarPanel.Radius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.SnackbarPanel.Shadow]);
    }

    [Fact]
    public void Md3Expressive_AlertUsesTheAccentContainers()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.PrimaryContainer})", flat[Css.Tokens.Alert.InfoBg]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Alert.SuccessBg]);
        Assert.Equal($"var({Css.Tokens.Color.TertiaryContainer})", flat[Css.Tokens.Alert.WarningBg]);
    }

    [Fact]
    public void Md3Expressive_ProgressKeepsTheM3RampAndExpressiveTimings()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("4px", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Md]);
        Assert.Equal("40px", flat[Css.Tokens.ProgressField.CircularSize.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.StopSize]);
        Assert.Equal("1750ms", flat[Css.Tokens.ProgressField.LinearIndeterminateDuration]);
        Assert.Equal("1500ms", flat[Css.Tokens.ProgressField.CircularIndeterminateRotationDuration]);
        Assert.Equal("6000ms", flat[Css.Tokens.ProgressField.CircularIndeterminateProgressDuration]);
    }

    [Fact]
    public void Md3_FeedbackKeepsTheBaselineRampAndTimings()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal("4px", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Md]);
        Assert.Equal("40px", flat[Css.Tokens.ProgressField.CircularSize.Md]);
        // The baseline theme does not ride the Expressive timings; the wave belongs to MD3E alone.
        Assert.Equal("1500ms", flat[Css.Tokens.ProgressField.LinearIndeterminateDuration]);
        Assert.Equal("1400ms", flat[Css.Tokens.ProgressField.CircularIndeterminateRotationDuration]);
        Assert.Equal("1400ms", flat[Css.Tokens.ProgressField.CircularIndeterminateProgressDuration]);
    }

    [Fact]
    public void Md3Expressive_ExtensionsAndScrimKeepTheirValues()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.4", flat[Css.Tokens.SkeletonField.PulseMinOpacity]);
        Assert.Equal("12%", flat[Css.Tokens.SkeletonField.WaveOpacity]);
        Assert.Equal("0.5", flat[Css.Tokens.EmptyState.IconOpacity]);
        Assert.Equal("32rem", flat[Css.Tokens.EmptyState.DescriptionMaxWidth]);
        Assert.Equal("0.32", flat[Css.Tokens.ScrimField.Opacity]);
    }
}
