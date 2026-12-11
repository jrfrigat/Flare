namespace Flare.Components;

/// <summary>
/// One layer of the cascaded size context. A container publishes a layer through
/// <see cref="Microsoft.AspNetCore.Components.CascadingValue{TValue}"/> and a control walks the chain
/// from the nearest layer outward to find its size.
/// </summary>
public interface IFlareSizeContext
{
    /// <summary>The size this layer supplies, or null when the layer sets no size.</summary>
    FlareSize? Size { get; }

    /// <summary>
    /// True when this layer belongs to an owning container - a button, toggle or radio group - whose
    /// size applies to every control inside it, not only to controls that set no size of their own.
    /// </summary>
    bool OverridesExplicitSize { get; }

    /// <summary>The enclosing layer, or null at the top of the chain.</summary>
    IFlareSizeContext? Outer { get; }
}
