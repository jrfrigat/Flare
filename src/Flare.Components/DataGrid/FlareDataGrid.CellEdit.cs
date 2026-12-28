using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Flare.Components;

// Single-cell editing (DataGridEditMode.Cell): one active cell at a time, its edit buffer, commit and
// cancel events, and Enter/Tab movement to the next editable cell inside the rendered row window.
public partial class FlareDataGrid<TItem>
{
    private bool _editingCellActive;
    private TItem? _editingCellItem;
    private string? _editingCellKey;
    private string? _editingCellTitle;
    private int _editingCellRow = -1;
    private int _editingCellColumnIndex = -1;
    private string _editingCellSeed = string.Empty;
    private bool _focusCellEditorPending;
    private bool _focusTableAfterRender;

    // True when col may enter the single-cell editor: Editable and it has a value or a custom editor.
    private static bool IsCellEditable(DataGridColumn<TItem> col) =>
        col.Editable && (col.HasValue || col.EditTemplate is not null);

    private bool IsCellEditing(TItem item, DataGridColumn<TItem> col) =>
        _cellEditMode && _editingCellActive
        && _editingCellItem is not null
        && string.Equals(_editingCellKey, col.Key, StringComparison.Ordinal)
        && string.Equals(_editingCellTitle, col.Title, StringComparison.Ordinal)
        && EqualityComparer<TItem>.Default.Equals(_editingCellItem, item);

    // Starts editing one cell in Cell mode. The caller renders afterwards. A printable character starts
    // with that text replacing the seed; otherwise the buffer is seeded like a row editor.
    private bool BeginCellEdit(TItem item, DataGridColumn<TItem> col, int rowIndex, int columnIndex, string? initialValue = null)
    {
        if (!_cellEditMode || !IsCellEditable(col)) return false;
        _editingCellActive = true;
        _editingCellItem = item;
        _editingCellKey = col.Key;
        _editingCellTitle = col.Title;
        _editingCellRow = rowIndex;
        _editingCellColumnIndex = columnIndex;
        var seed = col.HasValue ? EditSeed(col, item) : string.Empty;
        _editingCellSeed = seed;
        _editValues.Clear();
        _editValues[col.Title] = initialValue ?? seed;
        _focusRow = rowIndex;
        _focusCol = columnIndex;
        _anchorRow = rowIndex;
        _anchorCol = columnIndex;
        _allCellRowCount = 0;
        _focusCellEditorPending = true;
        return true;
    }

    private void ResetCellEditState()
    {
        _editingCellActive = false;
        _editingCellItem = default;
        _editingCellKey = null;
        _editingCellTitle = null;
        _editingCellRow = -1;
        _editingCellColumnIndex = -1;
        _editingCellSeed = string.Empty;
        _focusCellEditorPending = false;
    }

    private DataGridCellEdit<TItem> CellEditPayload(TItem item, string key, string title, string value, int rowIndex, int columnIndex) =>
        new(item, key, value)
        {
            ColumnTitle = title,
            RowIndex = rowIndex,
            ColumnIndex = columnIndex,
        };

    internal Task HandleCellEditorKeyAsync(string key, bool shift) => InvokeAsync(async () =>
    {
        if (!_editingCellActive) return;
        switch (key)
        {
            case "Escape":
                await CancelCellEditAsync();
                break;
            case "Enter":
                await CommitCellEditAsync(shift ? CellEditMove.Up : CellEditMove.Down);
                break;
            case "Tab":
                await CommitCellEditAsync(shift ? CellEditMove.Left : CellEditMove.Right);
                break;
        }
    });

    private enum CellEditMove { None, Left, Right, Up, Down }

    private async Task CommitCellEditAsync(CellEditMove move)
    {
        if (!_editingCellActive) return;
        var item = _editingCellItem!;
        var key = _editingCellKey ?? string.Empty;
        var title = _editingCellTitle ?? string.Empty;
        var rowIndex = _editingCellRow;
        var columnIndex = _editingCellColumnIndex;
        var value = _editValues.TryGetValue(title, out var current) ? current : string.Empty;
        var payload = CellEditPayload(item, key, title, value, rowIndex, columnIndex);
        ResetCellEditState();
        if (OnCellSaved.HasDelegate)
            await OnCellSaved.InvokeAsync(payload);
        _editValues.Clear();
        if (move != CellEditMove.None)
            MoveCellEdit(item, rowIndex, columnIndex, move);
        StateHasChanged();
    }

