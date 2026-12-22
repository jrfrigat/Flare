using Flare.Components;

namespace Flare.Components.IDE;

/// <summary>Presentation of one dock group's tab strip.</summary>
/// <param name="Placement">The edge of the group that carries the tab strip. <see cref="TabsPlacement.Left"/>
/// and <see cref="TabsPlacement.Right"/> produce a vertical strip.</param>
/// <param name="Variant">The visual variant of the tab bar.</param>
/// <param name="Rotation">The rotation applied to each tab label; 90 and 270 read vertically.</param>
public sealed record DockGroupTabs(
    TabsPlacement Placement = TabsPlacement.Top,
    TabsVariant Variant = TabsVariant.Default,
    TabLabelRotation Rotation = TabLabelRotation.None)
{
    /// <summary>Glyph size of the icons in this group's tab strip, as any CSS length (for example
    /// <c>"1rem"</c>). Left null, the strip takes the theme's shared tab icon role.</summary>
    public string? IconSize { get; init; }
}
