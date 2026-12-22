using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>
/// Design tokens for Dialog / ConfirmDialog / MessageBox: the panel surface, its text and shadow, the
/// size presets, section paddings and gaps, the title typography, the close button's inset and focus
/// ring, and the actions area. Scrim, motion and the content typography still come from the shared
/// color/typescale scales.
/// </summary>
public sealed record DialogTokens
{
    /// <summary>Corner radius of the dialog panel.</summary>
    [CssVar(DialogPanel.Radius)] public string Radius { get; init; } = Var(Css.Tokens.Shape.ExtraLarge);

    /// <summary>Size of the dialog header/close icon.</summary>
    [CssVar(DialogPanel.IconSize)] public required string IconSize { get; init; }

    /// <summary>Background of the dialog panel.</summary>
    [CssVar(DialogPanel.Bg)] public string Bg { get; init; } = Var(Css.Tokens.Color.SurfaceContainerHigh);

    /// <summary>Text color of the dialog panel, inherited by the title and body unless they set their own.</summary>
    [CssVar(DialogPanel.Color)] public string Color { get; init; } = Var(Css.Tokens.Color.OnSurface);

    /// <summary>Shadow (<c>box-shadow</c>) lifting the dialog panel off the page; <c>none</c> for a flat panel.</summary>
    [CssVar(DialogPanel.Shadow)] public string Shadow { get; init; } = Var(Css.Tokens.Elevation.Level3);

