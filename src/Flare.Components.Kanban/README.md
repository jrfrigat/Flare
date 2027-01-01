# Flare.Components.Kanban

Kanban board component (cards draggable between fixed columns) for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library. Add-on package that extends
`Flare.Components`.

```sh
dotnet add package Flare.Components.Kanban
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. Use `<FlareKanban>` once Flare is set up (see the `Flare.Components` readme),
and include the package stylesheet after the core one:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Kanban/css/kanban.css" />
```

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
