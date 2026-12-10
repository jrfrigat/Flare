using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// Base class for the field-family dropdowns. It carries the height knobs every popup shell shares,
/// without adding a parameter to fields that have no list.
/// </summary>
public abstract class FlareDropdownFieldBase : FlareFieldBase
{
    /// <summary>
    /// Maximum height of the dropdown list, as a CSS length. Null keeps the active theme's
    /// <c>--flare-input-dropdown-max-height</c>; <c>none</c> removes that theme cap while the list still
    /// shrinks to the room under the field. The field's own height is set by <see cref="FlareFieldBase.Size"/>.
    /// </summary>
    [Parameter] public string? MaxHeight { get; set; }

    /// <summary>
    /// Lets the user resize the dropdown panel from a focusable corner grip. The chosen size wins over
    /// <see cref="MaxHeight"/> and the theme token while the panel stays open; it is not persisted.
    /// </summary>
    [Parameter] public bool Resizable { get; set; }

    /// <summary>
    /// Inline style for the popup panel. Only the theme-token override rides here; the list keeps the
    /// shared min(theme cap, anchored room) rule.
    /// </summary>
    protected string? DropdownPopupStyle =>
        MaxHeightValue is { } value && !IsUncapped
            ? $"{Css.Tokens.InputField.DropdownMaxHeight}:{value}"
            : null;

    /// <summary>Extra listbox class: the uncapped modifier when <see cref="MaxHeight"/> is <c>none</c>.</summary>
    protected string? DropdownListClass => IsUncapped ? Css.Classes.Listbox.Uncapped : null;

    private string? MaxHeightValue
    {
        get
        {
            if (string.IsNullOrWhiteSpace(MaxHeight)) return null;
            var safe = Flare.Components.Security.CssValidator.StripDangerous(MaxHeight);
            return string.IsNullOrWhiteSpace(safe) ? null : safe.Trim();
        }
    }

    private bool IsUncapped =>
        string.Equals(MaxHeightValue, "none", StringComparison.OrdinalIgnoreCase);
}
