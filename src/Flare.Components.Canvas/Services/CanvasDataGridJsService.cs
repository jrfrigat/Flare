using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Flare.Components.Services;

namespace Flare.Components.Canvas.Services;

/// <summary>
/// Typed JS interop for <see cref="FlareCanvasDataGrid{TItem}"/>: attaches the canvas renderer to the
/// grid host, pushes column, sort and row metadata, and detaches it on dispose. Failures are best
/// effort - a renderer that cannot start (prerendering, a dropped circuit, a stale cached script) leaves
/// the markup in place instead of throwing into the page.
/// </summary>
public interface ICanvasDataGridJsService
{
    /// <summary>Attaches the renderer to <paramref name="host"/>.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="dotNetRef">Reference the renderer calls back for windows, sort, selection, copy and edits.</param>
    /// <param name="rowCount">Number of filtered rows.</param>
    /// <param name="sortUpPath">SVG path data of the ascending sort icon.</param>
    /// <param name="sortDownPath">SVG path data of the descending sort icon.</param>
    /// <param name="rowOverscan">Rows prefetched above and below the visible rows.</param>
    /// <param name="boolOnPath">SVG path data of the checked boolean-cell icon.</param>
    /// <param name="boolOffPath">SVG path data of the unchecked boolean-cell icon.</param>
    ValueTask AttachAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference host, DotNetObjectReference<T> dotNetRef, int rowCount, string sortUpPath, string sortDownPath, int rowOverscan,
        string boolOnPath, string boolOffPath) where T : class;

    /// <summary>Pushes the column descriptors (parallel arrays, display order) to the renderer.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="keys">Column keys.</param>
    /// <param name="titles">Column header texts.</param>
    /// <param name="widths">Column width CSS lengths (<c>180px</c>, <c>10rem</c>, <c>20%</c> ...);
    /// empty or zero sizes the column from its title.</param>
    /// <param name="aligns">Alignment keywords: <c>start</c>, <c>center</c> or <c>end</c>.</param>
    /// <param name="frozen">Leading-frozen flags.</param>
    /// <param name="frozenRight">Trailing-frozen flags; the flagged columns are the trailing block.</param>
    /// <param name="resizable">Resizable flags.</param>
    /// <param name="sortable">Sortable flags.</param>
    /// <param name="editable">Editable flags.</param>
    /// <param name="selectable">Cell-selection flags.</param>
    /// <param name="filterMenu">Flags for columns showing a menu filter trigger in the header.</param>
    /// <param name="booleanColumn">Flags for boolean columns drawn as check-box icons.</param>
    ValueTask SetColumnsAsync(ElementReference host, string[] keys, string[] titles, string[] widths, string[] aligns,
        bool[] frozen, bool[] frozenRight, bool[] resizable, bool[] sortable, bool[] editable, bool[] selectable, bool[] filterMenu, bool[] booleanColumn);

    /// <summary>Pushes each column's optional second header line and dimmed-header flag, aligned with
    /// the columns last pushed by <see cref="SetColumnsAsync"/>.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="subtitles">Second header line of each column, row aligned with the columns; empty for none.</param>
    /// <param name="headerDisabled">Dimmed-header flags, row aligned with the columns.</param>
    ValueTask SetColumnHeadersAsync(ElementReference host, string[] subtitles, bool[] headerDisabled) => ValueTask.CompletedTask;

    /// <summary>Tells the renderer whether dragging a column header reorders the columns.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="reorderable">True when <c>ReorderableColumns</c> is set.</param>
    ValueTask SetReorderableAsync(ElementReference host, bool reorderable) => ValueTask.CompletedTask;

    /// <summary>Pushes the row-selection mode and the displayed selected row indices to the renderer.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="selectionMode">0 = none, 1 = single, 2 = multiple.</param>
    /// <param name="selectedRows">Displayed row indices that are selected, ascending.</param>
    ValueTask SetSelectionAsync(ElementReference host, int selectionMode, int[] selectedRows);

    /// <summary>Tells the renderer whether the grid is in single-cell editing mode, where Enter, Tab and
    /// Escape are handled by the cell editor instead of the grid.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="cellEditMode">True in <c>DataGridEditMode.Cell</c>.</param>
    ValueTask SetEditModeAsync(ElementReference host, bool cellEditMode);

    /// <summary>Pushes the active sort state to the renderer.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="columns">Sorted column indices in priority order.</param>
    /// <param name="descending">Descending flags aligned with <paramref name="columns"/>.</param>
    ValueTask SetSortAsync(ElementReference host, int[] columns, bool[] descending);

    /// <summary>Pushes the row count and data revision; a new revision invalidates the cached window.</summary>
    /// <param name="host">Root element of the grid.</param>
    /// <param name="rowCount">Number of filtered rows.</param>
    /// <param name="revision">Data revision.</param>
    /// <param name="resetScroll">True to return the scroll position to the top-left.</param>
    ValueTask SetRowsAsync(ElementReference host, int rowCount, int revision, bool resetScroll);

    /// <summary>Asks the renderer to re-read the computed styles of the style probe and redraw.</summary>
    /// <param name="host">Root element of the grid.</param>
    ValueTask RefreshThemeAsync(ElementReference host);

    /// <summary>Selects all selectable cells of the loaded rows, like Ctrl+A.</summary>
    /// <param name="host">Root element of the grid.</param>
    ValueTask SelectAllCellsAsync(ElementReference host);

    /// <summary>Returns the selected cell rectangle as <c>[firstRow, firstCol, lastRow, lastCol]</c> in
    /// display order, or null when no cell is selected.</summary>
    /// <param name="host">Root element of the grid.</param>
    ValueTask<int[]?> GetSelectionRangeAsync(ElementReference host);

    /// <summary>Detaches the renderer and removes its listeners from <paramref name="host"/>.</summary>
    /// <param name="host">Root element of the grid.</param>
    ValueTask DetachAsync(ElementReference host);
}

