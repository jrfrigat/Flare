# Flare.Theme.MaterialDesign3

Material Design 3 (baseline) light and dark theme for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library, including the built-in MD3
palettes.

```sh
dotnet add package Flare.Theme.MaterialDesign3
```

```csharp
// as the default theme...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3Theme();
    opts.DefaultPalette = Md3Palettes.Violet;
});
// ...or register alongside others, then switch at runtime:
builder.Services.AddFlareTheme(new MaterialDesign3Theme());
// await ThemeService.SetThemeAsync("md3");
```

## Material 3 -> Flare

| Material 3 | Flare | How you select it |
| :-- | :-- | :-- |
| Common buttons (elevated, filled, tonal, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Elevated\|Filled\|Tonal\|Outlined\|Text"` |
| Toggle button | `FlareToggleButton` | `@bind-Toggled` |
| Button groups | `FlareButtonGroup` | standard by default; `Connected="true"` for the connected model |
| FAB, small/large FAB | `FlareFloatingActionButton` | `Size="FabSize.Sm\|Md\|Lg"` |
| Extended FAB | `FlareFloatingActionButton` | a labelled FAB IS the extended one: set `Label` |
| Icon buttons | `FlareIconButton` | `Variant` mirrors the button variants |
| Cards (elevated, filled, outlined) | `FlareCard` | `Variant="CardVariant.Elevated\|Filled\|Outlined"` |
| Chips (assist, filter, input, suggestion) | `FlareChip` | `Variant`, plus `@bind-Selected` for filter and `Closable` for input |
| Checkbox / Radio button / Switch | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Sliders | `FlareSlider` | `Range="true"` for two handles |
| Text fields (filled, outlined) | `FlareField` and the typed fields | `Variant` |
| Menus | `FlareMenu` + `FlareMenuItem` | |
| Lists | `FlareList` + `FlareListItem` | |
| Dialogs (basic, full-screen) | `FlareDialog` | `Size="DialogSize.FullScreen"` |
| Snackbar | `ISnackbarService` | injected; no markup |
| Tooltips (plain, rich) | `FlareTooltip` | |
| Badges | `FlareBadge` | `Standalone` for the bare pill |
| Progress indicators (linear, circular) | `FlareProgressLinear`, `FlareProgressCircular` | |
| Navigation bar | `FlareBottomNav` | |
| Navigation rail | `FlareNavMenu` | `Mode="NavMenuMode.Rail"` |
| Navigation drawer (standard, modal) | `FlareLayoutDrawer` | `Variant="DrawerVariant.Persistent\|Temporary\|Responsive"` |
| Top app bar | `FlareLayoutAppBar` | |
| Tabs (primary, secondary) | `FlareTabs` | `Variant="TabsVariant.Primary\|Underline"` |
| Search | `FlareCombobox` | |
| Date / time pickers | `FlareDatePicker`, `FlareDateRangePicker`, `FlareTimePicker` | |
| Divider | `FlareDivider` | |
| Carousel | `FlareCarousel` | `Flare.Components.Carousel` package |

## Baseline, not Expressive

This package is M3 as specified before the Expressive update, and the difference is deliberate:

- **One button size.** Material's own M3-vs-Expressive table lists a single 40dp button; the XS/M/L/XL
  ramp arrives with Expressive. Flare's `Size` still works here - the steps are simply gentler.
- **The FAB is the baseline set.** Small, baseline and large are 40/56/96dp with 24/24/36dp glyphs and
  12/16/28dp corners; the extended FAB is the 56dp one with 16dp leading, 20dp trailing and a 12dp icon-label gap.
  Expressive's 80dp medium FAB and its larger extended sizes belong to the Expressive theme.
- **Fields share the button grid.** By Flare decision (2026-11-22) every full-scale control uses one
  Xs..Xl height ladder: fields are 32/36/40/48/56, exactly the button heights, so a button and a field
  at the same `Size` match. Material's field spec is one 56dp field, so this is a deliberate Flare
  deviation rather than a spec value; the text scale is part of the same extension, with BodyLarge at
  the default Md step and the larger steps scaling up. The outlined variant keeps the spec's state
  table: hover and error-hover recolour the whole frame, and a disabled frame draws on-surface at 12%
  rather than the filled field's 38% indicator. A label sits above the well by default;
  `FloatingLabel="true"` reproduces Material's in-field label.
- **Selection popups are the baseline menu.** The Select, MultiSelect and Combobox triggers are the
  theme's text fields, and their open list is the baseline M3 menu: a 4dp surface-container panel with
  48dp square rows, LabelLarge labels and elevation 2. The selected row takes the theme's selected
  list pair (secondary-container/on-secondary-container), and the trigger heights stay on the shared
  Xs..Xl grid.
- **Layout surfaces use the M3 roles.** Cards keep the M3 container roles, the 12dp corner and the
  rest/hover/pressed elevations, and an interactive card draws the 8% hover wash and the 10% pressed
  wash. `FlareLayout` is a Flare shell with no M3 counterpart: its 64dp bar is on surface, its drawer
  on surface-container-low without a divider, and a floating drawer dims the page with the theme's 32%
  scrim. The shell's 260px drawer, 56px rail and 48px dense bar are narrower than the M3 360dp drawer
  and 80dp rail and are settable per instance. Dividers inset 16dp, as the M3 inset divider does.
  Cards have no dragged or disabled state of their own and no icon slot: dragging belongs to
  draggable content, disabled styling to the controls inside the card, and icons to the header action
  or avatar. The splitter and resizable handles are Flare extensions built on the M3 drag-handle
  geometry (24dp gutter, 4x48dp grip, 12x52dp while pressed).
- **Navigation is the baseline M3 set.** The top app bar is the 64px small bar resting at elevation 0
  (the host raises it to 3 as content scrolls under it); the dense 48px bar is a Flare extension and
  the medium 112px and large 152px bars are not modeled. The drawer is 360px with 56px items, the
  navigation bar is 80px with the 64x32 indicator, and the rail is Flare's collapsed drawer rather
  than M3's 80dp rail. Tabs are 48px with a 3px primary and a 2px secondary indicator, and an
  inactive tab's label rises to on-surface under the pointer. Pagination page buttons take the same
  Xs..Xl ladder as buttons and fields (32/36/40/48/56px), and breadcrumbs are a Flare extension.
- **Presentation follows the M3 list and table roles.** Lists are the baseline M3 rows - 56px
  single-line, 72px two-line, 48px dense, square containers and the 24px leading icon. The data
  grid, table, tree, timeline and stepper are Flare extensions built on the M3 colour roles with
  their own geometry (18px sort glyphs, a 4px resize rail, a 3px filter rail; a 32px stepper circle
  over a 2px connector; a 20px timeline dot on a 32px column; 24/20px tree controls). Charts are
  Flare-native and take the baseline mark set - a 2-unit line, 2.5-unit points, 2-unit bar caps and
  cells and the 0.625rem legend dot; the Expressive chart treatment lives in the Expressive theme.
- **The carousel is the M3 item at full-page size.** Flare's carousel shows one slide per page, so
  the M3 carousel item's `surface` container and 28dp corner land on the outer viewport; the focus
  ring is the theme's primary 3px one (the carousel item spec names a secondary indicator) and the
  arrows, dots and auto-play are Flare extensions - the Material carousel navigates by swipe and has
  no dot row. Item state layers, outlines and pressed elevation belong to interactive carousel
  items, which the one-slide Flare carousel does not model.
- **The kanban board is a Flare extension.** Material has no kanban, so Flare's board takes the M3
  role map: columns on surface-container-low with the 12px corner, headers on surface-container,
  cards on surface with the 8px corner and the outline-variant frame, the count chip on
  outline-variant, tags on the secondary-container pair. Cards lift to elevation 2 under the
  pointer; the board's shapes stay put.
- **The Gantt chart is a Flare extension.** Material has no Gantt view, so Flare's chart takes the
  M3 role map: the axis and side panel on surface, headers and cells on surface-container-low,
  grid and row lines on outline-variant, work bars on primary/on-primary at the 8px corner, summary
  bars in on-surface-variant on the 4px corner, the critical path and milestones in error/on-error,
  suggestions and drop feedback in primary, and the selection ring in tertiary. Every Gantt
  override falls back to these roles at its point of use; a theme needs no Gantt values.
- **The scheduler is a Flare extension.** Material has no scheduler, so Flare's calendar projects
  the M3 roles: the board on surface with the 12px corner, headers and resource columns on
  surface-container-low, the all-day band and weekend/outside-hours shading on surface-container,
  events on primary-container at the 8px corner with on-primary-container text and a
  secondary-container hover, today on secondary-container, the now line in error, and the grid on
  outline-variant and outline.
- **The video player and the signature pad are Flare extensions.** Material has no media
  components, so Flare's player wears the inverse pair: the frame on inverse-surface (#322F35 in
  the light theme) at the 12px corner with inverse-on-surface text and icons, the progress bar and
  its accent in primary, the playback-rate select on surface-container with an outline-variant
  frame, and body-small time and rate labels. The signature pad is a surface canvas in an outline
  frame at the 8px corner with an on-surface stroke. The control icons and the volume slider are
  package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** Material has no linear barcode, so Flare draws it
  scan-safe: the bars and their caption in black on a white ground whatever the theme, because a
  recolored symbol may stop scanning. The invalid fallback is the Material quiet surface -
  surface-container at the 8px corner with on-surface-variant body-small text - and the caption is
  label-medium with the wider barcode tracking. The bar/ground pair is a package token an app can
  override, but the default is deliberately literal.
