namespace Flare.Components;

/// <summary>
/// Selects the engine that renders the visible window of a virtualized list of items.
/// </summary>
public enum VirtualizationMode
{
    /// <summary>
    /// Lets the component choose: the measured scroll-driven window where it applies, and the
    /// fixed-item virtualizer (Blazor's <c>Virtualize</c>) on paths that need it.
    /// </summary>
    Auto,
    /// <summary>
    /// Forces the scroll-driven window that measures rendered item heights and follows the scroll
    /// position every frame. Applies where the component can measure its items; paths that cannot
    /// keep the fixed-item virtualizer.
    /// </summary>
    ScrollWindow,
    /// <summary>
    /// Forces the fixed-item virtualizer (Blazor's <c>Virtualize</c>), which places items by an
    /// estimated item size instead of measuring them. An escape hatch for content or a host the
    /// measured window misbehaves with.
    /// </summary>
    Virtualize,
}
