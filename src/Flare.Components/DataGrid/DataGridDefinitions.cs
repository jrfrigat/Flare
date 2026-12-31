namespace Flare.Components;

/// <summary>Aggregate function type applied to a column's numeric values.</summary>
public enum AggregateType
{
    /// <summary>Sum.</summary>
    Sum,
    /// <summary>Count.</summary>
    Count,
    /// <summary>Average.</summary>
    Average,
    /// <summary>Min.</summary>
    Min,
    /// <summary>Max.</summary>
    Max,
}

/// <summary>
/// Horizontal text alignment of a column's header and cells. Values are logical (writing-direction
/// aware), so <see cref="End"/> is the right edge in LTR and the left edge in RTL.
/// </summary>
public enum ColumnAlign
{
    /// <summary>Leading edge (left in LTR). The default for text.</summary>
    Start,
    /// <summary>Centered. The default for booleans.</summary>
    Center,
    /// <summary>Trailing edge (right in LTR). The default for numbers.</summary>
    End,
}

/// <summary>
/// Semantic data type of a column. Drives type-aware cell rendering (boolean as a checkbox icon,
/// culture/format-aware dates and numbers) and the default inline filter editor. The default,
/// <see cref="Auto"/>, infers the type from the column's runtime cell values.
/// </summary>
public enum ColumnDataType
{
    /// <summary>Infer the type from the column's runtime value (the default).</summary>
    Auto,
    /// <summary>Plain text; rendered via <c>ToString</c>.</summary>
    Text,
    /// <summary>Numeric; rendered with the current culture and the column <c>Format</c>.</summary>
    Number,
    /// <summary>Boolean; rendered as a read-only checkbox icon.</summary>
    Boolean,
    /// <summary>Date only; rendered with the short-date pattern (or the column <c>Format</c>).</summary>
    Date,
    /// <summary>Date and time; rendered with the general pattern (or the column <c>Format</c>).</summary>
    DateTime,
    /// <summary>Time only; rendered with the short-time pattern (or the column <c>Format</c>).</summary>
    Time,
    /// <summary>Enumeration; rendered by name and filtered with a dropdown.</summary>
    Enum,
}

/// <summary>How a composite column (<c>FlareColumn</c> with a <c>Composite</c>) lays out its fields.</summary>
public enum CompositeMode
{
    /// <summary>Each record spans several real table rows; fields align across the whole table
    /// (DevExpress banded-view style). This is the default.</summary>
    Banded,
    /// <summary>All fields are stacked inside a single cell as a CSS grid (a card per record).</summary>
    Card,
}

/// <summary>
/// Data passed to <c>FlareDataGrid.RowHeaderTemplate</c> for one data row: the row item and its
/// logical position in the grid's current ordered and filtered view.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The row item the leading row header belongs to.</param>
/// <param name="Index">Zero-based logical index of the row in the current ordered and filtered view.
/// It is computed from the data sequence, never from the DOM, so virtualization does not change it and
/// sorting or filtering renumbers the view from zero. Paging continues the numbering across pages
/// (<c>page * pageSize + position in page</c>), while an <c>ItemsProvider</c> supplies the requested
/// absolute start index. With <c>InfiniteScroll</c> only the rows loaded so far are numbered; the
/// index does not assume a remote total the provider has not reported, and loaded rows keep their
/// numbers as more chunks arrive. In grouped mode only data rows receive a row header and are
/// numbered in display order; group header rows are not numbered.</param>
public readonly record struct DataGridRowHeader<TItem>(TItem Item, int Index)
{
    /// <summary>One-based logical ordinal for display: <see cref="Index"/> + 1.</summary>
    public int Ordinal => Index + 1;
}

/// <summary>A named, reusable advanced filter shown by <c>FlareDataGridFilterPresets</c>. Selecting
/// the preset applies its <see cref="Filter"/> tree to the grid.</summary>
/// <param name="Name">Display name shown in the preset list.</param>
/// <param name="Filter">The advanced filter group applied when the preset is chosen.</param>
public sealed record DataGridFilterPreset(string Name, DataGridFilterGroup Filter);

/// <summary>One pasted cell: the target row item, the column it lands in, and the pasted text.</summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The row the value is pasted into.</param>
/// <param name="ColumnKey">The key of the column the value is pasted into.</param>
/// <param name="Value">The pasted text (one tab-separated clipboard cell).</param>
public sealed record DataGridPasteCell<TItem>(TItem Item, string ColumnKey, string Value);

