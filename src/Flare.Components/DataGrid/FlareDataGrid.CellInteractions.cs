using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Delegated JS cell interactions (range selection drag, click activation, editor blur) and their
// .NET receivers, split out of FlareDataGrid.Navigation.cs.
public partial class FlareDataGrid<TItem>
{
    private string? _cellInteractionTableId;
    private DotNetObjectReference<CellInteractionReceiver>? _cellInteractionRef;

    private bool CellInteractionsEnabled => CellSelection || _cellEditMode || OnCellClick.HasDelegate;

    private sealed class CellInteractionReceiver(FlareDataGrid<TItem> owner)
    {
        [JSInvokable]
        public Task OnCellRangeSelected(int startRow, int startCol, int endRow, int endCol, bool shift) =>
            owner.CommitCellRangeSelectionAsync(startRow, startCol, endRow, endCol, shift);

        [JSInvokable]
        public Task OnCellActivated(int row, int col, int clickCount, bool shift, bool ctrl, bool alt, bool meta) =>
            owner.HandleCellActivatedAsync(row, col, clickCount, shift, ctrl, alt, meta);

        [JSInvokable]
        public Task OnCellEditBlur(int row, int col) => owner.HandleCellEditBlurAsync(row, col);

        [JSInvokable]
        public Task OnCellEditorKey(string key, bool shift) => owner.HandleCellEditorKeyAsync(key, shift);
    }

    private async Task EnsureCellInteractionsAsync()
    {
        if (!CellInteractionsEnabled) return;
        var id = _tableRef.Id;
        if (string.IsNullOrEmpty(id) || id == _cellInteractionTableId) return;
        _cellInteractionRef ??= DotNetObjectReference.Create(new CellInteractionReceiver(this));
        try
        {
            await Grid.InitCellInteractionsAsync(_tableRef, _cellInteractionRef);
            _cellInteractionTableId = id;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private async Task DisposeCellInteractionsAsync()
    {
        if (_cellInteractionTableId is null) return;
        _cellInteractionTableId = null;
        try { await Grid.DisposeCellInteractionsAsync(_tableRef); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    // One delegated click from JS: raise OnCellClick and, in Cell mode, commit the active cell and open
    // the editor on the clicked editable cell (a Shift click with CellSelection only extends the range).
    internal Task HandleCellActivatedAsync(int row, int col, int clickCount, bool shift, bool ctrl, bool alt, bool meta) => InvokeAsync(async () =>
    {
        if (!CellInteractionsEnabled) return;
        var rows = _pageItems;
        var columns = _visibleColumns;
        if (row < 0 || row >= rows.Count || col < 0 || col >= columns.Count) return;
        var item = rows[row];
        var column = columns[col];
        if (IsCellEditing(item, column)) return;
        if (OnCellClick.HasDelegate)
        {
            await OnCellClick.InvokeAsync(new DataGridCellClick<TItem>(item, column.Key)
            {
                ColumnTitle = column.Title,
                RowIndex = row,
                ColumnIndex = col,
                ClickCount = Math.Max(1, clickCount),
                ShiftKey = shift,
                CtrlKey = ctrl,
                AltKey = alt,
                MetaKey = meta,
            });
            rows = _pageItems;
            columns = _visibleColumns;
            if (row >= rows.Count || col >= columns.Count) return;
            item = rows[row];
            column = columns[col];
        }
        if (!CellSelection)
        {
            _focusRow = row;
            _focusCol = col;
            _anchorRow = row;
            _anchorCol = col;
            _allCellRowCount = 0;
        }
        if (!_cellEditMode) { StateHasChanged(); return; }
        if (_editingCellActive)
            await CommitCellEditAsync(CellEditMove.None);
        if (IsCellEditable(column) && !(CellSelection && shift))
        {
            BeginCellEdit(item, column, row, col);
            StateHasChanged();
        }
        else if (_editingCellActive)
        {
            StateHasChanged();
        }
    });

    internal Task HandleCellEditBlurAsync(int row, int col) => InvokeAsync(async () =>
    {
        if (!_editingCellActive || _editingCellRow != row || _editingCellColumnIndex != col) return;
        await CommitCellEditAsync(CellEditMove.None);
    });
}
