using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

// Component token values for FluentUI2Tokens.
internal static partial class FluentUI2TokensTokenData
{
    internal static readonly ChartTokens Chart = new()
    {
        Series7 = "color-mix(in srgb, var(--flare-color-primary) 70%, var(--flare-color-on-surface))",
        Series8 = "color-mix(in srgb, var(--flare-color-tertiary) 70%, var(--flare-color-on-surface))",
        Series9 = "color-mix(in srgb, var(--flare-color-secondary) 70%, var(--flare-color-on-surface))",
        Series10 = "color-mix(in srgb, var(--flare-color-primary) 60%, var(--flare-color-surface))",
        Series11 = "color-mix(in srgb, var(--flare-color-tertiary) 60%, var(--flare-color-surface))",
        Series12 = "color-mix(in srgb, var(--flare-color-secondary) 60%, var(--flare-color-surface))",

        // Fluent draws thinner and squarer than Material: butt caps, near-square bars, smaller points.
        LineWidth = "1.5",
        LineCap = "butt",
        PointRadius = "2",
        PointOpacity = "0.7",
        BubbleMinRadius = "3",
        BubbleMaxRadius = "22",
        BarRadius = "1",
        AreaOpacity = "0.25",
        RadarFillOpacity = "0.15",
        WedgeOpacity = "0.75",
        SliceStrokeWidth = "1",

        RampMinOpacity = "0.1",
        RampMaxOpacity = "1",
        CellRadius = "0",
        CellGap = "2",
        CellHoverOpacity = "0.85",

        GridWidth = "0.5",
        GridDash = "none",
        GridMinorWidth = "0.5",
        LabelSize = "9px",
        ValueSize = "8px",
        AxisTitleSize = "10px",

        // Fluent charts sit in the page, not in a card: no border, tighter padding.
        Surface = "transparent",
        Radius = "var(--flare-shape-extra-small)",
        BorderWidth = "0",
        BorderColor = "transparent",
        Padding = "var(--flare-spacing-4)",
        Gap = "var(--flare-spacing-3)",

        LegendGap = "var(--flare-spacing-5)",
        LegendItemGap = "var(--flare-spacing-2)",
        LegendDotSize = "0.625rem",
        LegendDotRadius = "0",
        LegendOffOpacity = "0.4",

        TrendWidth = "1",
        TrendDash = "4 3",
        TrendOpacity = "0.8",
        AnnotationWidth = "1",
        AnnotationDash = "3 3",
        AnnotationBandOpacity = "0.1",
        AnnotationArrowSize = "6",
        AnnotationPointRadius = "3",

        // Fluent's line cap is butt, so a dotted stroke needs a real (short) dash rather than a 0-length one.
        LineDashDashed = "5 3",
        LineDashDotted = "1 3",
        LineDashDashDot = "6 3 1 3",

        ZoomSelectionFill = "color-mix(in srgb, var(--flare-color-primary) 12%, transparent)",
    };

    // Progress - Fluent: thin 2px rail, squared corners, no stop dot and a 3px butt-cap ring.
    internal static readonly ProgressTokens Progress = new()
    {
        // Size ramp, anchored at Md (the default) and running both ways. Fluent names two bar thicknesses -
        // 2px (medium, the default) and 4px (large) - which pin Md and Xl.
        LinearHeightXs = "1px",
        LinearHeightSm = "1.5px",
        LinearHeightMd = "2px",   // spec: bar thickness (medium, the default)
        LinearHeightLg = "3px",
        LinearHeightXl = "4px",   // spec: bar thickness (large)
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        TrackRadius = "var(--flare-shape-extra-small)",
        Gap = "0px",
        LinearIndeterminateDuration = "1500ms",
        StopSize = "0px",
        StopInset = "0px",
        StopColor = "var(--fc-main, var(--flare-color-primary))",
        BufferOpacity = "30%",
        // Fluent's spinner scale runs 16..44px in eight steps; Flare's five steps take the five largest
        // of them, so Md is the spec's medium default (32px).
        CircularSizeXs = "24px",  // spec: spinner (extra-small)
        CircularSizeSm = "28px",  // spec: spinner (small)
        CircularSizeMd = "32px",  // spec: spinner (medium, the default)
        CircularSizeLg = "36px",  // spec: spinner (large)
        CircularSizeXl = "44px",  // spec: spinner (huge)
        // Spec: 2px stroke up to the small spinner, 3px from medium up, 4px for huge.
        CircularWidthXs = "2px",  // spec: strokeWidthThick
        CircularWidthSm = "2px",
        CircularWidthMd = "3px",  // spec: strokeWidthThicker
        CircularWidthLg = "3px",
        CircularWidthXl = "4px",  // spec: strokeWidthThickest
        CircularCap = "butt",
        CircularGap = "0px",
        CircularIndeterminateRotationDuration = "1400ms",
        CircularIndeterminateProgressDuration = "1400ms",
    };

