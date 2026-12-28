using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>
/// Design tokens for the DataGrid. Color and backgrounds are not tokens here: the grid reuses the
/// shared color roles and state layers directly, and cell and header typography and padding are the
/// shared table tokens in <see cref="TableTokens"/>, read by both FlareTable and FlareDataGrid.
/// Row and header heights are grid tokens because a data table's row height is a design-language
/// decision; only the default and larger size steps apply them. The remaining grid-specific geometry
/// (icon sizes, divider/handle widths, overlay percentages) is tokenized here too.
/// </summary>
public sealed record DataGridTokens
{
    /// <summary>Size of the column sort-direction icon.</summary>
    [CssVar(DataGridField.SortIconSize)] public required string SortIconSize { get; init; }

    /// <summary>Size of the multi-sort priority badge.</summary>
    [CssVar(DataGridField.SortPrioritySize)] public required string SortPrioritySize { get; init; }

    /// <summary>Size of the filter icon.</summary>
    [CssVar(DataGridField.FilterIconSize)] public required string FilterIconSize { get; init; }

    /// <summary>Size of the boolean-cell check/cross icon.</summary>
    [CssVar(DataGridField.BoolIconSize)] public required string BoolIconSize { get; init; }

    /// <summary>Size of toolbar-button icons.</summary>
    [CssVar(DataGridField.BtnIconSize)] public required string BtnIconSize { get; init; }

    /// <summary>Size of the close icon.</summary>
    [CssVar(DataGridField.CloseIconSize)] public required string CloseIconSize { get; init; }

    /// <summary>Size of the group/tree expand chevron.</summary>
    [CssVar(DataGridField.ChevronSize)] public required string ChevronSize { get; init; }

    /// <summary>Size of the detail-row toggle icon.</summary>
    [CssVar(DataGridField.DetailIconSize)] public required string DetailIconSize { get; init; }

    /// <summary>Size of the tree-toggle icon.</summary>
    [CssVar(DataGridField.TreeToggleSize)] public required string TreeToggleSize { get; init; }

    /// <summary>Minimum height of a data row at the default and larger size steps in the table
    /// presentation. A table row treats this as a floor, so a wrapped cell can still grow; the stacked
    /// presentation renders records as content-sized blocks and ignores it. <c>Xs</c>/<c>Sm</c> stay
    /// content-sized and the default <c>auto</c> leaves every step content-sized.</summary>
    [CssVar(DataGridField.RowHeight)] public string RowHeight { get; init; } = "auto";

    /// <summary>Minimum height of the header row at the default and larger size steps in the table
    /// presentation; the stacked presentation's control bar is content-sized. The default <c>auto</c>
    /// leaves it content-sized.</summary>
    [CssVar(DataGridField.HeaderHeight)] public string HeaderHeight { get; init; } = "auto";

    /// <summary>Minimum height of a data row when <c>Dense</c> is on, in the table presentation; the
    /// stacked presentation ignores it. The default <c>auto</c> leaves it content-sized.</summary>
    [CssVar(DataGridField.RowHeightDense)] public string RowHeightDense { get; init; } = "auto";

    /// <summary>Minimum height of the header row when <c>Dense</c> is on, in the table presentation;
    /// the stacked presentation's control bar ignores it. The default <c>auto</c> leaves it
    /// content-sized.</summary>
    [CssVar(DataGridField.HeaderHeightDense)] public string HeaderHeightDense { get; init; } = "auto";

    /// <summary>Font size of a composite-column secondary label.</summary>
    [CssVar(DataGridField.CompositeLabelSize)] public string CompositeLabelSize { get; init; } = Var(Css.Tokens.Typography.LabelSmall.Size);

    /// <summary>Width of the column resize handle.</summary>
    [CssVar(DataGridField.ResizeHandleWidth)] public required string ResizeHandleWidth { get; init; }

    /// <summary>Width of the divider between records in card mode.</summary>
    [CssVar(DataGridField.RecordDividerWidth)] public string RecordDividerWidth { get; init; } = Var(Css.Tokens.Border.WidthEmphasis);

    /// <summary>Width of the aggregate-row divider.</summary>
    [CssVar(DataGridField.AggregateDividerWidth)] public string AggregateDividerWidth { get; init; } = Var(Css.Tokens.Border.WidthEmphasis);

    /// <summary>Width of the filter-group accent rail.</summary>
    [CssVar(DataGridField.FilterGroupRail)] public required string FilterGroupRail { get; init; }

