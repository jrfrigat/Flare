namespace Flare.Components;

// Column filtering: simple text filter row, header menu filters, typed (select/number/date)
// filters, the value-selector cache and distinct-value helpers. The menu filter widget itself is
// DataGridFilterMenu. Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{

    // The menu filter stores its popover size under a key derived from the grid's persistence key, so
    // a grid that already persists its layout remembers its own size; grids without one share the
    // browser-wide preference.
    private string _filterMenuSizeStorageKey => (PersistStateKey ?? "flare-datagrid") + ":filter-menu"; // cssaudit:allow-literal - a storage slot, not a class

    // The filter currently applied to a column, so the menu can seed its drafts from it.
    private DataGridFilter? FilterForMenu(string columnKey)
        => _typedFilters.TryGetValue(columnKey, out var filter) ? filter : null;

    // The menu's one outcome: a filter to set, or null to clear the column. One path for Apply and
    // Clear, so both refresh the data and announce the same way.
    private async Task ApplyFilterMenu(string columnKey, DataGridFilter? filter)
    {
        if (filter is null) _typedFilters.Remove(columnKey);
        else _typedFilters[columnKey] = filter;

        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
        StateHasChanged();
    }

    private Timer? _filterDebounceTimer;

    private void OnFilterInput(string columnTitle, string value)
    {
        if (string.IsNullOrEmpty(value))
            _filters.Remove(columnTitle);
        else
            _filters[columnTitle] = value;

        // Resolve debounce delay: column-level, then composite-field-level (default 300ms).
        var col = _gridColumns.FirstOrDefault(c => c.Key == columnTitle);
        var debounceMs = col?.FilterDebounceMs ?? CompositeFieldByKey(columnTitle)?.FilterDebounceMs ?? 300;

        if (debounceMs <= 0)
        {
            // Instant filter application
            InvalidateData();
            _itemsCount = null;
            _page = 0;
            _focusRow = -1;
            _ = RaiseFilterChangedAsync();
            _ = (_provider is not null ? LoadFromProviderAsync() : InvalidateAndRefreshAsync());
            return;
        }

        // Debounce
        _filterDebounceTimer?.Dispose();
        _filterDebounceTimer = new Timer(async _ =>
        {
            await InvokeAsync(async () =>
            {
                InvalidateData();
                _itemsCount = null;
                _page = 0;
                _focusRow = -1;
                await RaiseFilterChangedAsync();
                if (_provider is not null)
                    await LoadFromProviderAsync();
                else
                    await InvalidateAndRefreshAsync();
                StateHasChanged();
            });
        }, null, debounceMs, Timeout.Infinite);
    }


    // Per-column structured filters from non-text inline editors (select/number/date).
    private readonly Dictionary<string, DataGridFilter> _typedFilters = new();

    // Advanced filter tree (applied via DataGridFilterBuilder or ApplyAdvancedFilter).
    private DataGridFilterGroup? _advancedTree;

    private async Task OnTypedFilterChanged(string key, FilterOperator op, string? value)
    {
        if (string.IsNullOrEmpty(value))
            _typedFilters.Remove(key);
        else
            _typedFilters[key] = new DataGridFilter(key, op, value);
        InvalidateData();
        _page = 0;
        _focusRow = -1;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
    }

    // Context passed to the inline filter-editor template in the filter row.
    private readonly record struct FilterEditorCtx(string Key, ColumnFilterType Type, IEnumerable<string>? Options);

    // Resolves a column's effective data type: the declared type, or - when Auto - the type inferred
    // from the first non-null cell value sampled via the column selector.
    //
    // Sampling RUNS the caller's Field lambda, over rows the grid is not necessarily displaying (the
    // scan walks Items, not the page), so a selector that is safe for every visible row can still throw
    // here on one further down. `p => p.Row!.UpdatedDate` against an optional parent is the ordinary way
    // to write that binding and the null-forgiving operator compiles happily, so the failure looked like
    // the grid dying at random with no hint of which column caused it. A throwing row is now skipped: it
    // simply supplies no sample, and the app still sees the exception if it renders that row's cell.
    //
    // Memoized per column, like the alignment it feeds: a column's value type is stable across data
    // updates, and the scan is O(rows) - the filter row alone would otherwise re-run it for every column
    // on every render.
    private ColumnDataType ResolveColumnDataType(string key, ColumnDataType declared)
    {
        if (declared != ColumnDataType.Auto) return declared;
        if (_dataTypeCache.TryGetValue(key, out var cachedType)) return cachedType;

        var sel = ResolveSelector(key);
        object? sample = null;
        if (sel is not null && Items is not null)
        {
            foreach (var i in Items)
            {
                try { sample = sel(i); }
                catch { continue; }
                if (sample is not null) break;
            }
        }

        var type = DataGridValueFormatter.Infer(sample?.GetType());
        _dataTypeCache[key] = type;
        return type;
    }

    // Cache of column key -> inferred data type; cleared with the selector cache on column-set changes.
    private readonly Dictionary<string, ColumnDataType> _dataTypeCache = new(StringComparer.Ordinal);

    // Resolves the inline filter editor for a column: the explicit FilterType if set, otherwise one
    // derived from the column's (possibly auto-inferred) data type.
    private ColumnFilterType ResolveFilterType(string key, ColumnFilterType? explicitType, ColumnDataType dataType)
        => explicitType ?? DataGridValueFormatter.ToFilterType(ResolveColumnDataType(key, dataType));

    // Cache of column key -> alignment CSS class. Sampling the data type is O(rows); the cell/header
    // render calls AlignClass for every cell, so the result is memoized per column (a column's value
    // type is stable across data updates). Cleared with the selector cache on column-set changes.
    private readonly Dictionary<string, string> _alignClassCache = new(StringComparer.Ordinal);

    // Resolves a column's horizontal-alignment CSS class: explicit Align, else derived from the
    // (possibly inferred) data type - numbers trail, booleans center, everything else leads (no class).
    private string AlignClass(DataGridColumn<TItem> col)
    {
        if (_alignClassCache.TryGetValue(col.Key, out var cached)) return cached;
        var align = col.Align ?? DefaultAlign(ResolveColumnDataType(col.Key, col.Type));
        var cls = align switch
        {
            ColumnAlign.Center => Css.Classes.DataGrid.AlignCenter,
            ColumnAlign.End => Css.Classes.DataGrid.AlignEnd,
            _ => "",
        };
        _alignClassCache[col.Key] = cls;
        return cls;
    }

    private static ColumnAlign DefaultAlign(ColumnDataType type) => type switch
    {
        ColumnDataType.Number => ColumnAlign.End,
        ColumnDataType.Boolean => ColumnAlign.Center,
        _ => ColumnAlign.Start,
    };

    // Current value backing the typed (number/date) and text inline editors.
    private string? TypedFilterValue(string key) => _typedFilters.TryGetValue(key, out var f) ? f.Value : null;
    private string? TextFilterValue(string key) => _filters.TryGetValue(key, out var v) ? v : null;

    // Currently-selected values for a Select (multi) filter (FlareMultiSelect binds IReadOnlyList).
    private IReadOnlyList<string> SelectedFilterValues(string key)
        => _typedFilters.TryGetValue(key, out var f) && f.Values is not null ? [.. f.Values] : [];

    // A Select filter selects one or more values -> stored as an In filter.
    private async Task OnSelectFilterChanged(string key, IReadOnlyCollection<string> values)
    {
        if (values.Count == 0)
            _typedFilters.Remove(key);
        else
            _typedFilters[key] = new DataGridFilter(key, FilterOperator.In, Values: [.. values]);
        InvalidateData();
        _page = 0;
        _focusRow = -1;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
    }

    // Distinct non-empty string values for a column, used to populate the menu filter and a Select
    // filter. Cached per column: the menu reads it on open, and the old code recomputed and re-sorted
    // every value on every render while the menu was open. The cache is dropped with the selectors on
    // a column-set change and by InvalidateData on a data change.
    private readonly Dictionary<string, IReadOnlyList<string>> _distinctValuesCache = new(StringComparer.Ordinal);

    private IReadOnlyList<string> DistinctValues(string key)
    {
        if (_distinctValuesCache.TryGetValue(key, out var cached)) return cached;
        var sel = ResolveSelector(key);
        if (sel is null || Items is null) return _distinctValuesCache[key] = [];
        var values = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in Items)
        {
            var value = sel(item)?.ToString() ?? "";
            if (value.Length > 0 && seen.Add(value)) values.Add(value);
        }
        values.Sort(StringComparer.Create(FormattingCulture, true));
        return _distinctValuesCache[key] = values;
    }

    private void InvalidateDistinctValues() => _distinctValuesCache.Clear();

    // Resolve a column value selector by its filter key (sort key or title).
    // Cache of key -> value selector so per-row filter evaluation is O(1) instead of scanning
    // the column lists for every cell. Invalidated whenever the column set changes.
    private readonly Dictionary<string, Func<TItem, object?>?> _selectorCache = new(StringComparer.Ordinal);

    private void InvalidateSelectorCache()
    {
        _selectorCache.Clear();
        _alignClassCache.Clear();
        _dataTypeCache.Clear();
        InvalidateDistinctValues();
    }

    private Func<TItem, object?>? ResolveSelector(string key)
    {
        if (_selectorCache.TryGetValue(key, out var cached)) return cached;
        var col = _gridColumns.FirstOrDefault(c => c.Key == key || c.Title == key);
        var selector = col?.Value;
        // Composite field keys ("Host/Field") are not in _gridColumns; resolve via the field accessor.
        if (selector is null && key.Contains('/') && CompositeFilterSelectors().TryGetValue(key, out var compSel))
            selector = compSel;
        _selectorCache[key] = selector;
        return selector;
    }
}