- **The QR code is a Flare extension.** Material has no QR generator, so Flare's symbol takes the
  theme's on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark
  modules on a light ground in the light theme, and the inverted pair in the dark one - an app
  that needs strict dark-on-light passes the pair explicitly. The fallback notice keeps the same
  pair at the body-small size, and the icon plate is surface at its own radius; both sizes are
  package tokens.
- **The rich text editor is a Flare extension.** Material has no WYSIWYG editor, so Flare's
  editor takes the M3 roles: the frame on surface with an outline-variant 1px border at the 12px
  corner and a primary frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12%
  and turn primary-16% with a primary icon when active, the content in body-large on-surface with
  an on-surface-variant placeholder, and the link input in body-small on surface inside an outline
  frame that turns primary on focus. The tool boxes and the heading labels are package tokens on
  the shape and typography scales.
- **The transfer is a Flare extension.** Material has no dual list box, so Flare's transfer takes
  the M3 roles: both panels on surface with an outline-variant 1px border at the 12px corner, the
  headers on surface-container-low under an outline-variant divider, rows in body-medium
  on-surface that hover at 8% and turn primary-16% with primary text when selected, and the
  keyboard cursor and focus rings in primary. The moving buttons are the theme's outlined small
  buttons, and the list heights and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** Material has no IDE, so the ribbon, tool panels,
  docking workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take
  the M3 roles: surfaces on surface and surface-variant, text on on-surface and on-surface-variant,
  selection and active items on primary/on-primary, borders on outline-variant, the 4px
  extra-small corner, and body-small/body-medium/label-small type. The theme names no
  `--flare-ide-*` variable - the chrome's geometry is a per-instance layer with its own live
  defaults.
