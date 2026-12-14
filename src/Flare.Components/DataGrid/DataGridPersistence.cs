using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Flare.Components;

/// <summary>
/// Persists DataGrid state (sorts, filters, column order, hidden columns, column widths, page size,
/// current page) to browser localStorage via <see cref="IBrowserStorage"/>. Enables users to return
/// to their preferred view.
/// </summary>
/// <remarks>
/// State (de)serialization and the SSR/quota/corrupt-payload safety net live in the
/// <see cref="IBrowserStorage"/> adapter, so this type is a thin, key-bound typed wrapper.
/// </remarks>
public sealed class DataGridPersistence<TItem>
{
    private static readonly JsonTypeInfo<DataGridPersistedState> StateJson =
        DataGridJsonContext.Default.DataGridPersistedState;

    private readonly IBrowserStorage _storage;
    private readonly string _storageKey;

    /// <summary>Initializes a new <see cref="DataGridPersistence{TItem}"/> bound to the given storage key.</summary>
    // The default key is a literal on purpose, and must stay one: it names a slot in the reader's
    // browser storage, not an element. Pointing it at the CSS class constant would mean that renaming
    // a class silently orphans every layout anyone had saved.
    public DataGridPersistence(IBrowserStorage storage, string storageKey = "flare-datagrid") // cssaudit:allow-literal - a storage slot, not a class
    {
        _storage = storage;
        _storageKey = storageKey;
    }

    /// <summary>Saves the current grid state to localStorage.</summary>
    public Task SaveAsync(DataGridPersistedState state) =>
        _storage.SetAsync(_storageKey, state, StateJson).AsTask();

    /// <summary>Loads the persisted state from localStorage. Returns null if not found.</summary>
    public Task<DataGridPersistedState?> LoadAsync() =>
        _storage.GetAsync(_storageKey, StateJson).AsTask();

    /// <summary>Clears the persisted state from localStorage.</summary>
    public Task ClearAsync() =>
        _storage.RemoveAsync(_storageKey).AsTask();
}

/// <summary>
/// Serializable state that can be persisted to localStorage.
/// Contains the minimal set of user preferences that should survive page refreshes.
/// </summary>
public sealed class DataGridPersistedState
{
    /// <summary>Active sorts (column key + direction).</summary>
    public List<PersistedSort>? Sorts { get; set; }
    /// <summary>Active text filters (column key -> value).</summary>
    public Dictionary<string, string>? Filters { get; set; }
    /// <summary>Column display order (titles in order).</summary>
    public List<string>? ColumnOrder { get; set; }
    /// <summary>Hidden column keys.</summary>
    public List<string>? HiddenColumns { get; set; }
    /// <summary>Column widths in pixels by column key, as last dragged or resized by the user.</summary>
    public Dictionary<string, double>? ColumnWidths { get; set; }
    /// <summary>Current page index.</summary>
    public int Page { get; set; }
    /// <summary>Rows per page.</summary>
    public int PageSize { get; set; }
}

/// <summary>Serializable sort instruction for persistence.</summary>
public sealed class PersistedSort
{
    /// <summary>Column key/title.</summary>
    public string Key { get; set; } = "";
    /// <summary>Sort direction (Ascending/Descending).</summary>
    public string Direction { get; set; } = "Ascending";
}

/// <summary>The size a reader last dragged a column filter popover to, stored per grid.</summary>
internal sealed class DataGridFilterMenuSizeState
{
    public double Width { get; set; }
    public double Height { get; set; }
}

// CamelCase on purpose: it is the shape BrowserStorage writes through its reflection path, so the
// generated metadata keeps every grid layout already saved in a reader's browser readable.
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(DataGridPersistedState))]
[JsonSerializable(typeof(DataGridFilterMenuSizeState))]
internal partial class DataGridJsonContext : JsonSerializerContext;
