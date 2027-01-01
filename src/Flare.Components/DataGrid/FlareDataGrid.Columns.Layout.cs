using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components;

// Column ordering, visibility, header classes and sort-click handling for FlareDataGrid.
public partial class FlareDataGrid<TItem>
{
    // Orders the declared columns by an order overlay. Listed columns follow the overlay. With
    // anchorUnlisted, a column whose key is absent (declared after a saved order was stored) sits
    // immediately before the next listed column declared after it, or at the end when none follows;
    // without it, absent columns keep their declared relative order at the end. Every column is
    // returned exactly once, including columns that share a key.
    private static List<DataGridColumn<TItem>> ApplyColumnOrder(
        List<DataGridColumn<TItem>> columns,
        IReadOnlyList<string> order,
        bool anchorUnlisted)
    {
        var orderIndex = new Dictionary<string, int>(order.Count, StringComparer.Ordinal);
        for (var i = 0; i < order.Count; i++) orderIndex.TryAdd(order[i], i);

        var byKey = new Dictionary<string, List<DataGridColumn<TItem>>>(columns.Count, StringComparer.Ordinal);
        foreach (var column in columns)
        {
            if (!byKey.TryGetValue(column.Key, out var sameKey)) byKey[column.Key] = sameKey = [];
            sameKey.Add(column);
        }

        Dictionary<string, List<DataGridColumn<TItem>>>? anchored = null;
        var trailing = new List<DataGridColumn<TItem>>();
        if (anchorUnlisted)
        {
            string? nextListed = null;
            for (var i = columns.Count - 1; i >= 0; i--)
            {
                var column = columns[i];
                if (orderIndex.ContainsKey(column.Key))
                {
                    nextListed = column.Key;
                    continue;
                }
                if (nextListed is null)
                {
                    trailing.Add(column);
                }
                else
                {
                    anchored ??= new(StringComparer.Ordinal);
                    if (!anchored.TryGetValue(nextListed, out var group)) anchored[nextListed] = group = [];
                    group.Add(column);
                }
            }
            // Collected right to left; put the runs back into declared left-to-right order.
            trailing.Reverse();
            if (anchored is not null)
                foreach (var group in anchored.Values) group.Reverse();
        }
        else
        {
            foreach (var column in columns)
                if (!orderIndex.ContainsKey(column.Key)) trailing.Add(column);
        }

        var result = new List<DataGridColumn<TItem>>(columns.Count);
        for (var index = 0; index < order.Count; index++)
        {
            var key = order[index];
            if (orderIndex[key] != index) continue;
            if (anchored is not null && anchored.TryGetValue(key, out var group)) result.AddRange(group);
            if (byKey.TryGetValue(key, out var listed)) result.AddRange(listed);
        }

        result.AddRange(trailing);
        return result;
    }

    private List<DataGridColumn<TItem>> _visibleColumnsCache = [];
    private readonly Dictionary<DataGridColumn<TItem>, string> _headerClasses = new();

    // Cached per-column strategy bundle. Depends only on _gridColumns, so it is computed once per
    // column-set change (cleared in RebuildGridColumns) instead of on every pipeline run.
    private DataGridColumnStrategies<TItem>? _columnStrategies;

    // Returns the per-column strategy overrides handed to the (column-agnostic) pipeline.
    private DataGridColumnStrategies<TItem> BuildColumnStrategies() => _columnStrategies ??= ComputeColumnStrategies();

    // Assembles compiled value selectors for every data column (and composite field) plus any custom
    // SortComparison / FilterFunc. Routing sort/filter through the columns' compiled Field accessors -
    // instead of the pipeline's property-name reflection - makes them work for any accessor (computed,
    // nested, non-POCO row types) and removes per-cell reflection from the hot path.
    private DataGridColumnStrategies<TItem> ComputeColumnStrategies()
    {
        var sortSelectors = CompositeSortSelectors();
        var filterSelectors = CompositeFilterSelectors();
        var columnValues = CompositeColumnValues();
        var comparers = CompositeSortComparers();
        var filters = CompositeColumnFilters();
        Dictionary<string, ColumnDataType>? types = null;
        foreach (var c in _gridColumns)
        {
            if (c.EffectiveValue is { } selector)
            {
                sortSelectors.TryAdd(c.Key, selector);   // composite field keys ("Host/Field") never collide
                filterSelectors.TryAdd(c.Key, selector);
            }
            if (c.ValueAccessor is { } typed) (columnValues ??= new(StringComparer.Ordinal)).TryAdd(c.Key, typed);
            if (c.SortComparison is not null) (comparers ??= new(StringComparer.Ordinal)).TryAdd(c.Key, c.SortComparison);
            if (c.FilterFunc is not null) (filters ??= new(StringComparer.Ordinal)).TryAdd(c.Key, c.FilterFunc);
            // Resolve the type once (Auto samples the data) so the pipeline can compare numbers/dates by value.
            var type = ResolveColumnDataType(c.Key, c.Type);
            if (type is not (ColumnDataType.Text or ColumnDataType.Auto))
                (types ??= new(StringComparer.Ordinal))[c.Key] = type;
        }
        return new DataGridColumnStrategies<TItem>
        {
            SortSelectors = sortSelectors.Count > 0 ? sortSelectors : null,
            FilterSelectors = filterSelectors.Count > 0 ? filterSelectors : null,
            SortComparers = comparers,
            ColumnFilters = filters,
            ColumnTypes = types,
            ColumnValues = columnValues is { Count: > 0 } ? columnValues : null,
        };
    }

    // Flattens the header tree (_headerNodes) into its left-to-right leaf column order.
    private List<string> FlattenLeafOrder()
    {
        var order = new List<string>();
        void Walk(FlareColumnBase node)
        {
            if (node is FlareColumnBand band)
            {
                foreach (var child in band.Children) Walk(child);
            }
            else order.Add(node.ColumnKey);
        }
        foreach (var n in _orderedHeaderNodes) Walk(n);
        return order;
    }

    private async Task OnHeaderClick(DataGridColumn<TItem> col, MouseEventArgs e)
    {
        if (!col.Sortable) return;

        if (e.ShiftKey)
        {
            var existing = _sortStack.FindIndex(s => s.Column.Key == col.Key);
            if (existing >= 0)
            {
                var (c, dir) = _sortStack[existing];
                if (dir == SortDirection.Ascending)
                    _sortStack[existing] = (c, SortDirection.Descending);
                else
                    _sortStack.RemoveAt(existing);
            }
            else
            {
                _sortStack.Add((col, SortDirection.Ascending));
            }
        }
        else
        {
            var existing = _sortStack.FirstOrDefault(s => s.Column.Key == col.Key);
            _sortStack.Clear();
            if (existing.Column is not null)
            {
                if (existing.Direction == SortDirection.Ascending)
                    _sortStack.Add((col, SortDirection.Descending));
            }
            else
            {
                _sortStack.Add((col, SortDirection.Ascending));
            }
        }

        _sortDir = _sortStack.Count > 0 ? _sortStack[0].Direction : SortDirection.None;
        InvalidateData();
        _page = 0;

        await RaiseSortChangedAsync();
        if (_provider is not null)
            await LoadFromProviderAsync();
    }
}
