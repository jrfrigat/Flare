# Flare for AI Agents

> [Русская версия ->](../ru/ai-agents.md) - [Getting Started](getting-started.md) - [API Reference](../api/README.md)

A compact, high-signal reference for LLM coding agents that generate Blazor code with **Flare**.
Read this once and you can produce correct Flare markup without guessing. For exact parameter names
and types of any component, consult the generated [API Reference](../api/README.md): one markdown page
per component in [docs/api/components](../api/components) and per enum in [docs/api/enums](../api/enums).

---

## 1. What Flare is

- A **.NET 8 / 9 / 10 / 11 Blazor** UI library (net11-first). Works in **both** Blazor WebAssembly and Blazor Server.
- **230+ components** across the library (180+ in the core `Flare.Components` package; mostly prefixed `Flare*`, plus a few DataGrid and Query helpers such as `DataGridColumnPicker` and `QueryConditionEditor`).
- **Token-based theming - you own the design system.** Components ship with zero baked-in styling; every
  color, shape, size and motion comes from a theme via one semantic token API. Seven preset design systems
  (Material Design 3 Expressive, MD3, MD2, Fluent UI 2, Aero, Liquid Glass, Visual Studio 2026) ship as
  independent, optional packages - use one instantly or build a fully custom theme from scratch. You never
  write theme CSS.
- Component **variants/sizes/shapes are enums**, not strings (e.g. `Variant="ButtonVariant.Filled"`).

---

## 2. Hard rules (read first)

1. **Most components start with `Flare`** (`FlareButton`, `FlareDataGrid`); a few DataGrid and Query
   helpers are unprefixed (`DataGridColumnPicker`, `QueryConditionEditor`). Icon-only buttons use
   `FlareIconButton`; `FlareButton` takes icon content through `LeadingIcon`/`TrailingIcon` fragments.
   When unsure a component exists, check the catalog in section 9.
2. **Two-way binding uses `@bind-Value`** (Blazor standard). Read-only value uses `Value="..."`.
3. **Variants are enums.** Use `ButtonVariant.Filled`, `TypographyScale.HeadlineMedium`,
   `SnackbarSeverity.Success`, etc. Never pass a bare string where an enum is expected.
4. **Do not write custom CSS for layout/spacing/color.** Use Flare components, layout components
   (`FlareStack`, `FlareGrid`, `FlareSpacer`), and the token system. Inline `Style`/`Class` is allowed
   for one-off tweaks but prefer tokens.
5. **Wrap the app in `<FlareThemeProvider>`** and register at least one theme in DI, or nothing renders
   correctly.
6. **Overlay services need their provider** placed once in the layout: `<FlareDialogProvider />`,
   `<FlareSnackbarProvider />`, `<FlareMessageBoxProvider />`.
7. **Forms use Blazor's `EditForm`/`EditContext`** - Flare fields integrate with `DataAnnotationsValidator`
   out of the box.

---

## 3. Install

```sh
# Core (pulls in Flare.Components (+ the Abstractions/Theming/Infrastructure rings), 180+ components):
dotnet add package Flare.Blazor

# A theme - use a preset package below, or build your own (docs/en/theme-creation-guide.md):
dotnet add package Flare.Theme.MaterialDesign3Expressive
# others: Flare.Theme.FluentUI2, Flare.Theme.Aero, Flare.Theme.LiquidGlass, Flare.Theme.VisualStudio
```

Opt-in heavier components live in their own packages - add only what you use:

| Package | Component |
| :-- | :-- |
| `Flare.Components.Barcode` | `FlareBarcode` |
| `Flare.Components.Canvas` | `FlareCanvasDataGrid` |
| `Flare.Components.Carousel` | `FlareCarousel` |
| `Flare.Components.Gantt` | `FlareGantt` |
| `Flare.Components.IDE` | IDE shell (`FlareDockWorkspace`, ribbon, tool panels, ...) |
| `Flare.Components.Kanban` | `FlareKanban` |
| `Flare.Components.LikeC4` | `FlareLikeC4` |
| `Flare.Components.Media` | `FlareVideoPlayer` |
| `Flare.Components.QrCode` | `FlareQrCode` |
| `Flare.Components.Query` | `FlareQueryBuilder` |
| `Flare.Components.RichTextEditor` | `FlareRichTextEditor` |
| `Flare.Components.Scheduler` | `FlareScheduler` |
| `Flare.Components.Scheduler.Ical` | local RFC 5545 recurrence adapter for `FlareScheduler` |
| `Flare.Components.Transfer` | `FlareTransfer` |

