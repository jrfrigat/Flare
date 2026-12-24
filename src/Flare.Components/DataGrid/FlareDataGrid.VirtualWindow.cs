using Microsoft.JSInterop;

namespace Flare.Components;

// Scroll-driven row window for the simple client-side virtual path. Blazor's Virtualize only moves
// its window after an IntersectionObserver callback round-trips through .NET; this window follows the
// scroll position every frame instead, keeping the overscan above and below the visible rows.
public partial class FlareDataGrid<TItem>
{
    private const int InitialVirtualWindowMinRows = 200;

    private int _virtualWindowStart;
    private int _virtualWindowCapacity;
    private int _virtualWindowVisibleCount;
    private float _virtualRowHeight;
    private float _virtualWindowItemSize;
    private bool _virtualWindowAttached;
    private DotNetObjectReference<FlareDataGrid<TItem>>? _virtualWindowRef;

    // The final simple branch of the body: every other branch (banded composite, grouping, infinite,
    // provider, row detail) keeps Blazor's Virtualize.
    private bool _useScrollWindow => _shouldVirtualize
        && !_hasBandedComposite
        && _effectiveGroups.Count == 0
        && !_infiniteMode
        && _provider is null
        && RowDetailTemplate is null;

    private int InitialVirtualWindowCapacity
    {
        get
        {
            var capacity = 2L * _effectiveOverscanCount + 1;
            return capacity <= InitialVirtualWindowMinRows
                ? InitialVirtualWindowMinRows
                : capacity > int.MaxValue ? int.MaxValue : (int)capacity;
        }
    }

    private readonly struct VirtualWindow(int start, int end, int total, float rowHeight)
    {
        public int Start { get; } = start;
        public int End { get; } = end;
        public int Total { get; } = total;
        public float RowHeight { get; } = rowHeight;
    }

    private VirtualWindow GetVirtualWindow()
    {
        var total = _pageItems.Count;
        var rowHeight = _virtualRowHeight;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = _effectiveVirtualItemSize;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = FallbackVirtualItemSize;
        if (total <= 0) return new VirtualWindow(0, 0, 0, rowHeight);

        var capacity = _virtualWindowVisibleCount > 0
            ? VirtualWindowCapacity(total, _virtualWindowVisibleCount, _effectiveOverscanCount)
            : InitialVirtualWindowCapacity;
        if (capacity > total) capacity = total;
        if (capacity < 1) capacity = 1;
        var start = Math.Clamp(_virtualWindowStart, 0, total - capacity);
        return new VirtualWindow(start, start + capacity, total, rowHeight);
    }

    private static int VirtualWindowCapacity(int total, int visibleCount, int overscan)
    {
        var desired = Math.Max(1L, visibleCount) + 2L * overscan;
        return (int)Math.Min(total, Math.Min(int.MaxValue, desired));
    }

    private static string VirtualSpacerHeight(int rowCount, float rowHeight)
        => FormattableString.Invariant($"height:{(double)rowCount * rowHeight:0.##}px");

    /// <summary>Invoked from JS when the window's scroll position, visible row count or measured row
    /// height changes; shifts the rendered window to keep the overscan above and below.</summary>
    /// <param name="firstVisible">Index of the first row at the top of the viewport.</param>
    /// <param name="visibleCount">Number of rows the viewport can show, with a one-row margin.</param>
    /// <param name="rowHeight">Measured row height in pixels.</param>
    [JSInvokable]
    public Task OnVirtualWindowScroll(int firstVisible, int visibleCount, float rowHeight) => InvokeAsync(() =>
    {
        if (!_useScrollWindow) return;
        var total = _pageItems.Count;
        var overscan = _effectiveOverscanCount;
        var capacity = VirtualWindowCapacity(total, visibleCount, overscan);
        var maxStart = Math.Max(0, total - capacity);
        var start = (int)Math.Clamp((long)firstVisible - overscan, 0, maxStart);

        var changed = _virtualWindowStart != start || _virtualWindowCapacity != capacity;
        _virtualWindowStart = start;
        _virtualWindowCapacity = capacity;
        _virtualWindowVisibleCount = visibleCount;

        if (float.IsFinite(rowHeight) && rowHeight >= 1f && rowHeight <= 1000f
            && (_virtualRowHeight <= 0f || Math.Abs(_virtualRowHeight - rowHeight) >= 0.25f))
        {
            _virtualRowHeight = rowHeight;
            changed = true;
        }
        if (changed) StateHasChanged();
    });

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
                    await Grid.InitVirtualWindowAsync(_wrapperRef, _virtualWindowRef, itemSize);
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
                    await Grid.UpdateVirtualWindowItemSizeAsync(_wrapperRef, itemSize);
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

    private async Task DetachVirtualWindowAsync()
    {
        try { await Grid.DisposeVirtualWindowAsync(_wrapperRef); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        _virtualWindowAttached = false;
        _virtualWindowItemSize = 0f;
        _virtualWindowStart = 0;
        _virtualWindowCapacity = 0;
        _virtualWindowVisibleCount = 0;
        _virtualRowHeight = 0f;
    }

    private async Task DisposeVirtualWindowAsync()
    {
        if (_virtualWindowAttached) await DetachVirtualWindowAsync();
        _virtualWindowRef?.Dispose();
        _virtualWindowRef = null;
    }
}
