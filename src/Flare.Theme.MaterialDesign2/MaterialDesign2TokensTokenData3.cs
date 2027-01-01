using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

// Component token values for MaterialDesign2Tokens.
internal static partial class MaterialDesign2TokensTokenData
{
    // MD2 slider: thin 4px rail with a round 20dp thumb (no MD3 Expressive bar handle).
    internal static readonly SliderTokens Slider = new()
    {
        // Size ramp: track 16/24/40/56/96dp, handle 44/44/52/68/108dp, track shape 8/8/12/16/28dp.
        TrackHeightXs = "4px",
        TrackHeightSm = "4px",
        TrackHeightMd = "4px",
        TrackHeightLg = "4px",
        TrackHeightXl = "4px",
        TrackRadiusXs = "9999px",
        TrackRadiusSm = "9999px",
        TrackRadiusMd = "9999px",
        TrackRadiusLg = "9999px",
        TrackRadiusXl = "9999px",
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
        HandleClipPath = "none",
        HandleBorderWidth = "0",
        // Follow the per-instance Color: --fc-main is the local accent, falling back to the role.
        HandleFill = "var(--flare-color-primary)",
        InactiveColor = "color-mix(in srgb, var(--flare-color-primary) 24%, transparent)",
        StateLayerSize = "40px",
        StateHoverOpacity = "0.08",
        FocusOutline = "none",
        FocusOutlineOffset = "0px",
        ActiveTextWeight = "500",
        StopColor = "var(--flare-color-primary)",
        StopSize = "4px",
    };

    // DataGrid baseline geometry/colors, plus the Material 2 data-table row and header heights
    // (52/56dp from the data-table spec).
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
        CompositeLabelSize = "0.6875rem",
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
        OtherMonthOpacity = "0.3",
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
        // Page buttons are controls, so they take the M2 button ladder: 28/32/36/44/52.
        SizeXs = "1.75rem",
        SizeSm = "2rem",
        SizeMd = "2.25rem",
        SizeLg = "2.75rem",
        SizeXl = "3.25rem",
    };

    // The Material 2 switch is a thin track with a thumb RIDING OVER it, not a thumb tucked inside a
    // pill: the published redline gives one 20dp thumb and a 36dp overall width, and the thumb is
    // what sets the height. Material 3's 52x32 track with a thumb inside is the shape this theme was
    // wearing. The track is the overall width less the thumb's overhang at each end, and 14dp tall -
    // the two numbers the drawing implies but does not print.
    // Switch (MD3 baseline geometry: 52x32 track, 24 thumb, elevation-1 lift). Carried explicitly
    // now that the core record ships no defaults.
    internal static readonly SwitchTokens Switch = new()
    {
        // Per-size ramp; the xs/sm/lg/xl steps were literals in switch.css, md is this theme's value.
        TrackWidthXs = "1.75rem", TrackWidthSm = "1.9375rem", TrackWidthMd = "34px", TrackWidthLg = "2.625rem", TrackWidthXl = "3.0625rem",
        TrackHeightXs = "0.5rem", TrackHeightSm = "0.6875rem", TrackHeightMd = "14px", TrackHeightLg = "1.0625rem", TrackHeightXl = "1.25rem",
        TrackOffBg = "color-mix(in srgb, var(--flare-color-on-surface) 38%, transparent)",
        TrackOnBg = "color-mix(in srgb, var(--fc-main, var(--flare-color-primary)) 54%, transparent)",
        TrackBorder = "none",
        ThumbOffSizeXs = "1rem", ThumbOffSizeSm = "1.125rem", ThumbOffSizeMd = "20px", ThumbOffSizeLg = "1.5rem", ThumbOffSizeXl = "1.75rem",
        ThumbOnSizeXs = "1rem", ThumbOnSizeSm = "1.125rem", ThumbOnSizeMd = "20px", ThumbOnSizeLg = "1.5rem", ThumbOnSizeXl = "1.75rem",
        ThumbPressedOffSizeXs = "1rem", ThumbPressedOffSizeSm = "1.125rem", ThumbPressedOffSizeMd = "20px", ThumbPressedOffSizeLg = "1.5rem", ThumbPressedOffSizeXl = "1.75rem",
        ThumbPressedOnSizeXs = "1rem", ThumbPressedOnSizeSm = "1.125rem", ThumbPressedOnSizeMd = "20px", ThumbPressedOnSizeLg = "1.5rem", ThumbPressedOnSizeXl = "1.75rem",
        ThumbOffLeftXs = "-1px", ThumbOffLeftSm = "-1px", ThumbOffLeftMd = "-1px", ThumbOffLeftLg = "-1px", ThumbOffLeftXl = "-1px",
        ThumbOnLeftXs = "calc(100% - 15px)", ThumbOnLeftSm = "calc(100% - 17px)", ThumbOnLeftMd = "calc(100% - 19px)", ThumbOnLeftLg = "calc(100% - 23px)", ThumbOnLeftXl = "calc(100% - 27px)",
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
        AppBarHeightDense = "3rem",              // dense top app bar 48px
        ContentPadding = "1.5rem 2rem",
        DrawerRailWidth = "3.5rem",
        DrawerWidth = "256px",
        AppBarBorder = "none",
        DrawerBorder = "none",
        // The top app bar lifts 4dp off the page. At 0dp a surface-coloured bar on the white background
        // has nothing separating it from the content (elevation table: top app bar 0 or 4dp).
        AppBarShadow = "var(--flare-elevation-3)",
        // The shell's three planes, named by the theme rather than picked in core CSS. These values
        // reproduce what core chose before, so nothing moves until a theme says otherwise.
        ContentBg = "transparent",
        // No in-box language separates the drawer from the canvas by depth; they use DrawerBorder.
        DrawerShadowOffset = "0px",
        DrawerShadowBlur = "0px",
        DrawerShadowColor = "transparent",
        // The top app bar's navigation icon is a 48px icon button (12px padding around the 24px `menu`
        // icon, whose bars are 18px wide, 2px thick and 5px apart).
        AppBarToggleSize = "48px",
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
        FontWeight = "600",
    };

    internal static readonly PickerTokens Picker = new()
    {
        CalendarPanelPadding = "var(--flare-spacing-6)",
        HeaderGap = "var(--flare-spacing-4)",
        ActionHeight = "var(--flare-btn-height-md)",
        ActionPadding = "var(--flare-spacing-4) 0 0",
        ActionMargin = "var(--flare-spacing-4)",
        ActionBorder = "var(--flare-border-divider)",
        TodayBorder = "none",
        TodayWeight = "700",
        WeekNumberWidth = "1.5rem",
        RangeFieldBasis = "12rem",
        RangeCalendarMaxWidth = "20rem",
        RangeSeparatorSize = "1.25rem",
        OutsideOpacity = "0.8",
        DisabledOpacity = "0.3",
        WeekNumberOpacity = "0.7",
        PanelMinWidth = "18rem",
        PanelRadius = "var(--flare-popover-radius)",
        HeaderHeight = "2rem",
        NavIconSize = "var(--flare-btn-icon-size-sm)",
        WeekdayHeight = "1.25rem",
        WeekdayFontSize = "0.75rem",
        DaySize = "2.375rem",
        DayLayerSize = "2.25rem",
        DayFontSize = "0.875rem",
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

    // MD2's overline type style is set in capitals, so its eyebrow is too.
    internal static readonly PageHeaderTokens PageHeader = new()
    {
        Background = "transparent",
        BorderBottom = "none",
        EyebrowTextTransform = "uppercase",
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
