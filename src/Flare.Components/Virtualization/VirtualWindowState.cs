using System.Globalization;

namespace Flare.Components;

// Geometry of a scroll-driven virtual window: the rendered item range and the spacer heights above
// and below it. JS reports measured item heights through ApplyGeometry; the state turns them into a
// window that keeps overscan on each side, preserves an append-only replacement of the item set, and
// holds the same window until the measured geometry differs.
internal readonly struct VirtualWindowRange(int start, int end, int total, double beforeHeight, double afterHeight)
{
    public int Start { get; } = start;
    public int End { get; } = end;
    public int Total { get; } = total;
    public double BeforeHeight { get; } = beforeHeight;
    public double AfterHeight { get; } = afterHeight;
}

internal sealed class VirtualWindowState
{
    internal const float InitialViewportHeightEstimate = 800f;
    internal const float FallbackItemSize = 48f;
    private const int InitialVirtualWindowMinVisibleRows = 1;
    private const double GeometryHeightTolerance = 0.01d;

    private int _firstVisible;
    private int _visibleCount;
    private float _rowHeight;

    // Exact geometry reported by JS from measured item heights: the item range and the spacer
    // heights in pixels. When it covers the current item count the rendered window follows it
    // verbatim, so an item's height change no longer re-sizes the whole scroll extent from a
    // window average.
    private bool _hasGeometry;
    private int _geometryTotal;
    private int _start;
    private int _end;
    private double _beforeHeight;
    private double _afterHeight;
    private double _rowEstimate;

    // The window the last render actually emitted, so a geometry callback that matches it needs no
    // second render just to store the range for editing and appends.
    private int _renderedTotal = -1;
    private int _renderedStart;
    private int _renderedEnd;
    private double _renderedBefore;
    private double _renderedAfter;

    internal bool HasGeometry => _hasGeometry;
    internal int GeometryTotal => _geometryTotal;
    internal int Start => _start;
    internal int End => _end;

    internal VirtualWindowRange GetWindow(int total, float itemSize, int overscan, string? heightCss)
    {
        var rowHeight = _rowHeight;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = itemSize;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = FallbackItemSize;
        if (total <= 0)
        {
            // An empty set has no scroll extent to preserve; the next data starts from the top.
            ResetGeometry();
            return new VirtualWindowRange(0, 0, 0, 0d, 0d);
        }

        if (_hasGeometry && _geometryTotal > 0)
        {
            var geometryTotal = _geometryTotal;
            if (total >= geometryTotal)
            {
                var start = Math.Clamp(_start, 0, total - 1);
                var end = Math.Clamp(_end, start + 1, total);
                var before = _beforeHeight > 0d && double.IsFinite(_beforeHeight)
                    ? _beforeHeight
                    : 0d;
                var after = _afterHeight > 0d && double.IsFinite(_afterHeight)
                    ? _afterHeight
                    : 0d;
                if (total > geometryTotal)
                {
                    // Items were appended to the same set: keep the rendered window and extend the
                    // trailing spacer by the estimate JS uses for the new, still unmeasured items.
                    var estimate = RowEstimate(itemSize);
                    after = Math.Max(0d, after + (total - geometryTotal) * estimate);
                    _geometryTotal = total;
                    _afterHeight = after;
                }
                return new VirtualWindowRange(start, end, total, before, after);
            }

            // The set shrank while scrolled: keep the same rendered slice clamped to the new total
            // with estimate-based spacers, so the first frame still covers the viewport until JS
            // reports the new measured window.
            var oldLength = Math.Max(1, _end - _start);
            var clampStart = Math.Min(Math.Max(0, _start), Math.Max(0, total - oldLength));
            var clampEnd = Math.Min(total, clampStart + oldLength);
            var shrinkEstimate = RowEstimate(itemSize);
            return new VirtualWindowRange(clampStart, clampEnd, total,
                clampStart * shrinkEstimate, (total - clampEnd) * shrinkEstimate);
        }

        var visibleCount = _visibleCount > 0
            ? _visibleCount
            : EstimateInitialVisibleRowCount(rowHeight, heightCss);
        return BuildVirtualWindow(total, _firstVisible, visibleCount, overscan, rowHeight);
    }

    internal double RowEstimate(float itemSize)
    {
        if (_rowEstimate > 0d && double.IsFinite(_rowEstimate))
            return _rowEstimate;
        if (_rowHeight > 0f && float.IsFinite(_rowHeight))
            return _rowHeight;
        return itemSize > 0f && float.IsFinite(itemSize) ? itemSize : FallbackItemSize;
    }

