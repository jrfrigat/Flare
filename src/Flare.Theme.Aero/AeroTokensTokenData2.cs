using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.Aero;

// Component token values for AeroTokens.
internal static partial class AeroTokensTokenData
{
    internal static readonly SliderTokens Slider = MaterialDesign3Tokens.Design.Slider with
    {
        // One fixed geometry at every size: a 4px pill rail with a 16px round thumb.
        TrackHeightXs = "4px", TrackHeightSm = "4px", TrackHeightMd = "4px",
        TrackHeightLg = "4px", TrackHeightXl = "4px",
        TrackRadiusXs = "var(--flare-shape-full, 9999px)", TrackRadiusSm = "var(--flare-shape-full, 9999px)",
        TrackRadiusMd = "var(--flare-shape-full, 9999px)", TrackRadiusLg = "var(--flare-shape-full, 9999px)",
        TrackRadiusXl = "var(--flare-shape-full, 9999px)",
        HandleHeightXs = "16px", HandleHeightSm = "16px", HandleHeightMd = "16px",
        HandleHeightLg = "16px", HandleHeightXl = "16px",
        GapRadius = "0px",
        Gap = "0px",
        HandleWidth = "16px",
        HandlePressedWidth = "16px",
        HandleRadius = "var(--flare-shape-full, 9999px)",
        HandleBorderWidth = "1px",
        HandleFill = "var(--flare-color-surface)",
        InactiveColor = "var(--flare-color-outline-variant)",
        StateLayerSize = "24px",
        StateHoverOpacity = "0.06",
        StatePressedOpacity = "0.08",
        StopColor = "var(--flare-color-outline)",
        StopSize = "2px",
    };

    // Soft Aero drop shadows; color comes from the active ColorScheme shadow vars.
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 1px 2px var(--flare-shadow-umbra), 0 1px 1px var(--flare-shadow-penumbra)",
        Level2 = "0 2px 5px var(--flare-shadow-umbra), 0 1px 2px var(--flare-shadow-penumbra)",
        Level3 = "0 5px 12px var(--flare-shadow-umbra), 0 2px 4px var(--flare-shadow-penumbra)",
        Level4 = "0 10px 22px var(--flare-shadow-umbra), 0 3px 6px var(--flare-shadow-penumbra)",
        Level5 = "0 18px 38px var(--flare-shadow-umbra), 0 4px 8px var(--flare-shadow-penumbra)",
    };

    internal static readonly SpacingTokens Spacing = MaterialDesign3Tokens.Design.Spacing;

    // Input - sunken white field with a 1px border; blue focus is finished in scoped CSS.
    internal static readonly InputTokens Input = MaterialDesign3Tokens.Design.Input with
    {
        // Stated here rather than taken from the Material record, whose focus indicator follows its own spec.
        FocusRing = "inset 0 -3px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusBorderBottomColor = "var(--flare-input-border-bottom-color)",
        ErrorHoverIndicator = "color-mix(in srgb, var(--flare-color-on-surface) 8%, var(--flare-color-error))",
        FilledBg = "var(--flare-color-surface)",
        OutlinedRadius = "var(--flare-shape-extra-small)",
        BorderColor = "var(--flare-color-outline)",
        BorderBottomColor = "var(--flare-color-outline)",
        // Focus and error keep the look this theme has always had: the border stays as it rests, and an error
        // outlines the whole well with a 1px error ring on focus. The Material record states its own spec.
        FocusBorderColor = "var(--flare-color-outline)",
        ErrorBorderColor = "var(--flare-color-error)",
        ErrorFocusRing = "inset 0 0 0 1px var(--flare-color-error)",
        // Explicit variants keep the fields this theme drew before they became theme tokens.
        FilledVariantFocusBorderBottomColor = "var(--flare-color-on-surface-variant)",
        FilledVariantErrorBorderColor = "var(--flare-color-error)",
        FilledVariantErrorFocusRing = "inset 0 0 0 1px var(--flare-color-error)",
        OutlinedVariantFocusRing = "inset 0 0 0 1px var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderColor = "var(--flare-color-outline)",
        OutlinedVariantFocusBorderBottomColor = "var(--flare-color-outline)",
        OutlinedVariantErrorFocusRing = "inset 0 0 0 1px var(--flare-color-error)",
        DropdownMaxHeight = "16rem",
        // The field family follows Aero's button ramp step for step (22/24/28/36/44), so a button and a
        // field at the same Size match instead of inheriting the Material field ladder.
        PaddingXs = "0.125rem 0.5rem",
        PaddingSm = "0.0625rem 0.625rem",
        PaddingMd = "0.0625rem 1rem",
        PaddingLg = "0.3125rem 1.125rem",
        PaddingXl = "0.4375rem 1.25rem",
        HeightXs = "1.375rem",  // 22px
        HeightSm = "1.5rem",    // 24px
        HeightMd = "1.75rem",   // 28px
        HeightLg = "2.25rem",   // 36px
        HeightXl = "2.75rem",   // 44px
    };

    // Progress - thin classic bar; flat (no MD3 Expressive wavy/round-cap indicator).
    internal static readonly ProgressTokens Progress = MaterialDesign3Tokens.Design.Progress with
    {
        // The large ring keeps the 4px stroke of the smaller ones; the Material record thickens it.
        CircularWidthLg = "4px",
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        TrackRadius = "var(--flare-shape-extra-small)",
        // Aero's glossy capsule bar is chunky by design, so the whole ramp sits above MD3's.
        // Md is the thickness Aero has always drawn.
        LinearHeightXs = "0.375rem",
        LinearHeightSm = "0.5rem",
        LinearHeightMd = "0.75rem",
        LinearHeightLg = "1rem",
        LinearHeightXl = "1.25rem",
        Gap = "0px",
        StopSize = "0px",
        CircularCap = "butt",
        CircularGap = "0",
    };

    // Pagination squares are controls, so they take the same compact ramp as buttons and fields.
    internal static readonly PaginationTokens Pagination = MaterialDesign3Tokens.Design.Pagination with
    {
        SizeXs = "1.375rem",    // 22px
        SizeSm = "1.5rem",      // 24px
        SizeMd = "1.75rem",     // 28px
        SizeLg = "2.25rem",     // 36px
        SizeXl = "2.75rem",     // 44px
    };

    // Nav - left accent bar (Office side-nav), no pill.
    internal static readonly NavTokens Nav = new()
    {
        ActiveWeight = "600",
        BadgeWeight = "600",
        RailLabelLineHeight = "1.15",
        IndicatorRadius = "0",
        ActiveIndicator = "none",
        // The selected item is marked with a left accent bar and no pill (ActiveIndicator is none), so
        // the label is read against the panel surface.
        ActiveColor = "var(--flare-color-on-surface)",
        ActiveLeftBar = "3px solid var(--flare-color-primary)",
        IconSize = "1.25rem",
        ItemHeight = "2.5rem",
    };
}
