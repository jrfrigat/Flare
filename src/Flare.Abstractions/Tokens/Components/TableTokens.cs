using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for table cells and headings - the shared typography and density read by
/// both table.css and datagrid.css.</summary>
public sealed record TableTokens
{
    /// <summary>Inline padding inside a cell, shared by headings and body rows.</summary>
    [CssVar(TableField.CellPaddingH)] public string CellPaddingH { get; init; } = Var(Css.Tokens.Spacing.S8);

    /// <summary>Block padding inside a cell, shared by headings and body rows.</summary>
    [CssVar(TableField.CellPaddingV)] public string CellPaddingV { get; init; } = Var(Css.Tokens.Spacing.S6);

    /// <summary>Inline padding inside a cell in the dense layout.</summary>
    [CssVar(TableField.CellPaddingHDense)] public string CellPaddingHDense { get; init; } = Var(Css.Tokens.Spacing.S8);

    /// <summary>Block padding inside a cell in the dense layout.</summary>
    [CssVar(TableField.CellPaddingVDense)] public string CellPaddingVDense { get; init; } = Var(Css.Tokens.Spacing.S2);

    /// <summary>Font family of body cells.</summary>
    [CssVar(TableField.CellFont)] public string CellFont { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Font);

    /// <summary>Font size of body cells.</summary>
    [CssVar(TableField.CellSize)] public string CellSize { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Size);

    /// <summary>Font weight of body cells.</summary>
    [CssVar(TableField.CellWeight)] public string CellWeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Weight);

    /// <summary>Line box of body cells; the skeleton placeholder follows it.</summary>
    [CssVar(TableField.CellLineHeight)] public string CellLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);

    /// <summary>Font family of column headings.</summary>
    [CssVar(TableField.HeaderFont)] public string HeaderFont { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);

    /// <summary>Font size of column headings.</summary>
    [CssVar(TableField.HeaderSize)] public string HeaderSize { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);

    /// <summary>Font weight of column headings.</summary>
    [CssVar(TableField.HeaderWeight)] public string HeaderWeight { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);

    /// <summary>Line box of column headings.</summary>
    [CssVar(TableField.HeaderLineHeight)] public string HeaderLineHeight { get; init; } = Var(Css.Tokens.Typography.BodyMedium.Height);

    /// <summary>Font family of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelFont)] public string GroupLabelFont { get; init; } = Var(TableField.HeaderFont);

    /// <summary>Font size of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelSize)] public string GroupLabelSize { get; init; } = Var(TableField.HeaderSize);

    /// <summary>Font weight of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelWeight)] public string GroupLabelWeight { get; init; } = Var(TableField.HeaderWeight);

    /// <summary>Line box of a group heading inside the body.</summary>
    [CssVar(TableField.GroupLabelLineHeight)] public string GroupLabelLineHeight { get; init; } = Var(TableField.HeaderLineHeight);

    /// <summary>Casing of column headings, as a CSS <c>text-transform</c> value. The default leaves the
    /// text as written.</summary>
    [CssVar(TableField.HeaderTextTransform)] public string HeaderTextTransform { get; init; } = "none";
}