    // Nav - no pill in Fluent; a left accent bar marks the active item.
    internal static readonly NavTokens Nav = new()
    {
        ActiveWeight = "600",
        BadgeWeight = "600",
        RailLabelLineHeight = "1.15",
        IndicatorRadius = "0",
        ActiveIndicator = "none",
        // Fluent marks the selected item with a left accent bar and no pill (ActiveIndicator is none),
        // so the label is read against the panel surface.
        ActiveColor = "var(--flare-color-on-surface)",
        ActiveLeftBar = "3px solid var(--flare-color-primary)",
        LinkDisabledOpacity = "1",
        // NavItem: 20px icon, 10px block padding around a 20px line.
        IconSize = "1.25rem",
        ItemHeight = "2.5rem",
    };

    // Switch - Fluent's compact track + thin focus offset map to the typed record; the rest of the
    // Fluent switch visual (white thumb sizing/offsets, double focus ring) has no base-token home and
    // stays in Extended below.
    internal static readonly SwitchTokens Switch = new()
    {
        // Fluent's own compact ramp (2:1 track, small thumb), scaled monotonically around its 40x20 md.
        // It does NOT borrow the Material ramp for xs/sm/lg/xl - doing so made md smaller than sm and gave
        // lg/xl a big Material thumb, so the sizes read out of order.
        TrackWidthXs = "2rem",    TrackWidthSm = "2.25rem",   TrackWidthMd = "2.5rem",  TrackWidthLg = "3rem",    TrackWidthXl = "3.5rem",
        TrackHeightXs = "1rem",   TrackHeightSm = "1.125rem", TrackHeightMd = "1.25rem", TrackHeightLg = "1.5rem", TrackHeightXl = "1.75rem",
        TrackOffBg = "var(--flare-color-surface-container-highest)",
        TrackOnBg = "var(--fc-main, var(--flare-color-primary))",
        TrackBorder = "2px solid var(--flare-color-outline)",
        TrackHoverBorderColor = "var(--flare-color-outline)",
        // Small thumb, ~70% of track height, growing a little on check; md matches Fluent's 10/14px exactly.
        ThumbOffSizeXs = "0.5rem",  ThumbOffSizeSm = "0.5625rem", ThumbOffSizeMd = "0.625rem", ThumbOffSizeLg = "0.75rem",   ThumbOffSizeXl = "0.875rem",
        ThumbOnSizeXs = "0.625rem", ThumbOnSizeSm = "0.75rem",    ThumbOnSizeMd = "0.875rem",  ThumbOnSizeLg = "1.0625rem",  ThumbOnSizeXl = "1.25rem",
        // Fluent does not grow the handle on press -> pressed == the normal off/on sizes.
        ThumbPressedOffSizeXs = "0.5rem",  ThumbPressedOffSizeSm = "0.5625rem", ThumbPressedOffSizeMd = "0.625rem", ThumbPressedOffSizeLg = "0.75rem",   ThumbPressedOffSizeXl = "0.875rem",
        ThumbPressedOnSizeXs = "0.625rem", ThumbPressedOnSizeSm = "0.75rem",    ThumbPressedOnSizeMd = "0.875rem",  ThumbPressedOnSizeLg = "1.0625rem",  ThumbPressedOnSizeXl = "1.25rem",
        // Tight 3px inset both ends; on-left = 100% - (thumb-on + 3px), so the thumb never overflows.
        ThumbOffLeftXs = "0.1875rem", ThumbOffLeftSm = "0.1875rem", ThumbOffLeftMd = "0.1875rem", ThumbOffLeftLg = "0.1875rem", ThumbOffLeftXl = "0.1875rem",
        ThumbOnLeftXs = "calc(100% - 0.8125rem)", ThumbOnLeftSm = "calc(100% - 0.9375rem)", ThumbOnLeftMd = "calc(100% - 1.0625rem)", ThumbOnLeftLg = "calc(100% - 1.25rem)", ThumbOnLeftXl = "calc(100% - 1.4375rem)",
        ThumbOffColor = "var(--flare-color-outline)",
        ThumbStateOffColor = "var(--flare-color-on-surface-variant)",
        ThumbStateOnColor = "var(--flare-color-primary-container)",
        IconSize = "1rem",
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "1px",
        FocusShadow = "none",
        FocusShadowOff = "0 0 0 0.75rem color-mix(in srgb, var(--flare-color-on-surface) calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        FocusShadowOn = "0 0 0 0.5rem color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        TrackHoverOffBg = "var(--flare-switch-track-off-bg)",
        TrackHoverOnBg = "var(--flare-switch-track-on-bg)",
        HoverShadowOff = "0 0 0 0.75rem color-mix(in srgb, var(--flare-color-on-surface) calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        HoverShadowOn = "0 0 0 0.5rem color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        // Fluent flat disabled palette (was MD3-style on-surface opacity mixes).
        DisabledTrackBg = "var(--flare-fluent-disabled-bg, #F0F0F0)",
        DisabledTrackBorder = "var(--flare-fluent-disabled-border, #E0E0E0)",
        DisabledHandleBg = "var(--flare-fluent-disabled-fg, #BDBDBD)",
    };

