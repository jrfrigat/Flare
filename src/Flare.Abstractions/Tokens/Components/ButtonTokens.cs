using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Abstractions.Tokens.Components;

/// <summary>
/// Per-theme geometry, typography and state tokens for <c>FlareButton</c>. Scalar properties carry a
/// <see cref="CssVarAttribute"/> naming the <c>--flare-*</c> variable they populate (see
/// <c>Flare.Css.Tokens.Button</c>); the compound radius/label tokens expand to several variables and
/// are mapped in <c>CssVarMap.FlattenDesign</c>.
/// </summary>
public sealed record ButtonTokens
{
    /// <summary>Opacity of the whole button while it is loading, dimming it behind the spinner.</summary>
    [CssVar(Button.LoadingOpacity)] public required string LoadingOpacity { get; init; }
    /// <summary>Stroke width of the loading spinner ring.</summary>
    [CssVar(Button.SpinnerWidth)] public string SpinnerWidth { get; init; } = $"calc({Var(Css.Tokens.Border.Width)} * 2)";
    /// <summary>Fallback container corner radius for buttons that do not set a per-size radius.</summary>
    [CssVar(Button.ContainerRadius)] public string ContainerRadius { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Minimum inline size of a labelled standalone button. Icon-only buttons and the buttons
    /// inside composite controls are exempt, so the value never squeezes a pagination digit or a group
    /// segment. The default leaves the button content-sized; a theme with a redline minimum sets it.</summary>
    [CssVar(Button.MinWidth)] public string MinWidth { get; init; } = Var(Css.Tokens.Spacing.S0);
    /// <summary>Minimum inline size at the xs size. Defaults to <see cref="MinWidth"/>; a language whose
    /// redline minimum grows with the button overrides the sizes it names.</summary>
    [CssVar(Button.MinWidthBySize.Xs)] public string MinWidthXs { get; init; } = Var(Css.Tokens.Button.MinWidth);
    /// <summary>Minimum inline size at the sm size. Defaults to <see cref="MinWidth"/>.</summary>
    [CssVar(Button.MinWidthBySize.Sm)] public string MinWidthSm { get; init; } = Var(Css.Tokens.Button.MinWidth);
    /// <summary>Minimum inline size at the md size. Defaults to <see cref="MinWidth"/>.</summary>
    [CssVar(Button.MinWidthBySize.Md)] public string MinWidthMd { get; init; } = Var(Css.Tokens.Button.MinWidth);
    /// <summary>Minimum inline size at the lg size. Defaults to <see cref="MinWidth"/>.</summary>
    [CssVar(Button.MinWidthBySize.Lg)] public string MinWidthLg { get; init; } = Var(Css.Tokens.Button.MinWidth);
    /// <summary>Minimum inline size at the xl size. Defaults to <see cref="MinWidth"/>.</summary>
    [CssVar(Button.MinWidthBySize.Xl)] public string MinWidthXl { get; init; } = Var(Css.Tokens.Button.MinWidth);

    /// <summary>Negative inline offset of an edge-aligned icon/toggle button at the xs size. Defaults to
    /// the centred space around its glyph so the glyph lines up with adjacent content; a theme may set
    /// its own optical inset.</summary>
    [CssVar(Button.EdgeOffset.Xs)] public string EdgeOffsetXs { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xs)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xs)}) / 2)";
    /// <summary>Negative inline offset of an edge-aligned icon/toggle button at the sm size.</summary>
    [CssVar(Button.EdgeOffset.Sm)] public string EdgeOffsetSm { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Sm)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Sm)}) / 2)";
    /// <summary>Negative inline offset of an edge-aligned icon/toggle button at the md size.</summary>
    [CssVar(Button.EdgeOffset.Md)] public string EdgeOffsetMd { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Md)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Md)}) / 2)";
    /// <summary>Negative inline offset of an edge-aligned icon/toggle button at the lg size.</summary>
    [CssVar(Button.EdgeOffset.Lg)] public string EdgeOffsetLg { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Lg)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Lg)}) / 2)";
    /// <summary>Negative inline offset of an edge-aligned icon/toggle button at the xl size.</summary>
    [CssVar(Button.EdgeOffset.Xl)] public string EdgeOffsetXl { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xl)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xl)}) / 2)";
    // A text button has no container to sit inside, so a language usually hugs its label more tightly
    // than the contained variants do. It is a ladder rather than one value for the same reason
    // PaddingInline is: the tightening that reads right beside a small label is cramped beside a
    // large one. These replace PaddingInline on the Text variant at the matching size.
    /// <summary>Side padding of a text button at the xs size.</summary>
    [CssVar(Button.TextPaddingInline.Xs)] public required string TextPaddingInlineXs { get; init; }
    /// <summary>Side padding of a text button at the sm size.</summary>
    [CssVar(Button.TextPaddingInline.Sm)] public required string TextPaddingInlineSm { get; init; }
    /// <summary>Side padding of a text button at the md size.</summary>
    [CssVar(Button.TextPaddingInline.Md)] public required string TextPaddingInlineMd { get; init; }
    /// <summary>Side padding of a text button at the lg size.</summary>
    [CssVar(Button.TextPaddingInline.Lg)] public required string TextPaddingInlineLg { get; init; }
    /// <summary>Side padding of a text button at the xl size.</summary>
    [CssVar(Button.TextPaddingInline.Xl)] public required string TextPaddingInlineXl { get; init; }

    /// <summary>Space between the icon and the label at the xs size.</summary>
    [CssVar(Button.Gap.Xs)] public required string GapXs { get; init; }
    /// <summary>Space between the icon and the label at the sm size.</summary>
    [CssVar(Button.Gap.Sm)] public required string GapSm { get; init; }
    /// <summary>Space between the icon and the label at the md size.</summary>
    [CssVar(Button.Gap.Md)] public required string GapMd { get; init; }
    /// <summary>Space between the icon and the label at the lg size.</summary>
    [CssVar(Button.Gap.Lg)] public required string GapLg { get; init; }
    /// <summary>Space between the icon and the label at the xl size.</summary>
    [CssVar(Button.Gap.Xl)] public required string GapXl { get; init; }

    // (compound: each expands to 4 per-corner --flare-btn-radius-* vars in CssVarMap.FlattenDesign)
    // A theme is free to give every size the same radius (e.g. by referencing the Shape.Full scale token
    // for a pill at every size) or to ramp the rounding per size; the core takes no position either way.
    /// <summary>Container corner radii at the xs size, one value per corner.</summary>
    public required CornerRadiusTokens RadiusXs { get; init; }
    /// <summary>Container corner radii at the sm size, one value per corner.</summary>
    public required CornerRadiusTokens RadiusSm { get; init; }
    /// <summary>Container corner radii at the md size, one value per corner.</summary>
    public required CornerRadiusTokens RadiusMd { get; init; }
    /// <summary>Container corner radii at the lg size, one value per corner.</summary>
    public required CornerRadiusTokens RadiusLg { get; init; }
    /// <summary>Container corner radii at the xl size, one value per corner.</summary>
    public required CornerRadiusTokens RadiusXl { get; init; }

    /// <summary>Container height at the xs size. The button is a fixed-height control, so this defines
    /// the size step rather than merely constraining it.</summary>
    [CssVar(Button.Height.Xs)] public required string HeightXs { get; init; }
    /// <summary>Container height at the sm size.</summary>
    [CssVar(Button.Height.Sm)] public required string HeightSm { get; init; }
    /// <summary>Container height at the md size.</summary>
    [CssVar(Button.Height.Md)] public required string HeightMd { get; init; }
    /// <summary>Container height at the lg size.</summary>
    [CssVar(Button.Height.Lg)] public required string HeightLg { get; init; }
    /// <summary>Container height at the xl size.</summary>
    [CssVar(Button.Height.Xl)] public required string HeightXl { get; init; }

    /// <summary>Space between the container edge and the content at the xs size, on both sides.</summary>
    [CssVar(Button.PaddingInline.Xs)] public required string PaddingInlineXs { get; init; }
    /// <summary>Space between the container edge and the content at the sm size, on both sides.</summary>
    [CssVar(Button.PaddingInline.Sm)] public required string PaddingInlineSm { get; init; }
    /// <summary>Space between the container edge and the content at the md size, on both sides.</summary>
    [CssVar(Button.PaddingInline.Md)] public required string PaddingInlineMd { get; init; }
    /// <summary>Space between the container edge and the content at the lg size, on both sides.</summary>
    [CssVar(Button.PaddingInline.Lg)] public required string PaddingInlineLg { get; init; }
    /// <summary>Space between the container edge and the content at the xl size, on both sides.</summary>
    [CssVar(Button.PaddingInline.Xl)] public required string PaddingInlineXl { get; init; }

    // Per size rather than one value, because a stroke that reads as a hairline beside a small label is
    // a thread beside a large one - Material thickens it as the button grows. It is reserved on every
    // variant, not just the outlined one, so that changing variant never moves anything.
    /// <summary>Container border width at the xs size.</summary>
    [CssVar(Button.OutlineWidth.Xs)] public string OutlineWidthXs { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Container border width at the sm size.</summary>
    [CssVar(Button.OutlineWidth.Sm)] public string OutlineWidthSm { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Container border width at the md size.</summary>
    [CssVar(Button.OutlineWidth.Md)] public string OutlineWidthMd { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Container border width at the lg size.</summary>
    [CssVar(Button.OutlineWidth.Lg)] public string OutlineWidthLg { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Container border width at the xl size.</summary>
    [CssVar(Button.OutlineWidth.Xl)] public string OutlineWidthXl { get; init; } = Var(Css.Tokens.Border.Width);

    // Selection is a shape change as much as a colour one, and Material states the shape half as a swap:
    // a round button becomes square when selected and a square one becomes round. The value below is the
    // first half of that swap - what a button with the theme's own (round) shape takes when selected -
    // while the explicitly square shape travels to a capsule, which is geometry the core computes from
    // the height rather than a value a theme could usefully name. Per size because the two shapes are a
    // per-size pair in the spec, not one radius applied five times.
    /// <summary>Corner radius of a selected button at the xs size.</summary>
    [CssVar(Button.SelectedRadius.Xs)] public string SelectedRadiusXs { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Corner radius of a selected button at the sm size.</summary>
    [CssVar(Button.SelectedRadius.Sm)] public string SelectedRadiusSm { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Corner radius of a selected button at the md size.</summary>
    [CssVar(Button.SelectedRadius.Md)] public string SelectedRadiusMd { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Corner radius of a selected button at the lg size.</summary>
    [CssVar(Button.SelectedRadius.Lg)] public string SelectedRadiusLg { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Corner radius of a selected button at the xl size.</summary>
    [CssVar(Button.SelectedRadius.Xl)] public string SelectedRadiusXl { get; init; } = Var(Css.Tokens.Shape.Full);
    /// <summary>Corner radius a selected button takes when its rest shape is the explicit square - the
    /// other half of the swap, and the direction that travels outward. A language that does not reshape
    /// on selection points this back at its own square radius, which is the difference between the two
    /// kinds of theme rather than something the core is entitled to decide.</summary>
    [CssVar(Button.SelectedRadiusSquare)] public string SelectedRadiusSquare { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Container background of a selected button, shared by every variant. A theme that wants a
    /// variant to answer selection differently says so in its own stylesheet; this is the one answer the
    /// core paints from.</summary>
    [CssVar(Button.SelectedBg)] public string SelectedBg { get; init; } = Var(Css.Tokens.Color.SecondaryContainer);
    /// <summary>Icon and label colour of a selected button, which must stay legible on
    /// <see cref="SelectedBg"/>.</summary>
    [CssVar(Button.SelectedColor)] public string SelectedColor { get; init; } = Var(Css.Tokens.Color.OnSecondaryContainer);

    // Per-variant toggle paint. Material keeps a separate colour table for toggle buttons - "the default
    // and toggle buttons use different colors" - and every variant lands somewhere its default never
    // goes when selected. Filled is the one that also differs while UNselected, which is why it is the
    // only variant with an unselected pair: a filled toggle at rest is not a filled button.
    /// <summary>Container of a selected Elevated button.</summary>
    [CssVar(Button.Toggle.ElevatedSelectedBg)] public string ElevatedSelectedBg { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Icon and label of a selected Elevated button.</summary>
    [CssVar(Button.Toggle.ElevatedSelectedColor)] public string ElevatedSelectedColor { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Container of a selected Filled button.</summary>
    [CssVar(Button.Toggle.FilledSelectedBg)] public string FilledSelectedBg { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Icon and label of a selected Filled button.</summary>
    [CssVar(Button.Toggle.FilledSelectedColor)] public string FilledSelectedColor { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Container of a selected Tonal button.</summary>
    [CssVar(Button.Toggle.TonalSelectedBg)] public string TonalSelectedBg { get; init; } = Var(Css.Tokens.Color.SecondaryContainer);
    /// <summary>Icon and label of a selected Tonal button.</summary>
    [CssVar(Button.Toggle.TonalSelectedColor)] public string TonalSelectedColor { get; init; } = Var(Css.Tokens.Color.OnSecondaryContainer);
    /// <summary>Container of a selected Outlined button.</summary>
    [CssVar(Button.Toggle.OutlinedSelectedBg)] public string OutlinedSelectedBg { get; init; } = Var(Css.Tokens.Color.InverseSurface);
    /// <summary>Icon and label of a selected Outlined button.</summary>
    [CssVar(Button.Toggle.OutlinedSelectedColor)] public string OutlinedSelectedColor { get; init; } = Var(Css.Tokens.Color.InverseOnSurface);
    /// <summary>Icon and label of a selected standard (text) button. The standard icon button marks
    /// selection with its glyph alone - it keeps no container - so this is the tone the glyph takes.</summary>
    [CssVar(Button.Toggle.TextSelectedColor)] public string TextSelectedColor { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Container of a Filled button that is a toggle and currently unselected - the one state
    /// where being a toggle changes a button before anything has been selected. A theme that draws no
    /// such distinction points this at its own filled container.</summary>
    [CssVar(Button.Toggle.FilledUnselectedBg)] public string FilledUnselectedBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHighest);
    /// <summary>Icon and label of an unselected Filled toggle.</summary>
    [CssVar(Button.Toggle.FilledUnselectedColor)] public string FilledUnselectedColor { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Container of a Tonal button that is a toggle and currently unselected. A theme whose
    /// selected tonal toggle moves off the tonal container points this at that container; one whose
    /// selected toggle keeps it moves the unselected toggle to a neutral surface here instead.</summary>
    [CssVar(Button.Toggle.TonalUnselectedBg)] public string TonalUnselectedBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHighest);
    /// <summary>Icon and label of an unselected Tonal toggle.</summary>
    [CssVar(Button.Toggle.TonalUnselectedColor)] public string TonalUnselectedColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Shorthand <c>outline</c> drawn around the button on keyboard focus
    /// (<c>:focus-visible</c>), not on a pointer press.</summary>
    [CssVar(Button.FocusOutline)] public required string FocusOutline { get; init; }
    /// <summary>Distance the focus outline sits away from the container edge.</summary>
    [CssVar(Button.FocusOutlineOffset)] public required string FocusOutlineOffset { get; init; }
    /// <summary>Shadow drawn on keyboard focus, in addition to the focus outline. A theme that signals
    /// focus with the outline alone parks this at <c>none</c>.</summary>
    [CssVar(Button.FocusShadow)] public required string FocusShadow { get; init; }
    /// <summary>Shadow the Filled variant lifts to on hover. A theme with flat filled buttons parks this
    /// at <c>none</c>.</summary>
    [CssVar(Button.FilledHoverShadow)] public string FilledHoverShadow { get; init; } = Var(Css.Tokens.Elevation.Level1);

    /// <summary>How far a disabled button fades. A language that signals disabled by dimming the whole
    /// control sets a fraction here; one that repaints it in a flat palette leaves it fully opaque and
    /// carries the change in <see cref="DisabledRepaint"/> instead. Per component rather than shared,
    /// because a theme may well dim its other controls while repainting this one.</summary>
    [CssVar(Button.DisabledOpacity)] public required string DisabledOpacity { get; init; }
    /// <summary>How far a disabled button is repainted toward <see cref="DisabledContainer"/>,
    /// <see cref="DisabledContent"/> and <see cref="DisabledStroke"/>, as a percentage: <c>0%</c> keeps the
    /// colours its variant paints (a language that dims), <c>100%</c> replaces them (a language that repaints).
    /// A share rather than a switch, because no CSS value means "leave the colour as the variant painted it".</summary>
    [CssVar(Button.DisabledRepaint)] public required string DisabledRepaint { get; init; }
    /// <summary>Container of a disabled filled, tonal or elevated button (and a FAB). Text and outlined
    /// buttons have no container and keep none.</summary>
    [CssVar(Button.DisabledContainer)] public string DisabledContainer { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 12%, transparent)";
    /// <summary>Label and icon colour of a disabled button.</summary>
    [CssVar(Button.DisabledContent)] public string DisabledContent { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 38%, transparent)";
    /// <summary>Outline colour of a disabled outlined button.</summary>
    [CssVar(Button.DisabledStroke)] public string DisabledStroke { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 12%, transparent)";

    /// <summary>Leading/trailing icon glyph size at the xs size.</summary>
    [CssVar(Button.IconSize.Xs)] public required string IconSizeXs { get; init; }
    /// <summary>Leading/trailing icon glyph size at the sm size.</summary>
    [CssVar(Button.IconSize.Sm)] public required string IconSizeSm { get; init; }
    /// <summary>Leading/trailing icon glyph size at the md size.</summary>
    [CssVar(Button.IconSize.Md)] public required string IconSizeMd { get; init; }
    /// <summary>Leading/trailing icon glyph size at the lg size.</summary>
    [CssVar(Button.IconSize.Lg)] public required string IconSizeLg { get; init; }
    /// <summary>Leading/trailing icon glyph size at the xl size.</summary>
    [CssVar(Button.IconSize.Xl)] public required string IconSizeXl { get; init; }

    /// <summary>Glyph size of an icon-only button at the xs size. Separate from the labelled ramp because
    /// a lone glyph is often drawn larger than one beside a label in a button of the same height.</summary>
    [CssVar(Button.IconOnlyIconSize.Xs)] public required string IconOnlyIconSizeXs { get; init; }
    /// <summary>Glyph size of an icon-only button at the sm size.</summary>
    [CssVar(Button.IconOnlyIconSize.Sm)] public required string IconOnlyIconSizeSm { get; init; }
    /// <summary>Glyph size of an icon-only button at the md size.</summary>
    [CssVar(Button.IconOnlyIconSize.Md)] public required string IconOnlyIconSizeMd { get; init; }
    /// <summary>Glyph size of an icon-only button at the lg size.</summary>
    [CssVar(Button.IconOnlyIconSize.Lg)] public required string IconOnlyIconSizeLg { get; init; }
    /// <summary>Glyph size of an icon-only button at the xl size.</summary>
    [CssVar(Button.IconOnlyIconSize.Xl)] public required string IconOnlyIconSizeXl { get; init; }
    /// <summary>Side of an icon-only button at the xs size, in place of the labelled height. Point it at the
    /// labelled height to keep an icon-only button as tall as a labelled one.</summary>
    [CssVar(Button.IconOnlySize.Xs)] public required string IconOnlySizeXs { get; init; }
    /// <summary>Side of an icon-only button at the sm size.</summary>
    [CssVar(Button.IconOnlySize.Sm)] public required string IconOnlySizeSm { get; init; }
    /// <summary>Side of an icon-only button at the md size.</summary>
    [CssVar(Button.IconOnlySize.Md)] public required string IconOnlySizeMd { get; init; }
    /// <summary>Side of an icon-only button at the lg size.</summary>
    [CssVar(Button.IconOnlySize.Lg)] public required string IconOnlySizeLg { get; init; }
    /// <summary>Side of an icon-only button at the xl size.</summary>
    [CssVar(Button.IconOnlySize.Xl)] public required string IconOnlySizeXl { get; init; }

    // Narrow and wide trade the square content box for a tighter or roomier one, as the Expressive
    // icon-button size table does with its narrow/default/wide leading space. The space is measured on
    // EACH side of the glyph, so the width is glyph + 2 * space. Defaulting to the square's own centred
    // space means the two widths change nothing until a theme names a value.
    /// <summary>Space on each side of the glyph in the narrow icon-only width at the xs size.</summary>
    [CssVar(Button.IconOnlyNarrowSpace.Xs)] public string IconOnlyNarrowSpaceXs { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xs)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xs)}) / 2)";
    /// <summary>Space on each side of the glyph in the narrow icon-only width at the sm size.</summary>
    [CssVar(Button.IconOnlyNarrowSpace.Sm)] public string IconOnlyNarrowSpaceSm { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Sm)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Sm)}) / 2)";
    /// <summary>Space on each side of the glyph in the narrow icon-only width at the md size.</summary>
    [CssVar(Button.IconOnlyNarrowSpace.Md)] public string IconOnlyNarrowSpaceMd { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Md)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Md)}) / 2)";
    /// <summary>Space on each side of the glyph in the narrow icon-only width at the lg size.</summary>
    [CssVar(Button.IconOnlyNarrowSpace.Lg)] public string IconOnlyNarrowSpaceLg { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Lg)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Lg)}) / 2)";
    /// <summary>Space on each side of the glyph in the narrow icon-only width at the xl size.</summary>
    [CssVar(Button.IconOnlyNarrowSpace.Xl)] public string IconOnlyNarrowSpaceXl { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xl)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xl)}) / 2)";
    /// <summary>Space on each side of the glyph in the wide icon-only width at the xs size.</summary>
    [CssVar(Button.IconOnlyWideSpace.Xs)] public string IconOnlyWideSpaceXs { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xs)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xs)}) / 2)";
    /// <summary>Space on each side of the glyph in the wide icon-only width at the sm size.</summary>
    [CssVar(Button.IconOnlyWideSpace.Sm)] public string IconOnlyWideSpaceSm { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Sm)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Sm)}) / 2)";
    /// <summary>Space on each side of the glyph in the wide icon-only width at the md size.</summary>
    [CssVar(Button.IconOnlyWideSpace.Md)] public string IconOnlyWideSpaceMd { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Md)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Md)}) / 2)";
    /// <summary>Space on each side of the glyph in the wide icon-only width at the lg size.</summary>
    [CssVar(Button.IconOnlyWideSpace.Lg)] public string IconOnlyWideSpaceLg { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Lg)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Lg)}) / 2)";
    /// <summary>Space on each side of the glyph in the wide icon-only width at the xl size.</summary>
    [CssVar(Button.IconOnlyWideSpace.Xl)] public string IconOnlyWideSpaceXl { get; init; } = $"calc(({Var(Css.Tokens.Button.IconOnlySize.Xl)} - {Var(Css.Tokens.Button.IconOnlyIconSize.Xl)}) / 2)";

    /// <summary>Corner radius of the explicit square shape at the xs size. The default keeps sharp
    /// corners; a language whose square is a rounded square ramps it.</summary>
    [CssVar(Button.SquareRadius.Xs)] public string SquareRadiusXs { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Corner radius of the explicit square shape at the sm size.</summary>
    [CssVar(Button.SquareRadius.Sm)] public string SquareRadiusSm { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Corner radius of the explicit square shape at the md size.</summary>
    [CssVar(Button.SquareRadius.Md)] public string SquareRadiusMd { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Corner radius of the explicit square shape at the lg size.</summary>
    [CssVar(Button.SquareRadius.Lg)] public string SquareRadiusLg { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Corner radius of the explicit square shape at the xl size.</summary>
    [CssVar(Button.SquareRadius.Xl)] public string SquareRadiusXl { get; init; } = Var(Css.Tokens.Shape.None);
    /// <summary>Corner radius of an icon-only button at the xs size, in place of the labelled
    /// <see cref="RadiusXs"/>. Point it at the labelled radius to round both the same way. An explicit
    /// button shape or the selected state still decides the radius when one applies.</summary>
    [CssVar(Button.IconOnlyRadius.Xs)] public required string IconOnlyRadiusXs { get; init; }
    /// <summary>Corner radius of an icon-only button at the sm size.</summary>
    [CssVar(Button.IconOnlyRadius.Sm)] public required string IconOnlyRadiusSm { get; init; }
    /// <summary>Corner radius of an icon-only button at the md size.</summary>
    [CssVar(Button.IconOnlyRadius.Md)] public required string IconOnlyRadiusMd { get; init; }
    /// <summary>Corner radius of an icon-only button at the lg size.</summary>
    [CssVar(Button.IconOnlyRadius.Lg)] public required string IconOnlyRadiusLg { get; init; }
    /// <summary>Corner radius of an icon-only button at the xl size.</summary>
    [CssVar(Button.IconOnlyRadius.Xl)] public required string IconOnlyRadiusXl { get; init; }
    /// <summary>How far a leading or trailing icon is pulled toward the button edge on its side, taken
    /// out of that side's inline padding. A language that keeps both sides even sets zero.</summary>
    [CssVar(Button.IconInset)] public required string IconInset { get; init; }
    /// <summary>Icon inset of the Text variant. Separate because a text button has its own padding
    /// ladder, and a language may keep its icon side at the full text padding.</summary>
    [CssVar(Button.TextIconInset)] public required string TextIconInset { get; init; }
    /// <summary>Icon and label colour of an Outlined button with no Color set. A language may draw its
    /// outlined button in the accent or keep it neutral; a Color on the button still wins.</summary>
    [CssVar(Button.OutlinedColor)] public string OutlinedColor { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Outline colour of an Outlined button with no Color set.</summary>
    [CssVar(Button.OutlinedBorderColor)] public string OutlinedBorderColor { get; init; } = Var(Css.Tokens.Color.Outline);
    /// <summary>Outline colour of an Outlined button with no Color set while a pointer hovers it.
    /// Defaults to the resting outline, so a language that firms up the stroke on hover names that
    /// stroke here instead; a Color on the button still wins.</summary>
    [CssVar(Button.OutlinedHoverBorderColor)] public string OutlinedHoverBorderColor { get; init; } = Var(Button.OutlinedBorderColor);
    /// <summary>Outline colour of an Outlined button with no Color set while it is pressed. Defaults to
    /// the resting outline.</summary>
    [CssVar(Button.OutlinedPressedBorderColor)] public string OutlinedPressedBorderColor { get; init; } = Var(Button.OutlinedBorderColor);

    /// <summary>Fill of a Filled button with no Color set. A Color on the button still wins.</summary>
    [CssVar(Button.FilledContainer)] public string FilledContainer { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Label and icon colour of a Filled button with no Color set.</summary>
    [CssVar(Button.FilledContent)] public string FilledContent { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Fill of the theme's ordinary button (the Default variant) with no Color set. The default
    /// keeps the established filled look; a theme with a different ordinary button - a neutral secondary,
    /// for example - points it at its own pair.</summary>
    [CssVar(Button.DefaultContainer)] public string DefaultContainer { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Label and icon colour of the ordinary button with no Color set.</summary>
    [CssVar(Button.DefaultContent)] public string DefaultContent { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Border colour of the ordinary button with no Color set. Defaulting to the container
    /// keeps the border invisible on a filled default; a theme with a outlined ordinary button names
    /// its stroke here.</summary>
    [CssVar(Button.DefaultBorderColor)] public string DefaultBorderColor { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Border colour of the ordinary button with no Color set while a pointer hovers it.
    /// Defaults to the resting border, so a language that firms up the stroke on hover names that
    /// stroke here instead; a Color on the button still wins.</summary>
    [CssVar(Button.DefaultHoverBorderColor)] public string DefaultHoverBorderColor { get; init; } = Var(Button.DefaultBorderColor);
    /// <summary>Border colour of the ordinary button with no Color set while it is pressed. Defaults to
    /// the resting border.</summary>
    [CssVar(Button.DefaultPressedBorderColor)] public string DefaultPressedBorderColor { get; init; } = Var(Button.DefaultBorderColor);
    /// <summary>Shadow the ordinary button lifts to on hover. A flat theme parks this at zero elevation.</summary>
    [CssVar(Button.DefaultHoverShadow)] public string DefaultHoverShadow { get; init; } = Var(Css.Tokens.Elevation.Level1);
    /// <summary>Label and icon colour of a Text button with no Color set. A language whose toolbar and
    /// menu commands are neutral chrome names its text colour here; a Color on the button still wins.</summary>
    [CssVar(Button.TextContent)] public string TextContent { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Fill of a Tonal button with no Color set.</summary>
    [CssVar(Button.TonalContainer)] public string TonalContainer { get; init; } = Var(Css.Tokens.Color.SecondaryContainer);
    /// <summary>Label and icon colour of a Tonal button with no Color set.</summary>
    [CssVar(Button.TonalContent)] public string TonalContent { get; init; } = Var(Css.Tokens.Color.OnSecondaryContainer);
    /// <summary>Fill of an Elevated button with no Color set.</summary>
    [CssVar(Button.ElevatedContainer)] public string ElevatedContainer { get; init; } = Var(Css.Tokens.Color.SurfaceContainerLow);
    /// <summary>Label and icon colour of an Elevated button with no Color set.</summary>
    [CssVar(Button.ElevatedContent)] public string ElevatedContent { get; init; } = Var(Css.Tokens.Color.Primary);

    // (compound: each TypeStyle expands to several --flare-btn-label-* vars in CssVarMap.FlattenDesign)
    /// <summary>Label typography at the xs size. Each theme decides which step of its own type scale a
    /// button size maps to.</summary>
    public required TypeStyle LabelXs { get; init; }
    /// <summary>Label typography at the sm size.</summary>
    public required TypeStyle LabelSm { get; init; }
    /// <summary>Label typography at the md size.</summary>
    public required TypeStyle LabelMd { get; init; }
    /// <summary>Label typography at the lg size.</summary>
    public required TypeStyle LabelLg { get; init; }
    /// <summary>Label typography at the xl size.</summary>
    public required TypeStyle LabelXl { get; init; }
}