    /// <summary>Focus outline of the active (keyboard) cell.</summary>
    [CssVar(DataGridField.ActiveCellOutline)] public string ActiveCellOutline { get; init; } = $"{Var(Css.Tokens.Border.WidthEmphasis)} {Var(Css.Tokens.Border.Style)} {Var(Css.Tokens.Color.Primary)}";

    /// <summary>Minimum width of the column-picker dropdown.</summary>
    [CssVar(DataGridField.ColumnPickerMinWidth)] public required string ColumnPickerMinWidth { get; init; }

    /// <summary>Tallest the filter menu's value checklist grows before it scrolls, expressed as a
    /// multiple of the grid's 32 spacing step so the theme's spacing scale owns the value.</summary>
    [CssVar(DataGridField.FilterMenuListMaxHeight)]
    public string FilterMenuListMaxHeight { get; init; } = $"calc({Var(Css.Tokens.Spacing.S32)} * 2.75)";

    /// <summary>Tallest the column picker grows before it scrolls. A theme that leaves the picker
    /// unbounded parks it at <c>none</c>; the placement engine still keeps the panel on screen.</summary>
    [CssVar(DataGridField.ColumnPickerMaxHeight)]
    public required string ColumnPickerMaxHeight { get; init; }

    /// <summary>Tallest the filter builder tree grows before it scrolls. Defaults to the shared
    /// overlay panel cap, so the builder keeps the height it had before this token existed.</summary>
    [CssVar(DataGridField.FilterBuilderMaxHeight)]
    public string FilterBuilderMaxHeight { get; init; } = Var(Css.Tokens.Overlay.PanelMaxBlockSize);

    /// <summary>
    /// Paint for a cell inside an Excel-style selected range (full background value incl. alpha).
    /// </summary>
    /// <remarks>
    /// Deliberately not the shared selected layer: a range is a different state from a selected row -
    /// it marks an extent being worked on rather than a chosen record - and one token for both would
    /// assert they are the same thing, leaving no way to tell them apart in a grid that does both.
    /// </remarks>
    [CssVar(DataGridField.RangeLayer)] public string RangeLayer { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.Primary)} 14%, transparent)";

    /// <summary>Tint percentage for the row currently being edited.</summary>
    [CssVar(DataGridField.RowEditingPct)] public required string RowEditingPct { get; init; }

    /// <summary>Paint of the row currently being edited. The default mixes the accent over the surface
    /// at <see cref="RowEditingPct"/>; a theme may name a different pair or a flat fill.</summary>
    [CssVar(DataGridField.EditingBg)] public string EditingBg { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.Primary)} {Var(DataGridField.RowEditingPct)}, {Var(Css.Tokens.Color.Surface)})";

    /// <summary>Fill of the group-count chip.</summary>
    [CssVar(DataGridField.GroupCountBg)] public string GroupCountBg { get; init; } = Var(Css.Tokens.Color.SecondaryContainer);
    /// <summary>Text colour of the group-count chip.</summary>
    [CssVar(DataGridField.GroupCountColor)] public string GroupCountColor { get; init; } = Var(Css.Tokens.Color.OnSecondaryContainer);
    /// <summary>Fill of the filter-builder condition counter.</summary>
    [CssVar(DataGridField.FilterCountBg)] public string FilterCountBg { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Text colour of the filter-builder condition counter.</summary>
    [CssVar(DataGridField.FilterCountColor)] public string FilterCountColor { get; init; } = Var(Css.Tokens.Color.OnPrimary);
    /// <summary>Fill of the AND/OR connector chip.</summary>
    [CssVar(DataGridField.ConnectorBg)] public string ConnectorBg { get; init; } = Var(Css.Tokens.Color.PrimaryContainer);
    /// <summary>Text colour of the AND/OR connector chip.</summary>
    [CssVar(DataGridField.ConnectorColor)] public string ConnectorColor { get; init; } = Var(Css.Tokens.Color.OnPrimaryContainer);
    /// <summary>Border colour of the AND/OR connector chip.</summary>
    [CssVar(DataGridField.ConnectorBorder)] public string ConnectorBorder { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Accent rail of a filter-builder group. Its width is <see cref="FilterGroupRail"/>.</summary>
    [CssVar(DataGridField.FilterGroupRailColor)] public string FilterGroupRailColor { get; init; } = Var(Css.Tokens.Color.Primary);

    /// <summary>Opacity percentage of the loading veil.</summary>
    [CssVar(DataGridField.LoadingVeilPct)] public required string LoadingVeilPct { get; init; }

    /// <summary>Opacity of the dimmed content behind the loading veil.</summary>
    [CssVar(DataGridField.LoadingDim)] public required string LoadingDim { get; init; }
}