    // Geometry only; shadow color comes from the active ColorScheme via
    // --flare-shadow-umbra / --flare-shadow-penumbra (light 0.14/0.12, dark 0.30/0.25).
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 1px 2px var(--flare-shadow-umbra), 0 0px 2px var(--flare-shadow-penumbra)",
        Level2 = "0 2px 4px var(--flare-shadow-umbra), 0 0px 2px var(--flare-shadow-penumbra)",
        Level3 = "0 4px 8px var(--flare-shadow-umbra), 0 0px 2px var(--flare-shadow-penumbra)",
        Level4 = "0 8px 16px var(--flare-shadow-umbra), 0 2px 4px var(--flare-shadow-penumbra)",
        Level5 = "0 16px 32px var(--flare-shadow-umbra), 0 2px 4px var(--flare-shadow-penumbra)",
    };

    // Overlay: Fluent runs denser than MD3 - a dialog sits closer to the edge, and a panel is allowed
    // a little more of the screen because it carries less padding of its own.
    internal static readonly OverlayTokens Overlay = new()
    {
        ViewportInset = "2rem",
        ViewportInsetCompact = "1.5rem",
        PanelMaxBlockSize = "75dvh",
    };

    // Rating: same neutral baseline (Size defers to the size classes; filled = primary via --fc-main).
    internal static readonly RatingTokens Rating = new()
    {
        // Star ramp: 1 / 1.25 / 1.5 / 2 / 2.5rem.
        SizeXs = "1rem",
        SizeSm = "1.25rem",
        SizeMd = "1.5rem",
        SizeLg = "2rem",
        SizeXl = "2.5rem",
        HoverScale = "1.15",
    };

    // Calendar: same neutral baseline (400px cap, 32dp nav, 48dp cells, primary today/selection).
    internal static readonly CalendarTokens Calendar = new()
    {
        EventPadY = "0.0625rem",
        MaxWidth = "400px",
        MonthMinWidth = "16rem",
        NavBtnSize = "2rem",
        CellMinHeight = "3rem",
        DayNumSize = "1.5rem",
        OtherMonthOpacity = "0.3",
    };

    // Tree: same neutral baseline (24dp indent/handle, 20dp icons, primary-tinted selection).
    internal static readonly TreeTokens Tree = new()
    {
        ToggleSize = "1.5rem",
        IconSize = "1.25rem",
    };

    // Stepper: same neutral baseline (32dp circle, 2px connector, primary when complete).
    internal static readonly StepperTokens Stepper = new()
    {
        FocusRingThickness = "2px",
        CircleSize = "2rem",
        CircleIconSize = "1.125rem",
        ConnectorThickness = "2px",
        ConnectorMinLength = "1.5rem",
        StepMinWidth = "5rem",
    };

    // Timeline: same neutral baseline (20dp surface dot, 2px accent ring, 2px outline-variant line).
    internal static readonly TimelineTokens Timeline = new()
    {
        DotSize = "1.25rem",
        DotIconSize = "0.75rem",
        ConnectorWidth = "2rem",
    };

    // Pagination: same neutral baseline (Size defers to the size classes; primary active fill).
    internal static readonly PaginationTokens Pagination = new()
    {
        // Button square ramp: 24 / 24 / 32 / 40 / 48px.
        SizeXs = "1.5rem",
        SizeSm = "1.5rem",
        SizeMd = "2rem",
        SizeLg = "2.5rem",
        SizeXl = "3rem",
        BtnDisabledOpacity = "1",
    };

    // DataGrid baseline geometry/colors. Fluent does not customize the grid; the row height is the
    // Fluent v9 data-grid 44px medium density, with a compact dense pair. Visual Studio inherits it.
    internal static readonly DataGridTokens DataGrid = new()
    {
        SortIconSize = "1.125rem",
        SortPrioritySize = "0.625rem",
        FilterIconSize = "1.125rem",
        BoolIconSize = "1.25rem",
        BtnIconSize = "1rem",
        CloseIconSize = "1.125rem",
        ChevronSize = "1.25rem",
        DetailIconSize = "1.25rem",
        TreeToggleSize = "1.25rem",
        RowHeight = "44px",
        HeaderHeight = "44px",
        RowHeightDense = "28px",
        HeaderHeightDense = "28px",
        CompositeLabelSize = "0.6875rem",
        ResizeHandleWidth = "4px",
        FilterGroupRail = "3px",
        ColumnPickerMinWidth = "160px",
        ColumnPickerMaxHeight = "none",
        RowEditingPct = "6%",
        LoadingVeilPct = "55%",
        LoadingDim = "0.6",
    };

    // Fluent's own scrollbars are a neutral thumb on a transparent track, slightly firmer at rest than
    // M3's.
    internal static readonly ScrollbarTokens Scrollbar = new()
    {
        Width = "thin",
        Size = "8px",
        Thumb = "color-mix(in srgb, var(--flare-color-on-surface) 36%, transparent)",
        ThumbHover = "color-mix(in srgb, var(--flare-color-on-surface) 52%, transparent)",
        Track = "transparent",
        Radius = "var(--flare-shape-full)",
    };

    internal static readonly SpacingTokens Spacing = new()
    {
        S0 = "0",          // spacingHorizontalNone
        S1 = "0.125rem",   // XXS  (2px)
        S2 = "0.25rem",    // XS   (4px)
        S3 = "0.375rem",   // SNudge (6px)
        S4 = "0.5rem",     // S    (8px)
        S5 = "0.625rem",   // MNudge (10px)
        S6 = "0.75rem",    // M    (12px)
        S8 = "1rem",       // L    (16px)
        S10 = "1.25rem",   // XL   (20px)
        S12 = "1.5rem",    // XXL  (24px)
        S16 = "2rem",      // XXXL (32px)
        S20 = "2.5rem",    // extension (40px)
        S24 = "3rem",      // extension (48px)
        S32 = "4rem",      // extension (64px)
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

    // BottomNav / ColorPicker - Fluent uses the same neutral baseline as Material for these.
    internal static readonly BottomNavTokens BottomNav = new()
    {
        LabelFontWeight = "500",
        BarHeight = "5rem",
        BorderColor = "var(--flare-color-surface-variant)",
        SafeAreaPadding = "env(safe-area-inset-bottom, 0px)",
        IconSize = "1.5rem",
        IndicatorSize = "2rem",
        IndicatorWidth = "0",
        ItemGap = "var(--flare-spacing-1)",
        ItemDisabledOpacity = "1",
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

    internal static readonly AppBarTokens AppBar = new()
    {
        Height = "4rem",
        HeightDense = "3rem",
        // Fluent separates chrome surfaces with a thin stroke rather than with elevation, so the bar keeps
        // its rule where M3 drops it.
        Border = "1px solid var(--flare-color-outline-variant)",
        // The bar sits on colorNeutralBackground1, one neutral step above the canvas.
        Bg = "var(--flare-fluent-appbar-bg, var(--flare-color-surface))",
    };

    internal static readonly BreadcrumbTokens Breadcrumb = new()
    {
        LinkHoverOpacity = "0.8",
        SeparatorOpacity = "0.5",
    };

    internal static readonly DateTimePickerTokens DateTimePicker = new()
    {
        PanelMinWidth = "280px",
        DialPanelMinWidth = "320px",
        SplitPanelMinWidth = "36rem",
        PaneBasis = "14rem",
        DialPaneWidth = "16.5rem",
        TimeInputWidth = "3rem",
        PanelGap = "1rem",
    };
}
