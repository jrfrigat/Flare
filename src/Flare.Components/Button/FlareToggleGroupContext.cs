namespace Flare.Components;

/// <summary>Cascading context published by FlareToggleGroup to its child FlareToggleButton components.</summary>
/// <param name="SelectedValues">The values currently selected in the group.</param>
/// <param name="MultiSelect">Whether more than one button can be selected at once.</param>
/// <param name="Toggle">Toggles the selection of the button with the given value.</param>
/// <param name="Size">Size cascaded to every button (null = each button keeps its own <c>Size</c>).</param>
/// <param name="Color">Color cascaded to every button (null = each button keeps its own <c>Color</c>).</param>
/// <param name="Disabled">When true, every button in the group is disabled.</param>
/// <param name="CheckMark">When true, each selected button shows a leading checkmark.</param>
public sealed record FlareToggleGroupContext(
    IReadOnlySet<object?> SelectedValues,
    bool MultiSelect,
    Func<object?, Task> Toggle,
    FlareSize? Size = null,
    FlareColor? Color = null,
    bool Disabled = false,
    bool CheckMark = false
) : IFlareSizeContext
{
    /// <summary>The group owns its segments: its size applies to every button in the group, including a
    /// button that set its own <c>Size</c>.</summary>
    public bool OverridesExplicitSize => true;

    /// <summary>The size layer enclosing this group, or null when the group is not inside one.</summary>
    public IFlareSizeContext? Outer { get; init; }
}
