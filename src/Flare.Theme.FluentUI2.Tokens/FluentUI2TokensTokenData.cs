using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

// Component token values for FluentUI2Tokens.
internal static partial class FluentUI2TokensTokenData
{
    internal static readonly ShapeTokens Shape = new()
    {
        None = "0px",
        ExtraSmall = "2px",
        Small = "4px",
        Medium = "6px",
        Large = "8px",
        ExtraLarge = "12px",
        Full = "9999px",

        // Fluent 2 holds a constant corner in every state - the fill changes, the shape does not.
        MorphDuration = "0s",
        MorphEasing = "cubic-bezier(0.1, 0.9, 0.2, 1)",
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = FluentUI2TokensTokenBase.CurveEasyEase,                               // curveEasyEase
        EasingDecelerate = FluentUI2TokensTokenBase.CurveDecelerateMid,                        // curveDecelerateMid
        EasingAccelerate = "cubic-bezier(1, 0, 1, 1)",                // curveAccelerateMid
        EasingEmphasized = "cubic-bezier(0.8, 0, 0.2, 1)",            // curveEasyEaseMax
        EasingEmphasizedDecelerate = "cubic-bezier(0.1, 0.9, 0.2, 1)", // curveDecelerateMax
        EasingEmphasizedAccelerate = "cubic-bezier(0.9, 0.1, 1, 0.2)", // curveAccelerateMax
        EasingSubtle = FluentUI2TokensTokenBase.CurveEasyEase,                                 // no gentler on-screen curve in Fluent
        EasingSubtleDecelerate = "cubic-bezier(0.33, 0, 0.1, 1)",     // curveDecelerateMin
        EasingSubtleAccelerate = FluentUI2TokensTokenBase.CurveAccelerateMin,                  // curveAccelerateMin
        EasingLinear = "linear",                                      // curveLinear
        EasingStepEnd = "steps(1, end)",
        EasingStepStart = "steps(1, start)",

        DurationStateChange = "100ms", // durationFaster
        DurationSmallMove = "200ms",   // durationNormal
        DurationEnterSmall = "250ms",  // durationGentle
        DurationEnterMedium = "300ms", // durationSlow
        DurationEnterLarge = "400ms",  // durationSlower
        DurationExitSmall = "250ms",   // Fluent leaves at the pace it arrives
        DurationExitMedium = "300ms",
        DurationExitLarge = "400ms",
        DurationCycle = "1500ms",      // Spinner rotation
        DurationCycleLong = "3000ms",  // ProgressBar indeterminate pass

        // Fluent 2 has no spring in its motion language - it moves on decelerating curves and never
        // overshoots - so the spring easings resolve to curveDecelerateMax and only the durations
        // distinguish them. A theme is entitled to answer "this design does not bounce".
        EasingSpringFast = "cubic-bezier(0.1, 0.9, 0.2, 1)",
        EasingSpring = "cubic-bezier(0.1, 0.9, 0.2, 1)",
        EasingSpringSlow = "cubic-bezier(0.1, 0.9, 0.2, 1)",
        DurationSpringFast = "150ms",  // durationFast
        DurationSpring = "200ms",      // durationNormal
        DurationSpringSlow = "300ms",  // durationSlow

        // DialogSurfaceMotion: scale from 0.85 and fade, durationGentle both ways, curveDecelerateMid in and
        // curveAccelerateMin out.
        Dialog = new()
        {
            Enter = FluentUI2TokensTokenBase.Still with { Duration = "250ms", Easing = FluentUI2TokensTokenBase.CurveDecelerateMid, Scale = "0.85", Opacity = "0", FadeDuration = "250ms", FadeEasing = FluentUI2TokensTokenBase.CurveDecelerateMid },
            Exit = FluentUI2TokensTokenBase.Still with { Duration = "250ms", Easing = FluentUI2TokensTokenBase.CurveAccelerateMin, Scale = "0.85", Opacity = "0", FadeDuration = "250ms", FadeEasing = FluentUI2TokensTokenBase.CurveAccelerateMin },
        },
        Sheet = FluentUI2TokensTokenBase.EdgeMotion,
        Menu = FluentUI2TokensTokenBase.AnchoredMotion,
        Popover = FluentUI2TokensTokenBase.AnchoredMotion,
        // Tooltip: no motion of its own - it waits showDelay (250ms) to appear and hideDelay (250ms) to go.
        Tooltip = new()
        {
            Enter = FluentUI2TokensTokenBase.Still with { Delay = "250ms", Opacity = "0", FadeDelay = "250ms" },
            Exit = FluentUI2TokensTokenBase.Still with { Delay = "250ms", Opacity = "0", FadeDelay = "250ms" },
        },
        // Toast (CollapseDelayed): the height opens over durationNormal and the content fades in over
        // durationSlower after a durationNormal stagger; leaving, it fades first and collapses after
        // durationSlower. curveEasyEase throughout.
        Snackbar = new()
        {
            Enter = FluentUI2TokensTokenBase.Still with { Duration = "200ms", Easing = FluentUI2TokensTokenBase.CurveEasyEase, Opacity = "0", Reveal = "0%", FadeDelay = "200ms", FadeDuration = "400ms", FadeEasing = FluentUI2TokensTokenBase.CurveEasyEase },
            Exit = FluentUI2TokensTokenBase.Still with { Delay = "400ms", Duration = "200ms", Easing = FluentUI2TokensTokenBase.CurveEasyEase, Opacity = "0", Reveal = "0%", FadeDuration = "400ms", FadeEasing = FluentUI2TokensTokenBase.CurveEasyEase },
        },
        Drawer = FluentUI2TokensTokenBase.EdgeMotion,
    };

