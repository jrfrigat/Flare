using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for table cells and headings - the shared typography and density read by
/// both table.css and datagrid.css.</summary>
public sealed record TableTokens
{
    /// <summary>Corner radius of the scroll container shared by <c>FlareTable</c> and
    /// <c>FlareDataGrid</c>; defaults to the theme's medium shape.</summary>
    [CssVar(TableField.ContainerRadius)] public string ContainerRadius { get; init; } = Var(Css.Tokens.Shape.Medium);

    /// <summary>Inline padding inside a cell, shared by headings and body rows.</summary>
    [CssVar(TableField.CellPaddingH)] public string CellPaddingH { get; init; } = Var(Css.Tokens.Spacing.S8);

    /// <summary>Block padding inside a cell, shared by headings and body rows.</summary>
    [CssVar(TableField.CellPaddingV)] public string CellPaddingV { get; init; } = Var(Css.Tokens.Spacing.S6);

    /// <summary>Inline padding inside a cell in the dense layout.</summary>
    [CssVar(TableField.CellPaddingHDense)] public string CellPaddingHDense { get; init; } = Var(Css.Tokens.Spacing.S8);

    /// <summary>Block padding inside a cell in the dense layout.</summary>
    [CssVar(TableField.CellPaddingVDense)] public string CellPaddingVDense { get; init; } = Var(Css.Tokens.Spacing.S2);

