# Flare - Component Code Conventions

> [Русская версия ->](../ru/component-conventions.md) - [README](https://github.com/jrfrigat/Flare/blob/main/README.md)

A single code style for **all** components. The canonical reference is **`FlareButton`**.
When creating or changing any component, bring its architecture in line with these rules.

## 0. One responsibility - no "super components"

A type's description is its contract. If the XML doc says "renders text", the component cannot hold a
clipboard or a navigation manager. Three checks, any one of which means "not here":

- **A new injected service.** If the feature makes the component need something it otherwise would
  not, it belongs to another type. EVERY instance pays for it, not the ones using the feature.
- **The name stopped describing it.** If the name now wants "and also ...", that is two types.
- **It is application chrome, not library.** A heading anchor, a demo toolbar, a "show code" button
  serve the documentation site rather than the package consumer: they live in `samples/` and are
  assembled OUT of Flare components.

Compose instead of parameterising: the caller puts a small component beside it. A parameter is for
what the component itself is, not for the scenario around it. Removing one costs more than never
adding it - it is a breaking release.

**Example (0.32.0).** `FlareText` had `AnchorId`: it set an `id` and drew a "#" deep link, which made
a text component depend on `NavigationManager` and `IFlareClipboard` - hundreds of headings per page
resolving two scoped services for a feature a handful of them used. The parameter is gone: an id is
what the `id` attribute is for, and the "#" is the Gallery's `SectionAnchor`, built out of
`FlareText`, `IFlareClipboard` and `NavigationManager`.
## 1. CSS architecture - one global bundle

### CSS lives in `wwwroot/css/` (a global bundle), NOT in scoped `*.razor.css`

Flare is a published NuGet library with token-driven theming. All component styles live in the
**global bundle** `src/Flare.Components/wwwroot/css/*.css`, concatenated at build time into the single `flare-components.css` the package ships.

**Why not scoped `*.razor.css`:**
- Scoped CSS adds a `[b-hash]` to every rule, raising specificity and getting in the way of a
  consumer overriding styles with ordinary `.flare-*` classes.
- A component's classes are often used by related components (`.flare-avatar` in `FlareAvatarGroup`,
  `.flare-icon` in `FlareClipboard`, etc.) - scoped CSS breaks those cases.
- `*.cs` components (`FlareText`) are not wired to scoped CSS at all.
- A global bundle is predictable, uniform, and matches the convention used by other
  component libraries.

**Rules:**
- One component (or a related group) - one CSS file in `wwwroot/css/`.
- The file is named in `flare-components.imports.css`, which is the load order the build concatenates in. A stylesheet nobody names fails the build rather than silently not shipping.
- When you touch a component, make sure its CSS file exists and is in the bundle.
- Examples: `button.css` -> `FlareButton`, `menu.css`/`menuitem.css`/`menugroup.css` -> the Menu group.
- Theme-specific tweaks (MD3 vs Fluent) go in `src/Flare.Theme.*/wwwroot/css/components/*.css`, named in that
  theme's `components.imports.css`; the build concatenates them into the one `components.css` the theme ships.

### A settled state never holds a transform

A state an element **rests** in (`--open`, `--visible`, `--shown`, `--expanded`) sets
`transform: none`, not an identity transform - `translate(0, 0)`, `translateX(0)`, `scale(1)`.
They paint identically and behave differently: any transform other than `none` makes the element a
**containing block for `position: fixed` descendants**. An overlay inside it is then positioned
against that element's corner rather than the viewport, and lands off screen. An open side panel
carried this for several releases: a select inside it drew 896px to the right of the window and read
as "the list opened empty".

It does not break the animation: interpolating a transform against `none` uses the identity matrix, so
`translateX(100%) -> none` is the same animation as `translateX(100%) -> translate(0, 0)`. During the
transition itself the transform is real and the containing block comes back - true for a panel whose
overlay is opened mid-animation, and unreachable in practice.

Inside `@keyframes` an identity transform is fine: an animation with no fill-mode falls back to the
base style when it finishes and holds nothing. Held by `SettledTransformTests`.

## 2. Tokens - through the token system (no hardcoded colors/numbers)

