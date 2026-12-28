using System.Diagnostics.CodeAnalysis;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <inheritdoc cref="IVirtualWindowJsService" />
public sealed class VirtualWindowJsService : FlareJsModule, IVirtualWindowJsService
{
    /// <param name="js">The JS runtime (injected).</param>
    public VirtualWindowJsService(IJSRuntime js)
        : base(js, "./_content/Flare.Components/js/flare-components.js") { }

    /// <inheritdoc />
    public ValueTask InitAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference anchor, DotNetObjectReference<T> dotNetRef, float itemSize) where T : class
        => InvokeVoidAsync("FlareVirtualWindow.init", anchor, dotNetRef, itemSize);

    /// <inheritdoc />
    public ValueTask UpdateItemSizeAsync(ElementReference anchor, float itemSize)
        => InvokeVoidAsync("FlareVirtualWindow.updateItemSize", anchor, itemSize);

    /// <inheritdoc />
    public ValueTask DisposeAsync(ElementReference anchor)
        => InvokeVoidAsync("FlareVirtualWindow.dispose", anchor);
}
