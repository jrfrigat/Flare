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

Requires `Flare.Components` and a `Flare.Theme.*` package. Use `<FlareTransfer>` once Flare is set up
(see the `Flare.Components` readme).

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
