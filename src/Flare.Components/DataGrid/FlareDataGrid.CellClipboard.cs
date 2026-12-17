using System.Text;
using Microsoft.JSInterop;

namespace Flare.Components;

public partial class FlareDataGrid<TItem>
{
    private const int MaxClipboardCells = 1_000_000;
    private const int MaxClipboardCharacters = 4_000_000;

    private int _allCellRowCount;
    private string? _shortcutTableId;
    private DotNetObjectReference<GridShortcutReceiver>? _shortcutsRef;

    private bool SupportsSelectAllCells => !_virtualProvider || _infiniteMode;
    private string? GridShortcutMode => CellSelection ? (SupportsSelectAllCells ? "cells" : "range")
        : SelectionMode == SelectionMode.Multiple ? "rows" : null;
    private bool HasClipboardRange => CellSelection && (_allCellRowCount > 0 ||
        _anchorRow >= 0 && _anchorCol >= 0 && _focusRow >= 0 && _focusCol >= 0);

    private IList<TItem> LoadedCellRows => _provider is null ? SortedUnpaged() : _pageItems;

    /// <summary>
    /// Selects visible data columns across the filtered local rows, including other pages and rows
    /// outside the viewport. For a provider, uses only materialized page or infinite-scroll rows.
    /// Does not change keyboard focus, row selection, or fetch additional rows.
    /// </summary>
    /// <returns>False if cell selection is off, there are no selectable cells, or the provider uses
    /// windowed virtualization without a materialized row set.</returns>
    public bool SelectAllCells()
    {
        if (!CellSelection || !SupportsSelectAllCells) return false;
        var columns = _visibleColumns;
        if (!columns.Exists(static c => !c.ExcludeFromCellSelection)) return false;
        var count = LoadedCellRows.Count;
        if (count == 0) return false;

        _allCellRowCount = count;
        _dragSelecting = false;
        StateHasChanged();
        return true;
    }

    /// <summary>Copies selected cells as tab-separated display text, in row and column display order.</summary>
    /// <param name="includeHeaders">Prepend the selected columns' text titles as the first row.</param>
    /// <returns>False without writing to the clipboard if no cells are selected or the result
    /// exceeds one million cells or four million UTF-16 code units.</returns>
    public async Task<bool> CopyCellRangeAsync(bool includeHeaders = false)
    {
        if (!HasClipboardRange) return false;

        var all = _allCellRowCount > 0;
        var rows = all ? LoadedCellRows : _pageItems;
        var columns = _visibleColumns;
        var firstRow = all ? 0 : Math.Min(_anchorRow, _focusRow);
        var lastRow = all ? Math.Min(_allCellRowCount, rows.Count) - 1
            : Math.Min(Math.Max(_anchorRow, _focusRow), rows.Count - 1);
        var firstColumn = all ? 0 : Math.Min(_anchorCol, _focusCol);
        var lastColumn = all ? columns.Count - 1 : Math.Min(Math.Max(_anchorCol, _focusCol), columns.Count - 1);
        if (firstRow > lastRow || firstColumn > lastColumn) return false;

        var columnCount = 0;
        for (var c = firstColumn; c <= lastColumn; c++)
            if (!columns[c].ExcludeFromCellSelection) columnCount++;
        if (columnCount == 0 || (lastRow - firstRow + 1L + (includeHeaders ? 1 : 0)) * columnCount > MaxClipboardCells)
            return false;

        var text = new StringBuilder();
        for (var r = includeHeaders ? firstRow - 1 : firstRow; r <= lastRow; r++)
        {
            var first = true;
            for (var c = firstColumn; c <= lastColumn; c++)
            {
                var col = columns[c];
                if (col.ExcludeFromCellSelection) continue;
                var value = r < firstRow ? col.Title : CellDisplayText(col, rows[r]);
                if (value.Length > MaxClipboardCharacters - text.Length - (first ? 0 : 1)) return false;
                if (!first) text.Append('\t');
                text.Append(value);
                first = false;
            }
            if (r == lastRow) break;
            if (text.Length == MaxClipboardCharacters) return false;
            text.Append('\n');
        }

        await Clipboard.CopyAsync(text.ToString());
        return true;
    }

    private async Task EnsureGridShortcutsAsync()
    {
        var id = _tableRef.Id;
        if (GridShortcutMode is null || string.IsNullOrEmpty(id) || id == _shortcutTableId) return;
        _shortcutsRef ??= DotNetObjectReference.Create(new GridShortcutReceiver(this));
        try
        {
            await Grid.InitShortcutsAsync(_tableRef, _shortcutsRef);
            _shortcutTableId = id;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private sealed class GridShortcutReceiver(FlareDataGrid<TItem> owner)
    {
        [JSInvokable]
        public Task OnGridShortcut(string code, bool shift) => owner.HandleGridShortcutAsync(code, shift);
    }

    internal Task HandleGridShortcutAsync(string code, bool shift) => InvokeAsync(async () =>
    {
        switch (code)
        {
            case "KeyA" when !shift && CellSelection:
                SelectAllCells();
                break;
            case "KeyA" when !shift && SelectionMode == SelectionMode.Multiple:
                foreach (var row in _pageItems) _selection.Add(row);
                await SelectedItemsChanged.InvokeAsync(_selection);
                StateHasChanged();
                break;
            case "KeyC" when HasClipboardRange:
                await CopyCellRangeAsync(shift);
                break;
            case "KeyV" when !shift && HasClipboardRange:
                await PasteCellRangeAsync();
                break;
        }
    });
}
