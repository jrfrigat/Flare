using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// A column as data: everything <c>FlareDataGrid</c> needs to render, sort, filter and edit one column,
/// with no component attached. Declarative <c>&lt;FlareColumn&gt;</c> markup is projected into this shape,
/// and a list of these can be handed to the grid directly through
/// <c>FlareDataGrid.ColumnDefinitions</c> - which is how columns are generated from metadata, kept in a
/// field, shared between grids or reordered in C# rather than in markup.
/// </summary>
/// <typeparam name="TItem">Row type the column reads its value from.</typeparam>
public sealed class DataGridColumn<TItem>
{
    /// <summary>Header text shown in the column heading, and the column's name everywhere else it is
    /// referred to by name - the export, the filter menu, the column picker, the aggregate rows and the
    /// edit dictionaries. Setting <see cref="TitleContent"/> changes only what the header cell paints;
    /// this string is still required and still carries the identity.</summary>
    public string Title { get; init; } = "";

    /// <summary>Markup painted in the header cell instead of <see cref="Title"/> - a unit, an icon, a
    /// help affordance. Display only: it does not travel to the export, the filter menu or anywhere else
    /// the column is named, because those are text.</summary>
    public RenderFragment? TitleContent { get; init; }
    /// <summary>Explicit stable identity override (see <c>FlareColumn.Id</c>); null falls back to SortKey/Title.</summary>
    public string? Id { get; init; }
    /// <summary>Value accessor used for cell text, sorting and filtering. Null when the column carries
    /// a typed <see cref="ValueAccessor"/> instead.</summary>
    public Func<TItem, object?>? Value { get; init; }

    /// <summary>Typed value accessor used for sorting and filtering, usually created with
    /// <see cref="DataGridColumnValue.For{TItem, TValue}"/>. When both this and <see cref="Value"/> are
    /// set, <see cref="Value"/> supplies display text and this accessor supplies the native comparison;
    /// when <see cref="Value"/> is null, cell text, editing and exports read the value through this
    /// accessor.</summary>
    public IDataGridColumnValue<TItem>? ValueAccessor { get; init; }

    private Func<TItem, object?>? _effectiveValue;
    private IDataGridColumnValue<TItem>? _effectiveValueSource;

    // True when the column can read a value for display, editing or export.
    internal bool HasValue => Value is not null || ValueAccessor is not null;

    // Reads the display value; an explicit Value wins over the typed accessor.
    internal object? GetValue(TItem item) => Value is not null ? Value(item) : ValueAccessor?.GetValue(item);

    // Boxed selector for the generic pipeline and helpers; cached because cells read it per row.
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
    /// <summary>Semantic data type used for type-aware cell rendering and the default filter editor.
    /// <see cref="ColumnDataType.Auto"/> (default) infers it from the runtime cell value.</summary>
    public ColumnDataType Type { get; init; } = ColumnDataType.Auto;
    /// <summary>Optional .NET format string applied to the cell value (e.g. "N2", "C", "yyyy-MM-dd").</summary>
    public string? Format { get; init; }
    /// <summary>Text rendered when the cell value is null (default: empty string).</summary>
    public string? NullText { get; init; }
    /// <summary>Leaves this column out of cell-range selection and copying, for example a row number.</summary>
    public bool ExcludeFromCellSelection { get; init; }
    /// <summary>Horizontal alignment of the header and cells. Null = derive from <see cref="Type"/>
    /// (numbers right, booleans centered, otherwise leading).</summary>
    public ColumnAlign? Align { get; init; }
    /// <summary>Custom cell renderer; overrides <see cref="Value"/> text when set.</summary>
    public RenderFragment<TItem>? CellTemplate { get; init; }
    /// <summary>Custom editor renderer used while the row (Inline/Batch) or the cell (Cell) is being edited.</summary>
    public RenderFragment<TItem>? EditTemplate { get; init; }
    /// <summary>Enables click-to-sort on this column.</summary>
    public bool Sortable { get; init; }
    /// <summary>Sort key sent to a server-side provider (falls back to <see cref="Title"/>).</summary>
    public string? SortKey { get; init; }
    /// <summary>Shows an inline filter editor for this column in the filter row.</summary>
    public bool Filterable { get; init; }
    /// <summary>Inline filter editor type (text/select/number/date). Null = derive from <see cref="Type"/>.</summary>
    public ColumnFilterType? FilterType { get; init; }
    /// <summary>Explicit option values for a select filter (null = distinct cell values).</summary>
    public IEnumerable<string>? FilterOptions { get; init; }
    /// <summary>Sticks the column to the left edge while scrolling horizontally.</summary>
    public bool Frozen { get; init; }
    /// <summary>Sticks the column to the right edge while scrolling horizontally.</summary>
    public bool FrozenRight { get; init; }
    /// <summary>Fixed CSS width.</summary>
    public string? Width { get; init; }
    /// <summary>Allows the user to drag-resize this column.</summary>
    public bool Resizable { get; init; }
    /// <summary>Marks the column's cells as inline-editable.</summary>
    public bool Editable { get; init; }
    /// <summary>Debounce delay for this column's filter input (null = use grid default).</summary>
    public int? FilterDebounceMs { get; init; }
    /// <summary>Returns extra CSS class(es) for this column's cell, given the row item.</summary>
    public Func<TItem, string>? ClassFunc { get; init; }
    /// <summary>Returns an inline style string for this column's cell, given the row item.</summary>
    public Func<TItem, string>? StyleFunc { get; init; }
    /// <summary>Custom row comparison used when this column is sorted (overrides value-based sorting).</summary>
    public Comparison<TItem>? SortComparison { get; init; }
    /// <summary>Custom filter predicate for this column: (row, filter text) =&gt; keep (overrides the built-in match).</summary>
    public Func<TItem, string, bool>? FilterFunc { get; init; }
    /// <summary>Composite layout rows for a layout-host column (null for a normal data column).</summary>
    public IReadOnlyList<FlareColumnRow>? CompositeRows { get; init; }

    /// <summary>How a composite column lays out (banded multi-row vs single-cell card).</summary>
    public CompositeMode CompositeMode { get; init; } = CompositeMode.Banded;

    /// <summary>True when this column is a composite layout host (stacked fields).</summary>
    public bool IsComposite => CompositeRows is { Count: > 0 };

    /// <summary>True when this composite host renders as a single-cell card.</summary>
    public bool IsCard => IsComposite && CompositeMode == CompositeMode.Card;

    /// <summary>Single stable column identity used everywhere: sort stack, filter/visibility/order state,
    /// persistence and the server sort/filter contract. Precedence: explicit Id, then SortKey, then Title.</summary>
    public string Key => Id ?? SortKey ?? Title;
}
