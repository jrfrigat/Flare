using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;

namespace Flare.Components;

// Initialization, render hooks and disposal for FlareDataGrid.
public partial class FlareDataGrid<TItem>
{
    /// <summary>Performs the initial data load and persisted-state restore.</summary>
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        if (!string.IsNullOrEmpty(PersistStateKey))
        {
            _persistence = new DataGridPersistence<TItem>(Storage, PersistStateKey);
            var saved = await _persistence.LoadAsync();
            if (saved is not null)
            {
                if (saved.Sorts is { Count: > 0 })
                {
                    foreach (var s in saved.Sorts)
                    {
                        var col = _gridColumns.FirstOrDefault(c => c.Key == s.Key);
                        if (col is not null && col.Sortable)
                        {
                            var dir = Enum.TryParse<SortDirection>(s.Direction, true, out var d) ? d : SortDirection.Ascending;
                            _sortStack.Add((col, dir));
                        }
                    }
                }
                if (saved.Filters is { Count: > 0 })
                {
                    foreach (var (k, v) in saved.Filters)
                        _filters[k] = v;
                }
                if (saved.ColumnOrder is { Count: > 0 })
                {
                    _columnOrder.Clear();
                    _columnOrder.AddRange(saved.ColumnOrder);
                    _columnOrderFromSaved = true;
                }
                if (saved.HiddenColumns is { Count: > 0 })
                {
                    foreach (var k in saved.HiddenColumns)
                        _hiddenColumns.Add(k);
                }
                if (saved.ColumnWidths is { Count: > 0 })
                {
                    _columnWidths.Clear();
                    foreach (var (key, width) in saved.ColumnWidths)
                    {
                        if (!string.IsNullOrEmpty(key) && double.IsFinite(width) && width > 0)
                            _columnWidths[key] = ColumnWidthOverride.FromPixels(width);
                    }
                }
                // Restore page size. Mark it initialized so OnParametersSet's default-page-size
                // step does not clobber the restored value (OnParametersSet runs after this).
                if (saved.PageSize > 0)
                {
                    _currentPageSize = saved.PageSize;
                    _pageSizeInitialized = true;
                }
                if (saved.Page > 0)
                    _page = saved.Page;
            }

            // Mark ready AFTER the initial load completes, regardless of whether saved state existed:
            // a brand-new grid with empty storage must still begin persisting the user's first change.
            // (The restore above mutates fields directly and never triggers a save, so enabling it here
            // does not re-persist the just-loaded state.)
            _persistenceLoaded = true;
        }
    }

    /// <summary>Always renders.</summary>
    // The sorted/filtered projection is no longer dropped here: it is cached until the data changes
    // rather than until the render ends (see SortedUnpaged in State.cs).
    protected override bool ShouldRender() => true;

    /// <summary>Wires up JS interop (sticky headers, observers) after the first render.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // The wrapper is a stable element across renders, so the Alt+wheel gesture is attached once.
        if (firstRender)
        {
            try { await Grid.InitHorizontalWheelAsync(_wrapperRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }

        await EnsureGridShortcutsAsync();
        await EnsureCellInteractionsAsync();

        // Resize handles and frozen-column offsets only change with the column layout (set, order,
        // visibility, width), so sync them when the layout signature changes - not on every render.
        if (_layoutSignature != _lastSyncedLayout)
        {
            _lastSyncedLayout = _layoutSignature;
            if (_gridColumns.Any(c => c.Resizable))
            {
                _resizeRef ??= DotNetObjectReference.Create(this);
                try { await Grid.InitResizeHandlesAsync(_tableRef, _resizeRef); }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
            if (_hasFrozen)
            {
                try { await Grid.UpdateFrozenOffsetsAsync(_tableRef); }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
        }

        // (Re)attach the IntersectionObserver to the sentinel while in infinite mode. A render that
        // inserts rows before the tail can replace the sentinel element; the observer would then keep
        // watching a detached node and the next page would never load. The element reference id tells
        // us when the captured sentinel changed.
        if (_infiniteMode)
        {
            var sentinelId = _infiniteSentinel.Id;
            if (!string.IsNullOrEmpty(sentinelId)
                && (!_infiniteObserverReady || sentinelId != _infiniteObservedSentinelId))
            {
                if (_infiniteObserverReady) await DisposeInfiniteObserverAsync();
                _infiniteRef ??= DotNetObjectReference.Create(this);
                try
                {
                    await Grid.InitInfiniteAsync(_infiniteSentinel, _wrapperRef, _infiniteRef, "160px");
                    _infiniteObservedSentinel = _infiniteSentinel;
                    _infiniteObservedSentinelId = sentinelId;
                    _infiniteObserverReady = true;
                }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
        }
        else if (_infiniteObserverReady)
        {
            await DisposeInfiniteObserverAsync();
        }

        await SyncVirtualWindowAsync();
        await EnsurePresentationWatchAsync();
        await SyncCellEditFocusAsync();
    }

    private async Task DisposeInfiniteObserverAsync()
    {
        try { await Grid.DisposeInfiniteAsync(_infiniteObservedSentinel); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        _infiniteObserverReady = false;
        _infiniteObservedSentinelId = null;
    }

    /// <summary>Stores a width the user dragged on a column and persists the grid layout.</summary>
    /// <param name="key">The stable key of the resized column.</param>
    /// <param name="width">The new width in pixels.</param>
    [JSInvokable]
    public Task OnColumnResized(string key, double width) => InvokeAsync(async () =>
    {
        if (string.IsNullOrEmpty(key) || !double.IsFinite(width) || width <= 0) return;
        var rounded = Math.Round(width, 2);
        if (_columnWidths.TryGetValue(key, out var current) && Math.Abs(current.Pixels - rounded) < 0.5) return;
        // The JS gesture already applied this width to the header, the table width, the frozen offsets
        // and the aria range, so the layout sync after the render would only repeat it. It is still
        // needed when the width changes the layout mode itself - the first width on a table that was
        // not fixed, or the width that makes every column sized - so then leave the sync to run.
        var hadWidth = _hasVisibleColumnWidth;
        var wasExact = _visibleColumnWidthsExact;
        _columnWidths[key] = ColumnWidthOverride.FromPixels(rounded);
        RebuildGridColumns();
        if (hadWidth == _hasVisibleColumnWidth && wasExact == _visibleColumnWidthsExact)
            _lastSyncedLayout = _layoutSignature;
        await SaveStateAsync();
        StateHasChanged();
    });

    /// <summary>Clears a width the user set by resizing and returns the column to its declared width.</summary>
    /// <param name="key">The stable key of the column.</param>
    [JSInvokable]
    public Task ResetColumnWidth(string key) => InvokeAsync(async () =>
    {
        if (string.IsNullOrEmpty(key) || !_columnWidths.Remove(key)) return;
        // The JS side applied nothing here, so the layout sync has to follow this render.
        RebuildGridColumns();
        await SaveStateAsync();
        StateHasChanged();
    });

    /// <summary>Tears down JS interop and observers.</summary>
    public override async ValueTask DisposeAsync()
    {
        _attachedContext?.Detach(this);
        _attachedContext = null;
        _providerCts?.Cancel();
        _providerCts?.Dispose();
        await DisposePresentationWatchAsync();
        await DisposeInfiniteObserverAsync();
        await DisposeVirtualWindowAsync();
        await DisposeCellInteractionsAsync();
        _infiniteRef?.Dispose();
        _resizeRef?.Dispose();
        _shortcutsRef?.Dispose();
        _cellInteractionRef?.Dispose();
        await base.DisposeAsync();
    }
}
