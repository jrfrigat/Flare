namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for input field.</summary>
public static class InputField
{
    // Font, text/caret color, error border/color and label/helper styling are gone - the field frame and the
    // shared typescale/color scales own them. Only the control-well geometry and per-variant/-state borders
    // remain (plus the CSS-computed keyboard focus ring).
    /// <summary>CSS custom-property name for the filled-variant background.</summary>
    public const string FilledBg = "--flare-input-bg";
    /// <summary>CSS custom-property name for the control-well border COLOUR (all four sides). The border
    /// width is reserved structurally in the CSS on every variant, so the theme sets only the colour;
    /// <c>transparent</c> makes a side invisible (the filled variant's top/left/right).</summary>
    public const string BorderColor = "--flare-input-border-color";
    /// <summary>CSS custom-property name for the control-well radius (rounded-top for filled).</summary>
    public const string OutlinedRadius = "--flare-input-radius";
    /// <summary>CSS custom-property name for the resting bottom-border COLOUR (the filled variant's active
    /// indicator).</summary>
    public const string BorderBottomColor = "--flare-input-border-bottom-color";
    /// <summary>CSS custom-property name for the hover bottom-border COLOUR.</summary>
    public const string HoverBorderBottomColor = "--flare-input-hover-border-bottom-color";
    /// <summary>CSS custom-property name for the bottom-border COLOUR while the field has focus.</summary>
    public const string FocusBorderBottomColor = "--flare-input-focus-border-bottom-color";
    /// <summary>CSS custom-property name for the filled-variant hover state-layer.</summary>
    public const string HoverStateLayer = "--flare-input-hover-state-layer";
    // Inset around the control's content. The Height ramp below sets the field height, so these five only
    /// <summary>CSS custom-property name for the control padding at the extra-small size.</summary>
    public const string PaddingXs = "--flare-input-padding-xs";
    /// <summary>CSS custom-property name for the control padding at the small size.</summary>
    public const string PaddingSm = "--flare-input-padding-sm";
    /// <summary>CSS custom-property name for the control padding at the default (medium) size.</summary>
    public const string PaddingMd = "--flare-input-padding-md";
    /// <summary>CSS custom-property name for the control padding at the large size.</summary>
    public const string PaddingLg = "--flare-input-padding-lg";
    /// <summary>CSS custom-property name for the control padding at the extra-large size.</summary>
    public const string PaddingXl = "--flare-input-padding-xl";
    // The well's own height, and the reason the family lines up: a control's height is this token and
    // not whatever the well happens to hold. Block padding centres the content inside it instead of
    // defining it, so a trailing chevron, a clear button, a picker toggle or a larger type step cannot
    // move one control out of line with the text field beside it. Single-line wells take it as an exact
    // height; the wells that legitimately grow (TextArea, TagField) take it as a floor.
    /// <summary>CSS custom-property name for the field-well height at the extra-small size.</summary>
    public const string HeightXs = "--flare-input-height-xs";
    /// <summary>CSS custom-property name for the field-well height at the small size.</summary>
    public const string HeightSm = "--flare-input-height-sm";
    /// <summary>CSS custom-property name for the field-well height at the default (medium) size.</summary>
    public const string HeightMd = "--flare-input-height-md";
    /// <summary>CSS custom-property name for the field-well height at the large size.</summary>
    public const string HeightLg = "--flare-input-height-lg";
    /// <summary>CSS custom-property name for the field-well height at the extra-large size.</summary>
    public const string HeightXl = "--flare-input-height-xl";
    /// <summary>CSS custom-property name for the leading/trailing icon size.</summary>
    public const string IconSize = "--flare-input-icon-size";
    /// <summary>CSS custom-property name for the placeholder color.</summary>
    public const string PlaceholderColor = "--flare-input-placeholder-color";
    /// <summary>CSS custom-property name for the disabled background.</summary>
    public const string DisabledBg = "--flare-input-disabled-bg";
    /// <summary>CSS custom-property name for the disabled border/indicator color.</summary>
    public const string DisabledIndicator = "--flare-input-disabled-indicator";
    /// <summary>CSS custom-property name for the errored-field hover bottom-border color.</summary>
    public const string ErrorHoverIndicator = "--flare-input-error-hover-indicator";
    /// <summary>CSS custom-property name for the focus indicator box-shadow (a ring or an inset bar).</summary>
    public const string FocusRing = "--flare-input-focus-ring";
    /// <summary>CSS custom-property name for the focus indicator outline (a real CSS <c>outline</c>).</summary>
    public const string FocusOutline = "--flare-input-focus-outline";
    /// <summary>CSS custom-property name for the focus outline offset.</summary>
    public const string FocusOutlineOffset = "--flare-input-focus-outline-offset";
    /// <summary>CSS custom-property name for the disabled-field content opacity token.</summary>
    public const string DisabledOpacity = "--flare-input-disabled-opacity";
    /// <summary>CSS custom-property name for the border COLOUR (all four sides) while the field has focus.</summary>
    public const string FocusBorderColor = "--flare-input-focus-border-color";
    /// <summary>CSS custom-property name for the border COLOUR (all four sides) of an errored field.</summary>
    public const string ErrorBorderColor = "--flare-input-error-border-color";
    /// <summary>CSS custom-property name for the bottom-border COLOUR of an errored field.</summary>
    public const string ErrorBorderBottomColor = "--flare-input-error-border-bottom-color";
    /// <summary>CSS custom-property name for the focus indicator box-shadow of an errored field.</summary>
    public const string ErrorFocusRing = "--flare-input-error-focus-ring";

