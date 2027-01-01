# Flare.Components.LikeC4

LikeC4 architecture viewer for the [Flare](https://github.com/jrfrigat/Flare) Blazor component library:
parses the LikeC4 DSL, lays out the architecture map and renders it with zoom, detail bands, views, flows,
focus, legend and a details panel. Add-on package that extends `Flare.Components`.

```sh
dotnet add package Flare.Components.LikeC4
```

## Setup

```csharp
builder.Services.AddFlare();
builder.Services.AddFlareLikeC4();
```

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.LikeC4/css/likec4.css" />
```

```razor
<FlareLikeC4 Source="@likeC4Source" ViewIdChanged="OnViewChanged" SelectionChanged="OnSelectionChanged" />
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. The viewer reads `--flare-*` semantic tokens and every `--flare-likec4-*`
override falls back to them at the point of use; a theme needs no LikeC4-specific values.

## What it does

- **Parses the LikeC4 DSL** (`specification`, `model`, `views`, `dynamic view`, tags, metadata, notes) through
  `LikeC4Parser.Parse` / `TryParse`, or accepts a prebuilt `LikeC4Model` through `Model`.
- **Fixed deterministic layout**: nested containers, relation layers or grid, routed edges with markers and
  centered edge labels. The picture never re-lays out while zooming or panning.
- **Pan and zoom**: wheel zoom around the pointer, drag the background, two-finger pinch, `Fit`, double-click an
  element for its connections, and keyboard `1`-`9` (detail bands), `+` `-`, `F`, `Esc`, `[` `]` (flows).
- **Drag and drop**: drag a node by its header to reposition it on the map; a container moves with its contents,
  edges and scene bounds follow, and moved positions stay through view, flow and focus changes until the model
  changes. The gesture rides on Flare's shared `FlareDragContext` / `FlareDropZone`.
- **Host-defined zoom levels**: `ZoomLevels` takes any number of `LikeC4ZoomLevel` entries (`Id`, `Title`,
  `MinZoom`, `MaxDepth`, `TargetZoom`, `Compact`, `ShowEdgeLabels`). Without it the viewer uses four defaults
  (overview, containers, components, details), localized at render time. Nodes, edges and labels deeper than
  `MaxDepth` hide at that level, `Compact` hides node summaries and tags, and `ShowEdgeLabels` enables
  relationship labels. A node at its own level shows a large centered title. Relationships whose endpoints are
  hidden aggregate onto visible containers (`Kind xN`).
- **Views and tag filters**: `include *`, explicit include/exclude patterns, tag filters `#tag`, and scoped
  views (`view name of element`) keep ancestors so elements stay inside their containers.
- **Connections projection**: `FocusId` / `FocusIdChanged` and `SetFocusAsync`, `FocusBackAsync` and
  `ClearFocusAsync` show only the focused element, its direct neighbours and incident relationships, with back
  history and neighbour links that jump from one element's connections to another's.
- **Flows** (dynamic views): select them in the toolbar or with `[` `]`, highlight steps with an animated dashed
  path, and read step labels and notes in the panel.
- **Legend and details panel**: the legend is derived from the element and relationship kinds present in the
  scene; the details panel shows technology, summary, description paragraphs and bullet items, tags, metadata,
  columns, relation links and flow links for elements, relationships and flows.
- **Live localization**: `FlareLocalizedComponentBase` + `IStringLocalizer<LikeC4Strings>` with English and
  Russian resources; the component updates mounted labels on a culture change and applications can override
  individual keys.

## Model

| Type | What it is |
| --- | --- |
| `LikeC4Model` | `Specification`, root `Elements`, `Relationships`, `Views`, `DynamicViews`; `FindElement(id)`. |
| `LikeC4Specification` | Declared element kinds, relationship kinds and tags with their style hints. |
| `LikeC4Element` | `Id`, `Kind`, `Title`, `Technology`, `Summary`, `Description`, `Tags`, `Metadata`, `Children`. |
| `LikeC4Relationship` | `From`, `To`, `Kind`, `Label`, `Description`, `Tags`. |
| `LikeC4View` | `Id`, `Title`, `Description`, `Of`, `IncludeAll`, `Include`, `Exclude`. |
| `LikeC4DynamicView` | `Id`, `Title`, `Description`, `Steps` (`From`, `To`, `Label`, `Notes`). |
| `LikeC4ZoomLevel` | `Id`, `Title`, `MinZoom`, `MaxDepth`, `TargetZoom`, `Compact`, `ShowEdgeLabels`. |
| `LikeC4Selection` | `Kind` (`None`, `Element`, `Relationship`, `DynamicStep`), `Id`, `Index`. |

## Component

`FlareLikeC4` parameters: `Source`, `Model`, `ViewId`/`ViewIdChanged`, `FlowId`/`FlowIdChanged`,
`FocusId`/`FocusIdChanged`, `Selection`/`SelectionChanged`, `ShowLegend`, `ShowDetails`, `ShowToolbar`,
`AriaLabel`, `EmptyText`, `ZoomLevels`, `ZoomChanged`, plus the inherited `Class`, `Style` and additional
attributes. Methods: `FitAsync`, `FocusAsync`, `SetViewAsync`, `SetFlowAsync`, `SetFocusAsync`, `FocusBackAsync`,
`ClearFocusAsync`, `SelectAsync`.

## Look and texts

Every visual value is exposed through `LikeC4Tokens` (`--flare-likec4-*`): surfaces, borders, radii, spacings,
typography sizes, opacities, dash patterns, motion and the semantic tone palette. Most defaults are built
from the theme's base tokens; a few structural values are literals where no base scale exists (text
transform, edge opacity). Apply overrides with `CssVarMap.FlattenTokens`:

```csharp
var tokens = new LikeC4Tokens { Radius = Var(Css.Tokens.Shape.ExtraLarge) }.FlattenTokens();
```

Style hints from the DSL (tone, shape, border, line, size) are emitted as `data-*` attributes over semantic
roles; every class lives in `Flare.Css.Classes.LikeC4`.

MIT licensed.
