namespace Flare.Components;

/// <summary>
/// Semantic look of one cell in a <see cref="FlareCanvasDataGrid{TItem}"/>, derived from the row's
/// value rather than from a CSS class: the canvas draws text and paints the state's colors from the
/// active theme's tokens.
/// </summary>
public enum CanvasGridCellState
{
    /// <summary>The ordinary cell look.</summary>
    Normal,
    /// <summary>Fainter text, for a null or placeholder value.</summary>
    Muted,
    /// <summary>A dimmed cell: tinted background and fainter text, for a value the user cannot edit in
    /// the current context.</summary>
    Disabled,
}
