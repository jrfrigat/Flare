using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

// Component token values for MaterialDesign2Tokens.
internal static partial class MaterialDesign2TokensTokenData
{
    // The guideline redline "Checkboxes" measures 24dp, but that is the icon's bounds: the box drawn
    // inside it is 18px (@material/checkbox $icon-size), with the 40px ripple around both.
    internal static readonly CheckboxTokens Checkbox = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "0.875rem",
        SizeSm = "1rem",
        SizeMd = "1.125rem",
        SizeLg = "1.375rem",
        SizeXl = "1.625rem",
        StateLayerSize = "2.5rem",
        BorderWidth = "2px",
        Radius = "2px",
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };

    internal static readonly RadioTokens Radio = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "1rem",
        SizeSm = "1.125rem",
        SizeMd = "1.25rem",
        SizeLg = "1.5rem",
        SizeXl = "1.75rem",
        StateLayerSize = "2.5rem",
        // The focus this theme already states for the checkbox and the switch - the selection
        // controls answer as one family rather than each drawing its own ring.
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };

    // MD2 chips are fully rounded ("stadium") at 32dp.
    internal static readonly ChipTokens Chip = new() { BorderColor = "var(--flare-color-outline)", LabelWeight = "inherit", LabelSpacing = "normal", Radius = "9999px", Height = "2rem", FilledBg = "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)", ElevatedBg = "var(--flare-color-surface)", IconSizeXs = "0.875rem", IconSizeSm = "1rem", IconSizeMd = "1.25rem", IconSizeLg = "1.375rem", IconSizeXl = "1.5rem", AvatarSizeXs = "1rem", AvatarSizeSm = "1.125rem", AvatarSizeMd = "1.5rem", AvatarSizeLg = "1.875rem", AvatarSizeXl = "2.25rem", PaddingInlineXs = "var(--flare-spacing-3)", PaddingInlineSm = "var(--flare-spacing-4)", PaddingInlineMd = "var(--flare-spacing-6)", PaddingInlineLg = "var(--flare-spacing-8)", PaddingInlineXl = "var(--flare-spacing-10)" }; // md: @material/chips $leading-padding 12px

    // MD2 tabs: 2dp active indicator, uppercase labels (uppercased in CSS).
    internal static readonly TabsTokens Tabs = new()
    {
        // Material 2 tab icon: 24px ($icon-size).
        IconSize = "1.5rem",
        ActiveWeight = "700",
        CloseOpacity = "0.6",
        ScrollShadowOpacity = "35%",
        IndicatorThickness = "2px",
        // Secondary navigation tab: 2dp indicator, active label on-surface (spec md.comp
        // .secondary-navigation-tab.active-indicator.height / .label-text.color).
        SecondaryIndicatorThickness = "2px",
        TrackBg = "transparent",
        // 48dp tall with a 90dp minimum and 24dp either side. The guidelines publish no tab
        // measurement, so these come from the implementation: @material/tab $height, $min-width
        // and $horizontal-padding.
        TabHeight = "48px",
        TabMinWidth = "90px",
        TabPaddingInline = "24px",
        // Flare's own part sizes, which no Material table states.
        ScrollIconSize = "1.25rem",
        CloseSize = "1.25rem",
        CloseIconSize = "1rem",
        BadgeSize = "1.25rem",
    };

    /// <summary>List container and row tokens.</summary>
    internal static readonly ListTokens List = new()
    {
        // A one-line row is 48dp and a two-line row 64dp; Material 3 is the one that grew them to 56
        // and 72 (@material/list $deprecated-single-line-height, $deprecated-two-line-height).
        ItemHeight = "48px",
        ItemHeightTwoLine = "64px",
        ItemHeightDense = "2.5rem",        // @material/list dense single line 40px
        ItemHeightTwoLineDense = "3.75rem", // dense two-line 60px
        ItemPaddingBlock = "var(--flare-spacing-4)", // 8px, so a two-line row stays at 64px
        ItemRadius = "0",
        ItemIconSize = "1.5rem", // graphic-size 24px
        // MDC's selected list row: the primary label over the list's 12% state wash. The same pair
        // paints the selected option in the selection popups.
        ItemSelectedBg = "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)",
        ItemSelectedColor = "var(--flare-color-primary)",
    };

    /// <summary>Accordion container, header and body tokens.</summary>
    internal static readonly AccordionTokens Accordion = new()
    {
        IconSize = "0.875rem",
    };

    /// <summary>Standalone collapse header tokens.</summary>
    internal static readonly CollapseTokens Collapse = new()
    {
        HeaderBg = "transparent",
    };

    // Input - Material 2 fields. Filled: a 4% on-surface wash over the surface and a 42% on-surface
    // underline that turns 87% on hover and primary 2dp on focus. Outlined: a 38% on-surface frame with
    // the same hover and focus, and a 6% frame when disabled. Disabled filled: a 2% wash and a 37%
    // indicator. Heights follow the Flare button ramp (28/32/36/44/52) rather than the spec's single
    // 56dp field, a deliberate grid decision (2026-11-22) recorded in the README.
    internal static readonly InputTokens Input = new()
    {
        SelectAllFontWeight = "500",
        TimespanInputWidth = "3ch",
        FilledBg = "color-mix(in srgb, var(--flare-color-on-surface) 4%, var(--flare-color-surface))",
        DisabledBg = "color-mix(in srgb, var(--flare-color-on-surface) 2%, var(--flare-color-surface))",
        BorderColor = "transparent",                  // filled default: no side border, colour only
        BorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 42%, transparent)",
        HoverBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 87%, transparent)",
        DisabledIndicator = "color-mix(in srgb, var(--flare-color-on-surface) 37%, transparent)",
        // Focus = the 2px primary line ripple, drawn as a layout-neutral inset shadow (no jump).
        FocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusOutline = "none",
        FocusOutlineOffset = "0",
        FocusBorderBottomColor = "var(--flare-input-border-bottom-color)",
        PaddingXs = "0.3125rem 0.5rem",
        PaddingSm = "0.3125rem 0.625rem",
        PaddingMd = "0.3125rem 1rem",
        PaddingLg = "0.5625rem 1.125rem",
        PaddingXl = "0.6875rem 1.25rem",
        // The field family follows the button ramp step for step (28/32/36/44/52), so a button and a
        // field at the same Size match.
        HeightXs = "1.75rem",  // 28px
        HeightSm = "2rem",     // 32px
        HeightMd = "2.25rem",  // 36px
        HeightLg = "2.75rem",  // 44px
        HeightXl = "3.25rem",  // 52px
        IconSize = "1.5rem",                          // leading/trailing icon 24dp
        ErrorHoverIndicator = "var(--flare-color-error)",
        FocusBorderColor = "transparent",
        // The default field is filled: an error turns the activation indicator red and 2dp, with no side border.
        ErrorBorderColor = "transparent",
        ErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // Filled text field: the 42% underline becomes a 2dp primary one on focus.
        FilledVariantBg = "color-mix(in srgb, var(--flare-color-on-surface) 4%, var(--flare-color-surface))",
        FilledVariantBorderColor = "transparent",
        FilledVariantBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 42%, transparent)",
        FilledVariantFocusRing = "inset 0 -1px 0 0 var(--fc-main, var(--flare-color-primary))",
        FilledVariantFocusBorderColor = "transparent",
        FilledVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        FilledVariantErrorBorderColor = "transparent",
        FilledVariantErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // Outlined text field: a 38% frame that becomes a 2dp primary one on focus and 6% on-surface
        // when disabled.
        OutlinedVariantBg = "transparent",
        OutlinedVariantBorderColor = "color-mix(in srgb, var(--flare-color-on-surface) 38%, transparent)",
        OutlinedVariantBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 38%, transparent)",
        OutlinedVariantDisabledBorderColor = "color-mix(in srgb, var(--flare-color-on-surface) 6%, transparent)",
        OutlinedVariantFocusRing = "inset 0 0 0 1px var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantErrorFocusRing = "inset 0 0 0 1px var(--flare-color-error)",
        DropdownMaxHeight = "16rem",
    };

    // Chart. The categorical palette is built from the theme's OWN hues rather than from fixed ink, so a
    // dynamic palette and a mode switch both carry through to the plot: three source hues (primary,
    // tertiary, secondary) crossed with four tonal treatments - pure, deepened toward on-surface, lightened
    // toward surface, and blended with a neighbour. The error role is deliberately ABSENT: red carries a
    // meaning here that a fourth series does not have. A theme that wants twelve genuinely distinct hues
    // overrides these twelve values; that is what the tokens are for.
    // Sizes without a unit are viewBox units: the gauge is 200 wide and scales to its container, so
    // these are proportions of the gauge rather than pixels. Band colors are absent by design - a band is
    // a FlareZone carrying its own FlareColor, and which part of a scale is "bad" is the application's
    // statement about its data, not the theme's.
    internal static readonly GaugeTokens Gauge = new()
    {
        TrackWidth = "14",
        TrackCap = "round",

        FillWidth = "14",

        NeedleWidth = "3",
        NeedleLength = "0.78",
        PivotRadius = "5",

        TickWidth = "1.5",
        TickLength = "7",
        TickMinorWidth = "1",
        TickMinorLength = "4",
        TickGap = "5",

        LabelSize = "9",

        BandOpacity = "0.55",
        TargetWidth = "2.5",
    };

    internal static readonly ChartTokens Chart = new()
    {

        // Marks. Sizes without a unit are viewBox units: the plot is 400 wide and scales to its container,
        // so these are proportions of the chart, not pixels.
        LineWidth = "2",
        LineCap = "round",
        PointRadius = "2.5",
        PointOpacity = "0.6",
        BubbleMinRadius = "4",
        BubbleMaxRadius = "24",
        BarRadius = "2",
        AreaOpacity = "0.35",
        RadarFillOpacity = "0.2",
        WedgeOpacity = "0.7",
        SliceStrokeWidth = "1.5",

        // Sequential ramp: one hue, intensity carries the value. The floor keeps a zero cell visible as a
        // cell rather than as a hole in the grid.
        RampMinOpacity = "0.12",
        RampMaxOpacity = "1",
        CellRadius = "2",
        CellGap = "2",
        CellHoverOpacity = "0.85",

        // Axes. A grid line is thinner than an outline: it sits behind the data and must not compete.
        GridWidth = "0.5",
        GridDash = "none",
        GridMinorWidth = "0.5",
        LabelSize = "9px",
        ValueSize = "8px",
        AxisTitleSize = "10px",

        BorderWidth = "1px",

        LegendDotSize = "0.625rem",
        LegendOffOpacity = "0.4",

        // Overlays. The annotation default IS the error role - a threshold line means what red means,
        // which is exactly why a data series must not borrow it.
        TrendWidth = "1.5",
        TrendDash = "5 4",
        TrendOpacity = "0.7",
        AnnotationWidth = "1.5",
        AnnotationDash = "4 3",
        AnnotationBandOpacity = "0.12",
        AnnotationArrowSize = "7",
        AnnotationPointRadius = "3.5",

        // Dash rhythm is measured in stroke widths, not absolute units, because a round cap adds half a
        // stroke width to BOTH ends of every dash: the painted dash grows by one width and the painted gap
        // shrinks by one. Absolute arrays therefore only hold for the width they were authored against -
        // at Expressive's 3 the old "6 4" painted 9-long dashes separated by 1, i.e. a solid line.
        // Authored 2w/3w paints as 3w of ink and 2w of air at any width, and a dash shorter than the cap
        // paints as a round dot exactly one stroke wide, which is what Dotted has to be.
        LineDashDashed = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)",
        LineDashDotted = "0.1 calc(var(--flare-chart-line-width) * 3)",
        LineDashDashDot = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)" +
                          " 0.1 calc(var(--flare-chart-line-width) * 3)",

    };

    // Progress - shared Material geometry. Optional Expressive wave behavior is supplied by the
    // Expressive theme package, so this baseline token bundle stays reusable by flat themes.
    internal static readonly ProgressTokens Progress = new()
    {
        // Size ramp. The spec names two steps of each - linear 4dp with an 8dp "thick", circular 40dp with a
        // 52dp "thick" - and they anchor Md (the default) and the step above it. The ramp runs BOTH ways
        // from Md because a progress indicator's natural default sits mid-scale, not at the bottom: the
        // hairline steps below it are what an inline spinner or a dense table row needs.
        LinearHeightXs = "2px",
        LinearHeightSm = "3px",
        LinearHeightMd = "4px",   // spec: linear height (the default)
        LinearHeightLg = "6px",
        LinearHeightXl = "8px",   // spec: linear thick height
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        Gap = "4px",
        LinearIndeterminateDuration = "1500ms",
        StopSize = "4px",
        StopInset = "0px",
        StopColor = "var(--fc-main, var(--flare-color-primary))",
        BufferOpacity = "30%",
        CircularSizeXs = "24px",
        CircularSizeSm = "32px",
        CircularSizeMd = "40px",  // spec: circular size (the default)
        CircularSizeLg = "52px",  // spec: circular thick size
        CircularSizeXl = "64px",
        // The spec pins the circular stroke at 4dp for both the default and the thick ring, so it holds
        // flat across md..lg and only moves where the spec stops speaking.
        CircularWidthXs = "3px",
        CircularWidthSm = "3px",
        CircularWidthMd = "4px",  // spec: circular active-indicator thickness
        CircularWidthLg = "4px",  // spec: same 4dp on the thick ring
        CircularWidthXl = "5px",
        CircularCap = "round",
        CircularGap = "4px",
        CircularIndeterminateRotationDuration = "1400ms",
        CircularIndeterminateProgressDuration = "1400ms",
    };

    internal static readonly NavTokens Nav = new()
    {
        ActiveWeight = "700",
        BadgeWeight = "600",
        RailLabelLineHeight = "1.15",
        ActiveLeftBar = "none",
        // Material 2 icons are 24dp; the drawer spec gives no row height, so the existing 40dp row stays.
        IconSize = "1.5rem",
        ItemHeight = "2.5rem",
    };

    // The stacking ladder. The order is universal - every design language agrees a dialog covers a
    // navigation bar - so what this states is where the ladder sits and how far apart the rungs are.
    // The gaps leave a component room to lift one of its own parts with calc(var(--rung) + 1), such as
    // a drawer panel over its own scrim, without reaching the rung above.
    internal static readonly LayerTokens Layer = new()
    {
        Chrome = "100",
        Drawer = "200",
        Dropdown = "300",
        Modal = "400",
        Toast = "500",
        Tooltip = "600",
        Drag = "700",
    };

    internal static readonly BottomNavTokens BottomNav = new()
    {
        // M2's bottom navigation is a 56dp bar; the active destination is tinted primary, with no pill.
        BarHeight = "3.5rem",
        BorderColor = "var(--flare-color-surface-variant)",
        SafeAreaPadding = "env(safe-area-inset-bottom, 0px)",
        IconSize = "1.5rem",
        IndicatorSize = "2rem",
        IndicatorWidth = "0",
        IndicatorBg = "transparent",
        ActiveColor = "var(--flare-color-primary)",
        ItemGap = "var(--flare-spacing-1)",
    };

    internal static readonly TableOfContentsTokens TableOfContents = new()
    {
        TitleTracking = "0.05em",
        ActiveWeight = "600",
        HoverBgOpacity = "40%",
        LineHeight = "1.4",
        TitleWeight = "600",
        RailColor = "transparent",
        RailWidth = "0",
        // "0px", not "0": the marker is also pulled over the rail with calc(-1 * var(--flare-toc-marker-width)),
        // and a unitless value there yields a <number>, which margin rejects. At zero the dropped declaration
        // happens to compute the same margin, so nothing shows - but the trap is real the moment it is read
        // as anything other than a length, and the sibling themes already write the unit.
        MarkerWidth = "0px",
        LinkPadX = "0.75rem",
    };

    internal static readonly ColorPickerTokens ColorPicker = new()
    {
    };

    internal static readonly AvatarTokens Avatar = new()
    {
        GroupSpacing = "-0.75rem",
        SizeXs = "1.5rem",  SizeSm = "2rem",   SizeMd = "2.5rem", SizeLg = "3rem",   SizeXl = "4rem",
        FontXs = "0.625rem", FontSm = "0.75rem", FontMd = "1rem", FontLg = "1.125rem", FontXl = "1.5rem",
    };

    // Splitter: an 8dp gutter - comfortable to grab without reading as a divider - carrying a 2dp grip
    // mark, tinted with the primary wash on hover the way the rest of the theme signals an active target.
    internal static readonly SplitterTokens Splitter = new()
    {
        GutterSize = "0.5rem",
        GripThickness = "2px",
        GripLength = "1.75rem",
        Color = "var(--flare-color-surface-variant)",
        IconSize = "1.125rem",
        // Material 2 specifies no pane divider handle; the grip does not react to a press.
        GripPressedColor = "var(--flare-splitter-grip-color)",
        GripPressedThickness = "var(--flare-splitter-grip-thickness)",
        GripPressedLength = "var(--flare-splitter-grip-length)",
        GripPressedRadius = "var(--flare-splitter-grip-radius)",
    };
}
