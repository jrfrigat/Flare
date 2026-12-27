using System.Globalization;
using System.Reflection;
using Microsoft.JSInterop;

namespace Flare.Components;

// Clipboard paste (Ctrl+V) into cell selection: the clipboard's tab-separated text is mapped onto
// the cells starting at the top-left of the selection. An OnPaste handler applies the values; without
// one the grid writes each cell through the column's SetValue or a writable member named by its key,
// the same default the DOM grid applies.
public partial class FlareCanvasDataGrid<TItem>
{
    /// <summary>Pastes the clipboard's tab-separated text into the displayed rows and columns starting
    /// at the given cell. Raises <see cref="OnPaste"/> when handled; otherwise writes through each
    /// column's <see cref="CanvasGridColumn{TItem}.SetValue"/> or a writable public property or field
    /// named by the column key. Columns marked
    /// <see cref="CanvasGridColumn{TItem}.ExcludeFromCellSelection"/> are skipped.</summary>
    /// <param name="firstRow">Displayed row index of the target cell (top-left of the selection).</param>
    /// <param name="firstCol">Displayed column index of the target cell (top-left of the selection).</param>
    [JSInvokable]
    public async Task OnCanvasPaste(int firstRow, int firstCol)
    {
        if (!CellSelection) return;
        var text = await Clipboard.ReadAsync();
        if (string.IsNullOrEmpty(text)) return;
        var rows = GetDisplayedRows();
        if (rows.Count == 0 || _gridColumns.Count == 0) return;

        var grid = ParseTsv(text);
        var cells = new List<DataGridPasteCell<TItem>>();
        for (var r = 0; r < grid.Count; r++)
        {
            var tr = firstRow + r;
            if (tr < 0 || tr >= rows.Count) continue;
            var line = grid[r];
            for (var c = 0; c < line.Length; c++)
            {
                var tc = firstCol + c;
                if (tc < 0 || tc >= _gridColumns.Count) continue;
                var column = _gridColumns[tc];
                if (column.ExcludeFromCellSelection) continue;
                cells.Add(new DataGridPasteCell<TItem>(rows[tr], column.Key, line[c]));
            }
        }
        if (cells.Count == 0) return;

        if (OnPaste.HasDelegate)
            await OnPaste.InvokeAsync(new DataGridPaste<TItem>(cells));
        else
            ApplyPasteCells(cells);

        InvalidateRows(resetScroll: false);
        StateHasChanged();
    }

    // Default paste writer: a column that declares SetValue parses the text by the column's value type
    // and writes through it; any other column falls back to a writable public property or field named
    // by the column key, read once per column for the whole paste.
    private void ApplyPasteCells(IReadOnlyList<DataGridPasteCell<TItem>> cells)
    {
        Dictionary<string, CanvasGridColumn<TItem>?>? columns = null;
        Dictionary<string, Action<TItem, string>?>? setters = null;
        foreach (var cell in cells)
        {
            if (cell.Item is null) continue;
            columns ??= new(StringComparer.Ordinal);
            if (!columns.TryGetValue(cell.ColumnKey, out var column))
            {
                column = FindColumn(cell.ColumnKey);
                columns[cell.ColumnKey] = column;
            }
            if (column is not null && column.SetValue is not null)
            {
                var oldValue = column.GetValue(cell.Item);
                if (TryParseEditedValue(column, oldValue, cell.Value, out var parsed))
                    column.SetValue(cell.Item, parsed);
                continue;
            }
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
        // Drop a single trailing empty line (from a terminating newline) so it does not clear a cell.
        if (result.Count > 1 && result[^1].Length == 1 && result[^1][0].Length == 0)
            result.RemoveAt(result.Count - 1);
        return result;
    }
}
