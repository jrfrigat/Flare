# Flare.Theme.VisualStudio

Visual Studio (2022/2026-inspired) light and dark theme for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library.

```sh
dotnet add package Flare.Theme.VisualStudio
```

```csharp
// default theme...
builder.Services.AddFlare(opts => opts.DefaultTheme = new VisualStudioTheme());
// ...or register and switch at runtime:
builder.Services.AddFlareTheme(new VisualStudioTheme());
// await ThemeService.SetThemeAsync("visualstudio");
```

## Colors and palettes

The measured VS 2026 dark chrome lives in this theme's palettes
(`VisualStudioPalettes.Blue.DarkTokens`, set on every built-in palette), and the theme's own map names palette roles. A palette that does
not know Visual Studio therefore recolors the shell; `--flare-vs-chrome-accent` is the palette's
primary. The focus ring stays the language's own.

## What this theme styles

The theme styles Flare's base component set - buttons, fields, menus, trees, tabs, dialogs, grids. It
ships no IDE-package CSS or `--flare-ide-*` tokens, though it does customize the `Layout` and `AppBar`
token records to pin their surfaces. An application that wants Visual Studio-like IDE chrome sets
the IDE tokens in its own scope; the shell package supplies base-token defaults.

Buttons, fields, checkboxes and grids are the standard Flare component set wearing this theme's
tokens; VS does not rename them.

## What this theme changes beyond colour

- **Dense by default.** The type ramp and control heights are tuned for an IDE, not for touch.
- **Square corners and 1px strokes.** The shape scale is close to zero throughout.
- **Selection is a flat fill, not a tonal wash** - the same discrete-state model Fluent uses, which is
  why the theme sets its state-layer tokens rather than relying on the Material default.

## VS 2026 chrome roles

The dark shell follows the measured Visual Studio 2026 palette: menu/title bar `#1C1C1C`, command
bar and document tab strip `#262626`, active tab and tool windows `#282828`, editor `#1E1E1E`,
breadcrumb `#2B2B2B`, bottom panel `#1C1C1C`, status bar `#141414`, separators `#0E0E0E`/`#3D3D3D`,
outlines `#454545`, menu `#2C2C2C`, hover `#383838` and the `#9184EE` accent, drawn as 1px focus
lines. The light shell keeps its existing values.

The surfaces are exposed as theme variables, so a host can paint a chrome region without overriding
a generic color role:

| Variable | Region |
| :-- | :-- |
| `--flare-vs-chrome-title-bar` | Menu and title bar |
| `--flare-vs-chrome-command-bar` | Command bar |
| `--flare-vs-chrome-command-well` / `--flare-vs-chrome-command-well-border` | Command-bar control well and its stroke |
| `--flare-vs-chrome-tab-strip` | Document tab strip |
| `--flare-vs-chrome-tab-active` | Active document tab |
| `--flare-vs-chrome-editor` | Editor |
| `--flare-vs-chrome-breadcrumb` | Breadcrumb bar |
| `--flare-vs-chrome-breadcrumb-edge` | Breadcrumb edges and action area |
| `--flare-vs-chrome-tool-window` | Tool window |
| `--flare-vs-chrome-tool-tab` | Tool tab strip and title |
| `--flare-vs-chrome-field` | Tool search field and input well |
| `--flare-vs-chrome-bottom-panel` | Bottom panel tab strip |
| `--flare-vs-chrome-bottom-tab-underline` | Bottom panel tab underline |
| `--flare-vs-chrome-status-bar` | Status bar |
| `--flare-vs-chrome-bar-edge` / `--flare-vs-chrome-divider` | Bar edge and separators |
| `--flare-vs-chrome-outline` | Control outlines |
| `--flare-vs-chrome-menu` / `--flare-vs-chrome-hover` | Menu panel and hover |
| `--flare-vs-chrome-accent` | Focus and selection accent |
| `--flare-vs-chrome-scrollbar-thumb` / `--flare-vs-chrome-scrollbar-track` | Scrollbar |