    /// <summary>Padding inside the dialog header.</summary>
    [CssVar(DialogPanel.HeaderPadding)] public string HeaderPadding { get; init; } =
        $"{Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S8)}";
    /// <summary>Padding inside the scrollable dialog content. When an actions area renders, its bottom
    /// edge is dropped: the actions area's block padding owns the gap below the content.</summary>
    [CssVar(DialogPanel.ContentPadding)] public string ContentPadding { get; init; } =
        $"{Var(Css.Tokens.Spacing.S0)} {Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S12)}";
    /// <summary>Extra space below the dialog content when an actions area is rendered. Defaults to zero so
    /// themes that rely on the actions area's block padding keep their spacing; a theme can add breathing
    /// room between the content and the footer divider without changing the standalone content padding.</summary>
    [CssVar(DialogPanel.ContentActionsGap)] public string ContentActionsGap { get; init; } =
        Var(Css.Tokens.Spacing.S0);
    /// <summary>Padding around the optional hero icon above the dialog header.</summary>
    [CssVar(DialogPanel.IconPadding)] public string IconPadding { get; init; } =
        $"{Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S0)}";
    /// <summary>Margin around the divider between the dialog header and content.</summary>
    [CssVar(DialogPanel.DividerMargin)] public string DividerMargin { get; init; } =
        $"{Var(Css.Tokens.Spacing.S0)} {Var(Css.Tokens.Spacing.S12)} {Var(Css.Tokens.Spacing.S8)}";
    /// <summary>Gap between the title and the host controls in the dialog header.</summary>
    [CssVar(DialogPanel.HeaderGap)] public string HeaderGap { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Distance from the built-in close button to the panel's top and trailing edges; the
    /// header also reserves this distance beside the close button.</summary>
    [CssVar(DialogPanel.CloseInset)] public string CloseInset { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Space above and below the dialog actions area's buttons.</summary>
    [CssVar(DialogPanel.ActionsPaddingBlock)] public string ActionsPaddingBlock { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Space between the dialog actions area's side edges and its buttons.</summary>
    [CssVar(DialogPanel.ActionsPaddingInline)] public string ActionsPaddingInline { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Gap between dialog actions.</summary>
    [CssVar(DialogPanel.ActionsGap)] public string ActionsGap { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Background of the dialog actions area, as a CSS <c>background</c> value so a flat colour,
    /// a gradient or <c>transparent</c> (keeping the panel surface) all work.</summary>
    [CssVar(DialogPanel.ActionsBg)] public string ActionsBg { get; init; } = "transparent";
    /// <summary>Rule above the dialog actions area, as a CSS border shorthand. Its default has a zero
    /// width, so no rule is drawn until a theme gives it the border scale and a width.</summary>
    [CssVar(DialogPanel.ActionsBorder)] public string ActionsBorder { get; init; } =
        $"0 {Var(Css.Tokens.Border.Style)} {Var(Css.Tokens.Color.OutlineVariant)}";

    // The widths are lengths for which no base scale exists, so they carry no default: a theme that does
    // not set them would leave the panel unconstrained. Each size preset reads its own token.
    /// <summary>Minimum width of the dialog panel (a CSS length).</summary>
    [CssVar(DialogPanel.MinWidth)] public required string MinWidth { get; init; }
    // The minimum height defaults to the identity value `auto`: the component imposes no floor, and a
    // theme that wants one sets a length (the in-box themes use 10rem).
    /// <summary>Minimum height of the dialog panel (a CSS length), or <c>auto</c> for no imposed floor.
    /// Defaults to <c>auto</c>; the in-box themes set a floor so a small dialog opens at a usable height.</summary>
    [CssVar(DialogPanel.MinHeight)] public string MinHeight { get; init; } = "auto";
    /// <summary>Maximum width of the <see cref="DialogSize.Xs"/> preset.</summary>
    [CssVar(DialogPanel.MaxWidthXs)] public required string MaxWidthXs { get; init; }
    /// <summary>Maximum width of the <see cref="DialogSize.Sm"/> preset.</summary>
    [CssVar(DialogPanel.MaxWidthSm)] public required string MaxWidthSm { get; init; }
    /// <summary>Maximum width of the <see cref="DialogSize.Md"/> preset.</summary>
    [CssVar(DialogPanel.MaxWidthMd)] public required string MaxWidthMd { get; init; }
    /// <summary>Maximum width of the <see cref="DialogSize.Lg"/> preset.</summary>
    [CssVar(DialogPanel.MaxWidthLg)] public required string MaxWidthLg { get; init; }
    /// <summary>Maximum width of the <see cref="DialogSize.Xl"/> preset.</summary>
    [CssVar(DialogPanel.MaxWidthXl)] public required string MaxWidthXl { get; init; }
    /// <summary>Width and height of the built-in close button.</summary>
    [CssVar(DialogPanel.CloseSize)] public required string CloseSize { get; init; }

    /// <summary>Width of the close button's focus ring.</summary>
    [CssVar(DialogPanel.FocusRingWidth)] public string FocusRingWidth { get; init; } = Var(Css.Tokens.Border.WidthEmphasis);
    /// <summary>Color of the close button's focus ring.</summary>
    [CssVar(DialogPanel.FocusRingColor)] public string FocusRingColor { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Distance between the close button and its focus ring.</summary>
    [CssVar(DialogPanel.FocusRingOffset)] public string FocusRingOffset { get; init; } = Var(Css.Tokens.Spacing.S1);

    /// <summary>Font family of the dialog title.</summary>
    [CssVar(DialogPanel.TitleFont)] public string TitleFont { get; init; } = Var(Css.Tokens.Typography.HeadlineSmall.Font);
    /// <summary>Font size of the dialog title.</summary>
    [CssVar(DialogPanel.TitleSize)] public string TitleSize { get; init; } = Var(Css.Tokens.Typography.HeadlineSmall.Size);
    /// <summary>Font weight of the dialog title.</summary>
    [CssVar(DialogPanel.TitleWeight)] public string TitleWeight { get; init; } = Var(Css.Tokens.Typography.HeadlineSmall.Weight);
    /// <summary>Line height of the dialog title.</summary>
    [CssVar(DialogPanel.TitleLineHeight)] public string TitleLineHeight { get; init; } = Var(Css.Tokens.Typography.HeadlineSmall.Height);
    /// <summary>Letter spacing of the dialog title.</summary>
    [CssVar(DialogPanel.TitleSpacing)] public string TitleSpacing { get; init; } = Var(Css.Tokens.Typography.HeadlineSmall.Spacing);
}
