# Flare.Components.RichTextEditor

Rich text (WYSIWYG) editor component for the [Flare](https://github.com/jrfrigat/Flare) Blazor
component library. Add-on package that extends `Flare.Components`.

Design values are tokens with base-theme defaults: an app overrides them with
`RichTextEditorTokens` and `CssVarMap.FlattenTokens`, so the frame, toolbar, content type and
heading labels follow any theme without touching the component.

```sh
dotnet add package Flare.Components.RichTextEditor
```

Requires `Flare.Components` and a `Flare.Theme.*` package. Use `<FlareRichTextEditor>` once Flare is
set up (see the `Flare.Components` readme).

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