### Full path for adding a component token

| What | Where |
| :-- | :-- |
| Token values (per-theme) | `src/Flare.Abstractions/Tokens/Components/<Comp>Tokens.cs` |
| CSS variable names | `src/Flare.Abstractions/Css/Tokens/<Comp>Tokens.cs` (namespace `Flare.Css.Tokens`, holder classes `Css.Tokens.<Comp>.*`; base/helper - `Css.Tokens.Vars`) |
| Variable emission | `src/Flare.Theming/Services/CssVarMap.cs` |
| MD3 values | `src/Flare.Theme.MaterialDesign3.Tokens/MaterialDesign3Tokens.cs` (+ dark theme) |
| Fluent values | `src/Flare.Theme.FluentUI2.Tokens/FluentUI2Tokens.cs` (+ dark theme) |
| Every other theme | A property that base tokens express gets a default in the record (`= "var(--flare-...)"`), and the themes do not set it. A literal property is `required`, so each shipped theme must state it: `.MaterialDesign2` (self-contained), `.Aero`, `.LiquidGlass`, `.VisualStudio` |
| CSS classes | `src/Flare.Abstractions/Css/Classes/<Comp>.cs` (namespace `Flare.Css.Classes`, holder classes `Css.Classes.<Comp>.*`) |

> **Two token systems, linked by `[CssVar]`.** `Css/Tokens/*` holds the variable NAME constants; the
> records under `Tokens/*` hold the per-theme VALUES. Annotate each scalar value property with
> `[CssVar(Css.Tokens.<Comp>.<Prop>)]` (see `ButtonTokens` for the exemplar) so the value->name link is
> declarative; the `CssVarAttributeTests` drift test fails if an annotated name is not emitted by
> `CssVarMap.FlattenDesign`. Compound tokens that expand to several variables (per-corner radii,
> typography) stay mapped only in the flatten.

### Independent component packages

The satellite packages expose `GanttTokens`, `KanbanTokens`, `IdeTokens`, `LikeC4Tokens`, `MediaTokens`,
`QueryTokens`, `RichTextEditorTokens`, `TransferTokens`, `BarcodeTokens` and `SchedulerTokens`
from their own `Flare.Components.<Package>` namespaces. Carousel keeps its existing
`Flare.Abstractions.Tokens.Components.CarouselTokens`. Each uses the common `[CssVar]` mapping.
Their styles work from base theme roles alone; supplying a component record is optional.
Barcode bar/ground colors and QR code colors keep scan-safe black/white defaults, independent of
the page's light or dark mode. QR colors are also configurable through `ForeColor`/`BackColor`.
IDE panel widths remain component geometry controlled by its sizing parameters.

For IDE chrome, an application can set the following properties on its own container. The
same overrides are available on `IdeTokens`.

| CSS property | `IdeTokens` property | Default role |
| :-- | :-- | :-- |
| `--flare-ide-menubar-gap` | `MenuBarGap` | Base spacing step 1 |
| `--flare-ide-toolbar-group-gap` | `ToolbarGroupGap` | IDE spacing step 1, falling back to base spacing step 1 |
| `--flare-ide-toolbar-group-padding` | `ToolbarGroupPadding` | IDE border width and spacing step 1 |
| `--flare-ide-toolbar-group-border-width` | `ToolbarGroupBorderWidth` | IDE border width |
| `--flare-ide-toolbar-icon-size` | `ToolbarIconSize` | XS icon-only glyph size |
| `--flare-ide-toolbar-icon-button-size` | `ToolbarIconButtonSize` | XS icon-only button size |

A component package can own its token record without adding it to the core `DesignTokens` graph.
Use the same `[CssVar]` attribute and semantic defaults, then pass `FlattenTokens()` to the existing
theme service or merge its map into `DesignTokens.Extended`:

```csharp
using Flare.Css;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

public static class WidgetCss
{
    public const string Surface = "--widget-surface";
}

public sealed record WidgetTokens
{
    [CssVar(WidgetCss.Surface)]
    public string Surface { get; init; } = Var(Css.Tokens.Color.Surface);
}

// Apply through the same runtime path as other theme overrides.
themeService.SetCustomTokens(new WidgetTokens
{
    Surface = Var(Css.Tokens.Color.SecondaryContainer)
}.FlattenTokens());
```

