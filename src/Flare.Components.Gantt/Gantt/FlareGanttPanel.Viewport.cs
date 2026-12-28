using Flare.Components.Gantt;

namespace Flare.Components;

// Drawn window and link projection: the window found by binary search, the routed links, the critical path.
public partial class FlareGanttPanel<TRow, TItem>
{
    private List<GanttRowLayout<TRow, TItem>> _drawnRows = [];
    private readonly List<GanttRowLayout<TRow, TItem>> _windowRows = [];
    private readonly HashSet<string> _windowKeys = [];
    private readonly List<GanttLinkLayout> _links = [];
    private readonly List<GanttLinkLayout> _linkPool = [];
    private readonly List<GanttLink> _layoutLinks = [];
    private readonly List<GanttLink> _criticalLinks = [];
    private readonly Dictionary<string, GanttSpan> _criticalSpans = [];
    private static readonly IReadOnlySet<string> EmptyCritical = new HashSet<string>();
    private IReadOnlySet<string> _critical = EmptyCritical;

    // A layout version bumps on every rebuild; the drawn window and the projected links remember which
    // layout and window they were built for and are kept while those stay the same.
    private int _layoutVersion;
    private int _windowStart;
    private int _windowCount;
    private int _windowLayoutVersion = -1;
    private int _projectedLayoutVersion = -1;
    private int _projectedWindowStart = -1;
    private int _projectedWindowCount = -1;
    private bool _projectedVirtual;
    private bool _projectedCritical;
    private IEnumerable<GanttLink>? _projectedLinks;
    private IReadOnlyCollection<GanttLinkType>? _projectedLinkTypes;
    private double _projectedLinkGap;
    private bool _projectionValid;

    // Before the browser has told what is visible, a virtualized panel draws its first screen.
    private const double FirstScreen = 1200;
    private double _spacer;
    private double _keepFrom = double.MinValue;
    private double _keepTo = double.MaxValue;

    // The rows to draw: all of them, or with Virtualize those within a screen above and below the visible part; the
    // rows skipped above are one spacer. Redrawn once the visible part has moved half a screen from where it was.
    private List<GanttRowLayout<TRow, TItem>> DrawnRows()
    {
        _spacer = 0;
        if (!Gantt!.Virtual)
        {
            _windowStart = 0;
            _windowCount = _rows.Count;
            if (_windowRows.Count > 0 || _windowKeys.Count > 0)
            {
                _windowRows.Clear();
                _windowKeys.Clear();
            }
            _windowLayoutVersion = -1;
            return _rows;
        }
        var (from, to) = Gantt.VisibleOf(_id) ?? (0, FirstScreen);
        var margin = Math.Max(600, to - from);
        _keepFrom = from - margin / 2;
        _keepTo = to + margin / 2;
        var lower = from - margin;
        var upper = to + margin;
        var count = _rows.Count;
        // Rows are stacked without gaps, so Top and Top + Height both grow with the index: the first
        // row whose bottom passes the window's top edge is found by binary search, then walked to its end.
        var lo = 0;
        var hi = count;
        while (lo < hi)
        {
            var mid = (lo + hi) >> 1;
            var row = _rows[mid];
            if (row.Top + row.Height > lower) hi = mid;
            else lo = mid + 1;
        }
        var start = lo;
        var end = start;
        while (end < count && _rows[end].Top < upper) end++;
        var windowCount = end - start;
        if (_windowLayoutVersion != _layoutVersion || _windowStart != start || _windowCount != windowCount)
        {
            _windowRows.Clear();
            _windowKeys.Clear();
            for (var i = start; i < end; i++)
            {
                var row = _rows[i];
                _windowRows.Add(row);
                _windowKeys.Add(row.Key);
            }
            _windowStart = start;
            _windowCount = windowCount;
            _windowLayoutVersion = _layoutVersion;
        }
        _spacer = windowCount > 0 ? _windowRows[0].Top : 0;
        return _windowRows;
    }

