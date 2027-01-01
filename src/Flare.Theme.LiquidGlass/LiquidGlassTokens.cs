using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.LiquidGlass;

/// <summary>
/// Design tokens for the "Liquid Glass" theme - Apple's "liquid glass" look: translucent tinted
/// surfaces, the SF Pro type stack, a #007AFF accent, generous continuous corner radii (capsule
/// buttons), the green iOS switch and soft diffuse shadows. The glass material (tints, specular
/// sheen, lensing rim) lives in the scoped component CSS (wwwroot/css), driven by these tokens.
/// It deliberately avoids backdrop-filter for performance.
/// </summary>
internal class LiquidGlassTokens
{
    private const string Font = "-apple-system, BlinkMacSystemFont, 'SF Pro Text', 'SF Pro Display', 'Helvetica Neue', Arial, sans-serif";

    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("700", "2.5rem", "3rem"),
        DisplayMedium = T("700", "2.125rem", "2.5rem"),
        DisplaySmall = T("700", "1.75rem", "2.125rem"),
        HeadlineLarge = T("700", "1.375rem", "1.75rem"),
        HeadlineMedium = T("600", "1.25rem", "1.625rem"),
        HeadlineSmall = T("600", "1.0625rem", "1.375rem"),
        TitleLarge = T("600", "1rem", "1.3125rem"),
        TitleMedium = T("600", "0.9375rem", "1.25rem"),
        TitleSmall = T("600", "0.8125rem", "1.0625rem"),
        BodyLarge = T("400", "0.9375rem", "1.3125rem"),
        BodyMedium = T("400", "0.875rem", "1.1875rem"),
        BodySmall = T("400", "0.8125rem", "1.0625rem"),
        LabelLarge = T("600", "0.9375rem", "1.25rem"),
        LabelMedium = T("600", "0.8125rem", "1.0625rem"),
        LabelSmall = T("500", "0.75rem", "1rem"),
    };

    // Continuous, generously rounded corners - the iOS look.
    internal static readonly ShapeTokens Shape = new()
    {
        None = "0px",
        ExtraSmall = "6px",
        Small = "10px",
        Medium = "14px",
        Large = "20px",
        ExtraLarge = "28px",
        Full = "9999px",

        // The glass responds through blur and highlight rather than by reshaping its corners.
        MorphDuration = "0s",
        MorphEasing = "cubic-bezier(0.34, 1.4, 0.5, 1)",
    };

    // Smooth iOS easing with a touch of spring on emphasized motion: glass arrives on the overshooting curve,
    // out of a blur, and leaves on a plain acceleration.
    private const string CurveStandard = "cubic-bezier(0.25, 0.1, 0.25, 1)";
    private const string CurveDecelerate = "cubic-bezier(0.16, 1, 0.3, 1)";
    private const string CurveAccelerate = "cubic-bezier(0.4, 0, 1, 1)";
    private const string CurveOvershoot = "cubic-bezier(0.34, 1.4, 0.5, 1)";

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

    // Menus and popovers bloom out of their anchor through a blur.
    private static readonly SurfaceMotionTokens AnchoredMotion = new()
    {
        Enter = Still with { Duration = "350ms", Easing = CurveOvershoot, Scale = "0.8", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = CurveDecelerate },
        Exit = Still with { Duration = "150ms", Easing = CurveAccelerate, Scale = "0.9", Opacity = "0", Blur = "8px", FadeDuration = "150ms", FadeEasing = CurveAccelerate },
    };

    private static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "450ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "350ms", Easing = CurveAccelerate, Offset = "100%" },
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = CurveStandard,
        EasingDecelerate = CurveDecelerate,
        EasingAccelerate = CurveAccelerate,
        EasingEmphasized = CurveOvershoot,
        EasingEmphasizedDecelerate = CurveOvershoot,
        EasingEmphasizedAccelerate = CurveAccelerate,
        EasingSubtle = CurveStandard,
        EasingSubtleDecelerate = CurveDecelerate,
        EasingSubtleAccelerate = CurveAccelerate,
        EasingLinear = "linear",
        EasingStepEnd = "steps(1, end)",
        EasingStepStart = "steps(1, start)",

        DurationStateChange = "150ms",
        DurationSmallMove = "250ms",
        DurationEnterSmall = "250ms",
        DurationEnterMedium = "350ms",
        DurationEnterLarge = "450ms",
        DurationExitSmall = "150ms",
        DurationExitMedium = "250ms",
        DurationExitLarge = "350ms",
        DurationCycle = "1000ms",
        DurationCycleLong = "2000ms",

        // This theme already overshoots on its emphasized curve - the wobble is the point of the
        // glass - so the springs stay on it rather than inventing a second bounce alongside.
        EasingSpringFast = CurveOvershoot,
        EasingSpring = CurveOvershoot,
        EasingSpringSlow = CurveOvershoot,
        DurationSpringFast = "250ms",
        DurationSpring = "350ms",
        DurationSpringSlow = "600ms",

        Dialog = new()
        {
            Enter = Still with { Duration = "350ms", Easing = CurveOvershoot, Scale = "0.9", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Duration = "250ms", Easing = CurveAccelerate, Scale = "0.95", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = CurveAccelerate },
        },
        Sheet = EdgeMotion,
        Menu = AnchoredMotion,
        Popover = AnchoredMotion,
        Tooltip = new()
        {
            Enter = Still with { Delay = "500ms", Duration = "250ms", Easing = CurveDecelerate, Scale = "0.9", Opacity = "0", FadeDelay = "500ms", FadeDuration = "250ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Opacity = "0", FadeDuration = "150ms", FadeEasing = CurveAccelerate },
        },
        Snackbar = new()
        {
            Enter = Still with { Duration = "450ms", Easing = CurveOvershoot, Offset = "100%", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = CurveDecelerate },
            Exit = Still with { Duration = "250ms", Easing = CurveAccelerate, Offset = "100%", Opacity = "0", FadeDuration = "250ms", FadeEasing = CurveAccelerate },
        },
        Drawer = EdgeMotion,
    };

    internal static readonly StateTokens State = new()
    {
        HoverOpacity = "0.06",
        SelectedOpacity = "0.12",
        FocusOpacity = "0.10",
        PressedOpacity = "0.12",
        DraggedOpacity = "0.10",
        DisabledOpacity = "0.35",
        DisabledContainerOpacity = "0.10",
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
        // Per-size ramp, one token per step.
        MinWidthXs = "0.75rem",   MinWidthSm = "0.875rem",   MinWidthMd = "1.125rem",   MinWidthLg = "1.25rem",  MinWidthXl = "1.5rem",
        HeightXs   = "0.75rem",   HeightSm   = "0.875rem",   HeightMd   = "1.125rem",   HeightLg   = "1.25rem",  HeightXl   = "1.5rem",
        DotSizeXs  = "0.25rem",   DotSizeSm  = "0.3125rem",  DotSizeMd  = "0.5rem", DotSizeLg = "0.5rem",  DotSizeXl  = "0.625rem",
        PaddingXMd = "0.3125rem",
        Offset = "0.25rem",
    };

    internal static readonly AlertTokens Alert = new()
    {
        BodyOpacity = "0.9",
        CloseOpacity = "0.7",
        Radius = "var(--flare-shape-large)",
        BorderWidth = "0px",
        Padding = "0.875rem 1rem",
        Gap = "0.75rem",
        // Material has no status roles, so the intents use the accent containers.
        InfoBg = "var(--flare-color-primary-container)",
        InfoColor = "var(--flare-color-on-primary-container)",
        InfoBorder = "var(--flare-color-primary-container)",
        SuccessBg = "var(--flare-color-secondary-container)",
        SuccessColor = "var(--flare-color-on-secondary-container)",
        SuccessBorder = "var(--flare-color-secondary-container)",
        WarningBg = "var(--flare-color-tertiary-container)",
        WarningColor = "var(--flare-color-on-tertiary-container)",
        WarningBorder = "var(--flare-color-tertiary-container)",
    };

    internal static readonly EmptyStateTokens EmptyState = new()
    {
        IconOpacity = "0.5",
        DescriptionMaxWidth = "32rem",
    };

    internal static readonly ButtonTokens Button = new()
    {
        LoadingOpacity = "0.8",
        // Tighter than the contained ladder at every size - the text button has no pane to balance.
        TextPaddingInlineXs = "0.375rem",
        TextPaddingInlineSm = "0.5rem",
        TextPaddingInlineMd = "0.75rem",
        TextPaddingInlineLg = "1rem",
        TextPaddingInlineXl = "1.25rem",
        GapXs = "0.25rem",
        GapSm = "0.3125rem",
        GapMd = "0.4375rem",
        GapLg = "0.5rem",
        GapXl = "0.5rem",

        // iOS 44pt touch target around Md.
        HeightXs = "1.75rem",
        HeightSm = "2.25rem",
        HeightMd = "2.75rem",   // 44px
        HeightLg = "3.25rem",
        HeightXl = "3.75rem",

        PaddingInlineXs = "0.75rem",
        PaddingInlineSm = "1rem",
        PaddingInlineMd = "1.25rem",
        PaddingInlineLg = "1.5rem",
        PaddingInlineXl = "1.75rem",

        // Capsule buttons (the iOS prominent-action shape).
        RadiusXs = CornerRadiusTokens.All("var(--flare-shape-full)"),
        RadiusSm = CornerRadiusTokens.All("var(--flare-shape-full)"),
        RadiusMd = CornerRadiusTokens.All("var(--flare-shape-full)"),
        RadiusLg = CornerRadiusTokens.All("var(--flare-shape-full)"),
        RadiusXl = CornerRadiusTokens.All("var(--flare-shape-full)"),

        // Everything in this language is a lozenge, selected included: the state reads through the
        // brighter glass rather than through a corner that moved.
        SelectedRadiusXs = "var(--flare-shape-full)",
        SelectedRadiusSm = "var(--flare-shape-full)",
        SelectedRadiusMd = "var(--flare-shape-full)",
        SelectedRadiusLg = "var(--flare-shape-full)",
        SelectedRadiusXl = "var(--flare-shape-full)",
        SelectedRadiusSquare = "var(--flare-shape-full)",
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

        FocusOutline = "none",
        FocusOutlineOffset = "0px",
        FocusShadow = "0 0 0 4px var(--flare-liquid-glow, rgba(0,122,255,0.35))",
        FilledHoverShadow = "none",
        // Fades the whole control; no repaint, so the disabled colours are never mixed in.
        DisabledOpacity = "var(--flare-state-disabled-opacity)",
        DisabledRepaint = "0%",
        DisabledContainer = "transparent",
        DisabledContent = "transparent",
        DisabledStroke = "transparent",

        IconSizeXs = "1rem",
        IconSizeSm = "1.125rem",
        IconSizeMd = "1.25rem",
        IconSizeLg = "1.375rem",
        IconSizeXl = "1.5rem",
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
        LabelLg = Typography.TitleLarge,
        LabelXl = Typography.HeadlineSmall,
    };

    internal static readonly SplitButtonTokens SplitButton = new()
    {
        Gap = "2px",
        TriggerWidthXs = "2rem",
        TriggerWidthSm = "2rem",
        TriggerWidthMd = "2rem",
        TriggerWidthLg = "2rem",
        TriggerWidthXl = "2rem",
        CaretSizeXs = "0.875rem",
        CaretSizeSm = "0.875rem",
        CaretSizeMd = "1rem",
        CaretSizeLg = "1rem",
        CaretSizeXl = "1rem",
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
        // The glass chevron matches the split trigger: a touch smaller than a button icon.
        CaretSizeXs = "0.875rem",
        CaretSizeSm = "0.875rem",
        CaretSizeMd = "1rem",
        CaretSizeLg = "1rem",
        CaretSizeXl = "1rem",
    };

    // The shared-border segmented look this theme has always drawn: touching segments with a collapsed
    // 1px seam, square interior corners, and ends rounded by the theme's small shape. Stated here
    // because the Material 3 group tokens moved to the M3 button-group spec, which is not this theme's.
    internal static readonly ButtonGroupTokens ButtonGroup = new()
    {
        ConnectedGap = "0",
        ConnectedOverlap = "-1px",
        ConnectedOuterRadius = "var(--flare-shape-small)",
        ConnectedSelectedRadius = "var(--flare-shape-small)",
        ConnectedInnerRadiusXs = "0",
        ConnectedInnerRadiusSm = "0",
        ConnectedInnerRadiusMd = "0",
        ConnectedInnerRadiusLg = "0",
        ConnectedInnerRadiusXl = "0",
        ConnectedPressedRadiusXs = "0",
        ConnectedPressedRadiusSm = "0",
        ConnectedPressedRadiusMd = "0",
        ConnectedPressedRadiusLg = "0",
        ConnectedPressedRadiusXl = "0",
        ZActive = "1",
    };

    // The mapping table's segmented control is the connected FlareButtonGroup; FlareToggleGroup is
    // Flare's own framed control and keeps the glass capsule at both axes - a vertical group with the
    // Material medium corner would be the only square-edged pill in a theme whose buttons are capsules.
    internal static readonly ToggleButtonTokens ToggleButton = new()
    {
        GroupRadius = "var(--flare-shape-full)",
        GroupRadiusVertical = "var(--flare-shape-full)",
    };

    // FAB - fully round / pill: a circle at every square step and a capsule when extended, the same
    // shape language the theme gives its buttons.
    internal static readonly FabTokens Fab = MaterialDesign3Tokens.Design.Fab with
    {
        RadiusSm = "var(--flare-shape-full)",
        RadiusMd = "var(--flare-shape-full)",
        RadiusLg = "var(--flare-shape-full)",
    };

    // The selected row and the selected option in a popup take the accent tint of the theme.
    internal static readonly ListTokens List = MaterialDesign3Tokens.Design.List with
    {
        ItemSelectedBg = "var(--flare-state-selected-layer)",
        ItemSelectedColor = "var(--flare-color-primary)",
    };

    internal static readonly MenuTokens Menu = MaterialDesign3Tokens.Design.Menu with
    {
        // This panel keeps its own lift and a 2dp inset; the Material record states the baseline menu's.
        PanelShadow = "var(--flare-elevation-3)",
        PanelPaddingInline = "0.125rem",
        PanelPaddingBlock = "0.125rem",
    };

    internal static readonly CheckboxTokens Checkbox = MaterialDesign3Tokens.Design.Checkbox with
    {
        BorderWidth = "1.5px",
        Radius = "var(--flare-shape-small)",
        StateLayerHover = "transparent",
        StateLayerHoverChecked = "transparent",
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
        // Matches the checkbox this theme derives from Material, so the family stays consistent.
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };

    internal static readonly ChipTokens Chip = new() { BorderColor = "var(--flare-color-outline)", LabelWeight = "inherit", LabelSpacing = "normal", Height = "2rem", IconSizeXs = "0.875rem", IconSizeSm = "1rem", IconSizeMd = "1.125rem", IconSizeLg = "1.25rem", IconSizeXl = "1.5rem", AvatarSizeXs = "1rem", AvatarSizeSm = "1.125rem", AvatarSizeMd = "1.5rem", AvatarSizeLg = "1.875rem", AvatarSizeXl = "2.25rem" };
    internal static readonly TabsTokens Tabs = MaterialDesign3Tokens.Design.Tabs with
    {
        // Sized by their content, as these tabs always were; the Material record states its 48dp tab.
        TabHeight = "auto",
        TabPaddingInline = "var(--flare-spacing-10)",
    };

    // The iconic green iOS switch: gray off track, green on track, white circular thumb (same size on/off).
    internal static readonly SwitchTokens Switch = MaterialDesign3Tokens.Design.Switch with
    {
        // md step only (iOS pill); xs/sm/lg/xl inherited from the Material ramp.
        TrackWidthMd = "51px",
        TrackHeightMd = "31px",
        TrackOnBg = "var(--flare-color-success)",
        TrackBorder = "0 solid transparent",
        ThumbOffSizeMd = "27px",
        ThumbOnSizeMd = "27px",
        ThumbPressedOffSizeMd = "27px",
        ThumbPressedOnSizeMd = "27px",
        ThumbOffColor = "#FFFFFF",
        ThumbOnColor = "#FFFFFF",
        // The handle's resting offsets, stated here: the Material record measures them for its own
        // outlined 52x32 track, not for this borderless one.
        ThumbOffLeftXs = "0.15625rem", ThumbOffLeftSm = "0.1875rem", ThumbOffLeftMd = "0.25rem", ThumbOffLeftLg = "0.3125rem", ThumbOffLeftXl = "0.375rem",
        ThumbOnLeftXs = "calc(100% - 1.1875rem)", ThumbOnLeftSm = "calc(100% - 1.375rem)", ThumbOnLeftMd = "calc(100% - 1.75rem)", ThumbOnLeftLg = "calc(100% - 2.125rem)", ThumbOnLeftXl = "calc(100% - 2.5rem)",
    };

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

    /// <summary>Theme-specific extras: translucent fills + blur hooks consumed by the scoped glass CSS.</summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // Palette-facing: the glow and the frosted fills follow the palette roles by default. The
        // exact iOS values live in the LiquidGlass palettes, so the built-in look is unchanged while
        // a foreign palette recolors the glass.
        [LiquidGlassCssVars.Glow] = "color-mix(in srgb, var(--flare-color-primary) 35%, transparent)",
        [LiquidGlassCssVars.Tint] = "color-mix(in srgb, var(--flare-color-surface) 74%, transparent)",
        [LiquidGlassCssVars.TintStrong] = "color-mix(in srgb, var(--flare-color-surface) 88%, transparent)",
        [LiquidGlassCssVars.ContentTint] = "color-mix(in srgb, var(--flare-color-surface) 96%, transparent)",
        // Theme language: the specular rim/sheen and the float shadow are the glass material itself,
        // not a palette role. A palette may override them, but the default stays exact.
        [LiquidGlassCssVars.ContentSheen] = "rgba(255,255,255,0.22)",
        [LiquidGlassCssVars.Rim] = "rgba(255,255,255,0.75)",
        [LiquidGlassCssVars.RimLow] = "rgba(255,255,255,0.30)",
        [LiquidGlassCssVars.Edge] = "rgba(255,255,255,0.50)",
        [LiquidGlassCssVars.Sheen] = "rgba(255,255,255,0.55)",
        [LiquidGlassCssVars.Shadow] = "0 8px 30px rgba(0,0,0,0.12)",
        // The card's whole glass shadow: the lensing rim top and bottom plus the float. One value for
        // every card state; the typed Card elevation tokens name it so a hover or press cannot strip
        // the rim. It reads the mode-specific rim and shadow variables, so light and dark both work.
        [LiquidGlassCssVars.CardGlass] =
            "inset 0 1px 1px var(--flare-liquid-rim), inset 0 -1px 1px var(--flare-liquid-rim-low), var(--flare-liquid-shadow)",

        // Card + input backgrounds are palette-facing translucent fills; the exact iOS values live in
        // the palettes. Geometry (radius/border) moves to the typed records below.
        ["--flare-card-elevated-bg"] = "color-mix(in srgb, var(--flare-color-surface) 80%, transparent)",
        ["--flare-card-filled-bg"] = "color-mix(in srgb, var(--flare-color-surface) 80%, transparent)",
        ["--flare-card-outlined-bg"] = "color-mix(in srgb, var(--flare-color-surface) 70%, transparent)",
        ["--flare-card-tonal-bg"] = "color-mix(in srgb, var(--flare-color-surface) 70%, transparent)",
        // Input = iOS translucent gray fill (the borderless/rounded geometry is on InputTokens).
        ["--flare-input-bg"] =
            "color-mix(in srgb, var(--flare-color-on-surface-variant2) 12%, transparent)",
    };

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

    /// <summary>The complete Liquid Glass design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = MaterialDesign3Tokens.Design with
    {
        FocusRing = "2px solid var(--flare-color-primary)",
        Typography = Typography,
        Shape = Shape,
        Spacing = Spacing,
        Elevation = Elevation,
        Motion = Motion,
        State = State,
        DataGrid = MaterialDesign3Tokens.Design.DataGrid with
        {
            RowHeight = "44px",
            HeaderHeight = "44px",
            RowHeightDense = "28px",
            HeaderHeightDense = "28px",
        },
        Badge = Badge,
        Alert = Alert,
        EmptyState = EmptyState,
        Button = Button,
        ButtonGroup = ButtonGroup,
        SplitButton = SplitButton,
        MenuButton = MenuButton,
        ToggleButton = ToggleButton,
        Fab = Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        List = List,
        Menu = Menu,
        Checkbox = Checkbox,
        Radio = Radio,
        Chip = Chip,
        Tabs = Tabs,
        // Weights, label sizes and fades this theme set before the Material record moved onto its type scale.
        TableOfContents = MaterialDesign3Tokens.Design.TableOfContents with { ActiveWeight = "600" },
        Otp = MaterialDesign3Tokens.Design.Otp with { FontWeight = "600" },
        Chart = MaterialDesign3Tokens.Design.Chart with { LabelSize = "9px" },
        Calendar = MaterialDesign3Tokens.Design.Calendar with { OtherMonthOpacity = "0.3" },
        // The date and time pickers keep their own fades and headline spacing; the Material record states the spec's.
        Picker = MaterialDesign3Tokens.Design.Picker with
        {
            OutsideOpacity = "0.8", DisabledOpacity = "0.3",
            CalendarPanelPadding = "var(--flare-spacing-6)", HeaderGap = "var(--flare-spacing-4)",
            ActionHeight = "var(--flare-btn-height-md)", ActionPadding = "var(--flare-spacing-4) 0 0",
            ActionMargin = "var(--flare-spacing-4)", ActionBorder = "var(--flare-border-divider)",
            TodayBorder = "none", TodayWeight = "700",
        },
        TimePicker = MaterialDesign3Tokens.Design.TimePicker with { HeadlineTracking = "0.05em" },
        // The iOS tab bar: the glass chrome, the selected item tinted by the accent and no Material
        // pill. 64px is exactly what the shared item anatomy needs (padding 6+6, indicator 32, gap 4,
        // label 16); the safe area stays reserved beneath it.
        BottomNav = MaterialDesign3Tokens.Design.BottomNav with
        {
            BarHeight = "4rem",
            BarBg = "color-mix(in srgb, var(--flare-color-surface) 90%, transparent)",
            LabelFontWeight = "500",
            BorderColor = "var(--flare-color-surface-variant)",
            ActiveColor = "var(--flare-color-primary)",
            IndicatorBg = "none",
        },
        Switch = Switch,
        Slider = Slider,
        // Card geometry is typed; the translucent variant fills stay mode-specific in Extended.
        Card = MaterialDesign3Tokens.Design.Card with
        {
            Radius = "var(--flare-shape-large)",
            PaddingTop = "16px",
            PaddingRight = "16px",
            PaddingBottom = "16px",
            PaddingLeft = "16px",
            OutlinedBorder = "1px solid var(--flare-liquid-edge)",
            OutlinedBorderHover = "1px solid var(--flare-liquid-edge)",
            OutlinedBorderPressed = "1px solid var(--flare-liquid-edge)",
            // Every variant is the same glass material. The full rim + float sits in the state tokens
            // too, so hover and press keep the lensing instead of replacing it with a Material step.
            Elevation = "var(--flare-liquid-card-glass)",
            ElevationHover = "var(--flare-liquid-card-glass)",
            PressedElevation = "var(--flare-liquid-card-glass)",
            FilledElevation = "var(--flare-liquid-card-glass)",
            FilledElevationHover = "var(--flare-liquid-card-glass)",
            FilledPressedElevation = "var(--flare-liquid-card-glass)",
            OutlinedElevation = "var(--flare-liquid-card-glass)",
            OutlinedElevationHover = "var(--flare-liquid-card-glass)",
            OutlinedPressedElevation = "var(--flare-liquid-card-glass)",
            TonalElevation = "var(--flare-liquid-card-glass)",
            TonalElevationHover = "var(--flare-liquid-card-glass)",
            TonalPressedElevation = "var(--flare-liquid-card-glass)",
        },
        // The rich tooltip keeps its on-surface text and level 3 shadow; the Material record states the spec's.
        Tooltip = MaterialDesign3Tokens.Design.Tooltip with { RichColor = "var(--flare-color-on-surface)", RichShadow = "var(--flare-elevation-3)" },
        Input = Input,
        Progress = Progress,
        Nav = Nav,
        Pagination = Pagination,
        Dialog = MaterialDesign3Tokens.Design.Dialog with { Radius = "var(--flare-shape-extra-large)" },
        Popover = MaterialDesign3Tokens.Design.Popover with { Radius = "var(--flare-shape-large)" },
        Snackbar = MaterialDesign3Tokens.Design.Snackbar with { Radius = "var(--flare-shape-large)" },
        // The carousel is a Flare extension: a glass card surface at the theme's 20px corner. The
        // theme paints glass with gradients and rims, never backdrop-filter, so arrows keep their
        // translucent wash without a compositor pass.
        Carousel = MaterialDesign3Tokens.Design.Carousel with
        {
            Radius = "var(--flare-shape-large)",
            Background = "var(--flare-color-surface)",
            ArrowBlur = "0",
        },
        // The drawer toggle keeps the burger this theme drew before the Material record took the icon button's size.
        Layout = MaterialDesign3Tokens.Design.Layout with { AppBarToggleSize = "36px", AppBarToggleGlyphWidth = "18px", AppBarToggleGlyphHeight = "14px", AppBarToggleBarThickness = "2px" },
        // The splitter keeps the geometry and pressed colour it had before the Material record took the drag handle spec.
        Splitter = MaterialDesign3Tokens.Design.Splitter with
        {
            GutterSize = "0.5rem", GripThickness = "2px", GripLength = "1.75rem",
            Color = "var(--flare-color-surface-variant)",
            GripPressedColor = "var(--flare-splitter-grip-color)",
            GripPressedThickness = "var(--flare-splitter-grip-thickness)",
            GripPressedLength = "var(--flare-splitter-grip-length)",
            GripPressedRadius = "var(--flare-splitter-grip-radius)",
        },
        Extended = Extended,
    };

    // iOS light system colors over a soft tinted backdrop.
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#007AFF",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#D6E9FF",
        OnPrimaryContainer = "#003E80",
        Secondary = "#8E8E93",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#E9E9EB",
        OnSecondaryContainer = "#1C1C1E",
        Tertiary = "#AF52DE",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#F2E4FB",
        OnTertiaryContainer = "#4A1A6B",
        Error = "#FF3B30",
        OnError = "#FFFFFF",
        ErrorContainer = "#FFE2E0",
        OnErrorContainer = "#7A0B04",
        Success = "#34C759",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#DCF6E3",
        OnSuccessContainer = "#0A3D1B",
        Warning = "#FF9500",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFEBCC",
        OnWarningContainer = "#5C3600",
        Info = "#5AC8FA",
        OnInfo = "#00344A",
        InfoContainer = "#D4F0FB",
        OnInfoContainer = "#00344A",
        Surface = "#FFFFFF",
        OnSurface = "#1C1C1E",
        SurfaceVariant = "#F2F2F7",
        OnSurfaceVariant = "#6C6C70",
        OnSurfaceVariant2 = "#99999C",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#FBFBFD",
        SurfaceContainer = "#F2F2F7",
        SurfaceContainerHigh = "#E5E5EA",
        SurfaceContainerHighest = "#D1D1D6",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#D1D1D6",
        PrimaryFixed = "#D6E9FF",
        PrimaryFixedDim = "#0A84FF",
        OnPrimaryFixed = "#003E80",
        OnPrimaryFixedVariant = "#003E80",
        SecondaryFixed = "#E9E9EB",
        SecondaryFixedDim = "#98989D",
        OnSecondaryFixed = "#1C1C1E",
        OnSecondaryFixedVariant = "#1C1C1E",
        TertiaryFixed = "#F2E4FB",
        TertiaryFixedDim = "#BF5AF2",
        OnTertiaryFixed = "#4A1A6B",
        OnTertiaryFixedVariant = "#4A1A6B",
        Background = "#EEF1F6",
        OnBackground = "#1C1C1E",
        Outline = "#C6C6C8",
        OutlineVariant = "#E5E5EA",
        InverseSurface = "#2C2C2E",
        InverseOnSurface = "#F2F2F7",
        InversePrimary = "#9FCBFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.12)",
        ShadowPenumbra = "rgba(0,0,0,0.08)",
    };

    // iOS dark - near-black backdrop with frosted dark-gray glass.
    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#0A84FF",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#0A3866",
        OnPrimaryContainer = "#D6E9FF",
        Secondary = "#98989D",
        OnSecondary = "#1C1C1E",
        SecondaryContainer = "#2C2C2E",
        OnSecondaryContainer = "#F2F2F7",
        Tertiary = "#BF5AF2",
        OnTertiary = "#2A0A40",
        TertiaryContainer = "#43205F",
        OnTertiaryContainer = "#F2E4FB",
        Error = "#FF453A",
        OnError = "#4A0700",
        ErrorContainer = "#6E0E06",
        OnErrorContainer = "#FFE2E0",
        Success = "#30D158",
        OnSuccess = "#06330F",
        SuccessContainer = "#0C5121",
        OnSuccessContainer = "#DCF6E3",
        Warning = "#FF9F0A",
        OnWarning = "#3D2600",
        WarningContainer = "#5C3600",
        OnWarningContainer = "#FFEBCC",
        Info = "#64D2FF",
        OnInfo = "#00344A",
        InfoContainer = "#00496B",
        OnInfoContainer = "#D4F0FB",
        Surface = "#1C1C1E",
        OnSurface = "#FFFFFF",
        SurfaceVariant = "#2C2C2E",
        OnSurfaceVariant = "#AEAEB2",
        OnSurfaceVariant2 = "#7B7B7E",
        SurfaceContainerLowest = "#0B0B0C",
        SurfaceContainerLow = "#161618",
        SurfaceContainer = "#1C1C1E",
        SurfaceContainerHigh = "#2C2C2E",
        SurfaceContainerHighest = "#3A3A3C",
        SurfaceBright = "#3A3A3C",
        SurfaceDim = "#1C1C1E",
        PrimaryFixed = "#D6E9FF",
        PrimaryFixedDim = "#0A84FF",
        OnPrimaryFixed = "#003E80",
        OnPrimaryFixedVariant = "#003E80",
        SecondaryFixed = "#E9E9EB",
        SecondaryFixedDim = "#98989D",
        OnSecondaryFixed = "#1C1C1E",
        OnSecondaryFixedVariant = "#1C1C1E",
        TertiaryFixed = "#F2E4FB",
        TertiaryFixedDim = "#BF5AF2",
        OnTertiaryFixed = "#4A1A6B",
        OnTertiaryFixedVariant = "#4A1A6B",
        Background = "#000000",
        OnBackground = "#FFFFFF",
        Outline = "#48484A",
        OutlineVariant = "#38383A",
        InverseSurface = "#F2F2F7",
        InverseOnSurface = "#1C1C1E",
        InversePrimary = "#007AFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.50)",
        ShadowPenumbra = "rgba(0,0,0,0.35)",
    };

    /// <summary>Dark-mode overrides: dark frosted fills + glow.</summary>
    internal static readonly IReadOnlyDictionary<string, string> DarkExtended = BuildDarkExtended();

    private static IReadOnlyDictionary<string, string> BuildDarkExtended()
    {
        return new Dictionary<string, string>(Extended)
        {
            // Palette-facing dark fills: roles here, exact iOS values in the palettes.
            [LiquidGlassCssVars.Glow] = "color-mix(in srgb, var(--flare-color-primary) 40%, transparent)",
            [LiquidGlassCssVars.Tint] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 74%, transparent)",
            [LiquidGlassCssVars.TintStrong] =
                "color-mix(in srgb, var(--flare-color-surface-container-highest) 88%, transparent)",
            [LiquidGlassCssVars.ContentTint] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 97%, transparent)",
            // Theme language: dimmer rim/sheen and the deeper float shadow.
            [LiquidGlassCssVars.ContentSheen] = "rgba(255,255,255,0.07)",
            [LiquidGlassCssVars.Rim] = "rgba(255,255,255,0.28)",
            [LiquidGlassCssVars.RimLow] = "rgba(255,255,255,0.10)",
            [LiquidGlassCssVars.Edge] = "rgba(255,255,255,0.14)",
            [LiquidGlassCssVars.Sheen] = "rgba(255,255,255,0.16)",
            [LiquidGlassCssVars.Shadow] = "0 8px 30px rgba(0,0,0,0.45)",
            ["--flare-card-elevated-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 78%, transparent)",
            ["--flare-card-filled-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 78%, transparent)",
            ["--flare-card-outlined-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 70%, transparent)",
            ["--flare-card-tonal-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-highest) 78%, transparent)",
            ["--flare-input-bg"] =
                "color-mix(in srgb, var(--flare-color-on-surface-variant2) 24%, transparent)",
        };
    }

    private static TypeStyle T(string weight, string size, string height) =>
        new() { FontFamily = Font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = "0em" };
}
