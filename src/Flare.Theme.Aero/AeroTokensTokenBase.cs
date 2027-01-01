using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.Aero;

// Shared base values and helpers for AeroTokens.
internal static class AeroTokensTokenBase
{
    internal const string Font = "'Segoe UI', Tahoma, 'Helvetica Neue', Arial, sans-serif";

    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("700", "2.25rem", "2.875rem"),
        DisplayMedium = T("700", "1.75rem", "2.25rem"),
        DisplaySmall = T("700", "1.375rem", "1.75rem"),
        HeadlineLarge = T("600", "1.1875rem", "1.625rem"),
        HeadlineMedium = T("600", "1.0625rem", "1.5rem"),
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

    // Snappy, short transitions - the quick hover fades of the Aero era. The era has one decelerating and
    // one accelerating curve, so every level of expression shares them.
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

    // Menus of the era fade in briefly and vanish at once.
    internal static readonly SurfaceMotionTokens MenuMotion = new()
    {
        Enter = Still with { Opacity = "0", FadeDuration = "130ms", FadeEasing = CurveDecelerate },
        Exit = Still with { Opacity = "0" },
    };

    internal static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "280ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "200ms", Easing = CurveAccelerate, Offset = "100%" },
    };

    internal static readonly MenuTokens Menu = MaterialDesign3Tokens.Design.Menu with
    {
        // This panel keeps its own lift and a 2dp inset; the Material record states the baseline menu's.
        PanelShadow = "var(--flare-elevation-3)",
        PanelPaddingInline = "0.125rem",
        PanelPaddingBlock = "0.125rem",
    };

    internal static TypeStyle T(string weight, string size, string height) =>
        new() { FontFamily = Font, FontWeight = weight, FontSize = size, LineHeight = height, LetterSpacing = "0em" };
}
