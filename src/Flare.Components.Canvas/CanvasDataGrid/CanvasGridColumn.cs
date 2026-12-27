namespace Flare.Components;

/// <summary>
/// A column of a <see cref="FlareCanvasDataGrid{TItem}"/> as data. The canvas renderer draws text only,
/// so the descriptor carries value access, formatting, layout and interaction flags - not markup
/// templates. Columns without an explicit <see cref="Width"/> size themselves from their title.
/// </summary>
/// <typeparam name="TItem">Row type the column reads its value from.</typeparam>
public sealed class CanvasGridColumn<TItem>
{
    /// <summary>Header text of the column.</summary>
    public string Title { get; init; } = "";

    /// <summary>Second, smaller header line drawn under <see cref="Title"/> (for example the data type
    /// of the column). The header row grows to fit it, and the column's automatic width considers it.</summary>
    public string? Subtitle { get; init; }

    /// <summary>Draws this column's header dimmed (for example a column that cannot be edited in the
    /// current context).</summary>
    public bool HeaderDisabled { get; init; }

    /// <summary>Explicit stable identity used as the sort/filter key; null falls back to <see cref="SortKey"/> then <see cref="Title"/>.</summary>
    public string? Id { get; init; }

    /// <summary>Value accessor used for cell text, sorting, filtering and editing.</summary>
    public Func<TItem, object?>? Value { get; init; }

    /// <summary>Value accessor that also receives the zero-based row index in the filtered and sorted
    /// set (counting across pages, so it stays a row number under paging). Takes precedence over
    /// <see cref="Value"/> and <see cref="ValueAccessor"/> for cell text, copying and export; the
    /// column does not take part in sorting, filtering or quick search because its value depends on
    /// the displayed order.</summary>
    public Func<TItem, int, object?>? IndexedValue { get; init; }

    /// <summary>Typed value accessor used for sorting and filtering. Takes precedence over <see cref="Value"/>
    /// for sort comparison and typed filters; <see cref="Value"/> still supplies the display text.</summary>
    public IDataGridColumnValue<TItem>? ValueAccessor { get; init; }

    /// <summary>Semantic state of one cell given its row, for muted (null) or disabled (not editable)
    /// values; null leaves every cell <see cref="CanvasGridCellState.Normal"/>.</summary>
    public Func<TItem, CanvasGridCellState>? CellState { get; init; }

    /// <summary>Semantic data type of the column. <see cref="ColumnDataType.Auto"/> infers it from the first
    /// non-null value. A resolved <see cref="ColumnDataType.Boolean"/> column draws its cells as
    /// check-box icons (true filled, false outlined) and edits them with a checkbox, like the DOM grid.</summary>
    public ColumnDataType Type { get; init; } = ColumnDataType.Auto;

    /// <summary>Optional .NET format string applied to the cell value (for example <c>"N2"</c> or <c>"yyyy-MM-dd"</c>).</summary>
    public string? Format { get; init; }

    /// <summary>Text rendered when the cell value is null; empty when omitted.</summary>
    public string? NullText { get; init; }

    /// <summary>Horizontal alignment of the header and cells. Null derives it from the resolved data type
    /// (numbers trailing, booleans centered, everything else leading).</summary>
    public ColumnAlign? Align { get; init; }

    /// <summary>Pins the column to the leading edge while the body scrolls horizontally. Frozen columns are
    /// laid out first, in declaration order, ahead of the scrolling columns.</summary>
    public bool Frozen { get; init; }

    /// <summary>Pins the column to the trailing edge while the body scrolls horizontally. Right-frozen
    /// columns form a block after the scrolling columns, in declaration order; ignored while
    /// <see cref="Frozen"/> is set.</summary>
    public bool FrozenRight { get; init; }

    /// <summary>Fixed CSS length. Supports pixels (<c>"180px"</c> or a bare number), <c>rem</c>,
    /// <c>em</c>, <c>ch</c>, percent (<c>"20%"</c>, of the grid width) and viewport units
    /// (<c>vw</c>/<c>vh</c>). Null, zero or an unparseable value sizes the column from its title.</summary>
    public string? Width { get; init; }

    /// <summary>Allows the user to resize this column by dragging the handle at the end of its header.</summary>
    public bool Resizable { get; init; }

    /// <summary>Enables click-to-sort on this column's header.</summary>
    public bool Sortable { get; init; }

    /// <summary>Sort key sent in the sort state; falls back to <see cref="Id"/> then <see cref="Title"/>.</summary>
    public string? SortKey { get; init; }

    /// <summary>Custom row comparison used when this column is sorted; takes precedence over value-based
    /// sorting.</summary>
    public Comparison<TItem>? SortComparison { get; init; }

