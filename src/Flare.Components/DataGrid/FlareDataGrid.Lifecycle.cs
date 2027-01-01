using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;

namespace Flare.Components;

// Parameters, presentation mode, provider loading and infinite scrolling for FlareDataGrid.
public partial class FlareDataGrid<TItem>
{
    /// <summary>Recomputes derived column/row state when parameters change.</summary>
    protected override void OnParametersSet()
    {
        _parametersVersion++;
        if (!CellSelection) _allCellRowCount = 0;
        SyncContext();
        UpdatePresentationMode();
        var expandedChanged = SyncExpandedItems();
        // Client (in-memory) mode recomputes only when a data input really changed: another source
        // reference, another count, quick filter or tree configuration. A parent render that repeats
        // the same inputs keeps the projection and the distinct-value cache. Provider modes manage the
        // cache via their load methods (and infinite scroll accumulates across pages).
        var itemCount = Items is ICollection<TItem> collection ? collection.Count : (int?)null;
        var previousItems = _itemsSeen;
        var dataChanged = !_dataInputsSeen
            || !ReferenceEquals(Items, previousItems)
            || !ReferenceEquals(Queryable, _queryableSeen)
            || !ReferenceEquals(QuickFilter, _quickFilterSeen)
            || !ReferenceEquals(Tree, _treeSeen)
            || expandedChanged
            || itemCount != _itemsCountSeen;
        var appendOnly = _provider is null && dataChanged && !expandedChanged
            && ReferenceEquals(Queryable, _queryableSeen)
            && ReferenceEquals(QuickFilter, _quickFilterSeen)
            && ReferenceEquals(Tree, _treeSeen)
            && !ReferenceEquals(Items, previousItems)
            && IsVirtualWindowAppendOnly(previousItems, Items);
        _dataInputsSeen = true;
        _itemsSeen = Items;
        _queryableSeen = Queryable;
        _quickFilterSeen = QuickFilter;
        _treeSeen = Tree;
        _itemsCountSeen = itemCount;
        if (_provider is null && dataChanged)
        {
            InvalidateData(resetVirtualWindow: !appendOnly);
            FollowResultCount();
        }
        _selection = SelectedItems ?? _selection;
        // Controlled column order: sync the internal overlay when the parameter differs. A controlled
        // order is explicit, so it keeps the documented rule (unlisted columns go to the end) even when
        // it repeats a restored saved order.
        if (ColumnOrder is not null)
        {
            if (_columnOrderFromSaved)
            {
                _columnOrderFromSaved = false;
                MarkColumnsDirty();
            }
            if (!ColumnOrder.SequenceEqual(_columnOrder))
            {
                _columnOrder.Clear();
                _columnOrder.AddRange(ColumnOrder);
                MarkColumnsDirty();
            }
        }
        // Controlled column visibility: mirror the parameter into the internal hidden set.
        if (HiddenColumns is not null && !_hiddenColumns.SetEquals(HiddenColumns))
        {
            _hiddenColumns.Clear();
            foreach (var key in HiddenColumns) _hiddenColumns.Add(key);
            MarkColumnsDirty();
        }
        // The row-header slot takes part in the column count, width cache and layout signature, so
        // enabling it, its width or its frozen state rebuilds those caches once.
        var hasRowHeader = RowHeaderTemplate is not null;
        if (hasRowHeader != _rowHeaderSeen || RowHeaderWidth != _rowHeaderWidthSeen
            || RowHeaderFrozen != _rowHeaderFrozenSeen)
        {
            _rowHeaderSeen = hasRowHeader;
            _rowHeaderWidthSeen = RowHeaderWidth;
            _rowHeaderFrozenSeen = RowHeaderFrozen;
            _rowHeaderCellClassCache = null;
            MarkColumnsDirty();
        }
        // A FlareColumn reports its own parameter changes; the grid only watches the definitions it
        // owns and the controlled order/visibility above. A parameter set that changes nothing leaves
        // the projection alone.
        if (!ReferenceEquals(ColumnDefinitions, _columnDefinitionsSeen))
        {
            _columnDefinitionsSeen = ColumnDefinitions;
            MarkColumnsDirty();
        }
        RebuildGroupKeys();
        if (!_pageSizeInitialized)
        {
            _currentPageSize = PageSize;
            _pageSizeInitialized = true;
        }
        else if (_pageSizeParameterSeen is { } seen && PageSize != seen)
        {
            // A host-supplied PageSize changed after load: it wins over the restored saved size.
            _currentPageSize = PageSize;
            _page = 0;
        }
        _pageSizeParameterSeen = PageSize;
        // Update item count used by virtualization threshold check.
        // Use ICollection.Count when available to avoid full enumeration.
        if (Items is ICollection<TItem> coll)
            _itemsCount = coll.Count;
        else if (Items is null)
            _itemsCount = 0;
        else
            _itemsCount = null; // unknown until Sorted() materialises the list
    }

