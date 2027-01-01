# Flare.Components.QrCode

QR code component that renders a fully scannable SVG from a string value, for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library. Add-on package that extends
`Flare.Components`.

Design values are tokens with base-theme defaults: an app overrides the fallback notice size and
the icon plate radius with `QrCodeTokens` and `CssVarMap.FlattenTokens`. The symbol's colors are
parameters (`ForeColor`/`BackColor`) naming the theme's on-surface and surface roles; in a dark
theme the pair inverts, so an app that needs strict dark-on-light passes an explicit pair.

```sh
dotnet add package Flare.Components.QrCode
```

Requires `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point) and a
`Flare.Theme.*` package. Use `<FlareQrCode Value="..." />` once Flare is set up (see the
`Flare.Components` readme), and include the package stylesheet after the core one:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.QrCode/css/qrcode.css" />
```

Encodes in byte mode with Latin-1 byte mapping across versions 1 to 40 of ISO/IEC 18004, picking the
smallest symbol that fits: up to 2953 bytes at error correction level L and 1273 at level H.
Characters outside U+0000..U+00FF are encoded as `?`, so non-Latin text needs an encoder built for it.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