---

## 4. Project setup (do all four)

**a) DI - `Program.cs`:**
```csharp
using Flare.Extensions;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.MaterialDesign3.Tokens;   // Md3Palettes
using Flare.Theme.FluentUI2;

builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3ExpressiveTheme();        // active design system
    opts.DefaultPalette = Md3Palettes.Violet;    // seed palette
    opts.DefaultMode    = ThemeMode.Auto;        // Light | Dark | Auto
});

// Register any additional themes you want available at runtime:
builder.Services.AddFlareTheme(new FluentUI2Theme());
```
`AddFlare` also registers `IDialogService`, `ISnackbarService` and `IMessageBoxService` - no extra
registration needed. Other entry points: `AddFlareTheme`, `AddFlarePalette`, `AddFlareIde`,
`AddFlareVersionCheck`.

**b) Styles - `index.html` (WASM) or `App.razor`/`_Host.cshtml` (Server), in `<head>`:**
```html
<script src="_content/Flare.Components/js/flare-bootstrap.js"
        data-default-theme="md3-expressive" data-default-palette="md3-violet"></script>
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
```
Theme CSS (fonts, base tokens) is wired up automatically by `FlareThemeProvider`; do not add it by hand
unless the app sets `Stylesheets="ThemeStylesheets.Manual"` - see [Getting started](getting-started.md).
Icons are inline SVG (no icon font to add).

**c) Imports - `_Imports.razor`:**
```razor
@using Flare.Components
@using Flare.Abstractions
@using Flare.Abstractions.Tokens
```

**d) Theme provider - wrap the router in `App.razor`:**
```razor
<FlareThemeProvider>
    <Router AppAssembly="@typeof(App).Assembly">
        <Found Context="routeData">
            <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
        </Found>
    </Router>
</FlareThemeProvider>
```
Automatic dark mode follows the OS by default; disable with `RespectSystemColorScheme="false"`.

---

## 5. Core patterns

**Text & typography:**
```razor
<FlareText Typo="TypographyScale.HeadlineMedium">Title</FlareText>
<FlareText Typo="TypographyScale.BodyMedium">Body copy.</FlareText>
```

**Buttons:**
```razor
<FlareButton Variant="ButtonVariant.Filled" OnClick="Save">Save</FlareButton>
<FlareButton Variant="ButtonVariant.Outlined">
    <LeadingIcon><FlareIconView Value="@FlareIcons.Delete" /></LeadingIcon>
    Delete
</FlareButton>
<FlareIconButton Icon="@FlareIcons.Search" AriaLabel="Search" />
<FlareButton Type="ButtonType.Submit" Variant="ButtonVariant.Filled">Submit</FlareButton>
```

**Icons** are the polymorphic `FlareIcon` record type. There is no string-to-icon conversion: pass a typed
member - e.g. `Icon="@FlareIcons.Search"` on `FlareIconButton`, or a provider catalog entry
`Icon="@MaterialDesign3Icons.Regular.Delete"` - or render standalone with `<FlareIconView Value="@FlareIcons.Home" />`.
`FlareButton` takes icon content through `LeadingIcon`/`TrailingIcon` RenderFragments (see the button
example above). The built-in set is inline SVG; no icon font. See `docs/en/icons.md`.

**Two-way binding:**
```razor
<FlareTextField @bind-Value="_name" Label="Name" />
<FlareSelect @bind-Value="_role" Label="Role" Items="_roles" />
<FlareCheckbox @bind-Value="_agree">I agree</FlareCheckbox>
```

---

## 6. Services

```razor
@inject IDialogService Dialog
@inject ISnackbarService Snackbar
@inject IThemeService ThemeService

@code {
    private async Task Delete()
    {
        var ok = await Dialog.ConfirmAsync("Delete record", "This cannot be undone.", "Delete", "Cancel");
        if (ok == true)
            Snackbar.Show("Record deleted", SnackbarSeverity.Success);
    }

    // Theme switching:
    private Task UseNext() =>
        ThemeService.SetThemeAsync(ThemeService.Themes.First().Id);
}
```
`IThemeService` exposes `CurrentTheme`, `Themes`, and `SetThemeAsync(id)`. Remember the providers
(`<FlareDialogProvider/>`, `<FlareSnackbarProvider/>`, `<FlareMessageBoxProvider/>`) must exist once in
the layout.