/// <summary>
/// Payload of a clipboard paste (Ctrl+V) into a cell-selected grid. The grid parses the clipboard's
/// tab-separated text and maps it onto the cells starting at the top-left of the current selection;
/// the handler applies each <see cref="DataGridPasteCell{TItem}"/> to its row item.
/// </summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Cells">The cells to write, already mapped to row items and column keys.</param>
public sealed record DataGridPaste<TItem>(IReadOnlyList<DataGridPasteCell<TItem>> Cells);

/// <summary>A single committed or cancelled cell edit from <c>FlareDataGrid</c> in
/// <see cref="DataGridEditMode.Cell"/>.</summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The edited row item.</param>
/// <param name="ColumnKey">Stable key of the edited column.</param>
/// <param name="Value">The edit-buffer text: the entered value when saved, or the original seed when
/// cancelled.</param>
public sealed record DataGridCellEdit<TItem>(TItem Item, string ColumnKey, string Value)
{
    /// <summary>Display title of the edited column.</summary>
    public string ColumnTitle { get; init; } = "";
    /// <summary>Zero-based row index within the current page.</summary>
    public int RowIndex { get; init; }
    /// <summary>Zero-based index of the column among the visible columns.</summary>
    public int ColumnIndex { get; init; }
}

/// <summary>A mouse click on a data cell, raised through the grid's delegated click listener.</summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The clicked row item.</param>
/// <param name="ColumnKey">Stable key of the clicked column.</param>
public sealed record DataGridCellClick<TItem>(TItem Item, string ColumnKey)
{
    /// <summary>Display title of the clicked column.</summary>
    public string ColumnTitle { get; init; } = "";
    /// <summary>Zero-based row index within the current page.</summary>
    public int RowIndex { get; init; }
    /// <summary>Zero-based index of the column among the visible columns.</summary>
    public int ColumnIndex { get; init; }
    /// <summary>Number of consecutive clicks the browser reported (2 or more for a double click).</summary>
    public int ClickCount { get; init; } = 1;
    /// <summary>True when <see cref="ClickCount"/> is at least two.</summary>
    public bool IsDoubleClick => ClickCount >= 2;
    /// <summary>True when Shift was held during the click.</summary>
    public bool ShiftKey { get; init; }
    /// <summary>True when Ctrl was held during the click.</summary>
    public bool CtrlKey { get; init; }
    /// <summary>True when Alt was held during the click.</summary>
    public bool AltKey { get; init; }
    /// <summary>True when Meta was held during the click.</summary>
    public bool MetaKey { get; init; }
}

/// <summary>Where a dragged row lands relative to the row under the pointer.</summary>
public enum DataGridRowDropPosition
{
    /// <summary>Before the target row, as its sibling.</summary>
    Before,
    /// <summary>After the target row, as its sibling.</summary>
    After,
    /// <summary>Inside the target row, as its last child.</summary>
    Inside,
}

/// <summary>Describes a row drag-and-drop reorder raised by <c>FlareDataGrid.OnRowReordered</c>.</summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The dragged row item.</param>
/// <param name="Target">The row item the dragged row was dropped onto.</param>
/// <param name="OldIndex">Index of the dragged row within the current page (0-based).</param>
/// <param name="NewIndex">Index of the drop target within the current page (0-based).</param>
public sealed record DataGridRowReorder<TItem>(TItem Item, TItem Target, int OldIndex, int NewIndex)
{
    /// <summary>The row that becomes the moved row's parent; null for the root level.</summary>
    public TItem? Parent { get; init; }

    /// <summary>Where the row was placed relative to <see cref="Target"/>. A flat grid leaves the default.</summary>
    public DataGridRowDropPosition Position { get; init; } = DataGridRowDropPosition.After;

    /// <summary>Depth at the new position (0 = root). Zero for a flat grid.</summary>
    public int Depth { get; init; }
}

/// <summary>Describes one tree expansion change raised by <c>FlareDataGrid.OnExpandedChanged</c>.</summary>
/// <typeparam name="TItem">Row item type.</typeparam>
/// <param name="Item">The row that was expanded or collapsed.</param>
/// <param name="Expanded">Whether the row is now expanded.</param>
public sealed record DataGridTreeExpandChanged<TItem>(TItem Item, bool Expanded);

/// <summary>Defines an aggregate (footer) calculation for a data grid column.</summary>
public sealed class AggregateDefinition<TItem>
{
    /// <summary>Title of the column this aggregate applies to.</summary>
    public string ColumnTitle { get; init; } = "";
    /// <summary>Aggregate function to apply.</summary>
    public AggregateType Type { get; init; } = AggregateType.Count;
    /// <summary>Selector that extracts a numeric value from each row (required for Sum/Average/Min/Max).</summary>
    public Func<TItem, double>? ValueSelector { get; init; }
    /// <summary>Optional C# format string applied to the result (e.g. "N2", "C").</summary>
    public string? Format { get; init; }
}
