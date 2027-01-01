# Flare.Components.Transfer

Transfer / dual-list-box component for moving items between two lists, for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library. Add-on package that extends
`Flare.Components`.

Design values are tokens with base-theme defaults: an app overrides them with
`TransferTokens` and `CssVarMap.FlattenTokens`, so the panels, headers, rows and focus offsets
follow any theme without touching the component.

```sh
dotnet add package Flare.Components.Transfer
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. Use `<FlareTransfer>` once Flare is set up (see the `Flare.Components` readme),
and include the package stylesheet after the core one:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Transfer/css/transfer.css" />
```

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
