# Flare.Components

180+ production-ready Blazor UI components - inputs, buttons, layout, navigation, data display,
feedback and overlays - with runtime theme switching and no third-party CSS frameworks.

## Install

`Flare.Components` contains the UI components; the `AddFlare` DI entry point lives in the `Flare.Blazor`
umbrella package, which references this package. Install the umbrella plus a theme:

```sh
dotnet add package Flare.Blazor
dotnet add package Flare.Theme.MaterialDesign3Expressive   # a theme is required
```

If you reference `Flare.Components` directly, add `Flare.Blazor` as well so `AddFlare` is available.

## Use

```csharp
// Program.cs
builder.Services.AddFlare(opts => opts.DefaultTheme = new MaterialDesign3ExpressiveTheme());
```
```html
<!-- host page <head> -->
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
```
```razor
<FlareThemeProvider>
    <FlareButton Variant="ButtonVariant.Filled">Click me</FlareButton>
</FlareThemeProvider>
```

Add-on packages extend this with more components: `Flare.Components.Barcode`, `.Canvas`, `.Carousel`,
`.Gantt`, `.IDE`, `.Kanban`, `.LikeC4`, `.Media`, `.QrCode`, `.Query`, `.RichTextEditor`, `.Scheduler`,
`.Scheduler.Ical`, `.Transfer`.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
