using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.LikeC4.Services;

/// <summary>Typed JS interop for <see cref="FlareLikeC4"/>: pan, zoom, fit, focus, detail bands and node drag.</summary>
public interface ILikeC4JsService : IAsyncDisposable
{
    /// <summary>Attaches the viewer root to the browser module.</summary>
    /// <param name="root">The viewer root element.</param>
    /// <param name="dotNetReference">Reference the browser reports zoom changes to.</param>
    /// <returns>The view handle, or <see langword="null"/> when the browser cannot be reached.</returns>
    ValueTask<ILikeC4JsView?> AttachAsync(ElementReference root, DotNetObjectReference<FlareLikeC4> dotNetReference);
}

/// <summary>One attached LikeC4 viewer. Every call is best effort and ignores a disconnected browser.</summary>
public interface ILikeC4JsView : IAsyncDisposable
{
    /// <summary>Fits the whole scene into the viewport.</summary>
    ValueTask FitAsync();

    /// <summary>Zooms one step around the viewport center.</summary>
    /// <param name="direction">Negative zooms out, positive zooms in.</param>
    ValueTask StepZoomAsync(int direction);

    /// <summary>Scrolls the viewport to reveal an element.</summary>
    /// <param name="elementId">The element identifier.</param>
    ValueTask RevealAsync(string elementId);

    /// <summary>Centers and zooms onto an element.</summary>
    /// <param name="elementId">The element identifier.</param>
    ValueTask FocusAsync(string elementId);

    /// <summary>Switches the zoom level by changing the zoom.</summary>
    /// <param name="targetZoom">The zoom factor to apply; zero or less fits the first level into the viewport.</param>
    ValueTask SetBandAsync(double targetZoom);

    /// <summary>Measures how far a node drag moved the pointer in scene coordinates since the press.</summary>
    /// <param name="clientX">The viewport X coordinate of the completed drop.</param>
    /// <param name="clientY">The viewport Y coordinate of the completed drop.</param>
    /// <returns>The scene-space travel, or <see langword="null"/> when the scene or press cannot be measured.</returns>
    ValueTask<(double X, double Y)?> DragDeltaAsync(double clientX, double clientY);
}

/// <inheritdoc cref="ILikeC4JsService" />
public sealed class LikeC4JsService : FlareJsModule, ILikeC4JsService
{
    /// <param name="js">The JS runtime (injected).</param>
    public LikeC4JsService(IJSRuntime js)
        : base(js, "./_content/Flare.Components.LikeC4/js/likec4.js")
    {
    }

    /// <inheritdoc />
    public async ValueTask<ILikeC4JsView?> AttachAsync(
        ElementReference root,
        DotNetObjectReference<FlareLikeC4> dotNetReference)
    {
        try
        {
            var handle = await InvokeAsync<IJSObjectReference?>("attach", root, dotNetReference);
            return handle is null ? null : new LikeC4JsView(handle);
        }
        catch (JSDisconnectedException)
        {
            return null;
        }
        catch (JSException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
        catch (TaskCanceledException)
        {
            return null;
        }
    }

    private sealed class LikeC4JsView(IJSObjectReference handle) : ILikeC4JsView
    {
        public ValueTask FitAsync() => InvokeAsync("fit");

        public ValueTask StepZoomAsync(int direction) => InvokeAsync("stepZoom", direction);

        public ValueTask RevealAsync(string elementId) => InvokeAsync("reveal", elementId);

        public ValueTask FocusAsync(string elementId) => InvokeAsync("focus", elementId);

        public ValueTask SetBandAsync(double targetZoom) => InvokeAsync("setBand", targetZoom);

        public async ValueTask<(double X, double Y)?> DragDeltaAsync(double clientX, double clientY)
        {
            try
            {
                var delta = await handle.InvokeAsync<double[]?>("dragDelta", clientX, clientY);
                return delta is { Length: >= 2 } ? (delta[0], delta[1]) : null;
            }
            catch (JSDisconnectedException)
            {
                return null;
            }
            catch (JSException)
            {
                return null;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
            catch (TaskCanceledException)
            {
                return null;
            }
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await handle.InvokeVoidAsync("dispose");
            }
            catch (JSDisconnectedException)
            {
            }
            catch (JSException)
            {
            }
            catch (TaskCanceledException)
            {
            }

            try
            {
                await handle.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
            }
            catch (JSException)
            {
            }
        }

        private async ValueTask InvokeAsync(string method, params object?[] arguments)
        {
            try
            {
                await handle.InvokeVoidAsync(method, arguments);
            }
            catch (JSDisconnectedException)
            {
            }
            catch (JSException)
            {
            }
            catch (TaskCanceledException)
            {
            }
        }
    }
}
