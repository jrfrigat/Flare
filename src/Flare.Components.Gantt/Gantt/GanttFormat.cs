using System.Globalization;

namespace Flare.Components.Gantt;

/// <summary>Formatting of geometry for inline styles and SVG.</summary>
internal static class GanttFormat
{
    /// <summary>A pixel length such as <c>12.5px</c>, culture-independent.</summary>
    public static string Px(double value) => Number(value) + "px";

    /// <summary>A number with at most two decimals, culture-independent.</summary>
    public static string Number(double value) => Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>A flex share with at most four decimals, culture-independent: two decimals of a share can sum
    /// below one and leave the pane container partly empty.</summary>
    public static string Fraction(double value) => Math.Round(value, 4).ToString("0.####", CultureInfo.InvariantCulture);

    /// <summary>Filters a CSS length for the height style: keeps length and <c>calc</c>/<c>min</c>/<c>max</c>
    /// expressions and returns null when the text carries anything outside that grammar.</summary>
    public static string? SafeLength(string? length)
    {
        if (string.IsNullOrWhiteSpace(length)) return null;
        var text = length.Trim();
        foreach (var ch in text)
        {
            if (char.IsLetterOrDigit(ch) || char.IsWhiteSpace(ch) || ch is '.' or '%' or '(' or ')' or '-' or '+' or '*' or '/' or ',')
                continue;
            return null;
        }
        return text;
    }

    /// <summary>A pixel length from a component parameter such as <c>120px</c>; null when the text is not a
    /// non-negative finite length.</summary>
    public static double? ParsePx(string? length)
    {
        if (string.IsNullOrWhiteSpace(length)) return null;
        var text = length.Trim();
        if (text.EndsWith("px", StringComparison.OrdinalIgnoreCase)) text = text[..^2].TrimEnd();
        return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) && double.IsFinite(value) && value >= 0
            ? value
            : null;
    }
}

/// <summary>What <see cref="FlareGantt"/> needs from a panel.</summary>
internal interface IGanttPanel
{
    /// <summary>Re-renders the panel and rebuilds the row layout, for a change of axis geometry or data.</summary>
    void Refresh();

    /// <summary>Re-renders the panel for a visual state change such as the selection, keeping the row layout.</summary>
    void RefreshView();

    /// <summary>Updates the drawn window using the current row layout.</summary>
    void RefreshViewport();

    /// <summary>The panel's id, which its body carries as <c>data-panel</c> for the browser to report what is visible.</summary>
    string Id { get; }

    /// <summary>Key of the panel in the chart's panel sizes: <c>PanelKey</c>, or the internal id when none was given.</summary>
    string SizeKey { get; }

    /// <summary>Minimum height of the panel in pixels in the resizable pane layout.</summary>
    double MinHeightPx { get; }

    /// <summary>Maximum height of the panel in pixels in the resizable pane layout; null when unbounded.</summary>
    double? MaxHeightPx { get; }

    /// <summary>True when the drawn rows no longer cover the visible part <paramref name="from"/>-<paramref name="to"/> of the body.</summary>
    bool Uncovered(double from, double to);

    /// <summary>Applies a gesture the browser tracked: <paramref name="key"/> moved or was resized by whole axis units,
    /// and for a move possibly into <paramref name="rowKey"/>.</summary>
    Task DraggedAsync(string key, GanttEditAction action, int units, string? rowKey);

    /// <summary>Creates the link the user drew in the browser from <paramref name="fromKey"/> to <paramref name="toKey"/>.</summary>
    Task LinkedAsync(string fromKey, string toKey);
}
