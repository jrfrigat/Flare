# Flare.Theme.Aero

Aero (glassy, translucent) light and dark theme for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library.

```sh
dotnet add package Flare.Theme.Aero
```

```csharp
// default theme...
builder.Services.AddFlare(opts => opts.DefaultTheme = new AeroTheme());
// ...or register and switch at runtime:
builder.Services.AddFlareTheme(new AeroTheme());
// await ThemeService.SetThemeAsync("aero");
```

## Colors and palettes

The exact Aero glow values live in this theme's palettes (`AeroPalettes.Blue.Tokens`/`DarkTokens`, set on every built-in Aero palette). The
theme's own glow default is a mix of the palette's primary, so a palette that does not know Aero still
recolors the glow; the glass highlight is the material and stays exact.

## Windows Aero -> Flare

Aero is a Windows visual style rather than a published component library, so this table maps the
Win32 common controls it dressed onto the Flare components that stand in for them. If you are porting
a desktop-looking app - a 1C or Office 2010 style line-of-business UI - this is the column to read.

| Aero / Win32 | Flare | Notes |
| :-- | :-- | :-- |
| Command button | `FlareButton` | `Variant="ButtonVariant.Tonal"` is the classic grey command button |
| Default (accent) button | `FlareButton` | `Variant="ButtonVariant.Filled"` |
| Link label | `FlareLink` | |
| Edit box / masked edit | `FlareField`, `FlareMaskedField` | |
| Spin control (up-down) | `FlareNumericField` | |
| Combo box (dropdown / dropdown list) | `FlareCombobox`, `FlareSelect` | editable vs. list-only |
| Check box / Option button (radio) | `FlareCheckbox`, `FlareRadioGroup` | |
| Trackbar | `FlareSlider` | |
| Progress bar | `FlareProgressLinear` | |
| Group box | `FlareCard` | `Variant="CardVariant.Outlined"` |
| Tab control | `FlareTabs` | |
| List view (details) | `FlareTable`, `FlareDataGrid` | |
| Tree view | `FlareTreeView` | |
| Toolbar / Rebar | `FlareToolbar` | |
| Status bar | `FlareStatusBar` | |
| Menu bar / context menu | `FlareMenuBar`, `FlareMenu` | |
| Balloon tip | `FlareTooltip` | |
| Task dialog | `FlareDialog`, `IMessageBoxService` | |
| Date/time picker, month calendar | `FlareDatePicker`, `FlareCalendar` | |
| Splitter | `FlareSplitter` | |

## What this theme changes beyond colour

- **Glossy vertical gradients** on every raised surface, with an inset top highlight and a 1px border.
- **The gradient swap IS the hover** - the theme sets its state-layer tokens to `transparent` rather
  than letting a translucent wash sit on top of the gloss.
- **A light-blue glow on hover** and a sunken inset on press, both from the era's chrome.
- **Fields are sunken white wells.** A 1px border and a faint inset shadow sit on the theme's surface,
  the corners are the compact Aero radius, and the frame answers hover with the era's light-blue glow
  (the whole frame, not one edge) and focus with a 1px primary border plus a 2px glow. A disabled well
  dims all four sides. The height ramp is the Flare button grid (22/24/28/36/44) - Aero has no measured
  field redline - and the text follows the same grid; a label sits above the well unless
  `FloatingLabel="true"` is set.
- **Selection popups are the Aero menu.** The Select, MultiSelect and Combobox triggers are the
  theme's sunken fields, and the open list is the theme's menu surface - a 2dp panel with 48dp rows.
  A selected row says "on" in the accent, and the trigger heights stay on the compact 22/24/28/36/44
  grid.
- **The FAB is a glossy orb.** Aero has no floating action button of its own, so Flare's FAB is an
  extension: the theme's raised gloss with a 1px inset highlight, its constant 3/3/4px corners and
  the Material 3 size ladder (40/56/96dp, extended at 56dp).
- **The icon button is a toolbar button.** It keeps the compact Win7/Office scale - 22/24/28/36/44px
  containers with 14/16/16/18/20px glyphs and the theme's size-dependent corners (2/3/3/3/4px) - and the default Text variant
  is the flat toolbar look; the gloss belongs to the raised surfaces.
