using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Column layout state of the canvas grid: the declared column list, the display order (declared
// order, the host or user order overlay, then the frozen grouping), hidden columns, user-resized
// widths, and the column commands the DataGrid context and its companion controls drive.
public partial class FlareCanvasDataGrid<TItem>
{
    private readonly List<CanvasGridColumn<TItem>> _allColumns = [];
    private IEnumerable<CanvasGridColumn<TItem>>? _columnsSource;
    private readonly List<string> _columnOrder = [];
    private bool _columnOrderFromSaved;
    private readonly HashSet<string> _hiddenColumns = new(StringComparer.Ordinal);
    private readonly Dictionary<string, double> _columnWidths = new(StringComparer.Ordinal);
    private List<(string Key, string Title)> _pickableColumns = [];
    private List<(string Key, string Title)> _filterableColumns = [];

    // Visible columns are _gridColumns; hidden ones stay in _allColumns so their order, filters and
    // sort entries survive hiding and the column picker still offers them.
    internal IReadOnlyList<CanvasGridColumn<TItem>> AllColumns => _allColumns;

    /// <summary>Every column a bound <c>DataGridColumnPicker</c> offers, as (Key, Title) pairs in
    /// display order, hidden columns included.</summary>
    public IReadOnlyList<(string Key, string Title)> PickableColumns => _pickableColumns;

    /// <summary>Filterable columns as (Key, Title) pairs in display order, for a bound
    /// <c>DataGridFilterBuilder</c>.</summary>
    public IReadOnlyList<(string Key, string Title)> FilterableColumns => _filterableColumns;

    /// <summary>Keys of the columns currently hidden.</summary>
    public IReadOnlyCollection<string> HiddenColumnKeys => _hiddenColumns;

    // Syncs the declared column source and the controlled order/visibility parameters, then rebuilds
    // the layout when any of them moved. A controlled order or hidden set wins over a restored one.
    private void EnsureColumns()
    {
        var source = ColumnDefinitions;
        var changed = false;
        if (!ReferenceEquals(source, _columnsSource))
        {
            _columnsSource = source;
            changed = true;
        }
        if (ColumnOrder is not null && !SameColumnOrder(ColumnOrder, _columnOrder))
        {
            _columnOrder.Clear();
            _columnOrder.AddRange(ColumnOrder);
            _columnOrderFromSaved = false;
            changed = true;
        }
        if (HiddenColumns is not null && !_hiddenColumns.SetEquals(HiddenColumns))
        {
            _hiddenColumns.Clear();
            foreach (var key in HiddenColumns) _hiddenColumns.Add(key);
            changed = true;
        }
        if (changed)
        {
            RebuildColumns();
            NotifyContext(DataGridChange.Columns);
        }
    }

    private static bool SameColumnOrder(IReadOnlyList<string> left, List<string> right)
    {
        if (left.Count != right.Count) return false;
        for (var i = 0; i < left.Count; i++)
            if (!string.Equals(left[i], right[i], StringComparison.Ordinal)) return false;
        return true;
    }

    // Rebuilds the declared columns, the order overlay, the frozen grouping and the visible list.
    // Every derived cache and the renderer's column state follow; a revision bump drops the cached
    // visible window because column indexes moved.
    private void RebuildColumns()
    {
        var source = ColumnDefinitions;
        var declared = new List<CanvasGridColumn<TItem>>();
        if (source is IReadOnlyList<CanvasGridColumn<TItem>> list) declared.AddRange(list);
        else if (source is not null) declared.AddRange(source);

        var ordered = _columnOrder.Count > 0
            ? ApplyColumnOrder(declared, _columnOrder, _columnOrderFromSaved)
            : declared;

        // Leading frozen columns first, scrolling columns in the middle, right-frozen columns last;
        // the order overlay applies inside each block.
        _allColumns.Clear();
        for (var i = 0; i < ordered.Count; i++) if (ordered[i].Frozen) _allColumns.Add(ordered[i]);
        for (var i = 0; i < ordered.Count; i++) if (!ordered[i].Frozen && !ordered[i].FrozenRight) _allColumns.Add(ordered[i]);
        for (var i = 0; i < ordered.Count; i++) if (!ordered[i].Frozen && ordered[i].FrozenRight) _allColumns.Add(ordered[i]);

        _gridColumns.Clear();
        for (var i = 0; i < _allColumns.Count; i++)
        {
            var column = _allColumns[i];
            if (!_hiddenColumns.Contains(column.Key)) _gridColumns.Add(column);
        }

        _filterIndices.Clear();
        for (var i = 0; i < _gridColumns.Count; i++)
            if (_gridColumns[i].Filterable && _gridColumns[i].IndexedValue is null) _filterIndices.Add(i);

        _pickableColumns = new List<(string Key, string Title)>(_allColumns.Count);
        _filterableColumns = new List<(string Key, string Title)>();
        for (var i = 0; i < _allColumns.Count; i++)
        {
            var column = _allColumns[i];
            _pickableColumns.Add((column.Key, column.Title));
            if (column.Filterable && column.IndexedValue is null)
                _filterableColumns.Add((column.Key, column.Title));
        }

        RebuildColumnDescriptors();
        RemoveMissingColumnState();
        ResetEditingStateSilently();
        _typeCache.Clear();
        _alignCache.Clear();
        _distinctValuesCache.Clear();
        _strategies = null;
        _rowsCache = null;
        _pageRowsCache = null;
        _columnsDirty = true;
        _sortsDirty = true;
        _rowsDirty = true;
        _selectionDirty = true;
        _revision++;
        ApplyRestoredSorts();
    }

    // Orders the declared columns by an order overlay. Listed columns follow the overlay. With
    // anchorUnlisted, a column whose key is absent (declared after a saved order was stored) sits
    // immediately before the next listed column declared after it, or at the end when none follows;
    // without it, absent columns keep their declared relative order at the end. Every column is
    // returned exactly once, including columns that share a key.
    private static List<CanvasGridColumn<TItem>> ApplyColumnOrder(
        List<CanvasGridColumn<TItem>> columns,
        IReadOnlyList<string> order,
        bool anchorUnlisted)
    {
        var orderIndex = new Dictionary<string, int>(order.Count, StringComparer.Ordinal);
        for (var i = 0; i < order.Count; i++) orderIndex.TryAdd(order[i], i);

        var byKey = new Dictionary<string, List<CanvasGridColumn<TItem>>>(columns.Count, StringComparer.Ordinal);
        foreach (var column in columns)
        {
            if (!byKey.TryGetValue(column.Key, out var sameKey)) byKey[column.Key] = sameKey = [];
            sameKey.Add(column);
        }

        Dictionary<string, List<CanvasGridColumn<TItem>>>? anchored = null;
        var trailing = new List<CanvasGridColumn<TItem>>();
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
            trailing.Reverse();
            if (anchored is not null)
                foreach (var group in anchored.Values) group.Reverse();
        }
        else
        {
            foreach (var column in columns)
                if (!orderIndex.ContainsKey(column.Key)) trailing.Add(column);
        }

        var result = new List<CanvasGridColumn<TItem>>(columns.Count);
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

    private List<string> BuildColumnKeys()
    {
        var keys = new List<string>(_allColumns.Count);
        for (var i = 0; i < _allColumns.Count; i++) keys.Add(_allColumns[i].Key);
        return keys;
    }

    private CanvasGridColumn<TItem>? FindColumnByKey(string key)
    {
        for (var i = 0; i < _allColumns.Count; i++)
            if (string.Equals(_allColumns[i].Key, key, StringComparison.Ordinal)) return _allColumns[i];
        return null;
    }

    // The width pushed to the renderer: a width the user dragged wins over the declared Width.
    private string? EffectiveColumnWidth(CanvasGridColumn<TItem> column) =>
        _columnWidths.TryGetValue(column.Key, out var pixels)
            ? FormattableString.Invariant($"{pixels:0.##}px")
            : column.Width;

    /// <summary>Toggles a column's visibility by its stable key. Used by a bound
    /// <c>DataGridColumnPicker</c>; honors controlled <see cref="HiddenColumns"/>.</summary>
    /// <param name="key">The column's <see cref="CanvasGridColumn{TItem}.Key"/>.</param>
    public Task ToggleColumnAsync(string key) => ToggleColumnVisibility(key);

    private async Task ToggleColumnVisibility(string key)
    {
        if (FindColumnByKey(key) is null) return;
        if (!_hiddenColumns.Remove(key)) _hiddenColumns.Add(key);
        RebuildColumns();
        if (HiddenColumnsChanged.HasDelegate) await HiddenColumnsChanged.InvokeAsync([.. _hiddenColumns]);
        await SaveStateAsync();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    /// <summary>Shows or hides one column by its stable key.</summary>
    /// <param name="columnKey">The column's <see cref="CanvasGridColumn{TItem}.Key"/>.</param>
    /// <param name="visible">True to show the column, false to hide it.</param>
    public Task SetColumnVisibleAsync(string columnKey, bool visible)
    {
        if (_hiddenColumns.Contains(columnKey) != visible) return Task.CompletedTask;
        return ToggleColumnVisibility(columnKey);
    }

    /// <summary>Replaces the column display order. Columns whose keys are not listed keep their
    /// relative order after the listed ones; frozen columns stay the leading block and right-frozen
    /// columns the trailing block, and the order applies inside them.</summary>
    /// <param name="columnKeys">Column keys in the wanted order.</param>
    public async Task SetColumnOrderAsync(IReadOnlyList<string> columnKeys)
    {
        ArgumentNullException.ThrowIfNull(columnKeys);
        _columnOrder.Clear();
        _columnOrder.AddRange(columnKeys);
        _columnOrderFromSaved = false;
        RebuildColumns();
        await RaiseColumnOrderChangedAsync();
    }

    /// <summary>Moves one column so that it sits immediately before another, like the DOM grid's
    /// <c>MoveColumnAsync</c>.</summary>
    /// <param name="columnKey">Key of the column to move.</param>
    /// <param name="beforeKey">Key of the column it should precede; null moves it to the end.</param>
    public async Task MoveColumnAsync(string columnKey, string? beforeKey)
    {
        if (string.Equals(columnKey, beforeKey, StringComparison.Ordinal)) return;
        var order = new List<string>(_allColumns.Count);
        for (var i = 0; i < _allColumns.Count; i++) order.Add(_allColumns[i].Key);
        if (!order.Remove(columnKey)) return;
        var index = beforeKey is null ? -1 : order.IndexOf(beforeKey);
        order.Insert(index < 0 ? order.Count : index, columnKey);
        await SetColumnOrderAsync(order);
    }

    private async Task RaiseColumnOrderChangedAsync()
    {
        var order = BuildColumnKeys();
        if (OnColumnOrderChanged.HasDelegate) await OnColumnOrderChanged.InvokeAsync(order);
        await SaveStateAsync();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    /// <summary>Clears a width the user set by resizing and returns the column to its declared width.</summary>
    /// <param name="key">The column's <see cref="CanvasGridColumn{TItem}.Key"/>.</param>
    public async Task ResetColumnWidth(string key)
    {
        if (string.IsNullOrEmpty(key) || !_columnWidths.Remove(key)) return;
        _columnsDirty = true;
        await SaveStateAsync();
        StateHasChanged();
    }

    /// <summary>Returns the grid to its declared layout: clears the column order overlay, shows every
    /// hidden column and drops user-resized widths, then saves the state.</summary>
    public async Task ResetLayoutAsync()
    {
        _columnOrder.Clear();
        _columnOrderFromSaved = false;
        _hiddenColumns.Clear();
        _columnWidths.Clear();
        RebuildColumns();
        await SaveStateAsync();
        NotifyContext(DataGridChange.Columns);
        StateHasChanged();
    }

    /// <summary>Stores a width the user dragged on a column and persists the layout.</summary>
    /// <param name="key">The stable key of the resized column.</param>
    /// <param name="width">The new width in pixels.</param>
    [JSInvokable]
    public Task OnCanvasColumnResized(string key, double width) => InvokeAsync(async () =>
    {
        if (string.IsNullOrEmpty(key) || !double.IsFinite(width) || width <= 0) return;
        var rounded = Math.Round(width, 2);
        if (_columnWidths.TryGetValue(key, out var current) && Math.Abs(current - rounded) < 0.5) return;
        _columnWidths[key] = rounded;
        await SaveStateAsync();
        NotifyContext(DataGridChange.Columns);
    });

    /// <summary>Moves the displayed column at <paramref name="fromIndex"/> before the column at
    /// <paramref name="beforeIndex"/> (the column count means the end), from a header drag on the
    /// renderer.</summary>
    /// <param name="fromIndex">Displayed index of the dragged column.</param>
    /// <param name="beforeIndex">Displayed index to insert before, or the column count for the end.</param>
    [JSInvokable]
    public async Task OnCanvasMoveColumn(int fromIndex, int beforeIndex)
    {
        if (!ReorderableColumns) return;
        if (fromIndex < 0 || fromIndex >= _gridColumns.Count) return;
        if (beforeIndex < 0 || beforeIndex > _gridColumns.Count) return;
        var key = _gridColumns[fromIndex].Key;
        string? beforeKey = beforeIndex < _gridColumns.Count ? _gridColumns[beforeIndex].Key : null;
        if (string.Equals(key, beforeKey, StringComparison.Ordinal)) return;
        await MoveColumnAsync(key, beforeKey);
    }
}