---

## 7. Forms & validation

```razor
<EditForm Model="_model" OnValidSubmit="Submit">
    <DataAnnotationsValidator />

    <FlareTextField @bind-Value="_model.Name" Label="Name" />
    <FlareTextField @bind-Value="_model.Email" Label="Email" />
    <FlareSelect @bind-Value="_model.Role" Label="Role" Items="_roles" />

    <FlareButton Type="ButtonType.Submit" Variant="ButtonVariant.Filled">Submit</FlareButton>
</EditForm>
```
Validation messages render on the Flare field automatically via the shared `EditContext`.

---

## 8. Data grid (most-asked component)

```razor
<FlareDataGrid Items="_people" PageSize="10">
    <FlareColumn Field="@(p => p.Name)" Title="Name" Sortable="true" Filterable="true" />
    <FlareColumn Field="@(p => p.Age)" Title="Age" Align="ColumnAlign.End" Sortable="true" />
    <FlareColumn Field="@(p => p.Email)" Title="Email" Filterable="true" />
</FlareDataGrid>
```
The grid supports sorting, single/multi-column sort, filtering, paging, grouping, inline/batch editing,
selection, column reorder/resize/visibility, virtualization, and column bands. Check the generated
specs for the full parameter sets: [FlareDataGrid](../api/components/flare-components-flaredatagrid.md) /
[FlareColumn](../api/components/flare-components-flarecolumn.md).

---

## 9. Component catalog

