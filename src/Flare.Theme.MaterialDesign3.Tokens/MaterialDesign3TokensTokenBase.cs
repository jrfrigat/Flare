using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;

namespace Flare.Theme.MaterialDesign3.Tokens;

// Shared base values and helpers for MaterialDesign3Tokens.
internal static class MaterialDesign3TokensTokenBase
{
    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        // md.sys.typescale tracking is absolute, in rem: -0.25px on Display Large whatever its size. Material 2
        // states tracking relative to the font size (em); written in em here it grew 3.5x on the display steps.
        DisplayLarge = T("Roboto", "400", "3.5625rem", "4rem", "-0.015625rem"),
        DisplayMedium = T("Roboto", "400", "2.8125rem", "3.25rem", "0rem"),
        DisplaySmall = T("Roboto", "400", "2.25rem", "2.75rem", "0rem"),
        HeadlineLarge = T("Roboto", "400", "2rem", "2.5rem", "0rem"),
        HeadlineMedium = T("Roboto", "400", "1.75rem", "2.25rem", "0rem"),
        HeadlineSmall = T("Roboto", "400", "1.5rem", "2rem", "0rem"),
        TitleLarge = T("Roboto", "400", "1.375rem", "1.75rem", "0rem"),
        TitleMedium = T("Roboto", "500", "1rem", "1.5rem", "0.009375rem"),
        TitleSmall = T("Roboto", "500", "0.875rem", "1.25rem", "0.00625rem"),
        BodyLarge = T("Roboto", "400", "1rem", "1.5rem", "0.03125rem"),
        BodyMedium = T("Roboto", "400", "0.875rem", "1.25rem", "0.015625rem"),
        BodySmall = T("Roboto", "400", "0.75rem", "1rem", "0.025rem"),
        LabelLarge = T("Roboto", "500", "0.875rem", "1.25rem", "0.00625rem"),
        LabelMedium = T("Roboto", "500", "0.75rem", "1rem", "0.03125rem"),
        LabelSmall = T("Roboto", "500", "0.6875rem", "1rem", "0.03125rem"),
    };

    // md.sys.motion easings (@material/web tokens). Emphasized is the one exception: the token aliases it to
    // standard because the real curve is a path, and the components themselves play (.3, 0, 0, 1) instead.
    internal const string CurveEmphasized = "cubic-bezier(0.3, 0, 0, 1)";

    internal const string CurveEmphasizedDecelerate = "cubic-bezier(0.05, 0.7, 0.1, 1)";

    internal const string CurveEmphasizedAccelerate = "cubic-bezier(0.3, 0, 0.8, 0.15)";

    internal const string CurveStandardDecelerate = "cubic-bezier(0, 0, 0, 1)";

    internal const string CurveStandardAccelerate = "cubic-bezier(0.3, 0, 1, 1)";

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

    // md-menu: the surface grows open from nothing over the long2 emphasized travel while the container fades
    // in within the first 50ms; on close it shrinks to 35% and fades in the last 50ms.
    internal static readonly SurfaceMotionTokens MenuMotion = new()
    {
        Enter = Still with { Duration = "500ms", Easing = CurveEmphasized, Opacity = "0", Reveal = "0%", FadeDuration = "50ms" },
        Exit = Still with { Duration = "150ms", Easing = CurveEmphasizedAccelerate, Opacity = "0", Reveal = "35%", FadeDelay = "100ms", FadeDuration = "50ms" },
    };

    internal static readonly MenuTokens Menu = new()
    {
        GroupDivider = "none",
        ListboxGroupHeaderWeight = "600",
        ListboxGroupHeaderSpacing = "0.05em",
        ListboxCheckSize = "1.15em",
        // Flush against the anchor, as material-web md-menu places it (x/y offset 0).
        PanelOffset = "0px",
        // Baseline M3 is one classic surface: a 4dp panel with square items and no group islands.
        // The 16dp panel, the rounded items and the floating group sections are Expressive, and the
        // Expressive theme states them.
        PanelMinWidth = "7rem",                       // 112dp
        PanelPaddingInline = "0",                     // md-menu: items run edge to edge
        PanelPaddingBlock = "0.5rem",                 // md-menu top/bottom space 8dp
        ItemHeight = "3rem",                          // item height 48dp (MD3 list-item)
        ItemPaddingBlock = "0.5rem",                  // top/bottom 8dp
        ItemGapBetween = "0",
        ItemRadius = "0",
        ItemRadiusEnd = "0",
        GroupRadius = "0",
        GroupPadding = "0",
        // Groups are sections of the one panel, marked by spacing alone - not the Expressive
        // "island" model, where each group is its own rounded, elevated surface on a transparent
        // backing panel.
        GroupBg = "transparent",
        GroupGap = "0",
        GroupShadow = "none",
        // Neutral baseline members, carried explicitly because the core record ships no defaults.
        EnterAnimation = "flare-menu-in",
        ItemIconSize = "1.5rem", // md.comp.menu.list-item.*-icon.size 24dp
        ItemFocusRingThickness = "3px",
        ItemFocusRingOffset = "-3px",
    };

    internal static readonly TooltipTokens Tooltip = new()
    {
        MaxWidth = "18rem",
        // md.comp.plain-tooltip has no elevation: the inverse-surface chip stands out on its own.
        Shadow = "none",
    };

    internal static readonly PopoverTokens Popover = new()
    {
    };

    internal static readonly DrawerTokens Drawer = new()
    {
        Width = "360px",
        MiniWidth = "72px",
        // The M3 navigation drawer is a surface-container-low panel against a surface background; the tone
        // step is the separation, and the spec draws no divider on either edge.
        Border = "none",
        SectionBorder = "none",
    };

    internal static readonly SnackbarTokens Snackbar = new()
    {
        MinHeight = "3rem",
        PaddingBlock = "0.875rem",
        CloseOpacity = "0.75",
        MinWidth = "20rem",
        MaxWidth = "36rem",
        ProviderOffset = "0px",
        // Material has no status roles, so the intents use the accent containers.
        SuccessBg = "var(--flare-color-secondary-container)",
        SuccessColor = "var(--flare-color-on-secondary-container)",
        WarningBg = "var(--flare-color-tertiary-container)",
        WarningColor = "var(--flare-color-on-tertiary-container)",
        InfoBg = "var(--flare-color-primary-container)",
        InfoColor = "var(--flare-color-on-primary-container)",
    };

    internal static readonly DialogTokens Dialog = new()
    {
        IconSize = "1.5rem",
        MinWidth = "17.5rem",
        MinHeight = "10rem",
        MaxWidthXs = "20rem",
        MaxWidthSm = "28rem",
        MaxWidthMd = "35rem",
        MaxWidthLg = "50rem",
        MaxWidthXl = "70rem",
        CloseSize = "2rem",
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

    internal static TypeStyle T(string font, string weight, string size, string height, string spacing) =>
        new() { FontFamily = font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = spacing };
}
