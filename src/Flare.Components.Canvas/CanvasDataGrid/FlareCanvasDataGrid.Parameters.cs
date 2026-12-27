using Flare.Abstractions.Tokens;
using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// Public parameter surface of FlareCanvasDataGrid. Kept in its own file, like FlareDataGrid.
public partial class FlareCanvasDataGrid<TItem>
{
    /// <summary>In-memory row source. The grid treats another collection reference or a changed count as
    /// new data, sorts and filters it in memory, and re-reads it on the next render.</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }

    /// <summary>The columns as data, named like the DOM grid's <c>ColumnDefinitions</c>. Frozen columns
    /// are laid out first, in declaration order, ahead of the scrolling columns.</summary>
    [Parameter] public IEnumerable<CanvasGridColumn<TItem>>? ColumnDefinitions { get; set; }

    /// <summary>
    /// Height of the component's viewport as a CSS length. The canvas has no intrinsic height, so a
    /// written length, including a percentage, sizes the grid directly. Unset spends the height the
    /// parent gives it (a definite-height ancestor is needed); <c>"auto"</c> and <c>"none"</c> opt out
    /// of filling and still need an ancestor height or an explicit Style height.
    /// </summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Compact row height and cell padding, using the theme's dense table tokens.</summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>Alternating row background ("zebra" striping).</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Highlights the row under the pointer on hover.</summary>
    [Parameter] public bool Hoverable { get; set; }

    /// <summary>Draws vertical dividers between columns.</summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>Size step that selects the table density and typography, like the DOM grid's
    /// <c>Size</c>. Null keeps the enclosing <see cref="FlareSizeScope"/> or the default step.</summary>
    [Parameter] public FlareSize? Size { get; set; }

    /// <summary>Number of rows fetched above and below the visible window. Null uses 20 rows, or 10 when
    /// <see cref="Dense"/> is set, like the DOM grid.</summary>
    [Parameter] public int? OverscanCount { get; set; }

    /// <summary>Accessible name of the grid element.</summary>
    [Parameter] public string? TableAriaLabel { get; set; }

    /// <summary>Enables Excel-like cell-range selection, like the DOM grid. With the grid focused, arrow
    /// keys move the active cell, Shift+Arrow (and Shift+Home/End) extend a rectangular selection,
    /// click-drag and Shift+Click select with the mouse, Escape clears it and Ctrl+A selects all
    /// filtered cells. Ctrl+C copies tab-separated text and an HTML table, Ctrl+Shift+C includes the
    /// column titles, and Ctrl+V pastes tab-separated text. Off by default.</summary>
    [Parameter] public bool CellSelection { get; set; }

    /// <summary>Raised on Ctrl+V when <see cref="CellSelection"/> is enabled: the clipboard's
    /// tab-separated text is parsed and mapped onto the cells starting at the top-left of the current
    /// selection. The handler applies each cell's value to its row item; without a handler the grid
    /// writes each cell through <see cref="CanvasGridColumn{TItem}.SetValue"/> or a writable public
    /// property or field named by the column key, like the DOM grid.</summary>
    [Parameter] public EventCallback<DataGridPaste<TItem>> OnPaste { get; set; }

    /// <summary>How many rows the user may select, like the DOM grid's <c>SelectionMode</c>. Single
    /// toggles the clicked row; Multiple adds a leading checkbox column with a select-all header and
    /// toggles rows on click, Space and Ctrl+A; Escape clears the selection. Selected rows keep the
    /// theme's selected state layer and raise <see cref="SelectedItemsChanged"/>.</summary>
    [Parameter] public SelectionMode SelectionMode { get; set; } = SelectionMode.None;

    /// <summary>Optional two-way bound set of selected rows, like the DOM grid's
    /// <c>SelectedItems</c>. When set, the grid updates this set directly and reports changes through
    /// <see cref="SelectedItemsChanged"/>; null keeps the grid's own set.</summary>
    [Parameter] public HashSet<TItem>? SelectedItems { get; set; }

    /// <summary>Raised after row selection changes (row or checkbox click, Space, Ctrl+A, Escape,
    /// select-all toggle, <see cref="ClearSelectionAsync"/>) with the selected rows.</summary>
    [Parameter] public EventCallback<HashSet<TItem>> SelectedItemsChanged { get; set; }

