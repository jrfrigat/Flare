using Flare.Abstractions.Tokens.Components;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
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
        Assert.Equal("10rem", flat[Css.Tokens.DialogPanel.MinHeight]);
    }

    [Fact]
    public void DialogMinimumHeight_IsOptionalAndDefaultsToNoFloor()
    {
        var dialog = new DialogTokens
        {
            IconSize = "1rem",
            MinWidth = "1rem",
            MaxWidthXs = "1rem",
            MaxWidthSm = "1rem",
            MaxWidthMd = "1rem",
            MaxWidthLg = "1rem",
            MaxWidthXl = "1rem",
            CloseSize = "1rem",
        };

        Assert.Equal("auto", dialog.MinHeight);
        Assert.Null(typeof(DialogTokens).GetProperty(nameof(DialogTokens.MinHeight))!
            .GetCustomAttributes(typeof(System.Runtime.CompilerServices.RequiredMemberAttribute), false)
            .FirstOrDefault());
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
    public void Md2_FeedbackMatchesTheM2Spec()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Color.Surface})", flat[Css.Tokens.DialogPanel.Bg]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.ExtraSmall]);
        Assert.Equal("17.5rem", flat[Css.Tokens.DialogPanel.MinWidth]);
        Assert.Equal("10rem", flat[Css.Tokens.DialogPanel.MinHeight]);
        Assert.Equal("35rem", flat[Css.Tokens.DialogPanel.MaxWidthMd]);

        // The MDC snackbar: on-surface mixed 80% into surface, 344 to 672px wide.
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.OnSurface}) 80%, var({Css.Tokens.Color.Surface}))", flat[Css.Tokens.SnackbarPanel.Bg]);
        Assert.Equal("21.5rem", flat[Css.Tokens.SnackbarPanel.MinWidth]);
        Assert.Equal("42rem", flat[Css.Tokens.SnackbarPanel.MaxWidth]);

        Assert.Equal("4px", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
        Assert.Equal("40px", flat[Css.Tokens.ProgressField.CircularSize.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Md]);
        Assert.Equal("0.32", flat[Css.Tokens.ScrimField.Opacity]);
    }

    [Fact]
    public void Fluent2_FeedbackMatchesTheFluentSpec()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Dialog and toast sit on colorNeutralBackground1, the same neutral plane as the app bar.
        Assert.Equal($"var({FluentCssVars.NeutralBg1}, var({Css.Tokens.Color.Surface}))", flat[Css.Tokens.DialogPanel.Bg]);
        Assert.Equal("10rem", flat[Css.Tokens.DialogPanel.MinHeight]);
        Assert.Equal($"var({FluentCssVars.NeutralBg1}, var({Css.Tokens.Color.Surface}))", flat[Css.Tokens.SnackbarPanel.Bg]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SnackbarPanel.PaddingBlock]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SnackbarPanel.PaddingInline]);
        Assert.Equal($"8px", flat[Css.Tokens.Shape.Large]);

        // The MessageBar intent carries its own icon colour.
        Assert.Equal($"var({FluentCssVars.MessageBarInfoBg}, var({Css.Tokens.Color.InfoContainer}))", flat[Css.Tokens.Alert.InfoBg]);
        Assert.Equal($"var({FluentCssVars.MessageBarInfoIcon}, var({Css.Tokens.Color.OnSurface}))", flat[Css.Tokens.Alert.InfoIconColor]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.Alert.InfoColor]);

        // colorBackgroundOverlay: 0.4 light, 0.5 dark.
        Assert.Equal($"var({FluentCssVars.OverlayOpacity}, 0.32)", flat[Css.Tokens.ScrimField.Opacity]);
        Assert.Equal("0.4", FluentUI2Tokens.Extended[FluentCssVars.OverlayOpacity]);
        Assert.Equal("0.5", FluentUI2Tokens.DarkExtended[FluentCssVars.OverlayOpacity]);
        // The theme names a role, so a foreign palette follows it; the exact Fluent values belong to
        // the Fluent palettes, which is what keeps the built-in look while any palette can recolor it.
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainerHigh})", FluentUI2Tokens.Extended[FluentCssVars.NeutralBg1]);
        Assert.Equal("#FFFFFF", Fluent2Palettes.Blue.Tokens![FluentCssVars.NeutralBg1]);
        Assert.Equal("#292929", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.NeutralBg1]);
        Assert.Equal($"var({Css.Tokens.Color.Info})", FluentUI2Tokens.Extended[FluentCssVars.MessageBarInfoBorder]);
        Assert.Equal("#D1D1D1", Fluent2Palettes.Blue.Tokens![FluentCssVars.MessageBarInfoBorder]);
        Assert.Equal("#3B0509", Fluent2Palettes.Blue.DarkTokens![FluentCssVars.MessageBarErrorBg]);

        // The spinner ramp: the five largest Fluent steps, medium default, with the spec strokes.
        Assert.Equal("24px", flat[Css.Tokens.ProgressField.CircularSize.Xs]);
        Assert.Equal("28px", flat[Css.Tokens.ProgressField.CircularSize.Sm]);
        Assert.Equal("32px", flat[Css.Tokens.ProgressField.CircularSize.Md]);
        Assert.Equal("36px", flat[Css.Tokens.ProgressField.CircularSize.Lg]);
        Assert.Equal("44px", flat[Css.Tokens.ProgressField.CircularSize.Xl]);
        Assert.Equal("2px", flat[Css.Tokens.ProgressField.CircularWidth.Xs]);
        Assert.Equal("2px", flat[Css.Tokens.ProgressField.CircularWidth.Sm]);
        Assert.Equal("3px", flat[Css.Tokens.ProgressField.CircularWidth.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Xl]);
    }

    [Fact]
    public void DialogSpacingAndActionsTokensKeepTheBaselineDefaults()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal(
            $"var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S8})",
            flat[Css.Tokens.DialogPanel.HeaderPadding]);
        Assert.Equal(
            $"var({Css.Tokens.Spacing.S0}) var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S12})",
            flat[Css.Tokens.DialogPanel.ContentPadding]);
        Assert.Equal($"var({Css.Tokens.Spacing.S0})", flat[Css.Tokens.DialogPanel.ContentActionsGap]);
        Assert.Equal(
            $"var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S0})",
            flat[Css.Tokens.DialogPanel.IconPadding]);
        Assert.Equal(
            $"var({Css.Tokens.Spacing.S0}) var({Css.Tokens.Spacing.S12}) var({Css.Tokens.Spacing.S8})",
            flat[Css.Tokens.DialogPanel.DividerMargin]);
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.DialogPanel.HeaderGap]);
        Assert.Equal($"var({Css.Tokens.Spacing.S6})", flat[Css.Tokens.DialogPanel.CloseInset]);
        Assert.Equal($"var({Css.Tokens.Spacing.S12})", flat[Css.Tokens.DialogPanel.ActionsPaddingBlock]);
        Assert.Equal($"var({Css.Tokens.Spacing.S12})", flat[Css.Tokens.DialogPanel.ActionsPaddingInline]);
        Assert.Equal($"var({Css.Tokens.Spacing.S4})", flat[Css.Tokens.DialogPanel.ActionsGap]);
        Assert.Equal("transparent", flat[Css.Tokens.DialogPanel.ActionsBg]);
        Assert.Equal(
            $"0 var({Css.Tokens.Border.Style}) var({Css.Tokens.Color.OutlineVariant})",
            flat[Css.Tokens.DialogPanel.ActionsBorder]);
    }

    [Fact]
    public void Aero_FeedbackMatchesTheThemeLanguage()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // The dialog is the theme's raised panel: the palette's container tone, the compact glass
        // corner and the soft level-3 shadow.
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainerHigh})", flat[Css.Tokens.DialogPanel.Bg]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.DialogPanel.Radius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal($"var({Css.Tokens.Elevation.Level3})", flat[Css.Tokens.DialogPanel.Shadow]);
        Assert.Equal("2px", flat[Css.Tokens.Shape.ExtraSmall]);

        Assert.Equal("1px", flat[Css.Tokens.Alert.BorderWidth]);
        Assert.Equal("0.625rem 0.875rem", flat[Css.Tokens.Alert.Padding]);
        Assert.Equal("0.75rem", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Lg]);
        Assert.Equal("butt", flat[Css.Tokens.ProgressField.CircularCap]);
        Assert.Equal("0.32", flat[Css.Tokens.ScrimField.Opacity]);
    }

    [Fact]
    public void LiquidGlass_FeedbackMatchesTheGlassLanguage()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // The dialog and snackbar are glass panels at the theme's own large and small corners.
        Assert.Equal($"var({Css.Tokens.Shape.ExtraLarge})", flat[Css.Tokens.DialogPanel.Radius]);
        Assert.Equal("28px", flat[Css.Tokens.Shape.ExtraLarge]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.SnackbarPanel.Radius]);

        // The alert is a borderless capsule with the sheen and the inset rim.
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.Alert.Radius]);
        Assert.Equal("20px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal("0px", flat[Css.Tokens.Alert.BorderWidth]);

        Assert.Equal("0.375rem", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
        Assert.Equal("4px", flat[Css.Tokens.ProgressField.CircularWidth.Lg]);
        Assert.Equal("butt", flat[Css.Tokens.ProgressField.CircularCap]);
        Assert.Equal("0", flat[Css.Tokens.ProgressField.CircularGap]);
        Assert.Equal("0.32", flat[Css.Tokens.ScrimField.Opacity]);
    }

    [Fact]
    public void VisualStudio_FeedbackUsesTheChromePanels()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // Dialog and snackbar are tool-window panels, not the editor surface Fluent's fallback lands on.
        Assert.Equal($"var({VisualStudioCssVars.ChromeToolWindow})", flat[Css.Tokens.DialogPanel.Bg]);
        Assert.Equal($"var({VisualStudioCssVars.ChromeToolWindow})", flat[Css.Tokens.SnackbarPanel.Bg]);
        Assert.Equal($"var({Css.Tokens.Shape.Large})", flat[Css.Tokens.DialogPanel.Radius]);
        Assert.Equal("6px", flat[Css.Tokens.Shape.Large]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.SnackbarPanel.Radius]);
        Assert.Equal("4px", flat[Css.Tokens.Shape.Small]);

        // The alert keeps the IDE frame, and the scrim falls back to the family default in this theme.
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Alert.Radius]);
        Assert.Equal("1px", flat[Css.Tokens.Alert.BorderWidth]);
        Assert.Equal($"var({FluentCssVars.OverlayOpacity}, 0.32)", flat[Css.Tokens.ScrimField.Opacity]);

        Assert.Equal("0.375rem", flat[Css.Tokens.ProgressField.LinearHeight.Md]);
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
