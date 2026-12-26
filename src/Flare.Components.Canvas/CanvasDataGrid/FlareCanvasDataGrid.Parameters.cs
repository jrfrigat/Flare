using Flare.Abstractions.Tokens;
using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// Public parameter surface of FlareCanvasDataGrid. Kept in its own file, like FlareDataGrid.
public partial class FlareCanvasDataGrid<TItem>
{
    /// <summary>In-memory row source. The grid treats another collection reference or a changed count as
    /// new data, sorts and filters it in memory, and re-reads it on the next render.</summary>
    [Parameter] public IEnumerable<TItem>? Items { get; set; }

    /// <summary>The visible columns as data. Frozen columns are laid out first, in declaration order,
    /// ahead of the scrolling columns.</summary>
    [Parameter] public IReadOnlyList<CanvasGridColumn<TItem>>? Columns { get; set; }

    /// <summary>
    /// Height of the component's viewport as a CSS length. The canvas has no intrinsic height, so a
    /// written length, including a percentage, sizes the grid directly. Unset spends the height the
    /// parent gives it (a definite-height ancestor is needed); <c>"auto"</c> and <c>"none"</c> opt out
    /// of filling and still need an ancestor height or an explicit Style height.
    /// </summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>Compact row height and cell padding, using the theme's dense table tokens.</summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>Alternating row background ("zebra" striping).</summary>
    [Parameter] public bool Striped { get; set; }

    /// <summary>Highlights the row under the pointer on hover.</summary>
    [Parameter] public bool Hoverable { get; set; }

    /// <summary>Draws vertical dividers between columns.</summary>
    [Parameter] public bool Bordered { get; set; }

    /// <summary>Size step that selects the table density and typography, like the DOM grid's
    /// <c>Size</c>. Null keeps the enclosing <see cref="FlareSizeScope"/> or the default step.</summary>
    [Parameter] public FlareSize? Size { get; set; }

    /// <summary>Number of rows fetched above and below the visible window. Larger values hide the
    /// data round trip further outside the viewport at the cost of a bigger window payload.</summary>
    [Parameter] public int RowOverscan { get; set; } = 16;

    /// <summary>Accessible name of the grid element.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Enables mouse and keyboard cell-range selection and Ctrl+C copying as tab-separated text
    /// and an HTML table. Defaults to <c>true</c>.</summary>
    [Parameter] public bool CellSelection { get; set; } = true;

    /// <summary>Content shown over the grid while it has no rows.</summary>
    [Parameter] public RenderFragment? EmptyStateContent { get; set; }

    /// <summary>Raised after a header click changes the sort stack, with all active sorts in apply order.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridSort>> OnSortChanged { get; set; }

    /// <summary>Raised after a filter field changes, with all active filters in column order.</summary>
    [Parameter] public EventCallback<IReadOnlyList<DataGridFilter>> OnFilterChanged { get; set; }

    /// <summary>Raised after an inline edit is committed and parsed, with the row item, the column, the
    /// old value and the parsed new value. When <see cref="CanvasGridColumn{TItem}.SetValue"/> is set the
    /// grid has already written the value to the item.</summary>
    [Parameter] public EventCallback<CanvasGridCellEdit<TItem>> OnCellEdited { get; set; }

    /// <summary>Raised when a body cell is clicked, with the row item of that row.</summary>
    [Parameter] public EventCallback<TItem> RowClick { get; set; }
}
