# Flare.Theme.MaterialDesign3Expressive

Material Design 3 (Expressive) light and dark theme for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library, including the built-in MD3
palettes.

```sh
dotnet add package Flare.Theme.MaterialDesign3Expressive
```

```csharp
// as the default theme...
builder.Services.AddFlare(opts =>
{
    opts.DefaultTheme   = new MaterialDesign3ExpressiveTheme();
    opts.DefaultPalette = Md3Palettes.Violet;
});
// ...or register alongside others, then switch at runtime:
builder.Services.AddFlareTheme(new MaterialDesign3ExpressiveTheme());
// await ThemeService.SetThemeAsync("md3-expressive");
```

## Material 3 Expressive -> Flare

Expressive is not a separate component set: it is M3 with a wider size axis, a shape that reacts to
interaction, and springier motion. So the mapping below is M3's, and the Expressive column says what
this theme does that the baseline one does not.

| Material 3 | Flare | How you select it |
| :-- | :-- | :-- |
| Common buttons (elevated, filled, tonal, outlined, text) | `FlareButton` | `Variant="ButtonVariant.Elevated\|Filled\|Tonal\|Outlined\|Text"` |
| Button sizes (XS-XL) | `FlareButton` | `Size` - the full 5-rung ramp is Expressive's; baseline M3 ships one button |
| Toggle button | `FlareToggleButton` | `@bind-Toggled`; selection swaps the shape round<->square |
| Button groups (standard, connected) | `FlareButtonGroup` | `Connected`, `Vertical` |
| Segmented buttons | `FlareButtonGroup` of `FlareToggleButton` | `Connected="true"` |
| FAB, small/large FAB | `FlareFloatingActionButton` | `Size="FabSize.Sm\|Md\|Lg"` |
| Extended FAB | `FlareFloatingActionButton` | a labelled FAB IS the extended one: set `Label` |
| FAB menu | `FlareFloatingActionMenu` + `FlareFloatingActionMenuItem` | |
| Icon buttons | `FlareIconButton` | `Variant` mirrors the button variants |
| Split button | `FlareSplitButton` | |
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
| Progress indicators (linear, circular) | `FlareProgressLinear`, `FlareProgressCircular` | add `Class="@Flare.Css.Classes.Md3e.Progress.Wavy"` for the Expressive wave |
| Navigation bar | `FlareBottomNav` | |
| Navigation rail | `FlareNavMenu` | `Mode="NavMenuMode.Rail"` |
| Navigation drawer (standard, modal) | `FlareLayoutDrawer` | `Variant="DrawerVariant.Persistent\|Temporary\|Responsive"` |
| Top app bar | `FlareLayoutAppBar` | |
| Tabs (primary, secondary) | `FlareTabs` | `Variant="TabsVariant.Primary\|Underline"` |
| Search | `FlareCombobox` | |
| Date pickers | `FlareDatePicker`, `FlareDateRangePicker` | |
| Time pickers | `FlareTimePicker` | |
| Carousel | `FlareCarousel` | `Flare.Components.Carousel` package |
| Divider | `FlareDivider` | |
| Bottom sheet / side sheet | `FlareDialog` | `Size="DialogSize.FullWidth"` plus placement |
| Toolbar | `FlareToolbar` | |

Material components Flare has no equivalent for: none of the above is missing, but Flare adds many
that M3 does not specify (data grid, tree, kanban, ribbon, query builder). Those take their colour and
shape from the same tokens and simply have no Material counterpart to compare against.

## What this theme changes beyond colour

- **The size ramp is the spec's**, 32/40/56/96/136dp for buttons, not a gentler five steps.
- **The FAB ramp is the spec's small/baseline/large** (40/56/96dp, glyphs 24/24/36dp), and the
  extended FAB ramps with it: small draws a 16dp/500 label with an 8dp gap and 16dp side insets;
  baseline keeps label-large 14dp/500 with a 12dp gap, 16dp leading and 20dp trailing; large draws
  28dp side insets, a 16dp gap and a 24dp/400 headline-small label. Expressive's new 80dp medium FAB
  is the one size `FabSize` does not expose - the three steps predate it, and Material Web's own FAB
  also offers only small/medium/large.
- **FAB menus use primary-container action pills.** Each action is a 56dp pill with a 24dp icon, a
  16dp/500 label, 24dp leading and trailing space and a 4dp gap between actions; the open trigger
  becomes a 56dp primary close button with a 20dp glyph.
