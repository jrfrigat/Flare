using Flare.Components.Gantt;

namespace Flare.Components;

// Row-layout cache: input snapshots, row and bar building, geometry.
public partial class FlareGanttPanel<TRow, TItem>
{
    /// <summary>Number of full row-layout rebuilds. Internal diagnostic for performance tests.</summary>
    internal int LayoutBuilds { get; private set; }

    private List<GanttRegion> _panelRegions = [];
    private List<GanttMarker> _panelMarkers = [];
    private double _height;

    // Snapshot of the inputs the last BuildLayout read: a render whose parameters and axis geometry
    // match it reuses the layout instead of rebuilding every row.
    private FlareGantt? _inGantt;
    private Func<TRow, string>? _inRowKey;
    private Func<TRow, IEnumerable<TRow>?>? _inRowChildren;
    private bool _inExpandedByDefault;
    private bool _inRollupParents;
    private string? _inSummaryKind;
    private Func<TItem, string>? _inItemKey;
    private Func<TItem, string>? _inItemRow;
    private Func<TItem, GanttSpan?>? _inItemSpan;
    private Func<TItem, string?>? _inItemKind;
    private Func<TItem, string?>? _inItemLabel;
    private Func<TItem, IEnumerable<GanttSegment>?>? _inItemSegments;
    private Func<TItem, double?>? _inItemProgress;
    private IEnumerable<GanttChange>? _inSuggested;
    private IEnumerable<GanttCell>? _inCells;
    private IEnumerable<GanttRegion>? _inRegions;
    private IEnumerable<GanttMarker>? _inMarkers;
    private IEnumerable<GanttLink>? _inLinks;
    private bool _inShowCriticalPath;
    private GanttAxis? _inAxis;
    private double _inUnitWidth;
    private double _inRowHeight;
    private double _inBarInset;
    private bool _inItemsActive;

    // Element snapshots of the enumerable inputs: a render whose collections keep the same reference
    // still rebuilds the layout when an element was replaced or added in place.
    private readonly List<TRow> _snapRows = [];
    private readonly List<TItem> _snapItems = [];
    private readonly List<GanttLink> _snapLinks = [];
    private readonly List<GanttChange> _snapSuggested = [];
    private readonly List<GanttCell> _snapCells = [];
    private readonly List<GanttRegion> _snapRegions = [];
    private readonly List<GanttMarker> _snapMarkers = [];
    private readonly List<GanttRegion> _snapGanttRegions = [];
    private readonly List<GanttMarker> _snapGanttMarkers = [];

    // The layout is rebuilt only when one of the inputs it reads changed. Parameters compare through
    // Equals: two delegates to the same method on the same target are equal, so a Razor page that
    // re-creates `t => ...` callbacks on every render still hits the cache. An enumerable compares by
    // reference, so a new list or array is the signal that the data changed.
    private bool LayoutInputsMatch()
    {
        if (_inGantt is null) return false;
        var gantt = Gantt!;
        return ReferenceEquals(gantt, _inGantt)
            && CollectionMatches(Rows, _snapRows)
            && Equals(_inRowKey, RowKey)
            && Equals(_inRowChildren, RowChildren)
            && _inExpandedByDefault == ExpandedByDefault
            && _inRollupParents == RollupParents
            && string.Equals(_inSummaryKind, SummaryKind, StringComparison.Ordinal)
            && (!_inItemsActive || CollectionMatches(Items, _snapItems))
            && Equals(_inItemKey, ItemKey)
            && Equals(_inItemRow, ItemRow)
            && Equals(_inItemSpan, ItemSpan)
            && Equals(_inItemKind, ItemKind)
            && Equals(_inItemLabel, ItemLabel)
            && Equals(_inItemSegments, ItemSegments)
            && Equals(_inItemProgress, ItemProgress)
            && CollectionMatches(Suggested, _snapSuggested)
            && CollectionMatches(Cells, _snapCells)
            && CollectionMatches(Regions, _snapRegions)
            && CollectionMatches(Markers, _snapMarkers)
            && CollectionMatches(Links, _snapLinks)
            && _inShowCriticalPath == ShowCriticalPath
            && ReferenceEquals(gantt.Axis, _inAxis)
            && gantt.EffectiveUnitWidth == _inUnitWidth
            && gantt.RowHeight == _inRowHeight
            && gantt.BarInset == _inBarInset
            && CollectionMatches(gantt.Regions, _snapGanttRegions)
            && CollectionMatches(gantt.Markers, _snapGanttMarkers);
    }

