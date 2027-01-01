using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.Aero;

// Component token values for AeroTokens.
internal static partial class AeroTokensTokenData
{
    // Square-ish "chrome" geometry - the gentle 2-3px rounding of Aero/Office controls.
    internal static readonly ShapeTokens Shape = new()
    {
        None = "0px",
        ExtraSmall = "2px",
        Small = "3px",
        Medium = "3px",
        Large = "4px",
        ExtraLarge = "6px",
        Full = "9999px",

        // Aero reacts with glow and gloss; its containers keep one shape throughout.
        MorphDuration = "0s",
        MorphEasing = "cubic-bezier(0, 0, 0, 1)",
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = AeroTokensTokenBase.CurveStandard,
        EasingDecelerate = AeroTokensTokenBase.CurveDecelerate,
        EasingAccelerate = AeroTokensTokenBase.CurveAccelerate,
        EasingEmphasized = AeroTokensTokenBase.CurveStandard,
        EasingEmphasizedDecelerate = AeroTokensTokenBase.CurveDecelerate,
        EasingEmphasizedAccelerate = AeroTokensTokenBase.CurveAccelerate,
        EasingSubtle = AeroTokensTokenBase.CurveStandard,
        EasingSubtleDecelerate = AeroTokensTokenBase.CurveDecelerate,
        EasingSubtleAccelerate = AeroTokensTokenBase.CurveAccelerate,
        EasingLinear = "linear",
        EasingStepEnd = "steps(1, end)",
        EasingStepStart = "steps(1, start)",

        DurationStateChange = "90ms",
        DurationSmallMove = "150ms",
        DurationEnterSmall = "130ms",
        DurationEnterMedium = "200ms",
        DurationEnterLarge = "280ms",
        DurationExitSmall = "90ms",
        DurationExitMedium = "130ms",
        DurationExitLarge = "200ms",
        DurationCycle = "1000ms",
        DurationCycleLong = "2000ms",

        // Aero's motion is glide and glow, not bounce, so the springs resolve to the same
        // decelerating curve as everything else and only the settling times differ.
        EasingSpringFast = AeroTokensTokenBase.CurveDecelerate,
        EasingSpring = AeroTokensTokenBase.CurveDecelerate,
        EasingSpringSlow = AeroTokensTokenBase.CurveDecelerate,
        DurationSpringFast = "150ms",
        DurationSpring = "200ms",
        DurationSpringSlow = "400ms",

        // A window of the era opens with a slight zoom and a fade, and closes the same way, faster.
        Dialog = new()
        {
            Enter = AeroTokensTokenBase.Still with { Duration = "200ms", Easing = AeroTokensTokenBase.CurveDecelerate, Scale = "0.9", Opacity = "0", FadeDuration = "200ms", FadeEasing = AeroTokensTokenBase.CurveDecelerate },
            Exit = AeroTokensTokenBase.Still with { Duration = "130ms", Easing = AeroTokensTokenBase.CurveAccelerate, Scale = "0.9", Opacity = "0", FadeDuration = "130ms", FadeEasing = AeroTokensTokenBase.CurveAccelerate },
        },
        Sheet = AeroTokensTokenBase.EdgeMotion,
        Menu = AeroTokensTokenBase.MenuMotion,
        Popover = AeroTokensTokenBase.MenuMotion,
        Tooltip = new()
        {
            Enter = AeroTokensTokenBase.Still with { Delay = "500ms", Opacity = "0", FadeDelay = "500ms", FadeDuration = "130ms", FadeEasing = AeroTokensTokenBase.CurveDecelerate },
            Exit = AeroTokensTokenBase.Still with { Opacity = "0", FadeDuration = "90ms", FadeEasing = AeroTokensTokenBase.CurveAccelerate },
        },
        // A notification balloon slides up from its edge and fades away.
        Snackbar = new()
        {
            Enter = AeroTokensTokenBase.Still with { Duration = "280ms", Easing = AeroTokensTokenBase.CurveDecelerate, Offset = "100%", Opacity = "0", FadeDuration = "200ms", FadeEasing = AeroTokensTokenBase.CurveDecelerate },
            Exit = AeroTokensTokenBase.Still with { Opacity = "0", FadeDuration = "200ms", FadeEasing = AeroTokensTokenBase.CurveAccelerate },
        },
        Drawer = AeroTokensTokenBase.EdgeMotion,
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
        // Tighter than the contained ladder at every size - the text button has no glass to balance.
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

        // Compact Win7/Office control heights. Windows 7 documents a 24x22 toolbar button and a
        // 23px command button; Xs takes the smaller documented height.
        HeightXs = "1.375rem",  // 22px - the documented toolbar button height
        HeightSm = "1.5rem",
        HeightMd = "1.75rem",   // 28px - classic toolbar button
        HeightLg = "2.25rem",
        HeightXl = "2.75rem",

        PaddingInlineXs = "0.5rem",
        PaddingInlineSm = "0.625rem",
        PaddingInlineMd = "0.875rem",
        PaddingInlineLg = "1.125rem",
        PaddingInlineXl = "1.375rem",

        // Gentle 3px corners on every size.
        RadiusXs = CornerRadiusTokens.All("var(--flare-shape-extra-small)"),
        RadiusSm = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusMd = CornerRadiusTokens.All("var(--flare-shape-small)"),
        RadiusLg = CornerRadiusTokens.All("var(--flare-shape-medium)"),
        RadiusXl = CornerRadiusTokens.All("var(--flare-shape-large)"),

        // Aero says "on" with its gloss and its tint, not by reshaping - the corners stay where the
        // rest state left them at each size.
        SelectedRadiusXs = "var(--flare-shape-extra-small)",
        SelectedRadiusSm = "var(--flare-shape-small)",
        SelectedRadiusMd = "var(--flare-shape-small)",
        SelectedRadiusLg = "var(--flare-shape-medium)",
        SelectedRadiusXl = "var(--flare-shape-large)",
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

        FocusOutline = "1px dotted var(--flare-color-on-surface)",
        FocusOutlineOffset = "-3px",
        FocusShadow = "0 0 0 2px var(--flare-aero-glow, rgba(60,127,177,0.45))",
        FilledHoverShadow = "none",
        // Fades the whole control; no repaint, so the disabled colours are never mixed in.
        DisabledOpacity = "var(--flare-state-disabled-opacity)",
        DisabledRepaint = "0%",
        DisabledContainer = "transparent",
        DisabledContent = "transparent",
        DisabledStroke = "transparent",

        IconSizeXs = "0.875rem",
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

        LabelXs = AeroTokensTokenBase.Typography.LabelMedium,
        LabelSm = AeroTokensTokenBase.Typography.LabelLarge,
        LabelMd = AeroTokensTokenBase.Typography.LabelLarge,
        LabelLg = AeroTokensTokenBase.Typography.TitleMedium,
        LabelXl = AeroTokensTokenBase.Typography.TitleLarge,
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
        // Aero draws the same small chevron on a menu button as on its split trigger.
        CaretSizeXs = "0.75rem",
        CaretSizeSm = "0.75rem",
        CaretSizeMd = "0.75rem",
        CaretSizeLg = "0.75rem",
        CaretSizeXl = "0.75rem",
    };

