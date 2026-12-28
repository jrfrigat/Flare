using Microsoft.JSInterop;

namespace Flare.Components;

// DataGrid's measured scroll-driven row window: the shared VirtualWindowState holds the window
// geometry, and the shared virtual window JS engine (attached through IVirtualWindowJsService)
// measures the rows and follows the scroll position every frame. This file keeps the grid-specific
// pieces: when the window applies, data revisions for the height cache, and the JS lifecycle.
public partial class FlareDataGrid<TItem>
{
    private readonly VirtualWindowState _virtualWindow = new();
    private float _virtualWindowItemSize;
    private bool _virtualWindowAttached;
    private DotNetObjectReference<FlareDataGrid<TItem>>? _virtualWindowRef;

    // Bumped whenever the row set changes (sort, filter, page, data or column refresh), so the JS
    // height cache knows its measured rows belong to another set and has to be rebuilt.
    private int _dataRevision;

    // The final simple branch of the body: every other branch (banded composite, grouping, infinite,
    // provider, row detail) keeps Blazor's Virtualize, and so does the simple branch when the caller
    // forces the fixed-item virtualizer through VirtualMode.
    private bool _useScrollWindow => _shouldVirtualize
        && VirtualMode != DataGridVirtualizationMode.Virtualize
        && !_hasBandedComposite
        && _effectiveGroups.Count == 0
        && !_infiniteMode
        && _provider is null
        && RowDetailTemplate is null;

    private VirtualWindowRange GetVirtualWindow()
        => _virtualWindow.GetWindow(_pageItems.Count, _effectiveVirtualItemSize, _effectiveOverscanCount, _effectiveHeight);

    // An append-only Items replacement keeps the existing rows at the same positions and adds rows
    // after them. The height cache and the rendered window stay valid, so a streamed result grows
    // without resetting the scroll extent or flashing the first rows while the user is scrolled.
    private bool IsVirtualWindowAppendOnly(IEnumerable<TItem>? previous, IEnumerable<TItem>? current)
    {
        if (_provider is not null || !_useScrollWindow || !_virtualWindow.HasGeometry || _paged) return false;
        if (_sortStack.Count > 0 || _filters.Count > 0 || _typedFilters.Count > 0) return false;
        if (_advancedTree is { IsEmpty: false } || QuickFilter is not null || !string.IsNullOrEmpty(_quickFilterText)) return false;
        if (previous is not IReadOnlyList<TItem> before || current is not IReadOnlyList<TItem> after) return false;
        return VirtualWindowState.IsAppendOnly(before, after);
    }

    private static string VirtualSpacerHeight(double height)
    {
        if (!double.IsFinite(height) || height <= 0d) height = 0d;
        return FormattableString.Invariant($"height:{height:0.##}px");
    }

    /// <summary>Invoked from JS when the scroll position, visible row count or measured row height
    /// changes in the uniform-height window; shifts the rendered window to keep the overscan above and
    /// below. JS reports exact measured geometry through <see cref="OnVirtualWindowGeometry"/>;
    /// this entry point keeps the uniform-height contract available to direct callers.</summary>
    /// <param name="firstVisible">Index of the first row at the top of the viewport.</param>
    /// <param name="visibleCount">Number of rows the viewport can show, with a one-row margin.</param>
    /// <param name="rowHeight">Row height in pixels, applied to every spacer row.</param>
    [JSInvokable]
    public Task OnVirtualWindowScroll(int firstVisible, int visibleCount, float rowHeight) => InvokeAsync(() =>
    {
        if (!_useScrollWindow) return;
        if (_virtualWindow.ApplyScroll(firstVisible, visibleCount, rowHeight, _pageItems.Count))
            StateHasChanged();
    });

    /// <summary>Invoked from JS with the row window and spacer heights computed from the measured
    /// heights of the rows, so rows of different heights keep stable positions while scrolling.</summary>
    /// <param name="start">Index of the first row to render.</param>
    /// <param name="end">Exclusive index of the last row to render.</param>
    /// <param name="beforeHeight">Height in pixels of the spacer row above the window.</param>
    /// <param name="afterHeight">Height in pixels of the spacer row below the window.</param>
    /// <param name="estimatedRowHeight">Current height estimate in pixels for rows not measured yet.</param>
    [JSInvokable]
    public Task OnVirtualWindowGeometry(int start, int end, double beforeHeight, double afterHeight, double estimatedRowHeight) => InvokeAsync(() =>
    {
        if (!_useScrollWindow) return;
        if (_virtualWindow.ApplyGeometry(start, end, beforeHeight, afterHeight, estimatedRowHeight, _pageItems.Count))
            StateHasChanged();
    });

    private void RecordRenderedVirtualWindow(VirtualWindowRange window) => _virtualWindow.RecordRendered(window);

    private async Task SyncVirtualWindowAsync()
    {
        if (_useScrollWindow)
        {
            var itemSize = _effectiveVirtualItemSize;
            if (!_virtualWindowAttached)
            {
                _virtualWindowRef ??= DotNetObjectReference.Create(this);
                try
                {
                    await VirtualWindow.InitAsync(_wrapperRef, _virtualWindowRef, itemSize);
                    _virtualWindowAttached = true;
                    _virtualWindowItemSize = itemSize;
                }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
            else if (!float.IsFinite(itemSize) || Math.Abs(_virtualWindowItemSize - itemSize) > 0.01f)
            {
                try
                {
                    await VirtualWindow.UpdateItemSizeAsync(_wrapperRef, itemSize);
                    _virtualWindowItemSize = itemSize;
                }
                catch (InvalidOperationException) { }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
        }
        else if (_virtualWindowAttached)
        {
            await DetachVirtualWindowAsync();
        }
    }

    private void ResetVirtualWindowGeometry() => _virtualWindow.ResetGeometry();

    private async Task DetachVirtualWindowAsync()
    {
        try { await VirtualWindow.DisposeAsync(_wrapperRef); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        _virtualWindowAttached = false;
        _virtualWindowItemSize = 0f;
        ResetVirtualWindowGeometry();
    }

    private async Task DisposeVirtualWindowAsync()
    {
        if (_virtualWindowAttached) await DetachVirtualWindowAsync();
        _virtualWindowRef?.Dispose();
        _virtualWindowRef = null;
    }
}
