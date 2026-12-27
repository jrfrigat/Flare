namespace Flare.Components;

/// <summary>
/// Selects the engine that renders the rows of a virtualized <c>FlareDataGrid</c>.
/// </summary>
public enum DataGridVirtualizationMode
{
    /// <summary>
    /// Lets the grid choose: the measured scroll-driven window on the simple client-side path, and
    /// the fixed-item virtualizer (Blazor's <c>Virtualize</c>) on every other virtual branch.
    /// </summary>
    Auto,
    /// <summary>
    /// Forces the scroll-driven window that measures rendered row heights and follows the scroll
    /// position every frame. Applies to the simple client-side path only - an in-memory source
    /// virtualized without grouping, banded records, row details, infinite scroll or an
    /// <c>ItemsProvider</c>; those branches always use the fixed-item virtualizer.
    /// </summary>
    ScrollWindow,
    /// <summary>
    /// Forces the fixed-item virtualizer (Blazor's <c>Virtualize</c>) on the simple client-side
    /// path as well, placing rows by <c>VirtualItemSize</c> instead of measuring them. An escape
    /// hatch for content or a host the measured window misbehaves with: rows of varying height can
    /// resize the scroll extent as they enter and leave the window, and the cell editor's Enter/Tab
    /// move stays inside the row being edited.
    /// </summary>
    Virtualize,
}