    /// <summary>Inline cell padding at the xs size; the size class activates it.</summary>
    [CssVar(TableField.CellPaddingHXs)] public string CellPaddingHXs { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Inline cell padding at the sm size.</summary>
    [CssVar(TableField.CellPaddingHSm)] public string CellPaddingHSm { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Inline cell padding at the lg size.</summary>
    [CssVar(TableField.CellPaddingHLg)] public string CellPaddingHLg { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Inline cell padding at the xl size.</summary>
    [CssVar(TableField.CellPaddingHXl)] public string CellPaddingHXl { get; init; } = Var(Css.Tokens.Spacing.S12);

    /// <summary>Block cell padding at the xs size; the size class activates it.</summary>
    [CssVar(TableField.CellPaddingVXs)] public string CellPaddingVXs { get; init; } = Var(Css.Tokens.Spacing.S1);
    /// <summary>Block cell padding at the sm size.</summary>
    [CssVar(TableField.CellPaddingVSm)] public string CellPaddingVSm { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Block cell padding at the lg size; the step must be larger than the default.</summary>
    [CssVar(TableField.CellPaddingVLg)] public string CellPaddingVLg { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Block cell padding at the xl size; the step must be larger than lg.</summary>
    [CssVar(TableField.CellPaddingVXl)] public string CellPaddingVXl { get; init; } = Var(Css.Tokens.Spacing.S10);

    /// <summary>Inline padding of a group heading row.</summary>
    [CssVar(TableField.GroupPaddingH)] public string GroupPaddingH { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Block padding of a group heading row.</summary>
    [CssVar(TableField.GroupPaddingV)] public string GroupPaddingV { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Inline padding of the footer row.</summary>
    [CssVar(TableField.FooterPaddingH)] public string FooterPaddingH { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Block padding of the footer row.</summary>
    [CssVar(TableField.FooterPaddingV)] public string FooterPaddingV { get; init; } = Var(Css.Tokens.Spacing.S4);

    /// <summary>Font family of body cells.</summary>
    [CssVar(TableField.CellFont)] public string CellFont { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Font);

    /// <summary>Font size of body cells.</summary>
    [CssVar(TableField.CellSize)] public string CellSize { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Size);

    /// <summary>Font weight of body cells.</summary>
    [CssVar(TableField.CellWeight)] public string CellWeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Weight);

    /// <summary>Line box of body cells; the skeleton placeholder follows it.</summary>
    [CssVar(TableField.CellLineHeight)] public string CellLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);

    /// <summary>Letter spacing of body cells.</summary>
    [CssVar(TableField.CellSpacing)] public string CellSpacing { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Spacing);

    /// <summary>Font family of column headings.</summary>
    [CssVar(TableField.HeaderFont)] public string HeaderFont { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);

    /// <summary>Font size of column headings.</summary>
    [CssVar(TableField.HeaderSize)] public string HeaderSize { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);

    /// <summary>Font weight of column headings.</summary>
    [CssVar(TableField.HeaderWeight)] public string HeaderWeight { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);

    /// <summary>Line box of column headings.</summary>
    [CssVar(TableField.HeaderLineHeight)] public string HeaderLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);

    /// <summary>Letter spacing of column headings.</summary>
    [CssVar(TableField.HeaderSpacing)] public string HeaderSpacing { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Font family of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelFont)] public string GroupLabelFont { get; init; } = Var(TableField.HeaderFont);

    /// <summary>Font size of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelSize)] public string GroupLabelSize { get; init; } = Var(TableField.HeaderSize);

    /// <summary>Font weight of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelWeight)] public string GroupLabelWeight { get; init; } = Var(TableField.HeaderWeight);

    /// <summary>Line box of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelLineHeight)] public string GroupLabelLineHeight { get; init; } = Var(TableField.HeaderLineHeight);

    /// <summary>Letter spacing of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelSpacing)] public string GroupLabelSpacing { get; init; } = Var(TableField.HeaderSpacing);

    /// <summary>Casing of column headings, as a CSS <c>text-transform</c> value. The default leaves the
    /// text as written.</summary>
    [CssVar(TableField.HeaderTextTransform)] public string HeaderTextTransform { get; init; } = "none";

    /// <summary>Text and icon color of a row marked for deletion.</summary>
    [CssVar(TableField.RowStateDeletedColor)] public string RowStateDeletedColor { get; init; } = Var(Css.Tokens.Color.Error);

    /// <summary>Background tint of a row marked for deletion.</summary>
    [CssVar(TableField.RowStateDeletedTint)] public string RowStateDeletedTint { get; init; } = Tint(TableField.RowStateDeletedColor);

    /// <summary>Decoration of a row marked for deletion, as a CSS <c>text-decoration</c> value; the
    /// default <c>none</c> adds no decoration.</summary>
    [CssVar(TableField.RowStateDeletedDecoration)] public string RowStateDeletedDecoration { get; init; } = "none";

    /// <summary>Text and icon color of an error row.</summary>
    [CssVar(TableField.RowStateErrorColor)] public string RowStateErrorColor { get; init; } = Var(Css.Tokens.Color.Error);

    /// <summary>Background tint of an error row.</summary>
    [CssVar(TableField.RowStateErrorTint)] public string RowStateErrorTint { get; init; } = Tint(TableField.RowStateErrorColor);

    /// <summary>Text and icon color of a warning row.</summary>
    [CssVar(TableField.RowStateWarningColor)] public string RowStateWarningColor { get; init; } = Var(Css.Tokens.Color.Warning);

    /// <summary>Background tint of a warning row.</summary>
    [CssVar(TableField.RowStateWarningTint)] public string RowStateWarningTint { get; init; } = Tint(TableField.RowStateWarningColor);

    /// <summary>Text and icon color of an informational row.</summary>
    [CssVar(TableField.RowStateInfoColor)] public string RowStateInfoColor { get; init; } = Var(Css.Tokens.Color.Info);

    /// <summary>Background tint of an informational row.</summary>
    [CssVar(TableField.RowStateInfoTint)] public string RowStateInfoTint { get; init; } = Tint(TableField.RowStateInfoColor);

    /// <summary>Text and icon color of a successful row.</summary>
    [CssVar(TableField.RowStateSuccessColor)] public string RowStateSuccessColor { get; init; } = Var(Css.Tokens.Color.Success);

    /// <summary>Background tint of a successful row.</summary>
    [CssVar(TableField.RowStateSuccessTint)] public string RowStateSuccessTint { get; init; } = Tint(TableField.RowStateSuccessColor);

    /// <summary>Text and icon color of a muted row.</summary>
    [CssVar(TableField.RowStateMutedColor)] public string RowStateMutedColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Background tint of a muted row.</summary>
    [CssVar(TableField.RowStateMutedTint)] public string RowStateMutedTint { get; init; } = Tint(TableField.RowStateMutedColor);

    /// <summary>Body cell typography at the xs size.</summary>
    public TypeStyle CellTypographyXs { get; init; } = Style(
        Css.Tokens.Typography.BodySmall.Font, Css.Tokens.Typography.BodySmall.Weight,
        Css.Tokens.Typography.BodySmall.Size, Css.Tokens.Typography.BodySmall.Height,
        Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Body cell typography at the sm size.</summary>
    public TypeStyle CellTypographySm { get; init; } = Style(
        Css.Tokens.Typography.BodySmall.Font, Css.Tokens.Typography.BodySmall.Weight,
        Css.Tokens.Typography.BodySmall.Size, Css.Tokens.Typography.BodySmall.Height,
        Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Body cell typography at the lg size.</summary>
    public TypeStyle CellTypographyLg { get; init; } = Style(
        Css.Tokens.Typography.BodyMedium.Font, Css.Tokens.Typography.BodyMedium.Weight,
        Css.Tokens.Typography.BodyMedium.Size, Css.Tokens.Typography.BodyMedium.Height,
        Css.Tokens.Typography.BodyMedium.Spacing);

    /// <summary>Body cell typography at the xl size.</summary>
    public TypeStyle CellTypographyXl { get; init; } = Style(
        Css.Tokens.Typography.BodyLarge.Font, Css.Tokens.Typography.BodyLarge.Weight,
        Css.Tokens.Typography.BodyLarge.Size, Css.Tokens.Typography.BodyLarge.Height,
        Css.Tokens.Typography.BodyLarge.Spacing);

    /// <summary>Column heading typography at the xs size.</summary>
    public TypeStyle HeaderTypographyXs { get; init; } = Style(
        Css.Tokens.Typography.LabelSmall.Font, Css.Tokens.Typography.LabelSmall.Weight,
        Css.Tokens.Typography.LabelSmall.Size, Css.Tokens.Typography.LabelSmall.Height,
        Css.Tokens.Typography.LabelSmall.Spacing);

    /// <summary>Column heading typography at the sm size.</summary>
    public TypeStyle HeaderTypographySm { get; init; } = Style(
        Css.Tokens.Typography.LabelMedium.Font, Css.Tokens.Typography.LabelMedium.Weight,
        Css.Tokens.Typography.LabelMedium.Size, Css.Tokens.Typography.LabelMedium.Height,
        Css.Tokens.Typography.LabelMedium.Spacing);

    /// <summary>Column heading typography at the lg size.</summary>
    public TypeStyle HeaderTypographyLg { get; init; } = Style(
        Css.Tokens.Typography.LabelLarge.Font, Css.Tokens.Typography.LabelLarge.Weight,
        Css.Tokens.Typography.LabelLarge.Size, Css.Tokens.Typography.LabelLarge.Height,
        Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Column heading typography at the xl size.</summary>
    public TypeStyle HeaderTypographyXl { get; init; } = Style(
        Css.Tokens.Typography.TitleMedium.Font, Css.Tokens.Typography.TitleMedium.Weight,
        Css.Tokens.Typography.TitleMedium.Size, Css.Tokens.Typography.TitleMedium.Height,
        Css.Tokens.Typography.TitleMedium.Spacing);

    private static string Tint(string color) => $"color-mix(in srgb, {Var(color)} 8%, transparent)";

    private static TypeStyle Style(string font, string weight, string size, string height, string spacing) => new()
    {
        FontFamily = Var(font),
        FontWeight = Var(weight),
        FontSize = Var(size),
        LineHeight = Var(height),
        LetterSpacing = Var(spacing),
    };
}