Optional application-shell packages own their own tokens and base defaults. This theme does not
declare them: an application that wants the measured IDE surfaces sets those tokens in its own scope.

## VS 2026 component metrics

- **Fields.** A `#353535` well with a 1px `#454545` stroke, 4px corners and the measured 8px text
  inset at the Xs step (the larger grid steps scale the inset; Md uses 16px). Hovering firms the whole
  stroke toward the shell's text colour, and a disabled field dims all four sides to the divider. The
  Xs..Xl ramp is 24/24/28/36/44px - the same as the buttons, a Flare decision (2026-11-22) that
  replaces the measured 20/22/23/26/30px ladder; the text follows the same grid, and a label sits
  above the well unless `FloatingLabel` is set.
- **Selection popups are the VS 2026 dropdown.** The Select, MultiSelect and Combobox triggers are the
  theme's fields; the open list is the measured menu - a 6px `#2C2C2C` panel with 22px rows on a 24px
  pitch and 4px hover pills. A selected row takes the accent fill and its on-accent label, and the
  trigger heights stay on the 24/24/28/36/44 grid.
- **Buttons.** 24px square at Xs/Sm - the measured toolbar command button - and 28px at Md, the
  classic command button; a 16px glyph on Xs-Md (18px on Lg, 20px on Xl) and 4px corners throughout.
- **The toggle is a Flare extension.** Visual Studio has no toggle button of its own, so Flare's
  toggle is a command button that changes colour without moving: the accent fill on the tonal,
  outlined and elevated variants, a neutral surface-container on an unselected filled one, and the
  same 24/28px command heights, 16px glyph and 4px corners in both states. A selected step does not
  reshape - a command that changed shape under the click would read as a different control.
- **The toggle group is a Flare extension.** Visual Studio has no segmented control of its own;
  Flare's group keeps the command chrome - 4px corners, a 1px outline frame and dividers, the dense
  button heights - and its checked segment takes the accent pair. A toggled command changes colour,
  not shape, so the segments stay put.
- **FAB.** A Flare extension (Visual Studio has no floating action button): the Fluent extension's
  20/20/24px glyphs and 12px extended gap with the theme's dense 4/4/6px corners, over the inherited
  Fluent 36/52/80px ladder (glyph plus padding), not the Material 3 40/56/96px ladder.
- **The split button is a command-bar pair.** A 1px seam joins the action and a 20px menu button
  with square inner joints and the theme's 4px outer corners; the 12px chevron matches the menu
  button.
- **Surfaces are flat tool-window panels.** A card is the panel surface with the compact 4/4/6px
  corners: Elevated has no frame and no resting shadow, Outlined adds a 1px outline-variant frame,
  and an interactive card still shows Flare's state wash; filled, tonal and outlined hover and
  pressed elevations stay flat, while interactive elevated cards take the hover lift through
  `ElevationHover = var(--flare-elevation-2)`. Dividers draw the theme's neutral line at a 12px
  inset. The splitter and resizable handles keep the Fluent base geometry - an 8dp gutter with a
  2x28dp grip - and answer hover with the IDE's neutral chrome hover rather than an accent wash.
  The application shell stays mostly the host's: this theme ships no IDE CSS and declares no
  `--flare-ide-*` tokens, but it does customize the `Layout` and `AppBar` token records (surface
  backgrounds and the 36px app-bar toggle); an IDE shell package paints its regions with the
  `--flare-vs-chrome-*` variables above.
- **Navigation is the IDE chrome.** Document tabs are the measured VS 2026 strip: a neutral `#262626`
  bar with a 2px gap, the active tab a lighter `#282828` (the white editor surface in light)
  flowing over the strip on rounded top corners, no underline, and - in the dark shell - a 1px
  `#9184EE` outline under the strip. The side navigation is the tool-window list: a 2px accent bar
  on 40px rows and no pill. `FlareAppBar` keeps the Fluent record with its background pinned to the
  surface role, so the theme's own extended map cannot leave a Fluent private variable undeclared;
  the drawer and breadcrumb follow Fluent and belong to the host's tool-window chrome, and the
  bottom bar is a Flare extension. Pagination is a Flare extension on the theme's control grid
  (24/24/28/36/44), the same as buttons and fields.
