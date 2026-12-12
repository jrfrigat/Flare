using Flare.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.IDE;

/// <summary>
/// A title-bar button for a window command. It renders the built-in <see cref="FlareIcons"/> glyph for
/// <see cref="Kind"/> by default; a host may supply any <see cref="FlareIcon"/> provider or custom
/// <see cref="ChildContent"/> instead. Its size and visual states use base theme tokens. Hosts can
/// override individual <c>--flare-caption-*</c> variables on the title-bar container. Pressing the
/// button stops mousedown propagation so the title bar does not start dragging.
/// <see cref="OnMouseDown"/> lets the host observe the press.
/// </summary>
public partial class FlareCaptionButton : FlareComponentBase
{
    /// <summary>Which window command the control represents. The kind selects the built-in Flare glyph
    /// and gives the close control its danger paint; it does not decide the label or command. An
    /// explicit <see cref="Icon"/> overrides the default glyph. Defaults to
    /// <see cref="CaptionButtonKind.Minimize"/>, the harmless choice when a host omits it.</summary>
    [Parameter] public CaptionButtonKind Kind { get; set; } = CaptionButtonKind.Minimize;

    /// <summary>Disables the control. The disabled state still reserves the title-bar space but
    /// draws no hover or pressed surface.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Callback invoked when the control is clicked. The host runs its window command here.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>Callback invoked when the control receives a mousedown, after propagation has been
    /// stopped. Use it when the host needs to observe the press; the stop itself is always applied, so
    /// a title-bar drag never starts from a caption control.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnMouseDown { get; set; }

    /// <summary>Accessible label forwarded as <c>aria-label</c>. Strongly recommended: the control is
    /// icon-only and the library supplies no product text.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Hint shown on hover (native <c>title</c>), normally the same words as the accessible
    /// label. For a styled bubble, wrap the control in a <see cref="FlareTooltip"/> instead.</summary>
    [Parameter] public string? Tooltip { get; set; }

    /// <summary>The glyph rendered inside the control - any provider (<see cref="FlareSvgIcon"/> or an
    /// add-on pack type). When null, the built-in <see cref="FlareIcons"/> glyph for <see cref="Kind"/>
    /// is used. It uses the caption glyph size unless the descriptor states its own size. Ignored when
    /// <see cref="ChildContent"/> is supplied.</summary>
    [Parameter] public FlareIcon? Icon { get; set; }

    /// <summary>Custom glyph content, used in place of <see cref="Icon"/> and the default glyph. The
    /// host owns its size and paint when it supplies this.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    // The control is the button element itself, so it has no wrapper class of its own beyond its root.
    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Ide.CaptionButton.Root;

    private ElementReference _element;

    private string ButtonCssClass => BuildCssClass(
        Kind == CaptionButtonKind.Close ? Css.Classes.Ide.CaptionButton.Close : null);

    // Switch rather than Enum.ToString: the marker is read by hosts and tests, and a generated name
    // table is one allocation and one reflection path the hot path does not need.
    private string _kindValue => Kind switch
    {
        CaptionButtonKind.Maximize => "maximize",
        CaptionButtonKind.Restore => "restore",
        CaptionButtonKind.Close => "close",
        _ => "minimize",
    };

    // The built-in glyph for the kind. It is a value, not a lookup: the descriptors are FlareIcons
    // singletons and the switch adds no reflection or icon-catalog lookup to the hot path.
    private FlareIcon DefaultIcon => Kind switch
    {
        CaptionButtonKind.Maximize => FlareIcons.Maximize,
        CaptionButtonKind.Restore => FlareIcons.Restore,
        CaptionButtonKind.Close => FlareIcons.Close,
        _ => FlareIcons.Minimize,
    };

    // Propagation is stopped by the event modifier in the markup whether or not a callback is attached;
    // this handler only forwards the press to the host when it asked for it.
    private async Task HandleMouseDown(MouseEventArgs e)
    {
        if (OnMouseDown.HasDelegate) await OnMouseDown.InvokeAsync(e);
    }

    /// <summary>Sets keyboard focus to the control.</summary>
    public ValueTask FocusAsync() => _element.FocusAsync();
}
