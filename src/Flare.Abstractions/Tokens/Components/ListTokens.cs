using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme tokens for <c>FlareList</c> / <c>FlareListItem</c> (the container and its rows).</summary>
public sealed record ListTokens
{
    /// <summary>Background of the list container.</summary>
    [CssVar(ListField.Bg)] public string Bg { get; init; } = Var(Css.Tokens.Color.Surface);
    /// <summary>Corner radius of the list container, its own rather than the card's, so a theme can
    /// reshape one without reshaping the other.</summary>
    [CssVar(ListField.Radius)] public string Radius { get; init; } = Var(Css.Tokens.Shape.Medium);
    /// <summary>Rule drawn between adjacent items, as a CSS <c>border</c> shorthand. A theme whose rows
    /// are separated by space rather than a line parks this at <c>none</c>.</summary>
    [CssVar(ListField.Divider)] public string Divider { get; init; } = $"{Var(Css.Tokens.Border.Width)} {Var(Css.Tokens.Border.Style)} {Var(Css.Tokens.Color.OutlineVariant)}";

    /// <summary>Floor on the height of a one-line item.</summary>
    [CssVar(ListField.ItemHeight)] public required string ItemHeight { get; init; }
    /// <summary>Floor on the height of an item carrying supporting text.</summary>
    [CssVar(ListField.ItemHeightTwoLine)] public required string ItemHeightTwoLine { get; init; }
    /// <summary>Floor on the height of a one-line item when the list is marked dense.</summary>
    [CssVar(ListField.ItemHeightDense)] public required string ItemHeightDense { get; init; }
    /// <summary>Floor on the height of a two-line item when the list is marked dense.</summary>
    [CssVar(ListField.ItemHeightTwoLineDense)] public required string ItemHeightTwoLineDense { get; init; }
    /// <summary>Space above and below an item's content.</summary>
    [CssVar(ListField.ItemPaddingBlock)] public string ItemPaddingBlock { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Space above and below an item's content when the list is marked dense.</summary>
    [CssVar(ListField.ItemPaddingBlockDense)] public string ItemPaddingBlockDense { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Space between an item's side edges and its content.</summary>
    [CssVar(ListField.ItemPaddingInline)] public string ItemPaddingInline { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space above and below an item's content at the xs size.</summary>
    [CssVar(ListField.ItemPaddingBlockXs)] public string ItemPaddingBlockXs { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Space above and below an item's content at the sm size.</summary>
    [CssVar(ListField.ItemPaddingBlockSm)] public string ItemPaddingBlockSm { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Space above and below an item's content at the lg size; the step must be larger than the default.</summary>
    [CssVar(ListField.ItemPaddingBlockLg)] public string ItemPaddingBlockLg { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space above and below an item's content at the xl size; the step must be larger than lg.</summary>
    [CssVar(ListField.ItemPaddingBlockXl)] public string ItemPaddingBlockXl { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Space between an item's side edges and its content at the xs size.</summary>
    [CssVar(ListField.ItemPaddingInlineXs)] public string ItemPaddingInlineXs { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Space between an item's side edges and its content at the sm size.</summary>
    [CssVar(ListField.ItemPaddingInlineSm)] public string ItemPaddingInlineSm { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Space between an item's side edges and its content at the lg size; the step must be larger than the default.</summary>
    [CssVar(ListField.ItemPaddingInlineLg)] public string ItemPaddingInlineLg { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Space between an item's side edges and its content at the xl size; the step must be larger than lg.</summary>
    [CssVar(ListField.ItemPaddingInlineXl)] public string ItemPaddingInlineXl { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Space between an item's leading slot, text and trailing slot.</summary>
    [CssVar(ListField.ItemGap)] public string ItemGap { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space between an item's primary line and its supporting text.</summary>
    [CssVar(ListField.ItemContentGap)] public string ItemContentGap { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Corner radius of an item. A theme with flush rows parks this at <c>0</c>; a theme that
    /// renders rows as separated pills raises it.</summary>
    [CssVar(ListField.ItemRadius)] public required string ItemRadius { get; init; }

    // A language whose rows change shape with their state names each step; the defaults keep the resting
    // radius, so a theme that draws one shape sets none of them.

    /// <summary>Corner radius of a clickable item under the pointer. Defaults to <see cref="ItemRadius"/>.</summary>
    [CssVar(ListField.ItemRadiusHover)] public string ItemRadiusHover { get; init; } = Var(ListField.ItemRadius);
    /// <summary>Corner radius of an item whose action has keyboard focus. Defaults to <see cref="ItemRadius"/>.</summary>
    [CssVar(ListField.ItemRadiusFocus)] public string ItemRadiusFocus { get; init; } = Var(ListField.ItemRadius);
    /// <summary>Corner radius of a clickable item while it is pressed. Defaults to <see cref="ItemRadius"/>.</summary>
    [CssVar(ListField.ItemRadiusPressed)] public string ItemRadiusPressed { get; init; } = Var(ListField.ItemRadius);
    /// <summary>Corner radius of a selected item in every state, disabled included. Defaults to
    /// <see cref="ItemRadius"/>.</summary>
    [CssVar(ListField.ItemRadiusSelected)] public string ItemRadiusSelected { get; init; } = Var(ListField.ItemRadius);

    /// <summary>Font family of an item's label. Each theme decides which step of its own type scale a
    /// list row maps to.</summary>
    [CssVar(ListField.ItemLabelFont)] public string ItemLabelFont { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Font);
    /// <summary>Font size of an item's label.</summary>
    [CssVar(ListField.ItemLabelSize)] public string ItemLabelSize { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Size);
    /// <summary>Font weight of an item's label.</summary>
    [CssVar(ListField.ItemLabelWeight)] public string ItemLabelWeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Weight);
    /// <summary>Line box of an item's label.</summary>
    [CssVar(ListField.ItemLabelLineHeight)] public string ItemLabelLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Height);
    /// <summary>Letter spacing of an item's label.</summary>
    [CssVar(ListField.ItemLabelSpacing)] public string ItemLabelSpacing { get; init; } = Var(Css.Tokens.Typography.BodyLarge.Spacing);
    /// <summary>Foreground of an item.</summary>
    [CssVar(ListField.ItemColor)] public string ItemColor { get; init; } = Var(Css.Tokens.Color.OnSurface);
    /// <summary>Foreground of an item's trailing slot, which most languages mute relative to the label.</summary>
    [CssVar(ListField.ItemTrailingColor)] public string ItemTrailingColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Background of a selected item.</summary>
    [CssVar(ListField.ItemSelectedBg)] public string ItemSelectedBg { get; init; } = Var(Css.Tokens.Color.SecondaryContainer);
    /// <summary>Foreground of a selected item.</summary>
    [CssVar(ListField.ItemSelectedColor)] public string ItemSelectedColor { get; init; } = Var(Css.Tokens.Color.OnSecondaryContainer);
    /// <summary>How far a disabled item fades. A language that repaints disabled rows in a flat palette
    /// leaves this opaque and carries the change in its own stylesheet, since a foreground colour has no
    /// value meaning "leave this as painted".</summary>
    [CssVar(ListField.ItemDisabledOpacity)] public string ItemDisabledOpacity { get; init; } = Var(Css.Tokens.State.DisabledOpacity);

    /// <summary>Size of an icon placed in an item's leading or trailing slot. A larger element there,
    /// such as an avatar or an image, keeps its own size.</summary>
    [CssVar(ListField.ItemIconSize)] public required string ItemIconSize { get; init; }

    /// <summary>Item label typography at the xs size.</summary>
    public TypeStyle ItemTypographyXs { get; init; } = Style(
        Css.Tokens.Typography.BodySmall.Font, Css.Tokens.Typography.BodySmall.Weight,
        Css.Tokens.Typography.BodySmall.Size, Css.Tokens.Typography.BodySmall.Height,
        Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Item label typography at the sm size.</summary>
    public TypeStyle ItemTypographySm { get; init; } = Style(
        Css.Tokens.Typography.BodyMedium.Font, Css.Tokens.Typography.BodyMedium.Weight,
        Css.Tokens.Typography.BodyMedium.Size, Css.Tokens.Typography.BodyMedium.Height,
        Css.Tokens.Typography.BodyMedium.Spacing);

    /// <summary>Item label typography at the lg size.</summary>
    public TypeStyle ItemTypographyLg { get; init; } = Style(
        Css.Tokens.Typography.TitleLarge.Font, Css.Tokens.Typography.TitleLarge.Weight,
        Css.Tokens.Typography.TitleLarge.Size, Css.Tokens.Typography.TitleLarge.Height,
        Css.Tokens.Typography.TitleLarge.Spacing);

    /// <summary>Item label typography at the xl size.</summary>
    public TypeStyle ItemTypographyXl { get; init; } = Style(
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
