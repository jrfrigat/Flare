namespace Flare.Components;

/// <summary>The layer published by <see cref="FlareSizeScope"/>.</summary>
internal sealed record FlareSizeContext(FlareSize Size, IFlareSizeContext? Outer) : IFlareSizeContext
{
    /// <summary>A plain scope supplies a default; it never overrides an explicit control size.</summary>
    public bool OverridesExplicitSize => false;

    FlareSize? IFlareSizeContext.Size => Size;
}
