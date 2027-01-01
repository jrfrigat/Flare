using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

/// <summary>
/// Every Material Design 2 design token: typography, shape, motion, state, elevation and each
/// component family, plus the light and dark Material 2 color schemes.
/// <para>
/// Self-contained: Material 2 predates Material 3 and shares none of its opinions - not the tonal
/// color roles, not the pill shapes, not surface-tint elevation - so it states all of its own values
/// rather than inheriting a set and overriding parts of it.
/// </para>
/// </summary>
internal static class MaterialDesign2Tokens
{

    // ---- Typography: the Material Design 2 type scale (Roboto) mapped onto Flare's 15 roles. ----
    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        // Display = H1..H3
        DisplayLarge = T("Roboto", "300", "6rem", "7rem", "-0.015625em"),       // H1 96/112 -1.5px
        DisplayMedium = T("Roboto", "300", "3.75rem", "4.5rem", "-0.008333em"), // H2 60/72 -0.5px
        DisplaySmall = T("Roboto", "400", "3rem", "3.5rem", "0em"),             // H3 48/56 0
        // Headline = H4..H6
        HeadlineLarge = T("Roboto", "400", "2.125rem", "2.625rem", "0.007353em"), // H4 34/42 0.25px
        HeadlineMedium = T("Roboto", "400", "1.5rem", "2rem", "0em"),             // H5 24/32 0
        HeadlineSmall = T("Roboto", "500", "1.25rem", "2rem", "0.0075em"),        // H6 20/32 0.15px
        // Title = Subtitle 1/2
        TitleLarge = T("Roboto", "400", "1rem", "1.75rem", "0.009375em"),   // Subtitle1 16/28 0.15px
        TitleMedium = T("Roboto", "500", "0.875rem", "1.5rem", "0.007143em"), // Subtitle2 14/24 0.1px
        TitleSmall = T("Roboto", "500", "0.875rem", "1.375rem", "0.007143em"),
        // Body = Body 1/2 + Caption
        BodyLarge = T("Roboto", "400", "1rem", "1.5rem", "0.03125em"),       // Body1 16/24 0.5px
        BodyMedium = T("Roboto", "400", "0.875rem", "1.25rem", "0.017857em"), // Body2 14/20 0.25px
        BodySmall = T("Roboto", "400", "0.75rem", "1.25rem", "0.033333em"),  // Caption 12/20 0.4px
        // Label = Button / smalls / Overline
        LabelLarge = T("Roboto", "500", "0.875rem", "1.25rem", "0.089286em"), // Button 14 1.25px (UPPERCASE via CSS)
        LabelMedium = T("Roboto", "500", "0.75rem", "1rem", "0.03125em"),
        LabelSmall = T("Roboto", "400", "0.625rem", "1rem", "0.15em"),       // Overline 10 1.5px (UPPERCASE via CSS)
    };

    // ---- Shape: MD2 uses a small, mostly-rectangular 4dp scale (no large pill containers). ----
    internal static readonly ShapeTokens Shape = new()
    {
        // The baseline shape scheme, verbatim: small 4dp, medium 4dp, large 0dp - a nav drawer, a
        // side sheet and a bottom sheet all meet the screen edge square. See
        // docs/spec/_foundation/md2-spec.md, "Baseline shape values".
        None = "0px",
        ExtraSmall = "4px",
        Small = "4px",
        Medium = "4px",
        Large = "0px",
        ExtraLarge = "0px",
        Full = "9999px",

        // Shape morphing arrived with Material 3 Expressive; Material 2 containers keep their corners.
        MorphDuration = "0s",
        MorphEasing = "cubic-bezier(0.4, 0, 0.2, 1)",
    };

    // ---- Elevation: the canonical Material Design 2 dp box-shadows (fixed black alphas). ----
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 2px 1px -1px rgba(0,0,0,0.2), 0 1px 1px 0 rgba(0,0,0,0.14), 0 1px 3px 0 rgba(0,0,0,0.12)",   // 1dp
        Level2 = "0 3px 1px -2px rgba(0,0,0,0.2), 0 2px 2px 0 rgba(0,0,0,0.14), 0 1px 5px 0 rgba(0,0,0,0.12)",   // 2dp
        Level3 = "0 2px 4px -1px rgba(0,0,0,0.2), 0 4px 5px 0 rgba(0,0,0,0.14), 0 1px 10px 0 rgba(0,0,0,0.12)",  // 4dp
        Level4 = "0 5px 5px -3px rgba(0,0,0,0.2), 0 8px 10px 1px rgba(0,0,0,0.14), 0 3px 14px 2px rgba(0,0,0,0.12)", // 8dp
        Level5 = "0 7px 8px -4px rgba(0,0,0,0.2), 0 12px 17px 2px rgba(0,0,0,0.14), 0 5px 22px 4px rgba(0,0,0,0.12)", // 12dp
    };

    // ---- Motion: the Material Design 2 standard / decelerate / accelerate / sharp curves. ----
    // Material 2 has one level of expression, so the emphasized and subtle roles repeat its only
    // decelerate and accelerate curves rather than inventing new ones.
    private const string CurveStandard = "cubic-bezier(0.4, 0, 0.2, 1)";
    private const string CurveDecelerate = "cubic-bezier(0, 0, 0.2, 1)";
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

    // The MDC pop: scale up from 80% on the deceleration curve while fading in linearly, then fade out in 75ms.
    private static MotionPhaseTokens PopIn(string duration, string fade) =>
        Still with { Duration = duration, Easing = CurveDecelerate, Scale = "0.8", Opacity = "0", FadeDuration = fade };

    private static readonly MotionPhaseTokens FadeOut = Still with { Opacity = "0", FadeDuration = "75ms" };

    // mdc-menu-surface: 120ms scale-up with a 30ms fade, 75ms fade out. Select and autocomplete panels are
    // menu surfaces in MDC.
    private static readonly SurfaceMotionTokens MenuMotion = new() { Enter = PopIn("120ms", "30ms"), Exit = FadeOut };

    // mdc-drawer (modal): slides its width in over 250ms on deceleration and out over 200ms on acceleration.
    private static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "250ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "200ms", Easing = CurveAccelerate, Offset = "100%" },
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = CurveStandard,
        EasingDecelerate = CurveDecelerate,
        EasingAccelerate = CurveAccelerate,
        EasingEmphasized = "cubic-bezier(0.4, 0, 0.6, 1)", // MD2 "sharp"
        EasingEmphasizedDecelerate = CurveDecelerate,
        EasingEmphasizedAccelerate = CurveAccelerate,
        EasingSubtle = CurveStandard,
        EasingSubtleDecelerate = CurveDecelerate,
        EasingSubtleAccelerate = CurveAccelerate,
        EasingLinear = "linear",
        EasingStepEnd = "steps(1, end)",
        EasingStepStart = "steps(1, start)",

        DurationStateChange = "100ms",
        DurationSmallMove = "150ms",
        DurationEnterSmall = "150ms",
        DurationEnterMedium = "250ms",
        DurationEnterLarge = "300ms",
        DurationExitSmall = "75ms",
        DurationExitMedium = "200ms",
        DurationExitLarge = "250ms",
        DurationCycle = "1568ms",     // mdc-circular-progress container rotation
        DurationCycleLong = "2000ms", // mdc-linear-progress indeterminate pass

        // Springs arrived with Material 3 Expressive; Material 2 predates them, so these resolve to
        // the standard curve and keep this theme reading as its own era.
        EasingSpringFast = CurveStandard,
        EasingSpring = CurveStandard,
        EasingSpringSlow = CurveStandard,
        DurationSpringFast = "150ms",
        DurationSpring = "250ms",
        DurationSpringSlow = "375ms",

        // mdc-dialog: 150ms pop in, 75ms fade out.
        Dialog = new() { Enter = PopIn("150ms", "150ms"), Exit = FadeOut },
        Sheet = EdgeMotion,
        Menu = MenuMotion,
        Popover = MenuMotion,
        // mdc-tooltip: waits SHOW_DELAY_MS (500) and HIDE_DELAY_MS (600), then the same pop.
        Tooltip = new()
        {
            Enter = PopIn("150ms", "150ms") with { Delay = "500ms", FadeDelay = "500ms" },
            Exit = FadeOut with { FadeDelay = "600ms" },
        },
        // mdc-snackbar: 150ms pop in, 75ms fade out.
        Snackbar = new() { Enter = PopIn("150ms", "150ms"), Exit = FadeOut },
        Drawer = EdgeMotion,
    };

    // ---- State layers: Material Design 2 overlay opacities. ----
    internal static readonly StateTokens State = new()
    {
        HoverOpacity = "0.04",
        SelectedOpacity = "0.12",
        FocusOpacity = "0.12",
        PressedOpacity = "0.10",
        DraggedOpacity = "0.08",
        DisabledOpacity = "0.38",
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
        BorderWidth = "0",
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

    // MD2 buttons: rectangular 4dp corners, 36dp default height, uppercase Button label.
    internal static readonly ButtonTokens Button = new()
    {
        LoadingOpacity = "0.8",
        // The fallback radius for the buttons that do not take a per-size one (the confirm dialog's
        // and the message box's). A pill here made those two the only capsule buttons in a theme
        // whose every other button is a 4dp rectangle.
        ContainerRadius = "var(--flare-shape-extra-small)",
        // Redline: every contained/outlined/text button is at least 64dp wide.
        MinWidth = "var(--flare-spacing-32)",
        // 8dp at M, not the 16dp the container variants take: the text button trades its container
        // for tighter padding (spec redline "Text button"). Half the contained ladder throughout.
        TextPaddingInlineXs = "0.25rem",
        TextPaddingInlineSm = "0.375rem",
        TextPaddingInlineMd = "0.5rem",
        TextPaddingInlineLg = "0.625rem",
        TextPaddingInlineXl = "0.75rem",
        HeightXs = "1.75rem",  // 28dp
        HeightSm = "2rem",     // 32dp
        HeightMd = "2.25rem",  // 36dp (classic MD2 contained button)
        HeightLg = "2.75rem",  // 44dp
        HeightXl = "3.25rem",  // 52dp

        PaddingInlineXs = "0.5rem",
        PaddingInlineSm = "0.75rem",
        PaddingInlineMd = "1rem",
        PaddingInlineLg = "1.25rem",
        PaddingInlineXl = "1.5rem",

        RadiusXs = CornerRadiusTokens.All("4px"),
        RadiusSm = CornerRadiusTokens.All("4px"),
        RadiusMd = CornerRadiusTokens.All("4px"),
        RadiusLg = CornerRadiusTokens.All("4px"),
        RadiusXl = CornerRadiusTokens.All("4px"),

        // M2 keeps its one 4dp corner in every state - the shape swap on selection arrived with M3
        // Expressive and would be an anachronism here.
        SelectedRadiusXs = "4px",
        SelectedRadiusSm = "4px",
        SelectedRadiusMd = "4px",
        SelectedRadiusLg = "4px",
        SelectedRadiusXl = "4px",
        // M2's own toggle is the checkable outlined button. MDC paints the checked container with
        // colorPrimary at 8%, and the checked label and 1dp frame with colorPrimary
        // (mtrl_btn_text_btn_bg_color_selector, mtrl_text_btn_text_color_selector,
        // mtrl_btn_stroke_color_selector); the frame is painted by md2-base.css because Material 3 - the
        // language Flare's core toggle table comes from - drops the outlined frame when checked.
        // The tonal, filled and elevated toggles are Flare extensions: they keep the simpler "selection
        // is the accent" answer, and the filled toggle starts from a neutral container so it does not
        // already look chosen.
        TonalSelectedBg = "var(--flare-color-primary)",
        TonalSelectedColor = "var(--flare-color-on-primary)",
        OutlinedSelectedBg = "color-mix(in srgb, var(--flare-color-primary) 8%, transparent)",
        OutlinedSelectedColor = "var(--flare-color-primary)",
        FilledUnselectedBg = "var(--flare-color-surface-container)",
        FilledUnselectedColor = "var(--flare-color-on-surface-variant)",
        // The tonal toggle keeps its variant's container until selected.
        TonalUnselectedBg = "var(--flare-color-secondary-container)",
        TonalUnselectedColor = "var(--flare-color-on-secondary-container)",

        IconSizeXs = "1.125rem", // 18dp
        IconSizeSm = "1.125rem",
        IconSizeMd = "1.125rem",
        IconSizeLg = "1.25rem",
        IconSizeXl = "1.5rem",
        // A lone glyph takes the labelled size, and the icon side is tucked by one small step.
        // The MDC icon button draws a 24dp icon at every density, larger than the 18dp beside a label.
        IconOnlyIconSizeXs = "1.5rem",
        IconOnlyIconSizeSm = "1.5rem",
        IconOnlyIconSizeMd = "1.5rem",
        IconOnlyIconSizeLg = "1.5rem",
        IconOnlyIconSizeXl = "1.5rem",
        // MDC icon button: a 48dp container, 40 / 32dp at density -2 / -4. lg and xl are not in MDC; they continue
        // the 8px step above md.
        IconOnlySizeXs = "2rem",    // 32dp
        IconOnlySizeSm = "2.5rem",  // 40dp
        IconOnlySizeMd = "3rem",    // 48dp
        IconOnlySizeLg = "3.5rem",  // 56px
        IconOnlySizeXl = "4rem",    // 64px
        // Material 2 icon buttons are round (a circular ripple), unlike its 4px labelled buttons. Half the
        // height rather than 9999px, so a morph to another radius interpolates through painted values.
        IconOnlyRadiusXs = "calc(var(--flare-btn-icon-only-size-xs) / 2)",
        IconOnlyRadiusSm = "calc(var(--flare-btn-icon-only-size-sm) / 2)",
        IconOnlyRadiusMd = "calc(var(--flare-btn-icon-only-size-md) / 2)",
        IconOnlyRadiusLg = "calc(var(--flare-btn-icon-only-size-lg) / 2)",
        IconOnlyRadiusXl = "calc(var(--flare-btn-icon-only-size-xl) / 2)",

        IconInset = "var(--flare-spacing-2)",
        TextIconInset = "var(--flare-spacing-2)",
        OutlinedColor = "var(--flare-color-on-surface-variant)",
        OutlinedBorderColor = "var(--flare-color-outline-variant)",

        GapXs = "0.5rem",
        GapSm = "0.5rem",
        GapMd = "0.5rem",
        GapLg = "0.5rem",
        GapXl = "0.5rem",

        // MD2 contained buttons sit at 2dp and rise to 8dp on hover (applied in md2-base.css too).
        FilledHoverShadow = "var(--flare-elevation-4)",
        // Material Design 2 here fades the whole control; no repaint, so the disabled colours are never mixed in.
        DisabledOpacity = "var(--flare-state-disabled-opacity)",
        DisabledRepaint = "0%",
        DisabledContainer = "transparent",
        DisabledContent = "transparent",
        DisabledStroke = "transparent",
        FocusOutline = "2px solid var(--flare-color-primary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",

        // MD2 "Button" type style for every size (uppercased in CSS).
        LabelXs = Typography.LabelLarge,
        LabelSm = Typography.LabelLarge,
        LabelMd = Typography.LabelLarge,
        LabelLg = Typography.LabelLarge,
        LabelXl = Typography.LabelLarge,
    };

    // Both group models. Connected: no gap, a 1px negative overlap that collapses adjacent borders into
    // one seam, rounded control ends, flat interior corners. Standard: separate buttons a spacing step
    // apart, each keeping its own corner - MD3 Expressive keeps this and reshapes only the connected
    // half, since a standard group's segments are already the buttons the theme drew.
    // Baseline M3 has no button-group component of its own - the group is an Expressive addition - so
    // this states the plain, unanimated reading: one gap at every size, segments sharing a seam, and a
    // selection that is a repaint rather than a reshape. The Expressive theme replaces the whole record
    // with the spec's per-size ramps.
    internal static readonly ButtonGroupTokens ButtonGroup = new()
    {
        ConnectedGap = "0",
        ConnectedOverlap = "-1px",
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
        Gap = "0.125rem", // 2dp (between space)

        // Trigger is square at every size. `auto` hands the width to the stylesheet's aspect-ratio, which
        // reads the button's real height; a length here (as the other themes use) would win instead.
        // It cannot forward --_flare-btn-height: this record is emitted on :root, where that per-size
        // variable does not exist, so every size would end up the md fallback width.
        TriggerWidthXs = "auto",
        TriggerWidthSm = "auto",
        TriggerWidthMd = "auto",
        TriggerWidthLg = "auto",
        TriggerWidthXl = "auto",

        // Caret icon = Button icon size at the same size (token forwarded)
        CaretSizeXs = "var(--flare-btn-icon-size-xs)",
        CaretSizeSm = "var(--flare-btn-icon-size-sm)",
        CaretSizeMd = "var(--flare-btn-icon-size-md)",
        CaretSizeLg = "var(--flare-btn-icon-size-lg)",
        CaretSizeXl = "var(--flare-btn-icon-size-xl)",

        // Main: outer LEFT corners = Button radius (forwarded); the seam keeps the M2 4px corner at
        // every size. M2 has no Expressive inner-corner ramp, and a seam rounder than the outer edge
        // would not read as one pair.
        MainRadiusXs = new() { TopLeft = "var(--flare-btn-radius-xs-top-left)", BottomLeft = "var(--flare-btn-radius-xs-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusSm = new() { TopLeft = "var(--flare-btn-radius-sm-top-left)", BottomLeft = "var(--flare-btn-radius-sm-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusMd = new() { TopLeft = "var(--flare-btn-radius-md-top-left)", BottomLeft = "var(--flare-btn-radius-md-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusLg = new() { TopLeft = "var(--flare-btn-radius-lg-top-left)", BottomLeft = "var(--flare-btn-radius-lg-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusXl = new() { TopLeft = "var(--flare-btn-radius-xl-top-left)", BottomLeft = "var(--flare-btn-radius-xl-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },

        // Trigger: inner LEFT = the same 4px seam corner, outer RIGHT = Button radius (forwarded).
        TriggerRadiusXs = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-xs-top-right)", BottomRight = "var(--flare-btn-radius-xs-bottom-right)" },
        TriggerRadiusSm = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-sm-top-right)", BottomRight = "var(--flare-btn-radius-sm-bottom-right)" },
        TriggerRadiusMd = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-md-top-right)", BottomRight = "var(--flare-btn-radius-md-bottom-right)" },
        TriggerRadiusLg = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-lg-top-right)", BottomRight = "var(--flare-btn-radius-lg-bottom-right)" },
        TriggerRadiusXl = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-xl-top-right)", BottomRight = "var(--flare-btn-radius-xl-bottom-right)" },
    };

    // The chevron keeps the default ramp: the button icon size of the same step, which is exactly what
    // this theme's split caret uses.
    internal static readonly MenuButtonTokens MenuButton = new();

    // Material 2's toggle is the MaterialButtonToggleGroup: a run of outlined buttons with 4dp corners,
    // square inner seams (MDC's innerCornerSize default is 0) and a 1dp on-surface-12% frame that each
    // checked segment repaints primary - the checked paint itself lives in md2-base.css, because the
    // core group reads the shared selected pair rather than a variant's toggle table.
    internal static readonly ToggleButtonTokens ToggleButton = new()
    {
        GroupRadius = "var(--flare-shape-extra-small)",
        GroupRadiusVertical = "var(--flare-shape-extra-small)",
        GroupBorder = "var(--flare-border-width) var(--flare-border-style) var(--flare-color-outline-variant)",
        GroupDivider = "var(--flare-color-outline-variant)",
    };

    // MD2 FABs are circular and use the accent (secondary) fill. Elevation: resting 6dp, hovered
    // 8dp, pressed 12dp. 6dp has no level in the shared six-step scale (it runs 0/1/2/4/8/12), so
    // the resting shadow is written out from the same umbra / penumbra / ambient family the levels
    // above are built from.
    // FAB: padding-based sizing, large/medium/extra-large rounding.
    internal static readonly FabTokens Fab = new()
    {
        // Material 2 draws a 24dp glyph on every FAB, mini and regular alike ($icon-size).
        IconSizeSm = "1.5rem",
        IconSizeMd = "1.5rem",
        IconSizeLg = "1.5rem",
        // Extended FAB redline: 12dp block and 20dp inline padding, so 12 + 24 + 12 = 48dp tall,
        // with 12dp between the glyph and the label.
        Gap = "var(--flare-spacing-6)",
        ExtendedPaddingBlock = "var(--flare-spacing-6)",
        ExtendedPaddingInline = "var(--flare-spacing-10)",
        ExtendedLeadingSpace = "var(--flare-spacing-10)",
        ExtendedTrailingSpace = "var(--flare-spacing-10)",
        PaddingLg = "1.75rem",
        RadiusSm = "9999px",
        RadiusMd = "9999px",
        RadiusLg = "9999px",
        // M2 fills the FAB with the accent colour (colorSecondary) and paints the glyph and label
        // on it (colorOnSecondary).
        Container = "var(--flare-color-secondary)",
        Content = "var(--flare-color-on-secondary)",
        Shadow = Dp6,
        HoverShadow = "var(--flare-elevation-4)",
        PressedShadow = "var(--flare-elevation-5)",
    };

    // The guideline redline "Checkboxes" measures 24dp, but that is the icon's bounds: the box drawn
    // inside it is 18px (@material/checkbox $icon-size), with the 40px ripple around both.
    internal static readonly CheckboxTokens Checkbox = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "0.875rem",
        SizeSm = "1rem",
        SizeMd = "1.125rem",
        SizeLg = "1.375rem",
        SizeXl = "1.625rem",
        StateLayerSize = "2.5rem",
        BorderWidth = "2px",
        Radius = "2px",
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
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
        // The focus this theme already states for the checkbox and the switch - the selection
        // controls answer as one family rather than each drawing its own ring.
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };
    // MD2 chips are fully rounded ("stadium") at 32dp.
    internal static readonly ChipTokens Chip = new() { BorderColor = "var(--flare-color-outline)", LabelWeight = "inherit", LabelSpacing = "normal", Radius = "9999px", Height = "2rem", FilledBg = "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)", ElevatedBg = "var(--flare-color-surface)", IconSizeXs = "0.875rem", IconSizeSm = "1rem", IconSizeMd = "1.25rem", IconSizeLg = "1.375rem", IconSizeXl = "1.5rem", AvatarSizeXs = "1rem", AvatarSizeSm = "1.125rem", AvatarSizeMd = "1.5rem", AvatarSizeLg = "1.875rem", AvatarSizeXl = "2.25rem", PaddingInlineXs = "var(--flare-spacing-3)", PaddingInlineSm = "var(--flare-spacing-4)", PaddingInlineMd = "var(--flare-spacing-6)", PaddingInlineLg = "var(--flare-spacing-8)", PaddingInlineXl = "var(--flare-spacing-10)" }; // md: @material/chips $leading-padding 12px
    // MD2 tabs: 2dp active indicator, uppercase labels (uppercased in CSS).
    internal static readonly TabsTokens Tabs = new()
    {
        // Material 2 tab icon: 24px ($icon-size).
        IconSize = "1.5rem",
        ActiveWeight = "700",
        CloseOpacity = "0.6",
        ScrollShadowOpacity = "35%",
        IndicatorThickness = "2px",
        // Secondary navigation tab: 2dp indicator, active label on-surface (spec md.comp
        // .secondary-navigation-tab.active-indicator.height / .label-text.color).
        SecondaryIndicatorThickness = "2px",
        TrackBg = "transparent",
        // 48dp tall with a 90dp minimum and 24dp either side. The guidelines publish no tab
        // measurement, so these come from the implementation: @material/tab $height, $min-width
        // and $horizontal-padding.
        TabHeight = "48px",
        TabMinWidth = "90px",
        TabPaddingInline = "24px",
        // Flare's own part sizes, which no Material table states.
        ScrollIconSize = "1.25rem",
        CloseSize = "1.25rem",
        CloseIconSize = "1rem",
        BadgeSize = "1.25rem",
    };

    /// <summary>List container and row tokens.</summary>
    internal static readonly ListTokens List = new()
    {
        // A one-line row is 48dp and a two-line row 64dp; Material 3 is the one that grew them to 56
        // and 72 (@material/list $deprecated-single-line-height, $deprecated-two-line-height).
        ItemHeight = "48px",
        ItemHeightTwoLine = "64px",
        ItemHeightDense = "2.5rem",        // @material/list dense single line 40px
        ItemHeightTwoLineDense = "3.75rem", // dense two-line 60px
        ItemPaddingBlock = "var(--flare-spacing-4)", // 8px, so a two-line row stays at 64px
        ItemRadius = "0",
        ItemIconSize = "1.5rem", // graphic-size 24px
        // MDC's selected list row: the primary label over the list's 12% state wash. The same pair
        // paints the selected option in the selection popups.
        ItemSelectedBg = "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)",
        ItemSelectedColor = "var(--flare-color-primary)",
    };

    /// <summary>Accordion container, header and body tokens.</summary>
    internal static readonly AccordionTokens Accordion = new()
    {
        IconSize = "0.875rem",
    };

    /// <summary>Standalone collapse header tokens.</summary>
    internal static readonly CollapseTokens Collapse = new()
    {
        HeaderBg = "transparent",
    };

    // Classic flat 4dp menu (no MD3 Expressive 16dp panel or island grouping). The default MenuTokens
    // is already flat (square items, transparent groups); MD2 only pins the panel to the 4dp shape.
    // Menus sit at 8dp in the default elevation table, which is level 4 here.
    internal static readonly MenuTokens Menu = new()
    {
        GroupDivider = "none",
        ListboxGroupHeaderWeight = "600",
        ListboxGroupHeaderSpacing = "0.05em",
        ListboxCheckSize = "1.15em",
        // Flush against the anchor, as MDC menu-surface places it (anchorMargin 0).
        PanelOffset = "0px",
        PanelMinWidth = "7rem",                       // 112dp
        PanelShadow = "var(--flare-elevation-4)", // elevation 3,
        PanelPaddingInline = "0",
        PanelPaddingBlock = "0.5rem",                 // mdc-deprecated-list padding 8px 0
        ItemHeight = "3rem",                          // single-line list item 48px
        ItemPaddingBlock = "0.5rem",                  // top/bottom 8dp
        ItemGapBetween = "0",
        ItemRadius = "0",
        ItemRadiusEnd = "0",
        GroupRadius = "var(--flare-shape-small)",     // group 8dp
        GroupPadding = "0.125rem",                    // group padding 2dp
        // Expressive "island" group sections: each group is a separate rounded surface tone with its
        // own elevation, on a transparent backing panel, so adjacent sections read as two cards.
        GroupBg = "var(--flare-color-surface-container-high)",
        GroupGap = "0.5rem",
        GroupShadow = "var(--flare-elevation-3)",
        GroupedPanelBg = "transparent",
        GroupedPanelShadow = "none",
        // Neutral baseline members, carried explicitly because the core record ships no defaults.
        EnterAnimation = "flare-menu-in",
        ItemIconSize = "1.25rem",
        ItemFocusRingThickness = "3px",
        ItemFocusRingOffset = "-3px",
    };

    // Input - Material 2 fields. Filled: a 4% on-surface wash over the surface and a 42% on-surface
    // underline that turns 87% on hover and primary 2dp on focus. Outlined: a 38% on-surface frame with
    // the same hover and focus, and a 6% frame when disabled. Disabled filled: a 2% wash and a 37%
    // indicator. Heights follow the Flare button ramp (28/32/36/44/52) rather than the spec's single
    // 56dp field, a deliberate grid decision (2026-11-22) recorded in the README.
    internal static readonly InputTokens Input = new()
    {
        SelectAllFontWeight = "500",
        TimespanInputWidth = "3ch",
        FilledBg = "color-mix(in srgb, var(--flare-color-on-surface) 4%, var(--flare-color-surface))",
        DisabledBg = "color-mix(in srgb, var(--flare-color-on-surface) 2%, var(--flare-color-surface))",
        BorderColor = "transparent",                  // filled default: no side border, colour only
        BorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 42%, transparent)",
        HoverBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 87%, transparent)",
        DisabledIndicator = "color-mix(in srgb, var(--flare-color-on-surface) 37%, transparent)",
        // Focus = the 2px primary line ripple, drawn as a layout-neutral inset shadow (no jump).
        FocusRing = "inset 0 -2px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusOutline = "none",
        FocusOutlineOffset = "0",
        FocusBorderBottomColor = "var(--flare-input-border-bottom-color)",
        PaddingXs = "0.3125rem 0.5rem",
        PaddingSm = "0.3125rem 0.625rem",
        PaddingMd = "0.3125rem 1rem",
        PaddingLg = "0.5625rem 1.125rem",
        PaddingXl = "0.6875rem 1.25rem",
        // The field family follows the button ramp step for step (28/32/36/44/52), so a button and a
        // field at the same Size match.
        HeightXs = "1.75rem",  // 28px
        HeightSm = "2rem",     // 32px
        HeightMd = "2.25rem",  // 36px
        HeightLg = "2.75rem",  // 44px
        HeightXl = "3.25rem",  // 52px
        IconSize = "1.5rem",                          // leading/trailing icon 24dp
        ErrorHoverIndicator = "var(--flare-color-error)",
        FocusBorderColor = "transparent",
        // The default field is filled: an error turns the activation indicator red and 2dp, with no side border.
        ErrorBorderColor = "transparent",
        ErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // Filled text field: the 42% underline becomes a 2dp primary one on focus.
        FilledVariantBg = "color-mix(in srgb, var(--flare-color-on-surface) 4%, var(--flare-color-surface))",
        FilledVariantBorderColor = "transparent",
        FilledVariantBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 42%, transparent)",
        FilledVariantFocusRing = "inset 0 -1px 0 0 var(--fc-main, var(--flare-color-primary))",
        FilledVariantFocusBorderColor = "transparent",
        FilledVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        FilledVariantErrorBorderColor = "transparent",
        FilledVariantErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // Outlined text field: a 38% frame that becomes a 2dp primary one on focus and 6% on-surface
        // when disabled.
        OutlinedVariantBg = "transparent",
        OutlinedVariantBorderColor = "color-mix(in srgb, var(--flare-color-on-surface) 38%, transparent)",
        OutlinedVariantBorderBottomColor = "color-mix(in srgb, var(--flare-color-on-surface) 38%, transparent)",
        OutlinedVariantDisabledBorderColor = "color-mix(in srgb, var(--flare-color-on-surface) 6%, transparent)",
        OutlinedVariantFocusRing = "inset 0 0 0 1px var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantErrorFocusRing = "inset 0 0 0 1px var(--flare-color-error)",
        DropdownMaxHeight = "16rem",
    };

    // Chart. The categorical palette is built from the theme's OWN hues rather than from fixed ink, so a
    // dynamic palette and a mode switch both carry through to the plot: three source hues (primary,
    // tertiary, secondary) crossed with four tonal treatments - pure, deepened toward on-surface, lightened
    // toward surface, and blended with a neighbour. The error role is deliberately ABSENT: red carries a
    // meaning here that a fourth series does not have. A theme that wants twelve genuinely distinct hues
    // overrides these twelve values; that is what the tokens are for.
    // Sizes without a unit are viewBox units: the gauge is 200 wide and scales to its container, so
    // these are proportions of the gauge rather than pixels. Band colors are absent by design - a band is
    // a FlareZone carrying its own FlareColor, and which part of a scale is "bad" is the application's
    // statement about its data, not the theme's.
    internal static readonly GaugeTokens Gauge = new()
    {
        TrackWidth = "14",
        TrackCap = "round",

        FillWidth = "14",

        NeedleWidth = "3",
        NeedleLength = "0.78",
        PivotRadius = "5",

        TickWidth = "1.5",
        TickLength = "7",
        TickMinorWidth = "1",
        TickMinorLength = "4",
        TickGap = "5",

        LabelSize = "9",

        BandOpacity = "0.55",
        TargetWidth = "2.5",
    };

    internal static readonly ChartTokens Chart = new()
    {

        // Marks. Sizes without a unit are viewBox units: the plot is 400 wide and scales to its container,
        // so these are proportions of the chart, not pixels.
        LineWidth = "2",
        LineCap = "round",
        PointRadius = "2.5",
        PointOpacity = "0.6",
        BubbleMinRadius = "4",
        BubbleMaxRadius = "24",
        BarRadius = "2",
        AreaOpacity = "0.35",
        RadarFillOpacity = "0.2",
        WedgeOpacity = "0.7",
        SliceStrokeWidth = "1.5",

        // Sequential ramp: one hue, intensity carries the value. The floor keeps a zero cell visible as a
        // cell rather than as a hole in the grid.
        RampMinOpacity = "0.12",
        RampMaxOpacity = "1",
        CellRadius = "2",
        CellGap = "2",
        CellHoverOpacity = "0.85",

        // Axes. A grid line is thinner than an outline: it sits behind the data and must not compete.
        GridWidth = "0.5",
        GridDash = "none",
        GridMinorWidth = "0.5",
        LabelSize = "9px",
        ValueSize = "8px",
        AxisTitleSize = "10px",

        BorderWidth = "1px",

        LegendDotSize = "0.625rem",
        LegendOffOpacity = "0.4",

        // Overlays. The annotation default IS the error role - a threshold line means what red means,
        // which is exactly why a data series must not borrow it.
        TrendWidth = "1.5",
        TrendDash = "5 4",
        TrendOpacity = "0.7",
        AnnotationWidth = "1.5",
        AnnotationDash = "4 3",
        AnnotationBandOpacity = "0.12",
        AnnotationArrowSize = "7",
        AnnotationPointRadius = "3.5",

        // Dash rhythm is measured in stroke widths, not absolute units, because a round cap adds half a
        // stroke width to BOTH ends of every dash: the painted dash grows by one width and the painted gap
        // shrinks by one. Absolute arrays therefore only hold for the width they were authored against -
        // at Expressive's 3 the old "6 4" painted 9-long dashes separated by 1, i.e. a solid line.
        // Authored 2w/3w paints as 3w of ink and 2w of air at any width, and a dash shorter than the cap
        // paints as a round dot exactly one stroke wide, which is what Dotted has to be.
        LineDashDashed = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)",
        LineDashDotted = "0.1 calc(var(--flare-chart-line-width) * 3)",
        LineDashDashDot = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)" +
                          " 0.1 calc(var(--flare-chart-line-width) * 3)",

    };

    // Progress - shared Material geometry. Optional Expressive wave behavior is supplied by the
    // Expressive theme package, so this baseline token bundle stays reusable by flat themes.
    internal static readonly ProgressTokens Progress = new()
    {
        // Size ramp. The spec names two steps of each - linear 4dp with an 8dp "thick", circular 40dp with a
        // 52dp "thick" - and they anchor Md (the default) and the step above it. The ramp runs BOTH ways
        // from Md because a progress indicator's natural default sits mid-scale, not at the bottom: the
        // hairline steps below it are what an inline spinner or a dense table row needs.
        LinearHeightXs = "2px",
        LinearHeightSm = "3px",
        LinearHeightMd = "4px",   // spec: linear height (the default)
        LinearHeightLg = "6px",
        LinearHeightXl = "8px",   // spec: linear thick height
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        Gap = "4px",
        LinearIndeterminateDuration = "1500ms",
        StopSize = "4px",
        StopInset = "0px",
        StopColor = "var(--fc-main, var(--flare-color-primary))",
        BufferOpacity = "30%",
        CircularSizeXs = "24px",
        CircularSizeSm = "32px",
        CircularSizeMd = "40px",  // spec: circular size (the default)
        CircularSizeLg = "52px",  // spec: circular thick size
        CircularSizeXl = "64px",
        // The spec pins the circular stroke at 4dp for both the default and the thick ring, so it holds
        // flat across md..lg and only moves where the spec stops speaking.
        CircularWidthXs = "3px",
        CircularWidthSm = "3px",
        CircularWidthMd = "4px",  // spec: circular active-indicator thickness
        CircularWidthLg = "4px",  // spec: same 4dp on the thick ring
        CircularWidthXl = "5px",
        CircularCap = "round",
        CircularGap = "4px",
        CircularIndeterminateRotationDuration = "1400ms",
        CircularIndeterminateProgressDuration = "1400ms",
    };

    /// <summary>
    /// Theme-specific extras with no typed home in the core schema. Everything that maps to a typed
    /// component token (dialog/input/menu/progress/snackbar/popover/nav) now lives on the matching
    /// record above, not here.
    /// </summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // DateTimePicker panels (Variant.Panels): MD3 spacing between the calendar and time panes.
        ["--flare-datetimepicker-panel-gap"] = "1.5rem",
    };


    internal static readonly NavTokens Nav = new()
    {
        ActiveWeight = "700",
        BadgeWeight = "600",
        RailLabelLineHeight = "1.15",
        ActiveLeftBar = "none",
        // Material 2 icons are 24dp; the drawer spec gives no row height, so the existing 40dp row stays.
        IconSize = "1.5rem",
        ItemHeight = "2.5rem",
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

    internal static readonly BottomNavTokens BottomNav = new()
    {
        // M2's bottom navigation is a 56dp bar; the active destination is tinted primary, with no pill.
        BarHeight = "3.5rem",
        BorderColor = "var(--flare-color-surface-variant)",
        SafeAreaPadding = "env(safe-area-inset-bottom, 0px)",
        IconSize = "1.5rem",
        IndicatorSize = "2rem",
        IndicatorWidth = "0",
        IndicatorBg = "transparent",
        ActiveColor = "var(--flare-color-primary)",
        ItemGap = "var(--flare-spacing-1)",
    };

    internal static readonly TableOfContentsTokens TableOfContents = new()
    {
        TitleTracking = "0.05em",
        ActiveWeight = "600",
        HoverBgOpacity = "40%",
        LineHeight = "1.4",
        TitleWeight = "600",
        RailColor = "transparent",
        RailWidth = "0",
        // "0px", not "0": the marker is also pulled over the rail with calc(-1 * var(--flare-toc-marker-width)),
        // and a unitless value there yields a <number>, which margin rejects. At zero the dropped declaration
        // happens to compute the same margin, so nothing shows - but the trap is real the moment it is read
        // as anything other than a length, and the sibling themes already write the unit.
        MarkerWidth = "0px",
        LinkPadX = "0.75rem",
    };

    internal static readonly ColorPickerTokens ColorPicker = new()
    {
    };

    internal static readonly TooltipTokens Tooltip = new()
    {
        MaxWidth = "18rem",
        // MDC tooltip: black at medium emphasis with white text and no elevation; the rich one is surface with medium-emphasis text.
        Bg = "rgba(0,0,0,0.6)",
        Color = "#FFFFFF",
        RichBg = "var(--flare-color-surface)",
        RichShadow = "var(--flare-elevation-3)",
        Shadow = "none",
    };

    internal static readonly PopoverTokens Popover = new()
    {
        // Menu surface: surface at 8dp.
        Bg = "var(--flare-color-surface)",
        Shadow = "var(--flare-elevation-4)",
    };

    internal static readonly AvatarTokens Avatar = new()
    {
        GroupSpacing = "-0.75rem",
        SizeXs = "1.5rem",  SizeSm = "2rem",   SizeMd = "2.5rem", SizeLg = "3rem",   SizeXl = "4rem",
        FontXs = "0.625rem", FontSm = "0.75rem", FontMd = "1rem", FontLg = "1.125rem", FontXl = "1.5rem",
    };

    // The navigation drawer is 256dp wide here (spec redline "Standard navigation drawer"), against
    // the 360dp Material 3 widened it to.
    internal static readonly DrawerTokens Drawer = new()
    {
        Width = "256px",
        MiniWidth = "72px",
        // The M3 navigation drawer is a surface-container-low panel against a surface background; the tone
        // step is the separation, and the spec draws no divider on either edge.
        Border = "none",
        SectionBorder = "none",
    };

    internal static readonly SnackbarTokens Snackbar = new()
    {
        MinHeight = "3rem",
        PaddingBlock = "0.625rem",
        CloseOpacity = "0.75",
        MinWidth = "21.5rem", // @material/snackbar $min-width 344px
        MaxWidth = "42rem",   // $max-width 672px
        ProviderOffset = "0px",
        // MDC snackbar: on-surface mixed 80% into surface, label in surface at high emphasis.
        Bg = "color-mix(in srgb, var(--flare-color-on-surface) 80%, var(--flare-color-surface))",
        Color = "color-mix(in srgb, var(--flare-color-surface) 87%, transparent)",
        // 6dp: the shared scale has no step for it (spec "Default elevation values").
        Shadow = "0 3px 5px -1px rgba(0,0,0,0.2), 0 6px 10px 0 rgba(0,0,0,0.14), 0 1px 18px 0 rgba(0,0,0,0.12)",
        // Material has no status roles, so the intents use the accent containers.
        SuccessBg = "var(--flare-color-secondary-container)",
        SuccessColor = "var(--flare-color-on-secondary-container)",
        WarningBg = "var(--flare-color-tertiary-container)",
        WarningColor = "var(--flare-color-on-tertiary-container)",
        InfoBg = "var(--flare-color-primary-container)",
        InfoColor = "var(--flare-color-on-primary-container)",
    };

    // Splitter: an 8dp gutter - comfortable to grab without reading as a divider - carrying a 2dp grip
    // mark, tinted with the primary wash on hover the way the rest of the theme signals an active target.
    internal static readonly SplitterTokens Splitter = new()
    {
        GutterSize = "0.5rem",
        GripThickness = "2px",
        GripLength = "1.75rem",
        Color = "var(--flare-color-surface-variant)",
        IconSize = "1.125rem",
        // Material 2 specifies no pane divider handle; the grip does not react to a press.
        GripPressedColor = "var(--flare-splitter-grip-color)",
        GripPressedThickness = "var(--flare-splitter-grip-thickness)",
        GripPressedLength = "var(--flare-splitter-grip-length)",
        GripPressedRadius = "var(--flare-splitter-grip-radius)",
    };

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

    // MD2 dialogs use a 4dp corner.
    internal static readonly DialogTokens Dialog = new()
    {
        Radius = "var(--flare-shape-extra-small)",
        IconSize = "1.5rem",
        MinWidth = "17.5rem",
        MinHeight = "10rem",
        MaxWidthXs = "20rem",
        MaxWidthSm = "28rem",
        MaxWidthMd = "35rem",
        MaxWidthLg = "50rem",
        MaxWidthXl = "70rem",
        CloseSize = "2rem",
        // Dialog: surface at 24dp.
        Bg = "var(--flare-color-surface)",
        // 24dp: the shared scale has no step for it (spec "Default elevation values").
        Shadow = "0 11px 15px -7px rgba(0,0,0,0.2), 0 24px 38px 3px rgba(0,0,0,0.14), 0 9px 46px 8px rgba(0,0,0,0.12)",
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

    // Drag: MD3 gives a dragged object elevation 4 and leaves a dimmed silhouette behind it. The drop
    // target reads the primary state layer at the DRAGGED opacity - the one MD3 already defines for
    // exactly this state - so the target's tint and a card's own dragged state stay in step.
    internal static readonly DragTokens Drag = new()
    {
        SourceOpacity = "0.4",
        PreviewOpacity = "1",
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

    // Spacing scale: the 2px-base ramp (0/2/4/6/8/10/12/16/20/24/32/48/64px). Superset of the MD3 4dp
    // grid; carried explicitly now that the core record ships no defaults.
    // M3 draws separators as 1dp outline-variant rules and reserves the heavier weight for selection and
    // drop targets.
    internal static readonly BorderTokens Border = new()
    {
        Width = "1px",
        WidthEmphasis = "2px",
        Style = "solid",
        Divider = "var(--flare-border-width) var(--flare-border-style) var(--flare-color-outline-variant)",
        Outline = "var(--flare-border-width) var(--flare-border-style) var(--flare-color-outline)",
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


    /// <summary>The complete Material Design 2 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = new()
    {
        AppBar = AppBar,
        Breadcrumb = Breadcrumb,
        DateTimePicker = DateTimePicker,
        FileUpload = FileUpload,
        Form = Form,
        Layout = Layout,
        Link = Link,
        Otp = Otp,
        Picker = Picker,
        Scrim = Scrim,
        Touch = Touch,
        ScrollTop = ScrollTop,
        PageHeader = PageHeader,
        Skeleton = Skeleton,
        Icon = Icon,
        Stripe = Stripe,
        Splitter = Splitter,
        Table = Table,
        TimePicker = TimePicker,
        Spacing = Spacing,
        Border = Border,
        Scrollbar = Scrollbar,
        Switch = Switch,
        DataGrid = DataGrid,
        Overlay = Overlay,
        Drag = Drag,
        Rating = Rating,
        Pagination = Pagination,
        Timeline = Timeline,
        Stepper = Stepper,
        Tree = Tree,
        Calendar = Calendar,
        Slider = Slider,
        Dialog = Dialog,
        Drawer = Drawer,
        Snackbar = Snackbar,
        Nav = Nav,
        BottomNav = BottomNav,
        Layer = Layer,
        TableOfContents = TableOfContents,
        ColorPicker = ColorPicker,
        // A 2px ring, not the 3px Material 3 widened it to.
        FocusRing = "2px solid var(--flare-color-primary)",
        Typography = Typography,
        Shape = Shape,
        Elevation = Elevation,
        Motion = Motion,
        State = State,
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
        Menu = Menu,
        List = List,
        Accordion = Accordion,
        Collapse = Collapse,
        Checkbox = Checkbox,
        Radio = Radio,
        Chip = Chip,
        Tabs = Tabs,
        // M2 has no carousel; Flare's extension sits on the plain surface with the theme's 4px
        // small/medium shape (the record's default radius already resolves to it) and flat arrows.
        Carousel = new()
        {
            Background = "var(--flare-color-surface)",
            ArrowBlur = "0",
        },
        // M2 cards: a raised card rests at 1dp and lifts to the spec's 4dp hover; the 8dp step is the
        // picked-up (dragged) card, which Flare does not model. Outlined cards stay at 0dp on a 1px
        // 12% on-surface stroke; 16px inner padding on raw-content cards. Variant bg roles come from
        // the base CardTokens.
        Card = new()
        {
            ElevationHover = "var(--flare-elevation-3)",
            OutlinedBorder = "1px solid var(--flare-color-outline-variant)",
            PaddingTop = "16px",
            PaddingRight = "16px",
            PaddingBottom = "16px",
            PaddingLeft = "16px",
            // Neutral baseline members, carried explicitly.
            FilledBorder = "none",
            // Material 2 has an elevated card and an outlined one, and the outlined card rests at 0dp
            // (spec "Outlined cards"). A text card has no container, so no shadow either.
            FilledElevation = "var(--flare-elevation-1)",
            TonalElevation = "var(--flare-elevation-1)",
            // Only the elevated card lifts on hover; the others keep their resting shadow.
            OutlinedElevationHover = "none",
            TonalElevationHover = "var(--flare-elevation-1)",
            FocusRing = "var(--flare-focus-ring)",
            ContentPadding = "16px",
            HeaderPadding = "16px 16px 0 16px",
            FooterPadding = "8px 16px 16px 16px",
            ActionsPadding = "8px 16px 16px 16px",
            ActionsGap = "8px",
            MediaRadius = "0",
        },
        // The Material 2 divider page states no inset value; the group's 16px default applies until the
        // theme's own fidelity task finds a spec value that differs.
        Divider = new(),
        Input = Input,
        Chart = Chart,
        Gauge = Gauge,
        Progress = Progress,
        // Popover / dropdown panels use the medium shape (Snackbar/Dialog/Nav already match defaults).
        Popover = Popover,
        Tooltip = Tooltip,
        Avatar = Avatar,
        Extended = Extended,
    };

    // The Material dp shadows the six-level scale has no room for. Same three-layer recipe as the
    private const string Dp6 = "0 3px 5px -1px rgba(0,0,0,0.2), 0 6px 10px 0 rgba(0,0,0,0.14), 0 1px 18px 0 rgba(0,0,0,0.12)";
    private const string Dp16 = "0 8px 10px -5px rgba(0,0,0,0.2), 0 16px 24px 2px rgba(0,0,0,0.14), 0 6px 30px 5px rgba(0,0,0,0.12)";
    private const string Dp24 = "0 11px 15px -7px rgba(0,0,0,0.2), 0 24px 38px 3px rgba(0,0,0,0.14), 0 9px 46px 8px rgba(0,0,0,0.12)";

    // ---- Color schemes: the Material Design 2 baseline palette. ----
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#6200EE",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#3700B3",        // MD2 primaryVariant
        OnPrimaryContainer = "#FFFFFF",
        Secondary = "#03DAC6",
        OnSecondary = "#000000",
        SecondaryContainer = "#018786",      // MD2 secondaryVariant
        OnSecondaryContainer = "#FFFFFF",
        Tertiary = "#018786",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#B2DFDB",
        OnTertiaryContainer = "#00201E",
        Error = "#B00020",
        OnError = "#FFFFFF",
        ErrorContainer = "#FDE7E9",
        OnErrorContainer = "#5F0014",
        Success = "#2E7D32",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#C8E6C9",
        OnSuccessContainer = "#0A3D0C",
        Warning = "#ED6C02",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFE0B2",
        OnWarningContainer = "#4A2700",
        Info = "#0288D1",
        OnInfo = "#FFFFFF",
        InfoContainer = "#B3E5FC",
        OnInfoContainer = "#013654",
        Surface = "#FFFFFF",
        OnSurface = "#212121",
        SurfaceVariant = "#F5F5F5",
        OnSurfaceVariant = "#616161",
        OnSurfaceVariant2 = "#6B6B6B",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#FAFAFA",
        SurfaceContainer = "#F5F5F5",
        SurfaceContainerHigh = "#EEEEEE",
        SurfaceContainerHighest = "#E0E0E0",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#E0E0E0",
        PrimaryFixed = "#3700B3",
        PrimaryFixedDim = "#BB86FC",
        OnPrimaryFixed = "#FFFFFF",
        OnPrimaryFixedVariant = "#FFFFFF",
        SecondaryFixed = "#018786",
        SecondaryFixedDim = "#03DAC6",
        OnSecondaryFixed = "#FFFFFF",
        OnSecondaryFixedVariant = "#FFFFFF",
        TertiaryFixed = "#B2DFDB",
        TertiaryFixedDim = "#03DAC6",
        OnTertiaryFixed = "#00201E",
        OnTertiaryFixedVariant = "#00201E",
        // The baseline background AND surface are both #FFFFFF: in this language a card is told apart
        // from the page it sits on by its shadow, not by a different grey.
        Background = "#FFFFFF",
        OnBackground = "#212121",
        Outline = "#757575",
        OutlineVariant = "#E0E0E0",
        InverseSurface = "#323232",
        InverseOnSurface = "#FFFFFF",
        InversePrimary = "#BB86FC",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.2)",
        ShadowPenumbra = "rgba(0,0,0,0.14)",
    };

    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#BB86FC",
        OnPrimary = "#000000",
        PrimaryContainer = "#3700B3",
        OnPrimaryContainer = "#FFFFFF",
        Secondary = "#03DAC6",
        OnSecondary = "#000000",
        SecondaryContainer = "#00504D",
        OnSecondaryContainer = "#B2FFF5",
        Tertiary = "#03DAC6",
        OnTertiary = "#000000",
        TertiaryContainer = "#00504D",
        OnTertiaryContainer = "#B2FFF5",
        Error = "#CF6679",
        OnError = "#000000",
        ErrorContainer = "#8C1D2A",
        OnErrorContainer = "#FFDAD6",
        Success = "#81C784",
        OnSuccess = "#00390A",
        SuccessContainer = "#1B5E20",
        OnSuccessContainer = "#C8E6C9",
        Warning = "#FFB74D",
        OnWarning = "#3E2500",
        WarningContainer = "#6D3B00",
        OnWarningContainer = "#FFE0B2",
        Info = "#4FC3F7",
        OnInfo = "#00344D",
        InfoContainer = "#014A6B",
        OnInfoContainer = "#B3E5FC",
        Surface = "#121212",
        // 87% white over #121212 - the dark high-emphasis level, mirroring #212121 on the light side.
        // #E6E1E5 is Material 3's dark on-surface and had been carried in from the reference package.
        OnSurface = "#E0E0E0",
        SurfaceVariant = "#2C2C2C",
        OnSurfaceVariant = "#BDBDBD",
        OnSurfaceVariant2 = "#A3A3A3",
        SurfaceContainerLowest = "#0D0D0D",
        SurfaceContainerLow = "#1E1E1E",
        SurfaceContainer = "#242424",
        SurfaceContainerHigh = "#2C2C2C",
        SurfaceContainerHighest = "#333333",
        SurfaceBright = "#333333",
        SurfaceDim = "#121212",
        PrimaryFixed = "#3700B3",
        PrimaryFixedDim = "#BB86FC",
        OnPrimaryFixed = "#FFFFFF",
        OnPrimaryFixedVariant = "#FFFFFF",
        SecondaryFixed = "#018786",
        SecondaryFixedDim = "#03DAC6",
        OnSecondaryFixed = "#FFFFFF",
        OnSecondaryFixedVariant = "#FFFFFF",
        TertiaryFixed = "#B2DFDB",
        TertiaryFixedDim = "#03DAC6",
        OnTertiaryFixed = "#00201E",
        OnTertiaryFixedVariant = "#00201E",
        Background = "#121212",
        OnBackground = "#E0E0E0",
        Outline = "#8A8A8A",
        OutlineVariant = "#3A3A3A",
        InverseSurface = "#E0E0E0",
        InverseOnSurface = "#121212",
        InversePrimary = "#6200EE",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.2)",
        ShadowPenumbra = "rgba(0,0,0,0.14)",
    };

    private static TypeStyle T(string font, string weight, string size, string height, string spacing) =>
        new() { FontFamily = font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = spacing };
}
