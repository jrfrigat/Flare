using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

// Shared base values and helpers for FluentUI2Tokens.
internal static class FluentUI2TokensTokenBase
{
    // Fluent 2 type ramp (Segoe UI): every size/line-height/weight is a real Fluent token
    // (fontSizeBase/Hero + lineHeightBase/Hero, Semibold 600 headings, Regular 400 body). The MD-style
    // role names map onto Fluent's named text styles largeTitle..caption2.
    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("Segoe UI", "600", "2.5rem", "3.25rem", "0em"),     // largeTitle 40/52
        DisplayMedium = T("Segoe UI", "600", "2rem", "2.5rem", "0em"),       // title1 32/40
        DisplaySmall = T("Segoe UI", "600", "1.75rem", "2.25rem", "0em"),    // title2 28/36
        HeadlineLarge = T("Segoe UI", "600", "1.5rem", "2rem", "0em"),       // title3 24/32
        HeadlineMedium = T("Segoe UI", "600", "1.25rem", "1.75rem", "0em"),  // subtitle1 20/28
        HeadlineSmall = T("Segoe UI", "600", "1rem", "1.375rem", "0em"),     // subtitle2 16/22
        TitleLarge = T("Segoe UI", "600", "1rem", "1.375rem", "0em"),        // subtitle2 16/22
        TitleMedium = T("Segoe UI", "600", "0.875rem", "1.25rem", "0em"),    // body1Strong 14/20
        TitleSmall = T("Segoe UI", "600", "0.75rem", "1rem", "0em"),         // caption1Strong 12/16
        BodyLarge = T("Segoe UI", "400", "1rem", "1.375rem", "0em"),         // body2 16/22
        BodyMedium = T("Segoe UI", "400", "0.875rem", "1.25rem", "0em"),     // body1 14/20 (default)
        BodySmall = T("Segoe UI", "400", "0.75rem", "1rem", "0em"),          // caption1 12/16
        LabelLarge = T("Segoe UI", "600", "0.875rem", "1.25rem", "0em"),     // body1Strong 14/20
        LabelMedium = T("Segoe UI", "600", "0.75rem", "1rem", "0em"),        // caption1Strong 12/16
        LabelSmall = T("Segoe UI", "400", "0.625rem", "0.875rem", "0em"),    // caption2 10/14
    };

    // Fluent 2 motion: the nine named curves and the durationUltraFast..durationUltraSlow ramp of
    // @fluentui/tokens, placed by role.
    internal const string CurveDecelerateMid = "cubic-bezier(0, 0, 0, 1)";

    internal const string CurveAccelerateMin = "cubic-bezier(0.8, 0, 0.78, 1)";

    internal const string CurveEasyEase = "cubic-bezier(0.33, 0, 0.67, 1)";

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

    // PopoverSurfaceMotion / MenuSurfaceMotion: slide 10px from the anchor and fade in over durationSlower on
    // curveDecelerateMid. They have no exit - the surface unmounts at once.
    internal static readonly SurfaceMotionTokens AnchoredMotion = new()
    {
        Enter = Still with { Duration = "400ms", Easing = CurveDecelerateMid, Offset = "10px", Opacity = "0", FadeDuration = "400ms", FadeEasing = CurveDecelerateMid },
        Exit = Still with { Opacity = "0" },
    };

    // drawerMotions: slide in the drawer's own size and fade, curveDecelerateMid in and curveAccelerateMin out,
    // durationSlow for the default (medium) size. A bottom sheet is the same drawer at position="bottom".
    internal static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "300ms", Easing = CurveDecelerateMid, Offset = "100%", Opacity = "0", FadeDuration = "300ms", FadeEasing = CurveDecelerateMid },
        Exit = Still with { Duration = "300ms", Easing = CurveAccelerateMin, Offset = "100%", Opacity = "0", FadeDuration = "300ms", FadeEasing = CurveAccelerateMin },
    };

    internal static readonly MenuTokens Menu = new()
    {
        GroupDivider = "none",
        ListboxGroupHeaderWeight = "600",
        ListboxGroupHeaderSpacing = "0.05em",
        ListboxCheckSize = "1.15em",
        // No authoritative Fluent 2 figure for the flyout gap; keeps the 4px the menu has always used.
        PanelOffset = "0.25rem",
        PanelMinWidth = "10rem",
        EnterAnimation = "flare-menu-in-fade",
        PanelRadius = "var(--flare-popover-radius, var(--flare-shape-small))",
        PanelPaddingBlock = "0.25rem",
        PanelPaddingInline = "0.25rem",
        ItemHeight = "0",
        ItemPaddingBlock = "0.625rem",
        ItemGapBetween = "0rem",
        ItemIconSize = "1.25rem",
        ItemRadius = "0",
        ItemRadiusEnd = "0",
        GroupRadius = "0",
        GroupPadding = "0",
        GroupBg = "transparent",
        GroupGap = "0.5rem",
        GroupShadow = "none",
        GroupedPanelBg = "var(--flare-menu-panel-bg, var(--flare-color-surface-container))",
        GroupedPanelShadow = "var(--flare-menu-panel-shadow, var(--flare-elevation-2))",
        ItemLabelFont = "var(--flare-typescale-body-large-font)",
        ItemLabelWeight = "var(--flare-typescale-body-large-weight)",
        ItemLabelSize = "var(--flare-typescale-body-large-size)",
        ItemLabelHeight = "var(--flare-typescale-body-large-height)",
        ItemLabelSpacing = "var(--flare-typescale-body-large-spacing)",
        // createFocusOutlineStyle: a strokeWidthThick stroke in colorStrokeFocus2, black in light and white in dark.
        ItemFocusRingColor = "var(--flare-fluent-focus-stroke-color)",
        ItemFocusRingThickness = "2px",
        ItemFocusRingOffset = "-2px",
        // Fluent repaints a disabled item rather than fading it.
        ItemDisabledOpacity = "1",
    };

    // Drag: Fluent lifts a dragged object on shadow 16 (elevation 4 here) and shows it at reduced
    // opacity rather than dimming what it left behind as hard as MD3 does; the drop target is a subtle
    // brand tint with a brand outline.
    internal static readonly DragTokens Drag = new()
    {
        SourceOpacity = "0.5",
        PreviewOpacity = "0.85",
        ZoneActiveBackground =
            "color-mix(in srgb, var(--flare-color-primary) calc(var(--flare-state-hover-opacity) * 100%), transparent)",
    };

    // Spacing scale pinned to the Fluent UI 2 spacing ramp (spacingHorizontal*/spacingVertical*),
    // documented per Fluent token so it stays correct even if the shared default scale changes:
    //   None 0 | XXS 2 | XS 4 | SNudge 6 | S 8 | MNudge 10 | M 12 | L 16 | XL 20 | XXL 24 | XXXL 32 (px).
    // S24/S32 (48/64px) extend past Fluent's named ramp for large layout gaps.
    // Fluent's strokeWidthThin / strokeWidthThick, which is what its surfaces and selection states use.
    internal static readonly BorderTokens Border = new()
    {
        Width = "1px",
        WidthEmphasis = "2px",
        Style = "solid",
        Divider = "var(--flare-border-width) var(--flare-border-style) var(--flare-color-outline-variant)",
        Outline = "var(--flare-border-width) var(--flare-border-style) var(--flare-color-outline)",
    };

    // Tooltip / Avatar - Fluent uses the same neutral baseline as Material.
    internal static readonly TooltipTokens Tooltip = new()
    {
        MaxWidth = "18rem",
        // Fluent tooltip (normal appearance): colorNeutralBackground1 / colorNeutralForeground1 with its drop-shadow (shadow8 geometry). No rich tooltip in Fluent: the rich one is a popover surface at shadow16.
        Bg = "var(--flare-color-surface)",
        Color = "var(--flare-color-on-surface)",
        RichBg = "var(--flare-color-surface)",
        RichColor = "var(--flare-color-on-surface)",
        RichShadow = "0 0 2px var(--flare-shadow-penumbra), 0 8px 16px var(--flare-shadow-umbra)",
        Shadow = "0 0 2px var(--flare-shadow-penumbra), 0 4px 8px var(--flare-shadow-umbra)",
    };

    internal static readonly PopoverTokens Popover = new()
    {
        Radius = "var(--flare-shape-small)",
        // Fluent popover surface: colorNeutralBackground1 / colorNeutralForeground1 at shadow16.
        Bg = "var(--flare-color-surface)",
        Shadow = "0 0 2px var(--flare-shadow-penumbra), 0 8px 16px var(--flare-shadow-umbra)",
    };

    // Drawer / Snackbar - Fluent uses the Material baseline geometry (only the Snackbar radius differs).
    internal static readonly DrawerTokens Drawer = new()
    {
        Width = "360px",
        MiniWidth = "72px",
        Border = "1px solid var(--flare-color-outline-variant)",
        SectionBorder = "1px solid var(--flare-color-outline-variant)",
    };

    internal static readonly SnackbarTokens Snackbar = new()
    {
        Radius = "var(--flare-shape-small)",
        MinHeight = "3rem",
        // The Toast reset's 12px padding on all sides.
        PaddingBlock = "0.75rem",
        PaddingInline = "0.75rem",
        CloseOpacity = "0.75",
        MinWidth = "20rem",
        MaxWidth = "36rem",
        ProviderOffset = "0px",
        // Fluent toast: colorNeutralBackground1 / colorNeutralForeground1, the action in colorBrandForeground1, shadow8. Intents use the theme's status containers rather than Material's accent containers.
        Bg = "var(--flare-fluent-neutral-bg1, var(--flare-color-surface))",
        Color = "var(--flare-color-on-surface)",
        ActionColor = "var(--flare-color-primary)",
        Shadow = "0 0 2px var(--flare-shadow-penumbra), 0 4px 8px var(--flare-shadow-umbra)",
        ErrorBg = "var(--flare-color-error-container)",
        ErrorColor = "var(--flare-color-on-error-container)",
        SuccessBg = "var(--flare-color-success-container)",
        SuccessColor = "var(--flare-color-on-success-container)",
        WarningBg = "var(--flare-color-warning-container)",
        WarningColor = "var(--flare-color-on-warning-container)",
        InfoBg = "var(--flare-color-info-container)",
        InfoColor = "var(--flare-color-on-info-container)",
    };

    // Dialog - Fluent: large radius; the rest is the shared Material baseline.
    internal static readonly DialogTokens Dialog = new()
    {
        Radius = "var(--flare-shape-large)",
        IconSize = "1.5rem",
        // Fluent dialog surface: colorNeutralBackground1 / colorNeutralForeground1 at shadow64.
        Bg = "var(--flare-fluent-neutral-bg1, var(--flare-color-surface))",
        Shadow = "0 0 8px var(--flare-shadow-penumbra), 0 32px 64px var(--flare-shadow-umbra)",
        // Fluent's dialog is 600px wide at its default size, with a 20px/28px title.
        MinWidth = "17.5rem",
        MinHeight = "10rem",
        MaxWidthXs = "20rem",
        MaxWidthSm = "28rem",
        MaxWidthMd = "37.5rem",
        MaxWidthLg = "50rem",
        MaxWidthXl = "70rem",
        CloseSize = "2rem",
        TitleSize = "1.25rem",
        TitleLineHeight = "1.75rem",
        TitleWeight = "600",
    };

    internal static TypeStyle T(string font, string weight, string size, string height, string spacing) =>
        new() { FontFamily = font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = spacing };
}
