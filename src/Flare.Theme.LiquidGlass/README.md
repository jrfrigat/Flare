# Flare.Theme.LiquidGlass

Liquid Glass (frosted, depth-layered) light and dark theme for the
[Flare](https://github.com/jrfrigat/Flare) Blazor component library.

```sh
dotnet add package Flare.Theme.LiquidGlass
```

```csharp
// default theme...
builder.Services.AddFlare(opts => opts.DefaultTheme = new LiquidGlassTheme());
// ...or register and switch at runtime:
builder.Services.AddFlareTheme(new LiquidGlassTheme());
// await ThemeService.SetThemeAsync("liquid-glass");
```

## Colors and palettes

The exact frosted fills and glow of Liquid Glass live in this theme's palettes
(`LiquidGlassPalettes.Blue.Tokens`/`DarkTokens`, set on every built-in Liquid Glass palette). The theme's defaults are mixes of the palette's surface
and primary, so a palette that does not know the theme still recolors the glass. The rim, sheen and
float shadow are the material and stay exact.

## Liquid Glass -> Flare

Liquid Glass is an aesthetic rather than a component catalogue: translucent, depth-layered surfaces
with a specular sheen, in the Apple-platform tradition. There is no separate component vocabulary to
map, so the table below is the platform-control vocabulary the look belongs to.

| Apple-platform control | Flare | Notes |
| :-- | :-- | :-- |
| Button (prominent, bordered, plain) | `FlareButton` | `Variant="ButtonVariant.Filled\|Outlined\|Text"` |
| Toggle (switch) | `FlareSwitch` | |
| Segmented control | `FlareButtonGroup` of `FlareToggleButton` | `Connected="true"` |
| Stepper | `FlareNumericField` | |
| Slider | `FlareSlider` | |
| Picker / Menu | `FlareSelect`, `FlareMenu` | |
| Search field | `FlareCombobox` | |
| Text field / Text editor | `FlareField`, `FlareTextArea` | |
| Sheet / Alert | `FlareDialog`, `IMessageBoxService` | |
| Popover | `FlarePopover` | |
| Toolbar | `FlareToolbar` | |
| Tab bar | `FlareBottomNav` | |
| Sidebar (NavigationSplitView) | `FlareLayoutDrawer` + `FlareNavMenu` | |
| List / Section | `FlareList`, `FlareCard` | |
| Disclosure group | `FlareAccordion`, `FlareCollapse` | |
| Progress view / Gauge | `FlareProgressLinear`, `FlareProgressCircular`, `FlareMeter` | |
| Badge | `FlareBadge` | |
| Date picker | `FlareDatePicker` | |

## What this theme changes beyond colour

- **Translucent capsules with a lensing rim** - a light gradient sheen over a semi-transparent fill,
  plus an inset highlight and a soft coloured shadow.
- **No backdrop blur.** This is deliberate and performance-first: the depth reads from layering and
  the sheen, not from a `backdrop-filter` that costs a compositor pass per surface.
- **The sheen IS the feedback** - the theme sets its state-layer tokens to `transparent` and expresses
  hover and press with saturation and brightness instead of an overlay.
- **A liquid squash on press** (`scale(0.96)`) on every button variant.
- **Fields are translucent borderless wells.** A soft inner shadow and the theme's rounded field radius
  sit on the iOS-style translucent fill (12% light, 24% dark), and focus answers with a 1px accent
  border and the wide blue liquid glow. Hover adds neither a line nor a wash - the fill is the
  feedback - and a disabled field keeps the same translucent fill without an underline. The height
  ramp is the Flare grid (28/36/44/52/60; Md is the 44px iOS tap target), the text follows it, and a
  label sits above the well unless `FloatingLabel="true"` is set. The explicit filled and outlined
  variants keep their own frames as Flare extensions.
- **Selection popups are the Liquid Glass menu.** The Select, MultiSelect and Combobox triggers are
  the theme's borderless wells, and the open list is the theme's menu surface - a 6px panel on the
  glass content tint with 48px rows. The selected row takes the accent tint and the accent label, and
  the trigger heights stay on
  the 28/36/44/52/60 grid.
- **Cards are one glass material, and interaction does not change it.** A card is the lighter
  translucent glass: the tint, the specular sheen, the 1px edge, and a shadow that is the lensing
  rim top and bottom plus the float. The shadow is the card's own elevation token, so rest, hover
  and press paint the same material - the state reads through the sheen and the accent wash. The
  text card is the exception: no container, no edge, no shadow. Cards take the large glass radius
  and 16px padding. `FlareLayout` and the splitter handles are Flare extensions: the shell bar sits
  on the surface plane, the drawer on surface-container-low, a floating drawer dims the page with
  the theme's 32% scrim, and the splitter draws an 8dp gutter with a 2x28dp grip. Dividers use the
  theme's 1px outline-variant line with a 16px inset.
- **Navigation is the glass chrome.** The app bar and the bottom tab bar are the same translucent
  plane: the surface at 90% with the sheen, the rim and the float, and no backdrop blur - the depth
  is layered, not filtered. Tabs are an iOS segmented control: a frosted track with the selected
  segment as a floating glass pill over the accent tint, and no underline. The sidebar keeps the
  pill indicator, the medium radius and the accent-tinted selection. The tab bar is 64px with the
  accent on the selected item and no Material pill; the safe area is reserved beneath it. Breadcrumb
  and pagination are Flare extensions: page buttons take the theme's own ramp (28/36/44/52/60, Md is
  the 44px tap target) on glass tiles, and the breadcrumb hover takes the accent.
