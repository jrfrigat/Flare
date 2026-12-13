using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.IDE;

public partial class FlareDockWorkspace
{
    /// <summary>Supplies the tab strip presentation of each group: the edge it sits on, the visual variant
    /// and the label rotation. Every group configures its own; a group without an entry uses the top edge,
    /// the default variant and no rotation.</summary>
    [Parameter] public Func<DockGroup, DockGroupTabs>? GroupTabs { get; set; }

    /// <summary>Supplies content above a group's pane, independent of its tab strip. Return null for groups without a caption.</summary>
    [Parameter] public Func<DockGroup, RenderFragment?>? GroupCaptionTemplate { get; set; }

    /// <summary>Controls whether each group's tab strip is visible. Groups show their tab strip by default.</summary>
    [Parameter] public Func<DockGroup, bool>? ShowTabStripForGroup { get; set; }

    /// <summary>Controls the presentation of the start branch of a horizontal split.</summary>
    [Parameter] public DockSidePanel? StartPanel { get; set; }

    /// <summary>Controls the presentation of the end branch of a horizontal split.</summary>
    [Parameter] public DockSidePanel? EndPanel { get; set; }

    /// <summary>Controls the presentation of the second branch of a vertical split as a bottom panel.
    /// The panel is collapsed to a rail at the bottom edge, or overlays the first branch while unpinned.</summary>
    [Parameter] public DockSidePanel? BottomPanel { get; set; }

    /// <summary>Supplies the controls or labels displayed in a collapsed side rail. A tab strip built
    /// with <see cref="TabsVariant.TextIndicator"/> takes the rail's outer-edge indicator line from
    /// the IDE stylesheet.</summary>
    [Parameter] public RenderFragment<DockPanelSide>? SideRailTemplate { get; set; }

    /// <summary>Supplies host actions at the end of a group's tab strip.</summary>
    [Parameter] public RenderFragment<DockGroup>? GroupActionsTemplate { get; set; }

    /// <summary>Requests dismissal when the user presses Escape or clicks outside an overlaid branch.</summary>
    [Parameter] public EventCallback<DockPanelSide> OverlayDismissed { get; set; }

    private static string? OverlayClass(DockGeometry.Entry entry) => entry.Overlay ? DockCss.Overlay : null;

    private async Task DismissOverlayOnEscapeAsync(KeyboardEventArgs args)
    {
        if (args.Key != "Escape" || !OverlayDismissed.HasDelegate || _dragLayout is not null)
        {
            return;
        }

        foreach (var rail in _geometry.Rails)
        {
            if (rail.Mode == DockSidePanelMode.Overlay)
            {
                await DismissOverlayAsync(rail.Side);
                break;
            }
        }
    }

    private string RailId(DockPanelSide side) => $"{_canvasId}-rail-{side}";

    private async Task DismissOverlayAsync(DockPanelSide side)
    {
        await OverlayDismissed.InvokeAsync(side);
        await CallJsAsync("focusElement", _canvas, RailId(side));
    }
}
