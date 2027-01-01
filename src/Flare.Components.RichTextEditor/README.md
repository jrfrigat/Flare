# Flare.Components.RichTextEditor

Rich text (WYSIWYG) editor component for the [Flare](https://github.com/jrfrigat/Flare) Blazor
component library. Add-on package that extends `Flare.Components`.

Design values are tokens with base-theme defaults: an app overrides them with
`RichTextEditorTokens` and `CssVarMap.FlattenTokens`, so the frame, toolbar, content type and
heading labels follow any theme without touching the component.

```sh
dotnet add package Flare.Components.RichTextEditor
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. Use `<FlareRichTextEditor>` once Flare is set up (see the `Flare.Components`
readme), and include the package stylesheet after the core one:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.RichTextEditor/css/richtexteditor.css" />
```

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