- **Fields follow the same ramp.** The Xs..Xl field heights are the Expressive button heights
  (32/40/56/96/136), not the single 56dp field of the Material spec; this is a deliberate Flare
  deviation (2026-11-22) so a button and a field at the same `Size` never jump. The Md step is the
  spec's 56dp field, so it keeps the spec's BodyLarge input text and 16dp inline inset. A field's
  label sits above the well by default; `FloatingLabel="true"` reproduces Material's in-field label,
  which floats to the top on focus. On the explicit outlined variant, hover and disabled recolour the
  whole frame, as the spec states.
- **Shape reacts to interaction**: a pressed button squares off, and a selected toggle swaps to the
  opposite shape, both on a spring rather than a linear ease.
- **A toggle button uses Material's toggle table.** Selected is not the button's own paint: filled
  and elevated go primary, tonal goes secondary, outlined inverts, and the standard style turns its
  glyph primary; unselected filled sits on surface-container and unselected tonal keeps the tonal
  container.
- **The toggle group keeps the baseline segmented control.** Expressive replaced segmented buttons
  with connected button groups, and Flare serves that geometry with `FlareButtonGroup` of
  `FlareToggleButton` (`Connected="true"`). `FlareToggleGroup` stays the segmented control Flare has
  always shipped - a full-radius capsule with a 1px outline frame and dividers, its selection painted
  `secondary-container` - without the connected group's 2dp segment gap, its 8dp rest inner corners
  and its pill-shaped checked segment. Its heights follow the same Xs..Xl button ramp (Md = 56px),
  not a separate segmented-button size.
- **The explicit `Shape="Square"` is a rounded square** (12/12/16/28/28dp by size), the spec's square
  container shape; sharp squares belong to the other themes. Icon-only buttons also expose the spec's
  narrow and wide content boxes through `FlareIconButton.Width`.
- **The button group trades width on press** - the pressed segment grows and its neighbours give up
  exactly as much, so the group's own width never changes.
- **Selection popups are the menu surface.** The Select, MultiSelect and Combobox triggers are the
  theme's text fields, and their open list is the Expressive menu - a 16dp panel with 44px,
  4px-cornered rows and the menu's label role - so a dropdown reads like the menu it belongs to.
  The selected row paints the theme's selected list pair (secondary-container/on-secondary-container),
  and the trigger heights stay on the same Xs..Xl grid as the buttons and fields.
- **Layout surfaces follow the M3 roles.** Cards keep the M3 container roles, 12dp corners and the
  rest/hover elevations, and an interactive card also draws Material's pressed layer and drops back
  to its resting elevation while pressed. `FlareLayout` is a Flare shell with no M3 counterpart: its
  bar is the 64dp surface bar, its drawer is the surface-container-low plane with no divider, and a
  floating drawer dims the page with the theme's 32% scrim. The shell's 260px drawer, 56px rail and
  48px dense bar are deliberately narrower than the M3 360dp drawer and 80dp rail; each is settable
  per instance. Dividers inset 16dp, as the M3 inset divider does. Cards have no dragged or disabled
  state of their own and no icon slot: dragging belongs to draggable content, disabled styling to the
  controls inside the card, and icons to the header action or avatar. The splitter and resizable
  handles are Flare extensions built on the M3 drag-handle geometry (24dp gutter, 4x48dp grip,
  12x52dp while pressed).
- **Navigation follows the M3 surfaces.** The top app bar rests at elevation 0 - M3 raises it to 3
  as content scrolls under it, which the host applies through `Elevation` - and its dense 48px bar
  is a Flare extension; the medium 112px and large 152px bars are not modeled. The navigation bar is
  Expressive's 64px bar with a 56px indicator, the drawer is 360px with 56px items, and the rail is
  Flare's collapsed drawer rather than M3's 80dp rail. Tabs are 48px with a 3px primary and a 2px
  secondary indicator; a tab with an icon and a label keeps Flare's inline layout at 48px instead
  of M3's stacked 64px. Pagination page buttons take the same Xs..Xl ladder as buttons and fields
  (32/40/56/96/136px), and breadcrumbs are a Flare extension.
- **Presentation follows the list and table roles, with Flare's own data surfaces.** Lists are the
  M3 rows - 56px single-line, 72px two-line, 48px dense - with the 24px leading icon; an
  Expressive row rests at a 4px corner and rounds to 12px under the pointer and 16px when focused,
  pressed or selected. The data grid, table, tree, timeline and stepper are Flare extensions: they take
  the M3 colour roles, the theme's corners and typographic ramp, and state their own geometry
  (18px sort glyphs, a 4px resize rail, a 3px filter rail; a 32px stepper circle over a 2px
  connector; a 20px timeline dot on a 32px column; 24/20px tree controls). Charts are Flare-native
  and carry the Expressive treatment: a 3-unit line, 3.5-unit points, 6-unit bar caps, 4-unit cells
  and the 0.75rem legend dot.
