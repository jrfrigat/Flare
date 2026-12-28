using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <summary>
/// Typed JS-interop for the scroll-driven virtual window in the global <c>flare-components.js</c>
/// bundle: it measures the rendered items between the before and after spacers and reports the
/// window range and spacer heights. Inject instead of calling <see cref="IJSRuntime"/> directly.
/// </summary>
public interface IVirtualWindowJsService
{
    /// <summary>Attaches the scroll-driven window to the virtualizer's scroll container.</summary>
    /// <param name="anchor">The scroll container, or the before-spacer element whose nearest
    /// scrollable ancestor is the container.</param>
    /// <param name="dotNetRef">Reference whose <c>OnVirtualWindowGeometry</c> is invoked with the
    /// item range and spacer heights computed from measured item heights.</param>
    /// <param name="itemSize">Fallback item height in pixels until rendered items are measured.</param>
    ValueTask InitAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference anchor, DotNetObjectReference<T> dotNetRef, float itemSize) where T : class => ValueTask.CompletedTask;

    /// <summary>Updates the fallback item height of an attached scroll-driven window.</summary>
    /// <param name="anchor">The anchor the window was attached with.</param>
    /// <param name="itemSize">Fallback item height in pixels.</param>
    ValueTask UpdateItemSizeAsync(ElementReference anchor, float itemSize) => ValueTask.CompletedTask;

    /// <summary>Detaches the scroll-driven window from <paramref name="anchor"/>.</summary>
    /// <param name="anchor">The anchor the window was attached with.</param>
    ValueTask DisposeAsync(ElementReference anchor) => ValueTask.CompletedTask;
}
