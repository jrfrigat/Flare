# Flare.Theme.FluentUI2

Fluent UI 2 light and dark theme for the [Flare](https://github.com/jrfrigat/Flare) Blazor component
library.

```sh
dotnet add package Flare.Theme.FluentUI2
```

```csharp
// default theme...
builder.Services.AddFlare(opts => opts.DefaultTheme = new FluentUI2Theme());
// ...or register and switch at runtime:
builder.Services.AddFlareTheme(new FluentUI2Theme());
// await ThemeService.SetThemeAsync("fluent2");
```

## Colors and palettes

The exact Fluent spec values for the theme's private surface, status and neutral tokens live in this
theme's palettes (`Fluent2Palettes.Blue.Tokens`/`DarkTokens`, set on every built-in Fluent palette). The theme's own defaults name palette roles,
so a palette that does not know Fluent still recolors those surfaces; a derived theme no longer needs
a `ComponentColors` override for them. Focus rings, the disabled palette, shadows and the overlay
opacity stay the language's own.

## Fluent UI 2 -> Flare

Fluent names several controls differently from Material, and in two places it splits what Material
treats as one component. The Flare column is the component; the third column is what makes it read as
Fluent rather than as Material.

| Fluent UI 2 | Flare | How you select it |
| :-- | :-- | :-- |
| Button (primary, secondary, outline, subtle, transparent) | `FlareButton` | `Variant="ButtonVariant.Filled\|Tonal\|Outlined\|Text"` - "primary" is `Filled`, "subtle" is `Text` |
| Compound button | `FlareButton` | a second line of content inside `ChildContent` |
| Toggle button | `FlareToggleButton` | `Variant`: `Default` = secondary, `Filled` = primary, `Outlined` = outline, `Text` = subtle; `Tonal` is a Flare extension |
| Segmented selection | `FlareToggleGroup` | Fluent v9 has no ButtonGroup: grouping is a `Toolbar`, and a segmented choice is a radio group of toolbar toggles; the shared frame is a Flare extension |
| Split button | `FlareSplitButton` | |
| Menu button | `FlareButton` + `FlareMenu` | |
| Card | `FlareCard` | |
| Badge / Counter badge / Presence badge | `FlareBadge`, `FlareAvatar` | presence is `FlareAvatar`'s status dot |
| Avatar / Avatar group | `FlareAvatar`, `FlareAvatarGroup` | |
| Checkbox / Radio group / Switch | `FlareCheckbox`, `FlareRadioGroup`, `FlareSwitch` | |
| Slider | `FlareSlider` | |
| Input / Textarea | `FlareField`, `FlareTextArea` | |
| Combobox / Dropdown | `FlareCombobox`, `FlareSelect` | Fluent's Combobox is editable, Dropdown is not |
| SpinButton | `FlareNumericField` | |
| Field (label + hint + validation around a control) | `FlareField` | the chrome is built in rather than a separate wrapper |
| Menu / MenuItem | `FlareMenu`, `FlareMenuItem` | |
| Toolbar | `FlareToolbar` | |
| Dialog / Drawer | `FlareDialog`, `FlareLayoutDrawer` | |
| Popover / Tooltip | `FlarePopover`, `FlareTooltip` | |
| Toast | `ISnackbarService` | injected; no markup |
| MessageBar | `FlareAlert` | |
| ProgressBar / Spinner | `FlareProgressLinear`, `FlareProgressCircular` | |
| TabList | `FlareTabs` | |
| Breadcrumb | `FlareBreadcrumb` | |
| Accordion | `FlareAccordion` | |
| DataGrid / Table | `FlareDataGrid`, `FlareTable` | |
| Tree | `FlareTreeView` | |
| Link | `FlareLink` | |
| Divider | `FlareDivider` | |
| Rating | `FlareRating` | |
| Persona | `FlareAvatar` + `FlareText` | no single component; compose it |

## What this theme changes beyond colour

- **Discrete state fills, not a translucent wash.** Where Material paints a `currentColor` overlay at a
  state opacity, Fluent assigns a flat fill per state through the same `--flare-state-*-layer` tokens.
- **Disabled repaints instead of dimming.** Nearly every component's `DisabledOpacity` is `1` here,
  and the flat disabled palette does the work - Material fades the whole element to 38%. The
  exceptions keep a measured opacity: the shared disabled state token is `0.4` and the picker's
  `DisabledOpacity` is `0.3`.
- **Focus is a stroke that coexists with hover**, which is why the theme sets
  `--flare-state-focus-hover-layer` to its hover fill rather than to its focus one.
- **Squarer corners** and a tighter type ramp than either Material generation.
- **Fields are the v9 outline appearance.** The frame is two-tone - a 1px neutral side stroke with the
  darker accessible stroke along the bottom edge - inside 4px corners; hover moves each half to its own
  step, and focus draws the 2px brand bar under the field. An invalid field turns the whole frame red
  while the brand focus bar stays brand, and a disabled outline uses the single disabled stroke on all
  four sides. The heights are v9's small/medium/large 24/32/40px (Xs and Xl are the Flare grid's
  extensions), the text follows caption1/body1/body2 (12/14/16px), and a label sits above the field as
  Fluent's Field does - `FloatingLabel` is a Flare extension. Flare draws the field icon at one 20px
  size (the medium redline) rather than 16/20/24 per step.
