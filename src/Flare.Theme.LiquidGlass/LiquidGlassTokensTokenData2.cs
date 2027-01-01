using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.LiquidGlass;

// Component token values for LiquidGlassTokens.
internal static partial class LiquidGlassTokensTokenData
{
    internal static readonly SliderTokens Slider = MaterialDesign3Tokens.Design.Slider with
    {
        // One fixed geometry at every size: a 4px pill rail with a 28px round thumb.
        TrackHeightXs = "4px", TrackHeightSm = "4px", TrackHeightMd = "4px",
        TrackHeightLg = "4px", TrackHeightXl = "4px",
        TrackRadiusXs = "var(--flare-shape-full, 9999px)", TrackRadiusSm = "var(--flare-shape-full, 9999px)",
        TrackRadiusMd = "var(--flare-shape-full, 9999px)", TrackRadiusLg = "var(--flare-shape-full, 9999px)",
        TrackRadiusXl = "var(--flare-shape-full, 9999px)",
        HandleHeightXs = "28px", HandleHeightSm = "28px", HandleHeightMd = "28px",
        HandleHeightLg = "28px", HandleHeightXl = "28px",
        GapRadius = "0px",
        Gap = "0px",
        HandleWidth = "28px",
        HandlePressedWidth = "28px",
        HandleRadius = "var(--flare-shape-full, 9999px)",
        HandleBorderWidth = "0px",
        HandleFill = "#FFFFFF",
        InactiveColor = "var(--flare-color-outline-variant)",
        StateLayerSize = "36px",
        StateHoverOpacity = "0.05",
        StatePressedOpacity = "0.07",
        StopColor = "var(--flare-color-outline)",
        StopSize = "2px",
    };

    // Soft, diffuse iOS shadows; color comes from the active ColorScheme shadow vars.
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 2px 8px var(--flare-shadow-umbra), 0 1px 2px var(--flare-shadow-penumbra)",
        Level2 = "0 6px 18px var(--flare-shadow-umbra), 0 2px 4px var(--flare-shadow-penumbra)",
        Level3 = "0 12px 32px var(--flare-shadow-umbra), 0 4px 8px var(--flare-shadow-penumbra)",
        Level4 = "0 20px 48px var(--flare-shadow-umbra), 0 6px 12px var(--flare-shadow-penumbra)",
        Level5 = "0 32px 72px var(--flare-shadow-umbra), 0 8px 16px var(--flare-shadow-penumbra)",
    };

    internal static readonly SpacingTokens Spacing = MaterialDesign3Tokens.Design.Spacing;

    // Input = iOS translucent field: borderless, rounded; blue glow on focus (scoped CSS). The
    // translucent fill itself is mode-specific and stays in Extended (--flare-input-bg).
    internal static readonly InputTokens Input = MaterialDesign3Tokens.Design.Input with
    {
        // Stated here rather than taken from the Material record, whose focus indicator follows its own spec.
        FocusRing = "inset 0 -3px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusBorderBottomColor = "var(--flare-input-border-bottom-color)",
        // The glass look answers with its sheen, not a hover wash; the state-layer tokens are transparent
        // theme-wide and the field follows them.
        HoverStateLayer = "none",
        ErrorHoverIndicator = "color-mix(in srgb, var(--flare-color-on-surface) 8%, var(--flare-color-error))",
        OutlinedRadius = "var(--flare-shape-medium)",
        BorderColor = "transparent",
        BorderBottomColor = "transparent",
        // Focus and error keep the look this theme has always had: the border stays as it rests, and an error
        // outlines the whole well with a 1px error ring on focus. The Material record states its own spec.
        FocusBorderColor = "transparent",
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
        // The field family follows the Liquid Glass button ramp step for step (28/36/44/52/60), so a
        // button and a field at the same Size match instead of inheriting the Material field ladder.
        PaddingXs = "0.3125rem 0.5rem",
        PaddingSm = "0.4375rem 0.625rem",
        PaddingMd = "0.5625rem 1rem",
        PaddingLg = "0.8125rem 1.125rem",
        PaddingXl = "0.9375rem 1.25rem",
        HeightXs = "1.75rem",  // 28px
        HeightSm = "2.25rem",  // 36px
        HeightMd = "2.75rem",  // 44px
        HeightLg = "3.25rem",  // 52px
        HeightXl = "3.75rem",  // 60px
    };

    // Progress - rounded thin bar; flat (no MD3 Expressive wavy/round-cap indicator).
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
        // Md is the thickness Liquid Glass has always drawn; the ramp runs both ways from it.
        LinearHeightXs = "0.25rem",
        LinearHeightSm = "0.3125rem",
        LinearHeightMd = "0.375rem",
        LinearHeightLg = "0.5rem",
        LinearHeightXl = "0.75rem",
        Gap = "0px",
        StopSize = "0px",
        CircularCap = "butt",
        CircularGap = "0",
    };

    // Nav - pill indicator (iOS tab/segmented look).
    internal static readonly NavTokens Nav = MaterialDesign3Tokens.Design.Nav with
    {
        BadgeWeight = "600",
        ItemRadius = "var(--flare-shape-medium)",
    };

    // Pagination squares are controls, so they take the theme's full ramp (Md is the 44px iOS tap target).
    internal static readonly PaginationTokens Pagination = MaterialDesign3Tokens.Design.Pagination with
    {
        SizeXs = "1.75rem",     // 28px
        SizeSm = "2.25rem",     // 36px
        SizeMd = "2.75rem",     // 44px
        SizeLg = "3.25rem",     // 52px
        SizeXl = "3.75rem",     // 60px
    };
}
