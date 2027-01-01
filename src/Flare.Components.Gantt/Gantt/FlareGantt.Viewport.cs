using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Components.Gantt;
using Flare.Components.Gantt.Services;

namespace Flare.Components;

// Viewport, visible-window projection, axis captions and coordinate mapping for FlareGantt.
public partial class FlareGantt
{
    private void EnsureVisible()
    {
        var key = _drawn is { } drawn ? (drawn.From, drawn.To) : ((double From, double To)?)null;
        var unitWidth = EffectiveUnitWidth;
        if (key == _visibleKey &&
            unitWidth == _visibleUnitWidth &&
            Virtual == _visibleVirtualize &&
            ReferenceEquals(_ticks, _visibleTicksSource) &&
            ReferenceEquals(_major, _visibleMajorSource) &&
            ReferenceEquals(NonWorkingSpans, _visibleNonWorkingSource) &&
            ReferenceEquals(Regions, _visibleRegionsSource) &&
            ReferenceEquals(Markers, _visibleMarkersSource))
        {
            return;
        }

        _visibleKey = key;
        _visibleUnitWidth = unitWidth;
        _visibleVirtualize = Virtual;
        _visibleTicksSource = _ticks;
        _visibleMajorSource = _major;
        _visibleNonWorkingSource = NonWorkingSpans;
        _visibleRegionsSource = Regions;
        _visibleMarkersSource = Markers;
        _visibleTicks = FilterVisible(_ticks);
        _visibleMajor = FilterVisible(_major);
        _visibleNonWorking = FilterVisibleSpans(NonWorkingSpans);
        _visibleCaptions = AxisCaptionsCore().ToList();
        VisibleRebuilds++;
    }

    private IReadOnlyList<GanttTick> FilterVisible(IReadOnlyList<GanttTick> ticks)
    {
        var visible = new List<GanttTick>(ticks.Count);
        foreach (var tick in ticks)
            if (InView(tick)) visible.Add(tick);
        return visible;
    }

    private IReadOnlyList<GanttSpan> FilterVisibleSpans(IReadOnlyList<GanttSpan> spans)
    {
        var visible = new List<GanttSpan>(spans.Count);
        foreach (var span in spans)
            if (InView(span)) visible.Add(span);
        return visible;
    }

    /// <summary>Horizontal position of <paramref name="moment"/> in pixels.</summary>
    public double X(DateTime moment) => Axis.Offset(moment) * EffectiveUnitWidth;

    /// <summary>The moment at <paramref name="x"/> pixels.</summary>
    public DateTime At(double x) => Axis.At(x / EffectiveUnitWidth);

    /// <summary>Scrolls the axis so that <paramref name="moment"/> sits at the left edge of the time area.</summary>
    public async Task ScrollTo(DateTime moment)
    {
        // An endless axis first grows to the moment; the scroll follows once the longer axis is drawn.
        if (Endless && (moment < Range.Start || moment >= Range.End))
        {
            var reach = Math.Max(1, Math.Ceiling(2 * (_view?.Width ?? _available) / EffectiveUnitWidth));
            var probe = new GanttAxis(new GanttSpan(Min(Range.Start, moment), Max(Range.End, moment.AddTicks(1))), Scale, Culture ?? FormattingCulture);
            _pendingScroll = moment;
            await Request(new GanttSpan(Min(Range.Start, probe.UnitOf(moment).Start), Max(Range.End, probe.UnitOf(probe.At(probe.Offset(moment) + reach)).End)));
            return;
        }
        if (_browser is null) { _pendingScroll = moment; return; }
        await _browser.ScrollToAsync(X(moment));
    }

    /// <summary>
    /// The row and axis unit of a drop on a panel's <c>DropGroup</c>: the row comes from the zone, the unit from where
    /// the pointer was released. Also reads a target already written as <see cref="GanttDropTarget"/>. Null for any
    /// other target, or when the pointer position is unknown.
    /// </summary>
    public async Task<GanttDropTarget?> ResolveDrop(string? targetId)
    {
        if (GanttDropTarget.TryParse(targetId, out var direct)) return direct;
        if (!GanttRowDropTarget.TryParse(targetId, out var row) || _browser is null) return null;
        return await _browser.PointerXAsync() is { } x ? UnitAt(row!.RowKey, x) : null;
    }