- **Selection popups are the v9 menu surface.** The Dropdown/Combobox triggers are the theme's inputs,
  and the open list is the Fluent menu - a 4px surface-container panel with dense neutral rows and
  body-large labels. The selected row takes Fluent's neutral selected pair (#EBEBEB/#242424 light,
  #1F1F1F/#FFFFFF dark), and the trigger heights are the 24/32/40 control heights with the Xs/Xl
  extensions.
- **Cards and dividers are the v9 surfaces.** The filled card is background1 (#FFFFFF/#292929) with
  shadow4 at rest and shadow8 on hover and under the pointer; Flare's `Elevated` and `Filled`
  variants both read it. Tonal is the filled-alternative card (background2), and the outline
  appearance has no container at all - only its stroke moves (#D1D1D1 -> #C7C7C7 -> #B3B3B3 light,
  #666666 -> #757575 -> #6B6B6B dark). Card sizes take v9's 2/4/6px radii and 12px padding, and the
  hover/pressed container steps are painted as Flare's overlay layers (4%/12% black in light,
  9.3% white/24% black in dark). `FlareLayout` and the splitter handles are Flare extensions: the
  shell bar is 64px with a 1px chrome stroke, the drawer is 260px, and a floating drawer dims the
  page with the theme's overlay opacity (`--flare-fluent-overlay-opacity`: 0.4 light / 0.5 dark, with
  a 0.32 fallback when the variable is absent). Dividers draw v9's 1px stroke2 line at a 12px inset. Fluent's
  double focus ring becomes Flare's single 2px brand ring, and the theme draws no disabled or
  selected card of its own (the `Disabled` parameter and the selected ring are Flare extensions);
  card text keeps the on-surface role.
