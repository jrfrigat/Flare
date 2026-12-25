namespace Flare.Components;

/// <summary>
/// Typed, non-boxing access to one column's value for <see cref="DataGridPipeline{TItem}"/>. Sorting
/// compares the value with its own type's default comparer, and filtering builds a predicate that
/// parses the filter once and compares native values instead of boxing every row or formatting it to
/// text.
/// </summary>
/// <typeparam name="TItem">Row type the column reads its value from.</typeparam>
public interface IDataGridColumnValue<TItem>
{
    /// <summary>Compares the column value of two rows using the value type's default ordering.</summary>
    /// <param name="x">First row.</param>
    /// <param name="y">Second row.</param>
    /// <returns>A negative value when <paramref name="x"/> sorts before <paramref name="y"/>, a positive
    /// value when after, and zero when equal.</returns>
    int Compare(TItem x, TItem y);

    /// <summary>Reads the column value as an object for display, editing and export. A value type is
    /// boxed; sorting and filtering use the typed operations instead.</summary>
    /// <param name="item">Row to read.</param>
    /// <returns>The column value.</returns>
    object? GetValue(TItem item);

    /// <summary>Builds the predicate for one structured filter over this column, or null when the
    /// column's type and filter cannot use a native comparison and the generic text path should run.</summary>
    /// <param name="filter">The filter to apply.</param>
    /// <param name="type">Resolved data type of the column.</param>
    /// <returns>A predicate evaluated once per row, or null to fall back to the built-in text match.</returns>
    Func<TItem, bool>? CreateFilterPredicate(DataGridFilter filter, ColumnDataType type);

    /// <summary>Returns true when the column's text for a row contains <paramref name="text"/> ignoring
    /// case. String columns compare the string directly; other values are formatted with
    /// <c>ToString</c>.</summary>
    /// <param name="item">Row to test.</param>
    /// <param name="text">Text to find; an empty text matches every value.</param>
    /// <returns>True when the row's text contains the search text.</returns>
    bool ContainsText(TItem item, string text);
}

/// <summary>Creates typed column value accessors from typed selectors.</summary>
public static class DataGridColumnValue
{
    /// <summary>Creates a typed value accessor for a column whose selector returns
    /// <typeparamref name="TValue"/>.</summary>
    /// <typeparam name="TItem">Row type the column reads its value from.</typeparam>
    /// <typeparam name="TValue">Type of the column value; sorting uses its default comparer.</typeparam>
    /// <param name="selector">Reads the column value from a row.</param>
    /// <returns>The typed accessor.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is null.</exception>
    public static IDataGridColumnValue<TItem> For<TItem, TValue>(Func<TItem, TValue> selector)
        => new TypedColumnValue<TItem, TValue>(selector ?? throw new ArgumentNullException(nameof(selector)));
}