The stylesheet uses the base token as a fallback:

```css
.widget { background: var(--widget-surface, var(--flare-color-surface)); }
```

This works with a base-only theme before any widget-specific values are configured. Do not declare
the component's default variable on `.widget`: a local declaration would hide an inherited theme
override even at zero selector specificity. `FlattenTokens()` reads public attributed string
properties, omits null values and rejects duplicate variable names. It also supports inherited
properties and trimmed applications. Core tokens continue to use their generated mapping.

### Token rules
- Rely on semantic tokens: `--flare-color-*`, `--flare-shape-*`, `--flare-typescale-*`,
  `--flare-state-*`, `--flare-elevation-*`, `--flare-motion-*`.
- **No hardcoded design values** in CSS - colors, sizes, timings and shapes use `var(--flare-*)`
  tokens (or `--fc-*` color roles and `color-mix()` over them); a few structural literals remain where no
  token scale exists.
- One set of CSS rules works in both MD3 and Fluent - the theme supplies the differences via token values.
- Component-specific tokens (geometry, typography, states) go in a separate `XxxTokens.cs`
  (see `ButtonTokens`, `MenuTokens` as references).
- The theme sets the base tokens. A component token that base tokens express is not `required`: its
  default is a `var(--flare-...)` reference or an expression made only of Flare token references,
  percentages and keywords. A theme sets it only to differ. A length, time or colour literal in a default,
  a `calc` with a literal, `deg`, `url(` and a fallback inside `var()` are not allowed - such a token
  stays `required`; `calc` over token references only is fine. Guard:
  `ThemeIndependenceTests.AbstractionsTokenRecords_DefaultOnlyToFlareTokens`.
  A grid (steps Xs-Xl, the Size/Weight/Tracking facets) is optional as a whole or required as a whole. A
  default is written through the constants: `= Var(Css.Tokens.Spacing.S3)`, not the string `"var(--flare-spacing-3)"`.
  A component's text reads from one type role as a whole (`LabelMedium.Size` and `LabelMedium.Weight`), a grid step
  from the scale step that means the same (`Spacing.S2`), with no `calc` and no unnamed sizes. A theme whose
  specification differs states its own value.
- **A theme color token the palette roles do not name must default to a role.** When a design
  language uses a color outside the universal roles, the theme defines a private token, but its
  default is `var(--flare-color-...)` or a `color-mix` of roles; the exact theme value lives in
  `Palette.Tokens`/`DarkTokens`. Any palette then works with the theme without manual overrides. Map
  keys start with `--flare-`; color roles (`--flare-color-*`) belong in `ColorScheme`, not in a map.
  The contract and an example are in `theme-creation-guide.md`, "Theme colors and palettes".
- When adding a new component, always create `XxxTokens.cs` and the `Css.Tokens.Xxx` holder.

### Two rules about the state layer and fallbacks

**A fallback in the core may not name a colour.** Inside the core's `wwwroot/css`,
`var(--flare-x, <identity>)` is fine - `1`, `auto`, `0deg`, `minmax(0, 1fr)`, a chain of other
variables: that is a per-instance channel a theme does not emit, and it carries no design decision. A
fallback that names a COLOUR decides for every theme at once how the component looks. The rule is
worded that way so that no exception list is needed: 44 reads across 19 tokens pass without being
enumerated, and a new one will pass too as long as it is an identity. Held by `CoreCssFallbackTests`.

**`color-mix(<semantic role> X%, <base>)` in a stylesheet is accepted, not unfinished work.** Some 23
files paint their states this way. The mandate allows semantic roles, so the coupling here is far
weaker than the `currentColor` overlay the whole state-layer work was started for, and pushing every
paint in the library through one channel would cost more than it returns. A separate layer is
introduced where the state is DIFFERENT: `--flare-state-selected-layer` for selection,
`--flare-datagrid-range-layer` for an Excel-shaped range - because calling a range and a selected row
one state would be untrue.

