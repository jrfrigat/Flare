using System.Globalization;

namespace Flare.Components.Gantt;

/// <summary>Formatting of geometry for inline styles and SVG.</summary>
internal static class GanttFormat
{
    /// <summary>A pixel length such as <c>12.5px</c>, culture-independent.</summary>
    public static string Px(double value) => Number(value) + "px";

    /// <summary>A number with at most two decimals, culture-independent.</summary>
    public static string Number(double value) => Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture);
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

    /// <summary>True when the drawn rows no longer cover the visible part <paramref name="from"/>-<paramref name="to"/> of the body.</summary>
    bool Uncovered(double from, double to);

    /// <summary>Applies a gesture the browser tracked: <paramref name="key"/> moved or was resized by whole axis units,
    /// and for a move possibly into <paramref name="rowKey"/>.</summary>
    Task DraggedAsync(string key, GanttEditAction action, int units, string? rowKey);

    /// <summary>Creates the link the user drew in the browser from <paramref name="fromKey"/> to <paramref name="toKey"/>.</summary>
    Task LinkedAsync(string fromKey, string toKey);
}
