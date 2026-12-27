using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Rows, sorting and the window the renderer pulls. .NET keeps the data and runs the same stateless
// pipeline the DOM grid uses; the renderer asks for the visible slice only. Filtering lives in
// FlareCanvasDataGrid.Filtering.cs.
public partial class FlareCanvasDataGrid<TItem>
{
    private readonly List<(CanvasGridColumn<TItem> Column, SortDirection Direction)> _sorts = [];
    private readonly Dictionary<CanvasGridColumn<TItem>, ColumnDataType> _typeCache = [];
    private readonly Dictionary<CanvasGridColumn<TItem>, string> _alignCache = [];
    private DataGridColumnStrategies<TItem>? _strategies;
    private List<TItem>? _rowsCache;
    private string? _quickFilterText;

    /// <summary>Number of rows the renderer shows: the current page when paging, the whole filtered
    /// set otherwise.</summary>
    internal int RowCount => GetDisplayedRows().Count;

    /// <summary>Columns in display order (frozen first).</summary>
    internal IReadOnlyList<CanvasGridColumn<TItem>> DisplayedColumns => _gridColumns;

    /// <summary>Active sorts in apply order.</summary>
    internal IReadOnlyList<DataGridSort> ActiveSorts => BuildSorts();

    // Drops sort stack entries and filters whose column disappeared from a replaced column list.
    private bool RemoveMissingColumnState()
    {
        var changed = false;
        for (var i = _sorts.Count - 1; i >= 0; i--)
        {
            if (!_allColumns.Contains(_sorts[i].Column))
            {
                _sorts.RemoveAt(i);
                changed = true;
            }
        }
        if (_filters.Count > 0)
        {
            List<string>? missing = null;
            foreach (var key in _filters.Keys)
            {
                if (!HasColumn(key)) (missing ??= []).Add(key);
            }
            if (missing is not null)
            {
                foreach (var key in missing) _filters.Remove(key);
                changed = true;
            }
        }
        if (_typedFilters.Count > 0)
        {
            List<string>? missing = null;
            foreach (var key in _typedFilters.Keys)
            {
                if (!HasColumn(key)) (missing ??= []).Add(key);
            }
            if (missing is not null)
            {
                foreach (var key in missing) _typedFilters.Remove(key);
                changed = true;
            }
        }
        return changed;
    }

    private bool HasColumn(string key)
    {
        for (var i = 0; i < _allColumns.Count; i++)
            if (string.Equals(_allColumns[i].Key, key, StringComparison.Ordinal)) return true;
        return false;
    }

    // Filtered and sorted rows, cached until the items, columns, sorts or filters change. One pass of
    // the shared DataGridPipeline, so sorting and filtering behave like the DOM grid.
    internal List<TItem> GetRows()
    {
        if (_rowsCache is not null) return _rowsCache;
        var source = Items;
        IList<TItem> list;
        if (source is null) list = Array.Empty<TItem>();
        else if (source is IList<TItem> asList) list = asList;
        else list = source.ToList();

        var filters = BuildFilters();
        var quick = BuildQuickFilter();
        if (_sorts.Count == 0 && filters.Count == 0 && _advancedTree is null && quick is null)
        {
            _rowsCache = list is List<TItem> copy ? copy : [.. list];
            return _rowsCache;
        }

        var sorts = BuildSorts();
        IReadOnlyList<TItem> sourceList = list as IReadOnlyList<TItem> ?? list.ToList();
        var result = DataGridPipeline<TItem>.Execute(sourceList, sorts, filters, _advancedTree, quick, null, null, 0, int.MaxValue, BuildStrategies());
        _rowsCache = result.Items as List<TItem> ?? result.Items.ToList();
        return _rowsCache;
    }

    // The QuickFilter predicate and the text of ApplyQuickFilter combine with AND; every visible
    // column's formatted text is searched case-insensitively.
    private Func<TItem, bool>? BuildQuickFilter()
    {
        var predicate = QuickFilter;
        var text = string.IsNullOrWhiteSpace(_quickFilterText) ? null : _quickFilterText;
        if (text is null) return predicate;
        Func<TItem, bool> textMatch = item => RowTextContains(item, text);
        return predicate is null ? textMatch : item => predicate(item) && textMatch(item);
    }

