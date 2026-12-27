namespace Flare.Components;

// The shared DataGrid context contract: the canvas grid exposes the same reads and commands as the
// DOM grid through DataGridContext, so the companion controls - export, column picker, pager, quick
// filter, filter builder and presets - bind to either grid without knowing which renderer is behind it.
public partial class FlareCanvasDataGrid<TItem> : IDataGridContextHost<TItem>
{
    private readonly DataGridContext<TItem> _ownContext = new();
    private DataGridContext<TItem>? _attachedContext;
    private List<DataGridColumn<TItem>> _descriptorAll = [];
    private List<DataGridColumn<TItem>> _descriptorVisible = [];

    /// <summary>The context actually in force: <see cref="Context"/> when one was supplied, otherwise
    /// the grid's own. Never null, and stable for as long as <see cref="Context"/> is.</summary>
    public DataGridContext<TItem> ActiveContext => Context ?? _ownContext;

    private void SyncContext()
    {
        var active = ActiveContext;
        if (ReferenceEquals(_attachedContext, active)) return;
        _attachedContext?.Detach(this);
        active.Attach(this);
        _attachedContext = active;
    }

    internal void NotifyContext(DataGridChange change) => _attachedContext?.Raise(change);

    // Projects the canvas columns onto DataGridColumn descriptors once per column layout change, so
    // the context reads (Columns, VisibleColumns, Snapshot) match the DOM grid's shape.
    private void RebuildColumnDescriptors()
    {
        _descriptorAll = new List<DataGridColumn<TItem>>(_allColumns.Count);
        for (var i = 0; i < _allColumns.Count; i++) _descriptorAll.Add(ToDescriptor(_allColumns[i]));
        _descriptorVisible = new List<DataGridColumn<TItem>>(_gridColumns.Count);
        for (var i = 0; i < _gridColumns.Count; i++) _descriptorVisible.Add(ToDescriptor(_gridColumns[i]));
    }

    private static DataGridColumn<TItem> ToDescriptor(CanvasGridColumn<TItem> column) => new()
    {
        Id = column.Id,
        Title = column.Title,
        SortKey = column.SortKey,
        Value = column.IndexedValue is null ? column.Value : null,
        ValueAccessor = column.ValueAccessor,
        Type = column.Type,
        Format = column.Format,
        NullText = column.NullText,
        Align = column.Align,
        Sortable = column.Sortable,
        Filterable = column.Filterable,
        FilterType = column.FilterType,
        FilterOptions = column.FilterOptions,
        Frozen = column.Frozen,
        FrozenRight = column.FrozenRight,
        Width = column.Width,
        Resizable = column.Resizable,
        Editable = column.Editable,
        FilterDebounceMs = column.FilterDebounceMs,
        SortComparison = column.SortComparison,
        FilterFunc = column.FilterFunc,
        ExcludeFromCellSelection = column.ExcludeFromCellSelection,
    };

    IReadOnlyList<DataGridColumn<TItem>> IDataGridContextHost<TItem>.Columns => _descriptorAll;

    IReadOnlyList<DataGridColumn<TItem>> IDataGridContextHost<TItem>.VisibleColumns => _descriptorVisible;

    IReadOnlyCollection<string> IDataGridContextHost<TItem>.HiddenColumnKeys => _hiddenColumns;

    IReadOnlyList<(string Key, string Title)> IDataGridContextHost<TItem>.PickableColumns => _pickableColumns;

    IReadOnlyList<(string Key, string Title)> IDataGridContextHost<TItem>.FilterableColumns => _filterableColumns;

    IReadOnlyList<DataGridSort> IDataGridContextHost<TItem>.Sorts => BuildSorts();

    IReadOnlyDictionary<string, string> IDataGridContextHost<TItem>.Filters => _filters;

    IReadOnlyDictionary<string, DataGridFilter> IDataGridContextHost<TItem>.TypedFilters => _typedFilters;

    DataGridFilterGroup? IDataGridContextHost<TItem>.AdvancedFilter => _advancedTree;

    string? IDataGridContextHost<TItem>.QuickFilterText => _quickFilterText;

    int IDataGridContextHost<TItem>.CurrentPage => _page;

    int IDataGridContextHost<TItem>.EffectivePageSize => EffectivePageSize;

    int IDataGridContextHost<TItem>.PageCount => PageCount;

    int IDataGridContextHost<TItem>.FilteredCount => GetRows().Count;

    bool IDataGridContextHost<TItem>.PagingEnabled => PagingEnabled;

    IReadOnlyList<int> IDataGridContextHost<TItem>.RowsPerPageOptions => RowsPerPageOptions;

    IReadOnlySet<TItem> IDataGridContextHost<TItem>.SelectedItems => _selection;

    IReadOnlyList<string> IDataGridContextHost<TItem>.GroupKeys => [];

    string? IDataGridContextHost<TItem>.RowsLabel => RowsLabel;

    DataGridState<TItem> IDataGridContextHost<TItem>.Snapshot() => new()
    {
        Columns = _descriptorAll,
        VisibleColumns = _descriptorVisible,
        Sorts = BuildSorts(),
        Filters = new Dictionary<string, string>(_filters),
        TypedFilters = new Dictionary<string, DataGridFilter>(_typedFilters),
        AdvancedFilter = _advancedTree,
        Page = _page,
        PageSize = _effectivePageSize,
        TotalCount = GetRows().Count,
        SelectedItems = new HashSet<TItem>(_selection),
        GroupKeys = [],
        ColumnOrder = BuildColumnKeys(),
        HiddenColumns = new HashSet<string>(_hiddenColumns, StringComparer.Ordinal),
        BatchEditingItems = new HashSet<TItem>(_batchEditingItems),
        QuickFilter = QuickFilter,
    };

    Task IDataGridContextHost<TItem>.SortByAsync(string columnKey, bool additive)
    {
        var column = FindColumnByKey(columnKey);
        return column is null ? Task.CompletedTask : SortByAsync(column, additive);
    }

    Task IDataGridContextHost<TItem>.FilterAsync(string columnKey, string? value) =>
        FilterByAsync(columnKey, value);

    Task IDataGridContextHost<TItem>.SetQuickFilterAsync(string? text) => ApplyQuickFilter(text);

    Task IDataGridContextHost<TItem>.ApplyAdvancedFilterAsync(DataGridFilterGroup? filter) =>
        filter is null ? ClearAdvancedFilter() : ApplyAdvancedFilter(filter);

    Task IDataGridContextHost<TItem>.ClearFiltersAsync() => ClearAllFiltersAsync();

    Task IDataGridContextHost<TItem>.SetSelectedAsync(TItem item, bool selected) =>
        SetRowSelectedAsync(item, selected);

    Task IDataGridContextHost<TItem>.ResetAsync() => ResetQueryAsync();
}
