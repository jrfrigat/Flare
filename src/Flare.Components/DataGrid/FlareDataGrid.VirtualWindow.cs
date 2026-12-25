using System.Globalization;
using Microsoft.JSInterop;

namespace Flare.Components;

// Scroll-driven row window for the simple client-side virtual path. Blazor's Virtualize only moves
// its window after an IntersectionObserver callback round-trips through .NET; this window follows the
// scroll position every frame instead, keeping the overscan above and below the visible rows.
public partial class FlareDataGrid<TItem>
{
    // Before the first JS measurement the viewport is estimated: from a plain CSS Height when one is
    // given, otherwise from a typical viewport. The scroll extent lives in the spacer rows, so the
    // initial window only has to cover the visible area (plus overscan) instead of a fixed 200 rows.
    private const float InitialViewportHeightEstimate = 800f;
    private const int InitialVirtualWindowMinVisibleRows = 1;

    private int _virtualWindowFirstVisible;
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

        var visibleCount = _virtualWindowVisibleCount > 0
            ? _virtualWindowVisibleCount
            : EstimateInitialVisibleRowCount(rowHeight);
        return BuildVirtualWindow(total, _virtualWindowFirstVisible, visibleCount, _effectiveOverscanCount, rowHeight);
    }

    // The window covers the visible rows plus overscan on each side that exists: at the top or bottom
    // of the list the missing side is not rendered, so the first paint and the edges stay lean.
    private static VirtualWindow BuildVirtualWindow(int total, int firstVisible, int visibleCount, int overscan, float rowHeight)
    {
        var first = Math.Clamp(firstVisible, 0, Math.Max(0, total - 1));
        var visible = Math.Max(1, visibleCount);
        var start = Math.Max(0L, (long)first - overscan);
        var end = Math.Min((long)total, (long)first + visible + overscan);
        return new VirtualWindow((int)start, (int)end, total, rowHeight);
    }

    private int EstimateInitialVisibleRowCount(float rowHeight)
    {
        var viewportHeight = InitialViewportHeightEstimate;
        if (TryReadCssLengthPx(_effectiveHeight, out var height)) viewportHeight = height;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = FallbackVirtualItemSize;
        var rows = Math.Ceiling((double)viewportHeight / rowHeight);
        if (rows < InitialVirtualWindowMinVisibleRows) rows = InitialVirtualWindowMinVisibleRows;
        return rows >= int.MaxValue ? int.MaxValue : (int)rows;
    }

    private static bool TryReadCssLengthPx(string? css, out float pixels)
    {
        pixels = 0f;
        if (string.IsNullOrWhiteSpace(css)) return false;
        var text = css.AsSpan().Trim();
        var scale = 1d;
        if (text.EndsWith("px", StringComparison.OrdinalIgnoreCase))
        {
            text = text[..^2].Trim();
        }
        else if (text.EndsWith("rem", StringComparison.OrdinalIgnoreCase)
                 || text.EndsWith("em", StringComparison.OrdinalIgnoreCase))
        {
            text = text[..^3].Trim();
            scale = 16d;
        }
        else
        {
            return false;
        }

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            || !(value > 0) || !double.IsFinite(value))
            return false;
        var px = value * scale;
        if (!(px > 0) || px > float.MaxValue) return false;
        pixels = (float)px;
        return true;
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
        var first = Math.Clamp(firstVisible, 0, Math.Max(0, total - 1));
        var visible = Math.Max(1, visibleCount);

        var changed = _virtualWindowFirstVisible != first || _virtualWindowVisibleCount != visible;
        _virtualWindowFirstVisible = first;
        _virtualWindowVisibleCount = visible;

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
        _virtualWindowFirstVisible = 0;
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
