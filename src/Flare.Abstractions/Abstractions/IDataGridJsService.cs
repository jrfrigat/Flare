using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <summary>
/// Typed JS-interop for <c>FlareDataGrid</c>'s DOM-level helpers in the global <c>flare-components.js</c>
/// bundle: column-resize handles, sticky (frozen) column offset recalculation and infinite-scroll
/// observation. Inject instead of calling <see cref="IJSRuntime"/> directly.
/// </summary>
public interface IDataGridJsService
{
    /// <summary>Attaches column-resize drag handlers to every header cell in <paramref name="table"/>.</summary>
    /// <param name="table">The grid's table element.</param>
    /// <param name="dotNetRef">Reference whose <c>OnColumnResized</c> is invoked with the column key and new width in pixels.</param>
    ValueTask InitResizeHandlesAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>Recomputes the cumulative left/right offsets for frozen (sticky) columns in <paramref name="table"/>.</summary>
    ValueTask UpdateFrozenOffsetsAsync(ElementReference table);

    /// <summary>Attaches the Alt+wheel horizontal-scroll gesture to the grid's scroll container. The
    /// gesture claims the wheel only while the container can move in that direction; a plain wheel and
    /// the keyboard are left alone.</summary>
    /// <param name="wrapper">The grid's scroll container.</param>
    ValueTask InitHorizontalWheelAsync(ElementReference wrapper);

    /// <summary>Routes focused grid shortcuts and suppresses the browser defaults only when claimed.</summary>
    /// <param name="table">The grid's table element.</param>
    /// <param name="dotNetRef">Receiver for <c>OnGridShortcut</c> with the physical key code and Shift state.</param>
    ValueTask InitShortcutsAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class => ValueTask.CompletedTask;

    /// <summary>Observes <paramref name="sentinel"/> within <paramref name="root"/> and invokes <c>TriggerLoad</c> on view.</summary>
    /// <param name="sentinel">The bottom sentinel element.</param>
    /// <param name="root">The scroll container (grid wrapper) the sentinel scrolls within.</param>
    /// <param name="dotNetRef">Reference whose <c>TriggerLoad</c> is invoked.</param>
    /// <param name="rootMargin">IntersectionObserver root margin (e.g. "160px").</param>
    ValueTask InitInfiniteAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference sentinel, ElementReference root,
        DotNetObjectReference<T> dotNetRef, string rootMargin) where T : class;

    /// <summary>Stops observing the infinite-scroll <paramref name="sentinel"/>.</summary>
    ValueTask DisposeInfiniteAsync(ElementReference sentinel);

    /// <summary>Attaches delegated cell interactions to <paramref name="table"/>: range-selection drag
    /// preview, cell click activation and cell-editor blur reporting.</summary>
    /// <param name="table">The grid's table element.</param>
    /// <param name="dotNetRef">Receiver for <c>OnCellRangeSelected</c>, <c>OnCellActivated</c> and
    /// <c>OnCellEditBlur</c>.</param>
    ValueTask InitCellInteractionsAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference table, DotNetObjectReference<T> dotNetRef) where T : class => ValueTask.CompletedTask;

    /// <summary>Detaches delegated cell interactions from <paramref name="table"/>.</summary>
    /// <param name="table">The grid's table element.</param>
    ValueTask DisposeCellInteractionsAsync(ElementReference table) => ValueTask.CompletedTask;

    /// <summary>Focuses the first control of the active cell editor inside <paramref name="table"/>.</summary>
    /// <param name="table">The grid's table element.</param>
    ValueTask FocusCellEditorAsync(ElementReference table) => ValueTask.CompletedTask;
}