### Already-implemented token records
The full set lives in `src/Flare.Abstractions/Tokens/Components/`: Alert, Avatar, Badge, Button, Card,
Checkbox, Chip, DataGrid, Dialog, Drawer, Fab, Input, Menu, Popover, Progress, Radio, Select,
Slider, Snackbar, SplitButton, Switch, TableOfContents, Tabs, ToggleButton, Tooltip - plus ButtonGroup,
which carries both group models.

### 2.1 One color system - `FlareColor`
Any public color-choice parameter of a component is **only** `FlareColor` (one name everywhere:
`Color`). Do not introduce separate color enums (`LinkColor`, `TimelineColor`, ...) and do not
duplicate `Color` + `CustomColor` - all of it is unified in `FlareColor`.

`FlareColor` is a `readonly record struct` that holds **either** a semantic role
(`FlareColorRole`: Default/Primary/Secondary/Tertiary/Success/Warning/Error/Info/OnSurface/
OnSurfaceVariant) **or** an arbitrary CSS string:
- role -> a shared cached class `flare-color-{role}` (fast path, `Color.CssClass`);
- custom -> inline `--fc-*` variables on the element (`Color.IsCustom` / `Color.Value`,
  the value is sanitized via `CssValidator.SanitizeColor`);
- `FlareColor.Default` -> neither class nor variables (the component uses its own CSS fallback).

**Local role variables** (set by the `flare-color-*` class or inline):
`--fc-main` (accent), `--fc-on` (contrast on main), `--fc-container` (tonal background),
`--fc-on-container` (text on the tonal background). A component reads only the subset it needs
through `var(--fc-*, <fallback>)`. The names are constants in `Css.Tokens.LocalColor`:

| How many vars | Components | What they use |
| :-- | :-- | :-- |
| 1 (`--fc-main`) | Text, Icon, Rating, Progress, Input, Link, Timeline | accent / text / border |
| 2 (`--fc-main` + `--fc-on`) | Badge, Pagination, Chip | fill + contrast |
| 2 container (`--fc-container` + `--fc-on-container`) | Avatar, FAB, Calendar event | tonal background + text |
| 4 (all) | Button | filled/tonal/outlined/text variants |

Pattern in a component:
```csharp
private string  _colorClass => Color.CssClass ?? string.Empty;          // role -> class
private string? _colorStyle => Color.IsCustom                            // custom -> inline
    ? $"{Css.Tokens.LocalColor.Main}:{Color.Value};{Css.Tokens.LocalColor.On}:{FlareColorResolver.OnColor(Color.Value!)};"
    : null;
```
A component's CSS has **no per-color classes** (`flare-x--primary`, etc.); only
`var(--fc-*, <semantic fallback>)`. The role classes are defined once in
`wwwroot/css/color-roles.css`.

## 3. Minimal JS
- Effects (ripple, shape morphing, entrance animations) - done with CSS.
- **Do not use JS for animations.** If an effect is impossible without JS, document it as a
  limitation and ship the closest CSS approximation.

## 3a. Two-way parameter contract (controlled / uncontrolled)

A component with bindable state (`Expanded`/`ExpandedChanged`, `Value`/`ValueChanged`,
`Toggled`/`ToggledChanged`, ...) keeps its local state to one shape:

```csharp
protected override void OnParametersSet()
{
    if (ValueChanged.HasDelegate)      // CONTROLLED: the parameter is authoritative, always follow it
        _local = Value;
    else if (Value != _lastValue)      // UNCONTROLLED: overwrite local state only on a real change
        _local = Value;
    _lastValue = Value;                // mirror of the PARAMETER - assigned here and nowhere else
}
```

The rules it is made of:

- **`_last*` mirrors the parameter, not the state.** It answers exactly one question: did the parameter
  change since last time. Assigning it in an event handler (from the local state) is a defect: the
  mirror drifts from the parameter, and the next re-render of the parent *for any other reason* reads
  as an external change and reverts the component. That is what `FlareCollapse` did - it worked
  unreliably unless the caller drove its state.
- **Controlled means controlled.** If the parent listens to `XChanged` and decides not to change the
  parameter (a veto, a guard, an async confirmation), the component returns to the parameter's value.