    /// <summary>CSS custom-property name for the tallest the field family's dropdown list grows before it
    /// scrolls. The code block's suggestion cap defaults to the same value.</summary>
    public const string DropdownMaxHeight = "--flare-input-dropdown-max-height";
    /// <summary>CSS custom-property name for the minimum width of a numeric stepper button.</summary>
    public const string NumericStepMinWidth = "--flare-input-numeric-step-min-width";
    /// <summary>CSS custom-property name for the numeric stepper arrow glyph size.</summary>
    public const string NumericStepFontSize = "--flare-input-numeric-step-font-size";
    /// <summary>CSS custom-property name for the focus outline of a field inner button.</summary>
    public const string ControlFocusOutline = "--flare-input-control-focus-outline";
    /// <summary>CSS custom-property name for the focus outline offset of a field toggle button.</summary>
    public const string ToggleFocusOutlineOffset = "--flare-input-toggle-focus-outline-offset";
    /// <summary>CSS custom-property name for the focus outline offset of a field clear button.</summary>
    public const string ClearFocusOutlineOffset = "--flare-input-clear-focus-outline-offset";
    /// <summary>CSS custom-property name for the inline inset of a floating field label.</summary>
    public const string FloatingLabelInsetInline = "--flare-input-floating-label-inset-inline";
    /// <summary>CSS custom-property name for the block inset of a floated field label.</summary>
    public const string FloatingLabelInsetBlock = "--flare-input-floating-label-inset-block";
    /// <summary>CSS custom-property name for the minimum width of the tag field's inline entry input.</summary>
    public const string TagInputMinWidth = "--flare-input-tag-min-width";
    /// <summary>CSS custom-property name for the line height of a selected-value chip.</summary>
    public const string ChipLineHeight = "--flare-input-chip-line-height";
    /// <summary>CSS custom-property name for the hit box of a chip remove button.</summary>
    public const string ChipRemoveSize = "--flare-input-chip-remove-size";
    /// <summary>CSS custom-property name for the glyph size of a chip remove button.</summary>
    public const string ChipRemoveGlyphSize = "--flare-input-chip-remove-glyph-size";
    /// <summary>CSS custom-property name for the font weight of the multi-select select-all row.</summary>
    public const string SelectAllFontWeight = "--flare-input-select-all-weight";
    /// <summary>CSS custom-property name for the width of a duration picker segment input.</summary>
    public const string TimespanInputWidth = "--flare-input-timespan-input-width";

