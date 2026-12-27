using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Row selection: the selected set (optionally two-way bound through SelectedItems), row and
// checkbox toggles, select-all, clearing, and pushing the displayed selected row indices to the
// renderer. Cell-range selection remains in the renderer and the clipboard partial.
public partial class FlareCanvasDataGrid<TItem>
{
    private HashSet<TItem> _selection = [];
    private bool _selectionDirty = true;
    private int _pushedSelectionMode = -1;
    private int _pushedSelectionRevision = -1;
    private SelectionMode _selectionModeSeen = SelectionMode.None;

    private void TrackSelectionParameters()
    {
        if (SelectedItems is not null && !ReferenceEquals(SelectedItems, _selection))
        {
            _selection = SelectedItems;
            _selectionDirty = true;
        }
        if (SelectionMode != _selectionModeSeen)
        {
            _selectionModeSeen = SelectionMode;
            _selectionDirty = true;
        }
    }

    private int[] BuildSelectedRowIndices()
    {
        var rows = GetDisplayedRows();
        if (_selection.Count == 0 || rows.Count == 0) return Array.Empty<int>();
        var indices = new List<int>();
        for (var i = 0; i < rows.Count; i++)
            if (_selection.Contains(rows[i])) indices.Add(i);
        return indices.ToArray();
    }

    private async Task ToggleRowSelectionAsync(int row)
    {
        var rows = GetDisplayedRows();
        if (row < 0 || row >= rows.Count) return;
        var item = rows[row];
        if (SelectionMode != SelectionMode.None)
        {
            if (SelectionMode == SelectionMode.Single)
            {
                _selection = _selection.Contains(item) ? [] : [item];
            }
            else if (!_selection.Add(item))
            {
                _selection.Remove(item);
            }
            await RaiseSelectionChangedAsync();
        }
        if (RowClick.HasDelegate) await RowClick.InvokeAsync(item);
    }

    /// <summary>Selects or deselects one row, honoring <see cref="SelectionMode"/>, like the DOM grid's
    /// <c>SetRowSelectedAsync</c>: <see cref="SelectionMode.Single"/> replaces the selection, Multiple
    /// adds or removes the row. Does nothing when selection is off or the row is already in that state.</summary>
    /// <param name="item">The row to select or deselect.</param>
    /// <param name="selected">True to select it, false to deselect it.</param>
    public async Task SetRowSelectedAsync(TItem item, bool selected)
    {
        if (SelectionMode == SelectionMode.None || item is null) return;
        if (selected && SelectionMode == SelectionMode.Single)
        {
            if (_selection.Count == 1 && _selection.Contains(item)) return;
            _selection.Clear();
            _selection.Add(item);
        }
        else if (selected)
        {
            if (!_selection.Add(item)) return;
        }
        else if (!_selection.Remove(item))
        {
            return;
        }
        await RaiseSelectionChangedAsync();
    }

    /// <summary>Replaces the selection with <paramref name="items"/>, like the DOM grid's
    /// <c>SetSelectionAsync</c>; an empty sequence clears it.</summary>
    /// <param name="items">The rows to select.</param>
    public async Task SetSelectionAsync(IEnumerable<TItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        var next = new List<TItem>(items);
        if (next.Count == _selection.Count && next.All(_selection.Contains)) return;
        _selection.Clear();
        foreach (var item in next) _selection.Add(item);
        await RaiseSelectionChangedAsync();
    }

    /// <summary>Selects every displayed row (the current page when paging, the filtered set otherwise),
    /// like the DOM grid's <c>SelectAllAsync</c>.</summary>
    public async Task SelectAllAsync()
    {
        var rows = GetDisplayedRows();
        var changed = false;
        for (var i = 0; i < rows.Count; i++)
            if (_selection.Add(rows[i])) changed = true;
        if (!changed) return;
        await RaiseSelectionChangedAsync();
    }

    /// <summary>Clears the selected rows and raises <see cref="SelectedItemsChanged"/>.</summary>
    public async Task ClearSelectionAsync()
    {
        if (_selection.Count == 0) return;
        _selection.Clear();
        await RaiseSelectionChangedAsync();
    }

