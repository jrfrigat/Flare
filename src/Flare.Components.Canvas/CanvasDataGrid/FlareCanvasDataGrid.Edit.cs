using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Editing: single-cell mode (one overlay editor, commit on Enter/Tab/blur, cancel on Escape),
// inline row editing and batch row editing (every editable column of an edited row renders a real
// Flare editor over its cell). The buffers hold round-trip-safe strings keyed by column title, the
// same contract the DOM grid's GetEditValues and edit callbacks expose.
public partial class FlareCanvasDataGrid<TItem>
{
    private const int EditKeep = 0;
    private const int EditMoved = 1;
    private const int EditClosed = 2;
    private const int EditIgnore = 3;
    private const int MoveNone = 0;
    private const int MoveRight = 1;
    private const int MoveLeft = -1;
    private const int MoveDown = 2;
    private const int MoveUp = -2;

    private bool _cellEditActive;
    private TItem? _cellEditItem;
    private CanvasGridColumn<TItem>? _cellEditColumn;
    private int _cellEditRow = -1;
    private int _cellEditCol = -1;
    private string _cellEditSeed = "";

    private TItem? _editingItem;
    private readonly Dictionary<string, string> _editValues = new(StringComparer.Ordinal);
    private readonly HashSet<TItem> _batchEditingItems = new();
#pragma warning disable CS8714
    private readonly Dictionary<TItem, Dictionary<string, string>> _batchEditValues = new();
#pragma warning restore CS8714

    private bool InlineEditEnabled => EditMode != DataGridEditMode.None || HasEditableColumn();

    private bool HasEditableColumn()
    {
        for (var i = 0; i < _gridColumns.Count; i++)
            if (IsCellEditable(_gridColumns[i])) return true;
        return false;
    }

    private static bool IsCellEditable(CanvasGridColumn<TItem> column) =>
        column.Editable && column.HasValue && column.IndexedValue is null;

    private bool CellEditMode => EditMode == DataGridEditMode.Cell;

    private readonly record struct RowEditView(TItem Item, int RowIndex, Dictionary<string, string> Buffer, bool Batch);

    private List<RowEditView> BuildEditingRows()
    {
        var list = new List<RowEditView>();
        if (_editingItem is not null)
        {
            var rowIndex = DisplayedRowIndex(_editingItem);
            if (rowIndex >= 0) list.Add(new RowEditView(_editingItem, rowIndex, _editValues, false));
        }
        if (_batchEditValues.Count > 0)
        {
            foreach (var pair in _batchEditValues)
            {
                var rowIndex = DisplayedRowIndex(pair.Key);
                if (rowIndex >= 0) list.Add(new RowEditView(pair.Key, rowIndex, pair.Value, true));
            }
            if (list.Count > 1) list.Sort(static (a, b) => a.RowIndex.CompareTo(b.RowIndex));
        }
        return list;
    }

    private int DisplayedRowIndex(TItem item)
    {
        var rows = GetDisplayedRows();
        for (var i = 0; i < rows.Count; i++)
            if (EqualityComparer<TItem>.Default.Equals(rows[i], item)) return i;
        return -1;
    }

    private void ResetCellEditState()
    {
        _cellEditActive = false;
        _cellEditItem = default;
        _cellEditColumn = null;
        _cellEditRow = -1;
        _cellEditCol = -1;
    }

    // Drops an active cell edit without raising any callback (used when sorting or filtering moves rows).
    private void CancelCellEditSilently()
    {
        if (!_cellEditActive) return;
        ResetCellEditState();
        _cellEditSeed = string.Empty;
        if (_editingItem is null) _editValues.Clear();
    }

    // Drops every edit state without raising callbacks (used when the items or columns are replaced).
    private void ResetEditingStateSilently()
    {
        ResetCellEditState();
        _cellEditSeed = string.Empty;
        _editingItem = default;
        _editValues.Clear();
        _batchEditingItems.Clear();
        _batchEditValues.Clear();
    }

    private void BeginCellEdit(TItem item, int rowIndex, CanvasGridColumn<TItem> column, int columnIndex, string? initial)
    {
        _editValues.Clear();
        _cellEditActive = true;
        _cellEditItem = item;
        _cellEditColumn = column;
        _cellEditRow = rowIndex;
        _cellEditCol = columnIndex;
        _cellEditSeed = EditSeed(column, item);
        _editValues[column.Title] = initial ?? _cellEditSeed;
    }

