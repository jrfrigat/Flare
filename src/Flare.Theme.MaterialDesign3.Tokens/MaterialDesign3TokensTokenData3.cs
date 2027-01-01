using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;

namespace Flare.Theme.MaterialDesign3.Tokens;

// Component token values for MaterialDesign3Tokens.
internal static partial class MaterialDesign3TokensTokenData
{
    // Splitter: an 8dp gutter - comfortable to grab without reading as a divider - carrying a 2dp grip
    // mark, tinted with the primary wash on hover the way the rest of the theme signals an active target.
    // Geometry and colours of the pane drag handle (androidx DragHandleTokens): a 24dp container around a
    // 4 x 48dp grip that widens to 12 x 52dp with a medium corner while pressed or dragged.
    internal static readonly SplitterTokens Splitter = new()
    {
        GutterSize = "24px",
        GripThickness = "4px",
        GripLength = "48px",
        // The handle has no container colour; the gap shows the panes' shared background.
        Color = "transparent",
        IconSize = "1.125rem",
        GripPressedThickness = "12px",
        GripPressedLength = "52px",
    };

    internal static readonly SliderTokens Slider = new()
    {
        // Size ramp: track 16/24/40/56/96dp, handle 44/44/52/68/108dp, track shape 8/8/12/16/28dp.
        TrackHeightXs = "1rem",
        TrackHeightSm = "1.5rem",
        TrackHeightMd = "2.5rem",
        TrackHeightLg = "3.5rem",
        TrackHeightXl = "6rem",
        TrackRadiusXs = "0.5rem",
        TrackRadiusSm = "0.5rem",
        TrackRadiusMd = "0.75rem",
        TrackRadiusLg = "1rem",
        TrackRadiusXl = "1.75rem",
        // md.comp.slider.<size>.active.handle.height reads 44/44/44/68/108dp - the handle stays the
        // same height for the first three steps and only grows for large and extra-large, which is
        // why the ramp looks flat at the bottom. Md was 3.25rem against the table's 44dp.
        HandleHeightXs = "2.75rem",  // 44dp
        HandleHeightSm = "2.75rem",  // 44dp
        HandleHeightMd = "2.75rem",  // 44dp
        HandleHeightLg = "4.25rem",  // 68dp
        HandleHeightXl = "6.75rem",  // 108dp
        // Flanking StartIcon/EndIcon ramp.
        IconSizeXs = "20px",
        IconSizeSm = "22px",
        IconSizeMd = "24px",
        IconSizeLg = "24px",
        IconSizeXl = "32px",
        Length = "12rem",
        GapRadius = "2px",
        Gap = "6px",
        HandleWidth = "4px",
        HandlePressedWidth = "2px",
        HandleClipPath = "none",
        HandleBorderWidth = "0px",
        // Follow the per-instance Color: --fc-main is the local accent, falling back to the role.
        HandleFill = "var(--fc-main, var(--flare-color-primary))",
        StateLayerSize = "40px",
        FocusOutline = "none",
        FocusOutlineOffset = "0px",
        ActiveTextWeight = "500",
        StopSize = "4px",
    };