    private async Task RaiseSelectionChangedAsync()
    {
        _selectionDirty = true;
        if (SelectedItemsChanged.HasDelegate) await SelectedItemsChanged.InvokeAsync(_selection);
        NotifyContext(DataGridChange.Selection);
        StateHasChanged();
    }

    /// <summary>Starts editing the selected rows, like the DOM grid's <c>BeginEditSelectedAsync</c>:
    /// in <see cref="DataGridEditMode.Batch"/> every selected row joins the batch; otherwise the first
    /// selected row opens for editing. Does nothing when nothing is selected or the grid has no
    /// editable column.</summary>
    public async Task BeginEditSelectedAsync()
    {
        if (!InlineEditEnabled || _selection.Count == 0) return;
        if (EditMode == DataGridEditMode.Batch)
        {
            await BeginBatchEditAsync(_selection);
            return;
        }
        await BeginEditAsync(_selection.First());
    }

    /// <summary>Toggles the selection of the displayed row at <paramref name="row"/> (click or
    /// checkbox), with the DOM grid's semantics: None raises only <see cref="RowClick"/>, Single
    /// replaces or clears the selection, Multiple adds or removes the row. Raises
    /// <see cref="SelectedItemsChanged"/> before <see cref="RowClick"/> when a row was toggled.</summary>
    /// <param name="row">Zero-based row index in the displayed set.</param>
    [JSInvokable]
    public Task OnCanvasRowClick(int row) => ToggleRowSelectionAsync(row);

    /// <summary>Toggles every displayed row in or out of the selection: all filtered rows are removed
    /// when all are selected, otherwise every filtered row is added (header select-all checkbox).</summary>
    [JSInvokable]
    public async Task OnCanvasToggleSelectAll()
    {
        if (SelectionMode != SelectionMode.Multiple) return;
        var rows = GetDisplayedRows();
        var allSelected = rows.Count > 0;
        for (var i = 0; i < rows.Count && allSelected; i++)
            if (!_selection.Contains(rows[i])) allSelected = false;
        if (allSelected)
        {
            foreach (var row in rows) _selection.Remove(row);
        }
        else
        {
            foreach (var row in rows) _selection.Add(row);
        }
        await RaiseSelectionChangedAsync();
    }

    /// <summary>Adds every displayed row to the selection (Ctrl+A when cell selection is off and
    /// <see cref="SelectionMode.Multiple"/> is set), like the DOM grid's row select-all shortcut.</summary>
    [JSInvokable]
    public Task OnCanvasSelectAllRows()
        => SelectionMode == SelectionMode.Multiple ? SelectAllAsync() : Task.CompletedTask;

    /// <summary>Clears the selected rows (Escape), raising <see cref="SelectedItemsChanged"/>.</summary>
    [JSInvokable]
    public Task OnCanvasClearSelection() => ClearSelectionAsync();

    /// <summary>Raises <see cref="OnCellClick"/> for a click on the displayed cell, from the renderer:
    /// the same payload shape as the DOM grid's cell click (row item, column key and title, row and
    /// column indexes, click count and modifiers).</summary>
    /// <param name="row">Zero-based row index in the displayed set (the current page when paging).</param>
    /// <param name="columnIndex">Zero-based column index in display order.</param>
    /// <param name="clickCount">Consecutive click count (2 or more for a double click).</param>
    /// <param name="shift">True when Shift was held.</param>
    /// <param name="ctrl">True when Ctrl was held.</param>
    /// <param name="alt">True when Alt was held.</param>
    /// <param name="meta">True when Meta was held.</param>
    [JSInvokable]
    public async Task OnCanvasCellClick(int row, int columnIndex, int clickCount, bool shift, bool ctrl, bool alt, bool meta)
    {
        if (!OnCellClick.HasDelegate) return;
        var rows = GetDisplayedRows();
        if ((uint)row >= (uint)rows.Count || (uint)columnIndex >= (uint)_gridColumns.Count) return;
        var column = _gridColumns[columnIndex];
        await OnCellClick.InvokeAsync(new DataGridCellClick<TItem>(rows[row], column.Key)
        {
            ColumnTitle = column.Title,
            RowIndex = row,
            ColumnIndex = columnIndex,
            ClickCount = Math.Max(1, clickCount),
            ShiftKey = shift,
            CtrlKey = ctrl,
            AltKey = alt,
            MetaKey = meta,
        });
    }
}
