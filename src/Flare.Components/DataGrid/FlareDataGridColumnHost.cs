using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components;

/// <summary>
/// Keeps a grid's column and grouping descriptors out of the grid's own internal render cycle.
/// </summary>
internal sealed class FlareDataGridColumnHost : ComponentBase
{
    /// <summary>
    /// Gets or sets the column descriptors to render.
    /// </summary>
    [Parameter] public RenderFragment? Columns { get; set; }

    /// <summary>
    /// Gets or sets the grouping descriptors to render.
    /// </summary>
    [Parameter] public RenderFragment? Grouping { get; set; }

    /// <summary>
    /// Gets or sets the grid's external parameter version. Internal grid renders reuse the same version,
    /// so their descriptor fragments are not executed again and fresh delegates cannot notify the grid
    /// recursively.
    /// </summary>
    [Parameter] public int Version { get; set; }

    private int _renderedVersion;

    /// <summary>
    /// Captures the version of the first render, because the framework calls <c>ShouldRender</c> only
    /// after that render has already happened.
    /// </summary>
    protected override void OnInitialized()
    {
        _renderedVersion = Version;
    }

    /// <summary>
    /// Writes the cached descriptor fragments into the render tree.
    /// </summary>
    /// <param name="builder">Receives the descriptor fragments.</param>
    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        if (Columns is not null) builder.AddContent(0, Columns);
        if (Grouping is not null) builder.AddContent(1, Grouping);
    }

    /// <summary>
    /// Re-renders only after the owning grid receives external parameters.
    /// </summary>
    /// <returns>True when the external parameter version changed since the descriptor fragments were rendered.</returns>
    protected override bool ShouldRender()
    {
        if (_renderedVersion == Version) return false;
        _renderedVersion = Version;
        return true;
    }
}