- **Presentation is the glass list view.** Table and grid headers are the frosted bands, rows wash
  with the accent tint through the shared glass layers, and the selected row takes the translucent
  selected layer under a primary label. The tree (24/20px controls), the timeline, the stepper and
  the Flare-native charts take the theme's palette and radii; the chart marks keep the baseline set.
- **The carousel is a Flare extension.** Liquid Glass has no carousel, so Flare's wears the theme's
  glass surface: the card radius of 20px over the surface plane, with arrow controls on the
  translucent surface wash. The theme paints its glass with gradients and rims rather than a
  compositor pass, so the arrows keep no backdrop blur; the selected dot takes the accent.
- **The kanban board is a Flare extension.** Liquid Glass has no kanban, so Flare's board wears
  the theme's glass surface: columns on surface-container-low (#FBFBFD) with the continuous 14px
  corner and the 1px outline-variant frame, headers on surface-container (#F2F2F7), cards on
  surface (#FFFFFF) at 10px, the count chip on outline-variant and tags on the neutral container
  pair (#E9E9EB/#1C1C1E). Cards lift to the shared level-2 hover shadow; the rim and sheen layers
  stay with the components that paint them.
- **The Gantt chart is a Flare extension.** Liquid Glass has no Gantt view, so Flare's chart wears
  the theme's glass surface: the axis and side panel on surface (#FFFFFF), headers and cells on
  surface-container-low (#FBFBFD), grid and row lines on outline-variant (#E5E5EA), work bars on
  primary/on-primary (#007AFF) at the 10px corner, summary bars in on-surface-variant (#6C6C70) on
  the 6px corner, the critical path in error (#FF3B30), suggestions and drop feedback in primary,
  and the selection ring in tertiary (#AF52DE). The chart is flat glass; the rim and sheen layers
  stay with the components that paint them.
- **The scheduler is a Flare extension.** Liquid Glass has no scheduler, so Flare's calendar wears
  the theme's glass surface: the board on surface (#FFFFFF) with the continuous 14px corner,
  headers on surface-container-low (#FBFBFD), the all-day band and weekend shading on
  surface-container (#F2F2F7), events on primary-container (#D6E9FF) at the 10px corner with
  on-primary-container (#003E80) text and a secondary-container (#E9E9EB) hover, today on
  secondary-container, the now line in error (#FF3B30), and the grid on outline-variant (#E5E5EA)
  and outline. The calendar is flat glass; rim and sheen stay with the components that paint them.
- **The video player and the signature pad are Flare extensions.** Liquid Glass has no media
  components, so Flare's player wears the theme's glass surface: the frame on inverse-surface
  (#2C2C2E in the light theme) at the 14px corner with inverse-on-surface text and icons, the
  progress bar and its accent in primary (#007AFF), the playback-rate select on surface-container
  (#F2F2F7) with an outline-variant frame, and body-small time and rate labels. The signature pad
  is a surface canvas in an outline frame at the 10px corner with an on-surface stroke. Player and
  pad are flat glass; rim and sheen stay with the components that paint them. The control icons
  and the volume slider are package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** Liquid Glass has no linear barcode, so Flare draws it
  scan-safe: the bars and their caption in black on a white ground whatever the theme, because a
  recolored symbol may stop scanning. The invalid fallback is the flat glass surface -
  surface-container (#F2F2F7) at the 10px corner with on-surface-variant (#6C6C70) body-small
  text - and the caption is label-medium with the wider barcode tracking; rim and sheen stay with
  the components that paint them. The bar/ground pair is a package token an app can override, but
  the default is deliberately literal.
- **The QR code is a Flare extension.** Liquid Glass has no QR generator, so Flare's symbol takes
  the theme's on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark
  modules on a white ground in the light theme, and the inverted pair in the dark one - an app
  that needs strict dark-on-light passes the pair explicitly. The fallback notice keeps the same
  pair at the body-small size, and the icon plate is surface at its own radius; both sizes are
  package tokens. The symbol stays flat - rim and sheen stay with the components that paint them.
- **The rich text editor is a Flare extension.** Liquid Glass has no WYSIWYG editor, so Flare's
  editor takes the theme's roles: the frame on surface with an outline-variant 1px border at the
  14px corner and a primary frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12% and
  turn primary-16% with a primary icon when active, the content in body-large on-surface with an
  on-surface-variant placeholder, and the link input in body-small on surface inside an outline
  frame that turns primary on focus. The frame stays flat - rim and sheen stay with the components
  that paint them - and the tool boxes and heading labels are package tokens.
- **The transfer is a Flare extension.** Liquid Glass has no dual list box, so Flare's transfer
  takes the theme's roles: both panels on surface with an outline-variant 1px border at the 14px
  corner, the headers on surface-container-low under an outline-variant divider, rows in
  body-medium on-surface that hover at 8% and turn primary-16% with primary text when selected,
  and the keyboard cursor and focus rings in primary. The panels stay flat - rim and sheen stay
  with the components that paint them - the moving buttons are the theme's small buttons, and the
  list heights and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** Liquid Glass has no IDE, so the ribbon, tool panels,
  docking workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take
  the theme's roles: surfaces on surface and surface-variant, text on on-surface and
  on-surface-variant, selection and active items on primary/on-primary, borders on
  outline-variant, the 6px extra-small corner, and body-small/body-medium/label-small type. The
  chrome stays flat - rim and sheen stay with the components that paint them - and the theme names
  no `--flare-ide-*` variable.
- **Feedback is the glass overlay.** A dialog is the content-tinted glass panel - the tint, the
  sheen, the 1px edge and the rim-plus-float shadow - at the large 28px corner; a snackbar is the
  darker glass capsule at the 20px corner with its rim; an alert is a 20px borderless capsule
  carrying the same sheen and an inset rim. Progress bars are the 6px glossy tracks, and the ring
  keeps the 4px stroke with a flat butt cap. A skeleton is the surface-variant placeholder and the
  empty state is a Flare extension; severity snackbars are one too.
- **The FAB is a fully round glass orb** - a circle at every square step and a capsule when extended,
  with the theme's sheen, rim highlight and press squash (the one step that tightens further, to
  0.94).
- **The icon button is a glass circle.** It takes the button's pill radius at every size (a circle
  around its lone glyph), the glyph sizes 16/18/20/22/24px, and the same sheen and 0.96 press
  squash as the other buttons.
- **The toggle is the button family's glass capsule.** Liquid Glass has no toggle of its own: Flare's
  toggle is a glass capsule with the theme's sheen, rim and 0.96 press squash, and it keeps its pill
  when selected. Selection is the accent fill on the tonal, outlined and elevated variants, with the
  sheen still over it; a filled toggle rests on the neutral surface-container. A connected
  `FlareButtonGroup` of `FlareToggleButton`s is the segmented control the mapping table names.
- **The toggle group is a Flare extension.** `FlareToggleGroup` is Flare's own framed control rather
  than the connected button group above; it keeps the glass capsule at both axes - a horizontal or
  vertical run is a pill with a 1px outline frame and dividers - and its checked segment takes the
  accent pair. The sheen belongs to the buttons' raised surfaces, so the segments stay flat inside
  the frame.
- **The split button is two glass halves.** A 2px seam separates the primary action from its 32px
  menu button; the inner joints are square, the outer ends keep the glass pill, and the chevron is
  14-16px.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