    private void ProjectViewport()
    {
        var gantt = Gantt!;
        _drawnRows = DrawnRows();
        if (_rowFocusKey is null)
        {
            var activeDrawn = false;
            for (var i = 0; i < _drawnRows.Count; i++)
            {
                if (_drawnRows[i].Key == _activeRowKey) { activeDrawn = true; break; }
            }
            if (!activeDrawn) _activeRowKey = _drawnRows.Count > 0 ? _drawnRows[0].Key : null;
        }

        // The projected links depend on the layout, the drawn window and the link inputs; a render
        // that changed none of them keeps the connectors it already routed.
        var critical = ShowCriticalPath;
        var links = Links;
        var linkTypes = LinkTypes;
        var gap = gantt.LinkGap;
        var virtualize = gantt.Virtual;
        if (_projectionValid
            && _projectedLayoutVersion == _layoutVersion
            && _projectedWindowStart == _windowStart
            && _projectedWindowCount == _windowCount
            && _projectedVirtual == virtualize
            && _projectedCritical == critical
            && Equals(_projectedLinks, links)
            && Equals(_projectedLinkTypes, linkTypes)
            && _projectedLinkGap == gap)
            return;
        _projectedLayoutVersion = _layoutVersion;
        _projectedWindowStart = _windowStart;
        _projectedWindowCount = _windowCount;
        _projectedVirtual = virtualize;
        _projectedCritical = critical;
        _projectedLinks = links;
        _projectedLinkTypes = linkTypes;
        _projectedLinkGap = gap;
        _projectionValid = true;

        for (var i = 0; i < _links.Count; i++)
        {
            var old = _links[i];
            old.Link = null!;
            old.Path = string.Empty;
            _linkPool.Add(old);
        }
        _links.Clear();
        IEnumerable<GanttLink> source = critical ? _layoutLinks : links ?? [];
        foreach (var link in source)
        {
            if (linkTypes is not null && !linkTypes.Contains(link.Type)) continue;
            if (!_bars.TryGetValue(link.FromKey, out var from) || !_bars.TryGetValue(link.ToKey, out var to)) continue;
            if (virtualize && (!_windowKeys.Contains(from.RowKey) || !_windowKeys.Contains(to.RowKey))) continue;
            GanttLinkLayout item;
            if (_linkPool.Count == 0) item = new GanttLinkLayout();
            else
            {
                item = _linkPool[^1];
                _linkPool.RemoveAt(_linkPool.Count - 1);
            }
            item.Link = link;
            item.Path = GanttRouting.Path(from.Box, to.Box, link.Type, gap);
            item.Critical = critical && _critical.Contains(link.FromKey) && _critical.Contains(link.ToKey);
            _links.Add(item);
        }
    }

    private void UpdateCriticalPath()
    {
        if (!ShowCriticalPath)
        {
            _criticalSpans.Clear();
            _criticalLinks.Clear();
            _critical = EmptyCritical;
            return;
        }

        // Compare the projected spans and edge values. The application can mutate its sources
        // in place, while a scroll or cosmetic render leaves this graph unchanged.
        var changed = _layoutLinks.Count != _criticalLinks.Count;
        if (!changed)
        {
            for (var i = 0; i < _layoutLinks.Count; i++)
            {
                if (!Equals(_layoutLinks[i], _criticalLinks[i]))
                {
                    changed = true;
                    break;
                }
            }
        }
        var count = 0;
        foreach (var bar in _bars.Values)
        {
            if (bar.IsSummary) continue;
            count++;
            if (!_criticalSpans.TryGetValue(bar.Key, out var span) || span != bar.Span)
                changed = true;
        }
        if (!changed && count == _criticalSpans.Count) return;

        _criticalSpans.Clear();
        foreach (var bar in _bars.Values)
            if (!bar.IsSummary)
                _criticalSpans.Add(bar.Key, bar.Span);
        _criticalLinks.Clear();
        _criticalLinks.AddRange(_layoutLinks);
        _critical = GanttGraph.CriticalPath(_criticalSpans, _criticalLinks);
    }
}