/// <inheritdoc cref="ICanvasDataGridJsService" />
public sealed class CanvasDataGridJsService : FlareJsModule, ICanvasDataGridJsService
{
    /// <param name="js">The JS runtime (injected).</param>
    public CanvasDataGridJsService(IJSRuntime js)
        : base(js, "./_content/Flare.Components.Canvas/js/canvas-datagrid.js") { }

    /// <inheritdoc />
    public async ValueTask AttachAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference host, DotNetObjectReference<T> dotNetRef, int rowCount,
        string sortUpPath, string sortDownPath, int rowOverscan, string boolOnPath, string boolOffPath) where T : class
    {
        try { await InvokeVoidAsync("attach", host, dotNetRef, rowCount, sortUpPath, sortDownPath, rowOverscan, boolOnPath, boolOffPath); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetColumnsAsync(ElementReference host, string[] keys, string[] titles, string[] widths, string[] aligns,
        bool[] frozen, bool[] frozenRight, bool[] resizable, bool[] sortable, bool[] editable, bool[] selectable, bool[] filterMenu, bool[] booleanColumn)
    {
        try { await InvokeVoidAsync("setColumns", host, keys, titles, widths, aligns, frozen, frozenRight, resizable, sortable, editable, selectable, filterMenu, booleanColumn); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetColumnHeadersAsync(ElementReference host, string[] subtitles, bool[] headerDisabled)
    {
        try { await InvokeVoidAsync("setColumnHeaders", host, subtitles, headerDisabled); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetReorderableAsync(ElementReference host, bool reorderable)
    {
        try { await InvokeVoidAsync("setReorderable", host, reorderable); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetSelectionAsync(ElementReference host, int selectionMode, int[] selectedRows)
    {
        try { await InvokeVoidAsync("setSelection", host, selectionMode, selectedRows); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetEditModeAsync(ElementReference host, bool cellEditMode)
    {
        try { await InvokeVoidAsync("setEditMode", host, cellEditMode); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetSortAsync(ElementReference host, int[] columns, bool[] descending)
    {
        try { await InvokeVoidAsync("setSort", host, columns, descending); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SetRowsAsync(ElementReference host, int rowCount, int revision, bool resetScroll)
    {
        try { await InvokeVoidAsync("setRows", host, rowCount, revision, resetScroll); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask RefreshThemeAsync(ElementReference host)
    {
        try { await InvokeVoidAsync("refreshTheme", host); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask SelectAllCellsAsync(ElementReference host)
    {
        try { await InvokeVoidAsync("selectAllCells", host); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }

    /// <inheritdoc />
    public async ValueTask<int[]?> GetSelectionRangeAsync(ElementReference host)
    {
        try { return await InvokeAsync<int[]?>("getSelectionRange", host); }
        catch (JSDisconnectedException) { return null; }
        catch (JSException) { return null; }
        catch (InvalidOperationException) { return null; }
        catch (TaskCanceledException) { return null; }
    }

    /// <inheritdoc />
    public async ValueTask DetachAsync(ElementReference host)
    {
        try { await InvokeVoidAsync("dispose", host); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        catch (TaskCanceledException) { }
    }
}
