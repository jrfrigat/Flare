using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;

namespace Flare.Theme.MaterialDesign3.Tokens;

// Component token values for MaterialDesign3Tokens.
internal static partial class MaterialDesign3TokensTokenData
{
    internal static readonly ShapeTokens Shape = new()
    {
        None = "0px",
        ExtraSmall = "4px",
        Small = "8px",
        Medium = "12px",
        Large = "16px",
        ExtraLarge = "28px",
        Full = "9999px",

        // Expressive reshapes its components as you interact with them - a button is a pill at rest,
        // a softer rectangle on hover and a tighter corner when pressed; a toggle button rounds into
        // a squircle on selection. This theme is therefore the one that turns the corner travel on,
        // and it rides the fast spring because a corner change is a spatial move.
        MorphDuration = "var(--flare-motion-duration-spring-fast)",
        MorphEasing = "var(--flare-motion-easing-spring-fast)",
    };

    // Geometry only; shadow color comes from the active ColorScheme via
    // --flare-shadow-umbra (key, alpha 0.3) and --flare-shadow-penumbra (ambient, alpha 0.15).
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0px 1px 2px var(--flare-shadow-umbra), 0px 1px 3px 1px var(--flare-shadow-penumbra)",
        Level2 = "0px 1px 2px var(--flare-shadow-umbra), 0px 2px 6px 2px var(--flare-shadow-penumbra)",
        Level3 = "0px 4px 8px 3px var(--flare-shadow-penumbra), 0px 1px 3px var(--flare-shadow-umbra)",
        Level4 = "0px 6px 10px 4px var(--flare-shadow-penumbra), 0px 2px 3px var(--flare-shadow-umbra)",
        Level5 = "0px 8px 12px 6px var(--flare-shadow-penumbra), 0px 4px 4px var(--flare-shadow-umbra)",
    };

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = "cubic-bezier(0.2, 0, 0, 1)",      // standard
        EasingDecelerate = MaterialDesign3TokensTokenBase.CurveStandardDecelerate,         // standard-decelerate
        EasingAccelerate = MaterialDesign3TokensTokenBase.CurveStandardAccelerate,         // standard-accelerate
        EasingEmphasized = MaterialDesign3TokensTokenBase.CurveEmphasized,                 // emphasized (as played by the components)
        EasingEmphasizedDecelerate = MaterialDesign3TokensTokenBase.CurveEmphasizedDecelerate,
        EasingEmphasizedAccelerate = MaterialDesign3TokensTokenBase.CurveEmphasizedAccelerate,
        EasingSubtle = "cubic-bezier(0.4, 0, 0.2, 1)",      // legacy
        EasingSubtleDecelerate = "cubic-bezier(0, 0, 0.2, 1)", // legacy-decelerate
        EasingSubtleAccelerate = "cubic-bezier(0.4, 0, 1, 1)", // legacy-accelerate
        EasingLinear = "linear",                            // linear
        EasingStepEnd = "steps(1, end)",                    // discrete change at the end
        EasingStepStart = "steps(1, start)",                // discrete change at the start

        DurationStateChange = "100ms", // short2
        DurationSmallMove = "200ms",   // short4
        DurationEnterSmall = "250ms",  // medium1
        DurationEnterMedium = "400ms", // medium4
        DurationEnterLarge = "500ms",  // long2
        DurationExitSmall = "150ms",   // short3
        DurationExitMedium = "200ms",  // short4
        DurationExitLarge = "250ms",   // medium1
        DurationCycle = "1568ms",      // md-circular-progress container rotation
        DurationCycleLong = "2000ms",  // md-linear-progress indeterminate pass

        // Standard-scheme spatial springs (fast 1400 / default 700 / slow 300, damping 0.9), sampled from a
        // damped harmonic oscillator into linear() so the browser plays the real curve. Each is sampled over
        // its own duration below, so the two must move together. The Expressive theme replaces them with its
        // own scheme; the effects springs are critically damped and add nothing a bezier does not.
        EasingSpringFast = "linear(0, 0.0238, 0.0828, 0.1622, 0.2516, 0.3436, 0.4331, 0.517, 0.5936, 0.6619, 0.7218, 0.7734, 0.8174, 0.8544, 0.8852, 0.9104, 0.931, 0.9476, 0.9608, 0.9712, 0.9793, 0.9856, 0.9903, 0.9939, 0.9965, 0.9983, 0.9996, 1.0005, 1.001, 1.0013, 1.0015, 1.0015, 1)",
        EasingSpring = "linear(0, 0.0189, 0.0668, 0.133, 0.2094, 0.2902, 0.3711, 0.4493, 0.5227, 0.5903, 0.6515, 0.706, 0.7541, 0.7959, 0.8321, 0.8629, 0.8891, 0.911, 0.9293, 0.9445, 0.9569, 0.967, 0.9751, 0.9816, 0.9867, 0.9907, 0.9938, 0.9961, 0.9979, 0.9992, 1.0001, 1.0007, 1)",
        EasingSpringSlow = "linear(0, 0.016, 0.0572, 0.1151, 0.1831, 0.2563, 0.3308, 0.4041, 0.4743, 0.5401, 0.6009, 0.6562, 0.7059, 0.7502, 0.7893, 0.8235, 0.8531, 0.8786, 0.9005, 0.919, 0.9347, 0.9478, 0.9587, 0.9677, 0.9751, 0.9811, 0.9859, 0.9898, 0.9928, 0.9952, 0.9971, 0.9985, 1)",
        DurationSpringFast = "200ms",
        DurationSpring = "250ms",
        DurationSpringSlow = "350ms",

        // md-dialog: slides 50px down from above over long2 emphasized while the container grows open from 35%
        // and fades in within 50ms; closes in 150ms emphasized-accelerate, fading in the last 50ms.
        Dialog = new()
        {
            Enter = MaterialDesign3TokensTokenBase.Still with { Duration = "500ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasized, Offset = "50px", Opacity = "0", Reveal = "35%", FadeDuration = "50ms" },
            Exit = MaterialDesign3TokensTokenBase.Still with { Duration = "150ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasizedAccelerate, Offset = "50px", Opacity = "0", Reveal = "35%", FadeDelay = "100ms", FadeDuration = "50ms" },
        },
        // Sheets and the modal drawer enter from their edge on emphasized-decelerate over long2 and leave on
        // emphasized-accelerate over short4 - the M3 transition rule for large surfaces entering and exiting.
        Sheet = new()
        {
            Enter = MaterialDesign3TokensTokenBase.Still with { Duration = "500ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasizedDecelerate, Offset = "100%" },
            Exit = MaterialDesign3TokensTokenBase.Still with { Duration = "200ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasizedAccelerate, Offset = "100%" },
        },
        Menu = MaterialDesign3TokensTokenBase.MenuMotion,
        // Select, autocomplete and date-picker panels are md-menu surfaces in Material 3.
        Popover = MaterialDesign3TokensTokenBase.MenuMotion,
        // A plain tooltip waits out a hover, then scales up from 80% and fades in on standard-decelerate.
        Tooltip = new()
        {
            Enter = MaterialDesign3TokensTokenBase.Still with { Delay = "500ms", Duration = "150ms", Easing = MaterialDesign3TokensTokenBase.CurveStandardDecelerate, Scale = "0.8", Opacity = "0", FadeDelay = "500ms", FadeDuration = "150ms", FadeEasing = MaterialDesign3TokensTokenBase.CurveStandardDecelerate },
            Exit = MaterialDesign3TokensTokenBase.Still with { Opacity = "0", FadeDuration = "100ms", FadeEasing = MaterialDesign3TokensTokenBase.CurveStandardAccelerate },
        },
        // Snackbar (MDC BaseTransientBottomBar, slide mode): slides its own height over long2 on the emphasized
        // curve both ways, fading in over 150ms and out over medium1.
        Snackbar = new()
        {
            Enter = MaterialDesign3TokensTokenBase.Still with { Duration = "500ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasized, Offset = "100%", Opacity = "0", FadeDuration = "150ms", FadeEasing = MaterialDesign3TokensTokenBase.CurveEmphasized },
            Exit = MaterialDesign3TokensTokenBase.Still with { Duration = "500ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasized, Offset = "100%", Opacity = "0", FadeDelay = "250ms", FadeDuration = "250ms", FadeEasing = MaterialDesign3TokensTokenBase.CurveEmphasized },
        },
        Drawer = new()
        {
            Enter = MaterialDesign3TokensTokenBase.Still with { Duration = "500ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasizedDecelerate, Offset = "100%" },
            Exit = MaterialDesign3TokensTokenBase.Still with { Duration = "200ms", Easing = MaterialDesign3TokensTokenBase.CurveEmphasizedAccelerate, Offset = "100%" },
        },
    };

    internal static readonly StateTokens State = new()
    {
        HoverOpacity = "0.08",
        SelectedOpacity = "0.12",
        FocusOpacity = "0.10",   // MD3 state layer: focus = 10%
        PressedOpacity = "0.10", // MD3 state layer: pressed = 10%
        DraggedOpacity = "0.16",
        DisabledOpacity = "0.38",
        DisabledContainerOpacity = "0.12",
        // State-layer paint = a translucent currentColor wash at each state's opacity (the Material model).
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

    internal static readonly ButtonTokens Button = new()
    {
        // Baseline M3 does not reshape a selected button - swapping round and square on selection is an
        // Expressive behaviour, stated in that theme - so a selected button keeps the corners it stands in.
        SelectedRadiusXs = "calc(var(--flare-btn-height-xs) / 2)",
        SelectedRadiusSm = "calc(var(--flare-btn-height-sm) / 2)",
        SelectedRadiusMd = "calc(var(--flare-btn-height-md) / 2)",
        SelectedRadiusLg = "calc(var(--flare-btn-height-lg) / 2)",
        SelectedRadiusXl = "calc(var(--flare-btn-height-xl) / 2)",
        LoadingOpacity = "0.8",
        // Compose ButtonDefaults.MinWidth = 58.dp, the baseline redline for the spec size. Flare's
        // extension steps around Md stay content-sized.
        MinWidthMd = "3.625rem",
        // A text button takes half the contained padding: 12dp against 24dp at M (md.comp.text-button),
        // and the same halving across the rest of the ladder.
        TextPaddingInlineXs = "0.375rem",
        TextPaddingInlineSm = "0.5rem",
        TextPaddingInlineMd = "0.75rem",
        TextPaddingInlineLg = "0.875rem",
        TextPaddingInlineXl = "1rem",
        // 8dp between icon and label (md.comp.button.icon-label-space).
        GapXs = "0.5rem",
        GapSm = "0.5rem",
        GapMd = "0.5rem",
        GapLg = "0.5rem",
        GapXl = "0.5rem",

        // Baseline M3 has ONE button, 40dp tall (md.comp.filled-button.container.height), and Md is the
        // size every button takes by default, so Md is that button. The other steps are Flare's ramp
        // around it - the Expressive theme states its own 32/40/56/96/136dp one - with Xl at the FAB's
        // 56dp.
        HeightXs = "2rem",       // 32dp
        HeightSm = "2.25rem",    // 36dp
        HeightMd = "2.5rem",     // 40dp (spec)
        HeightLg = "3rem",       // 48dp
        HeightXl = "3.5rem",     // 56dp

        // 24dp leading and trailing space at Md (md-filled-button leading-space).
        PaddingInlineXs = "0.75rem",
        PaddingInlineSm = "1rem",
        PaddingInlineMd = "1.5rem",  // 24dp (spec)
        PaddingInlineLg = "1.75rem",
        PaddingInlineXl = "2rem",

        // Per-corner radii: a fully rounded capsule at all 5 sizes, expressed as half the size's own
        // height rather than through the Shape.Full scale.
        //
        // The distinction is invisible at rest and decisive in motion. Shape.Full is 9999px, and the
        // browser clamps a radius that large down to half the height when it paints - so the pill
        // looks right either way. But now that these corners animate toward the hover and pressed
        // radii, the value being interpolated matters: from 9999px nothing changes on screen until
        // the number falls under the clamp, which happens in the last fraction of a percent of the
        // duration and arrives as a snap. Half the height interpolates through values that are
        // actually painted, so the morph is the morph it was specified to be. The split button hit
        // the same trap in its static form.
        RadiusXs = CornerRadiusTokens.All("calc(var(--flare-btn-height-xs) / 2)"),
        RadiusSm = CornerRadiusTokens.All("calc(var(--flare-btn-height-sm) / 2)"),
        RadiusMd = CornerRadiusTokens.All("calc(var(--flare-btn-height-md) / 2)"),
        RadiusLg = CornerRadiusTokens.All("calc(var(--flare-btn-height-lg) / 2)"),
        RadiusXl = CornerRadiusTokens.All("calc(var(--flare-btn-height-xl) / 2)"),

        // Focus outline and shadow settings
        FocusOutline = "3px solid var(--flare-color-primary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
        // md.comp.*-button.disabled: the container on-surface at 12%, the label and icon on-surface at 38%,
        // the outline on-surface at 12% - a repaint, not a fade of the whole control.
        DisabledOpacity = "1",
        DisabledRepaint = "100%",

        // An icon beside a label is 18dp (md.comp.filled-button.with-icon.icon.size); a lone glyph in an
        // icon button of the same 40dp is 24dp (md.comp.icon-button.icon.size).
        IconSizeXs = "1.125rem", // 18dp
        IconSizeSm = "1.125rem", // 18dp
        IconSizeMd = "1.125rem", // 18dp (spec)
        IconSizeLg = "1.25rem",  // 20dp
        IconSizeXl = "1.5rem",   // 24dp
        IconOnlyIconSizeXs = "1.25rem", // 20dp
        IconOnlyIconSizeSm = "1.5rem",  // 24dp
        IconOnlyIconSizeMd = "1.5rem",  // 24dp (spec)
        IconOnlyIconSizeLg = "1.5rem",  // 24dp
        IconOnlyIconSizeXl = "1.75rem", // 28dp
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

        // The icon side of a contained button is 16dp against 24dp on the label side (with-leading-icon
        // leading-space). A text button keeps its 12dp on the icon side, so it tucks nothing.
        IconInset = "0.5rem",
        TextIconInset = "0",

        // The icon-button toggle table (md.comp.icon-button toggles): a filled toggle at rest sits on
        // surface-container with an on-surface-variant glyph, and a tonal one keeps the tonal container
        // while off and drops to the tone itself when selected. Without these the shared defaults would
        // put an unselected filled toggle on surface-container-highest and a selected tonal one on the
        // tonal container.
        FilledUnselectedBg = "var(--flare-color-surface-container)",
        FilledUnselectedColor = "var(--flare-color-on-surface-variant)",
        TonalUnselectedBg = "var(--flare-color-secondary-container)",
        TonalUnselectedColor = "var(--flare-color-on-secondary-container)",
        TonalSelectedBg = "var(--flare-color-secondary)",
        TonalSelectedColor = "var(--flare-color-on-secondary)",

        // Baseline M3 uses the one button type style at every size. Ramping the label up to
        // title-medium / headline-small / headline-large is an Expressive behaviour and lives in
        // the Expressive theme, which is what "Expressive overrides only what it needs" means.
        LabelXs = MaterialDesign3TokensTokenBase.Typography.LabelLarge,
        LabelSm = MaterialDesign3TokensTokenBase.Typography.LabelLarge,
        LabelMd = MaterialDesign3TokensTokenBase.Typography.LabelLarge,
        LabelLg = MaterialDesign3TokensTokenBase.Typography.LabelLarge,
        LabelXl = MaterialDesign3TokensTokenBase.Typography.LabelLarge,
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
        // Standard: the spec's between-space tightens as the buttons grow - 18/12/8/8/8dp, the
        // `md.comp.button-group.standard.<size>.between-space` ramp. The group sizes come from the
        // buttons inside it, so the values are stated per size step rather than computed.
        StandardGapXs = "1.125rem", // 18dp
        StandardGapSm = "0.75rem",  // 12dp
        StandardGapMd = "0.5rem",   // 8dp
        StandardGapLg = "0.5rem",   // 8dp
        StandardGapXl = "0.5rem",   // 8dp

        // Connected: the spec's 2dp seam, capsule ends, and interior corners that ramp with the size.
        // A selected segment goes fully round - the spec's "selected inner corner size = 50%" - which is
        // the same capsule arithmetic the ends use.
        ConnectedGap = "0.125rem", // 2dp
        ConnectedOverlap = "0",
        ConnectedOuterRadius = "calc(var(--_flare-btn-height, var(--flare-btn-height-md, 3rem)) / 2)",
        ConnectedSelectedRadius = "calc(var(--_flare-btn-height, var(--flare-btn-height-md, 3rem)) / 2)",
        ConnectedInnerRadiusXs = "0.5rem",  // 8dp
        ConnectedInnerRadiusSm = "0.5rem",  // 8dp
        ConnectedInnerRadiusMd = "0.5rem",  // 8dp
        ConnectedInnerRadiusLg = "1rem",    // 16dp
        ConnectedInnerRadiusXl = "1.25rem", // 20dp
        // A pressed segment tightens further, by the group's own numbers rather than the lone button's.
        ConnectedPressedRadiusXs = "0.25rem", // 4dp
        ConnectedPressedRadiusSm = "0.25rem", // 4dp
        ConnectedPressedRadiusMd = "0.25rem", // 4dp
        ConnectedPressedRadiusLg = "0.75rem", // 12dp
        ConnectedPressedRadiusXl = "1rem",    // 16dp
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

        // Main: outer LEFT corners = Button radius (forwarded), inner RIGHT = inner corner (spec 4/4/4/8/12dp)
        MainRadiusXs = new() { TopLeft = "var(--flare-btn-radius-xs-top-left)", BottomLeft = "var(--flare-btn-radius-xs-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusSm = new() { TopLeft = "var(--flare-btn-radius-sm-top-left)", BottomLeft = "var(--flare-btn-radius-sm-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusMd = new() { TopLeft = "var(--flare-btn-radius-md-top-left)", BottomLeft = "var(--flare-btn-radius-md-bottom-left)", TopRight = "0.25rem", BottomRight = "0.25rem" },
        MainRadiusLg = new() { TopLeft = "var(--flare-btn-radius-lg-top-left)", BottomLeft = "var(--flare-btn-radius-lg-bottom-left)", TopRight = "0.5rem", BottomRight = "0.5rem" },
        MainRadiusXl = new() { TopLeft = "var(--flare-btn-radius-xl-top-left)", BottomLeft = "var(--flare-btn-radius-xl-bottom-left)", TopRight = "0.75rem", BottomRight = "0.75rem" },

        // Trigger: inner LEFT = inner corner, outer RIGHT = Button radius (forwarded)
        TriggerRadiusXs = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-xs-top-right)", BottomRight = "var(--flare-btn-radius-xs-bottom-right)" },
        TriggerRadiusSm = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-sm-top-right)", BottomRight = "var(--flare-btn-radius-sm-bottom-right)" },
        TriggerRadiusMd = new() { TopLeft = "0.25rem", BottomLeft = "0.25rem", TopRight = "var(--flare-btn-radius-md-top-right)", BottomRight = "var(--flare-btn-radius-md-bottom-right)" },
        TriggerRadiusLg = new() { TopLeft = "0.5rem", BottomLeft = "0.5rem", TopRight = "var(--flare-btn-radius-lg-top-right)", BottomRight = "var(--flare-btn-radius-lg-bottom-right)" },
        TriggerRadiusXl = new() { TopLeft = "0.75rem", BottomLeft = "0.75rem", TopRight = "var(--flare-btn-radius-xl-top-right)", BottomRight = "var(--flare-btn-radius-xl-bottom-right)" },
    };

    // The chevron keeps the default ramp: the button icon size of the same step, which is exactly what
    // this theme's split caret uses.
    internal static readonly MenuButtonTokens MenuButton = new();

    // MD3: round rest shape, morphs into a squircle on selection (values = record defaults).
    // Only the segmented container's own chrome: the buttons inside it are buttons and read the button
    // family for everything else.
    internal static readonly ToggleButtonTokens ToggleButton = new()
    {
    };
}