    private static bool CollectionMatches<T>(IEnumerable<T>? source, List<T> snapshot)
    {
        var comparer = EqualityComparer<T>.Default;
        if (source is IReadOnlyList<T> list)
        {
            if (list.Count != snapshot.Count) return false;
            for (var i = 0; i < snapshot.Count; i++)
                if (!comparer.Equals(snapshot[i], list[i])) return false;
            return true;
        }
        if (source is null) return snapshot.Count == 0;
        var index = 0;
        foreach (var element in source)
        {
            if (index >= snapshot.Count || !comparer.Equals(snapshot[index], element)) return false;
            index++;
        }
        return index == snapshot.Count;
    }

    private static void CaptureCollection<T>(IEnumerable<T>? source, List<T> snapshot)
    {
        snapshot.Clear();
        if (source is null) return;
        if (source is IReadOnlyList<T> list)
        {
            for (var i = 0; i < list.Count; i++) snapshot.Add(list[i]);
            return;
        }
        foreach (var element in source) snapshot.Add(element);
    }

    private void CaptureLayoutInputs(FlareGantt gantt, bool processItems)
    {
        _inGantt = gantt;
        _inRowKey = RowKey;
        _inRowChildren = RowChildren;
        _inExpandedByDefault = ExpandedByDefault;
        _inRollupParents = RollupParents;
        _inSummaryKind = SummaryKind;
        _inItemsActive = processItems;
        _inItemKey = ItemKey;
        _inItemRow = ItemRow;
        _inItemSpan = ItemSpan;
        _inItemKind = ItemKind;
        _inItemLabel = ItemLabel;
        _inItemSegments = ItemSegments;
        _inItemProgress = ItemProgress;
        _inSuggested = Suggested;
        _inCells = Cells;
        _inRegions = Regions;
        _inMarkers = Markers;
        _inLinks = Links;
        _inShowCriticalPath = ShowCriticalPath;
        _inAxis = gantt.Axis;
        _inUnitWidth = gantt.EffectiveUnitWidth;
        _inRowHeight = gantt.RowHeight;
        _inBarInset = gantt.BarInset;
        CaptureCollection(Suggested, _snapSuggested);
        CaptureCollection(Cells, _snapCells);
        CaptureCollection(Regions, _snapRegions);
        CaptureCollection(Markers, _snapMarkers);
        CaptureCollection(Links, _snapLinks);
        CaptureCollection(gantt.Regions, _snapGanttRegions);
        CaptureCollection(gantt.Markers, _snapGanttMarkers);
    }

