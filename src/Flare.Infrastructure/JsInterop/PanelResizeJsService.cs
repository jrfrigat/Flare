using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <inheritdoc cref="IPanelResizeJsService" />
public sealed class PanelResizeJsService : FlareJsModule, IPanelResizeJsService
{
    /// <param name="js">The JS runtime (injected).</param>
    public PanelResizeJsService(IJSRuntime js)
        : base(js, "./_content/Flare.Components/js/flare-drag.js") { }

    /// <inheritdoc />
    public ValueTask RegisterAsync(ElementReference handle, ElementReference panel, bool respectCaps = true)
        => InvokeVoidAsync("registerPanelResize", handle, panel, null, null, respectCaps);

    /// <inheritdoc />
    public ValueTask RemoveAsync(ElementReference handle)
        => InvokeVoidAsync("removePanelResize", handle);
}