    /// <summary>Content shown over the grid while it has no rows.</summary>
    [Parameter] public RenderFragment? EmptyStateContent { get; set; }

    /// <summary>Editing mode, named like the DOM grid's <c>EditMode</c>: no editing unless columns opt
    /// in (<see cref="DataGridEditMode.None"/>), one cell at a time (<see cref="DataGridEditMode.Cell"/>),
    /// one row at a time (<see cref="DataGridEditMode.Inline"/>) or several rows at once
    /// (<see cref="DataGridEditMode.Batch"/>). Marking any column
    /// <see cref="CanvasGridColumn{TItem}.Editable"/> enables inline row editing even when the value is
    /// <see cref="DataGridEditMode.None"/>, matching the DOM grid.</summary>
    [Parameter] public DataGridEditMode EditMode { get; set; } = DataGridEditMode.None;

    /// <summary>Chooses inline filters under the header (<see cref="DataGridFilterMode.Simple"/>) or a
    /// filter trigger in each filterable header that opens the shared filter menu
    /// (<see cref="DataGridFilterMode.Menu"/>).</summary>
    [Parameter] public DataGridFilterMode FilterMode { get; set; } = DataGridFilterMode.Simple;

    /// <summary>Maximum height of the filter menu's value checklist as a CSS length. Null uses the
    /// theme's menu token.</summary>
    [Parameter] public string? FilterMenuMaxHeight { get; set; }

    /// <summary>Placeholder of the simple filter-row fields; null uses the localized default.</summary>
    [Parameter] public string? FilterPlaceholder { get; set; }

    /// <summary>Predicate applied before sorting and column filters, like the DOM grid's
    /// <c>QuickFilter</c>. Combined with <see cref="ApplyQuickFilter"/> when that is also active.</summary>
    [Parameter] public Func<TItem, bool>? QuickFilter { get; set; }

    /// <summary>Raised after a header click or <see cref="SortByAsync"/> changes the sort stack, with all
    /// active sorts in apply order.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridSort>> OnSortChanged { get; set; }

    /// <summary>Raised after a filter field, a select filter, the filter menu or a filter method changes
    /// the filters, with all active filters: text filters first, then typed filters.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridFilter>> OnFilterChanged { get; set; }

    /// <summary>Raised after a single-cell edit is committed in <see cref="DataGridEditMode.Cell"/>, with
    /// the row item, the column, the entered text and the parsed old and new values. When
    /// <see cref="CanvasGridColumn{TItem}.SetValue"/> is set the grid has already written the value.</summary>
    [Parameter] public EventCallback<CanvasGridCellEdit<TItem>> OnCellSaved { get; set; }

    /// <summary>Raised after a single-cell edit is cancelled with Escape in
    /// <see cref="DataGridEditMode.Cell"/>; the payload carries the original value text.</summary>
    [Parameter] public EventCallback<CanvasGridCellEdit<TItem>> OnCellCancelled { get; set; }

    /// <summary>Raised when an inline row edit is saved, with the row item. The edit buffer is available
    /// through <see cref="GetEditValues"/> during the callback; when a column has
    /// <see cref="CanvasGridColumn{TItem}.SetValue"/> the grid has already written that value.</summary>
    [Parameter] public EventCallback<TItem> OnRowSaved { get; set; }

    /// <summary>Raised when an inline row edit is cancelled, with the row item.</summary>
    [Parameter] public EventCallback<TItem> OnRowCancelled { get; set; }

    /// <summary>Raised when the batch edit is saved, with every batch row and its edit-buffer values keyed
    /// by column title. When a column has <see cref="CanvasGridColumn{TItem}.SetValue"/> the grid has
    /// already written that value.</summary>
    [Parameter] public EventCallback<IReadOnlyDictionary<TItem, IReadOnlyDictionary<string, string>>> OnBatchSave { get; set; }

    /// <summary>Raised when the batch edit is cancelled.</summary>
    [Parameter] public EventCallback OnBatchCancel { get; set; }

    /// <summary>Raised when a body cell is clicked, with the row item of that row. Like the DOM grid, a
    /// plain click on a data cell raises both this callback and <see cref="OnCellClick"/>; a click on the
    /// selection checkbox column toggles the row without raising a cell click.</summary>
    [Parameter] public EventCallback<TItem> RowClick { get; set; }

