using Flare.Components.Resources;
using Microsoft.JSInterop;

namespace Flare.Components;

// Paging, page window, header classes, aggregates and selection helpers for FlareDataGrid.
public partial class FlareDataGrid<TItem>
{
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