    private bool RowTextContains(TItem item, string text)
    {
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            if (!column.HasValue || column.IndexedValue is not null) continue;
            var value = column.GetValue(item);
            var formatted = DataGridValueFormatter.FormatText(value, ResolveType(column), column.Format, column.NullText, FormattingCulture);
            if (formatted.Contains(text, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    private List<DataGridSort> BuildSorts()
    {
        var sorts = new List<DataGridSort>(_sorts.Count);
        foreach (var (column, direction) in _sorts) sorts.Add(new DataGridSort(column.Key, direction));
        return sorts;
    }

    private DataGridColumnStrategies<TItem> BuildStrategies()
    {
        if (_strategies is not null) return _strategies;
        Dictionary<string, Func<TItem, object?>>? selectors = null;
        Dictionary<string, IDataGridColumnValue<TItem>>? values = null;
        Dictionary<string, ColumnDataType>? types = null;
        Dictionary<string, Comparison<TItem>>? comparers = null;
        Dictionary<string, Func<TItem, string, bool>>? filters = null;
        for (var i = 0; i < _allColumns.Count; i++)
        {
            var column = _allColumns[i];
            var key = column.Key;
            if (column.EffectiveValue is { } selector) (selectors ??= new(StringComparer.Ordinal))[key] = selector;
            if (column.ValueAccessor is { } accessor) (values ??= new(StringComparer.Ordinal))[key] = accessor;
            (types ??= new(StringComparer.Ordinal))[key] = ResolveType(column);
            if (column.SortComparison is { } comparison) (comparers ??= new(StringComparer.Ordinal)).TryAdd(key, comparison);
            if (column.FilterFunc is { } predicate) (filters ??= new(StringComparer.Ordinal)).TryAdd(key, predicate);
        }
        _strategies = new DataGridColumnStrategies<TItem>
        {
            SortSelectors = selectors,
            FilterSelectors = selectors,
            ColumnValues = values,
            ColumnTypes = types,
            SortComparers = comparers,
            ColumnFilters = filters,
        };
        return _strategies;
    }

    // Resolves a column's effective data type: the declared one, or the type of the first non-null
    // value. A selector that throws on a row is skipped, the same guard the DOM grid applies.
    internal ColumnDataType ResolveType(CanvasGridColumn<TItem> column)
    {
        if (column.Type != ColumnDataType.Auto) return column.Type;
        if (_typeCache.TryGetValue(column, out var cached)) return cached;
        object? sample = null;
        if (Items is { } items && column.EffectiveValue is { } selector)
        {
            foreach (var item in items)
            {
                try { sample = selector(item); }
                catch { continue; }
                if (sample is not null) break;
            }
        }
        var type = DataGridValueFormatter.Infer(sample?.GetType());
        _typeCache[column] = type;
        return type;
    }

    internal string AlignKeyword(CanvasGridColumn<TItem> column)
    {
        if (_alignCache.TryGetValue(column, out var cached)) return cached;
        var type = ResolveType(column);
        var align = column.Align ?? (type == ColumnDataType.Number ? ColumnAlign.End
            : type == ColumnDataType.Boolean ? ColumnAlign.Center
            : ColumnAlign.Start);
        var keyword = align switch
        {
            ColumnAlign.Center => "center",
            ColumnAlign.End => "end",
            _ => "start",
        };
        _alignCache[column] = keyword;
        return keyword;
    }

    private void InvalidateRows(bool resetScroll)
    {
        _rowsCache = null;
        _pageRowsCache = null;
        _revision++;
        _rowsDirty = true;
        if (resetScroll) _pendingResetScroll = true;
    }

    private void ApplySort(CanvasGridColumn<TItem> column, bool additive)
    {
        if (additive)
        {
            var existing = _sorts.FindIndex(s => string.Equals(s.Column.Key, column.Key, StringComparison.Ordinal));
            if (existing >= 0)
            {
                var (col, dir) = _sorts[existing];
                if (dir == SortDirection.Ascending) _sorts[existing] = (col, SortDirection.Descending);
                else _sorts.RemoveAt(existing);
            }
            else
            {
                _sorts.Add((column, SortDirection.Ascending));
            }
        }
        else if (_sorts.Count == 1 && string.Equals(_sorts[0].Column.Key, column.Key, StringComparison.Ordinal))
        {
            if (_sorts[0].Direction == SortDirection.Ascending) _sorts[0] = (_sorts[0].Column, SortDirection.Descending);
            else _sorts.Clear();
        }
        else
        {
            _sorts.Clear();
            _sorts.Add((column, SortDirection.Ascending));
        }
        _sortsDirty = true;
    }

    /// <summary>Applies a sort like a header click on <paramref name="column"/>: a plain call cycles the
    /// column ascending, descending, unsorted; <paramref name="shift"/> adds, flips or removes it in the
    /// sort stack, like the DOM grid's <c>SortByAsync</c>.</summary>
    /// <param name="column">A column of <see cref="ColumnDefinitions"/>.</param>
    /// <param name="shift">True to sort additively (keep the other columns in the stack).</param>
    public async Task SortByAsync(CanvasGridColumn<TItem> column, bool shift = false)
    {
        ArgumentNullException.ThrowIfNull(column);
        if (!_allColumns.Contains(column) || column.IndexedValue is not null) return;
        CancelCellEditSilently();
        ApplySort(column, shift);
        _page = 0;
        InvalidateRows(resetScroll: true);
        _sortsDirty = true;
        StateHasChanged();
        await OnSortChanged.InvokeAsync(BuildSorts());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Sort | DataGridChange.Page);
    }

    /// <summary>Replaces the sort stack in one step, like the DOM grid's <c>SetSortsAsync</c>. Keys
    /// that match no column are dropped; a <see cref="SortDirection.None"/> entry removes that column
    /// from the stack.</summary>
    /// <param name="sorts">The sorts to apply, outermost first.</param>
    public async Task SetSortsAsync(IReadOnlyList<DataGridSort> sorts)
    {
        ArgumentNullException.ThrowIfNull(sorts);
        _sorts.Clear();
        for (var i = 0; i < sorts.Count; i++)
        {
            var sort = sorts[i];
            if (sort.Direction == SortDirection.None) continue;
            var column = FindColumnByKey(sort.Key);
            if (column is not null && column.IndexedValue is null) _sorts.Add((column, sort.Direction));
        }
        CancelCellEditSilently();
        _page = 0;
        InvalidateRows(resetScroll: true);
        _sortsDirty = true;
        StateHasChanged();
        await OnSortChanged.InvokeAsync(BuildSorts());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Sort | DataGridChange.Page);
    }

    /// <summary>Applies a header sort click from the renderer: a plain click cycles the column ascending,
    /// descending, unsorted; Shift adds, flips or removes it in the sort stack.</summary>
    /// <param name="columnIndex">Index of the column in display order.</param>
    /// <param name="additive">True for the additive (Shift) gesture.</param>
    [JSInvokable]
    public async Task OnCanvasSort(int columnIndex, bool additive)
    {
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count) return;
        var column = _gridColumns[columnIndex];
        if (!column.Sortable || column.IndexedValue is not null) return;
        CancelCellEditSilently();
        ApplySort(column, additive);
        _page = 0;
        InvalidateRows(resetScroll: true);
        _sortsDirty = true;
        StateHasChanged();
        await OnSortChanged.InvokeAsync(BuildSorts());
        await SaveStateAsync();
        NotifyContext(DataGridChange.Sort | DataGridChange.Page);
    }

