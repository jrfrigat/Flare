using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// Column filtering: the simple filter row (text, number, date, select), the header menu filters and
// the distinct-value cache. Text filters live in _filters, typed and menu filters in _typedFilters,
// the same split the DOM grid uses, so OnFilterChanged reports them in the same order.
public partial class FlareCanvasDataGrid<TItem>
{
    private readonly Dictionary<string, string> _filters = new(StringComparer.Ordinal);
    private readonly Dictionary<string, DataGridFilter> _typedFilters = new(StringComparer.Ordinal);
    private readonly Dictionary<string, IReadOnlyList<string>> _distinctValuesCache = new(StringComparer.Ordinal);
    private DataGridFilterGroup? _advancedTree;

    private string FilterMenuSizeStorageKey => (PersistStateKey ?? "flare-canvas-datagrid") + ":filter-menu"; // cssaudit:allow-literal - a storage slot, not a class

    private List<DataGridFilter> BuildFilters()
    {
        var filters = new List<DataGridFilter>(_filters.Count + _typedFilters.Count);
        foreach (var (key, value) in _filters)
        {
            if (value.Length > 0 && FindColumn(key) is not { IndexedValue: not null })
                filters.Add(new DataGridFilter(key, FilterOperator.Contains, value));
        }
        foreach (var filter in _typedFilters.Values)
        {
            if (FindColumn(filter.Key) is not { IndexedValue: not null }) filters.Add(filter);
        }
        return filters;
    }

    private CanvasGridColumn<TItem>? FindColumn(string key)
    {
        for (var i = 0; i < _allColumns.Count; i++)
        {
            var column = _allColumns[i];
            if (string.Equals(column.Key, key, StringComparison.Ordinal) || string.Equals(column.Title, key, StringComparison.Ordinal))
                return column;
        }
        return null;
    }

    private ColumnFilterType FilterKind(CanvasGridColumn<TItem> column)
        => column.FilterType ?? DataGridValueFormatter.ToFilterType(ResolveType(column));

    private int FilterDebounceFor(CanvasGridColumn<TItem> column) => column.FilterDebounceMs ?? 300;

    private string? TextFilterValue(string key)
        => _filters.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    private string? TypedFilterValue(string key)
        => _typedFilters.TryGetValue(key, out var filter) ? filter.Value : null;

    private IReadOnlyList<string> SelectedFilterValues(string key)
        => _typedFilters.TryGetValue(key, out var filter) && filter.Values is not null ? [.. filter.Values] : [];

    private IEnumerable<string> FilterOptions(CanvasGridColumn<TItem> column)
        => column.FilterOptions ?? DistinctValues(column.Key);