    /// <summary>The drop target for <paramref name="rowKey"/> at <paramref name="x"/> pixels into the time area.</summary>
    internal GanttDropTarget? UnitAt(string rowKey, double x)
    {
        var moment = At(x);
        return Axis.Ticks().FirstOrDefault(t => t.Span.Start <= moment && moment < t.Span.End) is { } tick
            ? new GanttDropTarget(rowKey, tick.Span)
            : null;
    }

    /// <summary>Visible width of the time area reported by the browser.</summary>
    [JSInvokable]
    public void Viewport(double width, double side)
    {
        // The row-header column may not take more than the chart: pages ask for 22rem (352px), while on a phone the
        // whole chart is about 284px, so the axis started off screen. The cap is the one the drag in gantt.js uses
        // (70% of the width and no less than MinSidePixels), so both paths behave alike.
        var before = SideEffectivePixels;
        _box = width;
        // A resize of the chart changes the column's cap even when the unit width stayed the same: without a
        // re-render the new cap would reach the markup only with the next recalculation. The effective width is
        // compared, not the style string, or a re-render would happen where nothing visible changed.
        var resized = SideEffectivePixels != before;
        var available = Math.Max(0, width - side - 1);
        if (Math.Abs(available - _available) < 0.5)
        {
            if (resized) StateHasChanged();
            return;
        }
        var beforeUnit = EffectiveUnitWidth;
        _available = available;
        if (Endless) _ = Grow(_view?.Left ?? 0, available);
        // Re-rendering the whole axis and every panel is expensive: only when the unit width really changed.
        if (EffectiveUnitWidth == beforeUnit)
        {
            if (resized) StateHasChanged();
            return;
        }
        StateHasChanged();
        Refresh();
    }

    /// <summary>
    /// What part of each panel's body is on screen, in pixels from the body's top, reported by the browser while it
    /// scrolls; only panels whose drawn rows no longer cover it are redrawn.
    /// </summary>
    [JSInvokable]
    public void Visible(string[] panels, double[] from, double[] to)
    {
        for (var i = 0; i < panels.Length && i < from.Length && i < to.Length; i++)
        {
            _visible[panels[i]] = (from[i], to[i]);
            foreach (var panel in _panels.ToArray())
                if (panel.Id == panels[i] && panel.Uncovered(from[i], to[i])) panel.RefreshViewport();
        }
    }

    /// <summary>
    /// The visible part of the time area, in pixels from its start, reported while the axis scrolls. A virtualized chart
    /// draws columns one screen either side of it and redraws only when the view leaves the inner half of that margin;
    /// an endless axis grows when the view comes within a screen of an edge.
    /// </summary>
    [JSInvokable]
    public async Task Horizontal(double left, double width)
    {
        _view = (left, width);
        if (Virtual && width > 0 && (_drawn is not { } drawn || left < drawn.From + width / 2 || left + width > drawn.To - width / 2))
        {
            _drawn = (left - width, left + 2 * width);
            // Scrolling changes what is drawn within the axis and panels, not their parameters.
            _scaleRegion?.Refresh();
            foreach (var panel in _panels.ToArray()) panel.RefreshViewport();
        }
        if (Endless) await Grow(left, width);
    }

    private RenderFragment RenderScale(RenderFragment content) => builder =>
    {
        builder.OpenComponent<GanttScaleRegion>(0);
        builder.AddAttribute(1, nameof(GanttScaleRegion.ChildContent), content);
        builder.AddComponentReferenceCapture(2, instance => _scaleRegion = (GanttScaleRegion)instance);
        builder.CloseComponent();
    };

    /// <summary>True when the stretch from <paramref name="left"/> to <paramref name="right"/> pixels is among the drawn columns.</summary>
    internal bool InView(double left, double right) => !Virtual
        || (_drawn is { } drawn && right > drawn.From && left < drawn.To);

    /// <summary>True when the header cell <paramref name="tick"/> is among the drawn columns.</summary>
    internal bool InView(GanttTick tick) => InView(tick.Offset * EffectiveUnitWidth, (tick.Offset + tick.Width) * EffectiveUnitWidth);

    /// <summary>True when <paramref name="span"/> is among the drawn columns.</summary>
    internal bool InView(GanttSpan span) => InView(X(span.Start), X(span.End));

