namespace Flare.Components;

// Typed value access for FlareTypedColumn. Sorting goes straight to Comparer<TValue>.Default;
// filtering dispatches once per filter to a predicate that compares native values, keeping the
// existing text fallback for combinations that need the boxed representation.
internal sealed class TypedColumnValue<TItem, TValue> : IDataGridColumnValue<TItem>
{
    private readonly Func<TItem, TValue> _selector;

    public TypedColumnValue(Func<TItem, TValue> selector) => _selector = selector;

    public int Compare(TItem x, TItem y) => Comparer<TValue>.Default.Compare(_selector(x), _selector(y));

    public object? GetValue(TItem item) => _selector(item);

    public bool ContainsText(TItem item, string text)
    {
        var value = _selector(item);
        string? display;
        if (typeof(TValue) == typeof(string))
            display = (string?)(object?)value;
        else
            display = value?.ToString();
        return (display ?? "").Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    public Func<TItem, bool>? CreateFilterPredicate(DataGridFilter filter, ColumnDataType type)
    {
        if (type == ColumnDataType.Number) return CreateNumberFilter(filter);
        if (type == ColumnDataType.Text && typeof(TValue) == typeof(string))
            return TypedColumnFilters.CreateStringFilter(filter, (Func<TItem, string?>)(Delegate)_selector);
        if (type is ColumnDataType.Date or ColumnDataType.DateTime)
            return CreateDateFilter(filter, type == ColumnDataType.Date);
        if (type == ColumnDataType.Time) return CreateTimeFilter(filter);
        if (type == ColumnDataType.Boolean) return CreateBooleanFilter(filter);
        return null;
    }

    // Func<TItem, TValue> and Func<TItem, T> have the same runtime type when TValue is T, so this
    // cast reinterprets the selector without wrapping or boxing it.
    private Func<TItem, T> Cast<T>() => (Func<TItem, T>)(Delegate)_selector;

    private Func<TItem, T?> CastNullable<T>() where T : struct => (Func<TItem, T?>)(Delegate)_selector;

    private Func<TItem, bool>? CreateNumberFilter(DataGridFilter filter)
    {
        var t = typeof(TValue);
        if (t == typeof(sbyte)) return TypedColumnFilters.CreateNumber(filter, Cast<sbyte>());
        if (t == typeof(sbyte?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<sbyte>());
        if (t == typeof(byte)) return TypedColumnFilters.CreateNumber(filter, Cast<byte>());
        if (t == typeof(byte?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<byte>());
        if (t == typeof(short)) return TypedColumnFilters.CreateNumber(filter, Cast<short>());
        if (t == typeof(short?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<short>());
        if (t == typeof(ushort)) return TypedColumnFilters.CreateNumber(filter, Cast<ushort>());
        if (t == typeof(ushort?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<ushort>());
        if (t == typeof(int)) return TypedColumnFilters.CreateNumber(filter, Cast<int>());
        if (t == typeof(int?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<int>());
        if (t == typeof(uint)) return TypedColumnFilters.CreateNumber(filter, Cast<uint>());
        if (t == typeof(uint?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<uint>());
        if (t == typeof(long)) return TypedColumnFilters.CreateNumber(filter, Cast<long>());
        if (t == typeof(long?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<long>());
        if (t == typeof(ulong)) return TypedColumnFilters.CreateNumber(filter, Cast<ulong>());
        if (t == typeof(ulong?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<ulong>());
        if (t == typeof(float)) return TypedColumnFilters.CreateNumber(filter, Cast<float>());
        if (t == typeof(float?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<float>());
        if (t == typeof(double)) return TypedColumnFilters.CreateNumber(filter, Cast<double>());
        if (t == typeof(double?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<double>());
        if (t == typeof(decimal)) return TypedColumnFilters.CreateNumber(filter, Cast<decimal>());
        if (t == typeof(decimal?)) return TypedColumnFilters.CreateNumber(filter, CastNullable<decimal>());
        return null;
    }

    private Func<TItem, bool>? CreateDateFilter(DataGridFilter filter, bool dateOnly)
    {
        var t = typeof(TValue);
        if (t == typeof(DateTime)) return TypedColumnFilters.CreateDateTimeFilter(filter, Cast<DateTime>(), dateOnly);
        if (t == typeof(DateTime?)) return TypedColumnFilters.CreateDateTimeFilter(filter, CastNullable<DateTime>(), dateOnly);
        if (t == typeof(DateOnly)) return TypedColumnFilters.CreateDateOnlyFilter(filter, Cast<DateOnly>(), dateOnly);
        if (t == typeof(DateOnly?)) return TypedColumnFilters.CreateDateOnlyFilter(filter, CastNullable<DateOnly>(), dateOnly);
        if (t == typeof(DateTimeOffset)) return TypedColumnFilters.CreateDateTimeOffsetFilter(filter, Cast<DateTimeOffset>(), dateOnly);
        if (t == typeof(DateTimeOffset?)) return TypedColumnFilters.CreateDateTimeOffsetFilter(filter, CastNullable<DateTimeOffset>(), dateOnly);
        return null;
    }

    private Func<TItem, bool>? CreateTimeFilter(DataGridFilter filter)
    {
        var t = typeof(TValue);
        if (t == typeof(TimeOnly)) return TypedColumnFilters.CreateTimeOnlyFilter(filter, Cast<TimeOnly>());
        if (t == typeof(TimeOnly?)) return TypedColumnFilters.CreateTimeOnlyFilter(filter, CastNullable<TimeOnly>());
        if (t == typeof(TimeSpan)) return TypedColumnFilters.CreateTimeSpanFilter(filter, Cast<TimeSpan>());
        if (t == typeof(TimeSpan?)) return TypedColumnFilters.CreateTimeSpanFilter(filter, CastNullable<TimeSpan>());
        if (t == typeof(DateTime)) return TypedColumnFilters.CreateDateTimeAsTimeFilter(filter, Cast<DateTime>());
        if (t == typeof(DateTime?)) return TypedColumnFilters.CreateDateTimeAsTimeFilter(filter, CastNullable<DateTime>());
        return null;
    }

    private Func<TItem, bool>? CreateBooleanFilter(DataGridFilter filter)
    {
        var t = typeof(TValue);
        if (t == typeof(bool)) return TypedColumnFilters.CreateBooleanFilter(filter, Cast<bool>());
        if (t == typeof(bool?)) return TypedColumnFilters.CreateBooleanFilter(filter, CastNullable<bool>());
        return null;
    }
}