- **Uncontrolled means local state survives the parent's re-renders.**
- The event handler changes local state only and raises `XChanged` - optimistically.

Held by `ControlledStateContractTests`; a new component with a two-way parameter adds its case there.

## 4. XML documentation (for API auto-generation)
- **Fully** document with XML comments all public types, `[Parameter]` properties, methods,
  enum members, etc. (used to auto-generate the API in the Gallery).
- Minimum: a `<summary>` on every public member; `<param>`/`<returns>` on methods.
- Style as in `FlareButton.razor` (every `[Parameter]` carries a `<summary>`).

## 4a. Content slot names

Razor decides that a child element is a named slot by matching its **tag name** against the component's
`RenderFragment` parameters; a component name is only checked when no parameter matches. So an
application component called `Icon`, written inside a Flare component that has an `Icon` slot, binds to
the slot and **never renders at all** - with no diagnostic, because both spellings are legal.

The rule:

- When the caller's text or markup is the **whole** of what the component renders, the slot is
  `ChildContent` (`FlareChip`, `FlareCheckbox`, `FlareDivider`).
- When it is **one named part** among several, the slot is `XxxContent`: `TitleContent`, `LabelContent`,
  `IconContent`, `HeaderContent`, `ActionsContent`.
- A slot is **never** a bare noun an application would plausibly name a component: `Icon`, `Header`,
  `Footer`, `Avatar`, `Badge`, `Actions`, `Placeholder`, `Empty`, `Counter`.

Guard: `SlotNameTests`, which also records the exceptions - `Columns` and `Grouping` on the data grid
stay, because they are collection slots every grid library spells this way and renaming them would cost
consumers more than the collision risk is worth.

Separately: an `Icon` parameter of type `FlareIcon` is a **value**, not a slot, and needs no rename. That
distinction is the reason the fragments moved to `IconContent`: `Icon` now means an icon everywhere.

## 4b. Escape and overlay layers

Escape ordering belongs to the overlay engine (`flare-overlay.js`), not to components or ARIA:

- every dismissible popup registers as a layer through `IOverlayJsService.PushPopupLayerAsync` when it
  opens and removes the layer on close and in `DisposeAsync`; `FlarePopup` and `PickerPopup` already do
  this for their consumers;
- Escape goes to the **top** layer: a menu/select/picker above a dialog closes alone, the dialog below
  stays open; among nested dialogs Escape goes to the top one in focus-trap order;
- `aria-expanded`/`aria-haspopup` are for AT only. Never derive Escape ownership from them: a menu moves
  focus into its panel, and ARIA on the focused element already gave the wrong answer;
- a new popup without a registration breaks `OverlayEscapeLayerTests`; if the layer is genuinely
  unnecessary, add the file to the test allowlist with a reason.

## 4c. Size context

A control's `Size` is a step on the shared Xs..Xl scale, not a standalone measurement. The size resolves
in this order:

1. the nearest group with a `Size` (`FlareButtonGroup`, `FlareToggleGroup`, `FlareRadioGroup`) - the group
   owns its segments and overrides their explicit size;
2. the control's explicit `Size`;
3. the nearest `FlareSizeScope`;
4. the control's own default.

- Groups publish the size as an `IFlareSizeContext` layer; `FlareSizeScope` is a plain layer with no DOM.
  A nested scope is visible up to the nearest group that sets a size.
- `FlareForm`, `FlareTable`, `FlareDataGrid` and `FlareToolbar` take a nullable `Size`: an explicit size
  overrides an outer scope, null inherits it.
- `FlareTable` and `FlareDataGrid` also use the step for the table's density and typography; `Md` keeps
  the current look, `Xs`/`Sm` compact it, `Lg`/`Xl` enlarge it. `Dense` stays independent and overrides
  padding.
- The step tokens live in `TableTokens`; `Md` uses the existing tokens, so a theme keeps its overrides.
- Xs may be below 24px; use Sm and above for touch.

## 5. Other
- Build and tests must pass; verify the component visually in `Flare.Gallery`.
- Do not leave stale code (dead enums/classes) - remove it when you find it.
