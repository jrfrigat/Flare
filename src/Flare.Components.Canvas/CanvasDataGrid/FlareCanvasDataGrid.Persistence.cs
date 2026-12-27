using Microsoft.AspNetCore.Components;

namespace Flare.Components;

// State persistence under PersistStateKey with the same DataGridPersistedState contract the DOM grid
// writes: sorts, text filters, column order (with saved-order anchoring for newly declared columns),
// hidden columns, user-resized widths, page size and current page. One key can be shared between a
// FlareDataGrid and a FlareCanvasDataGrid over the same columns.
public partial class FlareCanvasDataGrid<TItem>
{
    private DataGridPersistence<TItem>? _persistence;
    private bool _persistenceLoaded;
    private List<(string Key, SortDirection Direction)>? _restoredSorts;

    /// <inheritdoc />
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        if (string.IsNullOrEmpty(PersistStateKey)) return;
        _persistence = new DataGridPersistence<TItem>(Storage, PersistStateKey);
        var saved = await _persistence.LoadAsync();
        if (saved is not null) ApplyRestoredState(saved);
        _persistenceLoaded = true;
    }

    private void ApplyRestoredState(DataGridPersistedState saved)
    {
        if (saved.Sorts is { Count: > 0 })
        {
            _restoredSorts = new List<(string, SortDirection)>(saved.Sorts.Count);
            foreach (var sort in saved.Sorts)
            {
                if (string.IsNullOrEmpty(sort.Key)) continue;
                var direction = Enum.TryParse<SortDirection>(sort.Direction, true, out var parsed)
                    ? parsed : SortDirection.Ascending;
                if (direction == SortDirection.None) continue;
                _restoredSorts.Add((sort.Key, direction));
            }
        }
        if (saved.Filters is { Count: > 0 })
        {
            foreach (var (key, value) in saved.Filters)
                if (!string.IsNullOrEmpty(key)) _filters[key] = value;
        }
        if (saved.ColumnOrder is { Count: > 0 })
        {
            _columnOrder.Clear();
            _columnOrder.AddRange(saved.ColumnOrder);
            _columnOrderFromSaved = true;
        }
        if (saved.HiddenColumns is { Count: > 0 })
        {
            foreach (var key in saved.HiddenColumns)
                if (!string.IsNullOrEmpty(key)) _hiddenColumns.Add(key);
        }
        if (saved.ColumnWidths is { Count: > 0 })
        {
            _columnWidths.Clear();
            foreach (var (key, width) in saved.ColumnWidths)
            {
                if (!string.IsNullOrEmpty(key) && double.IsFinite(width) && width > 0)
                    _columnWidths[key] = width;
            }
        }
        if (saved.PageSize > 0)
        {
            _currentPageSize = saved.PageSize;
            _pageSizeInitialized = true;
        }
        if (saved.Page > 0) _page = saved.Page;
        // When columns were already built (the storage call completed after the first parameter set),
        // the restored order, hidden set, widths and sorts reach the layout now; otherwise the first
        // EnsureColumns rebuilds with them.
        if (_columnsSource is not null) RebuildColumns();
    }

    // Consumes the sorts restored from storage once the columns exist (a saved sort whose column is
    // gone or not sortable is dropped, like the DOM grid does).
    private void ApplyRestoredSorts()
    {
        if (_restoredSorts is null || _allColumns.Count == 0) return;
        _sorts.Clear();
        foreach (var (key, direction) in _restoredSorts)
        {
            var column = FindColumnByKey(key);
            if (column is not null && column.Sortable) _sorts.Add((column, direction));
        }
        _restoredSorts = null;
        _sortsDirty = true;
    }

    private async Task SaveStateAsync()
    {
        if (_persistence is null || !_persistenceLoaded) return;
        var sorts = new List<PersistedSort>(_sorts.Count);
        foreach (var (column, direction) in _sorts)
            sorts.Add(new PersistedSort { Key = column.Key, Direction = direction.ToString() });
        var state = new DataGridPersistedState
        {
            Sorts = sorts,
            Filters = new Dictionary<string, string>(_filters),
            ColumnOrder = BuildColumnKeys(),
            HiddenColumns = [.. _hiddenColumns],
            ColumnWidths = _columnWidths.Count > 0
                ? new Dictionary<string, double>(_columnWidths, StringComparer.Ordinal)
                : null,
            Page = _page,
            PageSize = _effectivePageSize,
        };
        await _persistence.SaveAsync(state);
    }
}
