namespace Flare.Components;

/// <summary>
/// Cascading context published by <c>FlareButtonGroup</c> so child <c>FlareButton</c> components
/// can inherit the group's visual settings. A <c>null</c> member means "no group-level override" -
/// the button keeps its own parameter value.
/// </summary>
/// <param name="Size">Size applied to every segment, or null to keep each button's own size.</param>
/// <param name="Variant">Variant applied to every segment, or null to keep each button's own variant.</param>
/// <param name="Color">Color applied to every segment, or null to keep each button's own color.</param>
public sealed record FlareButtonGroupContext(
    FlareSize? Size,
    ButtonVariant? Variant,
    FlareColor? Color
) : IFlareSizeContext
{
    /// <summary>The group owns its segments: its size applies to every button in the group, including a
    /// button that set its own <c>Size</c>.</summary>
    public bool OverridesExplicitSize => true;

    /// <summary>The size layer enclosing this group, or null when the group is not inside one.</summary>
    public IFlareSizeContext? Outer { get; init; }
}
