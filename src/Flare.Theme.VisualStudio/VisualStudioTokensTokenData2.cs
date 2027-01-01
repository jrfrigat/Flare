using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.VisualStudio;

// Component token values for VisualStudioTokens.
internal static partial class VisualStudioTokensTokenData
{
    internal static readonly SliderTokens Slider = FluentUI2Tokens.Design.Slider with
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
        FocusOutline = "none",
        FocusOutlineOffset = "0px",
        StopColor = "var(--flare-color-outline)",
        StopSize = "2px",
        // Disabled geometry keeps the shell's neutral ramp instead of the light Fluent fallbacks.
        DisabledActiveColor = "var(--flare-vs-chrome-text-disabled)",
        DisabledInactiveColor = "var(--flare-vs-chrome-divider)",
    };

    // Switch - the Fluent-derived record carries the MD3 grow-on-check thumb (16 -> 24px) that only
    // the Fluent Extended dict corrects; VS supplies its own Extended, so that correction was lost and
    // the 24px "on" thumb overflowed the compact 40x20 (2.5rem x 1.25rem) Fluent rail. Set the authentic
    // Visual Studio 2026 / Fluent v9 toggle here: a 14px thumb, the same size checked and unchecked, that
    // fits the 20px rail (a subtle grow to 16px on press, still inside the rail).
    internal static readonly SwitchTokens Switch = FluentUI2Tokens.Design.Switch with
    {
        // md step only; xs/sm/lg/xl inherited from the Fluent ramp.
        ThumbOffSizeMd = "0.875rem",              // 14px
        ThumbOnSizeMd = "0.875rem",               // 14px - does not grow on check
        ThumbPressedOffSizeMd = "1rem",           // 16px press grow, still < 20px rail
        ThumbPressedOnSizeMd = "1rem",
        ThumbOffLeftMd = "0.1875rem",             // 3px from the leading edge
        ThumbOnLeftMd = "calc(100% - 1.0625rem)", // 14px thumb + 3px trailing margin
        DisabledTrackBg = "var(--flare-color-surface-container)",
        DisabledTrackBorder = "var(--flare-vs-chrome-divider)",
        DisabledHandleBg = "var(--flare-vs-chrome-text-disabled)",
    };

    internal static readonly SpacingTokens Spacing = FluentUI2Tokens.Design.Spacing;

    // Card - flat VS panel with a 1px border, no shadow (all variants share the flat look).
    internal static readonly CardTokens Card = FluentUI2Tokens.Design.Card with
    {
        ElevatedBg = "var(--flare-color-surface)",
        FilledBg = "var(--flare-color-surface)",
        OutlinedBorder = "1px solid var(--flare-color-outline-variant)",
        TonalBg = "var(--flare-color-surface-container-high)",
        Radius = "var(--flare-shape-small)",
        Elevation = "none",
        FilledElevation = "none",
        TonalElevation = "none",
        // Flat panels stay flat on hover; the Fluent card lifts its shadowed variants.
        FilledElevationHover = "none",
        TonalElevationHover = "none",
        PaddingTop = "8px",
        PaddingRight = "8px",
        PaddingBottom = "8px",
        PaddingLeft = "8px",
        // Keep the neutral baseline for the two members the Fluent card overrides.
        ElevationHover = "var(--flare-elevation-2)",
        TonalColor = "var(--flare-color-on-secondary-container)",
        // The Fluent card now owns its radii, container steps and stroke states through tokens and
        // private variables this theme does not declare. Pin the members the flat VS panel inherits
        // so its look does not move; the VS task confirms or replaces them.
        RadiusSm = "var(--flare-shape-small)",
        RadiusLg = "var(--flare-shape-large)",
        OutlinedBg = "var(--flare-color-surface)",
        PressedElevation = "none",
        FilledPressedElevation = "none",
        TonalPressedElevation = "none",
        OutlinedBorderHover = "var(--flare-card-outlined-border)",
        OutlinedBorderPressed = "var(--flare-card-outlined-border)",
        TransitionDuration = "var(--flare-motion-duration-state-change)",
        ContentPadding = "16px",
        HeaderPadding = "16px 16px 0 16px",
        FooterPadding = "8px 16px 16px 16px",
        ActionsPadding = "8px 16px 16px 16px",
        ActionsGap = "8px",
    };

    // The Fluent divider line reads the Fluent stroke2 variable, which this theme's extended map does
    // not declare; keep the shared divider border and the Fluent 12px inset.
    internal static readonly DividerTokens Divider = FluentUI2Tokens.Design.Divider with
    {
        Line = "var(--flare-border-divider)",
        Color = "var(--flare-color-outline-variant)",
    };

    // Input - the measured VS 2026 search/input well: a 23px box with an 8px text inset, a #353535
    // fill, a 1px #454545 stroke and 4px corners. Focus is a single 1px accent outline, no glow.
    internal static readonly InputTokens Input = FluentUI2Tokens.Design.Input with
    {
        FilledBg = "var(--flare-vs-chrome-field)",
        // A disabled field drops to the shell's neutral container and its divider stroke, so the light
        // Fluent disabled fallbacks never paint a white well in the dark shell.
        DisabledBg = "var(--flare-color-surface-container)",
        DisabledIndicator = "var(--flare-vs-chrome-divider)",
        // Hovering a VS field firms the neutral stroke; the Fluent hover wash is not part of this shell.
        // The resting outline is the shell's own stroke, so the hover lifts it toward on-surface.
        HoverBorderBottomColor = "color-mix(in srgb, var(--flare-vs-chrome-outline) 70%, var(--flare-color-on-surface))",
        OutlinedRadius = "var(--flare-shape-small)",
        BorderColor = "var(--flare-color-outline)",
        BorderBottomColor = "var(--flare-color-outline)",
        // VS/Windows focuses with a rectangle around the control - a real 1px outline, not a shadow.
        FocusRing = "none",
        FocusOutline = "1px solid var(--fc-main, var(--flare-color-primary))",
        FocusOutlineOffset = "0",
        // The resting stroke stays neutral on the default variant; the outline is the focus mark.
        FocusBorderColor = "var(--flare-color-outline)",
        FocusBorderBottomColor = "var(--flare-color-outline)",
        // The field family follows the VS button ramp step for step (24/24/28/36/44). This deliberately
        // drops the measured 20/22/23/26/30px ladder: the owner rule is one Xs-Xl height grid per theme,
        // and the README records the deviation from the measured shell. Block padding only places the
        // line inside that definite height.
        HeightXs = "1.5rem",    // 24px
        HeightSm = "1.5rem",    // 24px
        HeightMd = "1.75rem",   // 28px
        HeightLg = "2.25rem",   // 36px
        HeightXl = "2.75rem",   // 44px
        PaddingXs = "0.1875rem 0.5rem",
        PaddingSm = "0.125rem 0.625rem",
        PaddingMd = "0.1875rem 1rem",
        PaddingLg = "0.5rem 1.125rem",
        PaddingXl = "0.6875rem 1.25rem",
        IconSize = "1rem",
        // An explicit variant draws its focus with the ring, so it drops the ring and recolors the
        // 1px stroke instead: the same single accent line as the default variant.
        FilledVariantBg = "var(--flare-vs-chrome-field)",
        FilledVariantBorderColor = "var(--flare-color-outline)",
        FilledVariantBorderBottomColor = "var(--flare-color-outline)",
        FilledVariantRadius = "var(--flare-shape-small)",
        FilledVariantFocusRing = "none",
        FilledVariantFocusBorderColor = "var(--fc-main, var(--flare-color-primary))",
        FilledVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantBg = "var(--flare-vs-chrome-field)",
        OutlinedVariantBorderColor = "var(--flare-color-outline)",
        OutlinedVariantBorderBottomColor = "var(--flare-color-outline)",
        OutlinedVariantRadius = "var(--flare-shape-small)",
        OutlinedVariantFocusRing = "none",
        OutlinedVariantFocusBorderColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
    };

    // Progress - thin VS bar (derives Fluent's already-flat progress).
    internal static readonly ProgressTokens Progress = FluentUI2Tokens.Design.Progress with
    {
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        TrackRadius = "var(--flare-shape-extra-small)",
        // Md is the thickness Visual Studio has always drawn; the ramp runs both ways from it.
        LinearHeightXs = "0.25rem",
        LinearHeightSm = "0.3125rem",
        LinearHeightMd = "0.375rem",
        LinearHeightLg = "0.5rem",
        LinearHeightXl = "0.75rem",
        Gap = "0px",
        StopSize = "0px",
        CircularWidthXs = "3px",
        CircularWidthSm = "3px",
        CircularWidthMd = "4px",
        CircularWidthLg = "4px",
        CircularWidthXl = "5px",
    };

    // Nav - left accent bar (VS solution-explorer style), no pill.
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
        ActiveLeftBar = "2px solid var(--flare-color-primary)",
        LinkDisabledOpacity = "1",
        IconSize = "1.25rem",
        ItemHeight = "2.5rem",
    };

    // Pagination squares are controls, so they take the VS control grid - the same 24/24/28/36/44
    // ladder as buttons and fields - rather than whatever the Fluent record states.
    internal static readonly PaginationTokens Pagination = FluentUI2Tokens.Design.Pagination with
    {
        SizeXs = "1.5rem",      // 24px
        SizeSm = "1.5rem",      // 24px
        SizeMd = "1.75rem",     // 28px
        SizeLg = "2.25rem",     // 36px
        SizeXl = "2.75rem",     // 44px
    };

    // Tree - VS Solution Explorer: the measured 16px glyph inside a 24px expander target. Only the
    // glyph shrinks; the toggle keeps its size so the pointer target does not fall below 24px.
    internal static readonly TreeTokens Tree = new()
    {
        ToggleSize = "1.5rem",
        IconSize = "1rem",
    };
}
