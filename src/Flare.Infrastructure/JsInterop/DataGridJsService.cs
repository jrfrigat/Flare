using System.Diagnostics.CodeAnalysis;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <inheritdoc cref="IDataGridJsService" />
public sealed class DataGridJsService : FlareJsModule, IDataGridJsService
{
    /// <param name="js">The JS runtime (injected).</param>
    public DataGridJsService(IJSRuntime js)
        : base(js, "./_content/Flare.Components/js/flare-components.js") { }

    /// <inheritdoc />
    public ValueTask InitResizeHandlesAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class
        => InvokeVoidAsync("FlareDataGrid.initAllResizeHandles", table, dotNetRef);

    /// <inheritdoc />
    public ValueTask UpdateFrozenOffsetsAsync(ElementReference table) =>
        InvokeVoidAsync("FlareDataGrid.updateFrozenOffsets", table);

    /// <inheritdoc />
    public ValueTask InitHorizontalWheelAsync(ElementReference wrapper) =>
        InvokeVoidAsync("FlareDataGrid.initHorizontalWheel", wrapper);

    /// <inheritdoc />
    public ValueTask InitShortcutsAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class
        => InvokeVoidAsync("FlareDataGrid.initShortcuts", table, dotNetRef);

    /// <inheritdoc />
    public ValueTask InitInfiniteAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference sentinel, ElementReference root,
        DotNetObjectReference<T> dotNetRef, string rootMargin) where T : class
        => InvokeVoidAsync("FlareDataGrid.initInfinite", sentinel, root, dotNetRef, rootMargin);

    /// <inheritdoc />
    public ValueTask DisposeInfiniteAsync(ElementReference sentinel) =>
        InvokeVoidAsync("FlareDataGrid.disposeInfinite", sentinel);

    /// <inheritdoc />
    public ValueTask InitVirtualWindowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference wrapper, DotNetObjectReference<T> dotNetRef, float itemSize) where T : class
        => InvokeVoidAsync("FlareDataGrid.initVirtualWindow", wrapper, dotNetRef, itemSize);

    /// <inheritdoc />
    public ValueTask UpdateVirtualWindowItemSizeAsync(ElementReference wrapper, float itemSize) =>
        InvokeVoidAsync("FlareDataGrid.updateVirtualWindowItemSize", wrapper, itemSize);

    /// <inheritdoc />
    public ValueTask DisposeVirtualWindowAsync(ElementReference wrapper) =>
        InvokeVoidAsync("FlareDataGrid.disposeVirtualWindow", wrapper);

    /// <inheritdoc />
    public ValueTask InitCellInteractionsAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class
        => InvokeVoidAsync("FlareDataGrid.initCellInteractions", table, dotNetRef);

    /// <inheritdoc />
    public ValueTask DisposeCellInteractionsAsync(ElementReference table) =>
        InvokeVoidAsync("FlareDataGrid.disposeCellInteractions", table);

    /// <inheritdoc />
    public ValueTask FocusCellEditorAsync(ElementReference table) =>
        InvokeVoidAsync("FlareDataGrid.focusCellEditor", table);
}