    // Captions moved to the axis header. Only chart-level items qualify: a panel-level item has no axis of its
    // own, so its caption stays inside the panel.
    private IEnumerable<GanttAxisCaption> AxisCaptionsCore()
    {
        foreach (var region in Regions ?? [])
        {
            if (region.LabelPlacement != GanttLabelPlacement.AxisHeader || string.IsNullOrEmpty(region.Label)) continue;
            if (!InView(region.Span)) continue;
            var left = X(region.Span.Start);
            yield return new GanttAxisCaption(region.Kind, region.Label, true, left, Math.Max(0, X(region.Span.End) - left));
        }
        foreach (var marker in Markers ?? [])
        {
            if (marker.LabelPlacement != GanttLabelPlacement.AxisHeader || string.IsNullOrEmpty(marker.Label)) continue;
            var at = X(marker.At);
            if (!InView(at, at)) continue;
            yield return new GanttAxisCaption(marker.Kind, marker.Label, false, at, 0);
        }
    }

    private static string AxisCaptionClass(GanttAxisCaption caption) => caption.IsRegion
        ? $"{Css.Classes.Gantt.AxisCaption} {Css.Classes.Gantt.Kind(caption.Kind)} {Css.Classes.Gantt.AxisCaptionRegion}"
        : $"{Css.Classes.Gantt.AxisCaption} {Css.Classes.Gantt.Kind(caption.Kind)}";

    private static string AxisCaptionStyle(GanttAxisCaption caption) => caption.IsRegion
        ? $"left:{GanttFormat.Px(caption.Left)};width:{GanttFormat.Px(caption.Width)}"
        : $"left:{GanttFormat.Px(caption.Left)}";

    private readonly record struct GanttAxisCaption(string Kind, string Label, bool IsRegion, double Left, double Width);

    // Grows an endless axis by three screens on the side the view is near; one request at a time.
    private Task Grow(double left, double width)
    {
        if (_requested is not null || width <= 0) return Task.CompletedTask;
        var chunk = Math.Max(1, Math.Ceiling(3 * width / EffectiveUnitWidth));
        var start = left < width ? Axis.UnitOf(Axis.At(-chunk)).Start : Range.Start;
        var end = left + 2 * width > Width ? Axis.UnitOf(Axis.At(Axis.Units + chunk - 0.5)).End : Range.End;
        return start == Range.Start && end == Range.End ? Task.CompletedTask : Request(new GanttSpan(start, end));
    }

    private async Task Request(GanttSpan range)
    {
        _requested = range;
        await RangeChanged.InvokeAsync(range);
    }

    private static DateTime Min(DateTime a, DateTime b) => a < b ? a : b;

    private static DateTime Max(DateTime a, DateTime b) => a > b ? a : b;

    /// <summary>The visible part of panel <paramref name="id"/>'s body, or null before the browser has told.</summary>
    internal (double From, double To)? VisibleOf(string id) => _visible.TryGetValue(id, out var window) ? window : null;

    // The row-header width the separator settled on, as a CSS length in pixels.
    private async Task SideChanged(string width)
    {
        _side = width;
        await SideWidthChanged.InvokeAsync(_side);
    }

    private static string Pixels(double value) => Math.Round(value).ToString(CultureInfo.InvariantCulture) + "px";

    /// <summary>Current row-header width in pixels: the value the user set, or <see cref="SideWidth"/>.</summary>
    private double SidePixels => ParseLength(_side) ?? ParseLength(SideWidth) ?? 256;

    /// <summary>Widest the row-header column may get: 70% of the chart, so the axis stays on screen beside it.</summary>
    private double MaxSidePixels => double.IsInfinity(SideCap) ? DefaultMaxSidePixels : Math.Round(SideCap);

    // px and rem are what a device setting delivers; aria values and the step need the width in pixels.
    private static double? ParseLength(string? length)
    {
        if (string.IsNullOrWhiteSpace(length)) return null;
        var value = length.Trim();
        if (value.EndsWith("rem", StringComparison.OrdinalIgnoreCase))
            return double.TryParse(value[..^3], NumberStyles.Float, CultureInfo.InvariantCulture, out var rem) ? rem * 16 : null;
        if (value.EndsWith("px", StringComparison.OrdinalIgnoreCase))
            return double.TryParse(value[..^2], NumberStyles.Float, CultureInfo.InvariantCulture, out var px) ? px : null;
        return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var plain) ? plain : null;
    }
}
