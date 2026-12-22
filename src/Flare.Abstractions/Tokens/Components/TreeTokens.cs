using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>
/// Per-theme tokens for <c>FlareTreeView</c> / <c>FlareTreeItem</c> (indent, expander/handle size,
/// icon size and color, row typography and padding, selection and drag-drop indicator). Row radius and
/// hover reuse the shared <c>--flare-nav-item-radius</c> and <c>--flare-state-hover-opacity</c>.
/// The row typography and padding size classes remap the active tokens to the per-size tokens; Md
/// names the default step and keeps the active tokens.
/// </summary>
public sealed record TreeTokens
{
    /// <summary>Toggle hover bg.</summary>
    [CssVar(Tree.ToggleHoverBg)] public string ToggleHoverBg { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.OnSurface)} 12%, transparent)";
    /// <summary>Horizontal indent applied per nesting level.</summary>
    [CssVar(Tree.Indent)] public string Indent { get; init; } = Var(Css.Tokens.Spacing.S12);

    /// <summary>Square size of the expander toggle, its placeholder and the drag handle.</summary>
    [CssVar(Tree.ToggleSize)] public required string ToggleSize { get; init; }

    /// <summary>Glyph size of the row's expander and leading icon.</summary>
    [CssVar(Tree.IconSize)] public required string IconSize { get; init; }

    /// <summary>Default color of a row's leading icon when the icon names no color of its own.</summary>
    [CssVar(Tree.IconColor)] public string IconColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Background of a selected row.</summary>
    [CssVar(Tree.SelectedBg)] public string SelectedBg { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.Primary)} 16%, transparent)";

    /// <summary>Foreground (text/icon) color of a selected row.</summary>
    [CssVar(Tree.SelectedColor)] public string SelectedColor { get; init; } = Var(Css.Tokens.Color.Primary);

    /// <summary>Font family of the tree rows at the default (md) step.</summary>
    [CssVar(Tree.RowFont)] public string RowFont { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Font);

    /// <summary>Font size of the tree rows at the default (md) step.</summary>
    [CssVar(Tree.RowSize)] public string RowSize { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Size);

    /// <summary>Font weight of the tree rows at the default (md) step.</summary>
    [CssVar(Tree.RowWeight)] public string RowWeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Weight);

    /// <summary>Line box of the tree rows at the default (md) step.</summary>
    [CssVar(Tree.RowLineHeight)] public string RowLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Height);

    /// <summary>Letter spacing of the tree rows at the default (md) step.</summary>
    [CssVar(Tree.RowSpacing)] public string RowSpacing { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Spacing);

    /// <summary>Block padding of a row at the default (md) step.</summary>
    [CssVar(Tree.RowPaddingBlock)] public string RowPaddingBlock { get; init; } = Var(Css.Tokens.Spacing.S2);

    /// <summary>Inline padding of a row at the default (md) step.</summary>
    [CssVar(Tree.RowPaddingInline)] public string RowPaddingInline { get; init; } = Var(Css.Tokens.Spacing.S4);

    /// <summary>Block padding of a row at the xs size.</summary>
    [CssVar(Tree.RowPaddingBlockXs)] public string RowPaddingBlockXs { get; init; } = Var(Css.Tokens.Spacing.S0);
    /// <summary>Block padding of a row at the sm size.</summary>
    [CssVar(Tree.RowPaddingBlockSm)] public string RowPaddingBlockSm { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Block padding of a row at the lg size; the step must be larger than the default.</summary>
    [CssVar(Tree.RowPaddingBlockLg)] public string RowPaddingBlockLg { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Block padding of a row at the xl size; the step must be larger than lg.</summary>
    [CssVar(Tree.RowPaddingBlockXl)] public string RowPaddingBlockXl { get; init; } = Var(Css.Tokens.Spacing.S4);

    /// <summary>Inline padding of a row at the xs size.</summary>
    [CssVar(Tree.RowPaddingInlineXs)] public string RowPaddingInlineXs { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Inline padding of a row at the sm size.</summary>
    [CssVar(Tree.RowPaddingInlineSm)] public string RowPaddingInlineSm { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Inline padding of a row at the lg size; the step must be larger than the default.</summary>
    [CssVar(Tree.RowPaddingInlineLg)] public string RowPaddingInlineLg { get; init; } = Var(Css.Tokens.Spacing.S5);
    /// <summary>Inline padding of a row at the xl size; the step must be larger than lg.</summary>
    [CssVar(Tree.RowPaddingInlineXl)] public string RowPaddingInlineXl { get; init; } = Var(Css.Tokens.Spacing.S6);

    /// <summary>Row typography at the xs size.</summary>
    public TypeStyle RowTypographyXs { get; init; } = Style(
        Css.Tokens.Typography.BodySmall.Font, Css.Tokens.Typography.BodySmall.Weight,
        Css.Tokens.Typography.BodySmall.Size, Css.Tokens.Typography.BodySmall.Height,
        Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Row typography at the sm size.</summary>
    public TypeStyle RowTypographySm { get; init; } = Style(
        Css.Tokens.Typography.BodyMedium.Font, Css.Tokens.Typography.BodyMedium.Weight,
        Css.Tokens.Typography.BodyMedium.Size, Css.Tokens.Typography.BodyMedium.Height,
        Css.Tokens.Typography.BodyMedium.Spacing);

    /// <summary>Row typography at the lg size.</summary>
    public TypeStyle RowTypographyLg { get; init; } = Style(
        Css.Tokens.Typography.TitleLarge.Font, Css.Tokens.Typography.TitleLarge.Weight,
        Css.Tokens.Typography.TitleLarge.Size, Css.Tokens.Typography.TitleLarge.Height,
        Css.Tokens.Typography.TitleLarge.Spacing);

    /// <summary>Row typography at the xl size.</summary>
    public TypeStyle RowTypographyXl { get; init; } = Style(
        Css.Tokens.Typography.HeadlineSmall.Font, Css.Tokens.Typography.HeadlineSmall.Weight,
        Css.Tokens.Typography.HeadlineSmall.Size, Css.Tokens.Typography.HeadlineSmall.Height,
        Css.Tokens.Typography.HeadlineSmall.Spacing);

    private static TypeStyle Style(string font, string weight, string size, string height, string spacing) => new()
    {
        FontFamily = Var(font),
        FontWeight = Var(weight),
        FontSize = Var(size),
        LineHeight = Var(height),
        LetterSpacing = Var(spacing),
    };
}
