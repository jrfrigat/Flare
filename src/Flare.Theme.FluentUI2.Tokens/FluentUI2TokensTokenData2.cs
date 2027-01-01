using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

// Component token values for FluentUI2Tokens.
internal static partial class FluentUI2TokensTokenData
{
    // FAB: flatter Fluent rounding (4-8dp).
    internal static readonly FabTokens Fab = new()
    {
        // Fluent circular button icon: 20px small and medium, 24px large.
        IconSizeSm = "1.25rem",
        IconSizeMd = "1.25rem",
        IconSizeLg = "1.5rem",
        RadiusSm = "var(--flare-shape-small)",
        RadiusMd = "var(--flare-shape-medium)",
        RadiusLg = "var(--flare-shape-large)",
        PaddingLg = "1.75rem",
    };

    // Menu: neutral baseline geometry, but the panel appears via fade/slide without scale (Fluent motion).
    // All members are now set explicitly, since the core record carries no default values.
    /// <summary>List container and row tokens.</summary>
    internal static readonly ListTokens List = new()
    {
        ItemHeight = "3.5rem",
        ItemHeightTwoLine = "4.5rem",
        ItemHeightDense = "3rem",
        ItemHeightTwoLineDense = "3.5rem",
        ItemRadius = "0",
        ItemDisabledOpacity = "1",
        ItemIconSize = "1.25rem", // Fluent's regular icon size; the List spec names none
        // Selected rows use the neutral selected pair, in the selection popup as well as FlareList.
        ItemSelectedBg = "var(--flare-fluent-selected-bg, #EBEBEB)",
        ItemSelectedColor = "var(--flare-fluent-selected-fg, #242424)",
    };

    /// <summary>Accordion container, header and body tokens.</summary>
    internal static readonly AccordionTokens Accordion = new()
    {
        HeaderDisabledOpacity = "1",
        IconSize = "0.875rem",
    };

    /// <summary>Standalone collapse header tokens.</summary>
    internal static readonly CollapseTokens Collapse = new()
    {
        HeaderBg = "transparent",
        HeaderDisabledOpacity = "1",
    };