    // Distinct non-empty string values for a column, used by select filters and the menu filter. Cached
    // per column and dropped when the items or columns change.
    internal IReadOnlyList<string> DistinctValues(string key)
    {
        if (_distinctValuesCache.TryGetValue(key, out var cached)) return cached;
        var column = FindColumn(key);
        var selector = column?.EffectiveValue;
        if (selector is null || Items is null) return _distinctValuesCache[key] = [];
        var values = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in Items)
        {
            string value;
            try { value = selector(item)?.ToString() ?? ""; }
            catch { continue; }
            if (value.Length > 0 && seen.Add(value)) values.Add(value);
        }
        values.Sort(StringComparer.Create(FormattingCulture, true));
        return _distinctValuesCache[key] = values;
    }

    private DataGridFilter? FilterForMenu(string key)
        => _typedFilters.TryGetValue(key, out var filter) ? filter : null;

    private async Task RaiseFiltersChangedAsync(bool resetScroll, DataGridChange change = DataGridChange.Filter)
    {
        CancelCellEditSilently();
        _page = 0;
        InvalidateRows(resetScroll);
        StateHasChanged();
        await OnFilterChanged.InvokeAsync(BuildFilters());
        await SaveStateAsync();
        NotifyContext(change | DataGridChange.Page);
    }

    private Task OnFilterInput(string columnKey, string? value)
    {
        if (string.IsNullOrEmpty(value)) _filters.Remove(columnKey);
        else _filters[columnKey] = value;
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    private Task OnTypedFilterChanged(string columnKey, FilterOperator op, string? value)
    {
        if (string.IsNullOrEmpty(value)) _typedFilters.Remove(columnKey);
        else _typedFilters[columnKey] = new DataGridFilter(columnKey, op, value);
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    private Task OnSelectFilterChanged(string columnKey, IReadOnlyCollection<string> values)
    {
        if (values.Count == 0) _typedFilters.Remove(columnKey);
        else _typedFilters[columnKey] = new DataGridFilter(columnKey, FilterOperator.In, Values: [.. values]);
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    private Task ApplyFilterMenu(string columnKey, DataGridFilter? filter)
    {
        if (filter is null) _typedFilters.Remove(columnKey);
        else _typedFilters[columnKey] = filter;
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    // Text filter by column index; kept for tests and callers that work in display-order indices.
    internal Task OnFilterInputAsync(int columnIndex, string? value)
    {
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count) return Task.CompletedTask;
        return OnFilterInput(_gridColumns[columnIndex].Key, value);
    }

    /// <summary>Applies a text filter (a contains match) to the column with <paramref name="columnKey"/>;
    /// an empty or null <paramref name="value"/> clears that column's text filter, like the DOM grid's
    /// <c>FilterByAsync</c>.</summary>
    /// <param name="columnKey">Key of the column (its <see cref="CanvasGridColumn{TItem}.Key"/>).</param>
    /// <param name="value">Text to match, or null/empty to clear.</param>
    public Task FilterByAsync(string columnKey, string? value)
    {
        if (string.IsNullOrEmpty(value)) _filters.Remove(columnKey);
        else _filters[columnKey] = value;
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    /// <summary>Sets or clears a column's structured filter, like the DOM grid's
    /// <c>SetTypedFilterAsync</c>.</summary>
    /// <param name="columnKey">Key of the column to filter.</param>
    /// <param name="filter">The filter to apply; null clears the column's structured filter.</param>
    public Task SetTypedFilterAsync(string columnKey, DataGridFilter? filter)
    {
        if (filter is null)
        {
            if (!_typedFilters.Remove(columnKey)) return Task.CompletedTask;
        }
        else
        {
            _typedFilters[columnKey] = filter;
        }
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    /// <summary>Applies an advanced filter tree, like the DOM grid's <c>ApplyAdvancedFilter</c>; a
    /// bound <c>DataGridFilterBuilder</c> or <c>FlareDataGridFilterPresets</c> calls it through the
    /// context.</summary>
    /// <param name="filterTree">The nested filter tree to apply.</param>
    public Task ApplyAdvancedFilter(DataGridFilterGroup filterTree)
    {
        ArgumentNullException.ThrowIfNull(filterTree);
        _advancedTree = filterTree;
        return RaiseFiltersChangedAsync(resetScroll: true);
    }

    /// <summary>Clears only the advanced filter tree, like the DOM grid's <c>ClearAdvancedFilter</c>.</summary>
    public async Task ClearAdvancedFilter()
    {
        if (_advancedTree is null) return;
        _advancedTree = null;
        await RaiseFiltersChangedAsync(resetScroll: true);
    }

    /// <summary>Clears every column filter, the menu filters, the advanced filter tree and the quick
    /// filter text, like the DOM grid's <c>ClearAllFiltersAsync</c>.</summary>
    public Task ClearAllFiltersAsync()
    {
        _filters.Clear();
        _typedFilters.Clear();
        _advancedTree = null;
        _quickFilterText = null;
        return RaiseFiltersChangedAsync(resetScroll: true, DataGridChange.Filter | DataGridChange.QuickFilter);
    }

    /// <summary>Applies a global quick filter text: keeps rows where any visible column's formatted text
    /// contains <paramref name="text"/> (case-insensitive). Null or empty clears it. Combined with the
    /// <see cref="QuickFilter"/> parameter, like the DOM grid's <c>ApplyQuickFilter</c>.</summary>
    /// <param name="text">Text to search for, or null/empty to clear.</param>
    public Task ApplyQuickFilter(string? text)
    {
        var normalized = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        if (string.Equals(_quickFilterText, normalized, StringComparison.Ordinal)) return Task.CompletedTask;
        _quickFilterText = normalized;
        return RaiseFiltersChangedAsync(resetScroll: true, DataGridChange.Filter | DataGridChange.QuickFilter);
    }
}
