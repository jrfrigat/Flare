namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for data grid field.</summary>
public static class DataGridField
{
    // DataGrid color/bg are NOT tokenized here: the grid reuses the shared color roles and
    // --flare-state-* directly, and cell/header typography and padding are the shared --flare-table-*
    // tokens read by both FlareTable and FlareDataGrid. Only grid-specific geometry - icon sizes,
    // row heights, divider/handle widths, overlay percentages - are tokens.
    /// <summary>CSS custom-property name for the sort-direction icon size.</summary>
    public const string SortIconSize = "--flare-datagrid-sort-icon-size";
    /// <summary>CSS custom-property name for the multi-sort priority badge size.</summary>
    public const string SortPrioritySize = "--flare-datagrid-sort-priority-size";
    /// <summary>CSS custom-property name for the filter-icon size.</summary>
    public const string FilterIconSize = "--flare-datagrid-filter-icon-size";
    /// <summary>CSS custom-property name for the boolean-cell icon size.</summary>
    public const string BoolIconSize = "--flare-datagrid-bool-icon-size";
    /// <summary>CSS custom-property name for the toolbar-button icon size.</summary>
    public const string BtnIconSize = "--flare-datagrid-btn-icon-size";
    /// <summary>CSS custom-property name for the close-icon size.</summary>
    public const string CloseIconSize = "--flare-datagrid-close-icon-size";
    /// <summary>CSS custom-property name for the group/tree chevron size.</summary>
    public const string ChevronSize = "--flare-datagrid-chevron-size";
    /// <summary>CSS custom-property name for the detail-row toggle icon size.</summary>
    public const string DetailIconSize = "--flare-datagrid-detail-icon-size";
    /// <summary>CSS custom-property name for the tree-toggle icon size.</summary>
    public const string TreeToggleSize = "--flare-datagrid-tree-toggle-size";
    /// <summary>CSS custom-property name for the minimum height of a data row.</summary>
    public const string RowHeight = "--flare-datagrid-row-height";
    /// <summary>CSS custom-property name for the minimum height of the header row.</summary>
    public const string HeaderHeight = "--flare-datagrid-header-height";
    /// <summary>CSS custom-property name for the minimum height of a dense data row.</summary>
    public const string RowHeightDense = "--flare-datagrid-row-height-dense";
    /// <summary>CSS custom-property name for the minimum height of the dense header row.</summary>
    public const string HeaderHeightDense = "--flare-datagrid-header-height-dense";
    /// <summary>CSS custom-property name for the composite-column label size.</summary>
    public const string CompositeLabelSize = "--flare-datagrid-composite-label-size";
    /// <summary>CSS custom-property name for the column resize-handle width.</summary>
    public const string ResizeHandleWidth = "--flare-datagrid-resize-handle-width";
    /// <summary>CSS custom-property name for the record (card) divider width.</summary>
    public const string RecordDividerWidth = "--flare-datagrid-record-divider-width";
    /// <summary>CSS custom-property name for the aggregate-row divider width.</summary>
    public const string AggregateDividerWidth = "--flare-datagrid-aggregate-divider-width";
    /// <summary>CSS custom-property name for the filter-group rail width.</summary>
    public const string FilterGroupRail = "--flare-datagrid-filter-group-rail";
    /// <summary>CSS custom-property name for the active-cell focus outline.</summary>
    public const string ActiveCellOutline = "--flare-datagrid-active-cell-outline";
    /// <summary>CSS custom-property name for the column-picker minimum width.</summary>
    public const string ColumnPickerMinWidth = "--flare-datagrid-column-picker-min-width";
    /// <summary>CSS custom-property name for the tallest the filter menu's value list grows before it scrolls.</summary>
    public const string FilterMenuListMaxHeight = "--flare-datagrid-filter-menu-list-max-height";
    /// <summary>CSS custom-property name for the tallest the column picker grows before it scrolls.</summary>
    public const string ColumnPickerMaxHeight = "--flare-datagrid-column-picker-max-height";
    /// <summary>CSS custom-property name for the tallest the filter builder tree grows before it scrolls.</summary>
    public const string FilterBuilderMaxHeight = "--flare-datagrid-filter-builder-max-height";
    /// <summary>CSS custom-property name for the cell-range selection paint.</summary>
    public const string RangeLayer = "--flare-datagrid-range-layer";
    /// <summary>CSS custom-property name for the row-being-edited tint percentage.</summary>
    public const string RowEditingPct = "--flare-datagrid-row-editing-pct";

    /// <summary>Fill of the group-count chip.</summary>
    public const string GroupCountBg = "--flare-datagrid-group-count-bg";
    /// <summary>Text colour of the group-count chip.</summary>
    public const string GroupCountColor = "--flare-datagrid-group-count-color";
    /// <summary>Fill of the filter-builder condition counter.</summary>
    public const string FilterCountBg = "--flare-datagrid-filter-count-bg";
    /// <summary>Text colour of the filter-builder condition counter.</summary>
    public const string FilterCountColor = "--flare-datagrid-filter-count-color";
    /// <summary>Fill of the AND/OR connector chip.</summary>
    public const string ConnectorBg = "--flare-datagrid-connector-bg";
    /// <summary>Text colour of the AND/OR connector chip.</summary>
    public const string ConnectorColor = "--flare-datagrid-connector-color";
    /// <summary>Border colour of the AND/OR connector chip.</summary>
    public const string ConnectorBorder = "--flare-datagrid-connector-border";
    /// <summary>Accent rail of a filter-builder group.</summary>
    public const string FilterGroupRailColor = "--flare-datagrid-filter-group-rail-color";
    /// <summary>Paint of the row currently being edited (a full background value).</summary>
    public const string EditingBg = "--flare-datagrid-editing-bg";
    /// <summary>CSS custom-property name for the loading-veil opacity percentage.</summary>
    public const string LoadingVeilPct = "--flare-datagrid-loading-veil-pct";
    /// <summary>CSS custom-property name for the loading content dim opacity.</summary>
    public const string LoadingDim = "--flare-datagrid-loading-dim";
}