    private void BuildLayout()
    {
        LayoutBuilds++;
        _layoutDirty = false;
        var gantt = Gantt!;
        _layoutVersion++;

        // Return the previous layout to the pools: every row and bar object is reused from here on.
        for (var i = 0; i < _rows.Count; i++)
        {
            var old = _rows[i];
            var oldBars = old.Bars;
            for (var j = 0; j < oldBars.Count; j++)
            {
                oldBars[j].Reset();
                _barPool.Add(oldBars[j]);
            }
            old.Reset();
            _rowPool.Add(old);
        }
        _rows.Clear();
        _rowsByKey.Clear();
        _bars.Clear();
        _isTree = false;

        // One pass over the items fills the per-row buckets; a visible row takes its bars from them and
        // the rollup aggregate reads the same entries, so Items is enumerated once and ItemProgress is
        // asked once per item.
        foreach (var bucket in _itemsByRow.Values)
        {
            bucket.Clear();
            _entryListPool.Add(bucket);
        }
        _itemsByRow.Clear();
        _suggestedByKey.Clear();
        _snapRows.Clear();
        _snapItems.Clear();
        var itemKey = ItemKey;
        var itemRow = ItemRow;
        var itemSpan = ItemSpan;
        var items = Items;
        var suggested = Suggested;
        var processItems = itemKey is not null && itemRow is not null && itemSpan is not null && items is not null;
        if (processItems)
        {
            foreach (var item in items!)
            {
                _snapItems.Add(item);
                if (itemSpan!(item) is not { } span) continue;
                var rowKey = itemRow!(item);
                if (!_itemsByRow.TryGetValue(rowKey, out var bucket))
                {
                    if (_entryListPool.Count > 0)
                    {
                        bucket = _entryListPool[^1];
                        _entryListPool.RemoveAt(_entryListPool.Count - 1);
                    }
                    else bucket = [];
                    _itemsByRow.Add(rowKey, bucket);
                }
                bucket.Add(new ItemEntry { Item = item, Span = span });
                if (suggested is not null && itemKey!(item) is { } itemId) _suggestedByKey.TryAdd(itemId, item);
            }
        }
        var attachKey = processItems ? itemKey : null;

        var children = RowChildren;
        if (children is not null)
        {
            var roots = Rows ?? [];
            if (RollupParents) WalkRollup(roots, children, attachKey, 0, true);
            else WalkVisible(roots, children, attachKey, 0);
        }
        else
        {
            foreach (var node in Rows ?? [])
            {
                _snapRows.Add(node);
                var key = RowKey(node);
                var layout = AddRow(key, node, 0, false, false);
                if (attachKey is not null) AttachItems(layout, attachKey);
            }
        }

        if (suggested is not null)
        {
            foreach (var change in suggested)
            {
                var source = _suggestedByKey.TryGetValue(change.ItemKey, out var found) ? found : default;
                var rowKey = change.RowKey ?? (source is null || itemRow is null ? null : itemRow(source));
                if (rowKey is null || !_rowsByKey.TryGetValue(rowKey, out var target)) continue;
                var bar = RentBar();
                bar.Key = change.ItemKey;
                bar.RowKey = rowKey;
                bar.Item = source;
                bar.Span = change.Span;
                bar.IsSuggested = true;
                bar.Kind = source is null ? null : ItemKind?.Invoke(source);
                bar.Label = source is null ? change.ItemKey : ItemLabel?.Invoke(source) ?? change.ItemKey;
                target.Bars.Add(bar);
            }
        }

        foreach (var cell in Cells ?? [])
            if (_rowsByKey.TryGetValue(cell.RowKey, out var cellRow)) cellRow.Cells.Add(cell);

        _panelRegions.Clear();
        if (gantt.Regions is { } chartRegions)
            foreach (var region in chartRegions)
                if (region.RowKey is null) _panelRegions.Add(region);
        if (Regions is { } panelRegions)
            foreach (var region in panelRegions)
            {
                if (region.RowKey is null) _panelRegions.Add(region);
                else if (_rowsByKey.TryGetValue(region.RowKey, out var regionRow)) regionRow.Regions.Add(region);
            }

        _panelMarkers.Clear();
        if (gantt.Markers is { } chartMarkers)
            foreach (var marker in chartMarkers)
                if (marker.RowKey is null) _panelMarkers.Add(marker);
        if (Markers is { } panelMarkers)
            foreach (var marker in panelMarkers)
            {
                if (marker.RowKey is null) _panelMarkers.Add(marker);
                else if (_rowsByKey.TryGetValue(marker.RowKey, out var markerRow)) markerRow.Markers.Add(marker);
            }

        // Geometry: lanes per row, then cumulative tops.
        var top = 0d;
        var lane = gantt.RowHeight;
        var inset = Math.Min(gantt.BarInset, lane / 2 - 1);
        for (var r = 0; r < _rows.Count; r++)
        {
            var row = _rows[r];
            var bars = row.Bars;
            var laneCount = bars.Count > 1 ? AssignLanes(bars) : 1;
            row.LanesTop = row.Cells.Count > 0 ? lane : 0;
            row.Top = top;
            row.Height = row.LanesTop + laneCount * lane;
            for (var i = 0; i < bars.Count; i++)
            {
                var bar = bars[i];
                var x = gantt.X(bar.Span.Start);
                var width = Math.Max(2, gantt.X(bar.Span.End) - x);
                var y = row.LanesTop + bar.Lane * lane + inset;
                bar.Local = new GanttBox(x, y, width, lane - 2 * inset);
                bar.Box = bar.Local with { Y = top + y };
                if (!bar.IsSuggested) _bars.TryAdd(bar.Key, bar);
            }
            top += row.Height;
        }
        _height = top;

        _layoutLinks.Clear();
        if (ShowCriticalPath && Links is { } links) _layoutLinks.AddRange(links);
        UpdateCriticalPath();

        // The buckets are only needed while the rows are built; return them for the next build.
        foreach (var bucket in _itemsByRow.Values)
        {
            bucket.Clear();
            _entryListPool.Add(bucket);
        }
        _itemsByRow.Clear();
        _suggestedByKey.Clear();

        CaptureLayoutInputs(gantt, processItems);
    }
}
