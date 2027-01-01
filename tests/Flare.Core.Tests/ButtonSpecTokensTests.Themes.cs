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

// Per-theme button token tests.
public sealed partial class ButtonSpecTokensTests
{
    [Fact]
    public void Aero_IconOnlyButtonsKeepTheCompactToolbarScale()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        // Win7 toolbar/command button heights with their small glyphs, on the theme's corners.
        Assert.Equal("0.875rem", flat[Css.Tokens.Button.IconSize.Xs]);   // 14
        Assert.Equal("1rem", flat[Css.Tokens.Button.IconSize.Md]);       // 16
        Assert.Equal("1.25rem", flat[Css.Tokens.Button.IconSize.Xl]);    // 20
        Assert.Equal($"var({Css.Tokens.Button.IconSize.Md})", flat[Css.Tokens.Button.IconOnlyIconSize.Md]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.Button.IconOnlyRadius.Md]);
    }

    [Fact]
    public void LiquidGlass_IconOnlyButtonsAreGlassCircles()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // Compact glyphs, a pill radius from the button itself, and the theme's full corner.
        Assert.Equal("1rem", flat[Css.Tokens.Button.IconSize.Xs]);
        Assert.Equal("1.25rem", flat[Css.Tokens.Button.IconSize.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.IconSize.Xl]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.Button.IconOnlyRadius.Md]);
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.Button.Radius.MdTopLeft]);
    }

    [Fact]
    public void LiquidGlass_ToggleIsAGlassCapsuleThatKeepsItsShape()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // Liquid Glass has no toggle of its own: selection is the accent pair, the capsule stays a
        // capsule at every size, and the filled toggle rests on the neutral container.
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.TonalSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.Primary})", flat[Css.Tokens.Button.Toggle.OutlinedSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainer})", flat[Css.Tokens.Button.Toggle.FilledUnselectedBg]);
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.Button.SelectedRadius.Md]);
        Assert.Equal(flat[Css.Tokens.Button.Radius.MdTopLeft], flat[Css.Tokens.Button.SelectedRadius.Md]);
    }

    [Fact]
    public void LiquidGlass_ToggleGroupIsAGlassCapsule()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        // The framed group is a Flare extension in the theme's pill language: a capsule on both axes,
        // with the neutral on-surface label.
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
    }

    [Fact]
    public void VisualStudio_IconOnlyButtonsKeepTheMeasuredCommandScale()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        // 24px toolbar command at Xs/Sm, 28px classic command at Md, 16px glyphs on the button corners.
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.Height.Xs]);
        Assert.Equal("1.5rem", flat[Css.Tokens.Button.Height.Sm]);
        Assert.Equal("1.75rem", flat[Css.Tokens.Button.Height.Md]);
        Assert.Equal("1rem", flat[Css.Tokens.Button.IconSize.Xs]);
        Assert.Equal("1rem", flat[Css.Tokens.Button.IconSize.Md]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.Button.IconOnlyRadius.Md]);
    }

    [Fact]
    public void Expressive_ToggleGroupKeepsTheSegmentedControlContainer()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        // Expressive serves its connected button group with FlareButtonGroup; FlareToggleGroup keeps
        // the baseline segmented-control chrome: a full capsule with a 1px outline frame and dividers.
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", flat[Css.Tokens.ToggleButton.GroupRadiusVertical]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal(
            $"var({Css.Tokens.Border.Width}) var({Css.Tokens.Border.Style}) var({Css.Tokens.Color.Outline})",
            flat[Css.Tokens.ToggleButton.GroupBorder]);
    }

    [Fact]
    public void Expressive_SplitButtonMatchesTheComposeTable()
    {
        var flat = new MaterialDesign3ExpressiveTheme().Design.FlattenDesign();

        // Trigger = caret plus the trailing-button spaces: 48dp at xs/sm, square from md.
        Assert.Equal("0.125rem", flat[Css.Tokens.SplitButton.Gap]);              // 2dp between
        Assert.Equal("3rem", flat[Css.Tokens.SplitButton.TriggerWidth.Xs]);      // 48dp
        Assert.Equal("3rem", flat[Css.Tokens.SplitButton.TriggerWidth.Sm]);
        Assert.Equal("auto", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);      // square
        Assert.Equal("1.375rem", flat[Css.Tokens.SplitButton.CaretSize.Xs]);     // 22dp
        Assert.Equal("1.625rem", flat[Css.Tokens.SplitButton.CaretSize.Md]);     // 26dp
        Assert.Equal("2.375rem", flat[Css.Tokens.SplitButton.CaretSize.Lg]);     // 38dp
        Assert.Equal("3.125rem", flat[Css.Tokens.SplitButton.CaretSize.Xl]);     // 50dp

        // Main button spaces: 12/10 and 16/12, symmetric from md (24/24).
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.MainPadding.Start.Xs]);
        Assert.Equal("0.625rem", flat[Css.Tokens.SplitButton.MainPadding.End.Xs]);
        Assert.Equal("1rem", flat[Css.Tokens.SplitButton.MainPadding.Start.Sm]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.MainPadding.End.Sm]);
        Assert.Equal("1.5rem", flat[Css.Tokens.SplitButton.MainPadding.Start.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.SplitButton.MainPadding.End.Md]);
    }

    [Fact]
    public void Md3_SplitButtonFollowsTheButtonTokens()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // The extension reuses the theme's buttons: 2dp seam, a square trigger, the button glyph as
        // the caret, the inner 4/4/4/8/12 ramp and the button's own inline padding.
        Assert.Equal("0.125rem", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("auto", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal($"var({Css.Tokens.Button.IconSize.Md})", flat[Css.Tokens.SplitButton.CaretSize.Md]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal("0.5rem", flat[Css.Tokens.SplitButton.MainRadius.LgTopRight]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.MainRadius.XlTopRight]);
        Assert.Equal($"var({Css.Tokens.Button.PaddingInline.Md})", flat[Css.Tokens.SplitButton.MainPadding.End.Md]);
    }

    [Fact]
    public void Md2_SplitButtonKeepsFourPixelJoints()
    {
        var flat = new MaterialDesign2Theme().Design.FlattenDesign();

        // The seam stays on the M2 4px corner at every size; the outer ends follow the button radius.
        Assert.Equal("0.125rem", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("auto", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.MainRadius.LgTopRight]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.MainRadius.XlTopRight]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.TriggerRadius.LgTopLeft]);
        Assert.Equal("0.25rem", flat[Css.Tokens.SplitButton.TriggerRadius.XlTopLeft]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.SplitButton.MainRadius.MdTopLeft]);
    }

    [Fact]
    public void Fluent_SplitButtonMatchesTheFluentAnatomy()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        // Two buttons flush with a 1px seam: a fixed 24px menu button, a 12px chevron, square inner
        // joints and the 4px outer corners.
        Assert.Equal("1px", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("1.5rem", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal("1.5rem", flat[Css.Tokens.SplitButton.TriggerWidth.Xl]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.CaretSize.Sm]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.CaretSize.Md]);
        Assert.Equal("1rem", flat[Css.Tokens.SplitButton.CaretSize.Lg]);          // large 16px
        Assert.Equal("1rem", flat[Css.Tokens.SplitButton.CaretSize.Xl]);
        Assert.Equal("1rem", flat[Css.Tokens.MenuButton.CaretSize.Lg]);
        Assert.Equal("0px", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal("0px", flat[Css.Tokens.SplitButton.TriggerRadius.MdTopLeft]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.SplitButton.MainRadius.MdTopLeft]);
    }

    [Fact]
    public void Aero_SplitButtonKeepsTheTwoPartCommand()
    {
        var flat = new AeroTheme().Design.FlattenDesign();

        Assert.Equal("1px", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("1.25rem", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.CaretSize.Md]);
        Assert.Equal("0px", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.SplitButton.MainRadius.MdTopLeft]);
    }

    [Fact]
    public void LiquidGlass_SplitButtonJoinsTwoGlassHalves()
    {
        var flat = new LiquidGlassTheme().Design.FlattenDesign();

        Assert.Equal("2px", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("2rem", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal("1rem", flat[Css.Tokens.SplitButton.CaretSize.Md]);
        Assert.Equal("0px", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.SplitButton.MainRadius.MdTopLeft]);
    }

    [Fact]
    public void VisualStudio_SplitButtonKeepsTheCommandBarPair()
    {
        var flat = new VisualStudioTheme().Design.FlattenDesign();

        Assert.Equal("1px", flat[Css.Tokens.SplitButton.Gap]);
        Assert.Equal("1.25rem", flat[Css.Tokens.SplitButton.TriggerWidth.Md]);
        Assert.Equal("0.75rem", flat[Css.Tokens.SplitButton.CaretSize.Md]);
        Assert.Equal("0px", flat[Css.Tokens.SplitButton.MainRadius.MdTopRight]);
        Assert.Equal($"var({Css.Tokens.Button.Radius.MdTopLeft})", flat[Css.Tokens.SplitButton.MainRadius.MdTopLeft]);
    }

    [Fact]
    public void Md3_ToggleGroupKeepsTheSegmentedButtonTable()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // OutlinedSegmentedButtonTokens: CornerFull, 1px outline dividers, selected
        // secondary-container / on-secondary-container; an unselected segment takes the group's
        // neutral on-surface label rather than the segment variant's content colour.
        Assert.Equal($"var({Css.Tokens.Shape.Full})", flat[Css.Tokens.ToggleButton.GroupRadius]);
        Assert.Equal($"var({Css.Tokens.Color.Outline})", flat[Css.Tokens.ToggleButton.GroupDivider]);
        Assert.Equal($"var({Css.Tokens.Color.OnSurface})", flat[Css.Tokens.ToggleButton.GroupLabel]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Button.SelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.OnSecondaryContainer})", flat[Css.Tokens.Button.SelectedColor]);
    }

    [Fact]
    public void Md3_ToggleKeepsItsShapeAndUsesTheToggleTable()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        // No round/square swap in baseline: the selected radius is the button's own half height.
        Assert.Equal($"calc(var({Css.Tokens.Button.Height.Md}) / 2)", flat[Css.Tokens.Button.SelectedRadius.Md]);
        // The toggle paint table.
        Assert.Equal($"var({Css.Tokens.Color.Secondary})", flat[Css.Tokens.Button.Toggle.TonalSelectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.SecondaryContainer})", flat[Css.Tokens.Button.Toggle.TonalUnselectedBg]);
        Assert.Equal($"var({Css.Tokens.Color.SurfaceContainer})", flat[Css.Tokens.Button.Toggle.FilledUnselectedBg]);
    }

    [Fact]
    public void ButtonEdgeOffsetAndSpinnerWidthFollowTheButtonTokens()
    {
        var flat = new MaterialDesign3Theme().Design.FlattenDesign();

        Assert.Equal($"calc((var({Css.Tokens.Button.IconOnlySize.Md}) - var({Css.Tokens.Button.IconOnlyIconSize.Md})) / 2)",
            flat[Css.Tokens.Button.EdgeOffset.Md]);
        Assert.Equal($"calc((var({Css.Tokens.Button.IconOnlySize.Sm}) - var({Css.Tokens.Button.IconOnlyIconSize.Sm})) / 2)",
            flat[Css.Tokens.Button.EdgeOffset.Sm]);
        Assert.Equal($"calc(var({Css.Tokens.Border.Width}) * 2)", flat[Css.Tokens.Button.SpinnerWidth]);
    }
}
