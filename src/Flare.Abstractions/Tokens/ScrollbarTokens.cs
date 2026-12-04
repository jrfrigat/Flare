using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens;

/// <summary>
/// The scrollbar scale. Until this existed, every scroll container in a Flare application - the shell's
/// content panel, a data grid body, a listbox, a code block, a dialog - painted whatever the user agent
/// chose, which on a dark theme meant a light scrollbar and the loudest thing on the page.
/// </summary>
/// <remarks>
/// <see cref="Thumb"/> and <see cref="Track"/> feed both the standard <c>scrollbar-color</c> pair and
/// the WebKit pseudo-elements, so a theme states the intent once. A language that wants the browser's
/// own scrollbar back sets <see cref="Width"/> to <c>auto</c> and the colours to <c>auto</c>.
/// <para>
/// On the WebKit path <see cref="HitSize"/> is the width of the bar itself - the area a pointer can
/// grab - while <see cref="Size"/> is how thick the thumb paints at rest. A thumb thinner than its
/// bar leaves a transparent border that stays part of the grab area; <see cref="ThumbHoverSize"/>
/// shrinks that border while the pointer is over the thumb, so the thumb widens without moving the
/// content beside it.
/// </para>
/// </remarks>
public sealed record ScrollbarTokens
{
    /// <summary>Standard <c>scrollbar-width</c> keyword: <c>auto</c>, <c>thin</c> or <c>none</c>. Not a
    /// length - the property does not take one.</summary>
    [CssVar(Scrollbar.Width)] public required string Width { get; init; }

    /// <summary>Resting thickness of the painted thumb on the WebKit path, as a length. This is the
    /// visible bar, not the grab target: a theme that wants a wider target sets <see cref="HitSize"/>
    /// and keeps the thumb thin.</summary>
    [CssVar(Scrollbar.Size)] public required string Size { get; init; }

    /// <summary>Width of the scrollbar on the WebKit path - the area a pointer can grab, on both the
    /// vertical and horizontal axes. Defaults to <see cref="Size"/>, which leaves the bar exactly as
    /// wide as its thumb.</summary>
    [CssVar(Scrollbar.HitSize)] public string HitSize { get; init; } = Var(Css.Tokens.Scrollbar.Size);

    /// <summary>Thickness the thumb paints while the pointer is over it. Defaults to
    /// <see cref="Size"/>, so a theme that does not set it keeps the thumb from growing.</summary>
    [CssVar(Scrollbar.ThumbHoverSize)] public string ThumbHoverSize { get; init; } = Var(Css.Tokens.Scrollbar.Size);

    /// <summary>Thumb colour at rest.</summary>
    [CssVar(Scrollbar.Thumb)] public required string Thumb { get; init; }

    /// <summary>Thumb colour while the pointer is over the scroll container.</summary>
    [CssVar(Scrollbar.ThumbHover)] public required string ThumbHover { get; init; }

    /// <summary>Track colour. <c>transparent</c> gives the overlay look, and lets the surface the
    /// container sits on show through instead of a second tone competing with it.</summary>
    [CssVar(Scrollbar.Track)] public required string Track { get; init; }

    /// <summary>Corner radius of the thumb.</summary>
    [CssVar(Scrollbar.Radius)] public required string Radius { get; init; }
}
