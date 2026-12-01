using Microsoft.AspNetCore.Components;

namespace Flare.Components.Services;

/// <summary>
/// The pointer and keyboard resize gesture shared by anchored panels. It sets the panel's inline
/// width and height, keeps it inside the visible viewport, and marks it so the placement engine does
/// not rewrite a width the user chose. The dialog and the popover both build on it.
/// </summary>
public interface IPanelResizeJsService
{
    /// <summary>
    /// Makes <paramref name="panel"/> resizable from a bottom-right <paramref name="handle"/> that is
    /// also focusable: arrow keys resize, Shift+arrow moves by one pixel.
    /// </summary>
    /// <param name="handle">The resize grip element.</param>
    /// <param name="panel">The panel that is resized.</param>
    /// <param name="respectCaps">When true, the panel's computed <c>max-width</c>/<c>max-height</c>
    /// remain hard limits. When false, the gesture lifts them and uses the viewport as the only cap,
    /// which is what a dialog with a size preset wants.</param>
    ValueTask RegisterAsync(ElementReference handle, ElementReference panel, bool respectCaps = true);

    /// <summary>Detaches the resize gesture from <paramref name="handle"/>.</summary>
    /// <param name="handle">The resize grip element passed to <see cref="RegisterAsync"/>.</param>
    ValueTask RemoveAsync(ElementReference handle);
}
