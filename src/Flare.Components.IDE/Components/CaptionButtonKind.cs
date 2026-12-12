namespace Flare.Components.IDE;

/// <summary>The command a title-bar caption control represents. The kind selects the semantic
/// marker, the built-in Flare default glyph and the close control's danger paint; the host still
/// supplies the accessible label and the command, and may override the glyph with <c>Icon</c>.</summary>
public enum CaptionButtonKind
{
    /// <summary>Minimize the window. The default glyph is <c>FlareIcons.Minimize</c>.</summary>
    Minimize,
    /// <summary>Maximize the window. The default glyph is <c>FlareIcons.Maximize</c>.</summary>
    Maximize,
    /// <summary>Restore the window from its maximized state. The default glyph is
    /// <c>FlareIcons.Restore</c>.</summary>
    Restore,
    /// <summary>Close the window. This is the only kind that takes the danger paint; the default
    /// glyph is <c>FlareIcons.Close</c>.</summary>
    Close,
}
