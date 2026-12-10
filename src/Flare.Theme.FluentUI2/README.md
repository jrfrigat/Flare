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
- **Disabled repaints instead of dimming.** Every component's `DisabledOpacity` is `1` here, and the
  flat disabled palette does the work - Material fades the whole element to 38%.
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
  heights as the buttons; the 12px chevron matches the menu button.
- **The FAB is a Flare extension.** Fluent v9 has no floating action button (actions live in a
  Toolbar or CommandBar), so Flare's FAB borrows the language's icon sizes (20/20/24px), its
  4/6/8px corners and its elevation scale, and fills it with the theme's primary container. Its
  36/52/80px heights are glyph plus padding - a Flare choice, not a Fluent redline.

Requires `Flare.Components`. Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
