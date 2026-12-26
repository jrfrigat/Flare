using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using System.Globalization;
using System.Reflection;

namespace Flare.Components;

// Pagination and keyboard navigation (arrow keys, Home/End, Enter). Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{
    // Anchor of the current cell-range selection (the active cell is _focusRow/_focusCol). -1 = none.
    private int _anchorRow = -1;
    private int _anchorCol = -1;
    private string? _cellSelectionTableId;
    private DotNetObjectReference<CellSelectionReceiver>? _cellSelectionRef;

    private sealed class CellSelectionReceiver(FlareDataGrid<TItem> owner)
    {
        [JSInvokable]
        public Task OnCellRangeSelected(int startRow, int startCol, int endRow, int endCol, bool shift) =>
            owner.CommitCellRangeSelectionAsync(startRow, startCol, endRow, endCol, shift);
    }

    private async Task EnsureCellSelectionAsync()
    {
        if (!CellSelection) return;
        var id = _tableRef.Id;
        if (string.IsNullOrEmpty(id) || id == _cellSelectionTableId) return;
        _cellSelectionRef ??= DotNetObjectReference.Create(new CellSelectionReceiver(this));
        try
        {
            await Grid.InitCellSelectionAsync(_tableRef, _cellSelectionRef);
            _cellSelectionTableId = id;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private async Task DisposeCellSelectionAsync()
    {
        if (_cellSelectionTableId is null) return;
        _cellSelectionTableId = null;
        try { await Grid.DisposeCellSelectionAsync(_tableRef); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    // Called once by the delegated JS selection when the drag ends: apply the same anchor/focus rules
    // the per-cell handlers used to apply on mousedown and enter, but with one render at the end.
    internal Task CommitCellRangeSelectionAsync(int startRow, int startCol, int endRow, int endCol, bool shift) => InvokeAsync(() =>
    {
        if (!CellSelection) return;
        var rows = _pageItems;
        var columns = _visibleColumns;
        var rowCount = rows.Count;
        if (_virtualProvider && rowCount == 0)
        {
            rowCount = _paged
                ? Math.Min(_effectivePageSize, Math.Max(0, _serverTotalCount - _page * _effectivePageSize))
                : _serverTotalCount;
        }
        if (rowCount == 0 || columns.Count == 0) return;
        if (startRow < 0 || startRow >= rowCount || endRow < 0 || endRow >= rowCount) return;
        if (startCol < 0 || startCol >= columns.Count || endCol < 0 || endCol >= columns.Count) return;
        if (columns[startCol].ExcludeFromCellSelection || columns[endCol].ExcludeFromCellSelection) return;
        var start = _allCellRowCount > 0 || !shift || _anchorRow < 0 || _anchorCol < 0;
        _allCellRowCount = 0;
        _focusRow = endRow;
        _focusCol = endCol;
        if (start)
        {
            _anchorRow = startRow;
            _anchorCol = startCol;
        }
        StateHasChanged();
    });

    // True when (rowIdx, colIdx) is inside the active cell-range rectangle (CellSelection only).
    private bool InCellRange(int rowIdx, int colIdx)
    {
        if (_allCellRowCount > 0)
            return rowIdx + (_provider is null ? _rowIndexOffset : 0) < _allCellRowCount;
        if (_focusRow < 0 || _anchorRow < 0) return false;
        var (r0, r1) = (Math.Min(_anchorRow, _focusRow), Math.Max(_anchorRow, _focusRow));
        var (c0, c1) = (Math.Min(_anchorCol, _focusCol), Math.Max(_anchorCol, _focusCol));
        return rowIdx >= r0 && rowIdx <= r1 && colIdx >= c0 && colIdx <= c1;
    }
    private async Task SetPage(int page)
    {
        _page = Math.Clamp(page, 0, Math.Max(0, _totalPages - 1));
        _focusRow = -1;
        await RaisePageChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
    }

    private async Task HandleGridKeyDown(KeyboardEventArgs e)
    {
        if (e.Key is "Control" or "Shift" or "Alt" or "Meta" || e.CtrlKey && e.Code is "KeyA" or "KeyC" or "KeyV")
            return;

        var rows = _pageItems;
        if (rows.Count == 0) return;

        if (_focusRow < 0 && e.Key is not ("Escape" or "PageUp" or "PageDown"))
        {
            if (e.Key is not ("ArrowDown" or "ArrowUp" or "ArrowLeft" or "ArrowRight" or "Home" or "End"))
                return;
            _allCellRowCount = 0;
            _focusRow = _focusCol = _anchorRow = _anchorCol = 0;
            return;
        }

        if (await HandleRowReorderKeyAsync(e, rows)) return;

        // Shift held with cell selection extends the range (anchor stays put); otherwise the anchor
        // collapses onto the moved active cell.
        var extend = CellSelection && e.ShiftKey && _allCellRowCount == 0;
        var isMove = e.Key is "ArrowDown" or "ArrowUp" or "ArrowRight" or "ArrowLeft" or "Home" or "End";

        switch (e.Key)
        {
            case "ArrowDown": _focusRow = Math.Min(_focusRow + 1, rows.Count - 1); break;
            case "ArrowUp": _focusRow = Math.Max(_focusRow - 1, 0); break;
            case "ArrowRight": _focusCol = Math.Min(_focusCol + 1, _visibleColumns.Count - 1); break;
            case "ArrowLeft": _focusCol = Math.Max(_focusCol - 1, 0); break;
            case "Home": _focusCol = 0; break;
            case "End": _focusCol = _visibleColumns.Count - 1; break;
            case "PageDown": await SetPage(_page + 1); break;
            case "PageUp": await SetPage(_page - 1); break;
            case "Enter" or " ":
                // Select/deselect focused row
                // _focusRow is >= 0 here: the guard above promotes a negative focus to 0 and returns.
                if (SelectionMode != SelectionMode.None && _focusRow < rows.Count)
                {
                    await HandleRowClickAsync(rows[_focusRow]);
                    StateHasChanged();
                }
                break;
            case "Delete":
                // Start editing focused row if editable
                if (_focusRow < rows.Count && _inlineEditEnabled)
                {
                    BeginEdit(rows[_focusRow]);
                    StateHasChanged();
                }
                break;
            case "Escape":
                // Cancel editing, or clear the selection: the cell range and the selected rows both
                // disappear together so the grid's AX state matches what is painted.
                if (_editingItem is not null)
                {
                    await CancelRowAsync(_editingItem);
                    StateHasChanged();
                }
                else
                {
                    if (CellSelection)
                    {
                        _focusRow = -1;
                        _focusCol = -1;
                        _anchorRow = -1;
                        _anchorCol = -1;
                        _allCellRowCount = 0;
                    }
                    if (SelectionMode != SelectionMode.None)
                    {
                        _selection.Clear();
                        await SelectedItemsChanged.InvokeAsync(_selection);
                    }
                }
                break;
        }

        // After moving the active cell, collapse the range onto it unless Shift is extending it.
        if (isMove && (!extend || _anchorRow < 0))
        {
            _allCellRowCount = 0;
            _anchorRow = _focusRow;
            _anchorCol = _focusCol;
        }
    }

    // Keyboard reorder for the rows the grid draws itself. A row's plain Space/Enter and arrows already
    // mean selection and navigation, so the move adds Alt: Alt+ArrowUp/Down moves the focused row one
    // position and raises OnRowReordered, the convention editors use to move a line. Alt+Space is left
    // alone - Windows opens the window menu on it before the page can refuse.
    private async Task<bool> HandleRowReorderKeyAsync(KeyboardEventArgs e, IList<TItem> rows)
    {
        if (!RowReorderable || !OnRowReordered.HasDelegate || rows.Count == 0) return false;
        if (!e.AltKey || e.Key is not ("ArrowUp" or "ArrowDown")) return false;

        var from = Math.Clamp(_focusRow, 0, rows.Count - 1);

        if (_treeMode)
        {
            // A tree row moves among its siblings: descendants of the neighbours are skipped and a
            // shallower row marks the end of the group, so the move never crosses a level.
            var depth = TreeDepthOf(rows[from]);
            var step = e.Key == "ArrowUp" ? -1 : 1;
            var to = -1;
            for (var i = from + step; i >= 0 && i < rows.Count; i += step)
            {
                var candidateDepth = TreeDepthOf(rows[i]);
                if (candidateDepth < depth) break;
                if (candidateDepth == depth) { to = i; break; }
            }

            if (to < 0) return true;

            var parent = TreeParentOf(rows, to);
            var position = step < 0 ? DataGridRowDropPosition.Before : DataGridRowDropPosition.After;
            await OnRowReordered.InvokeAsync(new DataGridRowReorder<TItem>(rows[from], rows[to], from, to)
            {
                Parent = parent,
                Position = position,
                Depth = depth,
            });
            _focusRow = to;
            _anchorRow = to;
            var (siblingPosition, siblingCount) = TreeSiblingPosition(rows, to);
            Announce("Drag_Position", siblingPosition, siblingCount);
            return true;
        }

        var flatTo = Math.Clamp(from + (e.Key == "ArrowUp" ? -1 : 1), 0, rows.Count - 1);
        if (flatTo == from) return true;

        await OnRowReordered.InvokeAsync(new DataGridRowReorder<TItem>(rows[from], rows[flatTo], from, flatTo));
        _focusRow = flatTo;
        _anchorRow = flatTo;
        Announce("Drag_Position", flatTo + 1, rows.Count);
        return true;
    }

    // Pastes the clipboard's tab-separated text into the cells, starting at the top-left of the current
    // selection. An OnPaste handler applies the values; without one, the default writes each cell
    // through the row's writable property or field named by the column key.
    private async Task PasteCellRangeAsync()
    {
        var text = await Clipboard.ReadAsync();
        if (string.IsNullOrEmpty(text)) return;

        var rows = _pageItems;
        if (!HasClipboardRange || rows.Count == 0) return;
        var visible = _visibleColumns;
        if (visible.Count == 0) return;

        var startRow = _allCellRowCount > 0 ? 0 : Math.Min(_anchorRow, _focusRow);
        var startCol = _allCellRowCount > 0 ? visible.FindIndex(static c => !c.ExcludeFromCellSelection)
            : Math.Min(_anchorCol, _focusCol);
        if (startCol < 0) return;

        var grid = ParseTsv(text);
        var cells = new List<DataGridPasteCell<TItem>>();
        for (var r = 0; r < grid.Count; r++)
        {
            var tr = startRow + r;
            if (tr < 0 || tr >= rows.Count) continue;
            var line = grid[r];
            for (var c = 0; c < line.Length; c++)
            {
                var tc = startCol + c;
                if (tc < 0 || tc >= visible.Count || visible[tc].ExcludeFromCellSelection) continue;
                cells.Add(new DataGridPasteCell<TItem>(rows[tr], visible[tc].Key, line[c]));
            }
        }
        if (cells.Count == 0) return;

        if (OnPaste.HasDelegate)
            await OnPaste.InvokeAsync(new DataGridPaste<TItem>(cells));
        else
            ApplyPasteCells(cells);

        InvalidateData();
        _itemsCount = null;
        StateHasChanged();
    }

    // Applies pasted cells through writable public properties or fields named by their column keys.
    // The lookup is per column for the whole paste; a cell with no writable member (a computed or
    // custom column) is skipped, which is what OnPaste exists to handle.
    private static void ApplyPasteCells(IReadOnlyList<DataGridPasteCell<TItem>> cells)
    {
        Dictionary<string, Action<TItem, string>?>? setters = null;
        foreach (var cell in cells)
        {
            if (cell.Item is null) continue;
            setters ??= new(StringComparer.Ordinal);
            if (!setters.TryGetValue(cell.ColumnKey, out var setter))
            {
                setter = BuildPasteSetter(cell.ColumnKey);
                setters[cell.ColumnKey] = setter;
            }
            setter?.Invoke(cell.Item, cell.Value);
        }
    }

    private static Action<TItem, string>? BuildPasteSetter(string key)
    {
        var type = typeof(TItem);
        var property = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(p => string.Equals(p.Name, key, StringComparison.OrdinalIgnoreCase));
        if (property is { CanWrite: true } && property.GetSetMethod() is not null)
        {
            return (item, value) =>
            {
                if (TryConvertPasteValue(value, property.PropertyType, out var converted))
                    property.SetValue(item, converted);
            };
        }

        var field = type.GetFields(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(f => string.Equals(f.Name, key, StringComparison.OrdinalIgnoreCase));
        if (field is { IsInitOnly: false, IsLiteral: false })
        {
            return (item, value) =>
            {
                if (TryConvertPasteValue(value, field.FieldType, out var converted))
                    field.SetValue(item, converted);
            };
        }

        return null;
    }

    private static bool TryConvertPasteValue(string text, Type targetType, out object? value)
    {
        value = null;
        var underlying = Nullable.GetUnderlyingType(targetType);
        var type = underlying ?? targetType;
        if (underlying is not null && string.IsNullOrWhiteSpace(text)) return true;
        if (type == typeof(string)) { value = text; return true; }

        var trimmed = text.Trim();
        if (type == typeof(bool))
        {
            if (bool.TryParse(trimmed, out var b)) { value = b; return true; }
            switch (trimmed.ToLowerInvariant())
            {
                case "1" or "yes" or "y" or "on": value = true; return true;
                case "0" or "no" or "n" or "off": value = false; return true;
                default: return false;
            }
        }
        if (type.IsEnum)
        {
            if (Enum.TryParse(type, trimmed, true, out var e)) { value = e; return true; }
            return false;
        }
        if (type == typeof(Guid))
        {
            if (Guid.TryParse(trimmed, out var g)) { value = g; return true; }
            return false;
        }
        if (type == typeof(DateOnly))
        {
            if (DateOnly.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                || DateOnly.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.None, out d))
            { value = d; return true; }
            return false;
        }
        if (type == typeof(TimeOnly))
        {
            if (TimeOnly.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
                || TimeOnly.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.None, out t))
            { value = t; return true; }
            return false;
        }
        if (type == typeof(TimeSpan))
        {
            if (TimeSpan.TryParse(trimmed, CultureInfo.InvariantCulture, out var ts)
                || TimeSpan.TryParse(trimmed, CultureInfo.CurrentCulture, out ts))
            { value = ts; return true; }
            return false;
        }
        if (type == typeof(DateTime))
        {
            if (DateTime.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt)
                || DateTime.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.None, out dt))
            { value = dt; return true; }
            return false;
        }
        if (type == typeof(DateTimeOffset))
        {
            if (DateTimeOffset.TryParse(trimmed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dto)
                || DateTimeOffset.TryParse(trimmed, CultureInfo.CurrentCulture, DateTimeStyles.None, out dto))
            { value = dto; return true; }
            return false;
        }

        if (Type.GetTypeCode(type) is not TypeCode.Object)
        {
            if (decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.InvariantCulture, out var number)
                || decimal.TryParse(trimmed, NumberStyles.Any, CultureInfo.CurrentCulture, out number))
            {
                try { value = Convert.ChangeType(number, type, CultureInfo.InvariantCulture); return true; }
                catch (OverflowException) { return false; }
                catch (InvalidCastException) { return false; }
            }
        }
        return false;
    }

    // Splits clipboard text into rows (newline) and columns (tab); tolerates CRLF and a trailing newline.
    private static List<string[]> ParseTsv(string text)
    {
        var result = new List<string[]>();
        foreach (var line in text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            result.Add(line.Split('\t'));
        // Drop a single trailing empty line (from a terminating newline) so it doesn't clear a cell.
        if (result.Count > 1 && result[^1].Length == 1 && result[^1][0].Length == 0)
            result.RemoveAt(result.Count - 1);
        return result;
    }
}