    /// <summary>Shows a filter editor for this column: a field in the filter row in
    /// <see cref="DataGridFilterMode.Simple"/> or a trigger in the header in
    /// <see cref="DataGridFilterMode.Menu"/>.</summary>
    public bool Filterable { get; init; }

    /// <summary>Filter editor kind. Null derives it from the resolved data type: numbers and dates filter
    /// with equality, text and everything else with a contains match, booleans and enums with a value
    /// list.</summary>
    public ColumnFilterType? FilterType { get; init; }

    /// <summary>Explicit option values for a select filter; null uses the distinct cell values.</summary>
    public IEnumerable<string>? FilterOptions { get; init; }

    /// <summary>Debounce delay in milliseconds for this column's filter input; null uses the grid default
    /// of 300.</summary>
    public int? FilterDebounceMs { get; init; }

    /// <summary>Custom filter predicate for this column: <c>(row, filterText) =&gt; keep</c>; takes
    /// precedence over the built-in match.</summary>
    public Func<TItem, string, bool>? FilterFunc { get; init; }

    /// <summary>Marks the column's cells as editable. In <see cref="DataGridEditMode.Cell"/> double-click,
    /// Enter or F2 opens the single cell editor; in <see cref="DataGridEditMode.Inline"/> and
    /// <see cref="DataGridEditMode.Batch"/> every editable column of the edited row renders its editor.</summary>
    public bool Editable { get; init; }

    /// <summary>Writes an edited value back to the row item. When null the grid still raises the edit
    /// callbacks (<see cref="FlareCanvasDataGrid{TItem}.OnCellSaved"/>,
    /// <see cref="FlareCanvasDataGrid{TItem}.OnRowSaved"/> or
    /// <see cref="FlareCanvasDataGrid{TItem}.OnBatchSave"/>) with the entered text and shows the old value
    /// until the host refreshes <see cref="FlareCanvasDataGrid{TItem}.Items"/>.</summary>
    public Action<TItem, object?>? SetValue { get; init; }

    /// <summary>Leaves the column out of cell-range selection and copying (for example a row number column).</summary>
    public bool ExcludeFromCellSelection { get; init; }

    /// <summary>Single stable identity used for sort and filter state: <see cref="Id"/>, else
    /// <see cref="SortKey"/>, else <see cref="Title"/>.</summary>
    public string Key => Id ?? SortKey ?? Title;

    private Func<TItem, object?>? _effectiveValue;
    private IDataGridColumnValue<TItem>? _effectiveValueSource;

    // True when the column can read a value for display, editing or export.
    internal bool HasValue => Value is not null || ValueAccessor is not null || IndexedValue is not null;

    // Reads the value for display, editing and export; an explicit Value wins over the typed accessor.
    internal object? GetValue(TItem item) => Value is not null ? Value(item) : ValueAccessor?.GetValue(item);

    // Reads the cell value at a displayed row position; an indexed accessor wins over the plain ones.
    internal object? GetValue(TItem item, int rowIndex) =>
        IndexedValue is not null ? IndexedValue(item, rowIndex) : GetValue(item);

    // Boxed selector for the sorting/filtering pipeline, cached because the strategies dictionary reads it.
    internal Func<TItem, object?>? EffectiveValue
    {
        get
        {
            if (Value is not null) return Value;
            var accessor = ValueAccessor;
            if (accessor is null) return null;
            if (!ReferenceEquals(_effectiveValueSource, accessor))
            {
                _effectiveValueSource = accessor;
                _effectiveValue = accessor.GetValue;
            }
            return _effectiveValue;
        }
    }
}

/// <summary>A committed or cancelled cell edit raised by <see cref="FlareCanvasDataGrid{TItem}"/> in
/// <see cref="DataGridEditMode.Cell"/>.</summary>
/// <typeparam name="TItem">Row type of the grid.</typeparam>
/// <param name="Item">The row item whose cell was edited.</param>
/// <param name="ColumnKey">Stable key of the edited column.</param>
/// <param name="Value">The edit-buffer text: the entered value when saved, or the original seed when
/// cancelled.</param>
public sealed record CanvasGridCellEdit<TItem>(TItem Item, string ColumnKey, string Value)
{
    /// <summary>Display title of the edited column.</summary>
    public string ColumnTitle { get; init; } = "";

    /// <summary>Zero-based row index in the displayed set (the current page when paging).</summary>
    public int RowIndex { get; init; }

    /// <summary>Zero-based column index in display order.</summary>
    public int ColumnIndex { get; init; }

    /// <summary>The edited column descriptor.</summary>
    public CanvasGridColumn<TItem>? Column { get; init; }

    /// <summary>The typed value before the edit.</summary>
    public object? OldValue { get; init; }

    /// <summary>The parsed typed value after the edit; null when cancelled or rejected.</summary>
    public object? NewValue { get; init; }
}
