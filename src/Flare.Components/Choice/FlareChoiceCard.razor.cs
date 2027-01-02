namespace Flare.Components;

/// <summary>
/// One option of a <c>FlareChoiceGroup</c>: a card with a title, a hint and a selection control, laid
/// out by the group. The control is a native radio in a single-select group and a native checkbox in
/// a multi-select group. The card takes its name, selected state and disabled state from the
/// enclosing group, so the group stays the one place the answer lives.
/// </summary>
/// <typeparam name="TValue">Type of the value this card contributes to the group.</typeparam>
public partial class FlareChoiceCard<TValue>;