    // Presentation is a pure function of the parameters and the last measured width. Stacked and Table
    // are unconditional; Auto stacks while the grid's own width is below the tier's lower bound.
    private void UpdatePresentationMode()
    {
        _stacked = Presentation switch
        {
            DataGridPresentation.Stacked => true,
            DataGridPresentation.Table => false,
            _ => _observedWidth is { } width && width < FlareBreakpoints.MinWidth(PresentationBreakpoint),
        };
    }

    private async Task EnsurePresentationWatchAsync()
    {
        if (Presentation != DataGridPresentation.Auto)
        {
            await DisposePresentationWatchAsync();
            return;
        }
        if (_presentationWatch is not null) return;
        try
        {
            _presentationWatch = await Viewport.ObserveElementAsync(
                _wrapperRef,
                OnWrapperResized,
                new ElementObserveOptions { DebounceMs = 100, FireImmediately = true });
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private void OnWrapperResized(ElementBoundingRect rect)
    {
        _observedWidth = rect.Width;
        var stacked = Presentation == DataGridPresentation.Auto
            && rect.Width < FlareBreakpoints.MinWidth(PresentationBreakpoint);
        if (stacked == _stacked) return;
        _stacked = stacked;
        _ = InvokeAsync(StateHasChanged);
    }

    private async Task DisposePresentationWatchAsync()
    {
        var watch = _presentationWatch;
        _presentationWatch = null;
        if (watch is null) return;
        try { await watch.DisposeAsync(); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    // Track whether the provider reference changed so we don't reload on every parent render.
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _lastProvider;

    // The effective server-side provider: an explicit ItemsProvider, or one synthesized from
    // Queryable that runs DataGridQuery.Execute (the expression-tree translation). Cached so its
    // reference is stable for the provider-change check.
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _queryProvider;
    private Func<DataGridRequest, Task<DataGridResult<TItem>>>? _provider
        => ItemsProvider ?? (Queryable is not null ? (_queryProvider ??= ExecuteQueryableAsync) : null);

    [UnconditionalSuppressMessage("AOT", "IL3050", Justification = "Queryable is an opt-in dynamic LINQ path; NativeAOT users use ItemsProvider.")]
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "Queryable is an opt-in dynamic LINQ path; row members are annotated on DataGridQuery.")]
    private Task<DataGridResult<TItem>> ExecuteQueryableAsync(DataGridRequest req)
        => Task.FromResult(DataGridQuery.Execute(Queryable!, req));

    // Virtual + provider mode loads windows on scroll through the Virtualize component instead.
    private bool _virtualProvider => _shouldVirtualize && _provider is not null;

    private IQueryable<TItem>? _lastQueryable;

    /// <summary>Reloads server-side data when data-bound parameters change.</summary>
    protected override async Task OnParametersSetAsync()
    {
        // Reload when the effective provider, or the Queryable source behind it, changes - and not in
        // virtual+provider mode (there the Virtualize scroller requests windows on demand).
        var queryableChanged = !ReferenceEquals(Queryable, _lastQueryable);
        _lastQueryable = Queryable;
        // Compare by delegate value (target + method), not reference: an `ItemsProvider="@x.Method"`
        // method group yields a fresh delegate instance on every parent render, so ReferenceEquals
        // would treat the provider as "changed" each render and reload (cancelling the in-flight load)
        // on every unrelated re-render.
        if (_provider is not null && !_virtualProvider
            && (!Equals(_provider, _lastProvider) || queryableChanged))
        {
            _lastProvider = _provider;
            InvalidateData();
            await LoadFromProviderAsync();
        }
    }

    // Virtualize ItemsProvider: maps a windowed (StartIndex/Count) request onto the user's
    // DataGridRequest/DataGridResult contract so rows load as the user scrolls.
    private async ValueTask<ItemsProviderResult<IndexedRow<TItem>>> ProvideVirtualItems(ItemsProviderRequest request)
    {
        if (_provider is null) return new ItemsProviderResult<IndexedRow<TItem>>([], 0);
        var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
        IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
            ? new Dictionary<string, string>(_filters)
            : null;
        // Two windows compose: the page the pager is on, and the window Virtualize wants inside it. The
        // request is the page's offset plus the window's, clipped to the end of the page - otherwise a
        // virtualized page two would fetch rows from the top of the set and the last page would fetch
        // past its own end.
        var pageOffset = _paged ? _page * _effectivePageSize : 0;
        var count = _paged
            ? Math.Clamp(_effectivePageSize - request.StartIndex, 0, request.Count)
            : request.Count;
        var req = new DataGridRequest(0, count, sortKey, _sortDir,
            StartIndex: pageOffset + request.StartIndex, Count: count, Filters: activeFilters)
        {
            Sorts = BuildSorts(),
            FilterModel = BuildFilters(),
            GroupKeys = [.. _groupKeys],
            FilterTree = _advancedTree,
            QuickFilter = _quickFilterText,
        };
        var result = await _provider!(req);
        // The pager needs the count of the whole set; Virtualize needs the count it can scroll through,
        // which is the page when there is one.
        _serverTotalCount = result.TotalCount;
        var scrollable = _paged
            ? Math.Clamp(result.TotalCount - pageOffset, 0, _effectivePageSize)
            : result.TotalCount;
        // Indices are page-relative, like the plain loop's; _rowIndexOffset adds the page back on.
        return new ItemsProviderResult<IndexedRow<TItem>>(
            result.Items.Select((item, i) => new IndexedRow<TItem>(request.StartIndex + i, item)),
            scrollable);
    }

    private void ToggleRowDetail(object rowKey)
    {
        if (!_expandedRows.Remove(rowKey))
            _expandedRows.Add(rowKey);
    }

    private async Task LoadFromProviderAsync()
    {
        if (_provider is null) return;
        _allCellRowCount = 0;
        // Virtual + provider: the mounted Virtualize renders the rows and asks for the window itself.
        // Calling the provider here as well would fill a cache nothing renders and leave the grid on
        // the old window, which is what a page change used to show.
        if (_virtualizeProviderRef is not null)
        {
            await RefreshVirtualProviderAsync();
            return;
        }
        // Infinite scroll: a (re)load resets the accumulation and fetches the first page.
        if (_infiniteMode)
        {
            ResetInfinite();
            await LoadNextPageAsync();
            return;
        }

        _providerCts?.Cancel();
        _providerCts?.Dispose();
        _providerCts = new CancellationTokenSource();
        var ct = _providerCts.Token;

        _loading = true;
        StateHasChanged();
        try
        {
            var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
            IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
                ? new Dictionary<string, string>(_filters)
                : null;
            var req = new DataGridRequest(_paged ? _page : 0, _requestPageSize, sortKey, _sortDir, Filters: activeFilters)
            {
                Sorts = BuildSorts(),
                FilterModel = BuildFilters(),
                GroupKeys = [.. _groupKeys],
                FilterTree = _advancedTree,
                QuickFilter = _quickFilterText,
            };
            var result = await _provider!(req);
            if (ct.IsCancellationRequested) return;
            _sortedCache = result.Items.ToList();
            _serverTotalCount = result.TotalCount;
        }
        catch (OperationCanceledException) { }
        finally
        {
            // Only the winning (non-superseded) load clears the loading flag and re-renders. A
            // superseded load leaves the state to the newer one. Re-rendering here is essential:
            // LoadFromProviderAsync is also invoked fire-and-forget and from timers, where the
            // framework does not auto-render on completion -- without this the data would load but
            // the grid would keep showing the skeleton until the next unrelated event.
            if (!ct.IsCancellationRequested)
            {
                _loading = false;
                await InvokeAsync(StateHasChanged);
            }
        }
    }


    private void ResetInfinite()
    {
        _sortedCache = [];
        _infinitePage = 0;
        _infiniteHasMore = true;
        _page = 0;
    }

    // Fetch the next page and append it to the accumulated rows. Stops when a short page is
    // returned or the reported total has been reached.
    private async Task LoadNextPageAsync()
    {
        if (_provider is null || _infiniteLoading || !_infiniteHasMore) return;

        _providerCts?.Cancel();
        _providerCts?.Dispose();
        _providerCts = new CancellationTokenSource();
        var ct = _providerCts.Token;

        _infiniteLoading = true;
        StateHasChanged();
        try
        {
            var sortKey = _sortStack.Count > 0 ? _sortStack[0].Column.Key : null;
            IReadOnlyDictionary<string, string>? activeFilters = _filters.Count > 0
                ? new Dictionary<string, string>(_filters)
                : null;
            var req = new DataGridRequest(_infinitePage, _infiniteChunkSize, sortKey, _sortDir, Filters: activeFilters)
            {
                Sorts = BuildSorts(),
                FilterModel = BuildFilters(),
                GroupKeys = [.. _groupKeys],
                FilterTree = _advancedTree,
                QuickFilter = _quickFilterText,
            };
            var result = await _provider!(req);
            if (ct.IsCancellationRequested) return;
            var items = result.Items.ToList();
            (_sortedCache ??= []).AddRange(items);
            _serverTotalCount = result.TotalCount;
            _infinitePage++;
            if (items.Count < _infiniteChunkSize || (result.TotalCount > 0 && _sortedCache.Count >= result.TotalCount))
                _infiniteHasMore = false;
        }
        catch (OperationCanceledException) { }
        finally
        {
            _infiniteLoading = false;
            StateHasChanged();
        }
    }

    /// <summary>Invoked from JS (IntersectionObserver) when the bottom sentinel becomes visible.</summary>
    [JSInvokable]
    public Task TriggerLoad() => LoadNextPageAsync();
}
