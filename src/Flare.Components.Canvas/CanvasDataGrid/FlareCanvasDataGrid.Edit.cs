using System.Buffers;
using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Inline editing (one overlay input rendered by the browser, committed here) and the clipboard copy
// of the selected cell range. The copy reuses the same tab-separated text and HTML table pair the
// DOM grid writes, so pasting into spreadsheets works the same way.
public partial class FlareCanvasDataGrid<TItem>
{
    private const int MaxClipboardCells = 1_000_000;
    private const int MaxClipboardCharacters = 4_000_000;
    private const int MaxClipboardHtmlCharacters = 8_000_000;
    private static readonly SearchValues<char> ClipboardHtmlEscapes = SearchValues.Create("&<>\"'\t\r\n");

    /// <summary>Returns the text the overlay editor should open with, or null when the cell is not
    /// editable or the row or column is out of range.</summary>
    /// <param name="row">Zero-based row index in the displayed set.</param>
    /// <param name="columnIndex">Zero-based column index in display order.</param>
    [JSInvokable]
    public Task<string?> BeginCanvasEdit(int row, int columnIndex)
    {
        var rows = GetRows();
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count || row < 0 || row >= rows.Count)
            return Task.FromResult<string?>(null);
        var column = _gridColumns[columnIndex];
        if (!column.Editable || (column.Value is null && column.ValueAccessor is null))
            return Task.FromResult<string?>(null);
        return Task.FromResult<string?>(FormatEditText(column.GetValue(rows[row])));
    }

    /// <summary>Parses the edited text for the column's value type, writes it through
    /// <see cref="CanvasGridColumn{TItem}.SetValue"/> when one is set and raises
    /// <see cref="OnCellEdited"/>. Returns the new display text, or null when the value was rejected
    /// (not editable, out of range, or unparseable) and the cell keeps its old text.</summary>
    /// <param name="row">Zero-based row index in the displayed set.</param>
    /// <param name="columnIndex">Zero-based column index in display order.</param>
    /// <param name="text">Text typed into the overlay editor.</param>
    [JSInvokable]
    public async Task<string?> CommitCanvasEdit(int row, int columnIndex, string text)
    {
        var rows = GetRows();
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count || row < 0 || row >= rows.Count)
            return null;
        var column = _gridColumns[columnIndex];
        if (!column.Editable || (column.Value is null && column.ValueAccessor is null)) return null;
        var item = rows[row];
        var oldValue = column.GetValue(item);
        if (!TryParseEditedValue(column, oldValue, text ?? string.Empty, out var newValue)) return null;
        column.SetValue?.Invoke(item, newValue);
        await OnCellEdited.InvokeAsync(new CanvasGridCellEdit<TItem>
        {
            Item = item,
            Column = column,
            OldValue = oldValue,
            NewValue = newValue,
        });
        // A setter may normalize the value; show what the row actually holds after the write.
        var shown = column.SetValue is not null ? column.GetValue(item) : newValue;
        return FormatCellText(column, item, shown);
    }

    internal static string FormatEditText(object? value) => value switch
    {
        null => string.Empty,
        string s => s,
        bool b => b ? "true" : "false",
        DateTime date => date.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
        DateTimeOffset date => date.DateTime.ToString("yyyy-MM-ddTHH:mm", CultureInfo.InvariantCulture),
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        TimeOnly time => time.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
        TimeSpan time => time.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    internal static bool TryParseEditedValue(CanvasGridColumn<TItem> column, object? oldValue, string text, out object? result)
    {
        result = null;
        var target = oldValue?.GetType() ?? DefaultClrType(column.Type);
        if (target == typeof(string))
        {
            result = text;
            return true;
        }
        if (text.Length == 0)
        {
            if (oldValue is null || !target.IsValueType || Nullable.GetUnderlyingType(target) is not null)
            {
                result = null;
                return true;
            }
            return false;
        }

        target = Nullable.GetUnderlyingType(target) ?? target;
        try
        {
            if (target == typeof(bool))
            {
                if (!TryParseBool(text, out var flag)) return false;
                result = flag;
                return true;
            }
            if (target == typeof(DateOnly))
            {
                if (!DateOnly.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var date)) return false;
                result = date;
                return true;
            }
            if (target == typeof(DateTime))
            {
                if (!DateTime.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var dateTime)) return false;
                result = dateTime;
                return true;
            }
            if (target == typeof(DateTimeOffset))
            {
                if (!DateTimeOffset.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var offset)) return false;
                result = offset;
                return true;
            }
            if (target == typeof(TimeOnly))
            {
                if (!TimeOnly.TryParse(text, CultureInfo.CurrentCulture, DateTimeStyles.None, out var timeOnly)) return false;
                result = timeOnly;
                return true;
            }
            if (target == typeof(TimeSpan))
            {
                if (!TimeSpan.TryParse(text, CultureInfo.CurrentCulture, out var span)) return false;
                result = span;
                return true;
            }
            if (target == typeof(Guid))
            {
                if (!Guid.TryParse(text, out var guid)) return false;
                result = guid;
                return true;
            }
            if (target.IsEnum)
            {
                if (!Enum.TryParse(target, text, ignoreCase: true, out var enumValue)) return false;
                result = enumValue;
                return true;
            }
            if (typeof(IConvertible).IsAssignableFrom(target))
            {
                if (TryChangeType(text, target, CultureInfo.CurrentCulture, out result)) return true;
                if (TryChangeType(text, target, CultureInfo.InvariantCulture, out result)) return true;
                return false;
            }
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            return false;
        }
        result = text;
        return true;
    }

    // Parses through Convert with one culture, absorbing the conversion failures the caller treats as
    // a rejected edit. A second attempt in the invariant culture makes invariant text (which the
    // editor opens with for numbers and dates) editable under a comma-decimal culture too.
    private static bool TryChangeType(string text, Type target, CultureInfo culture, out object? result)
    {
        try
        {
            result = Convert.ChangeType(text, target, culture);
            return true;
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException or ArgumentException)
        {
            result = null;
            return false;
        }
    }

    private static Type DefaultClrType(ColumnDataType type) => type switch
    {
        ColumnDataType.Number => typeof(decimal),
        ColumnDataType.Boolean => typeof(bool),
        ColumnDataType.Date => typeof(DateOnly),
        ColumnDataType.DateTime => typeof(DateTime),
        ColumnDataType.Time => typeof(TimeSpan),
        _ => typeof(string),
    };

    private static bool TryParseBool(string text, out bool result)
    {
        if (bool.TryParse(text, out result)) return true;
        switch (text.Trim().ToLowerInvariant())
        {
            case "1": case "yes": case "y": case "on": result = true; return true;
            case "0": case "no": case "n": case "off": result = false; return true;
            default: return false;
        }
    }

    /// <summary>Copies the selected cell rectangle (inclusive, row-major in the displayed set) as
    /// tab-separated text and an HTML table. Columns marked <see cref="CanvasGridColumn{TItem}.ExcludeFromCellSelection"/>
    /// are skipped; the copy is refused above the same cell and character limits the DOM grid applies.</summary>
    /// <param name="firstRow">First selected row index.</param>
    /// <param name="firstCol">First selected column index.</param>
    /// <param name="lastRow">Last selected row index.</param>
    /// <param name="lastCol">Last selected column index.</param>
    /// <param name="includeHeaders">Prefix the selected columns' titles as a header row.</param>
    [JSInvokable]
    public async Task OnCanvasCopy(int firstRow, int firstCol, int lastRow, int lastCol, bool includeHeaders)
    {
        var rows = GetRows();
        var columns = _gridColumns;
        if (rows.Count == 0 || columns.Count == 0) return;
        var top = Math.Clamp(Math.Min(firstRow, lastRow), 0, rows.Count - 1);
        var bottom = Math.Clamp(Math.Max(firstRow, lastRow), 0, rows.Count - 1);
        var left = Math.Clamp(Math.Min(firstCol, lastCol), 0, columns.Count - 1);
        var right = Math.Clamp(Math.Max(firstCol, lastCol), 0, columns.Count - 1);

        var columnCount = 0;
        for (var c = left; c <= right; c++)
            if (!columns[c].ExcludeFromCellSelection) columnCount++;
        if (columnCount == 0 || (bottom - top + 1L + (includeHeaders ? 1 : 0)) * columnCount > MaxClipboardCells) return;

        var text = new StringBuilder();
        StringBuilder? html = new StringBuilder().Append("<table>");
        html.Append(includeHeaders ? "<thead>" : "<tbody>");
        for (var r = includeHeaders ? top - 1 : top; r <= bottom; r++)
        {
            var header = r < top;
            html?.Append("<tr>");
            var first = true;
            for (var c = left; c <= right; c++)
            {
                var column = columns[c];
                if (column.ExcludeFromCellSelection) continue;
                var value = header ? column.Title : FormatCellText(column, rows[r], column.GetValue(rows[r]));
                if (value.Length > MaxClipboardCharacters - text.Length - (first ? 0 : 1)) return;
                if (!first) text.Append('\t');
                text.Append(value);
                if (html is not null && !TryAppendClipboardHtmlCell(html, value, header)) html = null;
                first = false;
            }
            html?.Append(header ? "</tr></thead><tbody>" : "</tr>");
            if (r == bottom) break;
            if (text.Length == MaxClipboardCharacters) return;
            text.Append('\n');
        }

        const string end = "</tbody></table>";
        var plain = text.ToString();
        if (html is not null && html.Length <= MaxClipboardHtmlCharacters - end.Length)
            await Clipboard.CopyHtmlAsync(plain, html.Append(end).ToString());
        else
            await Clipboard.CopyAsync(plain);
    }

    private static bool TryAppendClipboardHtmlCell(StringBuilder html, string text, bool header)
    {
        var open = header ? "<th scope=\"col\">" : "<td>";
        var close = header ? "</th>" : "</td>";
        var limit = MaxClipboardHtmlCharacters - close.Length;
        if (text.Length > limit - html.Length - open.Length) return false;

        html.Append(open);
        ReadOnlySpan<char> rest = text;
        while (rest.IndexOfAny(ClipboardHtmlEscapes) is var index && index >= 0)
        {
            var replacement = rest[index] switch
            {
                '&' => "&amp;",
                '<' => "&lt;",
                '>' => "&gt;",
                '"' => "&quot;",
                '\'' => "&#39;",
                '\t' => "&#9;",
                _ => "<br>",
            };
            if (index + replacement.Length > limit - html.Length) return false;
            html.Append(rest[..index]);
            html.Append(replacement);
            var consumed = rest[index] == '\r' && index + 1 < rest.Length && rest[index + 1] == '\n' ? 2 : 1;
            rest = rest[(index + consumed)..];
        }
        if (rest.Length > limit - html.Length) return false;
        html.Append(rest).Append(close);
        return true;
    }
}