    private void BeginRowEdit(TItem item)
    {
        _editingItem = item;
        _editValues.Clear();
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            if (IsCellEditable(column)) _editValues[column.Title] = EditSeed(column, item);
        }
    }

    private void BeginBatchEdit(TItem item)
    {
        if (!_batchEditingItems.Add(item)) return;
        var buffer = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            if (IsCellEditable(column)) buffer[column.Title] = EditSeed(column, item);
        }
#pragma warning disable CS8714
        _batchEditValues[item] = buffer;
#pragma warning restore CS8714
    }

    private void ToggleBatchEdit(TItem item)
    {
        if (_batchEditingItems.Remove(item))
        {
            _batchEditValues.Remove(item);
        }
        else
        {
            BeginBatchEdit(item);
        }
    }

    /// <summary>Starts editing a row. In <see cref="DataGridEditMode.Batch"/> the row joins the batch;
    /// in <see cref="DataGridEditMode.Cell"/> the first editable cell opens; otherwise the row is
    /// inline-edited. Does nothing when the grid has no editable column.</summary>
    /// <param name="item">The row to edit.</param>
    public Task BeginEditAsync(TItem item)
    {
        if (!InlineEditEnabled || item is null) return Task.CompletedTask;
        if (EditMode == DataGridEditMode.Batch)
        {
            BeginBatchEdit(item);
        }
        else if (CellEditMode)
        {
            var rowIndex = DisplayedRowIndex(item);
            if (rowIndex < 0) return Task.CompletedTask;
            var columnIndex = -1;
            for (var i = 0; i < _gridColumns.Count; i++)
            {
                if (IsCellEditable(_gridColumns[i])) { columnIndex = i; break; }
            }
            if (columnIndex < 0) return Task.CompletedTask;
            BeginCellEdit(item, rowIndex, _gridColumns[columnIndex], columnIndex, null);
        }
        else
        {
            BeginRowEdit(item);
        }
        StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Adds rows to the batch edit set whatever the <see cref="EditMode"/>: each listed row
    /// renders its editors and the batch toolbar saves or cancels them together.</summary>
    /// <param name="items">Rows to add; rows already in the batch keep their values.</param>
    public Task BeginBatchEditAsync(IEnumerable<TItem> items)
    {
        if (!InlineEditEnabled || items is null) return Task.CompletedTask;
        var changed = false;
        foreach (var item in items)
        {
            if (item is null) continue;
            var before = _batchEditingItems.Count;
            BeginBatchEdit(item);
            if (_batchEditingItems.Count != before) changed = true;
        }
        if (changed) StateHasChanged();
        return Task.CompletedTask;
    }

    /// <summary>Saves every row in the batch edit set; raises <see cref="OnBatchSave"/>.</summary>
    public Task SaveBatchEditAsync() => SaveBatchAsync();

    /// <summary>Discards every batch edit; raises <see cref="OnBatchCancel"/>.</summary>
    public Task CancelBatchEditAsync() => CancelBatchAsync();

    /// <summary>Returns the current edit buffer keyed by column title: the inline row's values while
    /// it is edited or the active cell's value in cell mode. Available during the edit callbacks,
    /// like the DOM grid's <c>GetEditValues</c>.</summary>
    public IReadOnlyDictionary<string, string> GetEditValues() => _editValues;

    /// <summary>Starts editing a cell or row from the renderer (double-click, Enter, F2 or a printable
    /// character) and returns true when an editor is now shown.</summary>
    /// <param name="row">Zero-based row index in the displayed set.</param>
    /// <param name="columnIndex">Zero-based column index in display order.</param>
    /// <param name="initialText">Character typed over the active cell in cell mode, or null.</param>
    [JSInvokable]
    public Task<bool> BeginCanvasEdit(int row, int columnIndex, string? initialText)
    {
        if (!InlineEditEnabled) return Task.FromResult(false);
        var rows = GetDisplayedRows();
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count || row < 0 || row >= rows.Count)
            return Task.FromResult(false);
        var column = _gridColumns[columnIndex];
        if (!IsCellEditable(column)) return Task.FromResult(false);
        var item = rows[row];
        if (CellEditMode)
        {
            if (initialText is not null)
            {
                var type = ResolveType(column);
                if (type is not (ColumnDataType.Auto or ColumnDataType.Text or ColumnDataType.Number)) initialText = null;
            }
            BeginCellEdit(item, row, column, columnIndex, initialText);
        }
        else if (EditMode == DataGridEditMode.Batch)
        {
            BeginBatchEdit(item);
        }
        else if (_editingItem is null || !EqualityComparer<TItem>.Default.Equals(_editingItem, item))
        {
            BeginRowEdit(item);
        }
        StateHasChanged();
        return Task.FromResult(true);
    }

    /// <summary>Handles Enter, Tab or Escape pressed inside the cell editor. Returns the status and the
    /// target cell: <c>[0, row, col]</c> keeps the editor (rejected text), <c>[1, row, col]</c> moved
    /// the editor to the target cell, <c>[2, row, col]</c> closed the editor, <c>[3, row, col]</c>
    /// ignores a stale event.</summary>
    /// <param name="key">Key name: <c>Enter</c>, <c>Tab</c> or <c>Escape</c>.</param>
    /// <param name="shift">True when Shift is held.</param>
    [JSInvokable]
    public Task<int[]> OnCanvasEditorKey(string key, bool shift)
    {
        if (!_cellEditActive) return Task.FromResult(new[] { EditIgnore, -1, -1 });
        return key switch
        {
            "Escape" => CancelCellEditAsync(),
            "Enter" => CommitCellEditAsync(shift ? MoveUp : MoveDown),
            "Tab" => CommitCellEditAsync(shift ? MoveLeft : MoveRight),
            _ => Task.FromResult(new[] { EditKeep, _cellEditRow, _cellEditCol }),
        };
    }

    /// <summary>Commits the active cell editor when focus leaves it, unless the editor was rejected.</summary>
    /// <param name="row">Row index the editor was opened for.</param>
    /// <param name="columnIndex">Column index the editor was opened for.</param>
    [JSInvokable]
    public Task<int[]> OnCanvasEditorBlur(int row, int columnIndex)
    {
        if (!_cellEditActive || row != _cellEditRow || columnIndex != _cellEditCol)
            return Task.FromResult(new[] { EditIgnore, row, columnIndex });
        return CommitCellEditAsync(MoveNone);
    }

    private async Task<int[]> CommitCellEditAsync(int move)
    {
        if (!_cellEditActive || _cellEditColumn is not { } column || _cellEditItem is null)
            return new[] { EditClosed, -1, -1 };
        var row = _cellEditRow;
        var col = _cellEditCol;
        var item = _cellEditItem;
        var text = _editValues.TryGetValue(column.Title, out var current) ? current : string.Empty;
        var oldValue = column.GetValue(item);
        if (!TryParseEditedValue(column, oldValue, text, out var newValue))
            return new[] { EditKeep, row, col };

        column.SetValue?.Invoke(item, newValue);
        var payload = new CanvasGridCellEdit<TItem>(item, column.Key, text)
        {
            ColumnTitle = column.Title,
            RowIndex = row,
            ColumnIndex = col,
            Column = column,
            OldValue = oldValue,
            NewValue = newValue,
        };
        ResetCellEditState();
        _cellEditSeed = string.Empty;
        _editValues.Clear();
        InvalidateRows(resetScroll: false);
        StateHasChanged();
        if (OnCellSaved.HasDelegate) await OnCellSaved.InvokeAsync(payload);

        if (move != MoveNone && FindNextEditableCell(row, col, move, out var nextRow, out var nextCol))
        {
            var rows = GetDisplayedRows();
            if (nextRow >= 0 && nextRow < rows.Count)
            {
                BeginCellEdit(rows[nextRow], nextRow, _gridColumns[nextCol], nextCol, null);
                StateHasChanged();
                return new[] { EditMoved, nextRow, nextCol };
            }
        }
        return new[] { EditClosed, row, col };
    }

    private async Task<int[]> CancelCellEditAsync()
    {
        if (!_cellEditActive || _cellEditColumn is not { } column || _cellEditItem is null)
            return new[] { EditClosed, -1, -1 };
        var row = _cellEditRow;
        var col = _cellEditCol;
        var item = _cellEditItem;
        var payload = new CanvasGridCellEdit<TItem>(item, column.Key, _cellEditSeed)
        {
            ColumnTitle = column.Title,
            RowIndex = row,
            ColumnIndex = col,
            Column = column,
            OldValue = column.GetValue(item),
        };
        ResetCellEditState();
        _cellEditSeed = string.Empty;
        _editValues.Clear();
        StateHasChanged();
        if (OnCellCancelled.HasDelegate) await OnCellCancelled.InvokeAsync(payload);
        return new[] { EditClosed, row, col };
    }

    // Enter moves down/up within the same editable column; Tab moves to the next/previous editable
    // column and wraps to the next/previous row, like the DOM grid's cell editing.
    private bool FindNextEditableCell(int row, int col, int move, out int targetRow, out int targetCol)
    {
        targetRow = -1;
        targetCol = -1;
        var rowCount = RowCount;
        if (rowCount <= 0 || _gridColumns.Count == 0) return false;
        if (move is MoveDown or MoveUp)
        {
            var next = row + (move == MoveDown ? 1 : -1);
            if (next < 0 || next >= rowCount) return false;
            targetRow = next;
            targetCol = col;
            return true;
        }
        var step = move == MoveRight ? 1 : -1;
        for (var c = col + step; c >= 0 && c < _gridColumns.Count; c += step)
        {
            if (IsCellEditable(_gridColumns[c]))
            {
                targetRow = row;
                targetCol = c;
                return true;
            }
        }
        for (var r = row + step; r >= 0 && r < rowCount; r += step)
        {
            for (var c = step > 0 ? 0 : _gridColumns.Count - 1; c >= 0 && c < _gridColumns.Count; c += step)
            {
                if (IsCellEditable(_gridColumns[c]))
                {
                    targetRow = r;
                    targetCol = c;
                    return true;
                }
            }
        }
        return false;
    }

    private void ApplyEditBuffer(TItem item, Dictionary<string, string> buffer)
    {
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            if (!IsCellEditable(column) || column.SetValue is null) continue;
            if (!buffer.TryGetValue(column.Title, out var text)) continue;
            var oldValue = column.GetValue(item);
            if (!TryParseEditedValue(column, oldValue, text, out var newValue)) continue;
            if (Equals(oldValue, newValue)) continue;
            column.SetValue(item, newValue);
        }
    }

    private async Task SaveRowAsync()
    {
        if (_editingItem is null) return;
        var item = _editingItem;
        ApplyEditBuffer(item, _editValues);
        _editingItem = default;
        InvalidateRows(resetScroll: false);
        if (OnRowSaved.HasDelegate) await OnRowSaved.InvokeAsync(item);
        _editValues.Clear();
    }

    private async Task CancelRowAsync()
    {
        if (_editingItem is null) return;
        var item = _editingItem;
        _editingItem = default;
        _editValues.Clear();
        if (OnRowCancelled.HasDelegate) await OnRowCancelled.InvokeAsync(item);
    }

    private async Task SaveBatchAsync()
    {
#pragma warning disable CS8714
        var snapshot = new Dictionary<TItem, IReadOnlyDictionary<string, string>>();
#pragma warning restore CS8714
        foreach (var item in _batchEditingItems)
        {
            if (!_batchEditValues.TryGetValue(item, out var values)) continue;
            ApplyEditBuffer(item, values);
            snapshot[item] = values;
        }
        _batchEditingItems.Clear();
        _batchEditValues.Clear();
        InvalidateRows(resetScroll: false);
        StateHasChanged();
        if (OnBatchSave.HasDelegate) await OnBatchSave.InvokeAsync(snapshot);
    }

    private async Task CancelBatchAsync()
    {
        _batchEditingItems.Clear();
        _batchEditValues.Clear();
        StateHasChanged();
        if (OnBatchCancel.HasDelegate) await OnBatchCancel.InvokeAsync();
    }

    private Task ToggleBatchRowAsync(int rowIndex)
    {
        var rows = GetDisplayedRows();
        if (rowIndex < 0 || rowIndex >= rows.Count) return Task.CompletedTask;
        ToggleBatchEdit(rows[rowIndex]);
        StateHasChanged();
        return Task.CompletedTask;
    }

}
