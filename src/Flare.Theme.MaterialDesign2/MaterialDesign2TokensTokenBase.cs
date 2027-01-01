using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

// Shared base values and helpers for MaterialDesign2Tokens.
internal static class MaterialDesign2TokensTokenBase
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

    // ---- Motion: the Material Design 2 standard / decelerate / accelerate / sharp curves. ----
    // Material 2 has one level of expression, so the emphasized and subtle roles repeat its only
    // decelerate and accelerate curves rather than inventing new ones.
    internal const string CurveStandard = "cubic-bezier(0.4, 0, 0.2, 1)";

    internal const string CurveDecelerate = "cubic-bezier(0, 0, 0.2, 1)";

    internal const string CurveAccelerate = "cubic-bezier(0.4, 0, 1, 1)";

    // A surface phase that neither moves nor fades; each family states only what it changes.
    internal static readonly MotionPhaseTokens Still = new()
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
    internal static MotionPhaseTokens PopIn(string duration, string fade) =>
        Still with { Duration = duration, Easing = CurveDecelerate, Scale = "0.8", Opacity = "0", FadeDuration = fade };

    internal static readonly MotionPhaseTokens FadeOut = Still with { Opacity = "0", FadeDuration = "75ms" };

    // mdc-menu-surface: 120ms scale-up with a 30ms fade, 75ms fade out. Select and autocomplete panels are
    // menu surfaces in MDC.
    internal static readonly SurfaceMotionTokens MenuMotion = new() { Enter = PopIn("120ms", "30ms"), Exit = FadeOut };

    // mdc-drawer (modal): slides its width in over 250ms on deceleration and out over 200ms on acceleration.
    internal static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "250ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "200ms", Easing = CurveAccelerate, Offset = "100%" },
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

    // Drag: MD3 gives a dragged object elevation 4 and leaves a dimmed silhouette behind it. The drop
    // target reads the primary state layer at the DRAGGED opacity - the one MD3 already defines for
    // exactly this state - so the target's tint and a card's own dragged state stay in step.
    internal static readonly DragTokens Drag = new()
    {
        SourceOpacity = "0.4",
        PreviewOpacity = "1",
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

    // The Material dp shadows the six-level scale has no room for. Same three-layer recipe as the
    internal const string Dp6 = "0 3px 5px -1px rgba(0,0,0,0.2), 0 6px 10px 0 rgba(0,0,0,0.14), 0 1px 18px 0 rgba(0,0,0,0.12)";

    internal static TypeStyle T(string font, string weight, string size, string height, string spacing) =>
        new() { FontFamily = font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = spacing };
}
