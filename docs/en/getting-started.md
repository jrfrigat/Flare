# Flare - Getting Started

> [Русская версия ->](../ru/getting-started.md) - [README](https://github.com/jrfrigat/Flare/blob/main/README.md) - [Architecture](architecture.md)

---

## Requirements

- .NET SDK 11 (to build). The Flare libraries are **.NET 11-first but multi-target net8.0, net9.0,
  net10.0 and net11.0**, so they run on a .NET 8, 9, 10, or 11 app.
- Blazor WebAssembly **or** Blazor Server (both are supported)

---

## 1. Installation

```sh
dotnet add package Flare.Blazor
```

This pulls in the core:
- `Flare.Abstractions` - ports + design-token model (dependency-free)
- `Flare.Theming` - theme engine; `Flare.Infrastructure` - browser/host adapters
- `Flare.Components` - 180+ UI components

Flare ships **no themes** - each design system is a separate package. Add the ones you need:

```sh
dotnet add package Flare.Theme.MaterialDesign3Expressive
dotnet add package Flare.Theme.MaterialDesign3   # baseline Material Design 3 (non-Expressive)
dotnet add package Flare.Theme.MaterialDesign2
dotnet add package Flare.Theme.FluentUI2
# and, if needed: Flare.Theme.Aero, Flare.Theme.LiquidGlass, Flare.Theme.VisualStudio
```

---

## 2. DI setup

**`Program.cs`:**
```csharp
using Flare.Extensions;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign3.Tokens;   // Md3Palettes
using Flare.Theme.FluentUI2;

builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme = new MaterialDesign3ExpressiveTheme();        // default design system
    opts.DefaultPalette = Md3Palettes.Violet;  // default palette
    opts.DefaultMode = ThemeMode.Auto;         // Light / Dark / Auto
});

// Register the other themes that should be available at runtime.
// Referencing a package alone does not register its theme; new Theme() keeps the type referenced.
builder.Services.AddFlareTheme(new FluentUI2Theme());
```

> `AddFlare` registers `ISnackbarService`, `IDialogService` and `IMessageBoxService` itself -
> no separate registration is needed.

> **Dynamic Color** - want the palette to follow the OS/browser accent (Windows/macOS accent,
> Android Material You)? Add `opts.UseDynamicPalette = true;` and a fallback:
> `opts.DynamicFallbackPalette = Md3Palettes.Violet;`. Note: Chrome/Edge do not expose the real OS
> accent (they return a fixed placeholder); the genuine accent works in Firefox, and the fallback
> palette is used elsewhere. See
> [Theme creation -> Dynamic Color](theme-creation-guide.md#dynamic-color-palette-from-the-os-accent).

---

## 3. Wiring up the styles

**Blazor WASM (`wwwroot/index.html`) or Blazor Server (`App.razor` / `_Host.cshtml`):**

```html
<head>
    <!-- One line: applies the saved theme classes to <html> before the first frame (no theme flash)
         and fires "flare:ready" when the app is styled. It draws no splash - your app owns that.
         data-default-* is what a first-time visitor gets, before anything is saved: name the same
         theme and palette you register in Program.cs. -->
    <script src="_content/Flare.Components/js/flare-bootstrap.js"
            data-default-theme="md3-expressive" data-default-palette="md3-violet"></script>
    <!-- All component styles -->
    <link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
</head>
```

> Icons are inline SVG (the built-in `FlareIcons` set), so there is **no icon font to add**. For provider
> icon packages (Material Symbols / Fluent / Font Awesome), see [Icons](icons.md).

### Theme stylesheets: automatic or in your own head

A theme ships its own CSS - fonts, base tokens, component overrides - listed in `ITheme.StyleAssets`.
There are two ways to get it onto the page.

**Automatic (the default).** `FlareThemeProvider` writes the links itself and waits for the active
theme's sheets to load before it reveals the app. There is nothing to add. By default `FlareStyles`
has `ActiveOnly="true"`: only the active theme's and palette's sheets are emitted, and a theme or
palette the user switches to has its missing sheets fetched on the way in. Render
`<FlareStyles ActiveOnly="false" />` yourself only when every registered theme's and palette's sheets
must be in the head up front - for CSS of your own that reads an inactive theme's variables, or for
switching without the provider. The cost shows in a WebAssembly app: the links reach the page only
after .NET has started, so the theme CSS is a second wave of requests behind the runtime. With server
prerendering the links are already part of the first HTML.

**Manual (fastest first frame).** Put the active theme's links in your `<head>`, next to the component
CSS, so the browser fetches them with the page:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<!-- The active theme's StyleAssets (here: Material 3 Expressive - its font, then its one stylesheet) -->
<link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@400;500;700&display=swap" />
<link rel="stylesheet" href="_content/Flare.Theme.MaterialDesign3Expressive/css/components.css" />
```

and tell the provider:

```razor
<FlareThemeProvider Stylesheets="ThemeStylesheets.Manual">
```

In manual mode the provider writes no links of its own, so no sheet is fetched and applied twice. It
still waits for the active theme's sheets and the active palette's `StyleAsset`, recognises a link you
wrote by its address however it is spelled (`_content/...`, `/_content/...`, `./_content/...`), and adds
only what is missing - a theme or palette the user switches to at run time, or a sheet a newer theme
version lists. A link you forget costs a late request, not an unstyled page.

Most in-box themes ship all of their CSS as one stylesheet, `_content/Flare.Theme.<Name>/css/components.css`;
the Material Design 2 and Material Design 3 Expressive themes add a Google Fonts link in front of it, and
the baseline Material Design 3 theme lists only its Google Fonts link (its colors and tokens are applied
by the component CSS). The exact list is the theme's `StyleAssets` - print it once with
`@foreach (var href in ThemeService.CurrentTheme.StyleAssets)` or read it from the browser's network
panel - and its order is the order to keep.

---

## 4. Wrap with the theme provider

**`App.razor`:**
```razor
<FlareThemeProvider>
    <Router AppAssembly="@typeof(App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
        </Found>
    </Router>
</FlareThemeProvider>
```

Automatic dark mode is on by default: `FlareThemeProvider` watches the system
`prefers-color-scheme`. Turn it off with `RespectSystemColorScheme="false"`.

### Loading splash (anti-FOUC)

**Flare draws no loading splash - each app owns its own** (background + animation), so it matches your
brand. The bootstrap script only (1) applies the saved theme/palette/mode classes to `<html>` before
the first paint (so there is no theme flash), and (2) fires a readiness signal when the app is styled:
`FlareThemeProvider` calls it after it has applied the theme classes, awaited the theme stylesheets and
web fonts (`document.fonts.ready`), and painted the first themed frame.

Add your own splash to `index.html`. Give it `id="flare-splash"` (or a `data-flare-splash` attribute)
and Flare fades it out for you on ready; the theme classes on `<html>` let you make it dark-mode aware:

```html
<style>
    html { background: #fffbfe; }
    html.flare-mode-dark { background: #141218; }
    #flare-splash { position: fixed; inset: 0; z-index: 99999; display: flex;
        align-items: center; justify-content: center; background: #fffbfe; }
    html.flare-mode-dark #flare-splash { background: #141218; }
    /* ...your own spinner / logo / animation... */
</style>
...
<body>
    <div id="flare-splash"><!-- your loading animation --></div>
    <div id="app">...</div>
</body>
```

Prefer to hide it yourself? Listen for the event instead:

```js
window.addEventListener('flare:ready', () => { /* hide your splash */ });
```

Customize the boot script through `data-*` attributes:

```html
<script src="_content/Flare.Components/js/flare-bootstrap.js"
        data-default-theme="md3-expressive" data-default-palette="md3-violet" data-default-mode="auto"
        data-ready-timeout="8000"></script>
```

`data-default-theme` and `data-default-palette` are the ones to set. Flare ships no theme of its own
and cannot guess yours, so without them a first-time visitor - nothing saved yet - gets an unthemed
first paint until .NET boots and applies the real theme. Name the theme and palette you register in
`Program.cs` and that first paint is already correct. `data-default-mode` is `auto` (follow the OS)
unless you say `light` or `dark`.

`data-ready-timeout` (ms) is a safety signal in case the provider is absent or boot fails. To signal
readiness yourself, set `ManageSplash="false"` on `FlareThemeProvider` and call
`window.hideFlareSplash()` (or dispatch your own logic on `flare:ready`) when ready.

---

## 5. Global imports

**`_Imports.razor`:**
```razor
@using Flare.Components
@using Flare.Abstractions
@using Flare.Abstractions.Tokens
```

---

## 6. First component

```razor
@page "/hello"
@inject IThemeService ThemeService

<FlareCard>
    <FlareText Typo="TypographyScale.HeadlineMedium">Hello, Flare!</FlareText>
    <FlareText Typo="TypographyScale.BodyMedium">
        Current theme: @ThemeService.CurrentTheme.DisplayName
    </FlareText>
    <FlareButton OnClick="SwitchTheme" Variant="ButtonVariant.Filled">
        Switch theme
    </FlareButton>
</FlareCard>

@code {
    private async Task SwitchTheme()
    {
        var themes = ThemeService.Themes;
        var current = ThemeService.CurrentTheme;
        var next = themes.SkipWhile(t => t.Id != current.Id).Skip(1).FirstOrDefault()
                   ?? themes.FirstOrDefault();
        if (next is not null)
            await ThemeService.SetThemeAsync(next.Id);
    }
}
```

---

## 7. Theme switcher

```razor
@inject IThemeService ThemeService

@foreach (var theme in ThemeService.Themes)
{
    <FlareButton Variant="ButtonVariant.Outlined"
                 OnClick="@(() => ThemeService.SetThemeAsync(theme.Id))">
        @theme.DisplayName
    </FlareButton>
}
```

To switch a **specific** theme or palette without remembering its id string, each package exposes
constants - `<Theme>.ThemeId` and `<Palettes>.<Name>Id`:

```csharp
await ThemeService.SetThemeAsync(FluentUI2Theme.ThemeId);     // "fluent2"
await ThemeService.SetPaletteAsync(Fluent2Palettes.BlueId); // "fluent-blue"
```

If you enabled Dynamic Color (`opts.UseDynamicPalette = true`), switch to it like any palette:

```csharp
await ThemeService.SetPaletteAsync(Palette.DynamicId);      // "dynamic"
```

---

## 8. Form validation

Flare integrates fully with Blazor's standard `EditContext`:

```razor
<EditForm Model="@_model" OnValidSubmit="Submit">
    <DataAnnotationsValidator />

    <FlareTextField @bind-Value="_model.Name" Label="Name" />
    <FlareTextField @bind-Value="_model.Email" Label="Email" />
    <FlareSelect @bind-Value="_model.Role" Label="Role" Items="@_roles" />

    <ValidationSummary />

    <FlareButton Type="ButtonType.Submit" Variant="ButtonVariant.Filled">
        Submit
    </FlareButton>
</EditForm>
```

---

## 9. Dialog and Snackbar (via services)

```razor
@inject IDialogService Dialog
@inject ISnackbarService Snackbar

<!-- Add the providers once in your layout: -->
<FlareDialogProvider />
<FlareSnackbarProvider />

@code {
    private async Task Delete()
    {
        var confirmed = await Dialog.ConfirmAsync(
            "Delete record",
            "This action cannot be undone.",
            "Delete", "Cancel");

        if (confirmed == true)
        {
            // perform the delete...
            Snackbar.Show("Record deleted", SnackbarSeverity.Success);
        }
    }
}
```

Need more than confirm/alert? `ShowAsync<TComponent>` renders **any** component as a modal and
returns a typed result - no inline `@bind-Visible` plumbing:

```razor
@inject IDialogService Dialog

@code {
    private async Task Edit(Person person)
    {
        var parameters = new DialogParameters()
            .Add(nameof(PersonEditDialog.Person), person);

        var result = await Dialog.ShowAsync<PersonEditDialog>(
            "Edit profile", parameters, new DialogOptions { Size = DialogSize.Sm });

        if (!result.Cancelled && result.GetData<Person>() is { } edited)
            Apply(edited);
    }
}
```

The dialog body closes itself through a cascaded `FlareDialogInstance`:

```razor
@code {
    [CascadingParameter] public FlareDialogInstance Dialog { get; set; } = default!;
    [Parameter] public Person Person { get; set; } = default!;

    private Task Save()   => Dialog.CloseAsync(_edited); // confirm with a typed payload
    private Task Cancel() => Dialog.CancelAsync();       // dismiss
}
```

For forms, add `FlareDialogCloseGuard` to confirm discarding edits. See
[Protecting unsaved changes in dialogs](dialog-close-guards.md) for save/reset examples, custom
confirmation, navigation, and migration from the synchronous close API.

---

## 10. A screen-fit page

A page that fills the window instead of scrolling - a grid under a filter bar, two halves side by
side, a chart above a table - is layout, and layout is where a component library usually hands you
back a stylesheet. In Flare it is three parameters and no CSS.

The chain is one of definite heights. `FlareLayout` is `100dvh`, its content area is a `1fr` row of
that grid. What was missing is the frame around the page, which had no height of its own - so every
percentage below it resolved against `auto`. `FillHeight` supplies it, and it is the same word all the
way down: a component saying "spend the height I was given rather than growing to my content".

```razor
<FlareLayoutContent FillHeight="true">
    <FlareTabs FillHeight="true">
        <FlareTab Label="Orders">
            @* No PageSize: every row on one page, no pager, sticky header.
               FillHeight: the box is whatever the tab panel had left. *@
            <FlareDataGrid Items="@_orders" FillHeight="true">
                <Columns>
                    <FlareColumn Title="Order" Field="@(o => o.Number)" />
                    <FlareColumn Title="Customer" Field="@(o => o.Customer)" />
                </Columns>
            </FlareDataGrid>
        </FlareTab>
    </FlareTabs>
</FlareLayoutContent>
```

Three rules of thumb:

- **`FillHeight` needs an ancestor with a height.** `FlareLayoutContent FillHeight` is where a page
  gets one. Anywhere else - a demo, a dialog - give the outermost box one (`Style="height:24rem"`).
- **A box with a height of its own keeps it.** Filling and "be this tall" are contradictory - filling
  works by replacing the element's height with a share of its parent's - so when `Style` declares a
  `height`, that height wins and `FillHeight` is ignored on that box. You do not have to get the
  combination right; the written number is what you get.
- **Every container above the grid needs it.** A grid in a tab set in a card needs `FillHeight` on the
  tab set, on the card *and* on the content region; the grid itself fills by default. One missing link
  resolves to `auto` and the whole chain collapses to content height. The switch is on the container
  family - `FlareCard`, `FlarePaper`, `FlareStack`, `FlareGrid`, `FlareCol`, `FlareTabs`,
  `FlareDataGrid`, `FlareLayoutContent` - and means the same thing on all of them.
- **A grid with no `Height` fills its box.** That is the default and the same number `FillHeight`
  asks for; `Height="400px"` is a number you wrote down instead. When both are set, `FillHeight` wins.
- **`Height` caps the WHOLE component, in every mode.** Toolbar, pager and footer are inside the
  budget; only the rows scroll. An absolute length is a cap - a grid with fewer rows than that is as
  tall as its rows. A percentage is a height rather than a cap, and still needs an ancestor with a
  definite height. `Height="auto"` or `"none"` opts out of filling, removes the cap and lets the page
  scroll instead; leaving `Height` unset fills the parent.

Size, paging and row recycling are three separate questions in `FlareDataGrid`, not one mode switch.
Scrolling is not among them: a grid scrolls when its rows do not fit the height it was given, paged
or not.

| Parameter | What it decides | Default |
| :-- | :-- | :-- |
| `Height` / `FillHeight` | how tall the component is, and so whether it scrolls | fills the parent |
| `PageSize` | `0` puts every row on one page; a positive size adds the pager | `0` |
| `StickyHeader` | whether the header stays put while the rows scroll under it | `true` |
| `Virtual` | only the rows in view live in the DOM - and nothing else changes | auto |

`Virtual` composes with all of the above: a virtualized grid pages, groups, indents its tree, expands
detail rows and reorders exactly like one that is not. Left unset it decides for itself - an in-memory
set of more than 500 rows, in a grid with an explicit `Height` or `FillHeight` to scroll in, is recycled.
A default-fill grid cannot know its parent's height at render time, so give a large one `Virtual="true"`
explicitly. Set it to `false` when
every row must be in the DOM for the browser's own find or for printing.

On the in-memory client-side path the grid measures rendered row heights and follows the scroll
position every frame; `VirtualMode` picks the engine (`Auto` and `ScrollWindow` use that measured
window, `Virtualize` is the fixed-item escape hatch). The same measured window is available on
`FlareList`, `FlareDataTree`, `FlareOptionList` (and the select family) and `FlareKanban` through
their `VirtualMode` parameter, and as a standalone `FlareVirtualizer<TItem>` primitive for custom
scrollable lists. Grouping, banded records, row details, infinite scroll and `ItemsProvider` keep
the fixed-item virtualizer.

---

## Next steps

- [Architecture](architecture.md) - modules, tokens and services in detail
- [Theme creation](theme-creation-guide.md) - design tokens, palettes, custom themes
- [Scheduler](scheduler.md) - event models, windowed loading, editing and optional recurrence
- [Gallery](https://jrfrigat.github.io/Flare/) - live examples across the component library