    /// <summary>Returns the display texts of the requested row and column rectangle, row-major. Rows are
    /// positions in the current displayed set (the current page when paging); out-of-range cells come
    /// back empty.</summary>
    /// <param name="firstRow">First row index in the displayed set.</param>
    /// <param name="rowCount">Number of rows requested.</param>
    /// <param name="firstCol">First column index in display order.</param>
    /// <param name="colCount">Number of columns requested.</param>
    [JSInvokable]
    public Task<string[]> RequestCanvasWindow(int firstRow, int rowCount, int firstCol, int colCount) =>
        Task.FromResult(BuildCanvasWindow(firstRow, rowCount, firstCol, colCount, includeStates: false).Texts);

    /// <summary>Returns the display texts and the semantic cell states of the requested row and column
    /// rectangle, row-major. Rows are positions in the current displayed set (the current page when
    /// paging); out-of-range cells come back empty with the normal state.</summary>
    /// <param name="firstRow">First row index in the displayed set.</param>
    /// <param name="rowCount">Number of rows requested.</param>
    /// <param name="firstCol">First column index in display order.</param>
    /// <param name="colCount">Number of columns requested.</param>
    [JSInvokable]
    public Task<CanvasGridWindow> RequestCanvasWindowData(int firstRow, int rowCount, int firstCol, int colCount) =>
        Task.FromResult(BuildCanvasWindow(firstRow, rowCount, firstCol, colCount, includeStates: true));

    private CanvasGridWindow BuildCanvasWindow(int firstRow, int rowCount, int firstCol, int colCount, bool includeStates)
    {
        var rows = GetDisplayedRows();
        var columns = _gridColumns;
        if (rowCount <= 0 || colCount <= 0 || rows.Count == 0 || columns.Count == 0)
            return new CanvasGridWindow(Array.Empty<string>(), Array.Empty<int>());
        var cells = new string[rowCount * colCount];
        int[]? states = includeStates ? new int[cells.Length] : null;
        for (var r = 0; r < rowCount; r++)
        {
            var rowIndex = firstRow + r;
            var hasRow = rowIndex >= 0 && rowIndex < rows.Count;
            var item = hasRow ? rows[rowIndex] : default;
            var globalRow = GlobalRowIndex(rowIndex);
            for (var c = 0; c < colCount; c++)
            {
                var colIndex = firstCol + c;
                var text = string.Empty;
                var state = 0;
                if (hasRow && colIndex >= 0 && colIndex < columns.Count)
                {
                    var column = columns[colIndex];
                    if (column.HasValue)
                        text = FormatCellText(column, item!, column.GetValue(item!, globalRow));
                    if (states is not null && column.CellState is { } cellState)
                        state = (int)cellState(item!);
                }
                var cell = r * colCount + c;
                cells[cell] = text;
                if (states is not null) states[cell] = state;
            }
        }
        return new CanvasGridWindow(cells, states ?? Array.Empty<int>());
    }

    internal string FormatCellText(CanvasGridColumn<TItem> column, TItem item, object? value)
        => DataGridValueFormatter.FormatText(value, ResolveType(column), column.Format, column.NullText, FormattingCulture);

    // Formats the cell at a position in the displayed set; an IndexedValue column receives the row's
    // position in the filtered and sorted set, counting across pages.
    internal string FormatCellTextAt(CanvasGridColumn<TItem> column, TItem item, int displayedRowIndex)
        => FormatCellText(column, item, column.GetValue(item, GlobalRowIndex(displayedRowIndex)));
}