    // The window covers the visible items plus overscan on each side that exists: at the top or bottom
    // of the list the missing side is not rendered, so the first paint and the edges stay lean.
    private static VirtualWindowRange BuildVirtualWindow(int total, int firstVisible, int visibleCount, int overscan, float rowHeight)
    {
        var first = Math.Clamp(firstVisible, 0, Math.Max(0, total - 1));
        var visible = Math.Max(1, visibleCount);
        var start = Math.Max(0L, (long)first - overscan);
        var end = Math.Min((long)total, (long)first + visible + overscan);
        return new VirtualWindowRange((int)start, (int)end, total,
            (double)start * rowHeight, (double)(total - end) * rowHeight);
    }

    private static int EstimateInitialVisibleRowCount(float rowHeight, string? heightCss)
    {
        var viewportHeight = InitialViewportHeightEstimate;
        if (TryReadCssLengthPx(heightCss, out var height)) viewportHeight = height;
        if (!(rowHeight > 0f) || !float.IsFinite(rowHeight)) rowHeight = FallbackItemSize;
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

    // An append-only Items replacement keeps the existing items at the same positions and adds
    // items after them. The height cache and the rendered window stay valid, so a streamed list
    // grows without resetting the scroll extent or flashing the first items while scrolled.
    internal static bool IsAppendOnly<T>(IReadOnlyList<T>? previous, IReadOnlyList<T>? current)
    {
        if (previous is null || current is null) return false;
        if (previous.Count <= 0 || current.Count < previous.Count) return false;
        var comparer = EqualityComparer<T>.Default;
        for (var i = 0; i < previous.Count; i++)
        {
            if (!comparer.Equals(previous[i], current[i])) return false;
        }
        return true;
    }

    // The uniform-height scroll contract: JS reports the first visible item, the visible item count
    // and the measured item height. Returns whether the window has to render again.
    internal bool ApplyScroll(int firstVisible, int visibleCount, float rowHeight, int total)
    {
        // The uniform-height entry point replaces any measured geometry until JS reports again.
        _hasGeometry = false;
        var first = Math.Clamp(firstVisible, 0, Math.Max(0, total - 1));
        var visible = Math.Max(1, visibleCount);

        var changed = _firstVisible != first || _visibleCount != visible;
        _firstVisible = first;
        _visibleCount = visible;

        if (float.IsFinite(rowHeight) && rowHeight >= 1f && rowHeight <= 1000f
            && (_rowHeight <= 0f || Math.Abs(_rowHeight - rowHeight) >= 0.25f))
        {
            _rowHeight = rowHeight;
            changed = true;
        }
        return changed;
    }

    // Applies measured geometry from JS. Returns true when the component has to render again.
    internal bool ApplyGeometry(int start, int end, double beforeHeight, double afterHeight, double estimatedRowHeight, int total)
    {
        if (total <= 0) return false;
        if (!double.IsFinite(beforeHeight) || beforeHeight < 0d) beforeHeight = 0d;
        if (!double.IsFinite(afterHeight) || afterHeight < 0d) afterHeight = 0d;
        if (double.IsFinite(estimatedRowHeight) && estimatedRowHeight > 0d)
            _rowEstimate = estimatedRowHeight;
        var clampedStart = Math.Clamp(start, 0, total - 1);
        var clampedEnd = Math.Clamp(end, clampedStart + 1, total);

        if (_hasGeometry && _geometryTotal == total
            && _start == clampedStart && _end == clampedEnd
            && Math.Abs(_beforeHeight - beforeHeight) < GeometryHeightTolerance
            && Math.Abs(_afterHeight - afterHeight) < GeometryHeightTolerance)
            return false;

        var matchesRendered = _renderedTotal == total
            && _renderedStart == clampedStart
            && _renderedEnd == clampedEnd
            && Math.Abs(_renderedBefore - beforeHeight) < 0.05d
            && Math.Abs(_renderedAfter - afterHeight) < 0.05d;
        _hasGeometry = true;
        _geometryTotal = total;
        _start = clampedStart;
        _end = clampedEnd;
        _beforeHeight = beforeHeight;
        _afterHeight = afterHeight;
        return !matchesRendered;
    }

    internal void RecordRendered(VirtualWindowRange window)
    {
        _renderedTotal = window.Total;
        _renderedStart = window.Start;
        _renderedEnd = window.End;
        _renderedBefore = window.BeforeHeight;
        _renderedAfter = window.AfterHeight;
    }

    internal void ResetGeometry()
    {
        _firstVisible = 0;
        _visibleCount = 0;
        _rowHeight = 0f;
        _hasGeometry = false;
        _geometryTotal = 0;
        _start = 0;
        _end = 0;
        _beforeHeight = 0d;
        _afterHeight = 0d;
        _rowEstimate = 0d;
        _renderedTotal = -1;
        _renderedStart = 0;
        _renderedEnd = 0;
        _renderedBefore = 0d;
        _renderedAfter = 0d;
    }
}