All real component names (consult the [API Reference](../api/README.md) for each one's parameters):

**Inputs & forms:** `FlareTextField`, `FlareTextArea`, `FlareNumericField`, `FlarePasswordField`,
`FlareMaskedField`, `FlareOtpField`, `FlareTagField`, `FlareSelect`, `FlareMultiSelect`,
`FlareCombobox`, `FlareCheckbox`, `FlareSwitch`, `FlareRadio`, `FlareRadioGroup`,
`FlareSlider`, `FlareRating`, `FlareDatePicker`, `FlareDateRangePicker`, `FlareTimePicker`,
`FlareDateTimePicker`, `FlareTimeSpanPicker`, `FlareCalendar`, `FlareClockDial`, `FlareColorPicker`,
`FlareZone`, `FlareFileUploadZone`,
`FlareFileUploadButton`, `FlareSignaturePad`, `FlareField`, `FlareFormField`, `FlareForm`, `FlareFormBuilder`,
`FlareValidationSummary`.

**Buttons & actions:** `FlareButton`, `FlareButtonGroup`, `FlareSplitButton`, `FlareToggleButton`,
`FlareToggleGroup`, `FlareIconButton`, `FlareFloatingActionButton`, `FlareFloatingActionMenu`,
`FlareFloatingActionMenuItem`,
`FlareShortcuts`, `FlareShortcutEntry`, `FlareClipboard`.

**Data display:** `FlareDataGrid` (+ `FlareColumn`, `FlareColumnBand`, `FlareColumnRow`,
`FlareDataGridPager`, `FlareDataGridQuickFilter`, `FlareDataGridFilterPresets`), `FlareTable`,
`FlareList`, `FlareListItem`, `FlareVirtualList`, `FlareTreeView`, `FlareDataTree`, `FlareTreeItem`,
`FlareTimeline`, `FlareTimelineItem`, `FlareChart`, `FlarePagination`, `FlareCard` (+ `FlareCardHeader`,
`FlareCardContent`, `FlareCardActions`, `FlareCardFooter`, `FlareCardMedia`), `FlarePaper`, `FlareBadge`,
`FlareChip`, `FlareChipGroup`, `FlareAvatar`, `FlareAvatarGroup`, `FlareSkeleton`, `FlareEmptyState`,
`FlareHighlighter`, `FlareImage`, `FlareIconView`, `FlarePropertyGrid`, `FlarePropertyGridItem`,
`FlareDescriptionList`, `FlareDescriptionItem`, `FlareGauge`, `FlareMeter`, `FlareMeterSegment`, `FlareStat`, `FlarePageHeader`.

**Navigation:** `FlareAppBar`, `FlareNavMenu`, `FlareNavLink`, `FlareNavGroup`, `FlareTabs`, `FlareTab`,
`FlareStepper`, `FlareStep`, `FlareBreadcrumb`, `FlareMenu`, `FlareMenuItem`, `FlareMenuGroup`,
`FlareSubMenu`, `FlareMenuBar`, `FlareToolbar`, `FlareLink`, `FlareOnThisPage`, `FlareTableOfContents`,
`FlareTocLink`, `FlareBackstage`, `FlareBackstageItem`, `FlareBottomNav`, `FlareBottomNavItem`,
`FlareNavigationGuard`.

**Overlays & feedback:** `FlareDialog`, `FlareDialogProvider`, `FlareConfirmDialogProvider`,
`FlareSnackbarProvider`, `FlareMessageBoxProvider`, `FlareTooltip`, `FlarePopover`, `FlareOverlay`,
`FlareDrawer`, `FlareProgressLinear`, `FlareProgressCircular`, `FlareAlert`, `FlareBusy`.

**Layout & structure:** `FlareLayout` (+ `FlareLayoutAppBar`, `FlareLayoutContent`, `FlareLayoutDrawer`),
`FlareContainer`, `FlareGrid`, `FlareCol`, `FlareStack`, `FlareSpacer`, `FlareDivider`, `FlareSplitter`,
`FlareSplitPane`, `FlareResizable`, `FlareAccordion`, `FlareAccordionPanel`, `FlareScrollTop`, `FlareInfiniteScroll`,
`FlareLazy`, `FlareMediaQuery`, `FlareHidden`, `FlareCollapse`, `FlarePullToRefresh`.

**Content:** `FlareText`, `FlareCode`, `FlareMarkdown`, `FlareCodeBlock`.

**Theming:** `FlareThemeProvider`, `FlareThemeScope`, `FlareColorModeToggle`, `FlareColorCustomizer`.

**Office/IDE shell (`Flare.Components.IDE`):** `FlareDockWorkspace`, `FlareBackstage`, `FlareBackstageItem`,
`FlareCaptionButton`, `FlareEditorBreadcrumbBar`, `FlareEditorBreadcrumbSegment`, `FlareMenuBar`,
`FlareToolbar`, `FlareQuickAccessToolbar`, `FlareStatusBar`, `FlareToolPanel`,
`FlarePropertyGrid`, `FlarePropertyGridItem`, `FlareDiagnosticList`, `FlareShortcutEditor`, `FlareFormulaBar`,
`FlareRibbon` (+ `FlareRibbonTab`, `FlareRibbonGroup`, `FlareRibbonButton`, `FlareRibbonDropdown`,
`FlareRibbonSeparator`).

**Drag and drop:** `FlareDragContext`, `FlareDraggable`, `FlareDropZone`. Tree items join an enclosing
context through `FlareTreeView.ExternalDrag` / `ExternalDragGroup` (pointer and, with the context's
`KeyboardReorder`, Alt+ArrowUp/Down keyboard drag), and pointer drops carry `ClientX` / `ClientY`.

**Separate packages:** `FlareKanban`, `FlareVideoPlayer`, `FlareRichTextEditor`, `FlareCarousel`,
`FlareLikeC4`, `FlareTransfer`, `FlareQrCode`, `FlareBarcode`, `FlareQueryBuilder`, `FlareQueryEditor`.

---

## 10. If you are editing Flare itself

When contributing to Flare's own source (not just consuming it), follow the project conventions:

- **ASCII-only** in code, XML-doc comments, and identifiers (no arrows, em-dashes, ellipses, or emoji).
  Localized resource (`.resx`) values are the only exception.
- **XML documentation is mandatory** on every public type, `[Parameter]`, method, and enum (it feeds
  this generated API site).
- **CSS lives in the global bundle** (`wwwroot/css/*.css`), not scoped; style via semantic tokens
  (`Css.Tokens.*`, `CssVarMap`, theme records). `FlareButton` is the canonical reference component.
- **Never hardcode user-visible strings** in the Gallery - add EN+RU resource entries.

See [Component Conventions](component-conventions.md) and [Architecture](architecture.md) for detail.

---

## 11. Where to look next

- **[API Reference](../api/README.md)** - every public type, parameter, and enum as markdown under `docs/api`, generated from XML docs by `tools/Flare.ApiDocGen`; browsable in the gallery at https://jrfrigat.github.io/Flare/api.
- **[Getting Started](getting-started.md)** - the same setup with more prose.
- **[Architecture](architecture.md)** - modules, tokens, services, theming engine.
- **Gallery** - interactive live examples across the component library (in `samples/Flare.Gallery`).
