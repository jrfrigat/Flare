using System.Globalization;
using Flare.Components;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Flare.Components.IDE;

// Naming and zone helpers for FlareDockWorkspace.
public partial class FlareDockWorkspace : FlareLocalizedComponentBase
{
    private string? TabsVariantClass(TabsVariant variant) => variant switch
    {
        TabsVariant.Underline => Css.Classes.Tabs.Underline,
        TabsVariant.Primary => Css.Classes.Tabs.Primary,
        TabsVariant.Secondary => Css.Classes.Tabs.Secondary,
        TabsVariant.Text => Css.Classes.Tabs.Text,
        TabsVariant.TextIndicator => Css.Classes.Tabs.TextIndicator,
        TabsVariant.Tonal => Css.Classes.Tabs.Tonal,
        TabsVariant.Filled => Css.Classes.Tabs.Filled,
        TabsVariant.Outlined => Css.Classes.Tabs.Outlined,
        _ => null
    };

    private static bool IsRotated(TabLabelRotation rotation) =>
        rotation is TabLabelRotation.Rotate90 or TabLabelRotation.Rotate270;

    private static string TabsPlacementName(TabsPlacement placement) => placement switch
    {
        TabsPlacement.Bottom => "bottom",
        TabsPlacement.Left => "left",
        TabsPlacement.Right => "right",
        _ => "top"
    };

    private static string LabelRotationName(TabLabelRotation rotation) => rotation switch
    {
        TabLabelRotation.Rotate90 => "90",
        TabLabelRotation.Rotate180 => "180",
        TabLabelRotation.Rotate270 => "270",
        _ => "0"
    };

    private string Id(string key)
    {
        if (_ids.TryGetValue(key, out var id)) return id;
        id = $"d{++_nextId}";
        _ids.Add(key, id);
        return id;
    }

    private string TabId(string key) => $"{_canvasId}-tab-{Id(key)}";
    private string PanelId(string key) => $"{_canvasId}-panel-{Id(key)}";
    private string HeaderId(string key) => $"{_canvasId}-group-{Id(key)}";
    private string DragId(string key) => $"{_canvasId}-drag-{Id(key)}";
    private string ZoneId(string key, string zone) => $"{_canvasId}-{Id(key)}-{zone}";
    private string ActionsId(string key) => $"{_canvasId}-actions-{Id(key)}";
    private string ActionsToggleId(string key) => $"{_canvasId}-actions-toggle-{Id(key)}";
    private string Text(string key) => Localizer<IdeStrings>()[key].Value;
    private string TabListLabel(DockGroup group) => GroupLabel?.Invoke(group) ??
        (group.Items.Length > 0 ? _catalog[group.Items[0]].Title : Text("Dock_Empty"));
    private static string TabIndex(DockGroup group, string key) =>
        key == (group.ActiveKey ?? group.Items[0]) ? "0" : "-1";
    private bool HasZone(DockDropZones zones) => (DropZones & zones) != 0;
    private bool AllowsZone(string zone) => HasZone(zone switch
    {
        "into" => DockDropZones.Into,
        "start" => DockDropZones.Start,
        "end" => DockDropZones.End,
        "top" => DockDropZones.Top,
        "bottom" => DockDropZones.Bottom,
        _ => DockDropZones.None
    });
    private static string Pixels(double size) => $"{DockGeometry.CssNumber(size)}px";
    private bool MayRequest(DockAction action, string? key, string target) =>
        OnChangeRequested.HasDelegate && (CanRequest?.Invoke(action, key, target) ?? true);
}
