using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.VisualStudio;

/// <summary>
/// Design tokens for the "Visual Studio 2026" theme - the modern VS shell look: neutral gray
/// surfaces layered editor/tool-window/tab-strip, Segoe UI type, tight 4px geometry, the measured
/// #9184EE accent in dark and flat shadows. The signature document-tab gap and active-tab selection
/// live in the theme-scoped CSS (wwwroot/css/components/tabs.css), driven by these tokens and the
/// `--flare-vs-chrome-*` roles.
/// </summary>
internal class VisualStudioTokens
{
    private const string Font = "'Segoe UI', 'Segoe UI Variable', -apple-system, system-ui, 'Helvetica Neue', Arial, sans-serif";

    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("600", "2.125rem", "2.75rem"),
        DisplayMedium = T("600", "1.625rem", "2.125rem"),
        DisplaySmall = T("600", "1.3125rem", "1.75rem"),
        HeadlineLarge = T("600", "1.125rem", "1.5rem"),
        HeadlineMedium = T("600", "1.0625rem", "1.4375rem"),
        HeadlineSmall = T("600", "0.9375rem", "1.3125rem"),
        TitleLarge = T("600", "0.875rem", "1.1875rem"),
        TitleMedium = T("600", "0.8125rem", "1.0625rem"),
        TitleSmall = T("600", "0.75rem", "1rem"),
        BodyLarge = T("400", "0.8125rem", "1.1875rem"),
        BodyMedium = T("400", "0.75rem", "1.0625rem"),
        BodySmall = T("400", "0.6875rem", "0.9375rem"),
        LabelLarge = T("600", "0.8125rem", "1.125rem"),
        LabelMedium = T("400", "0.75rem", "1rem"),
        LabelSmall = T("400", "0.6875rem", "0.9375rem"),
    };

    // Modern VS 2026 geometry - tight, lightly rounded 4px chrome (square-ish but not hard 0px).
    internal static readonly ShapeTokens Shape = new()
    {
        None = "0px",
        ExtraSmall = "2px",
        Small = "4px",
        Medium = "4px",
        Large = "6px",
        ExtraLarge = "8px",
        Full = "9999px",

        // IDE chrome does not move under the pointer; a control that reshapes itself would be noise.
        MorphDuration = "0s",
        MorphEasing = "cubic-bezier(0.4, 0, 0.2, 1)",
    };

    // Snappy IDE transitions: surfaces fade rather than travel, and menus close at once.
    private const string CurveStandard = "cubic-bezier(0.4, 0, 0.2, 1)";
    private const string CurveDecelerate = "cubic-bezier(0, 0, 0, 1)";
    private const string CurveAccelerate = "cubic-bezier(0.4, 0, 1, 1)";

    // A surface phase that neither moves nor fades; each family states only what it changes.
    private static readonly MotionPhaseTokens Still = new()
    {
        Delay = "0ms",
        Duration = "0ms",
        Easing = "linear",
        Offset = "0px",
        Scale = "1",
        Opacity = "1",
        Reveal = "100%",
        Blur = "0px",
        FadeDelay = "0ms",
        FadeDuration = "0ms",
        FadeEasing = "linear",
    };

    private static readonly SurfaceMotionTokens MenuMotion = new()
    {
        Enter = Still with { Opacity = "0", FadeDuration = "80ms", FadeEasing = CurveDecelerate },
        Exit = Still with { Opacity = "0" },
    };

    private static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "180ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "120ms", Easing = CurveAccelerate, Offset = "100%" },
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = CurveStandard,
        EasingDecelerate = CurveDecelerate,
        EasingAccelerate = CurveAccelerate,
        EasingEmphasized = CurveStandard,
        EasingEmphasizedDecelerate = CurveDecelerate,
        EasingEmphasizedAccelerate = CurveAccelerate,
        EasingSubtle = CurveStandard,
        EasingSubtleDecelerate = CurveDecelerate,
        EasingSubtleAccelerate = CurveAccelerate,
        EasingLinear = "linear",
        EasingStepEnd = "steps(1, end)",
        EasingStepStart = "steps(1, start)",

        DurationStateChange = "80ms",
        DurationSmallMove = "120ms",
        DurationEnterSmall = "120ms",
        DurationEnterMedium = "180ms",
        DurationEnterLarge = "260ms",
        DurationExitSmall = "80ms",
        DurationExitMedium = "120ms",
        DurationExitLarge = "180ms",
        DurationCycle = "1000ms",
        DurationCycleLong = "2000ms",

        // An IDE chrome theme wants motion to stay out of the way, so nothing here springs; the
        // durations are the short end of the ramp for the same reason.
        EasingSpringFast = CurveStandard,
        EasingSpring = CurveStandard,
        EasingSpringSlow = CurveStandard,
        DurationSpringFast = "90ms",
        DurationSpring = "180ms",
        DurationSpringSlow = "360ms",

        Dialog = new()
        {
            Enter = Still with { Opacity = "0", FadeDuration = "120ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Opacity = "0", FadeDuration = "80ms", FadeEasing = CurveAccelerate },
        },
        Sheet = EdgeMotion,
        Menu = MenuMotion,
        Popover = MenuMotion,
        Tooltip = new()
        {
            Enter = Still with { Delay = "400ms", Opacity = "0", FadeDelay = "400ms", FadeDuration = "80ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Opacity = "0" },
        },
        // An info bar slides in from its edge and fades out.
        Snackbar = new()
        {
            Enter = Still with { Duration = "180ms", Easing = CurveDecelerate, Offset = "100%", Opacity = "0", FadeDuration = "120ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Opacity = "0", FadeDuration = "120ms", FadeEasing = CurveAccelerate },
        },
        Drawer = EdgeMotion,
    };

    internal static readonly StateTokens State = new()
    {
        HoverOpacity = "0.08",
        SelectedOpacity = "0.12",
        FocusOpacity = "0.10",
        PressedOpacity = "0.14",
        DraggedOpacity = "0.10",
        DisabledOpacity = "0.4",
        DisabledContainerOpacity = "0.12",
        HoverLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        FocusLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        PressedLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-pressed-opacity) * 100%), transparent)",
        DraggedLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-dragged-opacity) * 100%), transparent)",
        // Focus outranks hover in this language, so the pair resolves to the focus wash.
        FocusHoverLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        SelectedLayer = "color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-selected-opacity) * 100%), transparent)",
        SelectedHoverLayer = "color-mix(in srgb, var(--flare-color-primary) 18%, transparent)",
    };

    internal static readonly BadgeTokens Badge = new()
    {
        PaddingXXs = "0.1875rem",
        PaddingXSm = "0.1875rem",
        LabelSizeXs = "0.5625rem",
        LabelSizeSm = "0.625rem",
        Radius = "var(--flare-shape-extra-small)",
        // Per-size ramp, one token per step.
        MinWidthXs = "0.75rem",   MinWidthSm = "0.875rem",   MinWidthMd = "1rem",   MinWidthLg = "1.25rem",  MinWidthXl = "1.5rem",
        HeightXs   = "0.75rem",   HeightSm   = "0.875rem",   HeightMd   = "1rem",   HeightLg   = "1.25rem",  HeightXl   = "1.5rem",
        DotSizeXs  = "0.25rem",   DotSizeSm  = "0.3125rem",  DotSizeMd  = "0.375rem", DotSizeLg = "0.5rem",  DotSizeXl  = "0.625rem",
        Offset = "0.375rem",
    };

    internal static readonly AlertTokens Alert = new()
    {
        BodyOpacity = "0.9",
        CloseOpacity = "0.7",
        Radius = "var(--flare-shape-small)",
        BorderWidth = "1px",
        Padding = "0.625rem 0.875rem",
        Gap = "0.625rem",
    };

    internal static readonly EmptyStateTokens EmptyState = new()
    {
        IconOpacity = "0.5",
        DescriptionMaxWidth = "32rem",
    };

    internal static readonly ButtonTokens Button = new()
    {
        LoadingOpacity = "0.8",
        // Tighter than the contained ladder at every size - a toolbar button hugs its label.
        TextPaddingInlineXs = "0.375rem",
        TextPaddingInlineSm = "0.5rem",
        TextPaddingInlineMd = "0.75rem",
        TextPaddingInlineLg = "1rem",
        TextPaddingInlineXl = "1.25rem",
        GapXs = "0.1875rem",
        GapSm = "0.25rem",
        GapMd = "0.375rem",
        GapLg = "0.5rem",
        GapXl = "0.5rem",

        // Compact VS command/toolbar button heights. The measured VS 2026 command button is a 24px
        // square carrying a 16px glyph, so Xs stops at that size.
        HeightXs = "1.5rem",  // 24px - the measured command button
        HeightSm = "1.5rem",
        HeightMd = "1.75rem",   // 28px - classic VS command button
        HeightLg = "2.25rem",
        HeightXl = "2.75rem",

        PaddingInlineXs = "0.5rem",
        PaddingInlineSm = "0.625rem",
        PaddingInlineMd = "0.875rem",
        PaddingInlineLg = "1.125rem",
        PaddingInlineXl = "1.375rem",

        // Tight 4px corners on every size - the README's "square corners" claim covers the whole ramp,
        // and the larger shape steps would read as a rounded control in an IDE chrome.
        RadiusXs = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusSm = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusMd = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusLg = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusXl = CornerRadiusTokens.All("var(--flare-shape-small)"),

        // A toggled tool-window button in Visual Studio changes colour and stays exactly where it is;
        // reshaping on selection would read as a different control appearing. Every size therefore
        // selects into the same 4px corner the ramp rests on - the larger shape steps would move the
        // Xl command away from the README's "4px corners throughout".
        SelectedRadiusXs = "var(--flare-shape-small)",
        SelectedRadiusSm = "var(--flare-shape-small)",
        SelectedRadiusMd = "var(--flare-shape-small)",
        SelectedRadiusLg = "var(--flare-shape-small)",
        SelectedRadiusXl = "var(--flare-shape-small)",
        // Selection is the accent here, whatever the variant: this language does not send each variant
        // somewhere different the way Material does, it just says "on" in the accent colour. The one
        // thing it cannot do is repeat a variant s own resting colour - a selected tonal button painted
        // secondary-container would be indistinguishable from an unselected one, which is exactly what
        // happened when these four pairs were first filled in - so every variant travels to the accent,
        // and the filled toggle starts from a neutral container rather than from the accent it ends on.
        TonalSelectedBg = "var(--flare-color-primary)",
        TonalSelectedColor = "var(--flare-color-on-primary)",
        OutlinedSelectedBg = "var(--flare-color-primary)",
        OutlinedSelectedColor = "var(--flare-color-on-primary)",
        FilledUnselectedBg = "var(--flare-color-surface-container)",
        FilledUnselectedColor = "var(--flare-color-on-surface-variant)",
        // The tonal toggle keeps its variant's container until selected.
        TonalUnselectedBg = "var(--flare-color-secondary-container)",
        TonalUnselectedColor = "var(--flare-color-on-secondary-container)",

        // A bare Filled button is a standard VS command: a neutral well on the chrome, not the accent.
        // A command that is truly primary asks for Color="Primary" and takes the accent through --fc-main.
        FilledContainer = "var(--flare-color-surface-container-high)",
        FilledContent = "var(--flare-vs-chrome-text)",
        // The ordinary button is the same neutral command well; VS has no brand-filled default.
        DefaultContainer = "var(--flare-color-surface-container-high)",
        DefaultContent = "var(--flare-vs-chrome-text)",
        DefaultBorderColor = "var(--flare-color-surface-container-high)",
        DefaultHoverShadow = "none",
        // Toolbar and menu commands are neutral chrome text; the accent belongs to primary commands.
        TextContent = "var(--flare-vs-chrome-text)",
        FocusOutline = "1px solid var(--flare-color-primary)",
        FocusOutlineOffset = "1px",
        // The measured VS 2026 focus is a single 1px accent line - no outer glow ring.
        FocusShadow = "none",
        FilledHoverShadow = "none",
        // Disabled controls repaint flat from the shell's neutral roles rather than fading: the accent,
        // a variant fill or the light Fluent fallbacks never survive into a disabled button.
        DisabledOpacity = "1",
        DisabledRepaint = "100%",
        DisabledContainer = "var(--flare-color-surface-container)",
        DisabledContent = "var(--flare-vs-chrome-text-disabled)",
        DisabledStroke = "var(--flare-vs-chrome-divider)",

        IconSizeXs = "1rem",
        IconSizeSm = "1rem",
        IconSizeMd = "1rem",
        IconSizeLg = "1.125rem",
        IconSizeXl = "1.25rem",
        // A lone glyph takes the labelled size, and the icon side is tucked by one small step.
        IconOnlyIconSizeXs = "var(--flare-btn-icon-size-xs)",
        IconOnlyIconSizeSm = "var(--flare-btn-icon-size-sm)",
        IconOnlyIconSizeMd = "var(--flare-btn-icon-size-md)",
        IconOnlyIconSizeLg = "var(--flare-btn-icon-size-lg)",
        IconOnlyIconSizeXl = "var(--flare-btn-icon-size-xl)",
        IconOnlySizeXs = "var(--flare-btn-height-xs)",
        IconOnlySizeSm = "var(--flare-btn-height-sm)",
        IconOnlySizeMd = "var(--flare-btn-height-md)",
        IconOnlySizeLg = "var(--flare-btn-height-lg)",
        IconOnlySizeXl = "var(--flare-btn-height-xl)",
        // An icon-only button rounds like a labelled one of the same size.
        IconOnlyRadiusXs = "var(--flare-btn-radius-xs-top-left)",
        IconOnlyRadiusSm = "var(--flare-btn-radius-sm-top-left)",
        IconOnlyRadiusMd = "var(--flare-btn-radius-md-top-left)",
        IconOnlyRadiusLg = "var(--flare-btn-radius-lg-top-left)",
        IconOnlyRadiusXl = "var(--flare-btn-radius-xl-top-left)",

        IconInset = "var(--flare-spacing-2)",
        TextIconInset = "var(--flare-spacing-2)",
        OutlinedColor = "var(--flare-color-on-surface-variant)",
        OutlinedBorderColor = "var(--flare-color-outline-variant)",

        LabelXs = Typography.LabelMedium,
        LabelSm = Typography.LabelLarge,
        LabelMd = Typography.LabelLarge,
        LabelLg = Typography.TitleMedium,
        LabelXl = Typography.TitleLarge,
    };

    internal static readonly SplitButtonTokens SplitButton = new()
    {
        Gap = "1px",
        TriggerWidthXs = "1.25rem",
        TriggerWidthSm = "1.25rem",
        TriggerWidthMd = "1.25rem",
        TriggerWidthLg = "1.25rem",
        TriggerWidthXl = "1.25rem",
        CaretSizeXs = "0.75rem",
        CaretSizeSm = "0.75rem",
        CaretSizeMd = "0.75rem",
        CaretSizeLg = "0.75rem",
        CaretSizeXl = "0.75rem",
        MainRadiusXs = new() { TopLeft = "var(--flare-btn-radius-xs-top-left)", BottomLeft = "var(--flare-btn-radius-xs-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusSm = new() { TopLeft = "var(--flare-btn-radius-sm-top-left)", BottomLeft = "var(--flare-btn-radius-sm-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusMd = new() { TopLeft = "var(--flare-btn-radius-md-top-left)", BottomLeft = "var(--flare-btn-radius-md-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusLg = new() { TopLeft = "var(--flare-btn-radius-lg-top-left)", BottomLeft = "var(--flare-btn-radius-lg-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusXl = new() { TopLeft = "var(--flare-btn-radius-xl-top-left)", BottomLeft = "var(--flare-btn-radius-xl-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        TriggerRadiusXs = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-xs-top-right)", BottomRight = "var(--flare-btn-radius-xs-bottom-right)" },
        TriggerRadiusSm = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-sm-top-right)", BottomRight = "var(--flare-btn-radius-sm-bottom-right)" },
        TriggerRadiusMd = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-md-top-right)", BottomRight = "var(--flare-btn-radius-md-bottom-right)" },
        TriggerRadiusLg = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-lg-top-right)", BottomRight = "var(--flare-btn-radius-lg-bottom-right)" },
        TriggerRadiusXl = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-xl-top-right)", BottomRight = "var(--flare-btn-radius-xl-bottom-right)" },
    };

    internal static readonly MenuButtonTokens MenuButton = new()
    {
        // The command-bar chevron is a small 12px glyph, the same one the split trigger draws.
        CaretSizeXs = "0.75rem",
        CaretSizeSm = "0.75rem",
        CaretSizeMd = "0.75rem",
        CaretSizeLg = "0.75rem",
        CaretSizeXl = "0.75rem",
    };

    internal static readonly ToggleButtonTokens ToggleButton = FluentUI2Tokens.Design.ToggleButton;

    // VS 2026 scrollbars: a 2px square #9D9D9D thumb on the panel surface. The bar keeps a 12px grab
    // area and the thumb widens to 8px while hovered, without changing that width. The WebKit path
    // paints it; vs-base.css keeps the standard properties at auto so Chromium (WebView2) uses it.
    internal static readonly ScrollbarTokens Scrollbar = new()
    {
        Width = "auto",
        Size = "2px",
        HitSize = "12px",
        ThumbHoverSize = "8px",
        Thumb = "#9D9D9D",
        ThumbHover = "#BDBDBD",
        Track = "var(--flare-vs-chrome-scrollbar-track)",
        Radius = "0px",
    };

    internal static readonly FabTokens Fab = FluentUI2Tokens.Design.Fab with
    {
        RadiusSm = "var(--flare-shape-small)",
        RadiusMd = "var(--flare-shape-medium)",
        RadiusLg = "var(--flare-shape-large)",
    };

    // A selected list row, and the selected option in a selection popup, wears the accent pair.
    internal static readonly ListTokens List = FluentUI2Tokens.Design.List with
    {
        ItemSelectedBg = "var(--flare-color-primary)",
        ItemSelectedColor = "var(--flare-color-on-primary)",
    };

    internal static readonly MenuTokens Menu = FluentUI2Tokens.Design.Menu with
    {
        // VS 2026 dropdowns: a #2C2C2C panel with 6px corners and a 2px inset, 22px items on a 24px
        // pitch, 4px hover pills, a 16px icon/check gutter and the measured shortcut/check/rule
        // colours. The hover fill is a scoped state-layer re-point in components/ide.css.
        PanelBg = "var(--flare-vs-chrome-menu)",
        PanelRadius = "var(--flare-shape-large)",
        PanelShadow = "var(--flare-elevation-3)",
        PanelPaddingBlock = "0.0625rem",
        PanelPaddingInline = "0.0625rem",
        ItemHeight = "1.375rem",
        ItemPaddingBlock = "0",
        ItemPaddingInline = "0.75rem",
        ItemGapBetween = "0.125rem",
        ItemGap = "0.125rem",
        ItemIconSize = "1rem",
        ItemRadius = "var(--flare-shape-small)",
        ItemRadiusEnd = "var(--flare-shape-small)",
        ItemShortcutColor = "var(--flare-vs-chrome-text-disabled)",
        ItemCheckColor = "var(--flare-vs-chrome-accent)",
        ItemFocusRingColor = "var(--flare-vs-chrome-accent)",
        ItemDisabledOpacity = "1",
        SeparatorRule = "1px solid var(--flare-vs-chrome-divider)",
        SeparatorSpacing = "0.3125rem",
    };

    // Checkbox/Radio - VS: 1px border, 4px corner, no MD3 halo, a single 1px accent focus line.
    internal static readonly CheckboxTokens Checkbox = FluentUI2Tokens.Design.Checkbox with
    {
        BorderWidth = "1px",
        Radius = "var(--flare-shape-small)",
        StateLayerHover = "transparent",
        StateLayerHoverChecked = "transparent",
        FocusOutline = "1px solid var(--flare-color-primary)",
        FocusOutlineOffset = "0",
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
        StateLayerHover = "transparent",
        StateLayerHoverChecked = "transparent",
        // Matches the checkbox this theme derives from Fluent: one 1px accent line, no outer glow.
        FocusOutline = "1px solid var(--flare-color-primary)",
        FocusOutlineOffset = "0",
        FocusShadow = "none",
        // Repaints, like its Fluent lineage.
        DisabledOpacity = "1",
    };

    internal static readonly ChipTokens Chip = new() { BorderColor = "var(--flare-color-outline)", LabelWeight = "inherit", LabelSpacing = "normal", Height = "2rem", IconSizeXs = "0.875rem", IconSizeSm = "1rem", IconSizeMd = "1.125rem", IconSizeLg = "1.25rem", IconSizeXl = "1.5rem", AvatarSizeXs = "1rem", AvatarSizeSm = "1.125rem", AvatarSizeMd = "1.5rem", AvatarSizeLg = "1.875rem", AvatarSizeXl = "2.25rem" };

    // VS 2026 document tabs: thin top accent line, neutral strip, the active tab fills with the
    // editor surface. The full document-tab look (gap, top accent, hover) is finished in the
    // theme-scoped tabs.css using these tokens.
    internal static readonly TabsTokens Tabs = new()
    {
        // Follows Fluent: 20px tab icon.
        IconSize = "1.25rem",
        ActiveWeight = "700",
        CloseOpacity = "0.6",
        ScrollShadowOpacity = "35%",
        IndicatorThickness = "2px",
        // The IDE's own tab rail is already 2dp, so a subordinate strip separates itself by dropping
        // the accent label rather than by getting thinner still.
        SecondaryIndicatorThickness = "2px",
        DividerColor = "var(--flare-color-outline-variant)",
        SelectedBg = "var(--flare-color-surface)",
        SelectedFg = "var(--flare-color-on-surface)",
        TrackBg = "var(--flare-color-surface-container)",
        // The track belongs to the segmented variants; the folder tabs keep the page behind them.
        OutlinedStripBg = "transparent",
        PillRadius = "var(--flare-shape-small)",
        TabDisabledOpacity = "1",
        ScrollDisabledOpacity = "1",
        TabHeight = "auto",
        TabMinWidth = "0",
        TabPaddingInline = "var(--flare-spacing-10)",
        // Flare's own part sizes, which no Fluent table states.
        ScrollIconSize = "1.25rem",
        CloseSize = "1.25rem",
        CloseIconSize = "1rem",
        BadgeSize = "1.25rem",
    };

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

    // Flat VS shadows; color comes from the active ColorScheme shadow vars.
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 1px 2px var(--flare-shadow-umbra), 0 0px 1px var(--flare-shadow-penumbra)",
        Level2 = "0 2px 4px var(--flare-shadow-umbra), 0 1px 2px var(--flare-shadow-penumbra)",
        Level3 = "0 4px 10px var(--flare-shadow-umbra), 0 1px 3px var(--flare-shadow-penumbra)",
        Level4 = "0 8px 18px var(--flare-shadow-umbra), 0 2px 5px var(--flare-shadow-penumbra)",
        Level5 = "0 14px 30px var(--flare-shadow-umbra), 0 4px 8px var(--flare-shadow-penumbra)",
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

    /// <summary>Theme-specific extras (VS chrome hooks consumed by the scoped CSS and by hosts).</summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // VS focus ring color used by the scoped button/input CSS.
        [VisualStudioCssVars.Focus] = "var(--flare-color-primary)",

        // The checkbox, radio and menu focus rings inherited from Fluent 2 name these, and this map
        // replaces Fluent's rather than extending it.
        [FluentCssVars.FocusStrokeColor] = "#000000",
        [FluentCssVars.FocusStrokeOuter] = "#FFFFFF",

        // Tabs - VS 2026 "flowing" document tabs, consumed by the theme-scoped tabs.css.
        [VisualStudioCssVars.TabGap] = "2px",
        [VisualStudioCssVars.TabStripBg] = "var(--flare-vs-chrome-tab-strip)",
        // Rounded top corners so the strip flows around the active/hovered tab (wrap-around).
        [VisualStudioCssVars.TabRadius] = "var(--flare-shape-large)",
        [VisualStudioCssVars.TabActiveBg] = "var(--flare-vs-chrome-tab-active)",

        // VS 2026 chrome surfaces. Light mode names the existing light scheme roles, so the palette
        // above stays valid; DarkExtended below replaces them with the measured VS 2026 values.
        [VisualStudioCssVars.ChromeTitleBar] = "var(--flare-color-surface-container-low)",
        [VisualStudioCssVars.ChromeCommandBar] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeCommandWell] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeCommandWellBorder] = "var(--flare-color-outline)",
        [VisualStudioCssVars.ChromeTabStrip] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeTabActive] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeEditor] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeBreadcrumb] = "var(--flare-color-surface-container-low)",
        [VisualStudioCssVars.ChromeBreadcrumbEdge] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeToolWindow] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeToolTab] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeField] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeBottomPanel] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeBottomTabUnderline] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeStatusBar] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeBarEdge] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeDivider] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeOutline] = "var(--flare-color-outline)",
        [VisualStudioCssVars.ChromeMenu] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeHover] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeMenuBarHover] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeAccent] = "var(--flare-color-primary)",
        [VisualStudioCssVars.ChromeText] = "var(--flare-color-on-surface)",
        [VisualStudioCssVars.ChromeTextSecondary] = "var(--flare-color-on-surface-variant)",
        [VisualStudioCssVars.ChromeTextDisabled] = "var(--flare-color-on-surface-variant2)",
        [VisualStudioCssVars.ChromeScrollbarThumb] = "var(--flare-color-on-surface-variant2)",
        [VisualStudioCssVars.ChromeScrollbarTrack] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeSearchRadius] = "var(--flare-shape-large)",

    };



    /// <summary>The complete Visual Studio 2026 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = FluentUI2Tokens.Design with
    {
        FocusRing = "1px solid var(--flare-color-primary)",
        Typography = Typography,
        Shape = Shape,
        Spacing = Spacing,
        Scrollbar = Scrollbar,
        Elevation = Elevation,
        Motion = Motion,
        State = State,
        Badge = Badge,
        Alert = Alert,
        EmptyState = EmptyState,
        Button = Button,
        ButtonGroup = FluentUI2Tokens.Design.ButtonGroup,
        SplitButton = SplitButton,
        MenuButton = MenuButton,
        ToggleButton = ToggleButton,
        Fab = Fab,
        List = List,
        Menu = Menu,
        Checkbox = Checkbox,
        Radio = Radio,
        Chip = Chip,
        Tabs = Tabs,
        Slider = Slider,
        Switch = Switch,
        Card = Card,
        Divider = Divider,
        Input = Input,
        Progress = Progress,
        Nav = Nav,
        Pagination = Pagination,
        Tree = Tree,
        // The dialog and the snackbar are tool-window panels on the measured chrome surface; the
        // Fluent record's background points at a Fluent-only variable this theme does not declare.
        Dialog = FluentUI2Tokens.Design.Dialog with { Radius = "var(--flare-shape-large)", Bg = "var(--flare-vs-chrome-tool-window)" },
        Popover = FluentUI2Tokens.Design.Popover with { Radius = "var(--flare-shape-large)", Shadow = "var(--flare-elevation-3)" },
        Snackbar = FluentUI2Tokens.Design.Snackbar with { Radius = "var(--flare-shape-small)", Bg = "var(--flare-vs-chrome-tool-window)" },
        // The carousel is a Flare extension on the tool-window chrome: a measured IDE panel with a
        // ChromeOutline frame on the arrows and the accent on the selected dot. It overrides the
        // Fluent record, whose foreground variable this theme does not declare.
        Carousel = FluentUI2Tokens.Design.Carousel with
        {
            Radius = "var(--flare-shape-large)",
            Background = "var(--flare-vs-chrome-tool-window)",
            ArrowSize = "var(--flare-spacing-16)",
            ArrowBackground = "var(--flare-vs-chrome-tool-window)",
            ArrowBackgroundHover = "var(--flare-vs-chrome-hover)",
            ArrowColor = "var(--flare-vs-chrome-text)",
            ArrowBorder = "1px solid var(--flare-vs-chrome-outline)",
            ArrowBlur = "0",
            DotsGap = "var(--flare-spacing-4)",
            DotActiveBackground = "var(--flare-color-primary)",
        },
        // The drawer toggle keeps the burger this theme drew before the Fluent record took the Hamburger's size and shape.
        Layout = FluentUI2Tokens.Design.Layout with { AppBarToggleSize = "36px", AppBarToggleGlyphWidth = "18px", AppBarToggleGlyphHeight = "14px", AppBarToggleBarThickness = "2px", AppBarToggleRadius = "var(--flare-shape-full)", AppBarBg = "var(--flare-color-surface)" },
        // The Fluent bar names a Fluent-only background variable this theme does not declare; the IDE
        // chrome sits on the surface role instead.
        AppBar = FluentUI2Tokens.Design.AppBar with { Bg = "var(--flare-color-surface)" },
        // The Fluent record darkens the pressed grip through a Fluent-only variable this theme does not
        // declare. Hover is the IDE's neutral chrome hover, not the Fluent accent wash; the resizable
        // handle reads the same token.
        Splitter = FluentUI2Tokens.Design.Splitter with
        {
            GripPressedColor = "var(--flare-splitter-grip-color)",
            HoverColor = "var(--flare-vs-chrome-hover)",
        },
        Extended = Extended,
    };

    // Visual Studio 2026 light scheme: neutral gray shell surfaces + the VS blue accent.
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#005FB8",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#CFE4FB",
        OnPrimaryContainer = "#003A70",
        Secondary = "#5A5A5A",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#E9E9EC",
        OnSecondaryContainer = "#1E1E1E",
        Tertiary = "#68217A",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#F0E0F4",
        OnTertiaryContainer = "#3B0B47",
        Error = "#C42B1C",
        OnError = "#FFFFFF",
        ErrorContainer = "#FDE7E4",
        OnErrorContainer = "#5C0A05",
        Success = "#107C10",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#DFF6DD",
        OnSuccessContainer = "#052505",
        Warning = "#9D5D00",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFF4CE",
        OnWarningContainer = "#3D2C00",
        Info = "#005FB8",
        OnInfo = "#FFFFFF",
        InfoContainer = "#D6E8FB",
        OnInfoContainer = "#003A70",
        // Editor surface = white; shell surfaces layer up in neutral gray.
        Surface = "#FFFFFF",
        OnSurface = "#1E1E1E",
        SurfaceVariant = "#EEEEF2",
        // #6B6B6B, not the measured #6E6E6E: secondary text on SurfaceVariant has to clear 4.5:1
        // (4.61 measured), and the panel header reads that pair.
        OnSurfaceVariant = "#6B6B6B",
        OnSurfaceVariant2 = "#9C9DA4",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#F5F5F7",
        SurfaceContainer = "#EEEEF2",
        SurfaceContainerHigh = "#E4E4E8",
        SurfaceContainerHighest = "#DADADE",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#DADADE",
        PrimaryFixed = "#CFE4FB",
        PrimaryFixedDim = "#3794FF",
        OnPrimaryFixed = "#003A70",
        OnPrimaryFixedVariant = "#003A70",
        SecondaryFixed = "#E9E9EC",
        SecondaryFixedDim = "#A8A8AC",
        OnSecondaryFixed = "#1E1E1E",
        OnSecondaryFixedVariant = "#1E1E1E",
        TertiaryFixed = "#F0E0F4",
        TertiaryFixedDim = "#C58FD6",
        OnTertiaryFixed = "#3B0B47",
        OnTertiaryFixedVariant = "#3B0B47",
        Background = "#F5F5F7",
        OnBackground = "#1E1E1E",
        Outline = "#CCCEDB",
        OutlineVariant = "#E4E4E8",
        InverseSurface = "#2D2D30",
        InverseOnSurface = "#F1F1F1",
        InversePrimary = "#9CCBF5",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.16)",
        ShadowPenumbra = "rgba(0,0,0,0.10)",
    };

    // Visual Studio 2026 dark scheme: measured chrome surfaces (#1C1C1C/#262626/#282828/#1E1E1E),
    // #3D3D3D separators, #454545 outlines and the #9184EE purple accent.
    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#9184EE",
        OnPrimary = "#1C1C1C",
        PrimaryContainer = "#3B3168",
        OnPrimaryContainer = "#E8E2FF",
        Secondary = "#CCCCCC",
        OnSecondary = "#1C1C1C",
        SecondaryContainer = "#3D3D3D",
        OnSecondaryContainer = "#FFFFFF",
        Tertiary = "#C58FD6",
        OnTertiary = "#3B0B47",
        TertiaryContainer = "#522463",
        OnTertiaryContainer = "#F0E0F4",
        Error = "#E8897C",
        OnError = "#4A0A03",
        ErrorContainer = "#6E1208",
        OnErrorContainer = "#FDE7E4",
        Success = "#5EC75E",
        OnSuccess = "#0B2E0B",
        SuccessContainer = "#0E5814",
        OnSuccessContainer = "#C9F4C9",
        Warning = "#E0B33C",
        OnWarning = "#3D2C00",
        WarningContainer = "#6B5300",
        OnWarningContainer = "#FFF1B3",
        Info = "#9184EE",
        OnInfo = "#1C1C1C",
        InfoContainer = "#3B3168",
        OnInfoContainer = "#E8E2FF",
        // Editor #1E1E1E; tool window #282828; command bar/tab strip #262626; menu #2C2C2C;
        // status bar #141414; title bar/menu bar #1C1C1C.
        Surface = "#1E1E1E",
        OnSurface = "#FFFFFF",
        SurfaceVariant = "#282828",
        OnSurfaceVariant = "#CCCCCC",
        OnSurfaceVariant2 = "#858585",
        SurfaceContainerLowest = "#141414",
        SurfaceContainerLow = "#262626",
        SurfaceContainer = "#2C2C2C",
        SurfaceContainerHigh = "#383838",
        SurfaceContainerHighest = "#3D3D3D",
        SurfaceBright = "#383838",
        SurfaceDim = "#1E1E1E",
        PrimaryFixed = "#CFE4FB",
        PrimaryFixedDim = "#3794FF",
        OnPrimaryFixed = "#003A70",
        OnPrimaryFixedVariant = "#003A70",
        SecondaryFixed = "#E9E9EC",
        SecondaryFixedDim = "#A8A8AC",
        OnSecondaryFixed = "#1E1E1E",
        OnSecondaryFixedVariant = "#1E1E1E",
        TertiaryFixed = "#F0E0F4",
        TertiaryFixedDim = "#C58FD6",
        OnTertiaryFixed = "#3B0B47",
        OnTertiaryFixedVariant = "#3B0B47",
        Background = "#1C1C1C",
        OnBackground = "#FFFFFF",
        Outline = "#454545",
        OutlineVariant = "#3D3D3D",
        InverseSurface = "#F1F1F1",
        InverseOnSurface = "#1C1C1C",
        InversePrimary = "#005FB8",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.45)",
        ShadowPenumbra = "rgba(0,0,0,0.30)",
    };

    /// <summary>Dark-mode override of the focus ring color and chrome surfaces.</summary>
    internal static readonly IReadOnlyDictionary<string, string> DarkExtended = BuildDarkExtended();

    private static IReadOnlyDictionary<string, string> BuildDarkExtended()
    {
        return new Dictionary<string, string>(Extended)
        {
            [FluentCssVars.FocusStrokeColor] = "#FFFFFF",
            [FluentCssVars.FocusStrokeOuter] = "#000000",
            // Measured VS 2026 dark chrome. The light map above names palette roles; these concrete
            // values are what the screenshot gives, so a host can delete its old #007ACC/#2D2D30
            // overrides and the chrome still renders the measured shell.
            [VisualStudioCssVars.ChromeTitleBar] = "#1C1C1C",
            [VisualStudioCssVars.ChromeCommandBar] = "#262626",
            [VisualStudioCssVars.ChromeCommandWell] = "#333333",
            [VisualStudioCssVars.ChromeCommandWellBorder] = "#353535",
            [VisualStudioCssVars.ChromeTabStrip] = "#262626",
            [VisualStudioCssVars.ChromeTabActive] = "#282828",
            [VisualStudioCssVars.ChromeEditor] = "#1E1E1E",
            [VisualStudioCssVars.ChromeBreadcrumb] = "#2B2B2B",
            [VisualStudioCssVars.ChromeBreadcrumbEdge] = "#2E2E2E",
            [VisualStudioCssVars.ChromeToolWindow] = "#282828",
            [VisualStudioCssVars.ChromeToolTab] = "#282828",
            [VisualStudioCssVars.ChromeField] = "#353535",
            [VisualStudioCssVars.ChromeBottomPanel] = "#1C1C1C",
            [VisualStudioCssVars.ChromeBottomTabUnderline] = "#404040",
            [VisualStudioCssVars.ChromeStatusBar] = "#141414",
            [VisualStudioCssVars.ChromeBarEdge] = "#0E0E0E",
            [VisualStudioCssVars.ChromeDivider] = "#3D3D3D",
            [VisualStudioCssVars.ChromeOutline] = "#454545",
            [VisualStudioCssVars.ChromeMenu] = "#2C2C2C",
            [VisualStudioCssVars.ChromeHover] = "#383838",
            [VisualStudioCssVars.ChromeMenuBarHover] = "#292929",
            [VisualStudioCssVars.ChromeAccent] = "#9184EE",
            [VisualStudioCssVars.ChromeText] = "#FFFFFF",
            [VisualStudioCssVars.ChromeTextSecondary] = "#CCCCCC",
            [VisualStudioCssVars.ChromeTextDisabled] = "#858585",
            [VisualStudioCssVars.ChromeScrollbarThumb] = "#9D9D9D",
            [VisualStudioCssVars.ChromeScrollbarTrack] = "#282828",
        };
    }

    private static TypeStyle T(string weight, string size, string height) =>
        new() { FontFamily = Font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = "0em" };
}