    // The shared-border segmented look Aero has always drawn: touching segments with a collapsed
    // 1px seam, square interior corners, and ends rounded by the theme's small shape. Stated here
    // because the Material 3 group tokens moved to the M3 button-group spec, which is not Aero's.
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

    // Aero has no segmented control; Flare's toggle group is an extension that keeps the theme's
    // command-button shape - 3px corners rather than the Material capsule - and the buttons inside it
    // read the button family for everything else.
    internal static readonly ToggleButtonTokens ToggleButton = new()
    {
        GroupRadius = "var(--flare-shape-small)",
        GroupRadiusVertical = "var(--flare-shape-small)",
    };

    internal static readonly FabTokens Fab = MaterialDesign3Tokens.Design.Fab with
    {
        RadiusSm = "var(--flare-shape-small)",
        RadiusMd = "var(--flare-shape-medium)",
        RadiusLg = "var(--flare-shape-large)",
    };

    // The selected list row, and the selected option in a selection popup, says "on" in the accent.
    internal static readonly ListTokens List = MaterialDesign3Tokens.Design.List with
    {
        ItemSelectedBg = "var(--flare-color-primary)",
        ItemSelectedColor = "var(--flare-color-on-primary)",
    };

    // Checkbox/Radio - Aero: 1px border, gentle corner, no MD3 halo.
    internal static readonly CheckboxTokens Checkbox = MaterialDesign3Tokens.Design.Checkbox with
    {
        BorderWidth = "1px",
        Radius = "var(--flare-shape-extra-small)",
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

    // AppBar - the era's command bar: compact and glossy. The gloss is painted by the scoped CSS;
    // the height is a Flare choice, because the language only says "compact".
    internal static readonly AppBarTokens AppBar = MaterialDesign3Tokens.Design.AppBar with
    {
        Height = "2.5rem",      // 40px
        HeightDense = "2rem",   // 32px
    };

    internal static readonly TabsTokens Tabs = MaterialDesign3Tokens.Design.Tabs with
    {
        // Sized by their content, as these tabs always were; the Material record states its 48dp tab.
        TabHeight = "auto",
        TabPaddingInline = "var(--flare-spacing-10)",
        // The compact 16px glyph of the era, against the 12px label this theme uses.
        IconSize = "1rem",
    };
}
