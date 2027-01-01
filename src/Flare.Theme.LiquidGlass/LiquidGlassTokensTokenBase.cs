using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.LiquidGlass;

// Shared base values and helpers for LiquidGlassTokens.
internal static class LiquidGlassTokensTokenBase
{
    internal const string Font = "-apple-system, BlinkMacSystemFont, 'SF Pro Text', 'SF Pro Display', 'Helvetica Neue', Arial, sans-serif";

    internal static readonly TypographyTokens Typography = new()
    {
        // No design language names a code face, so this is the generic - twice, because a generic
        // family standing alone makes several engines use their own "monospace default size".
        MonoFont = "monospace, monospace",
        WeightBold = "700",
        DisplayLarge = T("700", "2.5rem", "3rem"),
        DisplayMedium = T("700", "2.125rem", "2.5rem"),
        DisplaySmall = T("700", "1.75rem", "2.125rem"),
        HeadlineLarge = T("700", "1.375rem", "1.75rem"),
        HeadlineMedium = T("600", "1.25rem", "1.625rem"),
        HeadlineSmall = T("600", "1.0625rem", "1.375rem"),
        TitleLarge = T("600", "1rem", "1.3125rem"),
        TitleMedium = T("600", "0.9375rem", "1.25rem"),
        TitleSmall = T("600", "0.8125rem", "1.0625rem"),
        BodyLarge = T("400", "0.9375rem", "1.3125rem"),
        BodyMedium = T("400", "0.875rem", "1.1875rem"),
        BodySmall = T("400", "0.8125rem", "1.0625rem"),
        LabelLarge = T("600", "0.9375rem", "1.25rem"),
        LabelMedium = T("600", "0.8125rem", "1.0625rem"),
        LabelSmall = T("500", "0.75rem", "1rem"),
    };

    // Smooth iOS easing with a touch of spring on emphasized motion: glass arrives on the overshooting curve,
    // out of a blur, and leaves on a plain acceleration.
    internal const string CurveStandard = "cubic-bezier(0.25, 0.1, 0.25, 1)";

    internal const string CurveDecelerate = "cubic-bezier(0.16, 1, 0.3, 1)";

    internal const string CurveAccelerate = "cubic-bezier(0.4, 0, 1, 1)";

    internal const string CurveOvershoot = "cubic-bezier(0.34, 1.4, 0.5, 1)";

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

    // Menus and popovers bloom out of their anchor through a blur.
    internal static readonly SurfaceMotionTokens AnchoredMotion = new()
    {
        Enter = Still with { Duration = "350ms", Easing = CurveOvershoot, Scale = "0.8", Opacity = "0", Blur = "8px", FadeDuration = "250ms", FadeEasing = CurveDecelerate },
        Exit = Still with { Duration = "150ms", Easing = CurveAccelerate, Scale = "0.9", Opacity = "0", Blur = "8px", FadeDuration = "150ms", FadeEasing = CurveAccelerate },
    };

    internal static readonly SurfaceMotionTokens EdgeMotion = new()
    {
        Enter = Still with { Duration = "450ms", Easing = CurveDecelerate, Offset = "100%" },
        Exit = Still with { Duration = "350ms", Easing = CurveAccelerate, Offset = "100%" },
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