    /// <summary>CSS variable names of the explicit filled variant (<c>Variant="Filled"</c>). The variant
    /// class points the field's own variables at these.</summary>
    public static class Filled
    {
        /// <summary>Well background.</summary>
        public const string Bg = "--flare-input-filled-bg";
        /// <summary>Border colour on all four sides.</summary>
        public const string BorderColor = "--flare-input-filled-border-color";
        /// <summary>Bottom-border colour (the active indicator).</summary>
        public const string BorderBottomColor = "--flare-input-filled-border-bottom-color";
        /// <summary>Well corner radius.</summary>
        public const string Radius = "--flare-input-filled-radius";
        /// <summary>Focus indicator box-shadow.</summary>
        public const string FocusRing = "--flare-input-filled-focus-ring";
        /// <summary>Border colour while focused.</summary>
        public const string FocusBorderColor = "--flare-input-filled-focus-border-color";
        /// <summary>Bottom-border colour while focused.</summary>
        public const string FocusBorderBottomColor = "--flare-input-filled-focus-border-bottom-color";
        /// <summary>Border colour of an errored field.</summary>
        public const string ErrorBorderColor = "--flare-input-filled-error-border-color";
        /// <summary>Bottom-border colour of an errored field.</summary>
        public const string ErrorBorderBottomColor = "--flare-input-filled-error-border-bottom-color";
        /// <summary>Focus indicator box-shadow of an errored field.</summary>
        public const string ErrorFocusRing = "--flare-input-filled-error-focus-ring";
    }

    /// <summary>CSS variable names of the explicit outlined variant (<c>Variant="Outlined"</c>). The variant
    /// class points the field's own variables at these.</summary>
    public static class Outlined
    {
        /// <summary>Well background.</summary>
        public const string Bg = "--flare-input-outlined-bg";
        /// <summary>Border colour on all four sides.</summary>
        public const string BorderColor = "--flare-input-outlined-border-color";
        /// <summary>Bottom-border colour.</summary>
        public const string BorderBottomColor = "--flare-input-outlined-border-bottom-color";
        /// <summary>Well corner radius.</summary>
        public const string Radius = "--flare-input-outlined-radius";
        /// <summary>Focus indicator box-shadow.</summary>
        public const string FocusRing = "--flare-input-outlined-focus-ring";
        /// <summary>Border colour while focused.</summary>
        public const string FocusBorderColor = "--flare-input-outlined-focus-border-color";
        /// <summary>Bottom-border colour while focused.</summary>
        public const string FocusBorderBottomColor = "--flare-input-outlined-focus-border-bottom-color";
        /// <summary>Border colour of an errored field.</summary>
        public const string ErrorBorderColor = "--flare-input-outlined-error-border-color";
        /// <summary>Bottom-border colour of an errored field.</summary>
        public const string ErrorBorderBottomColor = "--flare-input-outlined-error-border-bottom-color";
        /// <summary>Focus indicator box-shadow of an errored field.</summary>
        public const string ErrorFocusRing = "--flare-input-outlined-error-focus-ring";
        /// <summary>Border colour on all four sides of a disabled outlined field.</summary>
        public const string DisabledBorderColor = "--flare-input-outlined-disabled-border-color";
    }
}

