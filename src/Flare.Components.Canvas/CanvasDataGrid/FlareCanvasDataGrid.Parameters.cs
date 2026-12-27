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

    /// <summary>Raised when a body cell is clicked, with the row item of that row.</summary>
    [Parameter] public EventCallback<TItem> RowClick { get; set; }
}