- **Presentation is the IDE's list view.** The grid and table keep Flare's compact geometry on the
  IDE's neutral chrome; list rows take the accent selection pair, the listbox keeps the measured
  22px rows on a 24px pitch, and the tree keeps its 24px target around a 16px glyph. Timeline,
  stepper and charts inherit the Fluent records - the chart marks are the theme's thin, square set
  on the IDE palette.
- **The carousel is a Flare extension.** Visual Studio has no carousel, so Flare's sits on the
  tool-window panel: the 6px panel corner, the chrome surface, compact 32px arrows framed in the
  chrome outline and painted in the chrome text (hovering on the chrome hover surface), and the
  accent on the selected dot. The dots keep the Fluent state washes and the 4px selected corner;
  the overlaid placement is Flare's.
- **The kanban board is a Flare extension.** Visual Studio has no kanban, so Flare's board takes
  the IDE's neutral roles: columns on surface-container-low (#F5F5F7) with the 4px corner and the
  outline-variant frame, headers on surface-container (#EEEEF2), cards on surface (#FFFFFF) at
  4px, the count chip on outline-variant and tags on the neutral container pair (#E9E9EC/#1E1E1E).
  Cards lift to the shared level-2 hover shadow over the flat IDE chrome; in the dark shell the
  board sits on the #262626/#2C2C2C container ladder, one step off the #282828 tool-window chrome.
- **The Gantt chart is a Flare extension.** Visual Studio has no Gantt view, so Flare's chart
  takes the IDE's neutral roles: the axis and side panel on surface (#FFFFFF), headers and cells on
  surface-container-low (#F5F5F7), grid and row lines on outline-variant (#E4E4E8), work bars on
  primary/on-primary (#005FB8) at the 4px corner, summary bars in on-surface-variant (#6B6B6B) on
  the 2px corner, the critical path in error (#C42B1C), suggestions and drop feedback in primary,
  and the selection ring in tertiary (#68217A) - the Visual Studio purple. The chart is a flat IDE
  surface; it draws no shadows.
- **The scheduler is a Flare extension.** Visual Studio has no calendar, so Flare's scheduler takes
  the IDE's neutral roles: the board on surface (#FFFFFF) at the 4px corner, headers and cells on
  surface-container-low (#F5F5F7), the all-day band and weekend shading on surface-container
  (#EEEEF2), events on primary-container (#CFE4FB) at 4px with on-primary-container (#003A70) text
  and a secondary-container (#E9E9EC) hover, today on secondary-container, the now line in error
  (#C42B1C), and the grid on outline-variant (#E4E4E8) and outline (#CCCEDB). In the dark shell the
  board sits on the #1E1E1E editor surface with the #262626/#2C2C2C container ladder. The calendar
  is a flat IDE surface; it draws no shadows.
- **The video player and the signature pad are Flare extensions.** Visual Studio has no media
  components, so Flare's player takes the IDE's neutral roles: the frame on inverse-surface
  (#2D2D30 in the light shell) at the 4px corner with inverse-on-surface text and icons, the
  progress bar and its accent in primary (#005FB8 in light, #9184EE in dark), the playback-rate
  select on surface-container (#EEEEF2) with an outline-variant frame, and body-small time and
  rate labels. The signature pad is a surface canvas in an outline frame at the 4px corner with an
  on-surface stroke. Player and pad are flat IDE surfaces; they draw no shadows. The control icons
  and the volume slider are package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** Visual Studio has no linear barcode, so Flare draws it
  scan-safe: the bars and their caption in black on a white ground whatever the theme, because a
  recolored symbol may stop scanning. The invalid fallback is the IDE's neutral surface -
  surface-container (#EEEEF2) at the 4px corner with on-surface-variant (#6B6B6B) body-small
  text - and the caption is label-medium with the wider barcode tracking. The bar/ground pair is a
  package token an app can override, but the default is deliberately literal.
- **The QR code is a Flare extension.** Visual Studio has no QR generator, so Flare's symbol takes
  the IDE's on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark
  modules on a white ground in the light shell, and the inverted pair in the dark one - an app
  that needs strict dark-on-light passes the pair explicitly. The fallback notice keeps the same
  pair at the body-small size, and the icon plate is surface at its own radius; both sizes are
  package tokens. The symbol is a flat IDE surface; it draws no shadows.
- **The rich text editor is a Flare extension.** Visual Studio has no WYSIWYG editor, so Flare's
  editor takes the IDE roles: the frame on surface with an outline-variant 1px border at the 4px
  corner and an accent frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12% and
  turn accent-16% with an accent icon when active, the content in body-large on-surface with an
  on-surface-variant placeholder, and the link input in body-small on surface inside an outline
  frame that turns accent on focus. The chrome stays flat - it draws no shadows - and the tool
  boxes and heading labels are package tokens.
- **The transfer is a Flare extension.** Visual Studio has no dual list box, so Flare's transfer
  takes the IDE roles: both panels on surface with an outline-variant 1px border at the 4px
  corner, the headers on surface-container-low under an outline-variant divider, rows in the
  compact body-medium on-surface that hover at 8% and turn accent-16% with accent text when
  selected, and the keyboard cursor and focus rings in accent. The chrome stays flat - it draws
  no shadows - the moving buttons are the theme's small buttons, and the list heights and focus
  offsets are package tokens.
- **The IDE chrome is a Flare extension.** Visual Studio has no Flare IDE package by itself, so
  the ribbon, tool panels, docking workspace, breadcrumb bar, formula bar, property grid, status
  bar and backstage take the IDE roles: surfaces on surface and surface-variant, text on
  on-surface and on-surface-variant, selection and active items on primary/on-primary, borders on
  outline-variant, the 2px extra-small corner, and the compact body-small/body-medium/label-small
  type. The theme names no `--flare-ide-*` variable - the chrome's geometry is a per-instance
  layer with its own live defaults.
- **Feedback sits on the tool-window chrome.** A dialog is the measured panel: the 6px corner, the
  tool-window surface (#282828 in the dark shell, the surface plane in the light one) and the
  inherited Fluent `shadow64` (`0 0 8px var(--flare-shadow-penumbra), 0 32px 64px
  var(--flare-shadow-umbra)`), not `elevation-3`; a snackbar is the same panel at the 4px corner.
  The alert is the InfoBar-style bar - a 1px frame, 10/14 padding, the 4px corner and the IDE
  palette's status containers - and progress follows the theme's thin bars and 3/3/4/4/5px rings
  (Xs..Xl) on the Fluent spinner ramp. A
  skeleton is the surface-variant placeholder, and the empty state is a Flare extension.
- **Focus.** A single 1px `#9184EE` accent line on fields, buttons, checkboxes and radios; no outer
  glow.
- **Scrollbars.** A 2px square `#9D9D9D` thumb on the panel surface, inside a 12px grab area. The
  thumb widens to 8px while hovered, and the bar keeps its width so the content does not move.
  Chromium and WebView2 draw this from the WebKit scrollbar path, which the theme keeps enabled;
  Firefox keeps its native scrollbar.
- **Panels.** 6px corners on dropdowns and popovers; a tool search field takes the same 6px through
  `--flare-vs-chrome-search-radius`.

## VS 2026 type and icon scale

- **Text.** Menu and tree labels stay 13px (BodyLarge); body text uses the theme's 12px BodyMedium.
- **Icons and rows.** Tree rows are 24px high; tree and button icons are 16px, while the expander
  keeps a 24px target around its glyph.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
