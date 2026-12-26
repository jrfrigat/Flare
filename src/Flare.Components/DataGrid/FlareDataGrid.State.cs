using Flare.Components.Resources;
using Microsoft.JSInterop;

namespace Flare.Components;

// State snapshots and change events, the public imperative API (SortByAsync/FilterByAsync/...),
// the sort/filter pipeline entry points (Sorted/SortedUnpaged), header sort helpers, the aggregate
// footer and selection. Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{

    internal List<DataGridSort> BuildSorts()
        => _sortStack.Select(s => new DataGridSort(s.Column.Key, s.Direction)).ToList();

    private List<DataGridFilter> BuildFilters()
    {
        // Flat view for back-compat: text filter-row entries (Contains), typed inline filters
        // (select/number/date) and a flattened list of the advanced tree's leaf conditions. The full
        // nested AND/OR structure is carried separately as FilterTree on the request/state.
        var list = _filters.Select(kv => new DataGridFilter(kv.Key, FilterOperator.Contains, kv.Value)).ToList();
        list.AddRange(_typedFilters.Values);
        if (_advancedTree is not null)
            FlattenConditions(_advancedTree, list);
        return list;
    }

    private static void FlattenConditions(DataGridFilterGroup g, List<DataGridFilter> into)
    {
        into.AddRange(g.Conditions);
        foreach (var sub in g.Groups) FlattenConditions(sub, into);
    }


    private static string CombineStyle(string? baseStyle, string? extraStyle)
    {
        if (string.IsNullOrEmpty(baseStyle) && string.IsNullOrEmpty(extraStyle)) return "";
        if (string.IsNullOrEmpty(baseStyle)) return extraStyle!;
        if (string.IsNullOrEmpty(extraStyle)) return baseStyle!;
        return baseStyle.TrimEnd() + " " + extraStyle.TrimStart();
    }

    private DataGridState BuildState()
        => new(_page, _effectivePageSize, BuildSorts(), BuildFilters(), [.. _groupKeys])
        {
            FilterTree = _advancedTree,
            ColumnOrder = _gridColumns.Select(c => c.Key).ToList(),
        };

    /// <summary>Builds the new immutable state snapshot from current internal state.</summary>
    internal DataGridState<TItem> BuildCurrentState()
    {
        var visibleCols = _gridColumns.Where(c => !_hiddenColumns.Contains(c.Key)).ToList();
        return new DataGridState<TItem>
        {
            Columns = _gridColumns,
            VisibleColumns = visibleCols,
            Sorts = BuildSorts(),
            Filters = new Dictionary<string, string>(_filters),
            TypedFilters = new Dictionary<string, DataGridFilter>(_typedFilters),
            AdvancedFilter = _advancedTree,
            Page = _page,
            PageSize = _effectivePageSize,
            TotalCount = _itemsCount ?? 0,
            SelectedItems = new HashSet<TItem>(_selection),
            GroupKeys = [.. _groupKeys],
            ColumnOrder = _gridColumns.Select(c => c.Key).ToList(),
            HiddenColumns = new HashSet<string>(_hiddenColumns),
            BatchEditingItems = new HashSet<TItem>(_batchEditingItems),
            QuickFilter = QuickFilter,
        };
    }

    /// <summary>Applies a sort command to the grid.</summary>
    public async Task SortByAsync(DataGridColumn<TItem> column, bool shift = false)
    {
        if (shift)
        {
            var existing = _sortStack.FindIndex(s => s.Column.Key == column.Key);
            if (existing >= 0)
            {
                var (col, dir) = _sortStack[existing];
                if (dir == SortDirection.Ascending)
                    _sortStack[existing] = (col, SortDirection.Descending);
                else
                    _sortStack.RemoveAt(existing);
            }
            else
            {
                _sortStack.Add((column, SortDirection.Ascending));
            }
        }
        else
        {
            if (_sortStack.Count == 1 && _sortStack[0].Column.Key == column.Key)
            {
                if (_sortStack[0].Direction == SortDirection.Ascending)
                {
                    _sortStack.Clear();
                    _sortStack.Add((column, SortDirection.Descending));
                }
                else
                    _sortStack.Clear();
            }
            else
            {
                _sortStack.Clear();
                _sortStack.Add((column, SortDirection.Ascending));
            }
        }

        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseSortChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    /// <summary>Applies a filter command to the grid.</summary>
    public async Task FilterByAsync(string columnKey, string value)
    {
        if (string.IsNullOrEmpty(value))
            _filters.Remove(columnKey);
        else
            _filters[columnKey] = value;

        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    /// <summary>Applies a global quick filter: keeps rows where any visible column's text contains
    /// <paramref name="text"/> (case-insensitive). Pass null or empty to clear. Combined (AND) with the
    /// <c>QuickFilter</c> parameter. Client-side only - used by <c>FlareDataGridQuickFilter</c>.</summary>
    public async Task ApplyQuickFilter(string? text)
    {
        var normalized = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        if (_quickFilterText == normalized) return;
        _quickFilterText = normalized;
        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseFilterChangedAsync(DataGridChange.QuickFilter);
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    /// <summary>Clears all filters.</summary>
    public async Task ClearAllFiltersAsync()
    {
        _filters.Clear();
        _typedFilters.Clear();
        _advancedTree = null;
        _quickFilterText = null;
        InvalidateData();
        _itemsCount = null;
        _page = 0;
        // The quick search box has a draft of its own; the flag tells it this clear also covers it.
        await RaiseFilterChangedAsync(DataGridChange.QuickFilter);
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    /// <summary>Persists current grid state to localStorage if PersistStateKey is set.</summary>
    private async Task SaveStateAsync()
    {
        if (_persistence is null || !_persistenceLoaded) return;

        var state = new DataGridPersistedState
        {
            Sorts = _sortStack.Select(s => new PersistedSort
            {
                Key = s.Column.Key,
                Direction = s.Direction.ToString(),
            }).ToList(),
            Filters = new Dictionary<string, string>(_filters),
            ColumnOrder = _gridColumns.Select(c => c.Key).ToList(),
            HiddenColumns = [.. _hiddenColumns],
            ColumnWidths = _columnWidths.Count > 0 ? BuildPersistedColumnWidths() : null,
            Page = _page,
            PageSize = _effectivePageSize,
        };

        await _persistence.SaveAsync(state);
    }

    // The persisted shape stays key -> pixels; the cached CSS text is a rendering detail.
    private Dictionary<string, double> BuildPersistedColumnWidths()
    {
        var widths = new Dictionary<string, double>(_columnWidths.Count, StringComparer.Ordinal);
        foreach (var (key, width) in _columnWidths) widths[key] = width.Pixels;
        return widths;
    }

    // Screen-reader live-region text. Updated on sort/filter/page changes; rendered into an
    // aria-live="polite" status region so assistive tech announces what changed.
    private string? _announcementKey;
    private object[] _announcementArguments = [];
    private string _ariaAnnouncement => _announcementKey is null ? "" : CoreText[_announcementKey, _announcementArguments].Value;

    private void Announce(string key, params object[] arguments)
    {
        _announcementKey = key;
        _announcementArguments = arguments;
        StateHasChanged();
    }

    // Filtered result count for the announcement: the provider total in server mode, else the
    // freshly filtered/sorted client list size.
    internal int CurrentResultCount() => _provider is not null ? _serverTotalCount : SortedUnpaged().Count;

    private async Task RaiseSortChangedAsync()
    {
        if (_sortStack.Count == 0) Announce("DataGrid_AnnounceSortCleared");
        else Announce(_sortStack[0].Direction == SortDirection.Ascending
            ? "DataGrid_AnnounceSortAsc" : "DataGrid_AnnounceSortDesc", _sortStack[0].Column.Title ?? "");
        // Both payloads are built from scratch, so building them for a callback nobody set would spend
        // a list (and, for the state, seven collections) on every keystroke of a filter box.
        if (OnSortChanged.HasDelegate) await OnSortChanged.InvokeAsync(BuildSorts());
        if (OnStateChanged.HasDelegate) await OnStateChanged.InvokeAsync(BuildState());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Sort);
    }

    // Row count the status region last reflected, or null before the first parameter set. A page that
    // filters outside the grid hands it a new Items list, and the region follows that count the way it
    // follows a column filter. The first set only records it, and an unchanged count leaves the region
    // alone, so a list rebuilt on every parent render announces nothing new.
    private int? _resultCountSeen;

    private void FollowResultCount()
    {
        var count = CurrentResultCount();
        if (_resultCountSeen is { } seen && seen != count)
        {
            _announcementKey = "DataGrid_AnnounceFiltered";
            _announcementArguments = [count];
        }
        _resultCountSeen = count;
    }

    private async Task RaiseFilterChangedAsync(DataGridChange also = DataGridChange.None)
    {
        _resultCountSeen = CurrentResultCount();
        Announce("DataGrid_AnnounceFiltered", _resultCountSeen);
        if (OnFilterChanged.HasDelegate) await OnFilterChanged.InvokeAsync(BuildFilters());
        if (OnStateChanged.HasDelegate) await OnStateChanged.InvokeAsync(BuildState());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Filter | also);
    }

    /// <summary>Applies an advanced filter tree from DataGridFilterBuilder.</summary>
    public async Task ApplyAdvancedFilter(DataGridFilterGroup filterTree)
    {
        _advancedTree = filterTree;
        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    /// <summary>Clears all advanced filters.</summary>
    public async Task ClearAdvancedFilter()
    {
        _advancedTree = null;
        InvalidateData();
        _itemsCount = null;
        _page = 0;
        await RaiseFilterChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
        else
            await InvalidateAndRefreshAsync();
    }

    private async Task RaisePageChangedAsync()
    {
        Announce("DataGrid_AnnouncePage", _page + 1, Math.Max(1, _totalPages));
        await OnPageChanged.InvokeAsync(_page);
        if (OnStateChanged.HasDelegate) await OnStateChanged.InvokeAsync(BuildState());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Page);
    }

    /// <summary>Re-renders the view after the caller invalidated the data caches.</summary>
    /// <remarks>
    /// The caller has already called <see cref="InvalidateData"/>: every path that changes the query
    /// does so before raising its change events. Invalidating again here used to drop the projection
    /// <see cref="RaiseFilterChangedAsync"/> had just built to count the rows, so every filter change
    /// ran the full filter/sort pipeline twice.
    /// </remarks>
    private async Task InvalidateAndRefreshAsync()
    {
        _itemsCount = null;
        try
        {
            if (_virtualizeProviderRef is not null)
                await _virtualizeProviderRef.RefreshDataAsync();
            else if (_virtualizeClientRef is not null)
                await _virtualizeClientRef.RefreshDataAsync();
            else if (_virtualizeLineRef is not null)
                await _virtualizeLineRef.RefreshDataAsync();
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        // Non-virtualized grids render rows from _pageItems, which Virtualize.RefreshDataAsync does
        // not touch - request a render so the recomputed rows reach the DOM.
        StateHasChanged();
    }

    /// <summary>Asks the mounted provider Virtualize for its window again; it calls the provider itself.</summary>
    private async Task RefreshVirtualProviderAsync()
    {
        try
        {
            if (_virtualizeProviderRef is not null)
                await _virtualizeProviderRef.RefreshDataAsync();
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        // RefreshDataAsync updates the window without rendering it; the parent render is what makes
        // Virtualize show the rows it just loaded.
        StateHasChanged();
    }

    // One place to say "the data changed". There are two caches over the same source - the paged list
    // the provider path fills, and the sorted/filtered projection the client path works from - and they
    // are cleared together or not at all: one call, so no site can clear one and leave the other stale.
    // The distinct-value cache is derived from the same rows and follows them.
    private void InvalidateData(bool resetVirtualWindow = true)
    {
        _allCellRowCount = 0;
        _sortedCache = null;
        _unpagedMemo = null;
        InvalidateDistinctValues();
        // The revision marker tells JS that the measured heights belong to a changed row set and
        // have to be rebuilt. An append-only update keeps the same rows at the same positions, so
        // the height cache and the rendered window stay valid.
        if (resetVirtualWindow) _dataRevision++;
    }

    private List<TItem> Sorted()
    {
        if (_sortedCache is not null) return _sortedCache;
        EnsureColumnsBuilt();
        var src = Items ?? [];

        if (_treeMode && Tree is not null)
        {
            var treeNodes = FlattenTree(src);
            src = treeNodes.Select(n => n.Item).ToList();
        }

        // Build DataGridFilter list from text filters + typed filters
        var filters = new List<DataGridFilter>();
        foreach (var (colTitle, filterVal) in _filters)
        {
            if (!string.IsNullOrEmpty(filterVal))
                filters.Add(new DataGridFilter(colTitle, FilterOperator.Contains, filterVal));
        }
        foreach (var (colTitle, typedFilter) in _typedFilters)
        {
            filters.Add(typedFilter);
        }

        // Hierarchical tree mode ordered every level during the flatten; sorting the flat list again
        // would pull children away from their parents. Flat mode keeps the pre-0.55 behavior.
        var sorts = new List<DataGridSort>();
        if (!_hierarchicalTreeSort)
            sorts.AddRange(_sortStack.Select(s => new DataGridSort(s.Column.Key, s.Direction)));

        var srcList = src is IList<TItem> iList ? iList.ToList() : src.ToList();
        var result = DataGridPipeline<TItem>.Execute(
            srcList,
            sorts, filters, _advancedTree, _effectiveQuickFilter,
            null, null, _page, _effectivePageSize, BuildColumnStrategies());

        _sortedCache = result.Items.ToList();
        if (_itemsCount is null)
            _itemsCount = result.TotalCount;

        return _sortedCache;
    }

    // Full sorted/filtered list with NO paging. Client-side virtualization renders its own window,
    // so paging here would hide every record past the first page. Used by the banded-composite
    // virtual path, _pageItems, _totalPages, CurrentResultCount and BuildGroupedLines - 2-4 reads per
    // render, each otherwise re-running the full O(N log N) filter+sort.
    //
    // Cached until the data changes, not until the render ends: a hover class or an expanded detail row
    // re-renders without touching the data, and every such render would otherwise re-run the whole
    // O(N log N) filter and sort over the entire set.
    //
    // Two things made the per-render memo necessary and neither is true any more. Virtualize was handed
    // this list directly and needed a new reference each render; it is now handed a fresh IndexedRows
    // wrapper over it, so the reference it sees changes whether or not the list does. And an event
    // handler running between renders could read a stale snapshot; it cannot now, because every path
    // that changes the data goes through InvalidateData - the parameter set included, which is what
    // catches an application mutating its own list.
    private List<TItem>? _unpagedMemo;

    private List<TItem> SortedUnpaged()
    {
        if (_unpagedMemo is not null) return _unpagedMemo;

        var src = Items ?? [];
        if (_treeMode && Tree is not null)
            src = FlattenTree(src).Select(n => n.Item).ToList();

        // Take one snapshot of an untransformed source. Parameter updates still invalidate it,
        // including edits made in place, and consumers such as exports keep a stable row list.
        if ((_sortStack.Count == 0 || _hierarchicalTreeSort) && _filters.Count == 0 && _typedFilters.Count == 0 &&
            _advancedTree is not { IsEmpty: false } && QuickFilter is null && string.IsNullOrEmpty(_quickFilterText))
            return _unpagedMemo = src.ToList();

        var filters = new List<DataGridFilter>();
        foreach (var (colTitle, filterVal) in _filters)
            if (!string.IsNullOrEmpty(filterVal))
                filters.Add(new DataGridFilter(colTitle, FilterOperator.Contains, filterVal));
        foreach (var (_, typedFilter) in _typedFilters)
            filters.Add(typedFilter);

        var sorts = new List<DataGridSort>();
        if (!_hierarchicalTreeSort)
            sorts.AddRange(_sortStack.Select(s => new DataGridSort(s.Column.Key, s.Direction)));
        var srcList = src is IList<TItem> iList ? iList.ToList() : src.ToList();
        var result = DataGridPipeline<TItem>.Execute(
            srcList, sorts, filters, _advancedTree, _effectiveQuickFilter,
            null, null, 0, int.MaxValue, BuildColumnStrategies());
        return _unpagedMemo = result.Items as List<TItem> ?? result.Items.ToList();
    }

    // Zero is a real answer here - "one page, every row" - so it is passed through rather than
    // replaced by a default. Only the pager's own selection outranks the parameter.
    private int _effectivePageSize => _currentPageSize > 0 ? _currentPageSize : Math.Max(0, PageSize);

    /// <summary>Current page size in effect (the user-selected size, else <see cref="PageSize"/>);
    /// <c>0</c> when the grid does not page. Used by a bound <see cref="FlareDataGridPager{TItem}"/>.</summary>
    public int EffectivePageSize => _effectivePageSize;

    /// <summary>Total number of pages for the current data and page size. Used by a bound
    /// <see cref="FlareDataGridPager{TItem}"/>.</summary>
    public int PageCount => _totalPages;

    /// <summary>Zero-based index of the current page. Used by a bound
    /// <see cref="FlareDataGridPager{TItem}"/>.</summary>
    public int CurrentPageIndex => _page;

    /// <summary>True when the grid pages: <see cref="PageSize"/> is positive and neither
    /// <see cref="Virtual"/> nor <see cref="InfiniteScroll"/> has replaced paging with its own window.
    /// A bound <see cref="FlareDataGridPager{TItem}"/> renders nothing when this is false.</summary>
    public bool PagingEnabled => _paged;

    /// <summary>Navigates to a zero-based page index (clamped to the valid range). Used by a bound
    /// <see cref="FlareDataGridPager{TItem}"/>.</summary>
    /// <param name="pageIndex">Zero-based target page index.</param>
    public Task GoToPageAsync(int pageIndex) => SetPage(pageIndex);

    /// <summary>Changes the page size and resets to the first page. Used by a bound
    /// <see cref="FlareDataGridPager{TItem}"/>.</summary>
    /// <param name="size">New page size (ignored when not positive).</param>
    public Task SetPageSizeAsync(int size) => OnPageSizeChanged(size);

    // Page count must divide the FULL filtered row count, not the current page slice. Sorted()
    // returns only the active page, so use the unpaged total (server count, or SortedUnpaged) - the
    // same source CurrentResultCount() uses.
    private int _totalPages
    {
        get
        {
            if (_effectivePageSize <= 0) return 1;
            var total = _provider is not null ? _serverTotalCount : SortedUnpaged().Count;
            return (int)Math.Ceiling(total / (double)_effectivePageSize);
        }
    }

    // The rows this render is responsible for: one page when paging, the whole filtered set otherwise.
    // A window rather than a Skip/Take chain - the same rows are read several times per render (the
    // aggregate footer, select-all, the group builder, the row loop), and each read would re-walk the
    // skipped prefix. An IList also lets Virtualize reach its window in one step. The window itself is
    // cached: every read of the property used to allocate a new ListWindow over the same page.
    private IList<TItem>? _pageWindow;
    private IReadOnlyList<TItem>? _pageWindowSource;
    private int _pageWindowPage = -1;
    private int _pageWindowSize = -1;

    /// <summary>Number of page windows created so far. Internal diagnostic for performance tests.</summary>
    internal int PageWindowBuilds { get; private set; }

    private IList<TItem> _pageItems
    {
        get
        {
            if (_provider is not null) return (IList<TItem>?)_sortedCache ?? Array.Empty<TItem>();
            var source = SortedUnpaged();
            if (!_paged) return source;
            if (_pageWindow is not null && ReferenceEquals(source, _pageWindowSource) &&
                _pageWindowPage == _page && _pageWindowSize == _effectivePageSize)
            {
                return _pageWindow;
            }
            _pageWindowSource = source;
            _pageWindowPage = _page;
            _pageWindowSize = _effectivePageSize;
            _pageWindow = new ListWindow<TItem>(source, _page * _effectivePageSize, _effectivePageSize);
            PageWindowBuilds++;
            return _pageWindow;
        }
    }

    // Frozen sticky class for a body cell: left-frozen, right-frozen, or none.
    private static string _tdFrozenClass(DataGridColumn<TItem> col) =>
        col.Frozen ? Css.Classes.DataGrid.TdFrozen
        : col.FrozenRight ? Css.Classes.DataGrid.TdFrozenRight
        : "";

    // Header classes depend only on the column set, so they are built once per RebuildGridColumns
    // instead of once per header cell per render.
    private string _thClass(DataGridColumn<TItem> col) =>
        _headerClasses.TryGetValue(col, out var cached) ? cached : BuildThClass(col);

    private string BuildThClass(DataGridColumn<TItem> col)
    {
        HeaderClassBuilds++;
        var result = Css.Classes.DataGrid.Th;
        if (col.Sortable) result = string.Concat(result, " ", Css.Classes.DataGrid.ThSortable);
        if (col.Frozen) result = string.Concat(result, " ", Css.Classes.DataGrid.ThFrozen);
        if (col.FrozenRight) result = string.Concat(result, " ", Css.Classes.DataGrid.ThFrozenRight);
        var align = AlignClass(col);
        if (align.Length > 0) result = string.Concat(result, " ", align);
        return result;
    }

    /// <summary>Number of header classes built so far. Internal diagnostic for performance tests.</summary>
    internal int HeaderClassBuilds { get; private set; }

    private string? _ariaSort(DataGridColumn<TItem> col)
    {
        if (!col.Sortable) return null;
        // A loop instead of FirstOrDefault: the LINQ predicate closure was allocated for every
        // header cell on every render, and the answer is one of three constant strings.
        for (var i = 0; i < _sortStack.Count; i++)
        {
            var state = _sortStack[i];
            if (state.Column.Key != col.Key) continue;
            return state.Direction == SortDirection.Ascending ? "ascending" : "descending";
        }
        return "none";
    }

    private string ComputeAggregate(AggregateDefinition<TItem> agg, IList<TItem> src)
    {
        if (agg.Type == AggregateType.Count)
        {
            var result = (double)src.Count;
            return agg.Format is not null ? result.ToString(agg.Format) : result.ToString("N0");
        }
        if (agg.ValueSelector is null) return string.Empty;
        // One pass over the group: an aggregate over a thousand rows used to allocate and fill a
        // List<double> first. Sum/Min/Max/Average all read the same values.
        var sum = 0d;
        var min = double.MaxValue;
        var max = double.MinValue;
        var count = 0;
        foreach (var item in src)
        {
            var value = agg.ValueSelector(item);
            sum += value;
            count++;
            if (value < min) min = value;
            if (value > max) max = value;
        }
        double computed = agg.Type switch
        {
            AggregateType.Sum => sum,
            AggregateType.Average => count > 0 ? sum / count : 0,
            AggregateType.Min => count > 0 ? min : 0,
            AggregateType.Max => count > 0 ? max : 0,
            _ => 0,
        };
        return agg.Format is not null ? computed.ToString(agg.Format) : computed.ToString("N2");
    }

    // Visible (non-hidden) columns in display order, for export, aggregates and the context read view.
    // Cached by RebuildGridColumns: an external control reads it on every render, and the projection is
    // invalidated only by a structural or visibility change, both of which rebuild the columns.
    private List<DataGridColumn<TItem>> _visibleColumns
    {
        get { EnsureColumnsBuilt(); return _visibleColumnsCache; }
    }

    // Runs a pluggable exporter against the current visible columns + sorted rows.
    private async Task OnPageSizeChanged(int size)
    {
        if (size <= 0) return;
        _currentPageSize = size;
        if (_provider is null) InvalidateData();
        await SetPage(0);
    }

    private async Task HandleRowClickAsync(TItem item)
    {
        if (SelectionMode == SelectionMode.None)
        {
            await RowClick.InvokeAsync(item);
            return;
        }
        if (SelectionMode == SelectionMode.Single)
        {
            _selection = _selection.Contains(item) ? [] : [item];
        }
        else
        {
            if (!_selection.Add(item)) _selection.Remove(item);
        }
        await SelectedItemsChanged.InvokeAsync(_selection);
        NotifyContext(DataGridChange.Selection);
        await RowClick.InvokeAsync(item);
    }

    private async Task ToggleSelectAll()
    {
        var pageList = _pageItems.ToList();
        if (pageList.All(i => _selection.Contains(i)))
            foreach (var item in pageList) _selection.Remove(item);
        else
            foreach (var item in pageList) _selection.Add(item);
        await SelectedItemsChanged.InvokeAsync(_selection);
        NotifyContext(DataGridChange.Selection);
    }
}
