namespace Flare.Components;

// Row grouping (Phase B): builds nested collapsible group lines, per-group aggregates and the
// server group-by key contract. Split out of FlareDataGrid.razor.
public partial class FlareDataGrid<TItem>
{
    // Separator used to build a stable, collision-resistant group path across nesting levels.
    private const string GroupPathSeparator = "";

    private List<object>? _groupedCache;
    private List<int>? _groupedOrdinalsCache;
    private IReadOnlyList<TItem>? _groupedSource;
    private int _groupedPage;
    private int _groupedPageSize;
    private int _groupedShape;

    /// <summary>Number of grouped line sets built so far. Internal diagnostic for performance tests.</summary>
    internal int GroupLinesBuildCount { get; private set; }

    // Flatten the current page items into render lines: nested group headers (respecting the
    // collapsed set) followed by the data rows that belong to each leaf group. The result is cached
    // until the source, the page window, the collapsed set or the grouping configuration changes -
    // a render for selection, focus or a detail row reused it instead of regrouping the whole page.
    private void BuildGroupedLines()
    {
        var groups = _effectiveGroups;
        if (groups.Count == 0)
        {
            _groupedLines = [];
            _groupedRowOrdinals = [];
            return;
        }

        var source = _provider is not null ? _sortedCache ?? NoRows : SortedUnpaged();
        var shape = GroupShape(groups);
        if (_groupedCache is not null && ReferenceEquals(source, _groupedSource) &&
            _groupedPage == _page && _groupedPageSize == _effectivePageSize && _groupedShape == shape)
        {
            _groupedLines = _groupedCache;
            _groupedRowOrdinals = _groupedOrdinalsCache ?? [];
            return;
        }

        _groupedLines = [];
        _groupedRowOrdinals = [];
        var ordinal = _rowIndexOffset;
        AddGroupLevel(_pageItems, 0, "", ref ordinal);
        _groupedCache = _groupedLines;
        _groupedOrdinalsCache = _groupedRowOrdinals;
        _groupedSource = source;
        _groupedPage = _page;
        _groupedPageSize = _effectivePageSize;
        _groupedShape = shape;
        GroupLinesBuildCount++;
    }

    private static readonly IReadOnlyList<TItem> NoRows = Array.Empty<TItem>();

    // Cheap fingerprint of the grouping configuration. Group components are compared by reference;
    // their selector, per-level aggregates and header template are the parts that change the lines.
    private int GroupShape(IReadOnlyList<DataGridGroup<TItem>> groups)
    {
        var hash = new HashCode();
        hash.Add(Aggregates);
        foreach (var group in groups)
        {
            hash.Add(group);
            hash.Add(group.Key);
            hash.Add(group.Selector);
            hash.Add(group.Aggregates);
            hash.Add(group.HeaderTemplate);
        }
        return hash.ToHashCode();
    }

    private void AddGroupLevel(IEnumerable<TItem> items, int level, string parentPath, ref int ordinal)
    {
        var groups = _effectiveGroups;
        var group = groups[level];
        foreach (var grp in items.GroupBy(group.Selector))
        {
            var keyText = grp.Key?.ToString() ?? string.Empty;
            var path = parentPath.Length == 0 ? keyText : parentPath + GroupPathSeparator + keyText;
            var members = grp.ToList();
            var display = $"{group.Key}: {keyText}";
            _groupedLines.Add(new GroupLine(path, display, level, members.Count, ComputeGroupAggs(members, group), group.HeaderTemplate));
            _groupedRowOrdinals.Add(-1);

            if (_collapsedGroups.Contains(path)) continue;

            if (level + 1 < groups.Count)
                AddGroupLevel(members, level + 1, path, ref ordinal);
            else
                foreach (var item in members)
                {
                    _groupedLines.Add(item!);
                    _groupedRowOrdinals.Add(ordinal++);
                }
        }
    }

    // Per-level aggregates take precedence over the grid-level Aggregates when set.
    private IReadOnlyList<(string Title, string Value)> ComputeGroupAggs(List<TItem> members, DataGridGroup<TItem> group)
    {
        var aggs = group.Aggregates ?? Aggregates;
        if (aggs is null || aggs.Count == 0) return [];
        return aggs
            .Select(a => (a.ColumnTitle, ComputeAggregate(a, members)))
            .ToList();
    }

    private void ToggleGroup(string path)
    {
        if (!_collapsedGroups.Remove(path))
            _collapsedGroups.Add(path);
        _groupedCache = null;
    }

    // Sync the server-provider group-key list with the registered grouping levels.
    private void RebuildGroupKeys()
    {
        _groupKeys.Clear();
        _groupKeys.AddRange(_effectiveGroups.Select(g => g.Key));
    }

    /// <summary>Registers a grouping level from a <see cref="DataGridGroup{TItem}"/> child.</summary>
    internal void RegisterGroup(DataGridGroup<TItem> group)
    {
        if (_groupComponents.Contains(group)) return;
        _groupComponents.Add(group);
        _groupedCache = null;
        RebuildGroupKeys();
        InvalidateData();
        // Groups self-register from the <Grouping> fragment while the grid's render is still in flight,
        // so request a re-render to pick them up (mirrors AddColumn).
        StateHasChanged();
    }

    /// <summary>Unregisters a grouping level when its <see cref="DataGridGroup{TItem}"/> is disposed.</summary>
    internal void UnregisterGroup(DataGridGroup<TItem> group)
    {
        if (!_groupComponents.Remove(group)) return;
        _groupedCache = null;
        RebuildGroupKeys();
        InvalidateData();
        StateHasChanged();
    }

}
