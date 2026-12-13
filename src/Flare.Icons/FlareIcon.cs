using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Flare.Components; // FlareColor (Flare.Theming assembly, Flare.Components namespace)
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Icons;

/// <summary>
/// Provider-agnostic description of a single icon. <see cref="FlareSvgIcon"/> (inline SVG) is the only
/// provider in core; optional add-on packages add their own (Material Symbols font, Material/Fluent SVG, Font
/// Awesome), each carrying that source's own options. Anywhere a component parameter is typed
/// <see cref="FlareIcon"/>, any subclass may be supplied, so the icon provider is a caller choice rather than
/// a component constraint. Render one standalone with <c>FlareIconView</c>.
/// </summary>
public abstract record FlareIcon
{
    /// <summary>Icon size as any CSS length (e.g. <c>"1.5rem"</c>, <c>"20px"</c>). When null the host/theme size applies.</summary>
    public string? Size { get; init; }

    /// <summary>Icon color. A role uses the shared color class; a custom color inlines a local token. Default inherits the current color.</summary>
    public FlareColor Color { get; init; } = FlareColor.Default;

    /// <summary>Accessible label. When set, the icon exposes <c>role="img"</c> + <c>aria-label</c>; otherwise it is <c>aria-hidden</c>.</summary>
    public string? AriaLabel { get; init; }

    /// <summary>Extra CSS class(es) appended to the icon element.</summary>
    public string? Class { get; init; }

    /// <summary>Inline style appended after the icon's own size/color declarations.</summary>
    public string? Style { get; init; }

    // Unmatched attributes forwarded by FlareIconView (its captured splat). Internal: a descriptor has no
    // attribute-capture surface of its own, so the render host supplies them.
    internal IReadOnlyDictionary<string, object>? Attributes { get; init; }

    /// <summary>Emits this icon's markup into the render tree. Implemented per provider.</summary>
    protected abstract void Build(RenderTreeBuilder builder);

    // The fragment is the method-group delegate, which a call site would otherwise allocate on every
    // render. Weak, so an icon built per render still goes away with the rest of the render.
    private static readonly ConditionalWeakTable<FlareIcon, RenderFragment> Fragments = new();

    /// <summary>Returns a <see cref="RenderFragment"/> that renders this icon.</summary>
    public RenderFragment Render() => Fragments.GetValue(this, static icon => icon.Build);

    // Note: there is deliberately NO implicit string -> FlareIcon conversion. Resolving an icon from a name
    // string would defeat trimming (the whole SVG catalog would have to be kept) and reintroduce a runtime
    // lookup; build icons from typed values instead (FlareIcons.Home, MaterialDesign3Icons.Regular.Home,
    // new FlareSvgIcon { Data = "..." }). FlareIcons.Find(id) stays as an explicit catalog API for the
    // built-in set (e.g. an icon-browser page). There is likewise no implicit FlareIcon -> RenderFragment
    // conversion (it makes overload resolution ambiguous); fill a RenderFragment slot with @icon.Render().


    /// <summary>Joins the icon class list: root class, optional provider modifier, color role class, caller class.</summary>
    protected string BuildClass(string? modifier)
    {
        var root = Css.Classes.Icon.Root;
        var role = Color.CssClass;
        var hasModifier = !string.IsNullOrEmpty(modifier);
        var hasExtra = !string.IsNullOrEmpty(Class);
        if (!hasModifier && role is null && !hasExtra) return root;
        // One final string instead of a List and a Join; the switch keeps each shape to one Concat.
        return (hasModifier, role is not null, hasExtra) switch
        {
            (true, true, true) => string.Concat(root, " ", modifier, " ", role, " ", Class),
            (true, true, false) => string.Concat(root, " ", modifier, " ", role),
            (true, false, true) => string.Concat(root, " ", modifier, " ", Class),
            (true, false, false) => string.Concat(root, " ", modifier),
            (false, true, true) => string.Concat(root, " ", role, " ", Class),
            (false, true, false) => string.Concat(root, " ", role),
            _ => string.Concat(root, " ", Class),
        };
    }

    /// <summary>Builds the inline style: font-size (Size), local color token (custom color), a provider extra, then caller Style.</summary>
    protected string? BuildStyle(string? extra)
    {
        var hasSize = !string.IsNullOrEmpty(Size);
        var hasColor = Color.IsCustom;
        var hasExtra = !string.IsNullOrEmpty(extra);
        var hasStyle = !string.IsNullOrEmpty(Style);
        if (!hasSize && !hasColor && !hasExtra && !hasStyle) return null;

        string? result = null;
        if (hasSize) result = $"font-size:{Size}";
        if (hasColor)
        {
            var color = $"{Css.Tokens.LocalColor.Main}:{Color.Value}";
            result = result is null ? color : result + ";" + color;
        }
        if (hasExtra) result = result is null ? extra : result + ";" + extra;
        if (hasStyle) result = result is null ? Style : result + ";" + Style;
        return result;
    }

    /// <summary>Adds the aria-hidden or role/aria-label attributes. Uses <paramref name="seq"/> and <paramref name="seq"/>+1.</summary>
    protected void AddAccessibility(RenderTreeBuilder builder, int seq)
    {
        if (string.IsNullOrEmpty(AriaLabel))
        {
            builder.AddAttribute(seq, "aria-hidden", "true");
        }
        else
        {
            builder.AddAttribute(seq, "role", "img");
            builder.AddAttribute(seq + 1, "aria-label", AriaLabel);
        }
    }

    /// <summary>Splats the host-forwarded unmatched attributes, if any.</summary>
    protected void AddExtraAttributes(RenderTreeBuilder builder, int seq)
    {
        if (Attributes is not null) builder.AddMultipleAttributes(seq, Attributes);
    }
}
