using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.IDE;

public partial class FlareDockWorkspace
{
    /// <summary>The edge used by tab strips that have no group-specific placement.</summary>
    [Parameter] public TabStripPlacement TabStripPlacement { get; set; } = TabStripPlacement.Top;

    /// <summary>Selects the tab strip edge for each group.</summary>
    [Parameter] public Func<DockGroup, TabStripPlacement>? TabStripPlacementForGroup { get; set; }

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

    /// <summary>Supplies the controls or labels displayed in a collapsed side rail.</summary>
    [Parameter] public RenderFragment<DockPanelSide>? SideRailTemplate { get; set; }

    /// <summary>Supplies host actions at the end of a group's tab strip.</summary>
    [Parameter] public RenderFragment<DockGroup>? GroupActionsTemplate { get; set; }

    /// <summary>Requests dismissal when the user presses Escape or clicks outside an overlaid branch.</summary>
    [Parameter] public EventCallback<DockPanelSide> OverlayDismissed { get; set; }

    private TabStripPlacement DefaultTabStripPlacement(DockGroup group) => TabStripPlacement;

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
