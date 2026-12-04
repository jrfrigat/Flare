using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace Flare.Components;

// Pagination and keyboard navigation (arrow keys, Home/End, Enter). Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{
    // Anchor of the current cell-range selection (the active cell is _focusRow/_focusCol). -1 = none.
    private int _anchorRow = -1;
    private int _anchorCol = -1;
    // True while the mouse button is held to drag-select a cell range.
    private bool _dragSelecting;

    private (EventCallback<MouseEventArgs> Down, EventCallback<MouseEventArgs> Enter) CellMouseHandlers(int row, int column) =>
        (EventCallback.Factory.Create<MouseEventArgs>(this, e => OnCellMouseDown(row, column, e)),
            EventCallback.Factory.Create<MouseEventArgs>(this, () => OnCellMouseEnter(row, column)));

    // Mouse down on a cell: start (or, with Shift, extend) a cell-range selection.
    private void OnCellMouseDown(int row, int col, MouseEventArgs e)
    {
        if (!CellSelection) return;
        _focusRow = row;
        _focusCol = col;
        if (!e.ShiftKey || _anchorRow < 0)
        {
            _anchorRow = row;
            _anchorCol = col;
        }
        _dragSelecting = true;
    }

    // Mouse entering a cell while dragging extends the range to it (anchor stays put).
    private void OnCellMouseEnter(int row, int col)
    {
        if (!_dragSelecting) return;
        _focusRow = row;
        _focusCol = col;
        StateHasChanged();
    }

    private void OnCellMouseUp() => _dragSelecting = false;

    // True when (rowIdx, colIdx) is inside the active cell-range rectangle (CellSelection only).
    private bool InCellRange(int rowIdx, int colIdx)
    {
        if (!CellSelection || _focusRow < 0 || _anchorRow < 0) return false;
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
        var rows = _pageItems.ToList();
        if (rows.Count == 0) return;

        if (_focusRow < 0) { _focusRow = 0; _focusCol = 0; _anchorRow = 0; _anchorCol = 0; return; }

        if (await HandleRowReorderKeyAsync(e, rows)) return;

        // Shift held with cell selection extends the range (anchor stays put); otherwise the anchor
        // collapses onto the moved active cell.
        var extend = CellSelection && e.ShiftKey;
        var isMove = e.Key is "ArrowDown" or "ArrowUp" or "ArrowRight" or "ArrowLeft" or "Home" or "End";

        switch (e.Key)
        {
            case "ArrowDown": _focusRow = Math.Min(_focusRow + 1, rows.Count - 1); break;
            case "ArrowUp": _focusRow = Math.Max(_focusRow - 1, 0); break;
            case "ArrowRight": _focusCol = Math.Min(_focusCol + 1, _totalColumnCount - 1); break;
            case "ArrowLeft": _focusCol = Math.Max(_focusCol - 1, 0); break;
            case "Home": _focusCol = 0; break;
            case "End": _focusCol = _totalColumnCount - 1; break;
            case "c" or "C" when e.CtrlKey && CellSelection:
                await CopyCellRangeAsync();
                return;
            case "v" or "V" when e.CtrlKey && CellSelection:
                await PasteCellRangeAsync();
                return;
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
                    }
                    if (SelectionMode != SelectionMode.None)
                    {
                        _selection.Clear();
                        await SelectedItemsChanged.InvokeAsync(_selection);
                    }
                    StateHasChanged();
                }
                break;
            case "a" when e.CtrlKey:
                // Ctrl+A: select all visible rows
                if (SelectionMode == SelectionMode.Multiple)
                {
                    foreach (var item in rows)
                        _selection.Add(item);
                    await SelectedItemsChanged.InvokeAsync(_selection);
                }
                break;
        }

        // After moving the active cell, collapse the range onto it unless Shift is extending it.
        if (isMove && (!extend || _anchorRow < 0))
        {
            _anchorRow = _focusRow;
            _anchorCol = _focusCol;
        }
    }

    // Keyboard reorder for the rows the grid draws itself. A row's plain Space/Enter and arrows already
    // mean selection and navigation, so the move adds Alt: Alt+ArrowUp/Down moves the focused row one
    // position and raises OnRowReordered, the convention editors use to move a line. Alt+Space is left
    // alone - Windows opens the window menu on it before the page can refuse.
    private async Task<bool> HandleRowReorderKeyAsync(KeyboardEventArgs e, List<TItem> rows)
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

    // Copies the current cell-range selection to the clipboard as tab-separated values (rows separated
    // by newlines), using each column's type/format-aware display text - paste-ready for spreadsheets.
    private async Task CopyCellRangeAsync()
    {
        var rows = _pageItems.ToList();
        if (_focusRow < 0 || rows.Count == 0) return;

        var visible = _gridColumns.Where(c => !_hiddenColumns.Contains(c.Key)).ToList();
        if (visible.Count == 0) return;

        var (r0, r1) = (Math.Min(_anchorRow, _focusRow), Math.Max(_anchorRow, _focusRow));
        var (c0, c1) = (Math.Min(_anchorCol, _focusCol), Math.Max(_anchorCol, _focusCol));
        r1 = Math.Min(r1, rows.Count - 1);
        c1 = Math.Min(c1, visible.Count - 1);

        var sb = new StringBuilder();
        for (var r = r0; r <= r1; r++)
        {
            for (var c = c0; c <= c1; c++)
            {
                if (c > c0) sb.Append('\t');
                sb.Append(CellDisplayText(visible[c], rows[r]));
            }
            if (r < r1) sb.Append('\n');
        }

        await Clipboard.CopyAsync(sb.ToString());
    }

    // Pastes the clipboard's tab-separated text into the cells, starting at the top-left of the current
    // selection. An OnPaste handler applies the values; without one, the default writes each cell
    // through the row's writable property or field named by the column key.
    private async Task PasteCellRangeAsync()
    {
        var text = await Clipboard.ReadAsync();
        if (string.IsNullOrEmpty(text)) return;

        var rows = _pageItems.ToList();
        if (_focusRow < 0 || rows.Count == 0) return;
        var visible = _gridColumns.Where(c => !_hiddenColumns.Contains(c.Key)).ToList();
        if (visible.Count == 0) return;

        var startRow = Math.Min(_anchorRow, _focusRow);
        var startCol = Math.Min(_anchorCol, _focusCol);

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
                if (tc < 0 || tc >= visible.Count) continue;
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
