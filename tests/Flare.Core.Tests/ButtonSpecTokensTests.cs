using Flare.Abstractions;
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

/// <summary>Verifies the button tokens the specification audit added: the Expressive rounded square and
/// the icon-button narrow/wide spaces, plus the defaults that keep every other theme unchanged.</summary>
public sealed partial class ButtonSpecTokensTests
{
    [Fact]
    public void Expressive_ExplicitSquare_IsARoundedSquarePerSize()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.75rem", flat[Css.Tokens.Button.SquareRadius.Xs]);  // 12dp
        Assert.Equal("0.75rem", flat[Css.Tokens.Button.SquareRadius.Sm]);  // 12dp
        Assert.Equal("1rem", flat[Css.Tokens.Button.SquareRadius.Md]);     // 16dp
        Assert.Equal("1.75rem", flat[Css.Tokens.Button.SquareRadius.Lg]);  // 28dp
        Assert.Equal("1.75rem", flat[Css.Tokens.Button.SquareRadius.Xl]);  // 28dp
    }

    [Fact]
    public void Expressive_IconButtonNarrowAndWideSpaces_FollowTheMeasurementScale()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        Assert.Equal("0.25rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Xs]);  // 4dp
        Assert.Equal("0.75rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Md]);  // 12dp
        Assert.Equal("2rem", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Xl]);     // 32dp
        Assert.Equal("0.625rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Xs]);   // 10dp
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Md]);     // 24dp
        Assert.Equal("4.5rem", flat[Css.Tokens.Button.IconOnlyWideSpace.Xl]);     // 72dp
    }

    [Fact]
    public void OtherThemes_KeepSharpSquaresAndCentredIconWidths()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Shape.None})", flat[Css.Tokens.Button.SquareRadius.Md]);
        Assert.StartsWith("calc(", flat[Css.Tokens.Button.IconOnlyNarrowSpace.Md]);
        Assert.StartsWith("calc(", flat[Css.Tokens.Button.IconOnlyWideSpace.Md]);
    }

    [Fact]
    public void Fluent_ToggleGroupKeepsTheButtonRadiusAndNeutralText()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Fluent has no ButtonGroup; Flare's group keeps the theme's 4px corners and the neutral
        // toggle paints (selected on the secondary pair, unselected on the group's on-surface label).
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Button.SelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondaryContainer})", flat[Css.Tokens.Button.SelectedColor]);
    }

    [Fact]
    public void Fluent_OutlinedToggleKeepsItsTransparentFillAndLabel()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Fluent's checked outline ToggleButton keeps the appearance's transparent fill and its own
        // label; only the frame changes (3px, painted in the theme's CSS). The checked secondary toggle
        // is the shared neutral selected pair (colorNeutralBackground1Selected / Foreground1Selected).
        Assert.Equal("transparent", flat[Css.Tokens.Button.Toggle.OutlinedSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Button.OutlinedColor})", flat[Css.Tokens.Button.Toggle.OutlinedSelectedColor]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Button.SelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondaryContainer})", flat[Css.Tokens.Button.SelectedColor]);
    }

    [Fact]
    public void Fluent_MatchesTheOfficialButtonRamp()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Official useButtonStyles: small 12/400, medium 14/600, large 16/600; icons 20/20/24; radius
        // medium (4) at every size; min width 64/96/96; no optical icon tuck.
        Assert.Equal("0.75rem", flat[Css.Tokens.Button.Label.Sm.Size]);
        Assert.Equal("400", flat[Css.Tokens.Button.Label.Sm.Weight]);
        Assert.Equal("1rem", flat[Css.Tokens.Button.Label.Lg.Size]);
        Assert.Equal("600", flat[Css.Tokens.Button.Label.Lg.Weight]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Button.IconSize.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconSize.Lg]);
        Assert.Equal("4rem", flat[Css.Tokens.Button.MinWidthBySize.Sm]);
        Assert.Equal("6rem", flat[Css.Tokens.Button.MinWidthBySize.Md]);
        Assert.Equal("6rem", flat[Css.Tokens.Button.MinWidthBySize.Lg]);
        Assert.Equal("0", flat[Css.Tokens.Button.IconInset]);
        Assert.Equal("0", flat[Css.Tokens.Button.TextIconInset]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.Radius.LgTopLeft]);
    }

    [Fact]
    public void Fluent_HoverAndPressStrokesAreTheNeutralStrokeRoles()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Official secondary and outline button: colorNeutralStroke1Hover / colorNeutralStroke1Pressed
        // on hover and press. As button tokens they keep the Fluent paint and let a derived theme
        // repaint the ordinary button without the neutral stroke.
        Assert.Equal($"var({FluentCssVars.StrokeHover})", flat[Css.Tokens.Button.DefaultHoverBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokePressed})", flat[Css.Tokens.Button.DefaultPressedBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokeHover})", flat[Css.Tokens.Button.OutlinedHoverBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokePressed})", flat[Css.Tokens.Button.OutlinedPressedBorderColor]);
    }

    [Fact]
    public void Md3_SetsTheComposeMinWidthOnTheSpecSize()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal("3.625rem", flat[Css.Tokens.Button.MinWidthBySize.Md]); // 58dp
    }

    [Fact]
    public void Md2_KeepsTheSixTimesFourPixelRedline()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Spacing.S32})", flat[Css.Tokens.Button.MinWidth]);
    }

    [Fact]
    public void Md2_ToggleGroupMatchesTheButtonToggleGroup()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // MaterialButtonToggleGroup: 4dp outer corners, square inner seams (MDC's innerCornerSize is
        // 0) and a 1dp on-surface-12% frame; the unchecked label is the group's neutral on-surface.
        Assert.Equal($"var({Css.Tokens.Shape.ExtraSmall})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.ExtraSmall})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.OutlineVariant})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal(
            $"var({Css.Tokens.Border.Width}) var({Css.Tokens.Border.Style}) var({Css.Tokens.Color.OutlineVariant})",
            flat[Css.Tokens.ToggleButton.GroupBorder]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
    }

    [Fact]
    public void Md2_OutlinedTogglePaintsTheCheckedWash()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // MDC's checkable outlined button (mtrl_btn_text_btn_bg_color_selector and
        // mtrl_text_btn_text_color_selector): the checked container is colorPrimary at 8% and the checked
        // label is colorPrimary. The checked frame is colorPrimary too, painted by md2-base.css because
        // Material 3's outlined toggle drops its frame when checked.
        Assert.Equal($"color-mix(in srgb, var({Css.Tokens.Color.Primary}) 8%, transparent)",
            flat[Css.Tokens.Button.Toggle.OutlinedSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.OutlinedSelectedColor]);
        // Unchecked is the theme's outlined pair: on-surface-variant label on the on-surface-12% frame.
        Assert.Equal($"var({Css.Tokens.Color.OnSurfaceVariant})", flat[Css.Tokens.Button.OutlinedColor]);
        Assert.Equal($"var({Css.Tokens.Color.OutlineVariant})", flat[Css.Tokens.Button.OutlinedBorderColor]);
    }

    [Fact]
    public void VisualStudio_KeepsFourPixelCornersAtEverySize()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.Radius.LgTopLeft]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.Radius.XlTopLeft]);
    }

    [Fact]
    public void VisualStudio_ToggleGroupKeepsTheCommandChrome()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // The group is an extension over the Fluent record: VS's 4px command corners, the outline
        // frame and the neutral on-surface label.
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
    }

    [Fact]
    public void VisualStudio_ToggleKeepsTheFourPixelCommandCornersWhenSelected()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // "A toggled command changes colour and stays exactly where it is": every selected step keeps
        // the 4px rest corner the README calls "4px corners throughout".
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.SelectedRadius.Xs]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.SelectedRadius.Sm]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.SelectedRadius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.SelectedRadius.Lg]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.Button.SelectedRadius.Xl]);
    }

    [Fact]
    public void Md3_IconButtonTogglePaintsFollowTheTable()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // Filled off = surface-container/on-surface-variant; tonal off keeps the tonal container;
        // tonal on = secondary/on-secondary; standard on = primary glyph with no container.
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainer})", flat[Css.Tokens.Button.Toggle.FilledUnselectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurfaceVariant})", flat[Css.Tokens.Button.Toggle.FilledUnselectedColor]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Button.Toggle.TonalUnselectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondaryContainer})", flat[Css.Tokens.Button.Toggle.TonalUnselectedColor]);
        Assert.Equal($"var({Css.Tokens.Color.Secondary})", flat[Css.Tokens.Button.Toggle.TonalSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondary})", flat[Css.Tokens.Button.Toggle.TonalSelectedColor]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.TextSelectedColor]);
    }

    [Fact]
    public void Md2_IconToggleUsesTheAccentGlyph()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // A 24dp glyph on every step, a circle, and the accent glyph as the on state.
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconOnlyIconSize.Xs]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconOnlyIconSize.Xl]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.TextSelectedColor]);
        Assert.Equal($"calc(var({Css.Tokens.Button.IconOnlySize.Md}) / 2)", flat[Css.Tokens.Button.IconOnlyRadius.Md]);
    }

    [Fact]
    public void Fluent_IconOnlyButtonsFollowTheControlHeights()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Official icon-only ramp: small 24/20, medium 32/20, large 40/24.
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.Height.Sm]);
        Assert.Equal("2rem", flat[Css.Tokens.Button.Height.Md]);
        Assert.Equal("2.5rem", flat[Css.Tokens.Button.Height.Lg]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Button.IconSize.Sm]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Button.IconSize.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Button.IconSize.Sm})", flat[Css.Tokens.Button.IconOnlyIconSize.Sm]);
        Assert.Equal($"var({Css.Tokens.Button.IconSize.Md})", flat[Css.Tokens.Button.IconOnlyIconSize.Md]);
        Assert.Equal($"var({Css.Tokens.Button.IconSize.Lg})", flat[Css.Tokens.Button.IconOnlyIconSize.Lg]);
        Assert.Equal($"var({Css.Tokens.Button.Height.Sm})", flat[Css.Tokens.Button.IconOnlySize.Sm]);
        Assert.Equal($"var({Css.Tokens.Button.Height.Lg})", flat[Css.Tokens.Button.IconOnlySize.Lg]);
    }

    [Fact]
    public void Aero_ToggleIsTheAccentSelectionExtension()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // Aero documents no toggle of its own: selection is the accent pair on the raised variants,
        // the filled toggle rests on the neutral container, and the corners never travel.
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.TonalSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.OutlinedSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainer})", flat[Css.Tokens.Button.Toggle.FilledUnselectedBg]);
        Assert.Equal(flat[Css.Tokens.Button.Radius.MdTopLeft], flat[Css.Tokens.Button.SelectedRadius.Md]);
    }

    [Fact]
    public void Aero_ToggleGroupUsesTheCommandShape()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // Aero has no segmented control; the group is an extension in the theme's command shape: 3px
        // corners with the outline frame and dividers the language draws on its controls.
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.Small})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
    }
}
