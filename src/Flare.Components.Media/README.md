# Flare.Components.Media

Media components for the [Flare](https://github.com/jrfrigat/Flare) Blazor component library:
`FlareVideoPlayer` and `FlareSignaturePad`. Add-on package that extends `Flare.Components`.

File upload lives in `Flare.Components` since 0.8.0 - it takes any file, so it was never a media
component; you no longer need this package to reach it.

Design values are tokens with base-theme defaults: an app overrides them with `MediaTokens` and
`CssVarMap.FlattenTokens`, so any theme recolors the player and the signature canvas without
touching the component.

```sh
dotnet add package Flare.Components.Media
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package (see the `Flare.Components` readme for base setup). Include the package
stylesheet after the core one; it imports the video player and signature pad stylesheets:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Media/css/flare-media.css" />
```

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