/// <summary>CSS variable tokens for the dialog panel.</summary>
public static class DialogPanel
{
    // Dialog scrim, title/content font+color, motion and the per-size widths reuse the shared
    // color/spacing/typescale tokens (or hardcoded size classes) directly in dialog.css. The panel surface,
    // text, shadow, section paddings, gaps, close inset and actions area are the dialog's own, next to
    // its geometry knobs.
    /// <summary>CSS custom-property name for the dialog corner radius.</summary>
    public const string Radius = "--flare-dialog-radius";
    /// <summary>CSS custom-property name for the dialog header/close icon size.</summary>
    public const string IconSize = "--flare-dialog-icon-size";
    /// <summary>CSS custom-property name for the dialog panel background.</summary>
    public const string Bg = "--flare-dialog-bg";
    /// <summary>CSS custom-property name for the dialog panel text color.</summary>
    public const string Color = "--flare-dialog-color";
    /// <summary>CSS custom-property name for the dialog panel shadow.</summary>
    public const string Shadow = "--flare-dialog-shadow";
    /// <summary>CSS custom-property name for the dialog header padding.</summary>
    public const string HeaderPadding = "--flare-dialog-header-padding";
    /// <summary>CSS custom-property name for the dialog content padding.</summary>
    public const string ContentPadding = "--flare-dialog-content-padding";
    /// <summary>CSS custom-property name for the extra space below dialog content when actions are shown.</summary>
    public const string ContentActionsGap = "--flare-dialog-content-actions-gap";
    /// <summary>CSS custom-property name for the dialog icon padding.</summary>
    public const string IconPadding = "--flare-dialog-icon-padding";
    /// <summary>CSS custom-property name for the dialog divider margin.</summary>
    public const string DividerMargin = "--flare-dialog-divider-margin";
    /// <summary>CSS custom-property name for the gap inside the dialog header.</summary>
    public const string HeaderGap = "--flare-dialog-header-gap";
    /// <summary>CSS custom-property name for the close button's inset from the panel corner.</summary>
    public const string CloseInset = "--flare-dialog-close-inset";
    /// <summary>CSS custom-property name for the block padding of the dialog actions area.</summary>
    public const string ActionsPaddingBlock = "--flare-dialog-actions-padding-block";
    /// <summary>CSS custom-property name for the inline padding of the dialog actions area.</summary>
    public const string ActionsPaddingInline = "--flare-dialog-actions-padding-inline";
    /// <summary>CSS custom-property name for the gap between dialog actions.</summary>
    public const string ActionsGap = "--flare-dialog-actions-gap";
    /// <summary>CSS custom-property name for the dialog actions background.</summary>
    public const string ActionsBg = "--flare-dialog-actions-bg";
    /// <summary>CSS custom-property name for the rule above the dialog actions, as a border shorthand.</summary>
    public const string ActionsBorder = "--flare-dialog-actions-border";
    /// <summary>CSS custom-property name for the dialog's minimum width.</summary>
    public const string MinWidth = "--flare-dialog-min-width";
    /// <summary>CSS custom-property name for the dialog's minimum height.</summary>
    public const string MinHeight = "--flare-dialog-min-height";
    /// <summary>CSS custom-property name for the Xs size preset's maximum width.</summary>
    public const string MaxWidthXs = "--flare-dialog-max-width-xs";
    /// <summary>CSS custom-property name for the Sm size preset's maximum width.</summary>
    public const string MaxWidthSm = "--flare-dialog-max-width-sm";
    /// <summary>CSS custom-property name for the Md size preset's maximum width.</summary>
    public const string MaxWidthMd = "--flare-dialog-max-width-md";
    /// <summary>CSS custom-property name for the Lg size preset's maximum width.</summary>
    public const string MaxWidthLg = "--flare-dialog-max-width-lg";
    /// <summary>CSS custom-property name for the Xl size preset's maximum width.</summary>
    public const string MaxWidthXl = "--flare-dialog-max-width-xl";
    /// <summary>CSS custom-property name for the built-in close button's size.</summary>
    public const string CloseSize = "--flare-dialog-close-size";
    /// <summary>CSS custom-property name for the close button's focus ring width.</summary>
    public const string FocusRingWidth = "--flare-dialog-focus-ring-width";
    /// <summary>CSS custom-property name for the close button's focus ring color.</summary>
    public const string FocusRingColor = "--flare-dialog-focus-ring-color";
    /// <summary>CSS custom-property name for the close button's focus ring offset.</summary>
    public const string FocusRingOffset = "--flare-dialog-focus-ring-offset";
    /// <summary>CSS custom-property name for the dialog title's font family.</summary>
    public const string TitleFont = "--flare-dialog-title-font";
    /// <summary>CSS custom-property name for the dialog title's font size.</summary>
    public const string TitleSize = "--flare-dialog-title-size";
    /// <summary>CSS custom-property name for the dialog title's font weight.</summary>
    public const string TitleWeight = "--flare-dialog-title-weight";
    /// <summary>CSS custom-property name for the dialog title's line height.</summary>
    public const string TitleLineHeight = "--flare-dialog-title-line-height";
    /// <summary>CSS custom-property name for the dialog title's letter spacing.</summary>
    public const string TitleSpacing = "--flare-dialog-title-spacing";
}

