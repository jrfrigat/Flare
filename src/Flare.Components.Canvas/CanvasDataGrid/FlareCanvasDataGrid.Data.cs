using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

// Rows, sorting, filtering and the window the renderer pulls. .NET keeps the data and runs the same
// stateless pipeline the DOM grid uses; the renderer asks for the visible slice only.
public partial class FlareCanvasDataGrid<TItem>
{
    private readonly List<(CanvasGridColumn<TItem> Column, SortDirection Direction)> _sorts = [];
    private readonly Dictionary<string, (string Value, FilterOperator Operator)> _filters = new(StringComparer.Ordinal);
    private readonly Dictionary<CanvasGridColumn<TItem>, ColumnDataType> _typeCache = [];
    private readonly Dictionary<CanvasGridColumn<TItem>, string> _alignCache = [];
    private DataGridColumnStrategies<TItem>? _strategies;
    private List<TItem>? _rowsCache;

    /// <summary>Number of rows after the current filters.</summary>
    internal int RowCount => GetRows().Count;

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
            if (!_gridColumns.Contains(_sorts[i].Column))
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
                var found = false;
                for (var i = 0; i < _gridColumns.Count; i++)
                {
                    if (!string.Equals(_gridColumns[i].Key, key, StringComparison.Ordinal)) continue;
                    found = true;
                    break;
                }
                if (!found) (missing ??= []).Add(key);
            }
            if (missing is not null)
            {
                foreach (var key in missing) _filters.Remove(key);
                changed = true;
            }
        }
        return changed;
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

        if (_sorts.Count == 0 && _filters.Count == 0)
        {
            _rowsCache = list is List<TItem> copy ? copy : [.. list];
            return _rowsCache;
        }

        var filters = BuildFilters();
        var sorts = BuildSorts();
        IReadOnlyList<TItem> sourceList = list as IReadOnlyList<TItem> ?? list.ToList();
        var result = DataGridPipeline<TItem>.Execute(sourceList, sorts, filters, null, null, null, null, 0, int.MaxValue, BuildStrategies());
        _rowsCache = result.Items as List<TItem> ?? result.Items.ToList();
        return _rowsCache;
    }

    private List<DataGridSort> BuildSorts()
    {
        var sorts = new List<DataGridSort>(_sorts.Count);
        foreach (var (column, direction) in _sorts) sorts.Add(new DataGridSort(column.Key, direction));
        return sorts;
    }

    private List<DataGridFilter> BuildFilters()
    {
        var filters = new List<DataGridFilter>(_filters.Count);
        foreach (var (key, filter) in _filters)
            if (!string.IsNullOrEmpty(filter.Value)) filters.Add(new DataGridFilter(key, filter.Operator, filter.Value));
        return filters;
    }

    private DataGridColumnStrategies<TItem> BuildStrategies()
    {
        if (_strategies is not null) return _strategies;
        Dictionary<string, Func<TItem, object?>>? selectors = null;
        Dictionary<string, IDataGridColumnValue<TItem>>? values = null;
        Dictionary<string, ColumnDataType>? types = null;
        for (var i = 0; i < _gridColumns.Count; i++)
        {
            var column = _gridColumns[i];
            var key = column.Key;
            if (column.EffectiveValue is { } selector) (selectors ??= new(StringComparer.Ordinal))[key] = selector;
            if (column.ValueAccessor is { } accessor) (values ??= new(StringComparer.Ordinal))[key] = accessor;
            (types ??= new(StringComparer.Ordinal))[key] = ResolveType(column);
        }
        _strategies = new DataGridColumnStrategies<TItem>
        {
            SortSelectors = selectors,
            FilterSelectors = selectors,
            ColumnValues = values,
            ColumnTypes = types,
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

    private ColumnFilterType FilterKind(CanvasGridColumn<TItem> column)
        => column.FilterType ?? DataGridValueFormatter.ToFilterType(ResolveType(column));

    private string FilterInputType(CanvasGridColumn<TItem> column) => FilterKind(column) switch
    {
        ColumnFilterType.Number => "number",
        ColumnFilterType.Date => "date",
        _ => "text",
    };

    private string? FilterText(CanvasGridColumn<TItem> column)
        => _filters.TryGetValue(column.Key, out var filter) && filter.Value.Length > 0 ? filter.Value : null;

    private void InvalidateRows(bool resetScroll)
    {
        _rowsCache = null;
        _revision++;
        _rowsDirty = true;
        if (resetScroll) _pendingResetScroll = true;
    }

    internal async Task OnFilterInputAsync(int columnIndex, string? value)
    {
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count) return;
        var column = _gridColumns[columnIndex];
        if (string.IsNullOrEmpty(value))
        {
            _filters.Remove(column.Key);
        }
        else
        {
            var op = FilterKind(column) == ColumnFilterType.Text ? FilterOperator.Contains : FilterOperator.Equals;
            _filters[column.Key] = (value, op);
        }
        InvalidateRows(resetScroll: true);
        StateHasChanged();
        await OnFilterChanged.InvokeAsync(BuildFilters());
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

    /// <summary>Applies a header sort click from the renderer (or a test): a plain click cycles the column
    /// ascending, descending, unsorted; Shift adds, flips or removes it in the sort stack.</summary>
    /// <param name="columnIndex">Index of the column in display order.</param>
    /// <param name="additive">True for the additive (Shift) gesture.</param>
    [JSInvokable]
    public async Task OnCanvasSort(int columnIndex, bool additive)
    {
        if (columnIndex < 0 || columnIndex >= _gridColumns.Count) return;
        var column = _gridColumns[columnIndex];
        if (!column.Sortable) return;
        ApplySort(column, additive);
        InvalidateRows(resetScroll: true);
        StateHasChanged();
        await OnSortChanged.InvokeAsync(BuildSorts());
    }

    /// <summary>Returns the display texts of the requested row and column rectangle, row-major. Rows are
    /// positions in the current filtered and sorted set; out-of-range cells come back empty.</summary>
    /// <param name="firstRow">First row index in the displayed set.</param>
    /// <param name="rowCount">Number of rows requested.</param>
    /// <param name="firstCol">First column index in display order.</param>
    /// <param name="colCount">Number of columns requested.</param>
    [JSInvokable]
    public Task<string[]> RequestCanvasWindow(int firstRow, int rowCount, int firstCol, int colCount)
    {
        var rows = GetRows();
        var columns = _gridColumns;
        if (rowCount <= 0 || colCount <= 0 || rows.Count == 0 || columns.Count == 0)
            return Task.FromResult(Array.Empty<string>());
        var cells = new string[rowCount * colCount];
        var culture = CultureInfo.CurrentCulture;
        for (var r = 0; r < rowCount; r++)
        {
            var rowIndex = firstRow + r;
            var hasRow = rowIndex >= 0 && rowIndex < rows.Count;
            var item = hasRow ? rows[rowIndex] : default;
            for (var c = 0; c < colCount; c++)
            {
                var colIndex = firstCol + c;
                var text = string.Empty;
                if (hasRow && colIndex >= 0 && colIndex < columns.Count)
                {
                    var column = columns[colIndex];
                    if (column.Value is not null || column.ValueAccessor is not null)
                        text = FormatCellText(column, item!, column.GetValue(item!));
                }
                cells[r * colCount + c] = text;
            }
        }
        return Task.FromResult(cells);
    }

    internal string FormatCellText(CanvasGridColumn<TItem> column, TItem item, object? value)
        => DataGridValueFormatter.FormatText(value, ResolveType(column), column.Format, column.NullText, CultureInfo.CurrentCulture);

    /// <summary>Raises <see cref="RowClick"/> for the displayed row at <paramref name="row"/>.</summary>
    /// <param name="row">Zero-based row index in the displayed set.</param>
    [JSInvokable]
    public Task OnCanvasRowClick(int row)
    {
        if (!RowClick.HasDelegate) return Task.CompletedTask;
        var rows = GetRows();
        if (row < 0 || row >= rows.Count) return Task.CompletedTask;
        return RowClick.InvokeAsync(rows[row]);
    }
}
