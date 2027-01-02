namespace Flare.Components;

/// <summary>
/// Cascading context published by <c>FlareChoiceGroup</c> to its option cards. A custom card reads
/// the selection, the mode and the disabled state here and calls <see cref="Toggle"/> to change the
/// group's answer, so an application can replace the built-in card without copying its markup.
/// </summary>
/// <param name="SelectedValues">The values currently selected in the group.</param>
/// <param name="MultiSelect">Whether more than one card can be selected at once.</param>
/// <param name="Toggle">Selects the option with the given value, or toggles it in multi-select mode.</param>
/// <param name="GroupName">The shared name of the group's native radio inputs.</param>
/// <param name="Disabled">When true, every card in the group is disabled.</param>
public sealed record FlareChoiceGroupContext(
    IReadOnlySet<object?> SelectedValues,
    bool MultiSelect,
    Func<object?, Task> Toggle,
    string GroupName,
    bool Disabled = false)
{
    /// <summary>Whether the option with the given value is currently selected.</summary>
    /// <param name="value">The option's value.</param>
    public bool IsSelected(object? value) => SelectedValues.Contains(value);
}
