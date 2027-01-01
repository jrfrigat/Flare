using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

// Component token values for MaterialDesign2Tokens.
internal static partial class MaterialDesign2TokensTokenData
{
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

    internal static readonly MotionTokens Motion = new()
    {
        EasingStandard = MaterialDesign2TokensTokenBase.CurveStandard,
        EasingDecelerate = MaterialDesign2TokensTokenBase.CurveDecelerate,
        EasingAccelerate = MaterialDesign2TokensTokenBase.CurveAccelerate,
        EasingEmphasized = "cubic-bezier(0.4, 0, 0.6, 1)", // MD2 "sharp"
        EasingEmphasizedDecelerate = MaterialDesign2TokensTokenBase.CurveDecelerate,
        EasingEmphasizedAccelerate = MaterialDesign2TokensTokenBase.CurveAccelerate,
        EasingSubtle = MaterialDesign2TokensTokenBase.CurveStandard,
        EasingSubtleDecelerate = MaterialDesign2TokensTokenBase.CurveDecelerate,
        EasingSubtleAccelerate = MaterialDesign2TokensTokenBase.CurveAccelerate,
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
        EasingSpringFast = MaterialDesign2TokensTokenBase.CurveStandard,
        EasingSpring = MaterialDesign2TokensTokenBase.CurveStandard,
        EasingSpringSlow = MaterialDesign2TokensTokenBase.CurveStandard,
        DurationSpringFast = "150ms",
        DurationSpring = "250ms",
        DurationSpringSlow = "375ms",

        // mdc-dialog: 150ms pop in, 75ms fade out.
        Dialog = new() { Enter = MaterialDesign2TokensTokenBase.PopIn("150ms", "150ms"), Exit = MaterialDesign2TokensTokenBase.FadeOut },
        Sheet = MaterialDesign2TokensTokenBase.EdgeMotion,
        Menu = MaterialDesign2TokensTokenBase.MenuMotion,
        Popover = MaterialDesign2TokensTokenBase.MenuMotion,
        // mdc-tooltip: waits SHOW_DELAY_MS (500) and HIDE_DELAY_MS (600), then the same pop.
        Tooltip = new()
        {
            Enter = MaterialDesign2TokensTokenBase.PopIn("150ms", "150ms") with { Delay = "500ms", FadeDelay = "500ms" },
            Exit = MaterialDesign2TokensTokenBase.FadeOut with { FadeDelay = "600ms" },
        },
        // mdc-snackbar: 150ms pop in, 75ms fade out.
        Snackbar = new() { Enter = MaterialDesign2TokensTokenBase.PopIn("150ms", "150ms"), Exit = MaterialDesign2TokensTokenBase.FadeOut },
        Drawer = MaterialDesign2TokensTokenBase.EdgeMotion,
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
        LabelXs = MaterialDesign2TokensTokenBase.Typography.LabelLarge,
        LabelSm = MaterialDesign2TokensTokenBase.Typography.LabelLarge,
        LabelMd = MaterialDesign2TokensTokenBase.Typography.LabelLarge,
        LabelLg = MaterialDesign2TokensTokenBase.Typography.LabelLarge,
        LabelXl = MaterialDesign2TokensTokenBase.Typography.LabelLarge,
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
        Shadow = MaterialDesign2TokensTokenBase.Dp6,
        HoverShadow = "var(--flare-elevation-4)",
        PressedShadow = "var(--flare-elevation-5)",
    };
}
