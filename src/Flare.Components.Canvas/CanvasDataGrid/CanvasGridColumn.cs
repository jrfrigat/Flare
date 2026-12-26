namespace Flare.Components;

/// <summary>
/// A column of a <see cref="FlareCanvasDataGrid{TItem}"/> as data. The canvas renderer draws text only,
/// so the descriptor carries value access, formatting, layout and interaction flags - not markup
/// templates. Columns without an explicit <see cref="Width"/> size themselves from their title.
/// </summary>
/// <typeparam name="TItem">Row type the column reads its value from.</typeparam>
public sealed class CanvasGridColumn<TItem>
{
    /// <summary>Explicit stable identity used as the sort/filter key; null falls back to <see cref="SortKey"/> then <see cref="Title"/>.</summary>
    public string? Id { get; init; }

    /// <summary>Header text of the column.</summary>
    public string Title { get; init; } = "";

    /// <summary>Value accessor used for cell text, sorting, filtering and editing.</summary>
    public Func<TItem, object?>? Value { get; init; }

    /// <summary>Typed value accessor used for sorting and filtering. Takes precedence over <see cref="Value"/>
    /// for sort comparison and typed filters; <see cref="Value"/> still supplies the display text.</summary>
    public IDataGridColumnValue<TItem>? ValueAccessor { get; init; }

    /// <summary>Semantic data type of the column. <see cref="ColumnDataType.Auto"/> infers it from the first
    /// non-null value.</summary>
    public ColumnDataType Type { get; init; } = ColumnDataType.Auto;

    /// <summary>Optional .NET format string applied to the cell value (for example <c>"N2"</c> or <c>"yyyy-MM-dd"</c>).</summary>
    public string? Format { get; init; }

    /// <summary>Text rendered when the cell value is null; empty when omitted.</summary>
    public string? NullText { get; init; }

    /// <summary>Horizontal alignment of the header and cells. Null derives it from the resolved data type
    /// (numbers trailing, booleans centered, everything else leading).</summary>
    public ColumnAlign? Align { get; init; }

    /// <summary>Fixed width in pixels. Null sizes the column from its title and the theme paddings.</summary>
    public double? Width { get; init; }

    /// <summary>Pins the column to the leading edge while the body scrolls horizontally. Frozen columns are
    /// laid out first, in declaration order, ahead of the scrolling columns.</summary>
    public bool Frozen { get; init; }

    /// <summary>Allows the user to resize this column by dragging the handle at the end of its header.</summary>
    public bool Resizable { get; init; }

    /// <summary>Enables click-to-sort on this column's header.</summary>
    public bool Sortable { get; init; }

    /// <summary>Sort key sent in the sort state; falls back to <see cref="Id"/> then <see cref="Title"/>.</summary>
    public string? SortKey { get; init; }

    /// <summary>Shows an inline filter field for this column under the header.</summary>
    public bool Filterable { get; init; }

    /// <summary>Filter field kind. Null derives it from the resolved data type: numbers and dates filter
    /// with equality, text and everything else with a contains match.</summary>
    public ColumnFilterType? FilterType { get; init; }

    /// <summary>Marks the column's cells as editable. Double-click, Enter or F2 opens the single overlay editor.</summary>
    public bool Editable { get; init; }

    /// <summary>Writes an edited value back to the row item. When null the grid still raises
    /// <see cref="FlareCanvasDataGrid{TItem}.OnCellEdited"/> and shows the new value until the host refreshes Items.</summary>
    public Action<TItem, object?>? SetValue { get; init; }

    /// <summary>Leaves the column out of cell-range selection and copying (for example a row number column).</summary>
    public bool ExcludeFromCellSelection { get; init; }

    /// <summary>Single stable identity used for sort, filter and persistence: <see cref="Id"/>, else
    /// <see cref="SortKey"/>, else <see cref="Title"/>.</summary>
    public string Key => Id ?? SortKey ?? Title;

    private Func<TItem, object?>? _effectiveValue;
    private IDataGridColumnValue<TItem>? _effectiveValueSource;

    // Reads the value for display, editing and export; an explicit Value wins over the typed accessor.
    internal object? GetValue(TItem item) => Value is not null ? Value(item) : ValueAccessor?.GetValue(item);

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

/// <summary>The cell edit raised by <see cref="FlareCanvasDataGrid{TItem}.OnCellEdited"/> after a commit.</summary>
/// <typeparam name="TItem">Row type of the grid.</typeparam>
public sealed class CanvasGridCellEdit<TItem>
{
    /// <summary>The row item whose cell was edited.</summary>
    public required TItem Item { get; init; }

    /// <summary>The column whose cell was edited.</summary>
    public required CanvasGridColumn<TItem> Column { get; init; }

    /// <summary>The value before the edit.</summary>
    public object? OldValue { get; init; }

    /// <summary>The parsed value after the edit.</summary>
    public object? NewValue { get; init; }
}
