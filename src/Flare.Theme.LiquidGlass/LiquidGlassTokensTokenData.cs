using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.LiquidGlass;

// Component token values for LiquidGlassTokens.
internal static partial class LiquidGlassTokensTokenData
{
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

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = LiquidGlassTokensTokenBase.CurveStandard,
        EasingDecelerate = LiquidGlassTokensTokenBase.CurveDecelerate,
        EasingAccelerate = LiquidGlassTokensTokenBase.CurveAccelerate,
        EasingEmphasized = LiquidGlassTokensTokenBase.CurveOvershoot,
        EasingEmphasizedDecelerate = LiquidGlassTokensTokenBase.CurveOvershoot,
        EasingEmphasizedAccelerate = LiquidGlassTokensTokenBase.CurveAccelerate,
        EasingSubtle = LiquidGlassTokensTokenBase.CurveStandard,
        EasingSubtleDecelerate = LiquidGlassTokensTokenBase.CurveDecelerate,
        EasingSubtleAccelerate = LiquidGlassTokensTokenBase.CurveAccelerate,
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
        EasingSpringFast = LiquidGlassTokensTokenBase.CurveOvershoot,
        EasingSpring = LiquidGlassTokensTokenBase.CurveOvershoot,
        EasingSpringSlow = LiquidGlassTokensTokenBase.CurveOvershoot,
        DurationSpringFast = "250ms",
        DurationSpring = "350ms",
        DurationSpringSlow = "600ms",

        Dialog = new()
        {
            Enter = LiquidGlassTokensTokenBase.Still with { Duration = "350ms", Easing = LiquidGlassTokensTokenBase.CurveOvershoot, Scale = "0.9", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = LiquidGlassTokensTokenBase.CurveDecelerate },
            Exit = LiquidGlassTokensTokenBase.Still with { Duration = "250ms", Easing = LiquidGlassTokensTokenBase.CurveAccelerate, Scale = "0.95", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = LiquidGlassTokensTokenBase.CurveAccelerate },
        },
        Sheet = LiquidGlassTokensTokenBase.EdgeMotion,
        Menu = LiquidGlassTokensTokenBase.AnchoredMotion,
        Popover = LiquidGlassTokensTokenBase.AnchoredMotion,
        Tooltip = new()
        {
            Enter = LiquidGlassTokensTokenBase.Still with { Delay = "500ms", Duration = "250ms", Easing = LiquidGlassTokensTokenBase.CurveDecelerate, Scale = "0.9", Opacity = "0", FadeDelay = "500ms", FadeDuration = "250ms", FadeEasing = LiquidGlassTokensTokenBase.CurveDecelerate },
            Exit = LiquidGlassTokensTokenBase.Still with { Opacity = "0", FadeDuration = "150ms", FadeEasing = LiquidGlassTokensTokenBase.CurveAccelerate },
        },
        Snackbar = new()
        {
            Enter = LiquidGlassTokensTokenBase.Still with { Duration = "450ms", Easing = LiquidGlassTokensTokenBase.CurveOvershoot, Offset = "100%", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = LiquidGlassTokensTokenBase.CurveDecelerate },
            Exit = LiquidGlassTokensTokenBase.Still with { Duration = "250ms", Easing = LiquidGlassTokensTokenBase.CurveAccelerate, Offset = "100%", Opacity = "0", FadeDuration = "250ms", FadeEasing = LiquidGlassTokensTokenBase.CurveAccelerate },
        },
        Drawer = LiquidGlassTokensTokenBase.EdgeMotion,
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

        LabelXs = LiquidGlassTokensTokenBase.Typography.LabelMedium,
        LabelSm = LiquidGlassTokensTokenBase.Typography.LabelLarge,
        LabelMd = LiquidGlassTokensTokenBase.Typography.LabelLarge,
        LabelLg = LiquidGlassTokensTokenBase.Typography.TitleLarge,
        LabelXl = LiquidGlassTokensTokenBase.Typography.HeadlineSmall,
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
}
