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
    private const double GeometryHeightTolerance = 0.01d;

    private int _virtualWindowFirstVisible;
    private int _virtualWindowVisibleCount;
    private float _virtualRowHeight;
    private float _virtualWindowItemSize;
    private bool _virtualWindowAttached;
    private DotNetObjectReference<FlareDataGrid<TItem>>? _virtualWindowRef;

    // Exact geometry reported by JS from measured row heights: the row range and the spacer heights
    // in pixels. When it covers the current row count the rendered window follows it verbatim, so a
    // row's height changes no longer re-sizes the whole scroll extent from a window average.
    private bool _virtualWindowHasGeometry;
    private int _virtualWindowGeometryTotal;
    private int _virtualWindowStart;
    private int _virtualWindowEnd;
    private double _virtualWindowBeforeHeight;
    private double _virtualWindowAfterHeight;
    private double _virtualWindowRowEstimate;

    // The window the last render actually emitted, so a geometry callback that matches it needs no
    // second render just to store the range for editing and appends.
    private int _renderedVirtualWindowTotal = -1;
    private int _renderedVirtualWindowStart;
    private int _renderedVirtualWindowEnd;
    private double _renderedVirtualWindowBefore;
    private double _renderedVirtualWindowAfter;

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

    private readonly struct VirtualWindow(int start, int end, int total, double beforeHeight, double afterHeight)
    {
        public int Start { get; } = start;
        public int End { get; } = end;
        public int Total { get; } = total;
        public double BeforeHeight { get; } = beforeHeight;
        public double AfterHeight { get; } = afterHeight;
    }

    private VirtualWindow GetVirtualWindow()
    {
        var total = _pageItems.Count;
        var rowHeight = _virtualRowHeight;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = _effectiveVirtualItemSize;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = FallbackVirtualItemSize;
        if (total <= 0)
        {
            // An empty set has no scroll extent to preserve; the next data starts from the top.
            ResetVirtualWindowGeometry();
            return new VirtualWindow(0, 0, 0, 0d, 0d);
        }

        if (_virtualWindowHasGeometry && _virtualWindowGeometryTotal > 0)
        {
            var geometryTotal = _virtualWindowGeometryTotal;
            if (total >= geometryTotal)
            {
                var start = Math.Clamp(_virtualWindowStart, 0, total - 1);
                var end = Math.Clamp(_virtualWindowEnd, start + 1, total);
                var before = _virtualWindowBeforeHeight > 0d && double.IsFinite(_virtualWindowBeforeHeight)
                    ? _virtualWindowBeforeHeight
                    : 0d;
                var after = _virtualWindowAfterHeight > 0d && double.IsFinite(_virtualWindowAfterHeight)
                    ? _virtualWindowAfterHeight
                    : 0d;
                if (total > geometryTotal)
                {
                    // Rows were appended to the same set: keep the rendered window and extend the
                    // trailing spacer by the estimate JS uses for the new, still unmeasured rows.
                    var estimate = VirtualWindowRowEstimate();
                    after = Math.Max(0d, after + (total - geometryTotal) * estimate);
                    _virtualWindowGeometryTotal = total;
                    _virtualWindowAfterHeight = after;
                }
                return new VirtualWindow(start, end, total, before, after);
            }

            // The set shrank while scrolled: keep the same rendered slice clamped to the new total
            // with estimate-based spacers, so the first frame still covers the viewport until JS
            // reports the new measured window.
            var oldLength = Math.Max(1, _virtualWindowEnd - _virtualWindowStart);
            var clampStart = Math.Min(Math.Max(0, _virtualWindowStart), Math.Max(0, total - oldLength));
            var clampEnd = Math.Min(total, clampStart + oldLength);
            var shrinkEstimate = VirtualWindowRowEstimate();
            return new VirtualWindow(clampStart, clampEnd, total,
                clampStart * shrinkEstimate, (total - clampEnd) * shrinkEstimate);
        }

        var visibleCount = _virtualWindowVisibleCount > 0
            ? _virtualWindowVisibleCount
            : EstimateInitialVisibleRowCount(rowHeight);
        return BuildVirtualWindow(total, _virtualWindowFirstVisible, visibleCount, _effectiveOverscanCount, rowHeight);
    }

    private double VirtualWindowRowEstimate()
    {
        if (_virtualWindowRowEstimate > 0d && double.IsFinite(_virtualWindowRowEstimate))
            return _virtualWindowRowEstimate;
        if (_virtualRowHeight > 0f && float.IsFinite(_virtualRowHeight))
            return _virtualRowHeight;
        var size = _effectiveVirtualItemSize;
        return size > 0f && float.IsFinite(size) ? size : FallbackVirtualItemSize;
    }

    // An append-only Items replacement keeps the existing rows at the same positions and adds rows
    // after them. The height cache and the rendered window stay valid, so a streamed result grows
    // without resetting the scroll extent or flashing the first rows while the user is scrolled.
    private bool IsVirtualWindowAppendOnly(IEnumerable<TItem>? previous, IEnumerable<TItem>? current)
    {
        if (_provider is not null || !_useScrollWindow || !_virtualWindowHasGeometry || _paged) return false;
        if (_sortStack.Count > 0 || _filters.Count > 0 || _typedFilters.Count > 0) return false;
        if (_advancedTree is { IsEmpty: false } || QuickFilter is not null || !string.IsNullOrEmpty(_quickFilterText)) return false;
        if (previous is not IReadOnlyList<TItem> before || current is not IReadOnlyList<TItem> after) return false;
        if (before.Count <= 0 || after.Count < before.Count) return false;
        var comparer = EqualityComparer<TItem>.Default;
        for (var i = 0; i < before.Count; i++)
        {
            if (!comparer.Equals(before[i], after[i])) return false;
        }
        return true;
    }

    // The window covers the visible rows plus overscan on each side that exists: at the top or bottom
    // of the list the missing side is not rendered, so the first paint and the edges stay lean.
    private static VirtualWindow BuildVirtualWindow(int total, int firstVisible, int visibleCount, int overscan, float rowHeight)
    {
        var first = Math.Clamp(firstVisible, 0, Math.Max(0, total - 1));
        var visible = Math.Max(1, visibleCount);
        var start = Math.Max(0L, (long)first - overscan);
        var end = Math.Min((long)total, (long)first + visible + overscan);
        return new VirtualWindow((int)start, (int)end, total,
            (double)start * rowHeight, (double)(total - end) * rowHeight);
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

    private static string VirtualSpacerHeight(double height)
    {
        if (!double.IsFinite(height) || height <= 0d) height = 0d;
        return FormattableString.Invariant($"height:{height:0.##}px");
    }

    /// <summary>Invoked from JS when the scroll position, visible row count or measured row height
    /// changes in the uniform-height window; shifts the rendered window to keep the overscan above and
    /// below. JS now reports exact measured geometry through <see cref="OnVirtualWindowGeometry"/>;
    /// this entry point keeps the uniform-height contract available to direct callers.</summary>
    /// <param name="firstVisible">Index of the first row at the top of the viewport.</param>
    /// <param name="visibleCount">Number of rows the viewport can show, with a one-row margin.</param>
    /// <param name="rowHeight">Row height in pixels, applied to every spacer row.</param>
    [JSInvokable]
    public Task OnVirtualWindowScroll(int firstVisible, int visibleCount, float rowHeight) => InvokeAsync(() =>
    {
        if (!_useScrollWindow) return;
        // The uniform-height entry point replaces any measured geometry until JS reports again.
        _virtualWindowHasGeometry = false;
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
        var total = _pageItems.Count;
        if (total <= 0) return;
        if (!double.IsFinite(beforeHeight) || beforeHeight < 0d) beforeHeight = 0d;
        if (!double.IsFinite(afterHeight) || afterHeight < 0d) afterHeight = 0d;
        if (double.IsFinite(estimatedRowHeight) && estimatedRowHeight > 0d)
            _virtualWindowRowEstimate = estimatedRowHeight;
        var clampedStart = Math.Clamp(start, 0, total - 1);
        var clampedEnd = Math.Clamp(end, clampedStart + 1, total);

        if (_virtualWindowHasGeometry && _virtualWindowGeometryTotal == total
            && _virtualWindowStart == clampedStart && _virtualWindowEnd == clampedEnd
            && Math.Abs(_virtualWindowBeforeHeight - beforeHeight) < GeometryHeightTolerance
            && Math.Abs(_virtualWindowAfterHeight - afterHeight) < GeometryHeightTolerance)
            return;

        var matchesRendered = _renderedVirtualWindowTotal == total
            && _renderedVirtualWindowStart == clampedStart
            && _renderedVirtualWindowEnd == clampedEnd
            && Math.Abs(_renderedVirtualWindowBefore - beforeHeight) < 0.05d
            && Math.Abs(_renderedVirtualWindowAfter - afterHeight) < 0.05d;
        _virtualWindowHasGeometry = true;
        _virtualWindowGeometryTotal = total;
        _virtualWindowStart = clampedStart;
        _virtualWindowEnd = clampedEnd;
        _virtualWindowBeforeHeight = beforeHeight;
        _virtualWindowAfterHeight = afterHeight;
        if (!matchesRendered) StateHasChanged();
    });

    private void RecordRenderedVirtualWindow(VirtualWindow window)
    {
        _renderedVirtualWindowTotal = window.Total;
        _renderedVirtualWindowStart = window.Start;
        _renderedVirtualWindowEnd = window.End;
        _renderedVirtualWindowBefore = window.BeforeHeight;
        _renderedVirtualWindowAfter = window.AfterHeight;
    }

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

    private void ResetVirtualWindowGeometry()
    {
        _virtualWindowFirstVisible = 0;
        _virtualWindowVisibleCount = 0;
        _virtualRowHeight = 0f;
        _virtualWindowHasGeometry = false;
        _virtualWindowGeometryTotal = 0;
        _virtualWindowStart = 0;
        _virtualWindowEnd = 0;
        _virtualWindowBeforeHeight = 0d;
        _virtualWindowAfterHeight = 0d;
        _virtualWindowRowEstimate = 0d;
        _renderedVirtualWindowTotal = -1;
        _renderedVirtualWindowStart = 0;
        _renderedVirtualWindowEnd = 0;
        _renderedVirtualWindowBefore = 0d;
        _renderedVirtualWindowAfter = 0d;
    }

    private async Task DetachVirtualWindowAsync()
    {
        try { await Grid.DisposeVirtualWindowAsync(_wrapperRef); }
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
