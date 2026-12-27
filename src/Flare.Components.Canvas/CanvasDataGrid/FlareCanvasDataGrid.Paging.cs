using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// Paging and the displayed row window: PageSize slices the filtered and sorted rows into pages the
// renderer scrolls, mirroring the DOM grid's paging contract so FlareDataGridPager binds to either
// grid through DataGridContext.
public partial class FlareCanvasDataGrid<TItem>
{
    private int _page;
    private int _currentPageSize;
    private bool _pageSizeInitialized;
    private int? _pageSizeParameterSeen;
    private IReadOnlyList<TItem>? _pageRowsCache;
    private List<TItem>? _pageRowsSource;
    private int _pageRowsPage = -1;
    private int _pageRowsSize = -1;

    // Zero is a real answer here - "one page, every row" - so it is passed through rather than
    // replaced by a default. Only the pager's own selection outranks the parameter.
    private int _effectivePageSize => _currentPageSize > 0 ? _currentPageSize : Math.Max(0, PageSize);

    /// <summary>Current page size in effect (the user-selected size, else <see cref="PageSize"/>);
    /// <c>0</c> when the grid does not page. Used by a bound <c>FlareDataGridPager</c>.</summary>
    public int EffectivePageSize => _effectivePageSize;

    /// <summary>Total number of pages for the current filtered rows and page size. Used by a bound
    /// <c>FlareDataGridPager</c>.</summary>
    public int PageCount
    {
        get
        {
            if (_effectivePageSize <= 0) return 1;
            return (int)Math.Ceiling(GetRows().Count / (double)_effectivePageSize);
        }
    }

    /// <summary>Zero-based index of the current page. Used by a bound <c>FlareDataGridPager</c>.</summary>
    public int CurrentPageIndex => _page;

    /// <summary>True when <see cref="PageSize"/> or a page size chosen in the pager is positive and
    /// the grid shows one page at a time. A bound <c>FlareDataGridPager</c> renders nothing when this
    /// is false.</summary>
    public bool PagingEnabled => _effectivePageSize > 0;

    /// <summary>Navigates to a zero-based page index (clamped to the valid range). Used by a bound
    /// <c>FlareDataGridPager</c>.</summary>
    /// <param name="pageIndex">Zero-based target page index.</param>
    public async Task GoToPageAsync(int pageIndex)
    {
        var target = Math.Clamp(pageIndex, 0, Math.Max(0, PageCount - 1));
        if (target == _page) return;
        _page = target;
        CancelCellEditSilently();
        InvalidateRows(resetScroll: true);
        await OnPageChanged.InvokeAsync(_page);
        await SaveStateAsync();
        NotifyContext(DataGridChange.Page);
        StateHasChanged();
    }

    /// <summary>Changes the page size and resets to the first page. Used by a bound
    /// <c>FlareDataGridPager</c>.</summary>
    /// <param name="size">New page size (ignored when not positive).</param>
    public async Task SetPageSizeAsync(int size)
    {
        if (size <= 0) return;
        _currentPageSize = size;
        _page = 0;
        CancelCellEditSilently();
        InvalidateRows(resetScroll: true);
        await OnPageChanged.InvokeAsync(_page);
        await SaveStateAsync();
        NotifyContext(DataGridChange.Page);
        StateHasChanged();
    }

    // Tracks the PageSize parameter: the first set seeds the effective size; a host change afterwards
    // wins over a restored or pager-chosen size and returns to the first page.
    private void SyncPagingParameters()
    {
        if (!_pageSizeInitialized)
        {
            _currentPageSize = PageSize;
            _pageSizeInitialized = true;
        }
        else if (_pageSizeParameterSeen is { } seen && PageSize != seen)
        {
            _currentPageSize = PageSize;
            _page = 0;
            InvalidateRows(resetScroll: true);
        }
        _pageSizeParameterSeen = PageSize;
    }

    // The rows the renderer shows and the row indexes of its events refer to: the current page when
    // paging, the whole filtered and sorted set otherwise.
    internal IReadOnlyList<TItem> GetDisplayedRows()
    {
        var rows = GetRows();
        if (!PagingEnabled) return rows;
        var pageCount = (int)Math.Ceiling(rows.Count / (double)_effectivePageSize);
        var maxPage = Math.Max(0, pageCount - 1);
        if (_page > maxPage) _page = maxPage;
        if (_pageRowsCache is not null && ReferenceEquals(_pageRowsSource, rows)
            && _pageRowsPage == _page && _pageRowsSize == _effectivePageSize)
        {
            return _pageRowsCache;
        }
        _pageRowsSource = rows;
        _pageRowsPage = _page;
        _pageRowsSize = _effectivePageSize;
        _pageRowsCache = new ListWindow<TItem>(rows, _page * _effectivePageSize, _effectivePageSize);
        return _pageRowsCache;
    }

    // The row's zero-based position in the filtered and sorted set, counting across pages: what an
    // IndexedValue column (a row number) receives.
    internal int GlobalRowIndex(int displayedRowIndex) =>
        PagingEnabled ? _page * _effectivePageSize + displayedRowIndex : displayedRowIndex;

    /// <summary>Clears sorts, text and structured filters, the advanced filter tree, the quick filter
    /// text and the page, returning the grid to its initial query like the DOM grid's
    /// <c>ResetQueryAsync</c>.</summary>
    public async Task ResetQueryAsync()
    {
        _sorts.Clear();
        _filters.Clear();
        _typedFilters.Clear();
        _advancedTree = null;
        _quickFilterText = null;
        _page = 0;
        CancelCellEditSilently();
        InvalidateRows(resetScroll: true);
        _sortsDirty = true;
        await OnSortChanged.InvokeAsync(BuildSorts());
        await OnFilterChanged.InvokeAsync(BuildFilters());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Sort | DataGridChange.Filter | DataGridChange.Page | DataGridChange.QuickFilter);
        StateHasChanged();
    }

    /// <summary>Re-reads the in-memory <see cref="Items"/> after the host changed row values in place:
    /// drops the filtered, sorted and typed-value caches and asks the renderer for fresh rows, like the
    /// DOM grid's <c>RefreshAsync</c>. A host that replaces <see cref="Items"/> with a new collection
    /// does not need this - the grid notices the new reference on its next render.</summary>
    public Task RefreshAsync()
    {
        CancelCellEditSilently();
        _typeCache.Clear();
        _alignCache.Clear();
        _distinctValuesCache.Clear();
        _strategies = null;
        _rowsCache = null;
        _pageRowsCache = null;
        _rowsDirty = true;
        _selectionDirty = true;
        _revision++;
        NotifyContext(DataGridChange.Data);
        StateHasChanged();
        return Task.CompletedTask;
    }
}