    private async Task CancelCellEditAsync()
    {
        if (!_editingCellActive) return;
        var item = _editingCellItem!;
        var key = _editingCellKey ?? string.Empty;
        var title = _editingCellTitle ?? string.Empty;
        var rowIndex = _editingCellRow;
        var columnIndex = _editingCellColumnIndex;
        var payload = CellEditPayload(item, key, title, _editingCellSeed, rowIndex, columnIndex);
        ResetCellEditState();
        _editValues.Clear();
        if (OnCellCancelled.HasDelegate)
            await OnCellCancelled.InvokeAsync(payload);
        _focusTableAfterRender = true;
        StateHasChanged();
    }

    // Enter/Tab commit and move to the next editable cell when it is already inside the rendered row
    // window; leaving the virtual window simply commits instead of opening an invisible editor.
    private void MoveCellEdit(TItem currentItem, int rowIndex, int columnIndex, CellEditMove move)
    {
        var rows = _pageItems;
        var columns = _visibleColumns;
        if (rows.Count == 0 || columns.Count == 0) return;
        if (rowIndex < 0 || rowIndex >= rows.Count || columnIndex < 0 || columnIndex >= columns.Count) return;
        if (!EqualityComparer<TItem>.Default.Equals(rows[rowIndex], currentItem)) return;
        var targetRow = -1;
        var targetColumn = -1;
        switch (move)
        {
            case CellEditMove.Right:
            case CellEditMove.Left:
            {
                var step = move == CellEditMove.Right ? 1 : -1;
                for (var c = columnIndex + step; c >= 0 && c < columns.Count; c += step)
                {
                    if (IsCellEditable(columns[c])) { targetRow = rowIndex; targetColumn = c; break; }
                }
                if (targetRow < 0)
                {
                    for (var r = rowIndex + step; r >= 0 && r < rows.Count; r += step)
                    {
                        var found = false;
                        for (var c = step > 0 ? 0 : columns.Count - 1; c >= 0 && c < columns.Count; c += step)
                        {
                            if (IsCellEditable(columns[c])) { targetRow = r; targetColumn = c; found = true; break; }
                        }
                        if (found) break;
                    }
                }
                break;
            }
            case CellEditMove.Down:
            case CellEditMove.Up:
            {
                var step = move == CellEditMove.Down ? 1 : -1;
                if (!IsCellEditable(columns[columnIndex])) return;
                var next = rowIndex + step;
                if (next >= 0 && next < rows.Count)
                {
                    targetRow = next;
                    targetColumn = columnIndex;
                }
                break;
            }
        }
        if (targetRow < 0 || targetColumn < 0) return;
        // The edited row is certainly rendered; only a move to another row depends on the window.
        if (targetRow != rowIndex && !IsRowRendered(targetRow)) return;
        BeginCellEdit(rows[targetRow], columns[targetColumn], targetRow, targetColumn);
    }

    private bool IsRowRendered(int rowIndex)
    {
        if (!_shouldVirtualize) return true;
        if (!_useScrollWindow) return false;
        var total = _pageItems.Count;
        if (!_virtualWindow.HasGeometry || _virtualWindow.GeometryTotal != total)
        {
            // JS has not reported the measured window yet (the first frame, a small set whose
            // geometry was not sent, or a bUnit render): the fallback window is what gets rendered.
            var fallback = GetVirtualWindow();
            return rowIndex >= fallback.Start && rowIndex < fallback.End;
        }
        return rowIndex >= _virtualWindow.Start && rowIndex < _virtualWindow.End;
    }

    private bool TryBeginFocusedCellEdit(string? initialValue)
    {
        if (!_cellEditMode) return false;
        var rows = _pageItems;
        var columns = _visibleColumns;
        if (_focusRow < 0 || _focusRow >= rows.Count || _focusCol < 0 || _focusCol >= columns.Count) return false;
        var col = columns[_focusCol];
        if (!IsCellEditable(col)) return false;
        if (initialValue is not null)
        {
            var type = ResolveColumnDataType(col.Key, col.Type);
            if (type is not (ColumnDataType.Auto or ColumnDataType.Text or ColumnDataType.Number))
                initialValue = null;
        }
        return BeginCellEdit(rows[_focusRow], col, _focusRow, _focusCol, initialValue);
    }

    private async Task SyncCellEditFocusAsync()
    {
        if (_focusTableAfterRender)
        {
            _focusTableAfterRender = false;
            try { await _tableRef.FocusAsync(); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        if (_focusCellEditorPending)
        {
            _focusCellEditorPending = false;
            if (!_editingCellActive) return;
            try { await Grid.FocusCellEditorAsync(_tableRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
    }
}
