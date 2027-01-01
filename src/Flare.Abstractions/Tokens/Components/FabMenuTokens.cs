using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme tokens for the floating action button menu (speed dial): the action pill geometry,
/// its primary-container paint, the label style and the close button the open trigger turns into.</summary>
public sealed record FabMenuTokens
{
    /// <summary>Minimum block size of an action item. Derived from the md FAB glyph and padding so a
    /// theme that scales its FAB scales the action with it.</summary>
    [CssVar(FabMenu.ItemHeight)] public string ItemHeight { get; init; } = $"calc({Var(Css.Tokens.Fab.IconSize.Md)} + 2 * {Var(Css.Tokens.Fab.Padding.Md)})";
    /// <summary>Glyph size of an action item's icon.</summary>
    [CssVar(FabMenu.ItemIconSize)] public string ItemIconSize { get; init; } = Var(Css.Tokens.Fab.IconSize.Md);
    /// <summary>Space between an action item's icon and label.</summary>
    [CssVar(FabMenu.ItemGap)] public string ItemGap { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Space before an action item's icon.</summary>
    [CssVar(FabMenu.ItemLeadingSpace)] public string ItemLeadingSpace { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Space after an action item's label.</summary>
    [CssVar(FabMenu.ItemTrailingSpace)] public string ItemTrailingSpace { get; init; } = Var(Css.Tokens.Spacing.S12);
    /// <summary>Space between two action items in the list.</summary>
    [CssVar(FabMenu.ItemBetweenSpace)] public string ItemBetweenSpace { get; init; } = Var(Css.Tokens.Spacing.S2);
    /// <summary>Fill of an action item.</summary>
    [CssVar(FabMenu.ItemContainer)] public string ItemContainer { get; init; } = Var(Css.Tokens.Color.PrimaryContainer);
    /// <summary>Icon and label colour of an action item.</summary>
    [CssVar(FabMenu.ItemContent)] public string ItemContent { get; init; } = Var(Css.Tokens.Color.OnPrimaryContainer);
    /// <summary>Resting shadow of an action item.</summary>
    [CssVar(FabMenu.ItemShadow)] public string ItemShadow { get; init; } = Var(Css.Tokens.Elevation.Level0);
    /// <summary>Shadow an action item lifts to on hover.</summary>
    [CssVar(FabMenu.ItemHoverShadow)] public string ItemHoverShadow { get; init; } = Var(Css.Tokens.Fab.HoverShadow);
    /// <summary>Scale an action item starts from while the list opens.</summary>
    [CssVar(FabMenu.ItemHiddenScale)] public required string ItemHiddenScale { get; init; }

    /// <summary>Font family of an action label.</summary>
    [CssVar(FabMenu.Label.Font)] public string LabelFont { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Font);
    /// <summary>Font weight of an action label.</summary>
    [CssVar(FabMenu.Label.Weight)] public string LabelWeight { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Weight);
    /// <summary>Font size of an action label.</summary>
    [CssVar(FabMenu.Label.Size)] public string LabelSize { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Size);
    /// <summary>Line height of an action label.</summary>
    [CssVar(FabMenu.Label.Height)] public string LabelHeight { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Height);
    /// <summary>Letter spacing of an action label.</summary>
    [CssVar(FabMenu.Label.Spacing)] public string LabelSpacing { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Spacing);

    /// <summary>Size of the close button the trigger becomes while the menu is open.</summary>
    [CssVar(FabMenu.CloseSize)] public string CloseSize { get; init; } = Var(Css.Tokens.FabMenu.ItemHeight);
    /// <summary>Glyph size of the close button icon.</summary>
    [CssVar(FabMenu.CloseIconSize)] public string CloseIconSize { get; init; } = Var(Css.Tokens.Spacing.S10);
    /// <summary>Fill of the close button.</summary>
    [CssVar(FabMenu.CloseContainer)] public string CloseContainer { get; init; } = Var(Css.Tokens.Color.Primary);
    /// <summary>Icon colour of the close button.</summary>
    [CssVar(FabMenu.CloseContent)] public string CloseContent { get; init; } = Var(Css.Tokens.Color.OnPrimary);
}
