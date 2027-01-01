# Flare.Components.IDE

IDE-style layout components for the [Flare](https://github.com/jrfrigat/Flare) Blazor component
library - ribbon, document tabs, tool panels, splitter and status bar. Add-on package that extends
`Flare.Components`.

```sh
dotnet add package Flare.Components.IDE
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. Register with `builder.Services.AddFlareIde()` (see the `Flare.Components`
readme for base setup).

The chrome's geometry is a set of `--flare-ide-*` variables a host can set per instance; their
defaults live in the stylesheet, and the theme supplies only the base roles. Typed overrides sit in
`IdeTokens` and map with `CssVarMap.FlattenTokens`, so a host can retune icon sizes, tracking and
the geometry without touching the component or the theme. `DockTokens`, mapped the same way, covers
the dock: its gutter and group minimum, the caption background and text color at rest and while its
group is focused or shown as an overlay, and the background and shadow of an overlay pane.
`SettingsTokens`, mapped the same way, covers the settings document's navigation panel: its
background, text color and the border along its inline end. A `DockItem` can set an `AccentColor`
(`FlareColor`): its active tab then draws a stripe along the outer edge of the tab strip, independent
of the label template, with the thickness taken from `DockTokens.TabAccentSize` (the theme's tab
indicator thickness by default). `PropGridTokens` covers the property sheet: its root surface and
frame, title, row borders, padding and colors, name column width, row minimum height, and the
per-size row typography and padding that `FlarePropertyGrid.Size` selects; `NameColumnWidth` sets
the name column track of one grid.

## Dynamic docking

Use `FlareDockWorkspace` to make any Blazor content dockable. Supply a `DockGroup` for
the initial tabs or a tree of `DockSplit` and `DockGroup` nodes. Reference the core stylesheet and `_content/Flare.Components.IDE/css/flare-ide.css`, and give the
workspace room to expand:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.IDE/css/flare-ide.css" />
```

```razor
@using Flare.Components.IDE

<FlareDockWorkspace Layout="_layout" Items="_items" OnChangeRequested="Apply">
    <ContentTemplate Context="item">
        <FlareText>@item.Title</FlareText>
    </ContentTemplate>
</FlareDockWorkspace>

@code {
    private DockNode _layout = new DockGroup("main", ["data", "report"], "data");
    private readonly DockItem[] _items = [new("data", "Data"), new("report", "Report")];

    private void Apply(DockLayoutChange change)
    {
        if (ReferenceEquals(change.Previous, _layout))
            _layout = change.Proposed;
    }
}
```

Drag a tab to a group edge to create a split. The tab actions menu also supports moving,
reordering, and splitting by click, tap, or keyboard. Each group keeps its own selection.
Use unique item and node keys. A group can be empty when it is the root.

The branches of a split can become collapsible panels: `StartPanel` and `EndPanel` control a
horizontal split, and `BottomPanel` controls the second branch of a vertical split. `Collapsed`
leaves a rail on the matching edge, `Overlay` floats the branch over its neighbour while
unpinned, and `Docked` keeps the ordinary split. `SideRailTemplate` draws every rail and
`OverlayDismissed` reports a dismissed overlay.

`GroupTabs` configures one group's tab strip through the `DockGroupTabs` record: `Placement`
picks the top, bottom, left or right edge, `Variant` applies a `TabsVariant`, and `Rotation`
turns the labels with a `TabLabelRotation`. `IconSize` sets the icon size of that strip only and
otherwise takes the theme's shared tab icon role. A left or right strip is a vertical column with
the pane inset beside it; the group caption stays above both. Groups without an entry use the
top edge, the default variant and no rotation.

Set `AdaptiveTabCompression` to fit tabs to each group. It is off by default.
As a group narrows, tab labels truncate, then give way to the draggable icons.
The icon comes from `DockItem.Icon` and defaults to a vertical ellipsis. Each tab keeps
`DockItem.Title` as its accessible name. The scroll arrows appear when the compact tabs
need more room. Widen the group to restore the labels.
Use `TabLabelTemplate` to customize the contents after the icon. The full `TabTemplate`
keeps its separate grip and uses `DockItem.Icon` or a short title in the compact view.
Use `TabMarkerTemplate` for indicators that should stay visible and `TabActionsTemplate` for tab controls.
Set `UseTabContextMenu` to move tab actions from the end of each strip into a menu opened from a tab
with right-click, the context-menu key or Shift+F10. Supply `TabContextMenuTemplate` to replace that
menu's entries: the template receives a `DockTabContext` with the tab item, its group, whether closing
and splitting are allowed, and `CloseAsync()`/`SplitAsync(DockAxis)` actions.

The application owns the accepted layout. It can reject a request by keeping its current
layout. After an asynchronous confirmation, check that the request's `Previous` layout
is still current. Save your own layout representation and application data as needed.

An active item retains its component when it moves within the same workspace and renderer.
Use `DockItem.KeepAlive` to retain a visited item when its tab becomes inactive. Closing
releases the component. The application can restore its data when it opens the item again.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