- **No shape morph.** A pressed button does not square off and a selected toggle does not swap shape.
- **The icon button is the 40dp spec button.** Its default (Md) step is the Material container: a
  40dp circle with a 24dp glyph. The other steps come from the same Xs..Xl grid every control uses,
  the narrow/wide content boxes are an Expressive feature, and selected icon toggles follow the
  Material paint table (a standard toggle turns its glyph primary and keeps no container).
- **The split button is a Flare extension.** Baseline M3 has no split button, so Flare builds one
  from two Material buttons: a 2dp seam, the theme's own heights and pill radii, a square trigger
  sized by the caret, and inner corners ramping 4/4/4/8/12dp. The hover/press seam morph is an
  Expressive behaviour and lives in that theme.
- **The toggle button is a Flare extension.** Baseline M3 has no standalone toggle; the nearest
  spec is the segmented button. Flare's toggle keeps the button's shape when selected (no
  round/square swap) and paints the Material toggle table: tonal selected on secondary,
  unselected on the tonal container, filled selected on primary, unselected on surface-container.
- **The toggle group is the segmented button table.** A segmented control is a full capsule with a
  1px outline frame and dividers, `LabelLarge` content, and its Md segment is 40dp - the spec's
  segmented button height. The selected segment is `secondary-container` with
  `on-secondary-container` content; an unselected segment keeps a transparent container and the
  neutral `on-surface` label, so the segment variant's tonal content colour never leaks onto a
  surface it is not sitting on.
- **Feedback is the M3 overlay family.** A dialog is the surface-container-high panel at the 28dp
  corner and the level-3 shadow, with a headline-small title, body-medium text and an outline
  divider; the full-screen preset stays Flare's nearly-full dialog rather than M3's edge-to-edge
  container. A snackbar is the inverse-surface bar at the 4dp corner with the inverse-primary
  action and body-medium/label-large type, and severity snackbars, like the alert, take the status
  container pairs - the alert has no M3 component and is a Flare extension. Progress runs the M3
  4dp linear and 40dp circular ramp at the baseline timings; a skeleton is the surface-variant
  placeholder with a 12% wave, and the empty state is a Flare extension.
- **No wavy progress** and no spring motion.

If you want those, use `Flare.Theme.MaterialDesign3Expressive`; the palettes and the colour roles are
shared, so switching between them changes geometry and motion, not colour.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
