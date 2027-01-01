using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme tokens for <c>FlareMenu</c> / <c>FlareMenuItem</c> (dropdown panel + items).</summary>
public sealed record MenuTokens
{
    /// <summary>Rule drawn between groups of items, as a CSS <c>border</c> shorthand.</summary>
    [CssVar(MenuPanel.GroupDivider)] public required string GroupDivider { get; init; }
    /// <summary>Distance between the panel and the button (or item) it opens from, as a CSS length. A theme
    /// whose menus sit flush against their anchor gives a zero length with a unit - a bare zero is not a
    /// length inside <c>calc()</c>.</summary>
    [CssVar(MenuPanel.Offset)] public required string PanelOffset { get; init; }
    /// <summary>Floor on the panel width, so a menu of short labels does not collapse to a sliver.</summary>
    [CssVar(MenuPanel.MinWidth)] public required string PanelMinWidth { get; init; }
    /// <summary>Name of the panel entrance @keyframes animation (e.g. scale+fade, or fade/slide without scale).</summary>
    [CssVar(MenuPanel.EnterAnimation)] public required string EnterAnimation { get; init; }
    /// <summary>Corner radius of the dropdown panel.</summary>
    [CssVar(MenuPanel.Radius)] public string PanelRadius { get; init; } = Var(Css.Tokens.Shape.ExtraSmall);
    /// <summary>Background of the dropdown panel.</summary>
    [CssVar(MenuPanel.Bg)] public string PanelBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainer);
    /// <summary>Shadow that lifts the panel off the content behind it.</summary>
    [CssVar(MenuPanel.Shadow)] public string PanelShadow { get; init; } = Var(Css.Tokens.Elevation.Level2);
    /// <summary>Space between the panel's top/bottom edge and its first/last item.</summary>
    [CssVar(MenuPanel.PaddingBlock)] public required string PanelPaddingBlock { get; init; }
    /// <summary>Space between the panel's side edges and its items.</summary>
    [CssVar(MenuPanel.PaddingInline)] public required string PanelPaddingInline { get; init; }

    /// <summary>Floor on an item's height. A theme that wants the height to follow the padding and label
    /// alone parks this at <c>0</c>.</summary>
    [CssVar(MenuPanel.ItemHeight)] public required string ItemHeight { get; init; }
    /// <summary>Space above and below an item's content.</summary>
    [CssVar(MenuPanel.ItemPaddingBlock)] public required string ItemPaddingBlock { get; init; }
    /// <summary>Space between an item's side edges and its content.</summary>
    [CssVar(MenuPanel.ItemPaddingInline)] public string ItemPaddingInline { get; init; } = Var(Css.Tokens.Spacing.S8);
    /// <summary>Space above and below an item's content when the menu is marked dense.</summary>
    [CssVar(MenuPanel.ItemPaddingBlockDense)] public string ItemPaddingBlockDense { get; init; } = Var(Css.Tokens.Spacing.S3);
    /// <summary>Space between an item's icon and its label.</summary>
    [CssVar(MenuPanel.ItemGap)] public string ItemGap { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Space between an item's icon and its label when the menu is marked dense.</summary>
    [CssVar(MenuPanel.ItemGapDense)] public string ItemGapDense { get; init; } = Var(Css.Tokens.Spacing.S4);
    /// <summary>Space between adjacent items. A theme with a continuous list parks this at <c>0</c>;
    /// a theme with separated item pills raises it.</summary>
    [CssVar(MenuPanel.ItemGapBetween)] public required string ItemGapBetween { get; init; }
    /// <summary>Leading icon glyph size on an item.</summary>
    [CssVar(MenuPanel.ItemIconSize)] public required string ItemIconSize { get; init; }
    /// <summary>Corner radius of an item. A theme whose items are flush rows parks this at <c>0</c>.</summary>
    [CssVar(MenuPanel.ItemRadius)] public required string ItemRadius { get; init; }
    /// <summary>Corner radius of the outer corners of the first and last item, so the ends of the list can
    /// mirror the panel's own shape instead of squaring off inside it.</summary>
    [CssVar(MenuPanel.ItemRadiusEnd)] public required string ItemRadiusEnd { get; init; }

    /// <summary>Corner radius of a group container, when a theme renders groups as rounded islands.</summary>
    [CssVar(MenuPanel.GroupRadius)] public required string GroupRadius { get; init; }
    /// <summary>Space between a group's edges and its items, when a theme insets group islands.</summary>
    [CssVar(MenuPanel.GroupPadding)] public required string GroupPadding { get; init; }
    /// <summary>Background of a group "island". A theme with no island treatment parks this at
    /// <c>transparent</c>.</summary>
    [CssVar(MenuPanel.GroupBg)] public required string GroupBg { get; init; }
    /// <summary>Space between adjacent group "islands".</summary>
    [CssVar(MenuPanel.GroupGap)] public required string GroupGap { get; init; }
    /// <summary>Shadow on a group "island". A theme with flat groups parks this at <c>none</c>.</summary>
    [CssVar(MenuPanel.GroupShadow)] public required string GroupShadow { get; init; }
    /// <summary>Background of the slab behind a grouped panel, which a theme may want to differ from the
    /// plain panel background once the groups carry their own surfaces.</summary>
    [CssVar(MenuPanel.GroupedPanelBg)] public string GroupedPanelBg { get; init; } = Var(Css.Tokens.Color.SurfaceContainer);
    /// <summary>Shadow on the slab behind a grouped panel.</summary>
    [CssVar(MenuPanel.GroupedPanelShadow)] public string GroupedPanelShadow { get; init; } = Var(Css.Tokens.Elevation.Level2);

    /// <summary>Font family of an item's label. Each theme decides which step of its own type scale a
    /// menu item maps to.</summary>
    [CssVar(MenuPanel.ItemLabelFont)] public string ItemLabelFont { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Font);
    /// <summary>Font weight of an item's label.</summary>
    [CssVar(MenuPanel.ItemLabelWeight)] public string ItemLabelWeight { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Weight);
    /// <summary>Font size of an item's label.</summary>
    [CssVar(MenuPanel.ItemLabelSize)] public string ItemLabelSize { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Size);
    /// <summary>Line height of an item's label.</summary>
    [CssVar(MenuPanel.ItemLabelHeight)] public string ItemLabelHeight { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Height);
    /// <summary>Letter spacing of an item's label.</summary>
    [CssVar(MenuPanel.ItemLabelSpacing)] public string ItemLabelSpacing { get; init; } = Var(Css.Tokens.Typography.LabelLarge.Spacing);

    /// <summary>Colour of the ring drawn around an item on keyboard focus.</summary>
    [CssVar(MenuPanel.ItemFocusRingColor)] public string ItemFocusRingColor { get; init; } = Var(Css.Tokens.Color.Secondary);
    /// <summary>Thickness of an item's keyboard-focus ring.</summary>
    [CssVar(MenuPanel.ItemFocusRingThickness)] public required string ItemFocusRingThickness { get; init; }
    /// <summary>Offset of an item's keyboard-focus ring. A negative value pulls the ring inside the item,
    /// so it is not clipped by the panel edge.</summary>
    [CssVar(MenuPanel.ItemFocusRingOffset)] public required string ItemFocusRingOffset { get; init; }
    /// <summary>How far a disabled item fades. A language that repaints disabled items in a flat palette
    /// leaves this opaque and carries the change in its own stylesheet, since a foreground colour has no
    /// value meaning "leave this as painted".</summary>
    [CssVar(MenuPanel.ItemDisabledOpacity)] public string ItemDisabledOpacity { get; init; } = Var(Css.Tokens.State.DisabledOpacity);

    /// <summary>Colour of the trailing keyboard-shortcut hint on an item.</summary>
    [CssVar(MenuPanel.ItemShortcutColor)] public string ItemShortcutColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);
    /// <summary>Font family of the trailing keyboard-shortcut hint.</summary>
    [CssVar(MenuPanel.ItemShortcutFont)] public string ItemShortcutFont { get; init; } = Var(Css.Tokens.Typography.BodySmall.Font);
    /// <summary>Font weight of the trailing keyboard-shortcut hint.</summary>
    [CssVar(MenuPanel.ItemShortcutWeight)] public string ItemShortcutWeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Weight);
    /// <summary>Font size of the trailing keyboard-shortcut hint.</summary>
    [CssVar(MenuPanel.ItemShortcutSize)] public string ItemShortcutSize { get; init; } = Var(Css.Tokens.Typography.BodySmall.Size);
    /// <summary>Line height of the trailing keyboard-shortcut hint.</summary>
    [CssVar(MenuPanel.ItemShortcutHeight)] public string ItemShortcutHeight { get; init; } = Var(Css.Tokens.Typography.BodySmall.Height);
    /// <summary>Letter spacing of the trailing keyboard-shortcut hint.</summary>
    [CssVar(MenuPanel.ItemShortcutSpacing)] public string ItemShortcutSpacing { get; init; } = Var(Css.Tokens.Typography.BodySmall.Spacing);

    /// <summary>Width of the leading slot reserved on a checkable item. The slot is present whether the
    /// item is checked or not, so its label starts at the same offset in both states.</summary>
    [CssVar(MenuPanel.ItemCheckSize)] public string ItemCheckSize { get; init; } = Var(Css.Tokens.MenuPanel.ItemIconSize);
    /// <summary>Colour of the leading check indicator on a checked item.</summary>
    [CssVar(MenuPanel.ItemCheckColor)] public string ItemCheckColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Rule drawn between groups of entries by a separator, as a CSS <c>border</c> shorthand.</summary>
    [CssVar(MenuPanel.SeparatorRule)] public string SeparatorRule { get; init; } = Var(Css.Tokens.Border.Divider);
    /// <summary>Space above and below a separator entry. The panel's item gap applies around it too.</summary>
    [CssVar(MenuPanel.SeparatorSpacing)] public string SeparatorSpacing { get; init; } = Var(Css.Tokens.Spacing.S2);

    /// <summary>Font weight of a listbox group header.</summary>
    [CssVar(MenuPanel.ListboxGroupHeaderWeight)] public required string ListboxGroupHeaderWeight { get; init; }
    /// <summary>Letter spacing of a listbox group header.</summary>
    [CssVar(MenuPanel.ListboxGroupHeaderSpacing)] public required string ListboxGroupHeaderSpacing { get; init; }
    /// <summary>Font size of the trailing check on a selected listbox option.</summary>
    [CssVar(MenuPanel.ListboxCheckSize)] public required string ListboxCheckSize { get; init; }
}
