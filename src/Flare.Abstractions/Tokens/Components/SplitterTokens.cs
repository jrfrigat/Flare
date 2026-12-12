using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme tokens for <c>FlareSplitter</c>: how wide the draggable gutter is, how the grip
/// inside it is drawn, and what the gutter and its optional centre icon are coloured. The gutter is the
/// hit target and the grip is the mark inside it, so the two are sized independently - a theme can keep a
/// comfortable drag area while drawing only a hairline.</summary>
public sealed record SplitterTokens
{
    /// <summary>Thickness of the draggable gutter: its width when the splitter is vertical, its height
    /// when horizontal. This is the pointer target, so it is usually larger than the visible grip.</summary>
    [CssVar(Splitter.GutterSize)] public required string GutterSize { get; init; }

    /// <summary>Thickness of the grip bar drawn inside the gutter, across the drag axis.</summary>
    [CssVar(Splitter.GripThickness)] public required string GripThickness { get; init; }

    /// <summary>Length of the grip bar along the gutter. A theme that wants no visible grip sets this to
    /// zero rather than hiding the element.</summary>
    [CssVar(Splitter.GripLength)] public required string GripLength { get; init; }

    /// <summary>Gutter background at rest.</summary>
    [CssVar(Splitter.Color)] public required string Color { get; init; }

    /// <summary>Gutter background while hovered or keyboard-focused.</summary>
    [CssVar(Splitter.HoverColor)] public string HoverColor { get; init; } = $"color-mix(in srgb, {Var(Css.Tokens.Color.Primary)} 24%, transparent)";

    /// <summary>Size of the optional collapse/expand icon centred in the gutter.</summary>
    [CssVar(Splitter.IconSize)] public required string IconSize { get; init; }

    /// <summary>Colour of the centre icon, which must stay legible on <see cref="Color"/> and
    /// <see cref="HoverColor"/> alike.</summary>
    [CssVar(Splitter.IconColor)] public string IconColor { get; init; } = Var(Css.Tokens.Color.OnSurfaceVariant);

    /// <summary>Colour of the grip bar. It sits on <see cref="Color"/> at rest and on
    /// <see cref="HoverColor"/> while hovered, so it has to read against both.</summary>
    [CssVar(Splitter.GripColor)] public string GripColor { get; init; } = Var(Css.Tokens.Color.Outline);

    /// <summary>Colour of the grip bar while hovered or keyboard-focused, drawn on <see cref="HoverColor"/>.
    /// The default keeps <see cref="GripColor"/>, so hovering changes only the gutter unless the theme asks
    /// for a different grip; <see cref="GripPressedColor"/> still wins while the handle is pressed.</summary>
    [CssVar(Splitter.GripHoverColor)] public string GripHoverColor { get; init; } = Var(Splitter.GripColor);

    /// <summary>Corner radius of the grip bar - a pill for a rounded language, a small radius or zero for
    /// a square one. Usually a reference to a shape step.</summary>
    [CssVar(Splitter.GripRadius)] public string GripRadius { get; init; } = Var(Css.Tokens.Shape.Full);

    /// <summary>Grip colour while the handle is pressed and for the whole drag that follows. Set it to
    /// <see cref="GripColor"/> for a language whose grip does not react to a press.</summary>
    [CssVar(Splitter.GripPressedColor)] public string GripPressedColor { get; init; } = Var(Css.Tokens.Color.OnSurface);

    /// <summary>Grip thickness while pressed or dragged. It has to fit inside <see cref="GutterSize"/>,
    /// or the grip spills onto the panes on either side.</summary>
    [CssVar(Splitter.GripPressedThickness)] public required string GripPressedThickness { get; init; }

    /// <summary>Grip length while pressed or dragged.</summary>
    [CssVar(Splitter.GripPressedLength)] public required string GripPressedLength { get; init; }

    /// <summary>Grip corner radius while pressed or dragged.</summary>
    [CssVar(Splitter.GripPressedRadius)] public string GripPressedRadius { get; init; } = Var(Css.Tokens.Shape.Medium);
}
