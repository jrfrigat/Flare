namespace Flare.Components;

/// <summary>Free-typed tag field: each committed token (Enter, separators, blur or a custom factory)
/// becomes a value, with optional local or asynchronous suggestions that exclude already-added tags.
/// Values are not limited to a fixed options list; for choosing from a fixed list use
/// <see cref="FlareMultiSelect{TValue}"/>. Both share the field chrome, popup/listbox engine and
/// FlareChipStrip.</summary>
public partial class FlareTagField<TValue>;