    // Checkbox - Fluent: 1px border, 4dp corner, no MD3 halo, double focus ring.
    internal static readonly CheckboxTokens Checkbox = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "0.875rem",
        SizeSm = "1rem",
        SizeMd = "1.125rem",
        SizeLg = "1.375rem",
        SizeXl = "1.625rem",
        StateLayerSize = "2.5rem",
        BorderWidth = "1px",
        Radius = "var(--flare-shape-small)",
        StateLayerHover = "transparent",
        StateLayerHoverChecked = "transparent",
        FocusOutline = "2px solid var(--flare-fluent-focus-stroke-color)",
        FocusOutlineOffset = "1px",
        FocusShadow = "0 0 0 5px var(--flare-fluent-focus-stroke-outer)",
        // Fluent repaints a disabled control in a flat palette rather than fading it.
        DisabledOpacity = "1",
    };

    // Radio - Fluent: no MD3 state-layer halo.
    internal static readonly RadioTokens Radio = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "1rem",
        SizeSm = "1.125rem",
        SizeMd = "1.25rem",
        SizeLg = "1.5rem",
        SizeXl = "1.75rem",
        StateLayerSize = "2.5rem",
        StateLayerHover = "transparent",
        StateLayerHoverChecked = "transparent",
        // Fluent's two-stroke focus indicator, as stated for the checkbox above.
        FocusOutline = "2px solid var(--flare-fluent-focus-stroke-color)",
        FocusOutlineOffset = "1px",
        FocusShadow = "0 0 0 5px var(--flare-fluent-focus-stroke-outer)",
        // Fluent repaints a disabled control in a flat palette rather than fading it.
        DisabledOpacity = "1",
    };

    // Chip - Fluent: the same values (8dp/32dp).
    internal static readonly ChipTokens Chip = new()
    {
        BorderColor = "var(--flare-color-outline)",
        // Weight and spacing are `inherit`/`normal`: the chip declared neither and took them from around it.
        LabelWeight = "inherit",
        LabelSpacing = "normal",
        // a chip glyph sizes with its label, same ramp.
        IconSizeXs = "0.875rem",
        IconSizeSm = "1rem",
        IconSizeMd = "1.125rem",
        IconSizeLg = "1.25rem",
        IconSizeXl = "1.5rem",
        AvatarSizeXs = "1rem",
        AvatarSizeSm = "1.125rem",
        AvatarSizeMd = "1.5rem",
        AvatarSizeLg = "1.875rem",
        AvatarSizeXl = "2.25rem",
        Height = "2rem",
    };

    internal static readonly TabsTokens Tabs = new()
    {
        // Fluent tab icon: 20px at the medium tab.
        IconSize = "1.25rem",
        // body1 in rest, body1Strong when selected (react-tabs v9 spec).
        LabelFont = Var(Css.Tokens.Typography.BodyMedium.Font),
        LabelSize = Var(Css.Tokens.Typography.BodyMedium.Size),
        LabelWeight = Var(Css.Tokens.Typography.BodyMedium.Weight),
        LabelSpacing = Var(Css.Tokens.Typography.BodyMedium.Spacing),
        ActiveWeight = "600",
        CloseOpacity = "0.6",
        ScrollShadowOpacity = "35%",
        IndicatorThickness = "3px",
        // Fluent has no nested-tab level of its own, so the subordinate strip is expressed the way
        // this language expresses subordination anyway: a thinner rail and a neutral active label.
        SecondaryIndicatorThickness = "2px",
        InactiveColor = "var(--flare-fluent-tab-fg, var(--flare-color-on-surface-variant))",
        InactiveHoverColor = "var(--flare-fluent-tab-fg-hover, var(--flare-color-on-surface))",
        // The selected label is foreground1 (#FFFFFF in dark, not the Flare dark on-surface #F0F0F0);
        // the brand belongs to the icon and the indicator, which use the base primary role.
        ActiveColor = "var(--flare-fluent-tab-selected-fg, var(--flare-color-on-surface))",
        // The selected label is neutral; the brand stroke belongs to the indicator alone.
        IndicatorColor = "var(--flare-color-primary)",
        // Fluent v9 draws no divider under the whole strip.
        DividerColor = "transparent",
        TrackBg = "transparent",
        TabDisabledOpacity = "1",
        ScrollDisabledOpacity = "1",
        TabHeight = "auto",
        TabMinWidth = "0",
        // Medium tab: spacingHorizontalMNudge = 10px inline, spacingHorizontalSNudge = 6px between the
        // icon and the label, and 12px above and below the label from the vertical ramp.
        TabPaddingInline = "10px",
        LabelGap = Var(Css.Tokens.Spacing.S3),
        TabPaddingBlock = Var(Css.Tokens.Spacing.S6),
        // A vertical tab tightens to 6px above and below its label.
        VerticalTabPaddingBlock = Var(Css.Tokens.Spacing.S3),
        // Insets the primary/selected indicator 12px from the tab edges, as the medium spec states.
        PrimaryIndicatorInset = "12px",
        // Flare's own part sizes, which no Fluent table states.
        ScrollIconSize = "1.25rem",
        CloseSize = "1.25rem",
        CloseIconSize = "1rem",
        BadgeSize = "1.25rem",
    };

    // On-this-page - Fluent: rail style (vertical line + brand bar on the left of the active item),
    // without the MD3 pill.
    internal static readonly Flare.Abstractions.Tokens.Components.TableOfContentsTokens TableOfContents = new()
    {
        TitleTracking = "0.05em",
        ActiveWeight = "600",
        HoverBgOpacity = "40%",
        LineHeight = "1.4",
        ActiveColor = "var(--flare-color-primary)",
        TitleColor = "var(--flare-color-on-surface)",
        RailColor = "var(--flare-color-outline-variant)",
        RailWidth = "1px",
        ActiveBg = "transparent",
        ActiveRadius = "0",
        MarkerWidth = "3px",
        // Gap between the rail/marker and the link text.
        LinkPadX = "0.625rem",
    };

    // Splitter: an 8dp gutter with a 2dp centred grip. The colours are semantic roles, so they already
    // resolve to Fluent's palette; the geometry matches MD3's because Fluent has no separate opinion
    // about a resize gutter. Stated here rather than inherited so a divergence stays a one-line edit.
    internal static readonly SplitterTokens Splitter = new()
    {
        GutterSize = "0.5rem",
        GripThickness = "2px",
        GripLength = "1.75rem",
        Color = "var(--flare-color-surface-variant)",
        IconSize = "1.125rem",
        // colorNeutralStroke1 at rest (the outline role), colorNeutralStroke1Pressed while held.
        GripPressedColor = "var(--flare-fluent-stroke-pressed)",
        GripPressedThickness = "var(--flare-splitter-grip-thickness)",
        GripPressedLength = "var(--flare-splitter-grip-length)",
        GripPressedRadius = "var(--flare-splitter-grip-radius)",
    };

    // Slider - Fluent: thin 4px rail, round white thumb (20px) with a 2px brand ring,
    // active = brand, inactive = neutralStroke; without the MD3 Expressive bar/notch.
    // Geometry is set via plain constant tokens (no dependency on size).
    internal static readonly SliderTokens Slider = new()
    {
        // Fluent's slider is one fixed geometry at every size: a 4px rail with a 20px round thumb.
        TrackHeightXs = "4px",
        TrackHeightSm = "4px",
        TrackHeightMd = "4px",
        TrackHeightLg = "4px",
        TrackHeightXl = "4px",
        TrackRadiusXs = "var(--flare-shape-full, 9999px)",
        TrackRadiusSm = "var(--flare-shape-full, 9999px)",
        TrackRadiusMd = "var(--flare-shape-full, 9999px)",
        TrackRadiusLg = "var(--flare-shape-full, 9999px)",
        TrackRadiusXl = "var(--flare-shape-full, 9999px)",
        HandleHeightXs = "20px",
        HandleHeightSm = "20px",
        HandleHeightMd = "20px",
        HandleHeightLg = "20px",
        HandleHeightXl = "20px",
        // Flanking StartIcon/EndIcon ramp.
        IconSizeXs = "20px",
        IconSizeSm = "22px",
        IconSizeMd = "24px",
        IconSizeLg = "24px",
        IconSizeXl = "32px",
        Length = "12rem",
        GapRadius = "0px",
        Gap = "0px",
        HandleWidth = "20px",
        HandlePressedWidth = "20px",
        HandleRadius = "var(--flare-shape-full, 9999px)",
        HandleBorderWidth = "2px",                   // brand ring (color = --_active)
        HandleFill = "var(--flare-color-surface)",   // white thumb
        InactiveColor = "var(--flare-color-outline-variant)",
        // Fluent's thumb has no halo: it shows focus with the neutral stroke round the control instead.
        StateLayerSize = "0px",
        StateHoverOpacity = "0",
        StatePressedOpacity = "0",
        FocusOutline = "2px solid var(--flare-fluent-focus-stroke-color)",
        FocusOutlineOffset = "2px",
        ActiveTextWeight = "500",
        StopColor = "var(--flare-color-outline)",
        StopSize = "2px",
        HandleClipPath = "none",
        DisabledOpacity = "1",
        // Flat disabled palette rather than a fade - the same two values the theme's own slider.css
        // used to force onto the track with !important.
        DisabledActiveColor = "var(--flare-fluent-disabled-fg, #BDBDBD)",
        DisabledInactiveColor = "var(--flare-fluent-disabled-border, #E0E0E0)",
    };

    // Input - Fluent outlined style (full 1px border, neutral focus box + 2px brand bottom accent).
    internal static readonly InputTokens Input = new()
    {
        SelectAllFontWeight = "500",
        TimespanInputWidth = "3ch",
        FilledBg = "var(--flare-color-surface)",
        BorderColor = "var(--flare-color-outline)",
        OutlinedRadius = "var(--flare-shape-small)",
        // The outline appearance is two-tone: neutral side strokes with the darker accessible stroke
        // along the bottom edge.
        BorderBottomColor = "var(--flare-color-on-surface-variant)",
        // Fluent focus = a 2px brand accent under the field, as a layout-neutral inset shadow (no jump).
        FocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusOutline = "none",
        FocusOutlineOffset = "0",
        HoverBorderBottomColor = "var(--flare-fluent-stroke-accessible-hover, #575757)",
        FocusBorderBottomColor = "var(--flare-input-border-bottom-color)",
        HoverStateLayer = "none",
        PaddingXs = "0.1875rem 0.5rem",
        PaddingSm = "0.0625rem 0.5rem",
        PaddingMd = "0.25rem 0.75rem",
        PaddingLg = "0.5rem 1rem",
        PaddingXl = "0.75rem 1.25rem",
        // The v9 control-height grid, shared with the button ramp step for step: small 24, medium 32,
        // large 40, with Xs/Xl as Flare's extensions of the same ladder. Each block padding leaves room
        // for that step's line box inside the fixed height.
        HeightXs = "1.5rem",    // 24px - Flare's dense step, equal to Button Xs
        HeightSm = "1.5rem",    // 24px - v9 small, equal to Button Sm
        HeightMd = "2rem",      // 32px - v9 medium, equal to Button Md
        HeightLg = "2.5rem",    // 40px - v9 large, equal to Button Lg
        HeightXl = "3rem",      // 48px - Flare's step, equal to Button Xl
        IconSize = "1.25rem",                         // medium input icon 20px
        // Fluent flat disabled: grey field + disabled stroke (was MD3 on-surface opacity mixes).
        DisabledBg = "var(--flare-fluent-disabled-bg, #F0F0F0)",
        DisabledIndicator = "var(--flare-fluent-disabled-border, #E0E0E0)",
        ErrorHoverIndicator = "var(--flare-color-error)",
        DisabledOpacity = "1",
        // The stroke stays as it rests on focus; the brand bar underneath carries it. An invalid field is
        // stroked in the error colour, but the brand focus bar is not replaced by a red one.
        FocusBorderColor = "var(--flare-color-outline)",
        ErrorBorderColor = "var(--flare-color-error)",
        ErrorFocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        // Filled = Fluent's filled-darker appearance: a neutral fill with no stroke, the same brand bar on focus.
        FilledVariantBg = "var(--flare-color-surface-container-low)",
        FilledVariantBorderColor = "transparent",
        FilledVariantBorderBottomColor = "transparent",
        FilledVariantRadius = "var(--flare-shape-small)",
        FilledVariantFocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        FilledVariantFocusBorderColor = "transparent",
        FilledVariantFocusBorderBottomColor = "transparent",
        FilledVariantErrorBorderColor = "var(--flare-color-error)",
        FilledVariantErrorFocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        // Outlined = Fluent's own outline appearance, the field this theme draws by default.
        OutlinedVariantBg = "var(--flare-color-surface)",
        OutlinedVariantRadius = "var(--flare-shape-small)",
        OutlinedVariantBorderBottomColor = "var(--flare-color-on-surface-variant)",
        OutlinedVariantFocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderColor = "var(--flare-color-outline)",
        OutlinedVariantFocusBorderBottomColor = "var(--flare-color-outline)",
        OutlinedVariantErrorFocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        DropdownMaxHeight = "16rem",
    };

    // Chart - Fluent: flat marks, square legend swatches, hairline solid grid, no frame around the plot.
    // The palette is built from the theme's own hues so a brand swap carries into the data, with the same
    // three-hue / four-treatment construction the Material base uses; the error role stays out of it.
    // A product with the official Fluent data-visualization ramp overrides these twelve values.
    internal static readonly GaugeTokens Gauge = new()
    {
        TrackColor = "var(--flare-color-surface-container-high)",
        TrackWidth = "10",
        TrackCap = "butt",

        FillWidth = "10",

        NeedleWidth = "2",
        NeedleLength = "0.82",
        PivotRadius = "3",

        TickWidth = "1",
        TickLength = "6",
        TickMinorWidth = "1",
        TickMinorLength = "3",
        TickGap = "4",

        LabelSize = "8.5",
        ValueWeight = "600",

        BandOpacity = "0.45",
        TargetWidth = "2",
    };
}