- **The app bar, tabs and breadcrumb are the v9 navigation surfaces.** The app bar is background1
  (#FFFFFF/#292929) with the theme's 1px chrome stroke, and the layout shell's bar region sits on the
  same plane. Tab labels are neutralForeground2 at rest (#424242/#D6D6D6) and foreground1 when
  selected, while the selection indicator alone takes the brand stroke (#0F6CBD/#479EF5); the strip
  draws no divider and tabs carry 20px icons. Fluent's hovered and pressed selected-indicator steps
  (`colorCompoundBrandStrokeHover`/`Pressed`) are not modelled - the indicator keeps the brand stroke
  in every state, as MD3 does. Pagination page buttons follow the 24/24/32/40/48 button ladder.
  Breadcrumb is Flare's own trail: Label Large item text with the current item on-surface, primary
  links, and the textual `Separator` parameter (default `/`) in on-surface-variant; Fluent only
  overrides the link hover opacity (0.8) and separator opacity (0.5).
- **Presentation is the Fluent list and table set.** The row surfaces are Flare's: list rows at
  56/72px with the neutral selected pair (#EBEBEB/#242424 light, #1F1F1F/#FFFFFF dark), tree rows
  and grid cells washing with Fluent's state fills through the same tokens, and the table and grid
  keeping Flare's compact geometry (18px sort glyphs, a 4px resize rail, a 3px filter rail).
  Fluent's own List primitive is unstyled by design, so the row look is the theme's statement over
  Fluent's neutral palette; the data grid, table, tree, timeline and stepper are Flare extensions,
  and charts are Flare-native with the theme's thinner, squarer marks on its palette.
- **Feedback is the Fluent overlay set.** Dialog and toast sit on colorNeutralBackground1
  (#FFFFFF/#292929) - the same neutral plane as the app bar - with the 8px dialog corner and
  shadow64, a 600px default width and the subtitle1 title, and the backdrop takes the shell's
  overlay opacity (0.4 light, 0.5 dark). The toast pads 12px, takes the 4px corner and shadow8, and
  tints its action with the brand; severity snackbars, like the alert, are Flare extensions. The
  alert is the MessageBar: each intent paints a status fill, its frame and its icon (info on
  neutralBackground3, error/warning/success on their statusBackground1), while the text stays
  foreground1. Spinners follow the Fluent ramp - 24/28/32/36/44px with 2/3/4px strokes and the
  32px medium as Md. A skeleton is the surface-variant placeholder and the empty state is a Flare
  extension.
- **The carousel takes Fluent's default neutral nav.** The dots are neutral foreground1 at 60%
  opacity, 8px across, fading to 75% under the pointer and full while pressed; the selected dot
  grows to 16px with the 4px corner and keeps the neutral fill - the opt-in brand appearance is
  not exposed by `FlareCarousel`. Nav buttons sit on the 50% neutral alpha background with
  foreground2 glyphs and no frame, and the root draws no container because the slides carry
  background1. The nav container Fluent wraps around its dots and the below-track nav row are not
  modelled: Flare keeps its overlaid dot row and arrow placement.
- **The kanban board is a Flare extension.** Fluent v9 has no kanban board, so Flare's takes the
  theme's neutral roles: columns on surface-container-low (#F5F5F5) with the 6px corner, headers on
  surface-container (#EBEBEB), cards on surface with the 4px corner and the outline-variant frame,
  the count chip on outline-variant and tags on the neutral selected pair (#EBEBEB/#242424). The
  card's hover shadow is Flare's level 2. Fluent's own cards sit on colorNeutralBackground1 (the
  dark background is #292929, not the #1A1A1A surface), and the add-on's token record is not part
  of a theme - an app that wants the board on background1 maps `KanbanTokens`.
- **The Gantt chart is a Flare extension.** Fluent v9 has no Gantt view, so Flare's chart takes the
  theme's roles: the axis and side panel on surface, headers and cells on surface-container-low
  (#F5F5F5), grid and row lines on outline-variant (#E0E0E0), work bars on primary/on-primary
  (#0F6CBD) at the 4px corner, summary bars in on-surface-variant (#616161), the critical path and
  milestones in error (#B10E1C), suggestions and drop feedback in primary, and the selection ring
  in tertiary (#8764B8). Fluent's own panels sit on colorNeutralBackground1 (the dark background is
  #292929, not the #1A1A1A surface); the add-on token record is not part of a theme, so an app
  that wants the chart on background1 maps `GanttTokens`.
- **The scheduler is a Flare extension.** Fluent v9 has no scheduler, so Flare's calendar takes
  the theme's roles: the board on surface with the 6px corner, headers on surface-container-low
  (#F5F5F5), the all-day band and weekend shading on surface-container (#EBEBEB), events on
  primary-container (#CFE4F7) at the 4px corner with on-primary-container (#003966) text, a
  secondary-container (#EBEBEB) hover, today on secondary-container, the now line in error
  (#B10E1C), and the grid on outline-variant and outline. The hover neutrally tones an event grey
  under the pointer, and Fluent's own panels sit on colorNeutralBackground1 (#292929 in dark, not
  the #1A1A1A surface); the scheduler token record is not part of a theme, so apps map
  `SchedulerTokens`.
- **The video player and the signature pad are Flare extensions.** Fluent v9 has no media
  components, so Flare's player takes the theme's roles: the frame on inverse-surface (#292929 in
  the light theme) at the 6px corner with inverse-on-surface text and icons, the progress bar and
  its accent in primary (#0F6CBD), the playback-rate select on surface-container (#EBEBEB) with an
  outline-variant frame, and body-small time and rate labels. The signature pad is a surface
  canvas in an outline frame at the 4px corner with an on-surface stroke. Fluent's own panels sit
  on colorNeutralBackground1 (#292929 in dark, not the #1A1A1A surface), while the signature pad
  and the select follow the surface ladder; an app that wants the panel tone maps `MediaTokens`.
  The control icons and the volume slider are package tokens that fall back to the spacing scale.
- **The barcode is a Flare extension.** Fluent v9 has no linear barcode, so Flare draws it
  scan-safe: the bars and their caption in black on a white ground whatever the theme, because a
  recolored symbol may stop scanning. The invalid fallback is the neutral Fluent surface -
  surface-container (#EBEBEB) at the 4px corner with on-surface-variant (#616161) body-small text -
  and the caption is label-medium with the wider barcode tracking. The bar/ground pair is a
  package token an app can override, but the default is deliberately literal.
- **The QR code is a Flare extension.** Fluent v9 has no QR generator, so Flare's symbol takes the
  theme's on-surface and surface pair through its `ForeColor` and `BackColor` parameters: dark
  modules on a white ground in the light theme, and the inverted pair in the dark one - an app
  that needs strict dark-on-light passes the pair explicitly. The fallback notice keeps the same
  pair at the body-small size, and the icon plate is surface at its own radius; both sizes are
  package tokens.
- **The rich text editor is a Flare extension.** Fluent v9 has no WYSIWYG editor, so Flare's editor
  takes the neutral Fluent roles: the frame on surface with an outline-variant 1px border at the
  6px corner and a brand frame with the focus ring while focused, the toolbar on
  surface-container-low with outline-variant separators and on-surface tools that hover at 12% and
  turn brand-16% with a brand icon when active, the content in body-large on-surface with an
  on-surface-variant placeholder, and the link input in body-small on surface inside an outline
  frame that turns brand on focus. The tool boxes and the heading labels are package tokens on the
  shape and typography scales.
- **The transfer is a Flare extension.** Fluent v9 has no dual list box, so Flare's transfer takes
  the neutral Fluent roles: both panels on surface with an outline-variant 1px border at the 6px
  corner, the headers on surface-container-low under an outline-variant divider, rows in
  body-medium on-surface that hover at 8% and turn brand-16% with brand text when selected, and
  the keyboard cursor and focus rings in brand. The moving buttons are the theme's small buttons,
  and the list heights and focus offsets are package tokens.
- **The IDE chrome is a Flare extension.** Fluent v9 has no IDE, so the ribbon, tool panels,
  docking workspace, breadcrumb bar, formula bar, property grid, status bar and backstage take
  the neutral Fluent roles: surfaces on surface and surface-variant, text on on-surface and
  on-surface-variant, selection and active items on brand/on-brand, borders on outline-variant,
  the 2px extra-small corner, and body-small/body-medium/label-small type. The theme names no
  `--flare-ide-*` variable - the chrome's geometry is a per-instance layer with its own live
  defaults.
- **The icon button follows the Fluent control heights.** Small/medium/large are 24/32/40px with
  20/20/24px glyphs and the 4px corner - the official icon-only ramp - and the button is the
  subtle appearance (Flare's `Text` variant). Xs (24px with a 16px glyph) and Xl (48px) are Flare
  extensions.
- **The toggle marks the checked state per Fluent appearance.** A checked `Default` toggle takes the
  neutral selected fill and keeps its 1px neutral stroke; `Outlined` keeps its transparent fill and
  label and thickens its frame to 3px; a labelled `Text` toggle takes the subtle selected fill and the
  selected neutral label; `Filled` is the brand fill. `Tonal` and `Elevated` are Flare extensions -
  the tonal checked pair is Fluent's accessible brand checked state. Fluent's own checked primary is
  one brand step darker (`colorBrandBackgroundSelected`); Flare keeps its mode-aware brand fill, whose
  dark step is the inverted brand.
- **The toggle group is a Flare extension.** Fluent v9 has no `ButtonGroup`: grouping is a
  `Toolbar`, and a segmented choice is a `ToolbarRadioGroup` of `ToolbarToggleButton`s whose buttons
  keep their own borders. `FlareToggleGroup` draws one shared 1px outline frame and dividers around
  the same toggles, with the theme's 4px corners; a checked segment takes the secondary toggle paint
  (the neutral selected fill and label) and an unselected one takes the neutral on-surface label, so
  the group reads as the theme's own buttons inside a container Fluent does not draw.
- **The split button keeps Fluent's two-button anatomy.** A primary action and a 24px menu button
  sit flush with a 1px seam, square inner joints and the 4px outer corners, at the same 24/32/40px
  heights as the buttons; the chevron is 12px at small and medium and 16px at large, matching the menu button.
- **The FAB is a Flare extension.** Fluent v9 has no floating action button (actions live in a
  Toolbar or CommandBar), so Flare's FAB borrows the language's icon sizes (20/20/24px), its
  4/6/8px corners and its elevation scale, and fills it with the theme's primary container. Its
  36/52/80px heights are glyph plus padding - a Flare choice, not a Fluent redline.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
