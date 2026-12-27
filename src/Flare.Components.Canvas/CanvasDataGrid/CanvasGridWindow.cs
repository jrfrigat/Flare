namespace Flare.Components;

/// <summary>
/// One requested window of cells for the canvas renderer: the display text and the semantic state of
/// every cell, row-major in the requested rectangle.
/// </summary>
/// <param name="Texts">Display text of each cell, row-major.</param>
/// <param name="States">One <see cref="CanvasGridCellState"/> value per cell, row-major, aligned with
/// <paramref name="Texts"/>.</param>
public sealed record CanvasGridWindow(string[] Texts, int[] States);
