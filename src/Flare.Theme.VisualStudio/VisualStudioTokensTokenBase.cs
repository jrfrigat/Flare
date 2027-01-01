using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.VisualStudio;

// Shared base values and helpers for VisualStudioTokens.
internal static class VisualStudioTokensTokenBase
{
    internal const string Font = "'Segoe UI', 'Segoe UI Variable', -apple-system, system-ui, 'Helvetica Neue', Arial, sans-serif";

    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("600", "2.125rem", "2.75rem"),
        DisplayMedium = T("600", "1.625rem", "2.125rem"),
        DisplaySmall = T("600", "1.3125rem", "1.75rem"),
        HeadlineLarge = T("600", "1.125rem", "1.5rem"),
        HeadlineMedium = T("600", "1.0625rem", "1.4375rem"),
        HeadlineSmall = T("600", "0.9375rem", "1.3125rem"),
        TitleLarge = T("600", "0.875rem", "1.1875rem"),
        TitleMedium = T("600", "0.8125rem", "1.0625rem"),
        TitleSmall = T("600", "0.75rem", "1rem"),
        BodyLarge = T("400", "0.8125rem", "1.1875rem"),
        BodyMedium = T("400", "0.75rem", "1.0625rem"),
        BodySmall = T("400", "0.6875rem", "0.9375rem"),
        LabelLarge = T("600", "0.8125rem", "1.125rem"),
        LabelMedium = T("400", "0.75rem", "1rem"),
        LabelSmall = T("400", "0.6875rem", "0.9375rem"),
    };

    // Snappy IDE transitions: surfaces fade rather than travel, and menus close at once.
    internal const string CurveStandard = "cubic-bezier(0.4, 0, 0.2, 1)";

    internal const string CurveDecelerate = "cubic-bezier(0, 0, 0, 1)";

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

    internal static readonly SurfaceMotionTokens MenuMotion = new()
    {
        Enter = Still with { Opacity = "0", FadeDuration = "80ms", FadeEasing = CurveDecelerate },
        Exit = Still with { Opacity = "0" },
    };

    internal static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "180ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "120ms", Easing = CurveAccelerate, Offset = "100%" },
    };

    internal static readonly MenuTokens Menu = FluentUI2Tokens.Design.Menu with
    {
        // VS 2026 dropdowns: a #2C2C2C panel with 6px corners and a 2px inset, 22px items on a 24px
        // pitch, 4px hover pills, a 16px icon/check gutter and the measured shortcut/check/rule
        // colours. The hover fill is a scoped state-layer re-point in components/ide.css.
        PanelBg = "var(--flare-vs-chrome-menu)",
        PanelRadius = "var(--flare-shape-large)",
        PanelShadow = "var(--flare-elevation-3)",
        PanelPaddingBlock = "0.0625rem",
        PanelPaddingInline = "0.0625rem",
        ItemHeight = "1.375rem",
        ItemPaddingBlock = "0",
        ItemPaddingInline = "0.75rem",
        ItemGapBetween = "0.125rem",
        ItemGap = "0.125rem",
        ItemIconSize = "1rem",
        ItemRadius = "var(--flare-shape-small)",
        ItemRadiusEnd = "var(--flare-shape-small)",
        ItemShortcutColor = "var(--flare-vs-chrome-text-disabled)",
        ItemCheckColor = "var(--flare-vs-chrome-accent)",
        ItemFocusRingColor = "var(--flare-vs-chrome-accent)",
        ItemDisabledOpacity = "1",
        SeparatorRule = "1px solid var(--flare-vs-chrome-divider)",
        SeparatorSpacing = "0.3125rem",
    };

    // Flat VS shadows; color comes from the active ColorScheme shadow vars.
    internal static readonly ElevationTokens Elevation = new()
    {
        Level0 = "none",
        Level1 = "0 1px 2px var(--flare-shadow-umbra), 0 0px 1px var(--flare-shadow-penumbra)",
        Level2 = "0 2px 4px var(--flare-shadow-umbra), 0 1px 2px var(--flare-shadow-penumbra)",
        Level3 = "0 4px 10px var(--flare-shadow-umbra), 0 1px 3px var(--flare-shadow-penumbra)",
        Level4 = "0 8px 18px var(--flare-shadow-umbra), 0 2px 5px var(--flare-shadow-penumbra)",
        Level5 = "0 14px 30px var(--flare-shadow-umbra), 0 4px 8px var(--flare-shadow-penumbra)",
    };

    internal static TypeStyle T(string weight, string size, string height) =>
        new() { FontFamily = Font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = "0em" };
}
