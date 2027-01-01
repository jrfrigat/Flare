using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>
/// Design tokens for the field control well (Input/Select/TextArea/...). Font, text/caret color, error and
/// label/helper styling are NOT tokens here - they are owned by the shared field frame and typescale/color
/// scales. What remains is the control-well geometry and per-variant/-state borders the CSS reads.
/// </summary>
public sealed record InputTokens
{
    /// <summary>Background color of the filled variant control.</summary>
    [CssVar(InputField.FilledBg)] public string FilledBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHighest);

    /// <summary>
    /// Colour of the control-well border on all four sides. The border width is reserved on every variant
    /// in the CSS, so the field's height never shifts between filled and outlined; the theme sets only the
    /// colour, and <c>transparent</c> hides a side (the filled variant's top/left/right).
    /// </summary>
    [CssVar(InputField.BorderColor)] public required string BorderColor { get; init; }

    /// <summary>Border radius of the control well (rounded-top for the filled variant).</summary>
    [CssVar(InputField.OutlinedRadius)] public string OutlinedRadius { get; init; } = $"{Var(Css.Tokens.Shape.ExtraSmall)} {Var(Css.Tokens.Shape.ExtraSmall)} {Var(Css.Tokens.Shape.None)} {Var(Css.Tokens.Shape.None)}";

    /// <summary>Resting bottom-border colour (the filled variant's active indicator). Overrides
    /// <see cref="BorderColor"/> on the bottom edge only.</summary>
    [CssVar(InputField.BorderBottomColor)] public string BorderBottomColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>
    /// Focus indicator drawn as a <c>box-shadow</c> on the field well when focused (mouse or keyboard).
    /// A <c>box-shadow</c> is used so the indicator is layout-neutral (the field never grows/jumps): an
    /// <c>inset</c> shadow offset onto the bottom edge gives a bottom active indicator, and a spread-only
    /// <c>inset</c> shadow gives a full ring. Set to <c>none</c> when the theme uses
    /// <see cref="FocusOutline"/> instead. The filled/outlined per-variant classes override it.
    /// </summary>
    [CssVar(InputField.FocusRing)] public required string FocusRing { get; init; }

    /// <summary>
    /// Focus indicator drawn as a real CSS <c>outline</c> on the field well when focused - an alternative to
    /// <see cref="FocusRing"/> for themes that want a browser-native focus rectangle, as an <c>outline</c>
    /// shorthand. Use <c>none</c> to opt out (ring-only themes).
    /// </summary>
    [CssVar(InputField.FocusOutline)] public required string FocusOutline { get; init; }

    /// <summary>Offset of the focus <see cref="FocusOutline"/> from the field edge (CSS <c>outline-offset</c>).</summary>
    [CssVar(InputField.FocusOutlineOffset)] public required string FocusOutlineOffset { get; init; }

    /// <summary>Hover bottom-border colour.</summary>
    [CssVar(InputField.HoverBorderBottomColor)] public string HoverBorderBottomColor { get; init; } = Var(Css.Tokens.Color.OnSurface);

    /// <summary>Bottom-border colour while the field has focus. It outranks the hover colour, so a
    /// focused field keeps its focus indicator under the pointer.</summary>
    [CssVar(InputField.FocusBorderBottomColor)] public required string FocusBorderBottomColor { get; init; }

    /// <summary>Hover state-layer overlay for the filled variant.</summary>
    [CssVar(InputField.HoverStateLayer)] public string HoverStateLayer { get; init; } = $"linear-gradient(color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 8%, transparent), color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 8%, transparent))";

    /// <summary>Control padding at the extra-small size.</summary>
    [CssVar(InputField.PaddingXs)] public required string PaddingXs { get; init; }

    /// <summary>Control padding at the small size.</summary>
    [CssVar(InputField.PaddingSm)] public required string PaddingSm { get; init; }

    /// <summary>Control padding at the default (medium) size - the field a component renders when no
    /// size is asked for.</summary>
    [CssVar(InputField.PaddingMd)] public required string PaddingMd { get; init; }

    /// <summary>Control padding at the large size.</summary>
    [CssVar(InputField.PaddingLg)] public required string PaddingLg { get; init; }

    /// <summary>Control padding at the extra-large size. The field height comes from <see cref="HeightMd"/>
    /// and its siblings, not from padding, so the five paddings only place the content inside that
    /// height.</summary>
    [CssVar(InputField.PaddingXl)] public required string PaddingXl { get; init; }

    /// <summary>Height of the field well at the extra-small size.</summary>
    [CssVar(InputField.HeightXs)] public required string HeightXs { get; init; }

    /// <summary>Height of the field well at the small size.</summary>
    [CssVar(InputField.HeightSm)] public required string HeightSm { get; init; }

    /// <summary>
    /// Height of the field well at the default (medium) size - the height a field takes when no size is
    /// asked for, and the one every control in the family has to agree on. The WELL is what is measured,
    /// border included, because that is the box the caller sees beside a button or another field.
    /// </summary>
    [CssVar(InputField.HeightMd)] public required string HeightMd { get; init; }

    /// <summary>Height of the field well at the large size.</summary>
    [CssVar(InputField.HeightLg)] public required string HeightLg { get; init; }

    /// <summary>
    /// Height of the field well at the extra-large size. These five are the family height ramp: a
    /// single-line well is exactly this tall whatever it holds - text, a chevron, a clear button, a
    /// picker toggle, a numeric stepper - and the wells that legitimately grow (TextArea, TagField) take
    /// it as their floor. The theme owns the ordering; a large step shorter than the medium one is a theme
    /// bug the stylesheet cannot correct. Leave room for the content: a step shorter than its own padding
    /// plus a line of text makes the control box overflow the well it is centred in.
    /// </summary>
    [CssVar(InputField.HeightXl)] public required string HeightXl { get; init; }

    /// <summary>
    /// Size of the leading/trailing icons, including the expand toggle the date and time pickers put in the
    /// trailing slot - they are the same field affordance, so one token drives all of them.
    /// </summary>
    [CssVar(InputField.IconSize)] public required string IconSize { get; init; }

    /// <summary>Color of the placeholder text.</summary>
    [CssVar(InputField.PlaceholderColor)] public string PlaceholderColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Disabled background color.</summary>
    [CssVar(InputField.DisabledBg)] public string DisabledBg { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 4%, transparent)";

    /// <summary>Disabled border/indicator color.</summary>
    [CssVar(InputField.DisabledIndicator)] public string DisabledIndicator { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 38%, transparent)";

    /// <summary>Bottom-border color of an errored field on hover.</summary>
    [CssVar(InputField.ErrorHoverIndicator)] public string ErrorHoverIndicator { get; init; } = Var(Css.Tokens.Color.OnErrorContainer);

    /// <summary>How far a disabled field's content fades - label, helper, adornments, icons and the
    /// placeholder, plus the numeric stepper. A language that repaints them in a flat palette leaves this
    /// opaque and carries the change in its own stylesheet, since a foreground colour has no value
    /// meaning "leave this as painted".</summary>
    [CssVar(InputField.DisabledOpacity)] public string DisabledOpacity { get; init; } = Var(Css.Tokens.State.DisabledOpacity);

    /// <summary>Border colour on all four sides while the field has focus; the bottom edge follows
    /// <see cref="FocusBorderBottomColor"/>. The resting colour for a theme whose focus leaves the border alone.</summary>
    [CssVar(InputField.FocusBorderColor)] public required string FocusBorderColor { get; init; }

    /// <summary>Border colour on all four sides of a field in the error state; the bottom edge follows
    /// <see cref="ErrorBorderBottomColor"/>. <c>transparent</c> for a language that marks errors with the
    /// bottom indicator alone.</summary>
    [CssVar(InputField.ErrorBorderColor)] public required string ErrorBorderColor { get; init; }

    /// <summary>Bottom-border colour of a field in the error state.</summary>
    [CssVar(InputField.ErrorBorderBottomColor)] public string ErrorBorderBottomColor { get; init; } = Var(Css.Tokens.Color.Error);

    /// <summary>Focus indicator (<c>box-shadow</c>) of a focused field in the error state, in place of
    /// <see cref="FocusRing"/>.</summary>
    [CssVar(InputField.ErrorFocusRing)] public required string ErrorFocusRing { get; init; }

    // Explicit variants. A field with Variant="Filled" or "Outlined" points its own well variables at one of
    // the two sets below, so each theme decides what its filled and outlined fields look like. The values
    // must not refer to the field's own --flare-input-* variables: the variant class rebinds those.

    /// <summary>Well background of a filled field.</summary>
    [CssVar(InputField.Filled.Bg)] public string FilledVariantBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHighest);
    /// <summary>Border colour (all four sides) of a filled field.</summary>
    [CssVar(InputField.Filled.BorderColor)] public required string FilledVariantBorderColor { get; init; }
    /// <summary>Bottom-border colour (the active indicator) of a filled field.</summary>
    [CssVar(InputField.Filled.BorderBottomColor)] public string FilledVariantBorderBottomColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Corner radius of a filled field.</summary>
    [CssVar(InputField.Filled.Radius)] public string FilledVariantRadius { get; init; } = $"{Var(Css.Tokens.Shape.ExtraSmall)} {Var(Css.Tokens.Shape.ExtraSmall)} {Var(Css.Tokens.Shape.None)} {Var(Css.Tokens.Shape.None)}";
    /// <summary>Focus indicator (<c>box-shadow</c>) of a filled field.</summary>
    [CssVar(InputField.Filled.FocusRing)] public required string FilledVariantFocusRing { get; init; }
    /// <summary>Border colour (all four sides) of a focused filled field.</summary>
    [CssVar(InputField.Filled.FocusBorderColor)] public required string FilledVariantFocusBorderColor { get; init; }
    /// <summary>Bottom-border colour of a focused filled field.</summary>
    [CssVar(InputField.Filled.FocusBorderBottomColor)] public required string FilledVariantFocusBorderBottomColor { get; init; }
    /// <summary>Border colour (all four sides) of a filled field in the error state.</summary>
    [CssVar(InputField.Filled.ErrorBorderColor)] public required string FilledVariantErrorBorderColor { get; init; }
    /// <summary>Bottom-border colour of a filled field in the error state.</summary>
    [CssVar(InputField.Filled.ErrorBorderBottomColor)] public string FilledVariantErrorBorderBottomColor { get; init; } = Var(Css.Tokens.Color.Error);
    /// <summary>Focus indicator (<c>box-shadow</c>) of a focused filled field in the error state.</summary>
    [CssVar(InputField.Filled.ErrorFocusRing)] public required string FilledVariantErrorFocusRing { get; init; }

    /// <summary>Well background of an outlined field.</summary>
    [CssVar(InputField.Outlined.Bg)] public required string OutlinedVariantBg { get; init; }
    /// <summary>Border colour (all four sides) of an outlined field.</summary>
    [CssVar(InputField.Outlined.BorderColor)] public string OutlinedVariantBorderColor { get; init; } = Var(Css.Tokens.Color.Outline);
    /// <summary>Bottom-border colour of an outlined field.</summary>
    [CssVar(InputField.Outlined.BorderBottomColor)] public string OutlinedVariantBorderBottomColor { get; init; } = Var(Css.Tokens.Color.Outline);
    /// <summary>Corner radius of an outlined field.</summary>
    [CssVar(InputField.Outlined.Radius)] public string OutlinedVariantRadius { get; init; } = Var(Css.Tokens.Shape.ExtraSmall);
    /// <summary>Focus indicator (<c>box-shadow</c>) of an outlined field.</summary>
    [CssVar(InputField.Outlined.FocusRing)] public required string OutlinedVariantFocusRing { get; init; }
    /// <summary>Border colour (all four sides) of a focused outlined field.</summary>
    [CssVar(InputField.Outlined.FocusBorderColor)] public required string OutlinedVariantFocusBorderColor { get; init; }
    /// <summary>Bottom-border colour of a focused outlined field.</summary>
    [CssVar(InputField.Outlined.FocusBorderBottomColor)] public required string OutlinedVariantFocusBorderBottomColor { get; init; }
    /// <summary>Border colour (all four sides) of an outlined field in the error state.</summary>
    [CssVar(InputField.Outlined.ErrorBorderColor)] public string OutlinedVariantErrorBorderColor { get; init; } = Var(Css.Tokens.Color.Error);
    /// <summary>Bottom-border colour of an outlined field in the error state.</summary>
    [CssVar(InputField.Outlined.ErrorBorderBottomColor)] public string OutlinedVariantErrorBorderBottomColor { get; init; } = Var(Css.Tokens.Color.Error);
    /// <summary>Focus indicator (<c>box-shadow</c>) of a focused outlined field in the error state.</summary>
    [CssVar(InputField.Outlined.ErrorFocusRing)] public required string OutlinedVariantErrorFocusRing { get; init; }
    /// <summary>
    /// Border colour on all four sides of a disabled outlined field. The outlined frame keeps its own
    /// disabled colour: Material draws it at 12% on-surface, while the filled field's disabled
    /// indicator is 38% on-surface. Defaults to <see cref="DisabledIndicator"/> so a theme that does
    /// not distinguish the two keeps its current disabled paint.
    /// </summary>
    [CssVar(InputField.Outlined.DisabledBorderColor)] public string OutlinedVariantDisabledBorderColor { get; init; } = Var(Css.Tokens.InputField.DisabledIndicator);

    /// <summary>Tallest the option list under a select, combobox or tag field grows before it scrolls, as a
    /// CSS length. In a popup that has less room on screen the list shrinks below it. The code block's
    /// suggestion popup uses the same cap unless its own token overrides it.</summary>
    [CssVar(InputField.DropdownMaxHeight)] public required string DropdownMaxHeight { get; init; }

    /// <summary>Minimum inline size of a numeric stepper button.</summary>
    [CssVar(InputField.NumericStepMinWidth)] public string NumericStepMinWidth { get; init; } = $"calc({Var(Css.Tokens.Spacing.S12)} + {Var(Css.Tokens.Spacing.S2)})";
    /// <summary>Glyph size of a numeric stepper arrow.</summary>
    [CssVar(InputField.NumericStepFontSize)] public string NumericStepFontSize { get; init; } = $"calc({Var(Css.Tokens.Spacing.S3)} * 1.6)";
    /// <summary>Focus outline of a field inner button (toggle and clear).</summary>
    [CssVar(InputField.ControlFocusOutline)] public string ControlFocusOutline { get; init; } = $"{Var(Css.Tokens.Border.WidthEmphasis)} solid {Var(Css.Tokens.Color.Primary)}";
    /// <summary>Focus outline offset of a field toggle button.</summary>
    [CssVar(InputField.ToggleFocusOutlineOffset)] public string ToggleFocusOutlineOffset { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Focus outline offset of a field clear button.</summary>
    [CssVar(InputField.ClearFocusOutlineOffset)] public string ClearFocusOutlineOffset { get; init; } = Var(Css.Tokens.Border.Width);
    /// <summary>Inline inset of a floating label inside the field well.</summary>
    [CssVar(InputField.FloatingLabelInsetInline)] public string FloatingLabelInsetInline { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Block inset of a floated label inside the field well.</summary>
    [CssVar(InputField.FloatingLabelInsetBlock)] public string FloatingLabelInsetBlock { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Minimum inline size of the tag field's inline entry input.</summary>
    [CssVar(InputField.TagInputMinWidth)] public string TagInputMinWidth { get; init; } = $"calc({Var(Css.Tokens.Spacing.S32)} * 2)";
    /// <summary>Line height of a selected-value chip.</summary>
    [CssVar(InputField.ChipLineHeight)] public string ChipLineHeight { get; init; } = $"calc({Var(Css.Tokens.Typography.LabelMedium.Size)} * 1.4)";
    /// <summary>Hit box side of a chip remove button.</summary>
    [CssVar(InputField.ChipRemoveSize)] public string ChipRemoveSize { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Glyph size of a chip remove button.</summary>
    [CssVar(InputField.ChipRemoveGlyphSize)] public string ChipRemoveGlyphSize { get; init; } = $"calc({Var(Css.Tokens.Spacing.S4)} * 1.4)";
    /// <summary>Font weight of the multi-select select-all row.</summary>
    [CssVar(InputField.SelectAllFontWeight)] public required string SelectAllFontWeight { get; init; }
    /// <summary>Width of a duration picker segment input.</summary>
    [CssVar(InputField.TimespanInputWidth)] public required string TimespanInputWidth { get; init; }
}