    internal static readonly StateTokens State = new()
    {
        HoverOpacity = "0.1",
        SelectedOpacity = "0.12",
        FocusOpacity = "0.1",
        PressedOpacity = "0.12", // F2: pressed - the darkest (darker than hover 0.10)
        DraggedOpacity = "0.1",
        DisabledOpacity = "0.4",
        DisabledContainerOpacity = "0.1",
        // Foundation: currentColor wash at each state's opacity (identical to today). A later pass switches
        // these to Fluent's discrete per-state fills so the button/menu/list override CSS can be dropped.
        HoverLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        FocusLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-focus-opacity) * 100%), transparent)",
        PressedLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-pressed-opacity) * 100%), transparent)",
        DraggedLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-dragged-opacity) * 100%), transparent)",
        // Fluent signals focus with a stroke, not a fill, so the hover fill must survive the pairing.
        FocusHoverLayer = "color-mix(in srgb, currentColor calc(var(--flare-state-hover-opacity) * 100%), transparent)",
        SelectedLayer = "color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-selected-opacity) * 100%), transparent)",
        SelectedHoverLayer = "color-mix(in srgb, var(--flare-color-primary) 18%, transparent)",
    };

    internal static readonly BadgeTokens Badge = new()
    {
        PaddingXXs = "0.1875rem",
        PaddingXSm = "0.1875rem",
        LabelSizeXs = "0.5625rem",
        // Fluent UI 2: square-ish badge with extra-small radius (not full pill)
        Radius = "var(--flare-shape-extra-small)",
        // The ramp, one token per size so every size is the theme's to name.
        MinWidthXs = "0.75rem",   MinWidthSm = "0.875rem",   MinWidthMd = "1rem",   MinWidthLg = "1.25rem",  MinWidthXl = "1.5rem",
        HeightXs   = "0.75rem",   HeightSm   = "0.875rem",   HeightMd   = "1rem",   HeightLg   = "1.25rem",  HeightXl   = "1.5rem",
        DotSizeXs  = "0.25rem",   DotSizeSm  = "0.3125rem",  DotSizeMd  = "0.375rem", DotSizeLg = "0.5rem",  DotSizeXl  = "0.625rem",
        Offset = "0.375rem",
    };

    internal static readonly AlertTokens Alert = new()
    {
        BodyOpacity = "0.9",
        CloseOpacity = "0.7",
        // Fluent UI 2: small radius, border visible by default
        Radius = "var(--flare-shape-small)",
        BorderWidth = "1px",
        Padding = "0.875rem 1rem",
        Gap = "0.75rem",
        // MessageBar intents: Flare's alert is the inline message bar - the intent lives in the fill,
        // the frame and the icon, while the text stays the neutral foreground.
        InfoBg = "var(--flare-fluent-messagebar-info-bg, var(--flare-color-info-container))",
        InfoColor = "var(--flare-color-on-surface)",
        InfoIconColor = "var(--flare-fluent-messagebar-info-icon, var(--flare-color-on-surface))",
        InfoBorder = "var(--flare-fluent-messagebar-info-border, var(--flare-color-info-container))",
        SuccessBg = "var(--flare-fluent-messagebar-success-bg, var(--flare-color-success-container))",
        SuccessColor = "var(--flare-color-on-surface)",
        SuccessIconColor = "var(--flare-fluent-messagebar-success-icon, var(--flare-color-on-surface))",
        SuccessBorder = "var(--flare-fluent-messagebar-success-border, var(--flare-color-success-container))",
        WarningBg = "var(--flare-fluent-messagebar-warning-bg, var(--flare-color-warning-container))",
        WarningColor = "var(--flare-color-on-surface)",
        WarningIconColor = "var(--flare-fluent-messagebar-warning-icon, var(--flare-color-on-surface))",
        WarningBorder = "var(--flare-fluent-messagebar-warning-border, var(--flare-color-warning-container))",
        ErrorBg = "var(--flare-fluent-messagebar-error-bg, var(--flare-color-error-container))",
        ErrorColor = "var(--flare-color-on-surface)",
        ErrorIconColor = "var(--flare-fluent-messagebar-error-icon, var(--flare-color-on-surface))",
        ErrorBorder = "var(--flare-fluent-messagebar-error-border, var(--flare-color-error-container))",
    };

    internal static readonly EmptyStateTokens EmptyState = new()
    {
        IconOpacity = "0.5",
        DescriptionMaxWidth = "32rem",
    };

    internal static readonly ButtonTokens Button = new()
    {
        LoadingOpacity = "0.8",
        // Fluent does not tighten a subtle button: the ladder matches the contained one.
        TextPaddingInlineXs = "0.375rem",
        TextPaddingInlineSm = "0.5rem",
        TextPaddingInlineMd = "0.75rem",
        TextPaddingInlineLg = "1rem",
        TextPaddingInlineXl = "1.25rem",
        // Redline minimum widths: the official useButtonStyles sets 64px at small and 96px at medium
        // and large. Xs and Xl are Flare extensions and take the nearest spec value.
        MinWidthXs = "4rem",   // 64px
        MinWidthSm = "4rem",   // 64px
        MinWidthMd = "6rem",   // 96px
        MinWidthLg = "6rem",   // 96px
        MinWidthXl = "6rem",   // 96px (extension)
        // Compact gaps (Gap) between text and the Microsoft icon
        GapXs = "0.125rem",        // 2px
        GapSm = "0.25rem",         // 4px
        GapMd = "0.375rem",        // 6px (guideline standard)
        GapLg = "0.5rem",          // 8px
        GapXl = "0.5rem",          // 8px

        // Container heights per the Fluent UI 2 spec. The spec defines Small (24), Medium (32) and
        // Large (40) only; Xs is not a Fluent size, so it takes the smallest control the system
        // defines and stays a denser typography/padding step rather than a smaller target.
        HeightXs = "1.5rem",     // 24px - the spec's smallest control (Small)
        HeightSm = "1.5rem",     // 24px
        HeightMd = "2rem",      // 32px (standard button)
        HeightLg = "2.5rem",     // 40px
        HeightXl = "3rem",      // 48px

        // Strict inline padding (inner spacing)
        PaddingInlineXs = "0.375rem", // 6px
        PaddingInlineSm = "0.5rem",    // 8px
        PaddingInlineMd = "0.75rem",   // 12px
        PaddingInlineLg = "1rem",      // 16px
        PaddingInlineXl = "1.25rem",  // 20px

        // Corner radii proportional to size (strict Windows 11 corners)
        RadiusXs = CornerRadiusTokens.All("var(--flare-shape-extra-small)"), // 2px
        RadiusSm = CornerRadiusTokens.All("var(--flare-shape-small)"),       // 4px
        RadiusMd = CornerRadiusTokens.All("var(--flare-shape-small)"),       // 4px
        // The official button root keeps borderRadiusMedium at every size; the 6px step was not the spec.
        RadiusLg = CornerRadiusTokens.All("var(--flare-shape-small)"),       // 4px
        RadiusXl = CornerRadiusTokens.All("var(--flare-shape-large)"),       // 8px

        // Selection is a repaint here, not a reshape: Windows keeps its corners where they are and says
        // "on" with colour. Each selected radius therefore repeats the rest radius at that size rather
        // than travelling anywhere.
        SelectedRadiusXs = "var(--flare-shape-extra-small)",
        SelectedRadiusSm = "var(--flare-shape-small)",
        SelectedRadiusMd = "var(--flare-shape-small)",
        SelectedRadiusLg = "var(--flare-shape-medium)",
        SelectedRadiusXl = "var(--flare-shape-large)",
        // Fluent's ToggleButton keeps the appearance's paint and marks the checked state per appearance.
        // The checked secondary toggle is the neutral selected pair the shared SelectedBg/SelectedColor
        // already carry (colorNeutralBackground1Selected / Foreground1Selected); the checked outline
        // toggle keeps its transparent fill and its own label, and only thickens its frame - that part
        // lives in components/button.css because the core drops an outlined frame on selection. The
        // checked filled toggle keeps the theme's brand fill: Fluent's own checked primary uses the
        // one-step darker colorBrandBackgroundSelected, which Flare's mode-aware brand ramp does not
        // expose (its dark fill is the inverted brand). Tonal and elevated are Flare extensions; the
        // tonal checked pair equals Fluent's accessible brand checked state.
        TonalSelectedBg = "var(--flare-color-primary)",
        TonalSelectedColor = "var(--flare-color-on-primary)",
        OutlinedSelectedBg = "transparent",
        OutlinedSelectedColor = "var(--flare-btn-outlined-color)",
        FilledUnselectedBg = "var(--flare-color-surface-container)",
        FilledUnselectedColor = "var(--flare-color-on-surface-variant)",
        // The tonal toggle keeps its variant's container until selected.
        TonalUnselectedBg = "var(--flare-color-secondary-container)",
        TonalUnselectedColor = "var(--flare-color-on-secondary-container)",

        // Double focus-ring behavior (inner + outer) and flat shadows
        FocusOutline = "2px solid var(--flare-fluent-focus-stroke-color, #000000)",
        FocusOutlineOffset = "1px",
        FocusShadow = "0 0 0 5px var(--flare-fluent-focus-stroke-outer, #FFFFFF)",
        FilledHoverShadow = "none",
        // Fluent repaints disabled controls in a flat palette rather than fading them: the solid variants take
        // the disabled fill, every variant the disabled foreground, the outlined one the disabled stroke.
        DisabledOpacity = "1",
        DisabledRepaint = "100%",
        DisabledContainer = "var(--flare-fluent-disabled-bg, #F0F0F0)",
        DisabledContent = "var(--flare-fluent-disabled-fg, #BDBDBD)",
        DisabledStroke = "var(--flare-fluent-disabled-border, #E0E0E0)",

        // The ordinary button is Fluent's Secondary appearance: a neutral fill with a neutral stroke,
        // not the brand primary. A Color on the button still wins through --fc-main.
        DefaultContainer = "var(--flare-color-surface)",
        DefaultContent = "var(--flare-color-on-surface)",
        DefaultBorderColor = "var(--flare-color-outline)",
        // Official secondary button: colorNeutralStroke1Hover / colorNeutralStroke1Pressed firm up
        // the stroke on hover and press. As component tokens a derived theme that repaints the
        // ordinary button keeps its own stroke instead of inheriting the neutral one.
        DefaultHoverBorderColor = "var(--flare-fluent-stroke-hover)",
        DefaultPressedBorderColor = "var(--flare-fluent-stroke-pressed)",
        DefaultHoverShadow = "none",
        // Explicit Text without a Color is the Subtle appearance: a neutral label, not the brand.
        TextContent = "var(--flare-color-on-surface-variant)",

        // Compact Fluent icons (no MD3 gigantism at L/XL). The official sizes are 20px at small and
        // medium and 24px at large; small used to draw 16.
        IconSizeXs = "1rem",     // 16px (extension)
        IconSizeSm = "1.25rem",  // 20px
        IconSizeMd = "1.25rem",  // 20px
        IconSizeLg = "1.5rem",   // 24px
        IconSizeXl = "1.5rem",   // 24px (extension)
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

        // The official styles keep the icon-side padding equal to the label side and only change the
        // vertical padding when an icon is present, so there is no optical tuck here.
        IconInset = "0",
        TextIconInset = "0",
        OutlinedColor = "var(--flare-color-on-surface-variant)",
        OutlinedBorderColor = "var(--flare-color-outline-variant)",
        // Official outline button: colorNeutralStroke1Hover / colorNeutralStroke1Pressed on hover and press.
        OutlinedHoverBorderColor = "var(--flare-fluent-stroke-hover)",
        OutlinedPressedBorderColor = "var(--flare-fluent-stroke-pressed)",

        // Label typography: the official per-size ramp - 12/400 small, 14/600 medium, 16/600 large.
        LabelXs = FluentUI2TokensTokenBase.Typography.LabelLarge,
        LabelSm = FluentUI2TokensTokenBase.Typography.BodySmall,
        LabelMd = FluentUI2TokensTokenBase.Typography.LabelLarge,
        LabelLg = FluentUI2TokensTokenBase.Typography.TitleLarge,
        LabelXl = FluentUI2TokensTokenBase.Typography.TitleLarge,
    };

    // Connected (Fluent's segmented look): touching segments, 1px overlap collapsing the shared border,
    // small rounded ends, flat interior corners. Standard is Fluent's toolbar shape - separate buttons a
    // spacing step apart, each keeping the 4px corner the button already has, which is why the group
    // says nothing about corners here.
    // Fluent groups its buttons at one rhythm regardless of size, and its connected group is a single
    // rounded rectangle whose segments share a hairline seam: square inside, softened only at the two
    // ends. Neither a press nor a selection reshapes anything - Fluent signals both by repainting - so
    // the pressed and selected corners are pointed back at the shape the segment already has.
    internal static readonly ButtonGroupTokens ButtonGroup = new()
    {
        ConnectedGap = "0",
        ConnectedOverlap = "-1px",
        ConnectedSelectedRadius = "0",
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

    internal static readonly SplitButtonTokens SplitButton = new()
    {
        Gap = "1px", // Thin 1px Microsoft seam between the two parts

        // Fluent: fixed-width trigger 24dp (not square), no inline padding needed
        TriggerWidthXs = "1.5rem",
        TriggerWidthSm = "1.5rem",
        TriggerWidthMd = "1.5rem",
        TriggerWidthLg = "1.5rem",
        TriggerWidthXl = "1.5rem",

        // Fluent: 12px chevron at small and medium; the large step (and the Xl extension) uses 16px.
        CaretSizeXs = "0.75rem",
        CaretSizeSm = "0.75rem",
        CaretSizeMd = "0.75rem",
        CaretSizeLg = "1rem",
        CaretSizeXl = "1rem",

        // Main: outer LEFT edges = Button radius (passthrough), inner joints - sharp 0 (Fluent)
        MainRadiusXs = new() { TopLeft = "var(--flare-btn-radius-xs-top-left)", BottomLeft = "var(--flare-btn-radius-xs-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusSm = new() { TopLeft = "var(--flare-btn-radius-sm-top-left)", BottomLeft = "var(--flare-btn-radius-sm-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusMd = new() { TopLeft = "var(--flare-btn-radius-md-top-left)", BottomLeft = "var(--flare-btn-radius-md-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusLg = new() { TopLeft = "var(--flare-btn-radius-lg-top-left)", BottomLeft = "var(--flare-btn-radius-lg-bottom-left)", TopRight = "0px", BottomRight = "0px" },
        MainRadiusXl = new() { TopLeft = "var(--flare-btn-radius-xl-top-left)", BottomLeft = "var(--flare-btn-radius-xl-bottom-left)", TopRight = "0px", BottomRight = "0px" },

        // Trigger: inner joints - sharp 0, outer RIGHT edges = Button radius (passthrough)
        TriggerRadiusXs = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-xs-top-right)", BottomRight = "var(--flare-btn-radius-xs-bottom-right)" },
        TriggerRadiusSm = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-sm-top-right)", BottomRight = "var(--flare-btn-radius-sm-bottom-right)" },
        TriggerRadiusMd = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-md-top-right)", BottomRight = "var(--flare-btn-radius-md-bottom-right)" },
        TriggerRadiusLg = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-lg-top-right)", BottomRight = "var(--flare-btn-radius-lg-bottom-right)" },
        TriggerRadiusXl = new() { TopLeft = "0px", BottomLeft = "0px", TopRight = "var(--flare-btn-radius-xl-top-right)", BottomRight = "var(--flare-btn-radius-xl-bottom-right)" },
    };

    internal static readonly MenuButtonTokens MenuButton = new()
    {
        // Fluent's menu chevron is a small 12dp glyph at every size, the same one its split trigger draws.
        CaretSizeXs = "0.75rem",
        CaretSizeSm = "0.75rem",
        CaretSizeMd = "0.75rem",
        CaretSizeLg = "1rem",
        CaretSizeXl = "1rem",
    };

    // Toggle: currently = MD3 defaults (Fluent-specific sizes/shape - an open decision in the spec).
    // Fluent's segmented control: a subtle rounded rectangle around segments that are ordinary buttons.
    internal static readonly ToggleButtonTokens ToggleButton = new()
    {
        GroupRadius = "var(--flare-shape-small)",
        GroupRadiusVertical = "var(--flare-shape-small)",
    };
}
