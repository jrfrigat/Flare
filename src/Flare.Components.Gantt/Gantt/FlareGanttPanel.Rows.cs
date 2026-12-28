using System.Runtime.InteropServices;
using Flare.Components.Gantt;

namespace Flare.Components;

// Row and bar objects, pooled and reused across layout builds, and the tree walks that fill them.
public partial class FlareGanttPanel<TRow, TItem>
{
    private readonly Dictionary<string, GanttBarLayout<TItem>> _bars = [];
    private bool _isTree;


    // The previous layout's rows and bars, returned to the pools at the start of the next build; the
    // row lookup, item buckets and suggestion lookup are reused the same way.
    private readonly List<GanttRowLayout<TRow, TItem>> _rowPool = [];
    private readonly List<GanttBarLayout<TItem>> _barPool = [];
    private readonly Dictionary<string, GanttRowLayout<TRow, TItem>> _rowsByKey = [];
    private readonly Dictionary<string, List<ItemEntry>> _itemsByRow = [];
    private readonly List<List<ItemEntry>> _entryListPool = [];
    private readonly Dictionary<string, TItem> _suggestedByKey = [];
    private readonly List<int> _laneOrder = [];
    private readonly List<DateTime> _laneEnds = [];
    private readonly Comparison<int> _laneComparison;
    private List<GanttBarLayout<TItem>>? _laneBars;

    private struct ItemEntry
    {
        public TItem Item;
        public GanttSpan Span;
        public bool ProgressKnown;
        public double? Progress;
    }

    private struct Rollup
    {
        public bool HasSpan;
        public DateTime Start;
        public DateTime End;
        public double Hours;
        public double Weighted;
        public double ProgressSum;
        public int Count;

        public void AddSpan(DateTime start, DateTime end)
        {
            if (!HasSpan) { Start = start; End = end; HasSpan = true; return; }
            if (start < Start) Start = start;
            if (end > End) End = end;
        }

        public void AddProgress(GanttSpan span, double progress)
        {
            var hours = span.Duration.TotalHours;
            Hours += hours;
            Weighted += hours * progress;
            ProgressSum += progress;
            Count++;
        }

        public void Add(in Rollup other)
        {
            if (other.HasSpan) AddSpan(other.Start, other.End);
            Hours += other.Hours;
            Weighted += other.Weighted;
            ProgressSum += other.ProgressSum;
            Count += other.Count;
        }

        public double SummaryProgress => Hours > 0 ? Weighted / Hours : Count > 0 ? ProgressSum / Count : 0;
    }

    private GanttBarLayout<TItem> RentBar()
    {
        if (_barPool.Count == 0) return new GanttBarLayout<TItem>();
        var bar = _barPool[^1];
        _barPool.RemoveAt(_barPool.Count - 1);
        return bar;
    }

    private GanttRowLayout<TRow, TItem> AddRow(string key, TRow row, int depth, bool hasChildren, bool expanded)
    {
        GanttRowLayout<TRow, TItem> layout;
        if (_rowPool.Count == 0) layout = new GanttRowLayout<TRow, TItem>();
        else
        {
            layout = _rowPool[^1];
            _rowPool.RemoveAt(_rowPool.Count - 1);
        }
        layout.Index = _rows.Count;
        layout.Key = key;
        layout.Row = row;
        layout.Depth = depth;
        layout.HasChildren = hasChildren;
        layout.Expanded = expanded;
        _rows.Add(layout);
        _rowsByKey.Add(key, layout);
        return layout;
    }

    private double? EntryProgress(ref ItemEntry entry)
    {
        if (!entry.ProgressKnown)
        {
            entry.ProgressKnown = true;
            entry.Progress = ItemProgress?.Invoke(entry.Item);
        }
        return entry.Progress;
    }

    private IReadOnlyList<GanttSegment> SegmentsOf(TItem item)
    {
        if (ItemSegments is not { } segments) return GanttBarLayout<TItem>.NoSegments;
        var result = segments(item);
        if (result is null) return GanttBarLayout<TItem>.NoSegments;
        if (result is IReadOnlyList<GanttSegment> list) return list;
        var copy = new List<GanttSegment>();
        foreach (var segment in result) copy.Add(segment);
        return copy;
    }

    private void AttachItems(GanttRowLayout<TRow, TItem> row, Func<TItem, string> keyOf)
    {
        if (!_itemsByRow.TryGetValue(row.Key, out var bucket) || bucket.Count == 0) return;
        var entries = CollectionsMarshal.AsSpan(bucket);
        var bars = row.Bars;
        for (var i = 0; i < entries.Length; i++)
        {
            ref var entry = ref entries[i];
            var item = entry.Item;
            var bar = RentBar();
            var key = keyOf(item);
            bar.Key = key;
            bar.RowKey = row.Key;
            bar.Item = item;
            bar.Span = entry.Span;
            bar.Kind = ItemKind?.Invoke(item);
            bar.Label = ItemLabel?.Invoke(item) ?? key;
            bar.Segments = SegmentsOf(item);
            bar.Progress = EntryProgress(ref entry);
            bars.Add(bar);
        }
    }

