using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.VisualStudio;

// Component token values for VisualStudioTokens.
internal static partial class VisualStudioTokensTokenData
{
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

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = VisualStudioTokensTokenBase.CurveStandard,
        EasingDecelerate = VisualStudioTokensTokenBase.CurveDecelerate,
        EasingAccelerate = VisualStudioTokensTokenBase.CurveAccelerate,
        EasingEmphasized = VisualStudioTokensTokenBase.CurveStandard,
        EasingEmphasizedDecelerate = VisualStudioTokensTokenBase.CurveDecelerate,
        EasingEmphasizedAccelerate = VisualStudioTokensTokenBase.CurveAccelerate,
        EasingSubtle = VisualStudioTokensTokenBase.CurveStandard,
        EasingSubtleDecelerate = VisualStudioTokensTokenBase.CurveDecelerate,
        EasingSubtleAccelerate = VisualStudioTokensTokenBase.CurveAccelerate,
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
        EasingSpringFast = VisualStudioTokensTokenBase.CurveStandard,
        EasingSpring = VisualStudioTokensTokenBase.CurveStandard,
        EasingSpringSlow = VisualStudioTokensTokenBase.CurveStandard,
        DurationSpringFast = "90ms",
        DurationSpring = "180ms",
        DurationSpringSlow = "360ms",

        Dialog = new()
        {
            Enter = VisualStudioTokensTokenBase.Still with { Opacity = "0", FadeDuration = "120ms", FadeEasing = VisualStudioTokensTokenBase.CurveDecelerate },
            Exit = VisualStudioTokensTokenBase.Still with { Opacity = "0", FadeDuration = "80ms", FadeEasing = VisualStudioTokensTokenBase.CurveAccelerate },
        },
        Sheet = VisualStudioTokensTokenBase.EdgeMotion,
        Menu = VisualStudioTokensTokenBase.MenuMotion,
        Popover = VisualStudioTokensTokenBase.MenuMotion,
        Tooltip = new()
        {
            Enter = VisualStudioTokensTokenBase.Still with { Delay = "400ms", Opacity = "0", FadeDelay = "400ms", FadeDuration = "80ms", FadeEasing = VisualStudioTokensTokenBase.CurveDecelerate },
            Exit = VisualStudioTokensTokenBase.Still with { Opacity = "0" },
        },
        // An info bar slides in from its edge and fades out.
        Snackbar = new()
        {
            Enter = VisualStudioTokensTokenBase.Still with { Duration = "180ms", Easing = VisualStudioTokensTokenBase.CurveDecelerate, Offset = "100%", Opacity = "0", FadeDuration = "120ms", FadeEasing = VisualStudioTokensTokenBase.CurveDecelerate },
            Exit = VisualStudioTokensTokenBase.Still with { Opacity = "0", FadeDuration = "120ms", FadeEasing = VisualStudioTokensTokenBase.CurveAccelerate },
        },
        Drawer = VisualStudioTokensTokenBase.EdgeMotion,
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

        LabelXs = VisualStudioTokensTokenBase.Typography.LabelMedium,
        LabelSm = VisualStudioTokensTokenBase.Typography.LabelLarge,
        LabelMd = VisualStudioTokensTokenBase.Typography.LabelLarge,
        LabelLg = VisualStudioTokensTokenBase.Typography.TitleMedium,
        LabelXl = VisualStudioTokensTokenBase.Typography.TitleLarge,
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
}