- **The toggle is a Flare extension.** Aero has no toggle control of its own, so Flare's toggle
  wears the button family's chrome: the tonal, outlined and elevated variants turn the accent fill
  with its on-accent content when selected, a filled toggle rests on the neutral surface-container,
  and the corners do not travel - the gloss, not the shape, is how this language answers a state.
  `Tonal` (Flare's default) is the classic grey command button.
- **The toggle group is a Flare extension.** Aero has no segmented control; Flare's group takes the
  theme's command-button shape - 3px corners with a 1px outline frame and dividers - rather than the
  Material capsule, and its checked segment is the accent pair the rest of the theme uses. The gloss
  belongs to raised surfaces, so the segments stay flat inside the frame.
- **The split button is the classic two-part command.** A 1px seam joins the primary action and a
  20px menu button with square inner joints and the theme's 3px outer corners; the 12px chevron
  matches the menu button.
- **Panels are glass, and the gloss stays.** An outlined card is a flat panel: the theme's surface, a
  1px frame and an inset top highlight instead of a drop shadow - the Aero "glass" hint. Elevated and
  filled cards take the same flat surface and gloss without the 1px frame. The highlight is also the
  card's hover and pressed elevation token, so a clickable card keeps it under the pointer and while
  pressed instead of going flat. Cards take the compact Aero corners (3/3/4px). `FlareLayout`
  and the splitter handles are Flare extensions: the shell bar sits on the surface plane, the drawer
  on surface-container-low, a floating drawer dims the page with the theme's 32% scrim, and the
  splitter draws an 8dp gutter with a 2x28dp grip. Dividers use the theme's 1px outline-variant line
  with a 16px inset.
- **Navigation is the command-bar chrome.** The app bar is the theme's glossy surface at a compact
  40px (32px dense) height - a Flare choice, because the era only says "compact" - and the shell's
  bar region takes the same height. Tabs are the era's tab control: top-rounded, bordered and glossy,
  the selected tab merging into the content plane, with normal-case labels and 16px glyphs; hover is
  a blue gradient rather than a wash. The side navigation marks the selected item with the theme's
  3px accent bar on 40px rows. The bottom bar is a flat 56px panel (a Flare extension, like the
  sidebar): the selected item takes the accent colour and no Material pill. Breadcrumb and
  pagination are Flare extensions; page buttons take the compact control ramp
  (22/24/28/36/44), and the breadcrumb keeps the default 0.8 hover and 0.5 separator fades.
- **Presentation is the era's list view.** Table and grid headers are the glossy command chrome
  bands, rows answer the pointer with the blue gradient wash and selection with the accent pair
  (primary/on-primary), and the tree keeps the compact 24/20px controls. The list restates the M3
  row geometry in the theme's chrome with that accent selection; the timeline, stepper and chart
  are Flare extensions on the theme's palette.
- **The carousel is a Flare extension.** Aero has no carousel, so Flare's takes the theme's flat
  glass panel: the surface plane with the compact 4px corner, and the arrow controls keep the 4px
  backdrop blur behind their 1px frame so they read as glass over the slide. The selected dot
  takes the theme's accent.
- **The kanban board is a Flare extension.** Aero has no kanban, so Flare's board takes the
  theme's glass roles: columns on surface-container-low (#F4F7FB) with the compact 3px corner and
  the 1px outline-variant frame, headers on surface-container (#E9EFF5), cards on surface
  (#FFFFFF) at 3px, the count chip on outline-variant and tags on the theme's neutral container
  pair (#EAEAEA/#1C1C1C). Cards lift to the shared level-2 hover shadow; Aero's own card gloss
  stays with the card component.
- **The Gantt chart is a Flare extension.** Aero has no Gantt view, so Flare's chart takes the
  theme's glass roles: the axis and side panel on surface (#FFFFFF), headers and cells on
  surface-container-low (#F4F7FB), grid and row lines on outline-variant (#BCC7D2), work bars on
  primary/on-primary (#2A72C9) at the 3px corner, summary bars in on-surface-variant (#44505C),
  the critical path in error (#C42B1C), suggestions and drop feedback in primary, and the
  selection ring in tertiary (#7A5BA6). The chart stays flat - the era's gloss belongs to raised
  surfaces, not a plot.
- **The scheduler is a Flare extension.** Aero has no scheduler, so Flare's calendar takes the
  theme's glass roles: the board on surface (#FFFFFF) with the compact 3px corner, headers on
  surface-container-low (#F4F7FB), the all-day band and weekend shading on surface-container
  (#E9EFF5), events on primary-container (#CFE3F7) at 3px with on-primary-container (#0A3D70)
  text and a secondary-container (#EAEAEA) hover, today on secondary-container, the now line in
  error (#C42B1C), and the grid on outline-variant (#BCC7D2) and outline. The calendar stays flat -
  the gloss belongs to raised surfaces.
- **The video player and the signature pad are Flare extensions.** Aero has no media components,
  so Flare's player takes the theme's glass roles: the frame on inverse-surface (#2A2F35 in the
  light theme) at the compact 3px corner with inverse-on-surface text and icons, the progress bar
  and its accent in primary (#2A72C9), the playback-rate select on surface-container (#E9EFF5)
  with an outline-variant frame, and body-small time and rate labels. The signature pad is a
  surface canvas in an outline frame at the 3px corner with an on-surface stroke. Player and pad
  stay flat - the gloss belongs to raised surfaces. The control icons and the volume slider are
  package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** Aero has no linear barcode, so Flare draws it scan-safe:
  the bars and their caption in black on a white ground whatever the theme, because a recolored
  symbol may stop scanning. The invalid fallback is the flat glass surface - surface-container
  (#E9EFF5) at the compact 3px corner with on-surface-variant (#44505C) body-small text - and the
  caption is label-medium with the wider barcode tracking; the gloss belongs to raised surfaces
  and is not drawn. The bar/ground pair is a package token an app can override, but the default
  is deliberately literal.
- **The QR code is a Flare extension.** Aero has no QR generator, so Flare's symbol takes the
  theme's on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark
  modules on a white ground in the light theme, and the inverted pair in the dark one - an app
  that needs strict dark-on-light passes the pair explicitly. The fallback notice keeps the same
  pair at the body-small size, and the icon plate is surface at its own radius; both sizes are
  package tokens. The symbol stays flat - the gloss belongs to raised surfaces.
- **The rich text editor is a Flare extension.** Aero has no WYSIWYG editor, so Flare's editor
  takes the theme's roles: the frame on surface with an outline-variant 1px border at the compact
  3px corner and an accent frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12%
  and turn accent-16% with an accent icon when active, the content in the compact body-large
  on-surface with an on-surface-variant placeholder, and the link input in body-small on surface
  inside an outline frame that turns accent on focus. The frame stays flat - the gloss belongs to
  raised surfaces - and the tool boxes and heading labels are package tokens.
- **The transfer is a Flare extension.** Aero has no dual list box, so Flare's transfer takes the
  theme's roles: both panels on surface with an outline-variant 1px border at the compact 3px
  corner, the headers on surface-container-low under an outline-variant divider, rows in the
  compact body-medium on-surface that hover at 8% and turn accent-16% with accent text when
  selected, and the keyboard cursor and focus rings in accent. The panels stay flat - the gloss
  belongs to raised surfaces - the moving buttons are the theme's small buttons, and the list
  heights and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** Aero has no IDE, so the ribbon, tool panels, docking
  workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take the theme's
  roles: surfaces on surface and surface-variant, text on on-surface and on-surface-variant,
  selection and active items on primary/on-primary, borders on outline-variant, the compact 2px
  extra-small corner, and the compact body-small/body-medium/label-small type. The chrome stays
  flat - the gloss belongs to raised surfaces - and the theme names no `--flare-ide-*` variable.
- **Feedback is the era's chrome.** A dialog is the theme's raised panel - the palette's
  surface-container-high tone, the compact 4px glass corner and the soft level-3 shadow - under a
  glossy header band; a snackbar is the darker inverse-surface bar carrying the top gloss; an alert
  keeps its 1px frame, compact 10/14 padding and the same glass sheen, with the status intents on
  the theme's accent containers. Progress bars are the chunky glossy bars (12px at Md, 2px capped
  ends from `TrackRadius = var(--flare-shape-extra-small)`, the blue highlight) and the spinner
  keeps the 4px ring grade. A skeleton is the
  surface-variant placeholder and the empty state is a Flare extension; severity snackbars are one
  too.
- All of it is built from theme tokens resolved through `color-mix`, so the gloss follows the palette
  and works in dark mode rather than being a fixed set of blues.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