    // DataGrid baseline geometry/colors, plus the Material data-table row and header heights
    // (52/56dp). Aero, Liquid Glass and MD3 Expressive inherit these values.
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
        RowHeight = "52px",
        HeaderHeight = "56px",
        RowHeightDense = "36px",
        HeaderHeightDense = "36px",
        ResizeHandleWidth = "4px",
        FilterGroupRail = "3px",
        ColumnPickerMinWidth = "160px",
        ColumnPickerMaxHeight = "none",
        RowEditingPct = "6%",
        LoadingVeilPct = "55%",
        LoadingDim = "0.6",
    };

    // Overlay: MD3 is the airier of the two, so a dialog keeps a full 3rem off the edge and drops to
    // 2rem on a phone, where the screen cannot spare it. A floating panel takes at most 70% of it.
    internal static readonly OverlayTokens Overlay = new()
    {
        ViewportInset = "3rem",
        ViewportInsetCompact = "2rem",
        PanelMaxBlockSize = "70dvh",
    };

    // Rating: Size = initial defers to the component size classes; empty star = outline-variant,
    // filled default = primary (the Color parameter overrides via --fc-main), hover scale 1.15.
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

    // Calendar: 400px single-month cap, 16rem month min, 32dp nav buttons, 48dp cells, 24dp day
    // circles, primary "today" marker, primary-tinted selection, 30% dimmed adjacent-month days.
    internal static readonly CalendarTokens Calendar = new()
    {
        EventPadY = "0.0625rem",
        MaxWidth = "400px",
        MonthMinWidth = "16rem",
        NavBtnSize = "2rem",
        CellMinHeight = "3rem",
        DayNumSize = "1.5rem",
        OtherMonthOpacity = "0.38", // as the date picker's days outside the month
    };

    // Tree: 24dp indent per level, 24dp expander/handle, 20dp icons, primary-tinted selection.
    internal static readonly TreeTokens Tree = new()
    {
        ToggleSize = "1.5rem",
        IconSize = "1.25rem",
    };

    // Stepper: 32dp indicator circle (2px border, 18dp icon), 2px connector (outline-variant, primary
    // when complete) at least 24dp long, 80dp per-step min width.
    internal static readonly StepperTokens Stepper = new()
    {
        FocusRingThickness = "2px",
        CircleSize = "2rem",
        CircleIconSize = "1.125rem",
        ConnectorThickness = "2px",
        ConnectorMinLength = "1.5rem",
        StepMinWidth = "5rem",
    };

    // Timeline: 20dp surface dot with a 2px accent ring, 2px outline-variant connector line in a 2rem column.
    internal static readonly TimelineTokens Timeline = new()
    {
        DotSize = "1.25rem",
        DotIconSize = "0.75rem",
        ConnectorWidth = "2rem",
    };

    // Pagination: Size = initial defers to the size classes; extra-small radius, outline-variant
    // border, primary active fill (the Color parameter overrides via --fc-main).
    internal static readonly PaginationTokens Pagination = new()
    {
        // Page buttons are controls, so they take the same Xs..Xl ladder as the buttons and fields:
        // 32/36/40/48/56.
        SizeXs = "2rem",
        SizeSm = "2.25rem",
        SizeMd = "2.5rem",
        SizeLg = "3rem",
        SizeXl = "3.5rem",
    };

    // Switch (MD3 baseline geometry: 52x32 track, 24 thumb, elevation-1 lift). Carried explicitly
    // now that the core record ships no defaults.
    internal static readonly SwitchTokens Switch = new()
    {
        // Per-size ramp; the xs/sm/lg/xl steps were literals in switch.css, md is this theme's value.
        TrackWidthXs = "2.125rem", TrackWidthSm = "2.5rem", TrackWidthMd = "52px",  TrackWidthLg = "4rem",   TrackWidthXl = "4.75rem",
        TrackHeightXs = "1.25rem", TrackHeightSm = "1.5rem", TrackHeightMd = "32px", TrackHeightLg = "2.5rem", TrackHeightXl = "3rem",
        TrackOnBg = "var(--fc-main, var(--flare-color-primary))",
        TrackBorder = "2px solid var(--flare-color-outline)",
        ThumbOffSizeXs = "0.5rem",   ThumbOffSizeSm = "0.625rem", ThumbOffSizeMd = "1rem",   ThumbOffSizeLg = "1.25rem",  ThumbOffSizeXl = "1.5rem",
        ThumbOnSizeXs = "0.9375rem", ThumbOnSizeSm = "1.125rem",  ThumbOnSizeMd = "1.5rem",  ThumbOnSizeLg = "1.875rem",  ThumbOnSizeXl = "2.25rem",
        ThumbPressedOffSizeXs = "1.0625rem", ThumbPressedOffSizeSm = "1.25rem", ThumbPressedOffSizeMd = "1.75rem", ThumbPressedOffSizeLg = "2.1875rem", ThumbPressedOffSizeXl = "2.625rem",
        ThumbPressedOnSizeXs = "1.0625rem",  ThumbPressedOnSizeSm = "1.25rem",  ThumbPressedOnSizeMd = "1.75rem",  ThumbPressedOnSizeLg = "2.1875rem",  ThumbPressedOnSizeXl = "2.625rem",
        // The handle is centred in the track height at both ends - md.comp.switch puts the 16dp handle 8dp
        // from the edge and the 24dp one 4dp - and `left` is measured inside the 2dp track outline, so
        // each offset is (track height - handle) / 2 minus that outline.
        ThumbOffLeftXs = "0.25rem", ThumbOffLeftSm = "0.3125rem", ThumbOffLeftMd = "0.375rem", ThumbOffLeftLg = "0.5rem", ThumbOffLeftXl = "0.625rem",
        ThumbOnLeftXs = "calc(100% - 0.96875rem)", ThumbOnLeftSm = "calc(100% - 1.1875rem)", ThumbOnLeftMd = "calc(100% - 1.625rem)", ThumbOnLeftLg = "calc(100% - 2.0625rem)", ThumbOnLeftXl = "calc(100% - 2.5rem)",
        IconSize = "1rem",
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
        FocusShadowOff = "0 0 0 0.75rem color-mix(in srgb, var(--flare-color-on-surface) calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        FocusShadowOn = "0 0 0 0.5rem color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        TrackHoverOffBg = "var(--flare-switch-track-off-bg)",
        TrackHoverOnBg = "var(--flare-switch-track-on-bg)",
        HoverShadowOff = "0 0 0 0.75rem color-mix(in srgb, var(--flare-color-on-surface) calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        HoverShadowOn = "0 0 0 0.5rem color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-hover-opacity) * 100%), transparent)",
    };

    // M3 has no scrollbar component, so this is read off what the language does elsewhere: an
    // interactive element at rest carries the on-surface tone at a low opacity and firms up on hover,
    // and the track stays out of the way so the surface behind it keeps its own tone.
    internal static readonly ScrollbarTokens Scrollbar = new()
    {
        Width = "thin",
        Size = "8px",
        Thumb = "color-mix(in srgb, var(--flare-color-on-surface) 28%, transparent)",
        ThumbHover = "color-mix(in srgb, var(--flare-color-on-surface) 45%, transparent)",
        Track = "transparent",
        Radius = "var(--flare-shape-full)",
    };

    internal static readonly SpacingTokens Spacing = new()
    {
        S0 = "0",
        S1 = "0.125rem",
        S2 = "0.25rem",
        S3 = "0.375rem",
        S4 = "0.5rem",
        S5 = "0.625rem",
        S6 = "0.75rem",
        S8 = "1rem",
        S10 = "1.25rem",
        S12 = "1.5rem",
        S16 = "2rem",
        S20 = "2.5rem",
        S24 = "3rem",
        S32 = "4rem",
    };

    internal static readonly AppBarTokens AppBar = new()
    {
        Height = "4rem",
        HeightDense = "3rem",
        // M3 separates the top app bar from the content by raising its container tone on scroll, and the
        // spec draws no rule under it. Elevation carries the separation here too.
        Border = "none",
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

    internal static readonly FileUploadTokens FileUpload = new()
    {
        DraggingRingWidth = "2px",
        IconSize = "2.5rem",
        ZoneMinHeight = "10rem",
        FileIconSize = "1.125rem",
    };

    internal static readonly FormTokens Form = new()
    {
        HorizontalColumns = "auto 1fr",
    };

    internal static readonly LayoutTokens Layout = new()
    {
        AppBarHeight = "64px",
        AppBarHeightDense = "3rem",              // MD3 dense top app bar = 48dp
        ContentPadding = "1.5rem 2rem",
        DrawerRailWidth = "3.5rem",
        DrawerWidth = "260px",
        AppBarBorder = "none",
        DrawerBorder = "none",
        AppBarShadow = "none",
        // The shell's three planes, named by the theme rather than picked in core CSS. These values
        // reproduce what core chose before, so nothing moves until a theme says otherwise.
        ContentBg = "transparent",
        // No in-box language separates the drawer from the canvas by depth; they use DrawerBorder.
        DrawerShadowOffset = "0px",
        DrawerShadowBlur = "0px",
        DrawerShadowColor = "transparent",
        // The navigation icon of a top app bar is a standard icon button: a 40dp container around the
        // 24dp `menu` symbol, whose bars are 18dp wide, 2dp thick and 5dp apart (y = 6, 11, 16).
        AppBarToggleSize = "40px",
        AppBarToggleGlyphWidth = "18px",
        AppBarToggleGlyphHeight = "12px",
        AppBarToggleBarThickness = "2px",
    };

    internal static readonly LinkTokens Link = new()
    {
        FocusRingWidth = "2px",
        HoverOpacity = "0.8",
    };

    internal static readonly OtpTokens Otp = new()
    {
        CellHeight = "3rem",
        CellWidth = "2.75rem",
        FocusRingWidth = "2px",
        FontSize = "1.25rem",
    };

    internal static readonly PickerTokens Picker = new()
    {
        HeaderGap = "0",
        ActionHeight = "2.5rem",
        ActionPadding = "0.5rem 0",
        ActionMargin = "0",
        ActionBorder = "none",
        TodayBorder = "1px solid var(--flare-color-primary)",
        TodayWeight = "400",
        WeekNumberWidth = "1.5rem",
        RangeFieldBasis = "12rem",
        RangeCalendarMaxWidth = "20rem",
        RangeSeparatorSize = "1.25rem",
        OutsideOpacity = "0.8", // Available adjacent-month dates must remain readable.
        WeekNumberOpacity = "0.7",
        PanelMinWidth = "22.5rem",
        HeaderHeight = "4rem",
        NavIconSize = "1.125rem",
        WeekdayHeight = "2.75rem",
        DaySize = "3rem",
        DayLayerSize = "2.5rem",
    };

    internal static readonly ScrimTokens Scrim = new()
    {
        Opacity = "0.32",
    };

    // Material asks for a 48dp minimum target; the control keeps its drawn size and the core widens
    // the hit area to this under a coarse pointer.
    internal static readonly TouchTokens Touch = new()
    {
        TargetMin = "48px",
    };

    internal static readonly ScrollTopTokens ScrollTop = new()
    {
        TopSize = "2.75rem",
    };

    internal static readonly PageHeaderTokens PageHeader = new()
    {
        Background = "transparent",
        BorderBottom = "none",
        EyebrowTextTransform = "none",
    };

    internal static readonly SkeletonTokens Skeleton = new()
    {
        PulseMinOpacity = "0.4",
        WaveOpacity = "12%",
    };

    // A glyph swap is Material's "icon transition": the outgoing symbol leaves while the incoming one
    // arrives, rather than one repainting over the other. It rides the fast spring because the travel is
    // spatial and the element is small - the same pairing the switch thumb and the checkbox tick use.
    internal static readonly IconTokens Icon = new()
    {
        MorphScale = "0.6",
        MorphRotate = "90deg",
    };

    internal static readonly StripeTokens Stripe = new()
    {
    };

    internal static readonly TableTokens Table = new()
    {
        RowStateDeletedDecoration = "line-through",
    };
}
