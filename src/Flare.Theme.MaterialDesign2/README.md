# Flare.Theme.MaterialDesign2

Material Design 2 light and dark theme for the [Flare](https://github.com/jrfrigat/Flare) Blazor
component library, including the built-in MD2 palettes.

```sh
dotnet add package Flare.Theme.MaterialDesign2
```

```csharp
// as the default theme...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign2Theme();
    opts.DefaultPalette = Md2Palettes.Purple;
});
// ...or register alongside others, then switch at runtime:
builder.Services.AddFlareTheme(new MaterialDesign2Theme());
// await ThemeService.SetThemeAsync("md2");
```

## Material 2 -> Flare

M2 has a smaller vocabulary than M3, so several rows map one M2 component onto a Flare component that
also serves an M3 concept. Where M2 and M3 disagree about a name, the M2 name is the one listed.

| Material 2 | Flare | How you select it |
| :-- | :-- | :-- |
| Buttons (contained, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Filled\|Outlined\|Text"` - "contained" is `Filled` |
| Toggle buttons | `FlareToggleButton`, `FlareButtonGroup` | `Variant="ButtonVariant.Outlined"` is the M2 toggle; the other variants are Flare extensions |
| Floating action button (regular, mini, extended) | `FlareFloatingActionButton` | `Size`; set `Label` for the extended one |
| Icon buttons | `FlareIconButton` | |
| Cards | `FlareCard` | M2 draws one card; `Variant` still offers M3's three |
| Chips (input, choice, filter, action) | `FlareChip` | `@bind-Selected`, `Closable` |
| Checkboxes / Radio buttons / Switches | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Sliders (continuous, discrete, range) | `FlareSlider` | `Step` for discrete, `Range="true"` for two handles |
| Text fields (filled, outlined) | `FlareField` and the typed fields | `Variant` |
| Menus | `FlareMenu` + `FlareMenuItem` | |
| Lists | `FlareList` + `FlareListItem` | |
| Dialogs | `FlareDialog` | |
| Snackbars | `ISnackbarService` | injected; no markup |
| Tooltips | `FlareTooltip` | |
| Badges | `FlareBadge` | |
| Progress indicators (linear, circular) | `FlareProgressLinear`, `FlareProgressCircular` | |
| Bottom navigation | `FlareBottomNav` | |
| Navigation drawer (standard, modal, bottom) | `FlareLayoutDrawer` | `Variant` |
| App bars: top | `FlareLayoutAppBar` | |
| Tabs (fixed, scrollable) | `FlareTabs` | scrolling is automatic when the bar overflows |
| Banners | `FlareAlert` | `Variant="AlertVariant.Filled\|Outlined\|Text"` |
| Data tables | `FlareTable`, `FlareDataGrid` | the grid adds sorting, paging, grouping and editing |
| Backdrop | `FlareOverlay` | |
| Image lists | `FlareGrid` of `FlareImage` | |
| Pickers (date, time) | `FlareDatePicker`, `FlareTimePicker` | |
| Dividers | `FlareDivider` | |

## What this theme changes beyond colour

- **Flatter and squarer.** M2's shape scale tops out well below M3's, and the pill-shaped button is
  not the default - buttons are 4dp rounded rectangles.
- **Elevation carries the hierarchy** rather than tonal surface colour: M2 leans on shadows where M3
  leans on surface tints.
- **Uppercase button labels**, which M3 abandoned.
- **The icon toggle is the 24dp accent glyph.** M2 draws one icon toggle: a 24dp glyph that turns the
  accent (primary) when on, with no container. Flare's icon button defaults to the Text variant, so
  selection lands there; the filled/tonal/outlined icon variants are Flare extensions. Icon-only
  buttons use their own ladder - 32/40/48/56/64dp, so the M2 48dp control lands exactly on Md - while
  labelled buttons and fields share the 28/32/36/44/52px grid fixed by the 2026-11-22 decision.
- **The toggle is the checkable outlined button.** M2 draws it as an outlined button: a transparent
  container with a 1dp outline-variant frame and an on-surface-variant label at rest. Selection paints
  an 8% primary wash on the container and turns the label and the frame primary, as MDC's checked
  colour selectors do. That is the `Outlined` variant; the `Tonal` variant (Flare's default) and the
  other variants are Flare extensions. The 48dp redline belongs to the icon toggle
  (12 + 24 + 12), so a labelled toggle keeps the button's own height.
- **The toggle group is the MaterialButtonToggleGroup.** Its segments share a 1px on-surface-12%
  frame and dividers with 4px outer corners and square inner seams; the checked segment is the same
  8% primary wash with a primary label and a primary share of the frame. The 48dp redline is the
  icon toggle's, so a labelled segment keeps the button height too (Md = 36px).
- **Fields use the Material 2 wash and line.** A filled field is the spec's 4% on-surface wash over the
  surface with a 42% underline, which turns 87% on hover and a 2dp primary line on focus. An outlined
  field is a 38% on-surface frame with the same hover and focus, and a 6% frame when disabled. A
  disabled filled field drops to the 2% wash and the 37% indicator. The heights follow the same
  28/32/36/44/52 grid as the buttons rather than the spec's single 56dp field; the default text at Md
  is the spec's 16sp, and a label sits above the well unless `FloatingLabel="true"` is set.
- **Selection popups are the Material 2 menu.** The Select, MultiSelect and Combobox triggers are the
  theme's fields, and their open list is the M2 menu - a 4dp panel with elevation and 48dp rows. The
  selected row paints the MDC selected pair: a 12% on-surface wash with the primary label. Trigger
  heights stay on the shared Xs..Xl grid.
- **Layout surfaces are the M2 ones.** A raised card rests at 1dp and lifts to 4dp on hover - the
  8dp step is the picked-up card, which Flare does not model - and keeps the 4dp corner and 16dp
  padding; an outlined card sits flat on a 1px 12% on-surface stroke. `FlareLayout` is a Flare shell
  with no M2 counterpart: its 64px bar carries the M2 top app bar's 4dp shadow, its 256px drawer
  matches the M2 navigation drawer width, its toggle is the 48dp M2 icon button, and a floating
  drawer dims the page with the theme's 32% scrim. The 48px dense bar is the M2 dense app bar; a
  56dp mobile bar and the 56px rail are Flare extensions. Dividers draw the M2 1dp 12% line; their
  16px inset is a Flare extension because the M2 divider page states no measurement. Splitter and
  resizable handles are Flare extensions - M2 has no pane handle - drawn as an 8dp gutter with a
  2x28dp grip.
- **Navigation is the M2 set.** The top app bar is the 64px desktop bar (M2's 56px mobile bar is not
  modeled) and takes M2's 4dp elevation from the host through `Elevation`; the dense 48px bar is a
  Flare extension. The drawer is 256px with 40px rows, the bottom navigation is M2's 56px bar whose
  active destination turns primary with no pill, and the rail and breadcrumbs are Flare extensions.
  Tabs keep the M2 redline - 48px tall, a 90px minimum and 24px side padding with a 2px indicator.
  Pagination page buttons take the same Xs..Xl ladder as buttons and fields (28/32/36/44/52px).
- **Presentation is the M2 list and table set.** Lists are M2's rows - 48px single-line, 64px
  two-line, 40/60 dense - with a 24px graphic, square containers and the 12% on-surface selected
  wash under a primary label; a two-line row with a graphic does not get a separate 72dp step.
  The data grid, table, tree, timeline and stepper are Flare extensions on the M2 colour roles and
  typography; the grid uses tokenized row/header heights of 52/56px (36px dense) with 18px sort
  glyphs, a 4px resize rail and a 3px filter rail. Charts are Flare-native with the baseline mark set.
- **Feedback is the M2 set.** A dialog is the surface panel with the 4dp corner and the 24dp
  elevation shadow, at the spec's 280px minimum and 560px maximum width and the headline6 title;
  the full-screen preset stays Flare's nearly-full dialog rather than M2's edge-to-edge one. A
  snackbar is the on-surface/surface 80% grey bar at the 4dp corner and the 6dp shadow, 344px to
  672px wide, with the surface-tinted label and the default inverse-primary action; severity
  snackbars, like the alert, take the status container pairs - M2 draws banners rather than alerts,
  so the alert is a Flare extension. Progress runs the M2 4dp linear and 40dp circular ramp, a skeleton is the
  surface-variant placeholder, and the empty state is a Flare extension.
- **The carousel is a Flare extension.** M2 has no carousel, so Flare builds one on the M2 roles:
  the viewport sits on `surface` with the theme's 4px corner, the selected dot takes the primary
  accent, and the arrows keep the flat M2 chrome with no backdrop blur.
- **The kanban board is a Flare extension.** M2 has no kanban, so Flare's board takes the M2 roles:
  columns on surface-container-low (#FAFAFA) with the 4px corner, headers on surface-container
  (#F5F5F5), cards on surface (#FFFFFF) with the 1px outline-variant frame (#E0E0E0), the count
  chip on outline-variant and tags on the secondaryVariant pair (#018786 with white text). Cards
  lift to the theme's level-2 shadow under the pointer.
- **The Gantt chart is a Flare extension.** M2 has no Gantt view, so Flare's chart takes the M2
  roles: the axis and side panel on surface (#FFFFFF), headers and cells on surface-container-low
  (#FAFAFA), grid and row lines on outline-variant (#E0E0E0), work bars on primary/on-primary
  (#6200EE) at the 4px corner, summary bars in on-surface-variant (#616161) on surface, the
  critical path and milestones in error (#B00020), suggestions and drop feedback in primary, and
  the selection ring in tertiary (#018786) - the M2 secondaryVariant tone rather than the accent.
  An app that wants the selection in the accent maps `GanttTokens`.
- **The scheduler is a Flare extension.** M2 has no scheduler, so Flare's calendar takes the M2
  roles: the board on surface (#FFFFFF) with the 4px corner, headers on surface-container-low
  (#FAFAFA), the all-day band and weekend shading on surface-container (#F5F5F5), events on
  primary-container (#3700B3) with on-primary-container text and a secondary-container (#018786)
  hover, today on secondary-container, the now line in error (#B00020), and the grid on
  outline-variant (#E0E0E0) and outline. The secondaryVariant hover tones the event teal under the
  pointer; an app that wants a neutral hover maps the scheduler tokens.
- **The video player and the signature pad are Flare extensions.** M2 has no media components, so
  Flare's player takes the M2 roles: the frame on inverse-surface (#323232 in the light theme) at
  the 4px corner with inverse-on-surface text and icons, the progress bar and its accent in
  primary (#6200EE), the playback-rate select on surface-container (#F5F5F5) with an
  outline-variant frame, and body-small time and rate labels. The signature pad is a surface
  canvas in an outline frame at the 4px corner with an on-surface stroke. The control icons and
  the volume slider are package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** M2 has no linear barcode, so Flare draws it scan-safe: the
  bars and their caption in black on a white ground whatever the theme, because a recolored symbol
  may stop scanning. The invalid fallback is the flat M2 surface - surface-container (#F5F5F5) at
  the 4px corner with on-surface-variant (#616161) body-small text - and the caption is
  label-medium with the wider barcode tracking. The bar/ground pair is a package token an app can
  override, but the default is deliberately literal.
- **The QR code is a Flare extension.** M2 has no QR generator, so Flare's symbol takes the M2
  on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark modules on
  a white ground in the light theme, and the inverted pair in the dark one - an app that needs
  strict dark-on-light passes the pair explicitly. The fallback notice keeps the same pair at the
  body-small size, and the icon plate is surface at its own radius; both sizes are package tokens.
- **The rich text editor is a Flare extension.** M2 has no WYSIWYG editor, so Flare's editor takes
  the M2 roles: the frame on surface with an outline-variant 1px border at the 4px corner and a
  primary frame with the focus ring while focused, the toolbar on surface-container-low with
  outline-variant separators and on-surface tools that hover at 12% and turn primary-16% with a
  primary icon when active, the content in body-large on-surface with an on-surface-variant
  placeholder, and the link input in body-small on surface inside an outline frame that turns
  primary on focus. The tool boxes and the heading labels are package tokens on the shape and
  typography scales.
- **The transfer is a Flare extension.** M2 has no dual list box, so Flare's transfer takes the M2
  roles: both panels on surface with an outline-variant 1px border at the 4px corner, the headers
  on surface-container-low under an outline-variant divider, rows in body-medium on-surface that
  hover at 8% and turn primary-16% with primary text when selected, and the keyboard cursor and
  focus rings in primary. The moving buttons are the theme's small buttons, and the list heights
  and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** M2 has no IDE, so the ribbon, tool panels, docking
  workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take the M2
  roles: surfaces on surface and surface-variant, text on on-surface and on-surface-variant,
  selection and active items on primary/on-primary, borders on outline-variant, the 4px
  extra-small corner, and body-small/body-medium/label-small type. The theme names no
  `--flare-ide-*` variable - the chrome's geometry is a per-instance layer with its own live
  defaults.
- **The split button is a Flare extension.** M2 has none, so Flare joins two Material buttons with
  a 2dp seam: the theme's 4px corner on the outer ends and on the seam, a square trigger sized by
  the caret, and the button's own inline padding.
- **The FAB is the M2 one**: a 24dp glyph on a 40dp mini or 56dp regular circular container, the
  extended FAB at 48dp with 20dp side padding and a 12dp icon-label gap, all in the theme's accent
  colour with the spec's 6/8/12dp elevation states. The 80dp `Size="FabSize.Lg"` step is a Flare
  extension; M2 specifies no large FAB.
- **The spec's 36dp button is the default; the XS-XL ladder is a Flare extension.** Every step keeps
  the 64dp minimum width and the 4dp corner the M2 redline names.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