    /// <summary>Raised when a data cell is clicked, with the same <see cref="DataGridCellClick{TItem}"/>
    /// payload as the DOM grid's <c>OnCellClick</c>: row item, column key and title, row and column
    /// indexes, click count (2 or more on a double click) and modifiers. Fires for editable and
    /// read-only cells and does not prevent cell selection or a cell editor from opening.</summary>
    [Parameter] public EventCallback<DataGridCellClick<TItem>> OnCellClick { get; set; }

    /// <summary>Optional context that binds the grid to the DataGrid companion controls (export, column
    /// picker, pager, quick filter, filter builder and presets), the same way it binds to
    /// <c>FlareDataGrid</c>. When omitted the grid uses its own context, reachable through
    /// <see cref="ActiveContext"/> and cascaded to <see cref="ToolbarContent"/> and
    /// <see cref="FooterContent"/>.</summary>
    [Parameter] public DataGridContext<TItem>? Context { get; set; }

    /// <summary>Content rendered in a toolbar strip above the viewport, like the DOM grid's
    /// <c>ToolbarContent</c>. Companion controls placed here find the grid's context through the
    /// cascade, so they need no explicit binding.</summary>
    [Parameter] public RenderFragment? ToolbarContent { get; set; }

    /// <summary>Content rendered in a footer strip below the viewport, like the DOM grid's
    /// <c>FooterContent</c> (a pager or a status line). Companion controls placed here find the grid's
    /// context through the cascade.</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

    /// <summary>Column keys to hide, like the DOM grid's <c>HiddenColumns</c>. Hidden columns keep their
    /// place in the order and stay in the picker; they are left out of rendering, cell selection,
    /// copying and export. When set, treat the value as controlled and update it from
    /// <see cref="HiddenColumnsChanged"/>.</summary>
    [Parameter] public IReadOnlyCollection<string>? HiddenColumns { get; set; }

    /// <summary>Raised with the full set of hidden column keys whenever a column is shown or hidden.</summary>
    [Parameter] public EventCallback<IReadOnlyCollection<string>> HiddenColumnsChanged { get; set; }

    /// <summary>Controlled column display order by key, like the DOM grid's <c>ColumnOrder</c>: columns
    /// not listed keep their relative order after the listed ones. Frozen columns stay the leading block
    /// and right-frozen columns the trailing block; the order applies inside those blocks.</summary>
    [Parameter] public IReadOnlyList<string>? ColumnOrder { get; set; }

    /// <summary>Raised after the column order changes (programmatically or by dragging a header when
    /// <see cref="ReorderableColumns"/> is set), with the new order of all column keys.</summary>
    [Parameter] public EventCallback<IReadOnlyList<string>> OnColumnOrderChanged { get; set; }

    /// <summary>Lets the user reorder columns by dragging a header onto another column, like the DOM
    /// grid's <c>ReorderableColumns</c>. A click still sorts; a drag does not.</summary>
    [Parameter] public bool ReorderableColumns { get; set; }

    /// <summary>When set, the grid persists sort, text-filter, column (order, hidden columns and widths
    /// the user dragged) and paging state to browser storage under this key, restoring it on init and
    /// saving every user change. The payload is the same <c>DataGridPersistedState</c> shape the DOM
    /// grid writes, so one key can be shared with a <c>FlareDataGrid</c> over the same columns.</summary>
    [Parameter] public string? PersistStateKey { get; set; }

    /// <summary>Number of rows on a page, like the DOM grid's <c>PageSize</c>; <c>0</c> (the default)
    /// shows every filtered row and scrolls. Bind a <c>FlareDataGridPager</c> through the context to
    /// page through the set.</summary>
    [Parameter] public int PageSize { get; set; }

    /// <summary>Page-size choices offered by a bound <c>FlareDataGridPager</c>; empty hides its
    /// selector.</summary>
    [Parameter] public IReadOnlyList<int> RowsPerPageOptions { get; set; } = [];

    /// <summary>Caption of the rows-per-page selector when a pager binds without its own label; null
    /// uses the localized default.</summary>
    [Parameter] public string? RowsLabel { get; set; }

    /// <summary>Raised when the current page index changes.</summary>
    [Parameter] public EventCallback<int> OnPageChanged { get; set; }
}
