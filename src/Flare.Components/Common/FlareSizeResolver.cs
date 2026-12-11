using System.Runtime.CompilerServices;

namespace Flare.Components;

/// <summary>
/// Resolves a control's effective <see cref="FlareSize"/> from its own parameter and the cascaded size
/// context.
/// </summary>
public static class FlareSizeResolver
{
    /// <summary>
    /// Returns the size a control renders at. The nearest group layer with a size wins over an explicit
    /// control size; without one, an explicit size wins over the nearest plain scope; without either,
    /// the control keeps its own default.
    /// </summary>
    /// <param name="ownSize">The control's <c>Size</c> parameter value, including its default when the
    /// caller did not supply the parameter.</param>
    /// <param name="sizeSupplied">Whether the caller supplied <c>Size</c> in the current parameter set.</param>
    /// <param name="context">The nearest cascaded size layer, or null when there is none.</param>
    /// <returns>The effective size step.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FlareSize Resolve(FlareSize ownSize, bool sizeSupplied, IFlareSizeContext? context)
    {
        FlareSize? best = sizeSupplied ? ownSize : null;
        for (var layer = context; layer is not null; layer = layer.Outer)
        {
            if (layer.Size is not { } size) continue;
            if (layer.OverridesExplicitSize) return size;
            best ??= size;
        }
        return best ?? ownSize;
    }

    /// <summary>Returns the nearest size supplied by the context chain, or null when no layer sets one.
    /// Containers use it to pick their own size class when they have no explicit Size.</summary>
    /// <param name="context">The nearest cascaded size layer, or null when there is none.</param>
    /// <returns>The nearest non-null size step, or null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static FlareSize? Find(IFlareSizeContext? context)
    {
        for (var layer = context; layer is not null; layer = layer.Outer)
            if (layer.Size is { } size) return size;
        return null;
    }
}