/// <summary>CSS variable tokens for the navigation drawer.</summary>
public static class DrawerPanel
{
    // Drawer surface/elevation/radius/scrim/motion/padding/title reuse the shared color/elevation/shape/
    // motion/spacing/typescale tokens directly (read in drawer.css). The responsive breakpoint widths were
    // never wired to CSS/JS. Only the two drawer-specific widths remain.
    /// <summary>CSS custom-property name for the open drawer width.</summary>
    public const string Width = "--flare-drawer-width";
    /// <summary>CSS custom-property name for the mini (rail) drawer width.</summary>
    public const string MiniWidth = "--flare-drawer-mini-width";
    /// <summary>CSS custom-property name for the edge an always-visible drawer (permanent or mini) draws
    /// against the content, as a <c>border</c> shorthand.</summary>
    public const string Border = "--flare-drawer-border";
    /// <summary>CSS custom-property name for the divider between a side panel's fixed regions and its
    /// scrolling body, as a <c>border</c> shorthand. Shared with the nav menu's header and footer: the
    /// line under a panel header is one decision wherever the panel comes from.</summary>
    public const string SectionBorder = "--flare-drawer-section-border";
}

/// <summary>CSS variable tokens for the snackbar.</summary>
public static class SnackbarPanel
{
    // Snackbar fonts, gaps and motion reuse the shared typescale/spacing/motion
    // tokens directly in snackbar.css. The default and severity surfaces, text, action color, shadow and geometry are
    // the snackbar's own.
    /// <summary>CSS custom-property name for the snackbar corner radius.</summary>
    public const string Radius = "--flare-snackbar-radius";
    /// <summary>CSS custom-property name for the single-line minimum height.</summary>
    public const string MinHeight = "--flare-snackbar-min-height";
    /// <summary>CSS custom-property name for the vertical (block) padding.</summary>
    public const string PaddingBlock = "--flare-snackbar-padding-block";
    /// <summary>CSS custom-property name for the provider inset from the viewport edge.</summary>
    public const string ProviderInset = "--flare-snackbar-provider-inset";
    /// <summary>CSS custom-property name for extra clearance between the stack and an app-chrome bar.</summary>
    public const string ProviderOffset = "--flare-snackbar-provider-offset";
    /// <summary>CSS custom-property name for the dismiss-button opacity.</summary>
    public const string CloseOpacity = "--flare-snackbar-close-opacity";
    /// <summary>CSS custom-property name for the snackbar minimum width token.</summary>
    public const string MinWidth = "--flare-snackbar-min-width";
    /// <summary>CSS custom-property name for the snackbar maximum width token.</summary>
    public const string MaxWidth = "--flare-snackbar-max-width";
    /// <summary>CSS custom-property name for the horizontal (inline) padding.</summary>
    public const string PaddingInline = "--flare-snackbar-padding-inline";
    /// <summary>CSS custom-property name for the default snackbar background.</summary>
    public const string Bg = "--flare-snackbar-bg";
    /// <summary>CSS custom-property name for the default snackbar text color.</summary>
    public const string Color = "--flare-snackbar-color";
    /// <summary>CSS custom-property name for the default snackbar action label color.</summary>
    public const string ActionColor = "--flare-snackbar-action-color";
    /// <summary>CSS custom-property name for the snackbar shadow.</summary>
    public const string Shadow = "--flare-snackbar-shadow";
    /// <summary>CSS custom-property name for the error snackbar background.</summary>
    public const string ErrorBg = "--flare-snackbar-error-bg";
    /// <summary>CSS custom-property name for the error snackbar text colour.</summary>
    public const string ErrorColor = "--flare-snackbar-error-color";
    /// <summary>CSS custom-property name for the success snackbar background.</summary>
    public const string SuccessBg = "--flare-snackbar-success-bg";
    /// <summary>CSS custom-property name for the success snackbar text colour.</summary>
    public const string SuccessColor = "--flare-snackbar-success-color";
    /// <summary>CSS custom-property name for the warning snackbar background.</summary>
    public const string WarningBg = "--flare-snackbar-warning-bg";
    /// <summary>CSS custom-property name for the warning snackbar text colour.</summary>
    public const string WarningColor = "--flare-snackbar-warning-color";
    /// <summary>CSS custom-property name for the info snackbar background.</summary>
    public const string InfoBg = "--flare-snackbar-info-bg";
    /// <summary>CSS custom-property name for the info snackbar text colour.</summary>
    public const string InfoColor = "--flare-snackbar-info-color";
}
