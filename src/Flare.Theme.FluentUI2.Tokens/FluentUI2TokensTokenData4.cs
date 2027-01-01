using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

// Component token values for FluentUI2Tokens.
internal static partial class FluentUI2TokensTokenData
{
    internal static readonly FileUploadTokens FileUpload = new()
    {
        DraggingRingWidth = "2px",
        IconSize = "2.5rem",
        ZoneMinHeight = "10rem",
        FileIconSize = "1.125rem",
        RowRadius = "var(--flare-shape-small)",
        RowActiveBg = "color-mix(in srgb, var(--flare-color-primary) 6%, transparent)",
        RowSuccessBg = "color-mix(in srgb, var(--flare-color-tertiary) 6%, transparent)",
        RowErrorBg = "color-mix(in srgb, var(--flare-color-error) 6%, transparent)",
    };

    internal static readonly FormTokens Form = new()
    {
        HorizontalColumns = "auto 1fr",
    };

    internal static readonly LayoutTokens Layout = new()
    {
        AppBarHeight = "64px",
        // The dense bar's own height; Fluent's spec has no compact app bar to read a number from, so a Fluent-native height is a separate decision.
        AppBarHeightDense = "3rem",
        ContentPadding = "1.5rem 2rem",
        DrawerRailWidth = "3.5rem",
        DrawerWidth = "260px",
        AppBarBorder = "1px solid var(--flare-color-outline-variant)",
        DrawerBorder = "1px solid var(--flare-color-outline-variant)",
        AppBarShadow = "none",
        // The shell's three planes, named by the theme rather than picked in core CSS. These values
        // reproduce what core chose before, so nothing moves until a theme says otherwise.
        ContentBg = "transparent",
        // The shell's bar region is the same background1 plane as FlareAppBar.
        AppBarBg = "var(--flare-fluent-appbar-bg, var(--flare-color-surface))",
        // No in-box language separates the drawer from the canvas by depth; they use DrawerBorder.
        DrawerShadowOffset = "0px",
        DrawerShadowBlur = "0px",
        DrawerShadowColor = "transparent",
        // Fluent's Hamburger is an icon-only medium Button - 32px square - around Navigation20Regular,
        // whose three bars are 16px wide, 1px thick and 5px apart.
        AppBarToggleSize = "32px",
        AppBarToggleGlyphWidth = "16px",
        AppBarToggleGlyphHeight = "11px",
        AppBarToggleBarThickness = "1px",
        // The Button's borderRadiusMedium (4px), not a circle.
        AppBarToggleRadius = "var(--flare-shape-small)",
    };

    internal static readonly LinkTokens Link = new()
    {
        FocusRingWidth = "2px",
        HoverOpacity = "0.8",
        DisabledOpacity = "1",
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
        HeaderHeight = "1.75rem",
        NavIconSize = "var(--flare-btn-icon-size-sm)",
        WeekdayHeight = "1.25rem",
        WeekdayFontSize = "0.75rem",
        DaySize = "2.375rem",
        DayLayerSize = "2.25rem",
        DayFontSize = "0.875rem",
    };

    internal static readonly ScrimTokens Scrim = new()
    {
        // colorBackgroundOverlay: 0.4 in the light shell, 0.5 in the dark one.
        Opacity = "var(--flare-fluent-overlay-opacity, 0.32)",
    };

    // Fluent's touch guidance is 44px, not Material's 48dp. The control keeps its drawn size and the
    // core widens the hit area to this under a coarse pointer.
    internal static readonly TouchTokens Touch = new()
    {
        TargetMin = "44px",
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

    // Fluent's motion is a short decelerated fade, not a spring, and the language has no icon overshoot in
    // it: the glyph crosses over in place, so the geometry axes stay parked and the swap is opacity only.
    internal static readonly IconTokens Icon = new()
    {
        MorphDuration = "var(--flare-motion-duration-state-change)",
        MorphEasing = "var(--flare-motion-easing-decelerate)",
        MorphScale = "1",
        MorphRotate = "0deg",
    };

    internal static readonly StripeTokens Stripe = new()
    {
    };

    internal static readonly TableTokens Table = new()
    {
        RowStateDeletedDecoration = "line-through",
    };

    internal static readonly TimePickerTokens TimePicker = new()
    {
        PanelMinWidth = "17rem",
        DialPanelMinWidth = "19rem",
        ColumnMaxHeight = "12rem",
        CellMinWidth = "3rem",
        ColumnsSepSize = "1.5rem",
        DialCenterSize = "0.5rem",
        DialHandleSize = "2.25rem",
        DialSize = "16rem",
        DialTrackWidth = "0.125rem",
        PeriodHeight = "auto",
        PeriodWidth = "auto",
        TimeFieldHeight = "auto",
        TimeFieldWidth = "5rem",
        DisplaySize = "2.75rem",
        HeadlineTracking = "0.05em",
        TimeSepSize = "2.5rem",
    };
}
