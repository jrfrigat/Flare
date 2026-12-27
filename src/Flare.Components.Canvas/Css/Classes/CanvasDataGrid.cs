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
    /// <summary>The <c>flare-canvas-grid__menus</c> class: the header strip holding the per-column menu filter triggers.</summary>
    public const string Menus = "flare-canvas-grid__menus";
    /// <summary>The <c>flare-canvas-grid__menu-cell</c> class: one header menu filter wrapper, positioned over its column.</summary>
    public const string MenuCell = "flare-canvas-grid__menu-cell";
    /// <summary>The <c>flare-canvas-grid__editor-host</c> class: the layer the cell and row editors are placed in.</summary>
    public const string EditorHost = "flare-canvas-grid__editor-host";
    /// <summary>The <c>flare-canvas-grid__editor-cell</c> class: the box the active cell or row editor fills.</summary>
    public const string EditorCell = "flare-canvas-grid__editor-cell";
    /// <summary>The <c>flare-canvas-grid__edit-actions</c> class: the floating save and cancel actions of an edited row.</summary>
    public const string EditActions = "flare-canvas-grid__edit-actions";
    /// <summary>The <c>flare-canvas-grid__batch-bar</c> class: the toolbar shown while rows are in the batch edit.</summary>
    public const string BatchBar = "flare-canvas-grid__batch-bar";
    /// <summary>The <c>flare-canvas-grid__editor-bar</c> class: the floating save and cancel actions of an inline row edit.</summary>
    public const string EditorBar = "flare-canvas-grid__editor-bar";
    /// <summary>The <c>flare-canvas-grid__batch-count</c> class: the edited row count inside the batch toolbar.</summary>
    public const string BatchCount = "flare-canvas-grid__batch-count";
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
    /// <summary>The <c>flare-canvas-grid__probe-check-mark</c> class: a probe painted in the checkbox check-mark color.</summary>
    public const string ProbeCheckMark = "flare-canvas-grid__probe-check-mark";
    /// <summary>The <c>flare-canvas-grid__probe-muted</c> class: a probe painted in the muted-cell text color.</summary>
    public const string ProbeMuted = "flare-canvas-grid__probe-muted";
    /// <summary>The <c>flare-canvas-grid__probe-disabled</c> class: a probe painted with the disabled-cell background and text.</summary>
    public const string ProbeDisabled = "flare-canvas-grid__probe-disabled";
    /// <summary>The <c>flare-canvas-grid__probe-header-disabled</c> class: a probe carrying the dimmed-header opacity.</summary>
    public const string ProbeHeaderDisabled = "flare-canvas-grid__probe-header-disabled";
    /// <summary>The <c>flare-canvas-grid__probe-column</c> class: a stacked probe for a two-line header cell.</summary>
    public const string ProbeColumn = "flare-canvas-grid__probe-column";
    /// <summary>The <c>flare-canvas-grid__probe-subtitle</c> class: a probe painted with the header-subtitle typography and color.</summary>
    public const string ProbeSubtitle = "flare-canvas-grid__probe-subtitle";
    /// <summary>The <c>flare-canvas-grid__active-cell</c> class: the visually hidden cell named by <c>aria-activedescendant</c>.</summary>
    public const string ActiveCell = "flare-canvas-grid__active-cell";
    /// <summary>The <c>flare-canvas-grid__empty</c> class: the overlay shown when there are no rows.</summary>
    public const string Empty = "flare-canvas-grid__empty";
}
