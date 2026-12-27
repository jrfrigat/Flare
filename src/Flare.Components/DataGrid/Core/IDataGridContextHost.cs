using System.Diagnostics.CodeAnalysis;

namespace Flare.Components;

// The grid a DataGridContext drives: its state reads and commands. FlareDataGrid and the canvas grid
// (FlareCanvasDataGrid, in a separate package) both implement it, so the companion controls - pager,
// column picker, export, quick filter, filter builder and presets - bind to either grid through the
// same context without knowing which renderer is behind it.
internal interface IDataGridContextHost<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties | DynamicallyAccessedMemberTypes.PublicFields)] TItem>
{
    IReadOnlyList<DataGridColumn<TItem>> Columns { get; }
    IReadOnlyList<DataGridColumn<TItem>> VisibleColumns { get; }
    IReadOnlyCollection<string> HiddenColumnKeys { get; }
    IReadOnlyList<(string Key, string Title)> PickableColumns { get; }
    IReadOnlyList<(string Key, string Title)> FilterableColumns { get; }
    IReadOnlyList<DataGridSort> Sorts { get; }
    IReadOnlyDictionary<string, string> Filters { get; }
    IReadOnlyDictionary<string, DataGridFilter> TypedFilters { get; }
    DataGridFilterGroup? AdvancedFilter { get; }
    string? QuickFilterText { get; }
    int CurrentPage { get; }
    int EffectivePageSize { get; }
    int PageCount { get; }
    int FilteredCount { get; }
    bool PagingEnabled { get; }
    IReadOnlyList<int> RowsPerPageOptions { get; }
    IReadOnlySet<TItem> SelectedItems { get; }
    IReadOnlyList<string> GroupKeys { get; }
    string? RowsLabel { get; }

    DataGridState<TItem> Snapshot();
    DataGridExportData<TItem> GetExportData(string fileName);

    Task SortByAsync(string columnKey, bool additive);
    Task SetSortsAsync(IReadOnlyList<DataGridSort> sorts);
    Task FilterAsync(string columnKey, string? value);
    Task SetTypedFilterAsync(string columnKey, DataGridFilter? filter);
    Task SetQuickFilterAsync(string? text);
    Task ApplyAdvancedFilterAsync(DataGridFilterGroup? filter);
    Task ClearFiltersAsync();
    Task GoToPageAsync(int page);
    Task SetPageSizeAsync(int size);
    Task SetColumnVisibleAsync(string columnKey, bool visible);
    Task ToggleColumnAsync(string columnKey);
    Task SetColumnOrderAsync(IReadOnlyList<string> columnKeys);
    Task MoveColumnAsync(string columnKey, string? beforeKey);
    Task SetSelectedAsync(TItem item, bool selected);
    Task SetSelectionAsync(IEnumerable<TItem> items);
    Task SelectAllAsync();
    Task ClearSelectionAsync();
    Task ResetAsync();
    Task RefreshAsync();
}
