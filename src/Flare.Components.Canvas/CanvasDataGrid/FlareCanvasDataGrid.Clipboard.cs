using System.Buffers;
using System.Text;
using Microsoft.JSInterop;

namespace Flare.Components;

// Clipboard copy of the selected cell range: the same tab-separated text and HTML table pair the DOM
// grid writes, so pasting into spreadsheets works the same way.
public partial class FlareCanvasDataGrid<TItem>
{
    private const int MaxClipboardCells = 1_000_000;
    private const int MaxClipboardCharacters = 4_000_000;
    private const int MaxClipboardHtmlCharacters = 8_000_000;
    private static readonly SearchValues<char> ClipboardHtmlEscapes = SearchValues.Create("&<>\"'\t\r\n");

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