- **The carousel is the M3 item at full-page size.** Flare's carousel shows one slide per page, so
  the item's `surface` container and 28dp corner land on the outer viewport; the slide transition
  rides the Expressive motion tokens, and the arrows, dots and auto-play are Flare extensions - the
  Material carousel navigates by swipe and has no dot row. The focus ring is the theme's primary 3px
  one (the carousel item spec names a secondary indicator), and item state layers, outlines and
  pressed elevation belong to interactive items the one-slide Flare carousel does not model.
- **The kanban board is a Flare extension.** Material has no kanban, so Flare's board takes the
  theme's role map: columns rest on surface-container-low with the 12px corner, headers on
  surface-container, cards on surface with the 8px corner and the outline-variant frame, the count
  chip on outline-variant and tags on the secondary-container pair. Cards lift to elevation 2 under
  the pointer; the board keeps its shapes through states, unlike the Expressive controls that morph.
- **The Gantt chart is a Flare extension.** Material has no Gantt view, so Flare's chart takes the
  theme's roles: the axis and side panel on surface, headers and cells on surface-container-low,
  grid and row lines on outline-variant, work bars on primary/on-primary at the 8px corner, summary
  bars in on-surface-variant on the 4px corner, the critical path and milestone markers in
  error/on-error, suggestions and drop feedback in primary, and the selection ring in tertiary
  (#7D5260). Every Gantt override falls back to these roles at its point of use; a theme needs no
  Gantt values.
- **The scheduler is a Flare extension.** Material has no scheduler, so Flare's calendar projects
  the theme's roles: the board on surface with the 12px corner, headers and resource columns on
  surface-container-low, the all-day band and weekend/outside-hours shading on surface-container,
  events on primary-container at the 8px corner with on-primary-container text and a
  secondary-container hover, today on secondary-container, the now line in error, and the grid on
  outline-variant and outline. The month, agenda, time-grid and resource-timeline views share the
  same map.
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
  editor takes the theme's roles: the frame on surface with an outline-variant 1px border at the
  12px corner and a primary frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12%
  and turn primary-16% with a primary icon when active, the content in body-large on-surface with
  an on-surface-variant placeholder, and the link input in body-small on surface inside an outline
  frame that turns primary on focus. The tool boxes and the heading labels are package tokens on
  the shape and typography scales.
- **The transfer is a Flare extension.** Material has no dual list box, so Flare's transfer takes
  the theme's roles: both panels on surface with an outline-variant 1px border at the 12px corner,
  the headers on surface-container-low under an outline-variant divider, rows in body-medium
  on-surface that hover at 8% and turn primary-16% with primary text when selected, and the
  keyboard cursor and focus rings in primary. The moving buttons are the theme's outlined small
  buttons, and the list heights and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** Material has no IDE, so the ribbon, tool panels,
  docking workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take
  the theme's roles: surfaces on surface and surface-variant, text on on-surface and
  on-surface-variant, selection and active items on primary/on-primary, borders on
  outline-variant, the 4px extra-small corner, and body-small/body-medium/label-small type.
  The theme names no `--flare-ide-*` variable - the chrome's geometry is a per-instance layer
  with its own live defaults.
- **The split button's seam corners follow the spec ramp.** The two halves sit 2dp apart; the seam
  corners rest at 4/4/4/8/12dp and widen to 8/12/12/20/20dp on hover and press while the outer end
  stays round, and an open trigger becomes a full circle. The main button's seam padding is trimmed
  at the two smallest steps (12/10 and 16/12).
- **Feedback is the M3 overlay family, with Flare's status surfaces.** A dialog is the M3
  surface-container-high panel at the 28dp corner and the level-3 shadow, with a headline-small
  title, body-medium text and an outline divider; the full-screen preset stays Flare's nearly-full
  dialog rather than M3's edge-to-edge full-screen container. A snackbar is the inverse-surface bar
  at the 4dp corner with the inverse-primary action and body-medium/label-large type, and the
  severity snackbars, like the alert, take the status container pairs - the alert has no M3
  component and is a Flare extension. Progress runs the M3 4dp linear and 40dp circular ramp, and
  the Expressive wave is the theme's own indicator over it; a skeleton is the surface-variant
  placeholder with a 12% wave, and the empty state is a Flare extension. The motion primitives
  (`MotionTokens.EasingSpring*`) belong to the same Expressive layer.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
