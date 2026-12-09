namespace Flare.Components;

/// <summary>
/// Content-box width of an icon-only button, orthogonal to its size. The default is the square the
/// theme draws; narrow and wide trade it for a tighter or roomier box around the same glyph, using the
/// theme's per-side spaces. A theme that names no spaces renders all three the same.
/// </summary>
public enum IconButtonWidth
{
    /// <summary>The theme's square icon-only button - the size grid's height on both axes.</summary>
    Default,

    /// <summary>A narrower-than-square content box, for dense toolbars and inline actions.</summary>
    Narrow,

    /// <summary>A wider-than-square content box, for a primary inline action that needs presence.</summary>
    Wide,
}
