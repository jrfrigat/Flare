# Flare.Components.Gantt

Gantt timeline for the [Flare](https://github.com/jrfrigat/Flare) Blazor component library: a task tree, people,
rooms or machines laid out in time on one axis. Add-on package that extends `Flare.Components`.

```sh
dotnet add package Flare.Components.Gantt
```

## Setup

```csharp
builder.Services.AddFlare();
builder.Services.AddFlareGantt();
```

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Gantt/css/gantt.css" />
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. The timeline takes its look from the theme's semantic `--flare-*` tokens; the
theme itself needs nothing for the Gantt.

## What it does and does not do

- **Draws and reports, never computes the domain.** Capacity, overload, risks and schedules are the application's;
  it passes ready dates, values and statuses.
- **Never changes the application's data.** Every user action arrives as a cancellable event with the proposed
  positions; the application applies them (or not).
- **Built-in calculations** are graph geometry only (`GanttGraph`): pushing successors, the critical path, cycle
  checks; plus the summary of child bars (`GanttRollup`).

## Model

| Type | What it is |
| --- | --- |
| `GanttSpan` | Half-open interval [Start, End). `Day`, `FromDays(first, last)` for whole days, `FromOffsets(..., zone)` for instants. |
| `GanttScale` | Axis step: Hour, Day, Week, Month, Quarter, Year. |
| `GanttSegment(Kind, Span, Label?)` | Part of a bar: work, waiting, a stage. |
| `GanttMarker(Kind, At, RowKey?, Label?)` | A point in time: a milestone, a deadline, today. Without `RowKey` it spans every row. |
| `GanttRegion(Kind, Span, RowKey?, Label?)` | A highlighted range: a sprint, a holiday, maintenance. |
| `GanttCell(RowKey, Span, Kind, Text?, Title?)` | A row's value over a stretch of the axis with a status: hours per day, occupancy. |
| `GanttLink(FromKey, ToKey, Type, Lag, Kind?)` | A FS / SS / FF / SF dependency with a lag. |
| `GanttChange(ItemKey, Span, RowKey?)` | A new position of an item; suggestions (`Suggested`) use it too. |

Rows and items are **your own types** with selectors - no wrappers. A **Kind** is a string key rendered as the
`flare-gantt--kind-{kind}` class and `data-kind`.

## Components

- `FlareGantt` - the shared axis: `Range`, `Scale`, `UnitWidth`, `RowHeight`, `BarInset`, `SideWidth`, `Culture`,
  `NonWorking`, chart-wide `Markers` and `Regions`, `SelectedKey`/`SelectedKeyChanged`, `Compact`, `Corner`,
  `FillWidth`, `Virtual` (draws only the rows and columns near the view), `Endless` + `@bind-Range`,
  `ResizableSide` + `SideWidthChanged` (the column edge is a `FlareSplitter`), `Height`,
  `ResizablePanels` + `PanelSizes`/`PanelSizesChanged`, `ScrollTo(moment)`.
- `FlareGanttPanel<TRow, TItem>` - one projection. Any number of panels share the axis, the scroll and the
  selection by item key. Rows (`Rows`, `RowKey`, `RowChildren`, `RowHeader`, `RowClass`), items (`Items`, `ItemKey`,
  `ItemRow`, `ItemSpan`, `ItemKind`, `ItemSegments`, `ItemProgress`, `ItemLabel`, `ItemTemplate`, `ItemTooltip`,
  `OnItemClick`), layers (`Cells`, `Regions`, `Markers`, `Links`, `ShowCriticalPath`, `Suggested`, `RollupParents`),
  editing (`Editable`, `ScheduleMode`, `AllowRowChange`, `ItemCover`, `NewLinkType`, `OnChange`, `OnLinkCreate`,
  `OnLinkRejected`, `DropGroup`, `ItemDropGroup`), pane sizing (`PanelKey`, `MinHeight`, `MaxHeight`).
- `FlareGanttLegend` - a key whose samples are the same elements the chart draws.

### Resizable panes

With `ResizablePanels="true"` and a definite `Height` the panels share the chart height instead of taking their
content height: each panel scrolls its rows vertically in its own scrollport, all panels share horizontal scrolling
and the time axis, and a vertical `FlareSplitter` between adjacent panels resizes its two neighbours by pointer or
keyboard within their `MinHeight`/`MaxHeight` (pixels; the default minimum is two rows). `PanelSizes` holds the
height shares as fractions keyed by `PanelKey` (`0.5` each when unset, two-way bindable with
`PanelSizesChanged`); panels without an entry share what is left equally, and panels may be added or removed while
the chart runs. The header, the sticky row-header column and virtualization keep working per pane; horizontal
scrolling, the header offset and Alt+wheel stay synchronized across all panes. The stacked layout with the flag off
is unchanged.

## Interaction

- **Pointer:** drag a bar (time and row), drag its edges to resize, drag the dot at its end onto another bar to
  link them. The browser draws the preview; .NET hears one call when the gesture ends. Escape cancels.
- **Keyboard:** Ctrl+Left/Right moves, Ctrl+Shift+Left/Right moves the end, Ctrl+Up/Down changes the row (the focus
  stays on the bar), Enter/Space selects, L starts a link and Enter or a click on the target creates it, Escape cancels.
  Announcements go to an `aria-live` region.
- **Outside drag and drop:** with `DropGroup` every row is one `FlareDropZone`; resolve the unit under the pointer
  with `await gantt.ResolveDrop(e.TargetId)`. `ItemDropGroup` makes the bars drop zones (`GanttItemDropTarget`).

## Look and texts

- Every `--flare-gantt-*` override falls back to semantic base tokens at its point of use. A theme needs no
  Gantt-specific values. Use `new GanttTokens { BarBg = "..." }.FlattenTokens()` with
  `IThemeService.SetCustomTokens` or `DesignTokens.Extended` (extension namespace `Flare.Theming`). Overrides
  inherit normally, so they can also be scoped to a parent. Set them on a kind's class to restyle one kind:

```css
.flare-gantt--kind-waiting {
    --flare-gantt-bar-bg: transparent;
    --flare-gantt-bar-border: var(--flare-color-error);
}
```

- Add your own class to one bar, cell, region or marker with `ItemClass`, `CellClass`, `RegionClass` and
  `MarkerClass` on the panel. The class is emitted next to the structural and kind classes, so your CSS can
  scope `--flare-gantt-*` overrides to it without targeting package element classes. `ItemClass` is called
  for item-backed bars, including suggested ghosts with a source item; summary bars use `SummaryKind`.

- Labels, dependency messages and announcements come from EN/RU resources through `GanttStrings` and
  `CultureInfo.CurrentUICulture`, like other Flare components. Unsupported UI languages fall back to English.
  The chart's `Culture` controls dates and axis formatting independently. `GanttStrings.Describe` formats
  dependency validation messages. The former `Texts`, `EffectiveTexts` and `GanttTexts` API is removed.

## Coming from the Alva incubator

The package grew in the Alva repository. Differences from that copy:
`AddFlareGantt()` is required; UI texts use the application's current UI culture;
the row-header column is resized with `FlareSplitter` (the narrower/wider/reset buttons are gone, Home or a double
click resets, and `SideWidthChanged` reports pixels); leaving the chart no longer cancels a drag (Escape does);
design overrides inherit from the theme and have semantic base-token fallbacks at each use.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