    private void WalkVisible(IEnumerable<TRow> level, Func<TRow, IEnumerable<TRow>?> children, Func<TItem, string>? itemKey, int depth)
    {
        foreach (var node in level)
        {
            if (depth == 0) _snapRows.Add(node);
            var key = RowKey(node);
            var kids = children(node);
            IReadOnlyCollection<TRow>? list = kids as IReadOnlyCollection<TRow>;
            if (list is null && kids is not null)
            {
                var copy = new List<TRow>();
                foreach (var kid in kids) copy.Add(kid);
                list = copy;
            }
            var hasChildren = list is { Count: > 0 };
            if (hasChildren) _isTree = true;
            var expanded = hasChildren && IsExpanded(key);
            var row = AddRow(key, node, depth, hasChildren, expanded);
            if (itemKey is not null) AttachItems(row, itemKey);
            if (hasChildren && expanded) WalkVisible(list!, children, itemKey, depth + 1);
        }
    }

    // Rollup mode walks every node, including the rows under a collapsed parent, so a summary bar can
    // cover the whole subtree. One post-order pass returns the subtree aggregate: span, hours and the
    // duration-weighted progress sum, the same numbers GanttRollup computes over a list of children.
    private Rollup WalkRollup(IEnumerable<TRow> level, Func<TRow, IEnumerable<TRow>?> children, Func<TItem, string>? itemKey, int depth, bool shown)
    {
        var total = default(Rollup);
        foreach (var node in level)
            total.Add(WalkRollupNode(node, children, itemKey, depth, shown));
        return total;
    }

    private Rollup WalkRollupNode(TRow node, Func<TRow, IEnumerable<TRow>?> children, Func<TItem, string>? itemKey, int depth, bool shown)
    {
        if (depth == 0) _snapRows.Add(node);
        var key = RowKey(node);
        var kids = children(node);
        IReadOnlyCollection<TRow>? list = kids as IReadOnlyCollection<TRow>;
        if (list is null && kids is not null)
        {
            var copy = new List<TRow>();
            foreach (var kid in kids) copy.Add(kid);
            list = copy;
        }
        var hasChildren = list is { Count: > 0 };
        var expanded = hasChildren && IsExpanded(key);
        GanttRowLayout<TRow, TItem>? row = null;
        if (shown)
        {
            if (hasChildren) _isTree = true;
            row = AddRow(key, node, depth, hasChildren, expanded);
            if (itemKey is not null) AttachItems(row, itemKey);
        }

        var aggregate = default(Rollup);
        if (_itemsByRow.TryGetValue(key, out var bucket) && bucket.Count > 0)
        {
            var entries = CollectionsMarshal.AsSpan(bucket);
            var withProgress = ItemProgress is not null;
            for (var i = 0; i < entries.Length; i++)
            {
                ref var entry = ref entries[i];
                aggregate.AddSpan(entry.Span.Start, entry.Span.End);
                if (withProgress) aggregate.AddProgress(entry.Span, EntryProgress(ref entry) ?? 0);
            }
        }

        if (hasChildren)
        {
            var descendants = default(Rollup);
            var childShown = shown && expanded;
            foreach (var child in list!)
                descendants.Add(WalkRollupNode(child, children, itemKey, depth + 1, childShown));
            if (shown && row is not null && row.Bars.Count == 0 && descendants.HasSpan)
            {
                var bar = RentBar();
                bar.Key = key;
                bar.RowKey = key;
                bar.Span = new GanttSpan(descendants.Start, descendants.End);
                bar.Kind = SummaryKind;
                bar.IsSummary = true;
                bar.Progress = ItemProgress is null ? null : descendants.SummaryProgress;
                row.Bars.Add(bar);
            }
            aggregate.Add(descendants);
        }
        return aggregate;
    }

    private int AssignLanes(List<GanttBarLayout<TItem>> bars)
    {
        var order = _laneOrder;
        order.Clear();
        for (var i = 0; i < bars.Count; i++) order.Add(i);
        _laneBars = bars;
        order.Sort(_laneComparison);
        _laneBars = null;
        var laneEnds = _laneEnds;
        laneEnds.Clear();
        for (var k = 0; k < order.Count; k++)
        {
            var bar = bars[order[k]];
            var span = bar.Span;
            // A point is given the smallest length so that two points at the same moment do not share a lane.
            var end = span.End > span.Start ? span.End : span.Start.AddTicks(1);
            var lane = -1;
            for (var e = 0; e < laneEnds.Count; e++)
            {
                if (laneEnds[e] <= span.Start) { lane = e; break; }
            }
            if (lane < 0)
            {
                lane = laneEnds.Count;
                laneEnds.Add(end);
            }
            else laneEnds[lane] = end;
            bar.Lane = lane;
        }
        return Math.Max(1, laneEnds.Count);
    }

    private int CompareLaneOrder(int x, int y)
    {
        var bars = _laneBars!;
        var a = bars[x];
        var b = bars[y];
        var compared = a.Span.Start.CompareTo(b.Span.Start);
        if (compared != 0) return compared;
        compared = b.Span.Duration.CompareTo(a.Span.Duration);
        return compared != 0 ? compared : x.CompareTo(y);
    }
}
