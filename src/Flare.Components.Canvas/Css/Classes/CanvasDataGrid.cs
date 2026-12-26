namespace Flare.Css.Classes;

/// <summary>CSS classes of <c>FlareCanvasDataGrid</c>: the canvas viewport, its layers and the style probe.</summary>
public static class CanvasDataGrid
{
    /// <summary>The <c>flare-canvas-grid</c> root class.</summary>
    public const string Root = "flare-canvas-grid";
    /// <summary>The <c>flare-canvas-grid--fill</c> class: the grid spends the height of its box.</summary>
    public const string Fill = "flare-canvas-grid--fill";
    /// <summary>The <c>flare-canvas-grid--bounded</c> class: a written height caps the component.</summary>
    public const string Bounded = "flare-canvas-grid--bounded";
    /// <summary>The <c>flare-canvas-grid--sized</c> class: a percentage height sizes the component.</summary>
    public const string Sized = "flare-canvas-grid--sized";
    /// <summary>The <c>flare-canvas-grid__viewport</c> class: the box the canvas fills.</summary>
    public const string Viewport = "flare-canvas-grid__viewport";
    /// <summary>The <c>flare-canvas-grid__scroller</c> class: the native scroll container carrying the scrollbars and input.</summary>
    public const string Scroller = "flare-canvas-grid__scroller";
    /// <summary>The <c>flare-canvas-grid__spacer</c> class: the sized element that gives the scroller its range.</summary>
    public const string Spacer = "flare-canvas-grid__spacer";
    /// <summary>The <c>flare-canvas-grid__canvas</c> class: the drawing surface.</summary>
    public const string Canvas = "flare-canvas-grid__canvas";
    /// <summary>The <c>flare-canvas-grid__filters</c> class: the strip holding the per-column filter fields.</summary>
    public const string Filters = "flare-canvas-grid__filters";
    /// <summary>The <c>flare-canvas-grid__filter-cell</c> class: one column's filter field wrapper.</summary>
    public const string FilterCell = "flare-canvas-grid__filter-cell";
    /// <summary>The <c>flare-canvas-grid__editor-host</c> class: the layer the cell editor is placed in.</summary>
    public const string EditorHost = "flare-canvas-grid__editor-host";
    /// <summary>The <c>flare-canvas-grid__editor</c> class: the single overlay input used while a cell is edited.</summary>
    public const string Editor = "flare-canvas-grid__editor";
    /// <summary>The <c>flare-canvas-grid__probe</c> class: the hidden copy of the grid whose computed styles the renderer reads.</summary>
    public const string Probe = "flare-canvas-grid__probe";
    /// <summary>The <c>flare-canvas-grid__probe-hover</c> class: a probe painted from the hover state-layer token.</summary>
    public const string ProbeHover = "flare-canvas-grid__probe-hover";
    /// <summary>The <c>flare-canvas-grid__probe-selected-hover</c> class: a probe painted from the selected-hover state-layer token.</summary>
    public const string ProbeSelectedHover = "flare-canvas-grid__probe-selected-hover";
    /// <summary>The <c>flare-canvas-grid__probe-sortable-hover</c> class: a probe carrying the sortable header hover paint.</summary>
    public const string ProbeSortableHover = "flare-canvas-grid__probe-sortable-hover";
    /// <summary>The <c>flare-canvas-grid__probe-resize</c> class: a probe sized from the resize-handle width token.</summary>
    public const string ProbeResize = "flare-canvas-grid__probe-resize";
    /// <summary>The <c>flare-canvas-grid__probe-resize-line</c> class: a probe carrying the idle resize indicator line.</summary>
    public const string ProbeResizeLine = "flare-canvas-grid__probe-resize-line";
    /// <summary>The <c>flare-canvas-grid__probe-resize-line-active</c> class: a probe carrying the active resize indicator line.</summary>
    public const string ProbeResizeLineActive = "flare-canvas-grid__probe-resize-line-active";
    /// <summary>The <c>flare-canvas-grid__probe-divider</c> class: a probe carrying the bordered column divider.</summary>
    public const string ProbeDivider = "flare-canvas-grid__probe-divider";
    /// <summary>The <c>flare-canvas-grid__probe-sort-size</c> class: a probe sized from the sort-icon size token.</summary>
    public const string ProbeSortSize = "flare-canvas-grid__probe-sort-size";
    /// <summary>The <c>flare-canvas-grid__active-cell</c> class: the visually hidden cell named by <c>aria-activedescendant</c>.</summary>
    public const string ActiveCell = "flare-canvas-grid__active-cell";
    /// <summary>The <c>flare-canvas-grid__empty</c> class: the overlay shown when there are no rows.</summary>
    public const string Empty = "flare-canvas-grid__empty";
}
