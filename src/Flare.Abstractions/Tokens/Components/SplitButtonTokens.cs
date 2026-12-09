using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme geometry and seam tokens for <c>FlareSplitButton</c>.</summary>
public sealed record SplitButtonTokens
{
    /// <summary>Width of the seam between the main button and the trigger. A theme that fuses the two into
    /// one container parks this at <c>0</c>; a theme with two separated pills opens it up.</summary>
    [CssVar(SplitButton.Gap)] public required string Gap { get; init; }

    // The main button keeps its own inline padding unless a redline trims the seam side. The two
    // smallest Material steps draw it narrower than the outer side (12/10 and 16/12), so the pair is
    // stated per side rather than reusing the button's symmetric padding.
    /// <summary>Inline-start padding of the main button at the xs size. Defaults to the button's own
    /// inline padding.</summary>
    [CssVar(SplitButton.MainPadding.Start.Xs)] public string MainPaddingStartXs { get; init; } = Var(Css.Tokens.Button.PaddingInline.Xs);
    /// <summary>Inline-start padding of the main button at the sm size.</summary>
    [CssVar(SplitButton.MainPadding.Start.Sm)] public string MainPaddingStartSm { get; init; } = Var(Css.Tokens.Button.PaddingInline.Sm);
    /// <summary>Inline-start padding of the main button at the md size.</summary>
    [CssVar(SplitButton.MainPadding.Start.Md)] public string MainPaddingStartMd { get; init; } = Var(Css.Tokens.Button.PaddingInline.Md);
    /// <summary>Inline-start padding of the main button at the lg size.</summary>
    [CssVar(SplitButton.MainPadding.Start.Lg)] public string MainPaddingStartLg { get; init; } = Var(Css.Tokens.Button.PaddingInline.Lg);
    /// <summary>Inline-start padding of the main button at the xl size.</summary>
    [CssVar(SplitButton.MainPadding.Start.Xl)] public string MainPaddingStartXl { get; init; } = Var(Css.Tokens.Button.PaddingInline.Xl);

    /// <summary>Inline-end (seam-side) padding of the main button at the xs size. Defaults to the
    /// button's own inline padding.</summary>
    [CssVar(SplitButton.MainPadding.End.Xs)] public string MainPaddingEndXs { get; init; } = Var(Css.Tokens.Button.PaddingInline.Xs);
    /// <summary>Inline-end (seam-side) padding of the main button at the sm size.</summary>
    [CssVar(SplitButton.MainPadding.End.Sm)] public string MainPaddingEndSm { get; init; } = Var(Css.Tokens.Button.PaddingInline.Sm);
    /// <summary>Inline-end (seam-side) padding of the main button at the md size.</summary>
    [CssVar(SplitButton.MainPadding.End.Md)] public string MainPaddingEndMd { get; init; } = Var(Css.Tokens.Button.PaddingInline.Md);
    /// <summary>Inline-end (seam-side) padding of the main button at the lg size.</summary>
    [CssVar(SplitButton.MainPadding.End.Lg)] public string MainPaddingEndLg { get; init; } = Var(Css.Tokens.Button.PaddingInline.Lg);
    /// <summary>Inline-end (seam-side) padding of the main button at the xl size.</summary>
    [CssVar(SplitButton.MainPadding.End.Xl)] public string MainPaddingEndXl { get; init; } = Var(Css.Tokens.Button.PaddingInline.Xl);

    /// <summary>Width of the trigger button at the xs size. A length pins it; <c>auto</c> makes the
    /// trigger square, taking its width from the button height at that size.</summary>
    [CssVar(SplitButton.TriggerWidth.Xs)] public required string TriggerWidthXs { get; init; }
    /// <summary>Width of the trigger button at the sm size. A length pins it; <c>auto</c> makes the
    /// trigger square, taking its width from the button height at that size.</summary>
    [CssVar(SplitButton.TriggerWidth.Sm)] public required string TriggerWidthSm { get; init; }
    /// <summary>Width of the trigger button at the md size. A length pins it; <c>auto</c> makes the
    /// trigger square, taking its width from the button height at that size.</summary>
    [CssVar(SplitButton.TriggerWidth.Md)] public required string TriggerWidthMd { get; init; }
    /// <summary>Width of the trigger button at the lg size. A length pins it; <c>auto</c> makes the
    /// trigger square, taking its width from the button height at that size.</summary>
    [CssVar(SplitButton.TriggerWidth.Lg)] public required string TriggerWidthLg { get; init; }
    /// <summary>Width of the trigger button at the xl size. A length pins it; <c>auto</c> makes the
    /// trigger square, taking its width from the button height at that size.</summary>
    [CssVar(SplitButton.TriggerWidth.Xl)] public required string TriggerWidthXl { get; init; }

    // (Trigger side padding tokens removed: the trigger is a fixed icon-only square with
    //  padding-inline:0 in splitbutton.css, so these had no CSS reader.)

    /// <summary>Caret glyph size on the trigger at the xs size.</summary>
    [CssVar(SplitButton.CaretSize.Xs)] public required string CaretSizeXs { get; init; }
    /// <summary>Caret glyph size on the trigger at the sm size.</summary>
    [CssVar(SplitButton.CaretSize.Sm)] public required string CaretSizeSm { get; init; }
    /// <summary>Caret glyph size on the trigger at the md size.</summary>
    [CssVar(SplitButton.CaretSize.Md)] public required string CaretSizeMd { get; init; }
    /// <summary>Caret glyph size on the trigger at the lg size.</summary>
    [CssVar(SplitButton.CaretSize.Lg)] public required string CaretSizeLg { get; init; }
    /// <summary>Caret glyph size on the trigger at the xl size.</summary>
    [CssVar(SplitButton.CaretSize.Xl)] public required string CaretSizeXl { get; init; }

    // The main button and the trigger are radiused independently so a theme can round the outer edges of
    // the pair while keeping the two sides of the seam square (or not).
    /// <summary>Corner radii of the main button at the xs size, one value per corner.</summary>
    public required CornerRadiusTokens MainRadiusXs { get; init; }
    /// <summary>Corner radii of the main button at the sm size, one value per corner.</summary>
    public required CornerRadiusTokens MainRadiusSm { get; init; }
    /// <summary>Corner radii of the main button at the md size, one value per corner.</summary>
    public required CornerRadiusTokens MainRadiusMd { get; init; }
    /// <summary>Corner radii of the main button at the lg size, one value per corner.</summary>
    public required CornerRadiusTokens MainRadiusLg { get; init; }
    /// <summary>Corner radii of the main button at the xl size, one value per corner.</summary>
    public required CornerRadiusTokens MainRadiusXl { get; init; }

    /// <summary>Corner radii of the trigger button at the xs size, one value per corner.</summary>
    public required CornerRadiusTokens TriggerRadiusXs { get; init; }
    /// <summary>Corner radii of the trigger button at the sm size, one value per corner.</summary>
    public required CornerRadiusTokens TriggerRadiusSm { get; init; }
    /// <summary>Corner radii of the trigger button at the md size, one value per corner.</summary>
    public required CornerRadiusTokens TriggerRadiusMd { get; init; }
    /// <summary>Corner radii of the trigger button at the lg size, one value per corner.</summary>
    public required CornerRadiusTokens TriggerRadiusLg { get; init; }
    /// <summary>Corner radii of the trigger button at the xl size, one value per corner.</summary>
    public required CornerRadiusTokens TriggerRadiusXl { get; init; }
}
