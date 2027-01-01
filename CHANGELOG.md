# Changelog

All notable changes to Flare are documented here. This project adheres to
[Semantic Versioning](https://semver.org/).

## [0.77.0] - 2027-01-01

### Added

- `FlareButtonGroup.Disabled` and `FlareButtonGroupContext.Disabled`: a disabled group disables every button inside it, including the overflow control and link buttons, and a button cannot re-enable itself; when the group is enabled each button keeps its own `Disabled`.
- `FlareFormBuilder` renders typed controls from the property type (checkbox, date and time pickers, enum select, numeric field and text field), forwards validation through `OnInvalidSubmit`, shows `FlareValidationSummary` (`ShowValidationSummary`) and links each summary entry to the field's control id.
- `FabMenuTokens` (`DesignTokens.FabMenu`) and the `--flare-fab-menu-*` CSS tokens describe the FAB menu action pills, typography and close button; new component tokens cover the button spinner and edge offsets, extended FAB spacing, the numeric stepper, field control focus and floating-label offsets, tag and chip geometry, select-all and timespan input widths, the checkbox check stroke, slider active text weight and listbox group and check metrics, with defaults resolving from base tokens.
- `FlareOptionList.LeadingOptionCount` lets an option row supplied by the header count in `aria-posinset` and `aria-setsize`; `FlareChipStrip.RemoveLabel` is now a format where `{0}` is the chip label and the default uses the localized "Remove {0}".
- `FlareFloatingActionMenuItem.AriaLabel`: an accessible name for a speed-dial action whose button carries only an icon; it falls back to `Label` when unset.
- `FlareDataGrid` opt-in leading row-header column: `RowHeaderTemplate` receives each row's item and logical position as `DataGridRowHeader<TItem>` (`Item`, zero-based `Index` and one-based `Ordinal`), with `RowHeaderTitle`, `RowHeaderWidth` and `RowHeaderFrozen` for its header and sticky placement. Row headers are real `<th scope="row">` cells outside the data columns: they follow sorting, filtering, paging, virtualization, `ItemsProvider` and `InfiniteScroll` by logical order rather than the DOM, are not part of cell selection, clipboard copy or export, and keep 0/1/N rows, grouped data rows and dense or regular grids working. In grouped mode only data rows are numbered; infinite scroll numbers loaded rows without assuming an unknown remote total.
- `FlareTabs` supports touch reordering: with `Reorderable` a tab shows a drag grip on touch screens while the rest of the strip keeps native horizontal scrolling; mouse dragging and Alt+Arrow keyboard reordering stay unchanged.

### Changed

- FAB, extended FAB and the FAB menu follow their MD3 Expressive and Fluent UI 2 specifications: extended FAB side insets and gaps per size, a 56dp speed-dial close button and primary-container action pills; `FlareFloatingActionMenuItem` renders a button; an icon-only button's edge placement and the spinner width use tokens.
- `FlareOtpField` uses the shared field well, Filled/Outlined/Bare variants and the Xs-Xl size grid with `Typo`; the cell border width defaults to the base border width while the legacy cell metrics stay as fallbacks, and the focus ring uses the shared field focus tokens with `--flare-otp-focus-ring-width`.
- Remaining per-render work is cached: `FlareOptionList` row ids and handlers, `FlareChipStrip` remove callbacks, declarative option parsing by exact render-frame snapshot in select, multi-select and combobox, `FlareMultiSelect` ids, selected text and callbacks, derived strings, styles and fragments in `FlareField`, `FlareTextArea`, `FlareTextInput`, `FlareNumericField` and `FlareOtpField`, `FlareValidationSummary` message buffers, the `FlareButton` inner fragment, classes and style, FAB lazy ids and cached menu options and style, and the field-based positioning signature of `AnchoredLayer`; `FlarePasswordField` subscribes to validation only through its inner field and emits `PasswordInput.Root`, and OTP LINQ paths use loops.
- Field and button CSS literals moved to component tokens (listbox rows, multi-select chips, checkbox stroke, numeric stepper, slider marks, select search, tag input, timespan segments, field focus and floating-label offsets), and the OTP focus-outline width stays token-driven.
- Button and field components do less work per render: a non-immediate text or numeric field no longer registers input, focus, blur or key listeners it does not use (and an immediate field publishes once on blur, not twice); select, multi-select, combobox and tag-field policies reuse stable delegates and skip regrouping/refiltering when their parameters did not change; `FlareChoiceGroup`, `FlareToggleGroup`, `FlareFieldBase`, `FlareTimeSpanPicker`, `FlareSlider` and `FlareIconButton` stop rebuilding contexts, validation lookups, geometry lists or LINQ buffers on every render. Tag-field local suggestions are rebuilt only when the suggestions or tags move.
- Every field-family control now forwards `Required` to the shared chrome, so the required indicator renders beside its label (including a floating label), not only on the OTP field.
- `FlareFieldBase` caches its first validation message and helper/error ids per validation change, so a form validation event re-renders only fields whose displayed error changed.
- `FlareDataGrid` virtual row window adapts to scroll speed and render latency: at rest or slow scrolling the in-memory scroll window holds `OverscanCount` rows around the visible area, and it only widens while fast scrolling needs a cushion wide enough to keep the viewport covered until the next render arrives; rows of different heights hold a wider guard band driven by the slow-decaying latency peak so a fast fling stays covered under load. The compact resting window renders far fewer rows and removes long main-thread frames during a fast fling while keeping the scroll height stable. The uniform-height margin caps the latency term so an extreme render stall cannot expand one window to most of the list.
- `FlareDataGrid` boolean cells paint their check icon with the cell's `::before` pseudo-element (the icon size, state classes and tokens are unchanged), and a plain column header no longer wraps its label in a flex content wrapper. A 100-column row renders 101 DOM elements instead of 121 and the header 202 instead of 302; the boolean cell keeps its accessible name through `aria-label`.
- Internal code cleanup: unused private members were removed and oversized source files were split by responsibility (theme token classes, Razor code-behind, CSS and JavaScript modules), with no change to the public API or behavior.

### Fixed

- `FlareButton` fixes: render-tree sequence ranges are isolated per branch so toggling `Loading` does not reuse the spinner and leading-icon DOM nodes; an icon-only button keeps its square footprint and ignores `LoadingText` while loading (the spinner still renders and `LoadingTemplate` still replaces it); component-owned attributes (`class`, `style`, `disabled`, `href`, `type`, `role`, `aria-disabled`, `aria-busy`, `tabindex`, `target`, `rel`) in an explicit `AdditionalAttributes` dictionary no longer override the rendered values, while unmatched attributes still pass through and `Class`/`Style`/`Disabled` parameters combine as before.
- Chip remove buttons in `FlareMultiSelect` and `FlareTagField` name the item they remove ("Remove Berlin"), have a 24px hit target and a visible focus ring; the multi-select select-all row is a valid listbox option using `aria-selected` with `aria-posinset`/`aria-setsize` and a partial-state name, and regular options include it in their ARIA position and set size.
- Gallery demos cover anchored FAB positions, advanced menu button features, split-button links, placement and labelling, button tooltip and foreground colours, and button-group overflow options in English and Russian.
- Button and field audit fixes: checkbox, radio group, switch and slider follow a replaced cascaded `EditContext`; disabled or loading `FlareMenuButton` and a disabled split-button trigger no longer open their menu; an anchored speed-dial FAB stays fixed to the viewport, closes on outside click or focus loss and keeps `Style` on its root; a labelled toggle-group segment drops the theme button minimum width; an uncontrolled `FlareToggleGroup` keeps its selection across a parent render; MD3 Expressive outlined selected buttons keep their selected fill on hover.
- Field edge cases: `HelperTextOnFocus` no longer emits a dangling `aria-describedby`, `FlareMaskedField` uses a consumer-supplied input id in its label and validation link, `FlareOtpField` tolerates values cleared to null and notifies the form on `ClearAsync`, `FlareTimeSpanPicker` emits its root class, honors `Required` and `Typo`, and toggles a negative sign at zero, `FlareSlider` wheel steps snap to the configured grid without floating-point noise, `FlareNumericField` debounce ignores stale commits after a cancel, and a choice card's own radio attributes cannot be overridden by unmatched attributes.
- Select and combobox fixes: searchable select, multi-select and combobox clear the query on dismiss, Escape, clear or commit so reopening shows the full list; typing a separator in `FlareTagField` commits the typed text instead of the highlighted suggestion, selecting a suggestion closes the list, and a non-string custom value without a factory is rejected rather than converted to `default(T)`; `FlareCombobox` and `FlareTagField` filter owned attributes out of `InputAttributes`; `Enter` in a value-type select or combobox commits only an actually highlighted option.
- RTL and token fixes: input adornment padding and the character counter use logical properties, the radio-group legend and listbox check mark mirror in RTL, OTP disabled cells use the theme opacity token, the checkbox custom icon scales with the checkbox size, and the switch CSS has one icon selector with a token-sized glyph.
- `FlareDataGrid` frozen columns keep their sticky offsets after a column is resized: the width re-render no longer leaves the resized header without its `left` offset, so frozen headers, a frozen row header and the frozen body cells stay aligned.
- Masked date and time pickers keep fast typing intact: the caret read for a keystroke uses the selection recorded when the input event fired, and a delayed caret restore skips a control that has already taken a newer edit, so rapid digits no longer overwrite text or move the caret to the wrong segment.
- `FlareQueryBuilder` nested condition groups inherit all custom and localized captions (`AndLabel`, `OrLabel`, `AddConditionLabel`, `AddGroupLabel`, `RemoveLabel`, `ValueHint`, `ValuesHint`, `RelativeLabel`) from the parent editor.

## [0.76.1] - 2026-12-31

### Fixed

- `FlareGantt` keeps the header and all panes of the resizable pane layout horizontally in step after programmatic scrolling: `ScrollTo` (including its retry once the axis is measured), the scroll shift when an `Endless` axis grows on the left, and repeated calls now broadcast the clamped position to the header and every pane instead of moving only the first pane.
- `FlareSplitter` responds only inside its own gutter: a transparent 24px hit area used to extend beyond a narrow gutter (8px in most themes) and sat over the neighbouring pane, so hovering or pressing a scroll bar next to a splitter highlighted the splitter and showed its resize cursor. The handle itself is the pointer target (`--flare-splitter-gutter-size`), and on coarse pointers it still grows to `--flare-touch-target-min`.

## [0.76.0] - 2026-12-29

### Added

- `ButtonTokens.DefaultHoverBorderColor`, `DefaultPressedBorderColor`, `OutlinedHoverBorderColor` and `OutlinedPressedBorderColor` (`--flare-btn-default-hover-border-color`, `--flare-btn-default-pressed-border-color`, `--flare-btn-outlined-hover-border-color`, `--flare-btn-outlined-pressed-border-color`): the border colour of an ordinary or outlined button while it is hovered or pressed. Each defaults to the button's resting border; Fluent UI 2 assigns its neutral hover and pressed strokes (unchanged look in every palette and mode), and a theme derived from it that repaints the ordinary button keeps its own border by naming these tokens.
- `FlareGantt.Refresh()` and `FlareGanttPanel.Refresh()` rebuild the row layout on demand: call them after mutating item or row objects in place, or when a projection callback now returns another result for the same data. A new collection instance, a replaced element or a changed parameter rebuilds the layout on its own.
- `FlareGantt` can lay its panels out as resizable panes sharing a definite height: `Height` gives the chart viewport a CSS height, `ResizablePanels` gives every panel its own vertical scrollport sharing the horizontal scroll and time axis, and `PanelSizes` / `PanelSizesChanged` carry the height shares (fractions keyed by the panel's new `PanelKey`, equal by default, two-way bindable). A vertical `FlareSplitter` between adjacent panels resizes both neighbours by pointer or keyboard inside their per-panel `MinHeight` / `MaxHeight` (pixels; default minimum two rows); panels can be added or removed while the chart runs. Horizontal scrolling (including Alt+wheel), the header and the sticky row-header column stay synchronized across panes, and each virtualized panel draws its own window. New tokens `GanttTokens.PanelSplitterSize`, `PanelSplitterColor` and `PanelSplitterHoverColor` (`--flare-gantt-panel-splitter-*`) style the panel separator and default to the shared splitter tokens. The Gallery's two-dimensional Gantt demo uses the pane layout.
- `FlareSplitter.NextMinSize` and `NextMaxSize`: optional separate pixel bounds for the next (right/bottom) neighbour in the sibling layout, so a separator can honour a different minimum and maximum on each side; when the bounds cannot meet, the symmetrical rule still applies. The accessible range follows layout changes as the neighbours are resized outside a gesture.

### Changed

- `FlareGanttPanel` keeps its row layout across re-renders that change nothing: a parent re-render (a drag preview, a page state update) with the same parameters, data and axis geometry no longer rebuilds every row and bar. Row and bar objects, lists, item buckets and the drawn window are reused; an unchanged viewport keeps its routed links; the window edge is found by binary search; `ItemSegments` keeps the returned collection as is instead of copying it; selection and scrolling re-render without rebuilding the layout. In the component test host a repeated render of 2000 tasks allocates about 0.3-0.4 MB instead of about 2.7 MB, and a rebuild on changed data about 0.4 MB instead of about 2.7 MB.

### Fixed

- `FlareDataGrid` keeps its rows content-sized in the stacked presentation again: the row and header height tokens (`DataGrid.RowHeight`, `HeaderHeight` and their dense pair) now apply only to the table presentation. A stacked record is a block box, so the fixed height a theme token gave it clipped the card and let the cells overlap the next one, and the control bar took the header token's fixed height; stacked records and their control bar now size to their content in every theme, regular and dense.
- `FlareButton`'s ordinary (default) and outlined borders in Fluent UI 2 now follow the theme tokens on hover and press: a theme derived from Fluent UI 2 that repaints the ordinary button (for example as a filled primary command) keeps its own border instead of the neutral stroke, and an outlined button with an explicit `Color` keeps that colour while hovered or pressed. Fluent UI 2 itself draws the same neutral hover and pressed strokes as before.
- `FlareDataGrid` and `FlareCanvasDataGrid` cell editors keep Enter, Tab and Escape working when the page mounts a `FlareSnackbarProvider`: an overlay counts as open only when it has a rendered non-empty rectangle, is not `visibility: hidden`, and is not the snackbar status layer, so an empty snackbar host or a toast on screen no longer swallows the editor keys; listboxes, menus, dialogs and open popovers still own the keys while visible.

## [0.75.0] - 2026-12-28

### Added

- New optional package `Flare.Components.Canvas` with `FlareCanvasDataGrid`: a flat data grid drawn on a single canvas for very large data sets, with row and column virtualization, sorting, simple filter-row and header menu filtering (`FilterMode="DataGridFilterMode.Menu"`), column resizing, typed cell editing (`DataGridEditMode.Cell`), inline row and batch editing (`DataGridEditMode.Inline`, `Batch`) with the shared callbacks (`OnCellSaved`, `OnRowSaved`, `OnBatchSave` and their cancel pairs, `GetEditValues`), cell-range selection with Ctrl+A, Ctrl+C, Ctrl+Shift+C, Ctrl+V paste (`OnPaste` or `SetValue`/writable members, `SelectAllCells`, `CopyCellRangeAsync`) and boolean columns drawn as theme-styled check-box icons. Parameters, column flags and imperative sort/filter/edit methods follow the names of `FlareDataGrid` (`ColumnDefinitions`, `TableAriaLabel`, `OverscanCount`, `FilterMode`, `EditMode`, `QuickFilter`, `SortByAsync`, `FilterByAsync`, `ClearAllFiltersAsync`). Its look comes from the active theme's tokens: a hidden probe wears the real `FlareDataGrid` classes and the renderer paints the computed styles, so the theme and its `--flare-*` overrides style the canvas grid too. Register it with `AddFlareCanvas()` next to `AddFlare()` and link `_content/Flare.Components.Canvas/css/canvas-datagrid.css`. Row selection (`SelectionMode`, `SelectedItems`/`SelectedItemsChanged`, a leading pinned checkbox column with tri-state select-all, Space/Ctrl+A/Escape, `SetRowSelectedAsync`, `SetSelectionAsync`, `SelectAllAsync`, `ClearSelectionAsync`, `BeginEditSelectedAsync`), trailing frozen columns (`FrozenRight`) and CSS column widths (`px`, `rem`, `em`, `ch`, `%`, `vw`, `vh`) are included.
- The simple client-side virtual path of `FlareDataGrid` (`Virtual="true"` over an in-memory list) is back on the scroll-driven row window with measured row heights (STORY-85). Rows of different heights (wrapped text, content-sized cells, templates) keep stable positions and a stable scroll height; the window holds `OverscanCount` rows around the visible rows and shifts in blocks instead of on every row boundary; the top visible row stays anchored through height changes; empty, loading and append-only streaming updates (replacing `Items` with the previous rows kept in place plus appended rows) no longer flash the first rows or reset the scroll position. `OnVirtualWindowGeometry` reports the measured geometry to .NET and also carries the current row-height estimate.
- `FlareDataGrid` now implements `DataGridEditMode.Cell`: clicking an editable cell, pressing F2 or Enter on it, or typing a character opens an editor in that cell only, while all other cells render through the typed value path without `CellTemplate` and without always-on inputs. Enter and Tab commit (and move to the next editable cell inside the rendered row window), Escape cancels, and leaving the editor commits. `OnCellSaved` and `OnCellCancelled` receive a `DataGridCellEdit<TItem>` (row item, column key, edited text, row/column indexes) and `GetEditValues()` exposes the buffer during the callback, so rows without writable members such as array-backed result rows work through `Value`/`ValueAccessor` and the column editor seed. The new `OnCellClick` event reports `DataGridCellClick<TItem>` with row item, column, click count and modifiers through the delegated cell listener.
- `FlareDataGrid` adds `VirtualMode` (`VirtualizationMode.Auto`, `ScrollWindow`, `Virtualize`) to pick the virtualizer on the simple client-side path: `Auto` (the default) keeps the measured scroll-driven window, `Virtualize` forces the fixed-item Blazor `Virtualize` virtualizer as an escape hatch, and `ScrollWindow` forces the measured window. Grouping, banded records, row details, infinite scroll and `ItemsProvider` always use the fixed-item virtualizer; in the `Virtualize` mode the cell editor commits on Enter/Tab and stays inside the row being edited. The Gallery's Virtual Scrolling demo switches between the engines.
- `FlareCanvasDataGrid` gains parity with the DataGrid family: the same `DataGridContext<TItem>` contract (`Context`, `ActiveContext`, and `ToolbarContent`/`FooterContent` slots that cascade it), so `DataGridExport`, `DataGridColumnPicker`, `FlareDataGridPager`, `FlareDataGridQuickFilter`, `DataGridFilterBuilder` and `FlareDataGridFilterPresets` work against the canvas grid; `OnCellClick` with the shared `DataGridCellClick<TItem>` payload; semantic per-cell states (`CanvasGridColumn.CellState` and `CanvasGridCellState.Muted`/`Disabled`); two-line typed headers (`Subtitle`, `HeaderDisabled`); indexed row-number values (`IndexedValue`); column visibility and order (`HiddenColumns`, `ColumnOrder`, `ReorderableColumns` with header drag, `ToggleColumnAsync`/`SetColumnVisibleAsync`/`SetColumnOrderAsync`/`MoveColumnAsync`); paging (`PageSize`, `RowsPerPageOptions`, `GoToPageAsync`, `SetPageSizeAsync`); `GetExportData`; `SetSortsAsync`, `SetTypedFilterAsync`, `ApplyAdvancedFilter`, `ClearAdvancedFilter`, `ResetQueryAsync`, `RefreshAsync`; and `PersistStateKey` storing the same `DataGridPersistedState` shape as the DOM grid, including user-resized widths reported from the renderer. The Gallery's Canvas DataGrid page demonstrates the toolbar, typed headers, cell states and pager.

- `FlareVirtualizer<TItem>`: a reusable scroll-driven virtualizer that measures rendered item heights and follows the scroll position every frame. It renders a before spacer, a presentation wrapper per item in the window and an after spacer as siblings inside the caller's scroll container, keeps `OverscanCount` items around the visible ones, supports items of different heights, append-only item lists and an optional `[data-flare-virtual-header]` sticky header. The same engine (`FlareVirtualWindow` JS + `VirtualWindowState`) drives the `FlareDataGrid` row window too.
- `VirtualizationMode` (`Auto`, `ScrollWindow`, `Virtualize`) and a `VirtualMode` parameter on `FlareList` (`Virtual="true"`), `FlareDataTree`, `FlareOptionList` (forwarded by `FlareSelect`, `FlareMultiSelect` and `FlareCombobox`) and `FlareKanban`: `Auto` (default) and `ScrollWindow` use the measured scroll window, `Virtualize` keeps the fixed-item Blazor `Virtualize` as an escape hatch. `DataGridFilterMenu` uses the measured window directly.
- `IVirtualWindowJsService` (port in `Flare.Abstractions`, adapter in `Flare.Infrastructure`, registered by `AddFlare`) for attaching, updating and detaching the shared scroll-driven window.

### Changed

- `FlareDataGrid`'s measured row window now runs on the shared virtual window engine and `VirtualWindowState`; its DOM (`tr` spacers, `data-flare-window-*`, `thead` marked `data-flare-virtual-header`) and public `OnVirtualWindowScroll`/`OnVirtualWindowGeometry` contract are unchanged.

### Fixed

- `FlareCanvasDataGrid` keeps an open overlay editor focused when its cell or row scrolls out of view or under a frozen column: instead of hiding the editor cell (which blurred the control and committed the edit), the renderer clips it to the visible body area and scroll band, so scrolling back restores the editor with the typed text intact and no `OnCellSaved`, `OnRowSaved` or `OnBatchSave` fires.
- `FlareCanvasDataGrid` no longer paints the old text or boolean icon of a cell under an open overlay editor, so a transparent or translucent editor (`EditMode.Cell`, `Inline` or `Batch`, any typed editor) cannot reveal it; the cell keeps its theme background layers, and inline/batch rows now paint the same editing-row background as the DOM grid. The renderer masks the visible editor cells before each frame, so the mask follows opening, closing, Enter/Tab moves, scrolling and theme changes.
- Wide virtualized grids on the simple client path no longer grow the scroll height while scrolling after a late theme stylesheet or web font changes row heights, and no longer lose half a pixel per window shift from the collapsed cell border at the spacer boundary. A mass height change rescales the measured height tree and keeps the top visible row anchored; append-only data updates keep the measured heights and the rendered window.
- Appended rows in the virtual window of `FlareDataGrid` now grow the measured height tree in place and the server keeps the extended geometry total, so cell editing keeps moving through rows added by a streamed result without rebuilding the tree on every batch. Shrinking `Items` while scrolled keeps the same rendered slice clamped to the new total instead of leaving the viewport empty for a frame, resizing a column while scrolled keeps the previous top row anchored, and an empty set also forgets a legacy uniform scroll position. A first geometry report that already matches the rendered window is stored without a second render.
- The scroll-driven virtual window of `FlareDataGrid` no longer doubles a large `OverscanCount` in its guard band: the guard stays one screenful and the window re-centres with one overscan margin per side (50 overscan now renders about 119 rows instead of 219 on a 638px viewport), cutting the longest frames on 100-column grids and keeping the viewport covered during a fling.
- Cell-range selection in `FlareDataGrid` (`CellSelection`) no longer attaches two mouse handlers to every selectable cell or re-renders the whole grid for every cell entered while dragging. One delegated JS listener on the table previews the range locally, reports the final range to .NET once on mouse release, routes cell clicks and editor blur/keyboard hooks, and the server applies the same anchor, Shift and SelectAll rules as before; this removes tens of thousands of event callbacks per window render on wide grids.

### Removed

- **Breaking:** the virtual-window methods `InitVirtualWindowAsync`, `UpdateVirtualWindowItemSizeAsync` and `DisposeVirtualWindowAsync` were removed from `IDataGridJsService`; use `IVirtualWindowJsService` instead. The JavaScript `FlareDataGrid.initVirtualWindow`/`updateVirtualWindowItemSize`/`disposeVirtualWindow` helpers were replaced by `FlareVirtualWindow`.
- **Breaking:** virtualization parameters are named consistently across components: `FlareOptionList.Virtualize` is now `Virtual`, `VirtualizeThreshold` is now `VirtualThreshold` (also on `FlareSelect`, `FlareMultiSelect` and `FlareCombobox`), `FlareGantt.Virtualize` and `FlareSchedulerTimeline.Virtualize` are now `Virtual`, and `FlareKanban.VirtualItemSize` is now `ItemSize`.
- **Breaking:** `DataGridVirtualizationMode` is replaced by the shared `VirtualizationMode` on `FlareDataGrid.VirtualMode`; `FlareDataGrid.VirtualItemSize` is now `ItemSize` (same nullable type and behavior); `DataGridConfigResolver.ResolveVirtualItemSize` is now `ResolveItemSize`.

### Notes

- The measured scroll window covers client-side `Items` lists. `FlareDataGrid` grouping, banded records, row details, infinite scroll and `ItemsProvider`, and the Gantt/Scheduler timelines keep their existing virtualizers.

## [0.74.3] - 2026-12-26

### Changed

- The simple client-side virtual path of `FlareDataGrid` (`Virtual="true"` over a plain item list) is back on Blazor's `Virtualize` with a fixed `ItemSize`; the scroll-driven measured-height virtual window introduced in 0.74.0 is removed from the release and continues on a separate branch until it is stabilized and covered with tests (TASK-1366). The public `OnVirtualWindowGeometry`, `OnVirtualWindowScroll` and `IDataGridJsService` virtual-window methods are removed with it.

## [0.74.2] - 2026-12-26

### Fixed

- The scroll-driven virtual window of `FlareDataGrid` (client-side `Virtual="true"`) now measures every row instead of re-sizing all spacer rows from the average height of the current window, so rows of different heights (wrapped text, content-sized cells, cell templates) scroll smoothly without the visible rows jumping, the window moving back, or the scroll height changing on every scroll step. JS reports the exact row range and spacer heights to .NET through `OnVirtualWindowGeometry` and keeps the top visible row anchored when row heights change.

## [0.74.1] - 2026-12-25

### Added

- `FlareLikeC4` nodes can be dragged on the map with Flare's shared drag-and-drop: grabbing a node by its header moves it, a container moves its contents, routed edges and the scene bounds follow, and moved positions survive view, flow and focus changes until the model changes. The viewer exposes the gesture through `FlareDragContext` and `FlareDropZone`, and `ILikeC4JsView.DragDeltaAsync` reports the pointer travel in scene coordinates.

### Fixed

- Changing the static view in `FlareLikeC4` while a dynamic view (flow) is active now clears the flow and shows the selected view instead of leaving the flow scene in place.
- The `FlareLikeC4` flow selector now shows its "No flow" null option when no flow is active instead of an empty field.
- The flow edge animation now advances a whole number of dash periods per cycle, so the dashed path and its arrow no longer twitch when the animation loops.

## [0.74.0] - 2026-12-25

### Added

- `Flare.Components.LikeC4` adds the LikeC4 architecture viewer as a separate package: `FlareLikeC4` parses the LikeC4 DSL (`specification`, `model`, `views`, dynamic views) through `LikeC4Parser` or accepts a `LikeC4Model`, lays out the map hierarchically with flow, focus, tag, zoom-level and aggregated container-edge projections, and renders pan/zoom, views, flows, legend and a details panel over semantic theme tokens. Every visual value is exposed through `LikeC4Tokens`, style hints arrive as data attributes over semantic roles, strings are localized in English and Russian through `LikeC4Strings`, and `AddFlareLikeC4()` registers the typed JS interop.
- `FlareTreeView.Size` (`FlareSize?`) selects the tree's row typography and padding through the shared size scale, like `FlareDataGrid.Size`: null resolves the nearest `FlareSizeScope`, `Md` names the default step without changing it, and `Xs`..`Xl` remap the row tokens to per-size roles. `TreeTokens` gains the active row typography and padding tokens, per-size `RowTypography*` roles and padding tokens, and `IconColor`; the `flare-tree-view--size-*` classes apply them so a theme can configure compact tree typography without consumer CSS overrides.
- `FlareList.Size` (`FlareSize?`) selects the item typography and padding the same way; `ListTokens` gains the active label weight, line box and letter spacing, per-size `ItemTypography*` roles and padding tokens, and the `flare-list--size-*` classes apply them. `Dense` keeps its compact padding and row heights alongside the size step.
- `DockTokens` gains state tokens for the dock workspace: `CaptionBg` and `CaptionColor` (`--flare-dock-caption-bg`, `--flare-dock-caption-color`) style a group caption at rest, `CaptionActiveBg` and `CaptionActiveColor` style it while its group holds focus or is shown as an overlay, and `OverlayBg` and `OverlayShadow` (`--flare-dock-overlay-bg`, `--flare-dock-overlay-shadow`) style a pane shown as an overlay. The defaults keep the current neutral look, and the active pair defaults to the rest pair so a theme can set only the rest colors and style both states.
- `DockGroupTabs.IconSize` sets the icon size of one group's tab strip without affecting other groups; left unset, the strip uses the theme's shared tab icon size.
- `SettingsTokens` (`--flare-settings-navigation-bg`, `--flare-settings-navigation-color`, `--flare-settings-navigation-border`) style the `FlareSettings` navigation panel's background, text color and inline-end border; the defaults keep it transparent, inherited and borderless. The settings page content now renders inside a full-height flex column, so a page whose root grows fills the remaining document height without consumer CSS.
- `FlareColorPicker` gains `FullWidth`, `Typo`, `Mono` and `HideLabel`. `FullWidth` fills the container and stretches the trigger with its value aligned to the inline start (classes `flare-colorpicker--full` and the button's full-width modifier); `Typo` applies a type-scale role to the trigger value; `Mono` renders the value in the monospace font (`flare-colorpicker--mono`); `HideLabel` keeps the label for assistive technology while hiding it visually.
- `DockItem.AccentColor` draws an accent stripe for the item's active tab along the outer edge of the tab strip, independent of the label template; tabs without a color draw none. `DockTokens.TabAccentSize` (`--flare-dock-tab-accent-size`) sets the stripe thickness and defaults to the theme's active tab indicator thickness.
- `FlarePropertyGrid` gains `Size` (`FlareSize?`) and `NameColumnWidth`: the size step selects the rows' typography and padding and passes the step to the controls inside, while `NameColumnWidth` sets the name column track. `PropGridTokens` exposes the property sheet's visual values (root surface and frame, title, row borders, padding and colors, name column width, row minimum height, and per-size row typography and padding) with defaults matching the previous look.
- `FlareTypedColumn<TItem, TValue>` adds a typed value column to `FlareDataGrid`: its `Field` returns the column's own type, so sorting compares it with the default comparer and filtering compares native values without boxing or formatting every row to text. `FlareColumn` and `FlareTypedColumn` share the column parameters through `FlareColumnBase<TItem>`, and `DataGridPipeline` and `DataGridColumnStrategies<TItem>` accept typed accessors through `ColumnValues` and `DataGridColumnValue.For`; custom `SortComparison` and `FilterFunc` still take precedence. The untyped path no longer formats the cell value for number and date comparisons that do not need text, and `In`/`NotIn` no longer allocate per row.
- `DataGridColumn<TItem>` gains `ValueAccessor` (`IDataGridColumnValue<TItem>?`) for typed sorting and filtering of columns supplied as data (`ColumnDefinitions`), created with `DataGridColumnValue.For<TItem, TValue>`; when `Value` is also set it stays the display text, and when it is omitted cells, editing and exports read through the accessor. `IDataGridColumnValue<TItem>.GetValue` exposes the display value of a typed accessor.

### Changed

- The tab panels' block padding at Top and Bottom placement now comes from `TabsTokens.PanelPaddingBlock` (`--flare-tabs-panel-padding-block`), defaulting to the same 16px, so a theme can adjust or remove the gap between the tab bar and the panels without CSS overrides.
- Tree rows and list items now take weight, line-height and letter spacing from the complete BodyLarge role at the default step; previously only font family and size were set and the rest inherited.
- The simple client-side virtual path of `FlareDataGrid` (no grouping, infinite scroll, provider, banded composite or row detail) now renders its rows through a scroll-driven window that shifts with the scroll position and replenishes the overscan above and below, so fast scrolling no longer exposes empty spacer rows. Grouped, infinite-scroll, provider, banded-composite and row-detail modes keep Blazor's `Virtualize`.
- The scroll-driven virtual window of `FlareDataGrid` now starts from an estimated visible range instead of a fixed 200 rows - the declared `Height` when it is a plain length, otherwise an 800px viewport estimate, divided by the theme row height - and renders overscan only on the sides that exist at the current scroll position, so the first paint of a wide grid no longer puts thousands of off-screen cells into the DOM. The spacer rows still hold the full scroll extent.
- The `FlareDataGrid` quick filter now reads typed columns through `IDataGridColumnValue<TItem>.ContainsText`, comparing string columns directly instead of formatting every cell, and columns projected from `FlareTypedColumn` carry only a typed accessor (`Value` is null) while `Value` on a definition still wins as the searchable display text.

### Fixed

- `SortComparison` and `FilterFunc` set on a field inside a composite `FlareColumn` now apply when that field is sorted or filtered in the banded composite header, instead of being ignored.
- Typing or selecting text in a filter menu field inside a reorderable `FlareDataGrid` header no longer starts a column drag: the shared drag-and-drop gesture ignores presses on interactive controls inside a draggable item and on an explicit `data-flare-drag-ignore` subtree, while header drag and every existing drag handle keep working.
- A `FlareTreeItem` icon given an explicit `FlareIcon.Color` (role or custom) keeps that color in every state; only an icon without its own color uses the tree's `IconColor` or the selected-row color.
- A closed `FlareColorPicker` now re-renders when a visual parameter such as its class, variant, size, typography or new trigger options changes.
- `FlarePropertyGrid` and `FlarePropertyGridItem` now apply the caller's `Class` to their root element, and the item applies its `Style` as well.
- A virtualized `FlareDataGrid` now takes its default row-height estimate from the theme - the row-height token for the active size and `Dense` state, and for content-sized `Xs`/`Sm` rows the table cell line-height, vertical padding and border tokens (with a 10-row default overscan when dense) - instead of a fixed 48px, so dense and themed grids render the right number of rows and scroll extent over large sets. An explicit `VirtualItemSize` still overrides the estimate.

## [0.73.8] - 2026-12-22

### Added

- `DialogTokens.ContentActionsGap` (`--flare-dialog-content-actions-gap`) sets the space below the dialog content when an actions area is rendered. It defaults to zero so the actions area's own padding keeps owning the gap; a theme can add breathing room between the content and the footer without changing the standalone content padding.

### Fixed

- Menu items reserve one leading slot whether they carry a check, an icon or neither, including submenu triggers, so labels line up across plain, icon, submenu and checkable rows and do not shift when a checkable item's state changes. A checked item shows the check in that slot instead of beside its icon.

## [0.73.7] - 2026-12-22

### Added

- `TabsTokens.HoverIndicatorColor` (`--flare-tabs-hover-indicator-color`) sets the color of the `TextIndicator` line under an inactive tab on hover. It defaults to `IndicatorColor`, so a theme can use a quieter preview without changing the selected tab's indicator.
- `DialogTokens.MinHeight` (`--flare-dialog-min-height`) sets the dialog panel's minimum height. It defaults to `auto` (no imposed floor), so existing themes keep compiling; the Material Design 3, Material Design 2 and Fluent UI 2 themes set it to `10rem`.

### Fixed

- A `BarOnly` `FlareTabs` with a negative `ActiveIndex` starts without a selected tab, keeps the first enabled tab as the keyboard tab stop, and closing a tab no longer selects another one.
- `TextIndicator` tabs use `HoverIndicatorColor` for the inactive hover line, keep their own outer-edge line and active fill in every placement (no second border on bottom or vertical bars), and the Fluent UI 2 and Visual Studio default tab styles no longer restyle them.
- A dialog opens at its minimum height, and pressing the resize handle pins the rendered box before lifting the size caps, so a `width: 100%` dialog no longer stretches to the viewport; panels that keep their caps, such as popovers and filter menus, stay content-sized until dragged.
- Collapsed `FlareDockWorkspace` rails lay out their `TextIndicator` tab set with the shared tab geometry: the icon stacks above a vertical label and the bar fills the rail.

## [0.73.6] - 2026-12-22

### Added

- `DialogTokens` covers the dialog's section layout and actions area: `HeaderPadding`, `ContentPadding`, `IconPadding`, `DividerMargin`, `HeaderGap`, `CloseInset`, `ActionsPaddingBlock`, `ActionsPaddingInline`, `ActionsGap`, `ActionsBg` and `ActionsBorder` (`--flare-dialog-*`). Padding, gaps and the close inset default to the existing spacing steps; `ActionsBg` is `transparent` (no fill, so the panel shows through and a gradient works), and `ActionsBorder` is a border shorthand with zero width, so the dialog keeps its look until a theme opts into a footer surface or rule.
- A dialog with an actions area carries the `flare-dialog--has-actions` class: the content drops its bottom padding so the actions area owns the gap above the buttons, and on a bottom sheet the actions area carries the safe-area inset so its background and rule reach the bottom edge. Default spacing stays as before.

## [0.73.5] - 2026-12-22

### Changed

- `FlareToolbar` group reordering uses the shared Flare drag-and-drop model instead of native HTML5 drag events, so it works with touch as well; `Reorderable`, `ShowReorderHandles`, `Disabled`, `GroupOrder`, `GroupOrderChanged` and the earlier/later menu items are unchanged.
- `FlareTabs` tab reordering (`Reorderable`) uses the shared Flare drag-and-drop model instead of native HTML5 drag events: a tab drags from its tab button with a pointer or touch, disabled tabs stay fixed in the order, and controlled `TabOrder` with Alt+Arrow reordering is unchanged.
- Removed the unused document drag bridge from `flare-ide.js`: `registerDocumentDragSource`, `takeDroppedDocument` and the `data-flare-doc-key`/`data-flare-ide-dock-scope` contract were left behind by the removed `FlareDocumentTabs` and `FlareIdeLayout` components.

### Fixed

- Controls nested inside a draggable item keep Space for themselves when the drag context does not enable keyboard reordering (`KeyboardReorder="false"`), so typing a space in a toolbar search field or pressing Space on a button no longer triggers drag handling.
- Detecting whether a drop zone lays its items out in a row skips hidden items such as folded tabs instead of measuring them as zero-size first items.

## [0.73.4] - 2026-12-22

### Added

- `IdeTokens` has `ToolbarGroupPadding`, `ToolbarGroupBorderWidth`, `ToolbarIconSize` and `ToolbarIconButtonSize` (`--flare-ide-toolbar-group-padding`, `--flare-ide-toolbar-group-border-width`, `--flare-ide-toolbar-icon-size`, `--flare-ide-toolbar-icon-button-size`). A toolbar group's padding and border width and an XS icon-only toolbar button's glyph and button size can now be themed; the defaults come from the IDE border width and spacing step and the XS icon-only button tokens. The narrow and wide XS icon-only toolbar buttons follow the glyph size too.

### Changed

- The border of a toolbar group uses `--flare-ide-toolbar-edge-color` with the outline variant as the fallback, the same hook hosts could already set for their own chrome.

### Fixed

- A `FlareDataGrid` re-render caused by its own state no longer re-executes the caller's `Columns` and `Grouping` descriptor fragments; the descriptors render once per external parameter set, so fresh delegates are not fed back into the grid.

## [0.73.3] - 2026-12-18

### Fixed

- A `FlareDataGrid` column order restored from `PersistStateKey` keeps a column added after the order was stored at its declared place before the following column instead of moving it to the end; an explicit `ColumnOrder` or `SetColumnOrderAsync` still keeps unlisted columns at the end. Columns that share a key are no longer dropped when an order lists that key.

## [0.73.2] - 2026-12-17

### Added

- `FlareDataGrid` can select all loaded filtered cells with Ctrl+A and copy a range with column titles using Ctrl+Shift+C. Ctrl+C still copies without titles. Grid select, copy, and paste shortcuts work across keyboard layouts and leave text editors alone.
- When supported, `FlareDataGrid` copies an HTML table alongside the unchanged tab-separated text so editors can paste it as a table.

## [0.73.1] - 2026-12-16

### Added

- `FlareDockWorkspace` closes a closable tab on a middle click when the press and release land on the same tab, honoring `CanClose` and `CanRequest`, and suppresses the browser's middle-click autoscroll over dock tabs.

## [0.73.0] - 2026-12-16

### Added

- `FlarePropertyGridItem` accepts `NameContent` to render styled markup in the property name cell while `Name` remains the tooltip text.

### Changed

- Drag hit testing passes through only an element marked with `data-flare-drag-through`; the dock auto-hide dismissal backdrop carries it, while every other overlay (including native dialogs) blocks a drop.

### Fixed

- Drag hit testing finds an enclosing drop zone when the nested zone under the pointer belongs to another drag group, and an item inside that nested foreign zone counts as the outer zone's background rather than one of its items.
- A foreign nested zone inside an outer drop item still targets that outer item, while a foreign zone inside the dragged item is a no-op.
- A drop zone refused for the current drag (`CanDrop`, `Accepts`, `RefusedTargets`) stops the hit test instead of falling through to its enclosing zone.
- A drop reaches the canvas under an auto-hide dock overlay dismissal backdrop instead of being swallowed by it.

## [0.72.0] - 2026-12-15

### Added

- `FlareDockWorkspace` tab context menu can be customized: set `UseTabContextMenu` to move tab actions from the strips into a menu opened from a tab with right-click, the context-menu key or Shift+F10, and supply `TabContextMenuTemplate` to replace the menu entries with host content. The template receives a `DockTabContext` with the tab key and item, its group, `CanClose`/`CanSplit` and the workspace's `CloseAsync` and `SplitAsync(DockAxis)` actions.
- A `FlareTreeView` can supply drag sources to an enclosing `FlareDragContext`: `ExternalDrag` attaches items with non-null `ItemData` to the nearest enclosing context, and `ExternalDragGroup` selects the nearest enclosing context declaring that group. In this mode the tree renders no drag context or drop zones of its own; pointer drag works as before and, when the context's `KeyboardReorder` is on, a focused item joins its keyboard gesture with Alt+ArrowUp/Alt+ArrowDown to pick up, arrows to move, Space to drop and Escape to cancel.
- `FlareDropEventArgs<TPayload>` reports `ClientX` and `ClientY`, the pointer's viewport position at the drop; both are null for a keyboard move.
- The Fluent UI SVG icon catalog now includes the size-20-only `PlugConnectedAdd` and `PlugConnectedCheckmark` icons, and the Regular (2585) and Filled (2621) catalogs are refreshed from package 5.1.0 without removing existing icons.

### Changed

- A dock tab can start a drag from anywhere on the tab, not only from its icon or grip.
- `FlareDockWorkspace` marks the dock group that currently contains focus with `data-flare-dock-focused` on its caption, tabs and pane, so hosts can style the focused group without custom JS.
- Nested drag contexts resolve a group against the nearest enclosing context that declares it; a nested context with the same group shadows the outer one. `FlareDraggable` and `FlareDropZone` groups follow the same rule and fall back to the nearest context when no enclosing context declares the group.
- `FlareTreeView` drag parameters (`ExternalDrag`, `ExternalDragGroup`, `Draggable`, `ItemData`) and `FlareDragContext.Group` now take effect when they change after the first render, and an external tree item is only rendered as draggable when an enclosing context actually owns it.

### Fixed

- Pointer drops report the pointer position from the pointerup event rather than the last pointermove.
- A tree in external drag mode updates its source group and payload when parameters change instead of keeping a stale registration.

## [0.71.0] - 2026-12-14

### Added

- A `FlareDataGrid` column the user resizes keeps that width in the grid's persisted state (`DataGridPersistedState.ColumnWidths`) and gets it back on the next load, together with the persisted order and hidden columns. Pointer and keyboard resizes are both stored.
- Double-clicking a `FlareDataGrid` column resize handle clears the user's width and returns the column to its declared width.
- `FlareTextArea` has a `FillHeight` mode: the field spends the height its parent gives it, the well and the textarea stretch to the bottom and the text scrolls inside; `AutoGrow`, `MaxLines`, `MaxHeight` and `Resize` step aside.
- `FlareLazy` renders its content immediately under static SSR (no interactive render mode) instead of leaving the placeholder forever, and keeps its lazy behaviour in interactive apps and during their prerender.

### Changed

- `IDataGridJsService.InitResizeHandlesAsync` now takes a `DotNetObjectReference` so a resized column can report its key and width to the grid.

### Fixed

- A grid whose columns come from `ColumnDefinitions` now gets its column resize handles and frozen-column offsets wired up; both checks looked only at declarative `FlareColumn` children.
- A press on a `FlareDataGrid` column resize handle no longer also starts a column-reorder drag in a grid that has `ReorderableColumns` on.
- A grid with persisted state follows an explicit `PageSize` change made after load instead of keeping the restored size.
- `FlareDrawer`, the `FlareLayout` drawer scrim and `FlareOverlay` now open in the browser's top layer, so an ancestor with containment (a lazy wrapper, a query container, a transform) no longer clips the scrim or confines the panel.

## [0.70.0] - 2026-12-13

### Changed

- `FlareDataGrid` keeps its column projection, data pipeline, paged window, table width, header classes and grouped lines between renders instead of rebuilding them, and computes Sum/Average/Min/Max aggregates in one pass. It reads `Items` again when the collection reference or its `Count` changes; a list edited in place without a count change is not re-read, so give the grid a new list after such an edit.
- `FlareSelect`, `FlareMultiSelect` and `FlareCombobox` keep the options parsed from their child content and the source list last handed to the engine; a new child-content fragment or a new source list reference is what makes them rebuild. Selection and highlight no longer repaint when the value did not change, and moving the pointer inside one option no longer raises a highlight on every pixel.
- `FlareDockWorkspace` rebuilds its layout only when `Layout`, `Items` or a layout-related delegate changes, a splitter drag no longer re-runs the dock's JS layout work on every pointer move, and dock headers are no longer re-observed on every sync. A layout edited in place must be replaced with a new object for the dock to re-read it.
- Tab overflow is measured again only when the strip content or the active tab changes, so a re-render no longer re-applies the fold. The `FlareGantt` axis is rebuilt only when `Range`, `Scale` or the culture changes, and its visible ticks, non-working spans and captions are filtered once per drawn window and data change instead of on every render; `Regions` and `Markers` are reference data, so replace the collection after an in-place edit.
- `FlareIcon` and `FlareIconView` reuse their render fragment and merged descriptor between renders. The splitter, resizable container and overlay build their inline styles without a list, the submenu trigger keeps its class while its state does not change, and the meter builds its accessible label together with its segment snapshot.

### Fixed

- Turning `Virtualize` off on a running `FlareGantt` now draws the whole axis again instead of keeping the last virtualized window.

## [0.69.0] - 2026-12-13

### Added

- The default tab is themeable without app CSS: `TabsTokens.TabRadius` sets its corner radius (`Shape.Small` by default) and `TabsTokens.ActiveBg` paints the selected tab (`TrackBg` by default), and the default underline reads `IndicatorColor`/`IndicatorThickness` instead of a hardcoded primary. A theme can square the tabs, fill the selected one with the document surface and hide the line; Flare's bundled themes keep their current look.
- `TabsVariant.TextIndicator` adds a text-like tab drawn with a single line on the strip's outer edge - neutral at rest, the accent colour on hover and while selected, with no state wash. The IDE stylesheet places that line on the edge of a collapsed dock rail, so a rail and its pane can carry the same tabs.
- `FlareCaptionButton` renders a built-in Flare glyph chosen by `CaptionButtonKind` (`Minimize`, `Maximize`, `Restore`, `Close` in `FlareIcons`) when the caller passes neither `Icon` nor `ChildContent`. `Icon` still accepts any provider and `ChildContent` still wins, so the IDE package no longer needs an icon package for its window chrome.
- The splitter grip gets a hover colour of its own: `SplitterTokens.GripHoverColor` defaults to `GripColor`, so existing themes do not change, and `:hover`/`:focus-visible` paint only the grip bar instead of the whole gutter; the pressed and dragged state keeps `GripPressedColor`. `FlareSplitter.GripHoverColor` sets it for one instance.
- An unpinned side or bottom dock panel can be resized: an open overlay now carries a splitter on its edge, follows the pointer while dragged, and applies a clamped fraction; the start panel drags in the ordinary direction and end/bottom panels in the reversed one. Collapsed rails and pinned panels keep their previous behaviour.

### Fixed

- A dock group whose left or right tab strip is hidden no longer offsets its body by the strip's size, so the pane starts at the group origin.
- A menu activator keeps its hover state layer while its menu is open instead of losing it when the pointer leaves the button.

## [0.68.0] - 2026-12-12

### Added

- A shared size context: `FlareSizeScope` passes one `Size` step to every control under it without rendering an element, and `FlareForm`, `FlareTable`, `FlareDataGrid`, `FlareToolbar`, `FlareButtonGroup` and `FlareToggleGroup` take a nullable `Size` and re-publish it. A control resolves the nearest group size, its own explicit size, the nearest scope and then its default, so one `Size` on a container sizes the whole screen; the component conventions document the order.
- The Xs..Xl ladder is one height across the library: a button beside a field of the same step stands level, and fields, selectors, buttons, display controls and their chrome take their measurements from the step. `Xs` may be below 24px; use `Sm` and above for touch.
- `FlareTable` and `FlareDataGrid` take the step for density and typography: `Md` keeps the current look, `Xs`/`Sm` compact the cells, headers and caption, `Lg`/`Xl` enlarge them, and `Dense` stays independent and overrides padding. The per-size cell, header, group-label and footer padding and type live in `TableTokens` and are shared by both components.
- `TableRowState` gives a row a semantic status: `None`, `Deleted`, `Error`, `Warning`, `Info`, `Success` and `Muted`. `FlareDataGrid.RowStateFunc` and `FlareTable.RowStateFunc` return it per item, `FlareTableRow.State` sets it on a caller-owned row, and the row-state tokens paint a tint, text and icon color and, for `Deleted`, the theme's decoration. `RowClassFunc` and `RowStyleFunc` still apply, and a localized hidden label announces the state.
- The row-state tokens `RowState<State>Color`, `RowState<State>Tint` and `RowStateDeletedDecoration` default to the existing semantic roles - error for `Deleted`/`Error`, warning, info, success and on-surface-variant for `Muted` - with 8% tints; `RowStateDeletedDecoration` defaults to `none` and the in-box themes set `line-through`, so a theme overrides the set without changing the palette.
- Table group headings take their own `GroupLabel*` typography role, defaulting to the header tokens, so a theme can style a group label apart from a column heading.
- `Palette.Tokens`, `Palette.DarkTokens` and `Palette.HighContrastTokens` let a palette override a theme's own color tokens per mode. A theme's private color now defaults to a palette role, so any theme works with any palette without a manual override; the built-in palettes of Fluent UI 2, Aero, Liquid Glass and Visual Studio carry their exact design-language values.
- `TableTokens.ContainerRadius` sets the corner radius of the scroll container shared by `FlareTable` and `FlareDataGrid`. It defaults to the theme's medium shape, so a consumer theme can square both containers without overriding an internal class.

### Changed

- Fluent UI 2, Aero, Liquid Glass and Visual Studio no longer keep their palette-facing colors in the theme's design tokens: those exact values live in the theme's palettes, and the theme's defaults name palette roles. Their look with their own palettes is unchanged; a foreign palette now recolors dialogs, app bars, cards, alerts, tabs, selected rows and the Visual Studio chrome without a manual override.
- `PageHeaderTokens.EyebrowTextTransform` is optional and defaults to `none`; a theme that wants the previous casing sets it.
- `FlareDataGrid` row and header heights are theme tokens now: `DataGridTokens.RowHeight`, `HeaderHeight`, `RowHeightDense` and `HeaderHeightDense`. The default and larger size steps apply the theme's floor, `Xs`/`Sm` stay content-sized, and `Dense` swaps in the compact pair. All four are optional and default to `auto`, which leaves every step content-sized, so a theme that does not set them keeps the behavior before 0.68.0. Material 3, Material 3 Expressive and Material 2 take the 52/56dp data-table heights; Fluent UI 2 stays at 44px and the Flare-extension themes keep their current heights.
- The theme-creation guide documents how a theme's private color tokens default to palette roles and which values belong in a palette's `Tokens`, `DarkTokens` and `HighContrastTokens` maps.

### Fixed

- A DataGrid column filter popup keeps its place when the corner grip resizes it instead of disappearing.
- Checkbox and radio state halos are painted as ink overflow: a form that ends with one no longer grows a spurious scrollbar in an `overflow: auto` container, and the halo stays visible.
- A bordered `FlareDataGrid` with a sticky header paints its column dividers on both sides of the header-body boundary with one mechanism, so the lines line up at fractional DPI, and the resize affordance is a one-pixel line on the divider instead of a wider bar that shifted the visible edge.

## [0.67.0] - 2026-12-11

### Added

- `FlareSelect`, `FlareMultiSelect`, `FlareCombobox` and `FlareTagField` take `MaxHeight` for the dropdown list: a CSS length overrides the theme's cap, and `none` removes it while the list still shrinks to the room under the field.
- The same fields take `Resizable`: a focusable corner grip lets the user change the dropdown size, and the list stays the scroller. `FlarePopup.Resizable` gives a popover the same grip.
- `FlareDataGrid.FilterMenuMaxHeight` caps a column filter's value checklist; its default moves to the DataGrid token `--flare-datagrid-filter-menu-list-max-height`.
- `FlareDataGrid.ColumnPickerMaxHeight` and `DataGridFilterBuilder.MaxHeight` cap the column picker and the filter builder tree; both defaults live in DataGrid tokens.
- `FlareTextArea.MaxHeight` caps the control's height as a CSS length and wins over the line-based `MaxLines` cap.
- The code block's suggestion popup reads `--flare-codeblock-suggestions-max-height`, which defaults to the select dropdown's cap, and the Transfer lists read `--flare-transfer-list-max-height`; both accept per-instance `MaxHeight`/`ListMaxHeight` overrides.
- The menu-bearing controls take a height cap of their own: `FlareMenuButton.MaxHeight` and `FlareSplitButton.MaxHeight` for the menu, `FlareButtonGroup.MaxHeight` and `FlareFloatingActionMenu.MaxHeight` for the overflow list, `FlareSubMenu.MaxHeight` and `FlareRibbonDropdown.MaxHeight` for the panels, `FlareTabs.OverflowMenuMaxHeight` for the folded-tab menu and `DataGridExport.MenuMaxHeight` for the exporter menu.
- `FlareMenuButton` opens a `FlareMenu` from a button: the popup ARIA sits on the button itself, the chevron follows the button's size step and turns while the menu is open, and `ButtonClass`/`CaretClass` let a larger control style the two parts. `FlareSplitButton` builds its trigger from it.
- `FlareIconButton.Width` takes an `IconButtonWidth` value: `Narrow` and `Wide` trade the theme's square content box for a tighter or roomier one around the same glyph. `FlareIconButton.Selected` carries the on state of a toggle, and `ButtonShape` gains `Square` for the theme's square corner.
- `FlareFieldChrome.Required` draws the shared required indicator, and `FlareOtpField` forwards it to its form and native input.
- `DialogOptions.IconContent` and `DialogOptions.FillHeight` give a service dialog the inline dialog's hero icon and a body that fills the panel.
- The token surface grew family by family: `MenuButton` and `Divider` are new groups, and the code block's suggestion cap is a new `CodeBlock` group that defaults to the select dropdown; existing records expose per-size button minimum widths and icon-only side spaces, square radii, card pressed elevations and radii, FAB large extended padding and gap with per-size label typography, carousel dot states, DataGrid menu caps, alert icon colours, the app bar background, tab and toggle roles. Every new role has a default built from existing Flare tokens, so an existing theme keeps its look.
- The barcode, QR code, media, scheduler, Gantt, Kanban, rich text editor, transfer and IDE packages expose their remaining literals as package tokens that default to base tokens: the barcode placeholder and caption, Gantt drop rings, the Kanban focus ring and column accent, media control and volume sizes, the QR fallback and icon plate, rich text editor separators and heading label, scheduler focus ring and year panel, transfer list sizes, and IDE ribbon icons and tool-panel tracking.

### Changed

- The Material 3 theme's button groups follow the current M3 button-group spec: connected groups use a 2dp seam with the spec's inner-corner ramp and fully round ends and selected segments, and standard groups use the 18/12/8/8/8 per-size gaps. Aero and Liquid Glass keep their existing shared-border segmented look through their own group tokens.
- The button family follows each theme's own spec: Fluent UI 2 keeps its size ramp, Material 3 and Visual Studio their button redlines, and Material 3 Expressive its shape and icon widths. The FAB ramps its large extended padding, gap and label typography per size and gains a pressed shadow; Material 2 fills it with the accent, Liquid Glass rounds it fully and Material 3 Expressive uses its 8px extended gap. Split-button seams and toggle checked states follow the same per-theme tables.
- The field family takes the theme's own look in every state: Material 3 outlined sizes and focus, Material 2's filled wash and lines, Fluent UI 2's v9 outline, Aero's glow and full disabled frame, Liquid Glass without a hover border, and the Visual Studio hover stroke.
- Menus and selection popups take the theme's menu surface, and a selected row or option takes the theme's own pair: the accent in Material 2, Aero, Liquid Glass and Visual Studio, the neutral pair in Fluent UI 2, and the Material 3 baseline menu.
- Cards, dividers and the shell scrim follow the theme: Material 3 elevation, Material 2's hover rise, Fluent UI 2's card and divider spec, Aero's glass highlight and Liquid Glass's material; a selected card keeps its ring under the pointer.
- Navigation follows the theme's scale: the top app bar rests flat and pagination follows the control ladder; Material 3's tab hover and pagination, Material 2's bottom navigation and pagination, Fluent UI 2's v9 navigation, Aero's compact chrome, the Liquid Glass iOS scale and the Visual Studio control grid now match their sources.
- Alerts, snackbars, dialogs, progress and the spinner take their theme's spec colours and chrome, including the Visual Studio tool-window dialog.
- The carousel takes the theme's surface and shape: the Material 3 28dp corner, Material 2's surface, Fluent UI 2's neutral dots and alpha arrows, Aero's glass panel, the Liquid Glass card shape and the Visual Studio tool-window chrome.
- Every theme README now records, family by family, the specification it was checked against, the Flare token that plays each role and the deliberate deviations, so a consumer can see where a theme follows its design language and where Flare's own grid wins.
- Dependencies moved to the latest version each target framework supports, starting with .NET 11: the ASP.NET Core framework packages, Roslyn 5.12 and the test stack. The package graph closes the known advisories, and the net8/net9 test graphs pin System.Text.Json 10.0.16.

### Fixed

- `FlareMenuButton` passes its `MaxHeight` value to the menu instead of the literal string "MaxHeight".
- `FlareSnackbarProvider` with `MaxVisible` set to zero or a negative value shows every message instead of evicting each one as it arrives.
- A service dialog's prompt input without a label is named by the dialog title, so the field is announced.
- A clearable `FlareSelect` or `FlareMultiSelect` clears with Delete when the list is closed and the search box is empty; Backspace still removes one chip in the multiselect.
- `FlareOtpField` honors `Required`: the shared indicator shows and the native input carries `required` and `aria-required`.
- The app bar reaches under the notch without changing its content row's height, and the floating drawer keeps clear of the home indicator.
- The Visual Studio splitter paints its hover with the chrome, and an unselected toggle-group label keeps readable contrast in every theme.

### Breaking changes

- The `flare-split-btn--open` class is gone. While the menu is open the split trigger carries `flare-menu-button--open` instead.
- `DesignTokens` has two new required groups: `MenuButton` and `Divider`. A theme built with `new DesignTokens { ... }` has to set them; a theme derived from a published baseline gets them automatically. The new `CodeBlock` group is optional and defaults to the select dropdown's cap, so a hand-built theme need not set it.
- `DataGridTokens.ColumnPickerMaxHeight` is a new required member. A theme that constructs `DataGridTokens` directly has to set it; the published baselines already do.
- `FlareAppBar.Elevation` defaults to 0 instead of 4, so a top app bar rests flat. Set `Elevation="4"` or another level to keep the old shadow.

## [0.66.1] - 2026-12-06

### Fixed

- A dialog inside `FlareLazy` or any ancestor with CSS containment no longer opens clipped to that ancestor: dialogs, message boxes, confirmations and the shortcuts help open in the browser's top layer, while snackbars and drag previews stay above them.
- The shortcuts help keeps the keyboard while it is open, so Tab stays inside it and Escape closes only the help when a dialog is open underneath.

## [0.66.0] - 2026-12-04

### Added

- `FlareTabs.BarTrailing` places content at the end of the tab strip. The strip stops growing for it, the trailing zone stays next to the tabs and outside the tablist, so a host can keep actions such as Add or Refresh beside the tabs.
- `FlareDialog.HeaderContent` and `DialogOptions.HeaderContent` put controls at the end of the dialog header. The slot works for inline and service dialogs, including bottom sheets; a control inside a draggable header receives the click instead of starting a drag.
- `FlareTreeView` is reachable with a single Tab stop and moves through its visible nodes with ArrowUp/ArrowDown, Home/End and ArrowRight/ArrowLeft, expanding and collapsing as it goes. The active node owns the Tab stop and keeps it when children appear.
- `FlareDataGrid` resizes a column from the keyboard: the resize handle is a focusable separator, ArrowLeft/ArrowRight change the width by 8px (Shift: 1px), the minimum is 40px and the frozen offsets follow. The handle shows on keyboard focus.
- Cell selection in `FlareDataGrid` reaches the accessibility tree: cells carry `aria-selected` for the current range, and Escape clears the range.
- Alt+wheel scrolls a wide `FlareDataGrid` horizontally without moving the page or the vertical position; a plain wheel keeps its vertical behavior.
- The Visual Studio scrollbar widens its thumb on hover without changing the bar's width or the layout. `ScrollbarTokens.HitSize` and `ThumbHoverSize` expose the hit area and the hover thickness; a theme that sets neither keeps its previous look.

### Fixed

- The last row of `FlareDataGrid` keeps the same divider as every other row.
- The filter operator menu in `FlareDataGrid` has an accessible name and reports its expanded state.
- A compressed dock tab strip keeps the active or focused tab in view: the strip scrolls it back when it narrows, and keyboard focus does the same.
- A Fluent UI 2 tab keeps a custom icon colour on the active tab, hover and keyboard focus.
- The light Visual Studio theme meets AA contrast for secondary text on `SurfaceVariant`.
- Visual Studio menu items without an icon reserve the icon column, so labels line up with items that have one.
- The copy confirmation of `FlareClipboard` stays readable on Default and Filled buttons; the icon still changes.
- An ordinary button in Material keeps its hover shadow.
- Hovering the scrollbar in Visual Studio keeps the thumb inside its padding box instead of painting a wider bar.

### Changed

- `FlareDataGrid` fills the height its parent gives it when no `Height` is set. A block or flex parent with a definite height is filled; a parent without one leaves the grid at content height. `Height="auto"` or `"none"` is the explicit content-sized opt-out, and a written `Height` still caps the component or sizes it by a percentage.
- An ordinary `FlareButton` (no `Variant`, or `Variant="Default"`) follows the theme's ordinary style: neutral in Fluent UI 2 and Visual Studio, filled in Material, Aero and Liquid Glass. `Variant="Filled"` keeps the filled look. In Fluent UI 2 and Visual Studio, a `Text` button without `Color` uses the theme's neutral text colour; an explicit `Color` still wins.
- IDE menu bars, toolbars, tool panels, ribbons, breadcrumbs and dock headers paint ordinary commands in the theme's neutral command colours; an explicit `Color` or `IconColor` still wins.
- The IDE toolbar no longer draws a bottom border. Its outer vertical margin comes from the theme's spacing scale through `--flare-ide-toolbar-margin-block`.

### Breaking changes

- `FlareDataGrid.Height` no longer defaults to `"400px"`. A grid without `Height` fills its parent instead of capping at 400px; use `Height="auto"` or `"none"` for the old content-sized behavior and `Height="400px"` for the old cap. `DataGridVirtualization.Height` and `DataGridConfigResolver.ResolveHeight` lost the same default.
- `ButtonVariant.Default` is the first member of the enum and the default for `FlareButton.Variant`; the numeric values of the existing members shift by one. A button that relied on the old implicit `Filled` default takes `Variant="Filled"` explicitly.

## [0.65.1] - 2026-12-02

### Fixed

- An opened flyout of `FlareDockWorkspace` is painted above the side rails it overlaps instead of being cut by them. The dismissal backdrop stays below the rails, so a rail remains clickable wherever no pane covers it.

## [0.65.0] - 2026-12-02

### Added

- `FlareTabs.Overflow` replaces `Collapsible` with one overflow model for the tab bar: `Scroll` keeps the existing scrolling strip and arrows, `Fold` folds the tabs that do not fit into the trailing overflow menu, and `Fit` shares the width between the tabs, ellipsizes their labels and shows the icon alone on a tab that becomes too narrow for text.
- `FlareTabs.BarOnly` renders the tab strip without a panel container, so a host can place the selected content itself; `FlareTab` children then act as tab descriptors.
- `FlareTabs.ActiveKey` and `ActiveKeyChanged` select a tab by its stable `FlareTab.Key`, including across reordering and tab insertion.
- `FlareDockWorkspace` adaptive tab compression marks each compact tab with the shared `data-flare-tab-compact` attribute instead of a dock-wide attribute, so a theme can style compact tabs the same way in the base strip and in the dock.
- `FlareDockWorkspace.GroupTabs` configures each group's tab strip through the `DockGroupTabs` record: `Placement` picks the top, bottom, left or right edge, `Variant` applies a `TabsVariant`, and `Rotation` turns the labels with a `TabLabelRotation`. A left or right strip is a vertical column with the pane inset beside it, and the group caption stays above both. A group without an entry uses the top edge, the default variant and no rotation.
- `FlareDockWorkspace.BottomPanel` presents the second branch of a vertical split as a collapsible bottom panel. `Collapsed` leaves a rail along the bottom edge, `Overlay` floats the branch above the rail without taking the first branch's height, and `Docked` keeps the ordinary split. `DockPanelSide.Bottom` identifies that rail.
- `FlarePopover.Resizable` lets the user resize a popover from a bottom-right grip. The gesture has a keyboard twin, respects `MinWidth`/`MaxWidth`/`MaxHeight`, stays inside the viewport, and keeps the panel anchored. The default is `false`.

### Fixed

- A drawer with `LayoutMotion.Surface` keeps its panel inside the drawer's own grid cell, so an app bar above the drawer no longer overlaps the panel's top.

### Changed

- The DataGrid column filter popup resizes through the shared panel gesture: its grip is focusable and supports the arrow keys, and the chosen size is still remembered.

### Breaking changes

- `FlareTabs.Collapsible` is removed; use `Overflow="TabsOverflow.Fold"`.
- The fold class is renamed: `flare-tabs--collapsible` (`Css.Classes.Tabs.Collapsible`) becomes `flare-tabs--fold` (`Css.Classes.Tabs.OverflowFold`).
- `FlareToolPanelGroup` is removed. Compose a tabbed tool area from `FlareTabs` and one `FlareTab` per tool; `FlareToolPanel` stays a standalone collapsible panel and no longer has `Icon`/`Key` or a tabbed mode.
- The `flare-tabs--tool` class (`Css.Classes.Tabs.Tool`) and the `--flare-tabs-tool-*` tokens (`TabsTokens.Tool*`) are removed with the group.
- `TabStripPlacement` and `FlareDockWorkspace.TabStripPlacement`/`TabStripPlacementForGroup` are removed. Configure each group through `GroupTabs` and the `DockGroupTabs` record instead; the placement values are the `TabsPlacement` used by `FlareTabs`.

## [0.64.0] - 2026-12-01

### Added

- `DataGridChange.QuickFilter` distinguishes a quick-filter change from column and advanced filter changes, so a host control can follow the grid's quick search precisely.
- Column filter popups in `FlareDataGrid` can be resized and remember their size. Long value checklists virtualize, and the operator dropdown shows an icon next to each localized label.
- `DataGridFilterMenu` exposes a column's filter widget for custom headers, and `FlareIcons.FilterAltOutline` supplies the unfilled funnel.
- The column filter menu offers every operator of the advanced filter builder, including ranges, null checks and set membership.
- `FlareDataGrid` starts editing from code: `BeginEditAsync`, `BeginEditSelectedAsync`, `BeginBatchEditAsync`, `SaveBatchEditAsync` and `CancelBatchEditAsync` let a toolbar button edit the selected rows.
- Pasting into a cell selection writes the clipboard through writable row members by default; `OnPaste` replaces that behavior instead of being required.

### Fixed

- Typing, searching and checking values in a column filter popup no longer re-render the whole grid, and the client filter pipeline runs once per applied filter instead of twice.
- Typing in the Simple filter row no longer re-renders the grid on each keystroke: the text is buffered in the cell and applied once after the column's debounce. Number and date filter fields honor `FilterDebounceMs` as well.
- The quick search box of `FlareDataGrid` no longer reapplies a pending query after Clear filters, follows a quick filter applied by another control, and shows an already active quick filter when it mounts.
- Filter and sort icons in column headers align with the label text.
- Opening a row detail, a composite column grid or inline editing no longer changes column widths; a composite table fills the grid instead of shrinking to the flat columns' width.
- Inline editing uses `FlareDatePicker`, `FlareDateTimePicker` and `FlareTimePicker` instead of the browser's native date control.
- Skeleton loading shows one placeholder row per grid page at the height of a data row, so the grid no longer shrinks while loading.
- Infinite scroll registers its observer again when the sentinel is re-rendered, so the next page keeps loading.

### Changed

- The filter trigger shows an outlined funnel until the column has a filter; a filtered column keeps the filled funnel.

## [0.63.0] - 2026-11-30

### Added

- `FlareDockWorkspace` can place a group's tab strip at the top or bottom of the group through `TabStripPlacement` and `TabStripPlacementForGroup`.
- `FlareDockWorkspace` presents a side branch through `StartPanel`, `EndPanel` and the `DockSidePanel` record: docked, collapsed to a rail or overlaid on the workspace. `SideRailTemplate` supplies the rail content, `GroupActionsTemplate` adds host actions to a group's tab strip, and `OverlayDismissed` requests closing an overlaid branch.
- `FlareDockWorkspace` can give a group a caption above its pane through `GroupCaptionTemplate` and hide its tab strip with `ShowTabStripForGroup`, so a caption does not depend on the strip's placement.

### Fixed

- Default Text and Filled commands in menus, IDE tool panels and toolbars use neutral theme colors. An explicit button color still takes precedence.
- FlareColorPicker preserves the brightness of grayscale colors.

## [0.62.0] - 2026-11-27

### Added

- `FlareSettings` gives IDE hosts a settings document with searchable categories, resizable navigation and a page slot for editors or custom content. The IDE Gallery includes an editable example.
- `FlareDockWorkspace.AdaptiveTabCompression` lets tabs fit narrower groups by truncating labels and then switching to icon-only tabs. `AdaptiveTabCompressionForGroup` can override the setting for each group.
- `FlareDockWorkspace.UseTabContextMenu` puts tab actions on the invoked tab. Open the menu with a right-click, the context menu key or Shift+F10.
- `FlareDockWorkspace.TabLabelTemplate` customizes a tab's label and badge area while keeping its draggable icon.

### Changed

- The leading icon is the drag handle for standard dock tabs and tabs with `TabLabelTemplate`. Tabs without an icon show a vertical ellipsis, and a full `TabTemplate` keeps its separate grip.
- `FlareToolbar` group spacing and reorder grips follow the active theme.
- Contextual `FlareMenu` panels share sizing and spacing, align the icon column and wrap long labels. Dock tab menus use the same style.

### Fixed

- Dock tab actions fit inside the tab frame and leave room for the active label.

## [0.61.1] - 2026-11-24

### Fixed

- Collapsible tabs reserve room for the overflow button only when needed and fit the visible tabs around the active one. Choosing a tab from the menu invokes its `OnClick` before activation.
- `FlareSplitPane` applies its limits in both orientations, including before the first resize. Its fraction measures the space used by the two panes, excluding the handle. A rejected resize restores the controlled size.
- Standalone menus preserve focus on the element a user clicks or tabs to outside the menu. Escape still returns focus to the trigger.
- `FlareScroller` restores its arrows when a tab strip changes from vertical to horizontal.
- Existing custom `ISplitterJsService` implementations compile without adding `MeasureFractionAsync`. Adapters used by `FlareSplitPane` can implement it to report the pane fraction.
- The `FlareSize` reference describes the matching button and field heights and the separate dimensions used by other component families.

## [0.61.0] - 2026-11-23

### Added

- `FlareDockWorkspace` brings dynamic tab groups, nested splits, and state-preserving moves to `Flare.Components.IDE`. Applications control which layout changes to accept.
- `FlareTabs` tabs can be reordered by dragging or with Alt+Arrow. `FlareTab` gains `Key`; `FlareTabs` gains `Reorderable`, `TabOrder` and `TabOrderChanged`.
- `FlareSplitPane` composes `FlareSplitter` into a two-pane split with a controlled fraction, min/max sizes and a measured share a host can persist.
- `FlareDockWorkspace` tabs render `DockItem` Icon, Badge and BadgeDot, accept a per-tab marker slot and an action slot beside the tab button, and can hide the base drop guide while keeping the drop zones active.
- `FlareNavLink` renders a button when `Href` is null, so an in-page navigation item gets `OnClick` and a selected state without an anchor.
- `FlareTabs` gains `Collapsible`: the bar stops scrolling and the tabs that do not fit fold into a trailing three-dot overflow menu, whose visible window keeps the active tab on screen. `OverflowLabel` names that button for assistive technology.

### Changed

- `FlareScroller` is the shared horizontal overflow strip: `FlareTabs` and the dock's tab header use it, so both show the same arrows instead of a browser scrollbar. It accepts any content (tabs, buttons, chips) and a `HideArrows` switch that removes the arrows while keeping the scrolling.
- The ColorPicker panel is a `FlarePopover`: placement, backdrop, outside-click and Escape come from the shared popover, and the picker's own panel chrome and dismiss code are gone. `colorpicker.css` keeps only colour-specific rules (canvas, hue/alpha tracks, checkerboard), and the eye-dropper is a Text button. `FlarePopover` gains `AriaLabel` for popovers whose anchor is the caller's own button.
- The ColorPicker trigger is the shared `FlareButton`: the color circle is its leading icon and the formatted value its label. New `Variant` (default Outlined) and `Size` parameters let it match the buttons around it, and the trigger's hand-built surface, hover and focus styles are gone.
- `ButtonTokens` gains the Text variant's content colour (`TextContent`), so a theme whose toolbar and menu commands are neutral chrome names their text colour instead of taking the accent. VisualStudio uses it beside a neutral default Filled container.
- `TabsTokens` gains the tab label gap and block padding (`LabelGap`, `TabPaddingBlock`, `VerticalTabPaddingBlock`), so a theme tunes them with tokens instead of overriding core CSS. FluentUI2 states its 6px gap and its 12px/6px block padding through them.
- Dock and tool-window tab strips render the shared `FlareTabs` item contract (`flare-tabs--bar-only`, `flare-tabs--tool`). Their visual values come from `--flare-tabs-*`, and `TabsTokens` gains the compact tool-tab roles, so a theme styles them with the same contract as every other tab.

### Fixed

- FluentUI2 fields follow the v9 control-height grid: 24/24/32/40/48 at Xs-Xl, the same steps as buttons, so a select no longer stands taller than the button beside it.
- The Material field families use the button height grid: MD3 fields are 32/36/40/48/56 and MD3 Expressive 32/40/56/96/136 at Xs-Xl, so a button and a field at the same Size match. The theme READMEs record the deliberate departure from the Material field spec.
- The remaining themes use one control height ladder too: MD2 fields are 28/32/36/44/52, Aero 22/24/28/36/44, Liquid Glass 28/36/44/52/60 and VisualStudio 24/24/28/36/44 at Xs-Xl, matching their buttons. The VisualStudio README records the departure from its measured 23px field.
- FluentUI2 tabs follow the react-tabs v9 spec: body1 in rest and body1Strong when selected, neutral foreground2/1 label colors, 10px inline padding, the rounded selected indicator inset from the tab edges, the pending hover line, no hover fill for the default appearance and the brand selected icon. The brand indicator follows the palette's primary role, and the theme-private label colors fall back to Flare roles when a palette does not set them.
- VisualStudio paints its neutral chrome and disabled states from its own palette. A default Filled button is a neutral command well, a Text command and the menu bar keep neutral chrome text, and a disabled button, field or select keeps the muted shell surface with disabled text instead of Fluent's light disabled fill. The tool window paints its own surface.
- The dock tab strip takes its height from the theme's tab height, as FlareTabs does. The browser measures each group header and the panes follow it; the dock no longer owns a header height or a compact tab override, so a theme with taller tabs is not cut down. A tab bar never becomes a vertical scroll container.
- The editor breadcrumb row height comes from the components it hosts and the theme's typography, not from a fixed 22px.
- `FlarePopover` and the ColorPicker close on a click anywhere outside the panel again. Outside dismissal is a document-level pointerdown instead of a full-screen backdrop, so a popover inside a FlareLazy demo, a container query box or a transformed ancestor no longer keeps the rest of the page from dismissing it.
- FluentUI2 vertical tabs paint the hover line and the selected indicator on the same edge: the pending line sat on the physical left whatever the placement, while the selection followed the inline end, so hovering a left-placed tab hinted at the opposite side.
- Menus, the data-grid column picker and filter builder, and click-triggered tooltips close on a click anywhere outside them again: their dismissal is a document-level pointerdown instead of a full-screen backdrop, which a contained ancestor (a FlareLazy demo, a container query box, a transformed ancestor) confined to its own box.

### Breaking changes

- `ButtonSize`, `FieldSize`, `AvatarSize`, `ChipSize`, `PaginationSize`, `SwitchSize` and `TrackSize` are replaced by `FlareSize`. Existing `ButtonSize.Xs`-style constants still resolve to the same values, but every component `Size` parameter is now typed `FlareSize`. `FabSize`, `CardSize`, `DialogSize` and `RibbonSizeMode` keep their own types because their value sets are different.
- `FlareLinkTabs`, `FlareLinkTab` and `LinkTabsVariant` are removed. For route links styled as tabs, use `FlareNavLink` with the `flare-tabs__tab` classes in your own bar, or `FlareTabs` when the tabs own panels.
- `FlareSheetTabs` is removed. Compose a sheet strip from `FlareToggleGroup` with `FlareToggleButton` items and an add button, or from `FlareTabs` when the sheet switcher owns panels.
- `FlareIdeLayout` and its document-region API (`IdeDocument`, `IdeDocumentRegion`, `IdeDocumentMove`, `IdeDocumentSelection`, `IdeDocumentMounting`, `IdePanelMode`, `IdeToolRailMode`) are removed. Use `FlareDockWorkspace` for a dockable workspace and place `FlareToolPanel`/`FlareToolPanelGroup` directly in the page; the layout-owned auto-hide rails, flyouts and bottom tool-window header are gone.
- `FlareDocumentTabs`, `FlareDocumentTab`, `FlareDocumentDockTarget`, `FlareDocumentDockRequest` and `TabOverflowBehavior` are removed. Use `FlareTabs`/`FlareTab`, which now supports `Key`, `Reorderable`, `TabOrder` and `TabOrderChanged`.
- `FlareToolPanel.Mode` and `FlareToolPanelGroup.ShowTabStripWhenFloating`/`ShowCollapseButton` are removed with the layout. A standalone `FlareToolPanel` keeps its own collapse toggle.
- `FlareSplitter` no longer renders the `-`/`+` step controls and drops the `ShowStepButtons` parameter and the `StepDecrease`/`StepIncrease` class constants. Dragging and keyboard resizing on the separator are unchanged.
- `FlareResizable` no longer renders the `-`/`+` step controls and drops the `ShowControls` parameter and the `Resizable.Controls`/`Control` class constants. `FlareScheduler` drops the matching `ShowResizeControls` parameter. Dragging and keyboard resizing are unchanged.
- `--flare-dock-header-height` and `--flare-ide-breadcrumb-bar-height` are removed. The dock header follows the theme's tab height, so style the tab through the `--flare-tabs-*` roles; the breadcrumb row follows the components it hosts.
- The popover's backdrop element is gone, and with it the `Popover.Backdrop` CSS class constant: outside-click dismissal no longer renders a `flare-popover__backdrop` element or rule. A popover inside a contained box also lets the dismissing click reach the element under it now, as the select and picker popups already did.
- The data-grid popover and click-tooltip backdrop elements are gone, and with them the `DataGrid.Backdrop` and `Tooltip.Backdrop` CSS class constants and their CSS rules. Outside dismissal no longer renders a backdrop; a contained box also lets the dismissing click reach the element under it.

## [0.60.0] - 2026-11-20

### Added

- `FlareDocumentTab` accepts custom title markup through `HeaderContent`; `Title` remains the accessible name and the overflow-menu label. `FlareIdeLayout` offers the same option for its built-in dock tabs through `DocumentHeaderContent`.

### Changed

- Document tabs keep their close button visible instead of revealing it on hover. Side dock tabs still reveal theirs when the pointer or focus is on the tab.

### Breaking changes

- Wrap existing `FlareDocumentTab` panel markup in `<ChildContent>`: the tab now has a second render fragment for the header, so bare child content no longer selects the panel slot.

## [0.59.1] - 2026-11-18

### Fixed

- A document dropped on a Center dock header supplied through `CenterDockHeader` docks into the Center region.

## [0.59.0] - 2026-11-18

### Added

- `FlareShortcutEditor` supports compact rows with an icon-only clear button. `ShowReset` and `ShowStatus` control the reset button and guidance in the standard layout. `AriaLabel` gives the capture field a command-specific accessible name.
- Flare IDE exposes app-scoped tokens for dock gaps, panel corner radius, menu and toolbar spacing, and active document tab text. Applications can opt into outlines on IDE content surfaces.

### Changed

- Horizontal tab strips use the vertical wheel while there is room to scroll sideways. Normal page scrolling resumes at the edges, and horizontal trackpad gestures retain their native behavior.
- IDE document tabs use the overflow controls without a visible scrollbar. Active sheet tabs use the base emphasis border width for their underline by default.

### Fixed

- `FlareMenuItem` renders the supplied icon for both commands and links.
- Shortcut validation remains visible with guidance hidden and is associated with the capture field. A compact field without a visible label has a localized accessible name.
- Theme startup uses the readiness fallback if the font wait times out. On Blazor Server, a caller can cancel its JavaScript wait independently while the shared module import keeps the runtime timeout.
- The IDE focus style applies to IDE tabs, and each panel outline is scoped to its own content.

## [0.58.1] - 2026-11-17

### Fixed

- Components ignore a disconnected Blazor Server circuit during teardown and other best-effort JavaScript calls, so disposing an IDE layout, ribbon, tool panel group or menu no longer logs an unhandled `JSDisconnectedException`.

## [0.58.0] - 2026-11-17

### Added

- `FlareDocumentTabs` accepts stable document keys, controlled selection and ordering, and a context menu template. The strip measures overflow and can retain inactive editors.
- `FlareIdeLayout` can move documents between the central, left and right regions while keeping their editors mounted.
- `FlareToolbar` can reorder named command groups by pointer and keyboard, and accepts an order restored by the host.
- `FlareDiagnosticList` filters and virtualizes diagnostics and reports the selected document position.
- `FlareShortcutEditor` records, clears and resets assignments, and checks for conflicts and reserved combinations.
- `FlareIdeLayout` dock tabs can close a document, show an unsaved-changes marker and open a host context menu; `IdeDocument` gains `Closeable` and `Modified`.
- `FlareIdeLayout` can suppress or replace its Center dock strip with a host-owned tab header; Center selection is then controlled through `ActiveDocuments`.
- `FlareIdeLayout` can mount only the active document's content (`IdeDocumentMounting.ActiveOnly`), with an optional retention predicate for documents that must stay mounted.
- `FlareToolPanelGroup` presents several tool panels as keyboard-accessible tabs with one visible panel, while keeping the region's collapse, rail and auto-hide behavior.
- `FlareDocumentTabs` tabs can be dragged into `FlareIdeLayout` regions (`Dockable`), and the tab move menu (`DockTargets`, `OnDockRequested`) provides the keyboard path.
- Collapsed left and right `FlareIdeLayout` rails accept document drops and expand the destination.
- `FlareDocumentTabs.StripOnly` renders only the tab strip, so a host can use it as an IDE Center header, and `ControlledSelection` makes `ActiveKey` authoritative so null can mean no active tab.
- `FlareToolPanelGroup` supports a controlled active tool (`ActiveKey`, `OnActiveChanged`), host header actions (`ToolbarContent`), a bottom tab strip (`TabStripPlacement.Bottom`), a hidden tab strip while its region floats, and an optional built-in collapse button.
- `FlareIdeLayout` can hide the left or right region (`LeftRegionVisible`/`RightRegionVisible`), gives an auto-hide side region one rail entry per tool (`ToolRailMode.PerTool` with controlled selection), and adds a bottom tool-window header with pin and collapse controls (`BottomPinned`, `ShowBottomHeader`, `BottomHeaderContent`).
- `FlareMenuItem` shows a keyboard shortcut hint (`Shortcut`) and supports controlled checkable items (`Checked`); `FlareMenuSeparator` groups entries; `FlareMenu.OpenAtAsync(x, y)` opens a host-owned context menu at a pointer position and returns focus to the element that held it.
- `FlareMenuBar` coordinates its top-level menus, so only one is open and moving between titles swaps the open menu.
- `FlareToolbar.TrailingContent` keeps trailing actions fixed while groups reorder, and `ShowReorderHandles` hides the drag handles.
- `FlareTreeItem.TrailingContent` adds per-row actions or status; `Expanded`/`ExpandedChanged` make expansion controlled; `OnContextMenu` and `OnDoubleClick` report row gestures without selecting the row or double-toggling expansion.
- Tool panel tabs shrink and ellipsize; a tab too narrow for its label shows its icon alone while keeping the accessible name, and inactive group tabs stay mounted but hidden.
- `FlareEditorBreadcrumbBar`/`FlareEditorBreadcrumbSegment` add the VS2026 editor breadcrumb row, and `FlareCaptionButton` with `CaptionButtonKind` adds the title-bar caption controls.
- The `VisualStudio` theme matches the VS2026 dark chrome: palette and purple accent, 23-24px fields and combos, the 1px focus ring and 2px scrollbars, a 28px command bar, flowing 24px document tabs, compact menus, the status bar, tool windows and bottom sheet tabs, with 16px chrome icons and 12px chrome text.

### Changed

- A side dock strip exists only while its region has documents: without side documents the row is not drawn and the tool panel fills the region. A collapsed or floating region shows no strip, and a docked document keeps the icon-only control that returns to the tools. The controls that return to the tools or main content are icon-only and keep their localized accessible names.
- Document docking is scoped to the `FlareIdeLayout` that contains the tab strip: a drop no longer reaches a document with the same key in another layout.

### Fixed

- A field label and its validation-summary link follow a consumer-supplied `InputAttributes` id, so a field that carries the host's id keeps both references on the control.
- Menus outside a `FlareMenuBar` no longer attach a hover handler, so a pointer passing over an ordinary menu does not send an event to Blazor Server.
- Scrollbar defaults resolve in each theme scope: a nested theme keeps its own scrollbar tokens, and a component's `scrollbar-width: none` is no longer overridden by the Visual Studio theme.
- IDE dividers follow the active theme and offer drag and keyboard resizing without step buttons. Standalone splitters can opt out of step buttons with `ShowStepButtons`.
- Gallery table-of-contents links scroll to their demo sections again.
- `FlareSelect` and `FlareMultiSelect` show their focus ring again.
- A dialog opened from a menu item keeps the focus instead of returning it to the menu activator.
- The bottom auto-hide flyout is painted above its rail.
- Tool panel tabs keep their icon-only state while the strip stays narrow.
- A top-level menu title that wraps onto a second line remains clickable.

### Breaking changes

- `DesignTokens.Caption` and its required JSON group were removed. A source theme that initialized the property must delete that line. A saved theme JSON that still contains `design.caption` imports, and the value is ignored. `FlareCaptionButton` keeps all 17 `--flare-caption-*` names in the IDE package, with base-token fallbacks.
- The `VisualStudio` theme no longer styles the optional IDE shell or declares `--flare-ide-*` tokens. The IDE package owns those tokens with base-token defaults; an application that wants the measured VS2026 IDE chrome sets them in its own scope. Base Button, Menu, Tree and Tabs keep their Visual Studio look.

## [0.57.0] - 2026-11-12

### Added

- `MotionTokens` gains `EasingStepEnd` and `EasingStepStart`, the curves that hold a value and change it in one discrete step, which `LayoutMotion.Surface` uses to change a grid track at the start of an opening movement and at the end of a closing one.
- `FlareLayout.Motion` chooses how the shell moves when a drawer opens or closes. `LayoutMotion.Animated` (the default) keeps the long-standing animated grid track, which re-lays out the content column every frame; `LayoutMotion.Instant` removes the motion; `LayoutMotion.Surface` moves the drawer surface on the compositor and changes the track in one step, so heavy content is re-laid out once per toggle instead of every frame. On opening the content makes room before the surface arrives; on closing the surface leaves before the content follows, so the panel is never painted under the page. A floating drawer (`DrawerVariant.Temporary`, or any drawer on a mobile layout) is an overlay and keeps its own slide in every mode.

### Changed

- `FlareDataGrid` no longer keys its rows unless `RowKey` is set. Keying made a sort remove and re-insert every row together with the components in its cells: on the reference machine a 65-row grid with two action buttons per row spent a 111 ms task on a sort at 1x CPU and 513 ms at 4x. Unkeyed rows are patched in place - the same sort produces no long task at 1x and takes about 100-130 ms at 4x. Set `RowKey` when the DOM nodes must follow a row across reorders.
- `FlareLazy` applies `content-visibility: auto` while its mounted content is off screen, so a long page does not re-lay out and repaint every demo on each reflow.

### Fixed

- Expanding or collapsing the Gallery navigation no longer stutters on the DataGrid page: demos that are off screen no longer take part in the per-frame layout of the content column.

### Breaking changes

- A theme that builds its own `MotionTokens` must set the two new required members `EasingStepEnd` and `EasingStepStart`; the built-in themes use `steps(1, end)` and `steps(1, start)`.

## [0.56.0] - 2026-11-11

### Added

- .NET 11 support: every package now targets `net8.0`, `net9.0`, `net10.0` and `net11.0`. On .NET 11 the libraries use ASP.NET Core 11, the runtime's JIT, ReadyToRun and trimming improvements, and the Blazor `Virtualize` changes (variable-height items and CSP-safe rendering). The test matrix and CI also run on .NET 11.
- The .NET 11 build removes redundant `StateHasChanged` calls flagged by the new Blazor analyzers, so components avoid extra render passes.
- Building from source now requires the .NET 11 SDK.
- `FlareGantt` draws a marker or region caption in the scale header through `GanttLabelPlacement.AxisHeader`, so the label no longer covers the bar it names; `GanttMarker.LabelPlacement` and `GanttRegion.LabelPlacement` choose this per item.
- `FlareDataGrid.TableAriaLabel` names the table for assistive technology, and `DataGridTreeConfig.ToggleColumnTitle` puts the expand toggle in the column with that title instead of always the first.
- The shipped libraries are marked AOT-compatible. Theme and palette JSON use source-generated serialization, `IBrowserStorage` accepts caller-supplied `JsonTypeInfo<T>` metadata, and DataGrid persistence no longer needs reflection, so a trimmed or NativeAOT app keeps its JSON paths. `ThemeJsonSerializer` no longer requires trimming suppressions.
- `Flare.Components.Query` moves to Querio 0.2.0, which ships a `net11.0` asset and marks its packages AOT-compatible (except `Querio.Linq`, which Flare does not use). The Gallery takes the matching `Querio.Sql` and `Querio.OneC`.
- The Gallery and the GitHub Pages site it publishes now target `net11.0`, so the documentation site runs on the .NET 11 WebAssembly runtime. Its demo pages also lost redundant `StateHasChanged` calls flagged by the .NET 11 Blazor analyzers.

### Changed

- `DataGridQuery` states that its expression-tree translation needs dynamic code. A NativeAOT app uses `ItemsProvider` instead of the grid's `Queryable` parameter, which says the same in its documentation.

### Breaking changes

- `IBrowserStorage` gains `GetAsync<T>` and `SetAsync<T>` overloads that take `JsonTypeInfo<T>`. An application that implements the interface itself must implement the two new members, and its implementations of the old generic methods should carry the same `RequiresDynamicCode` and `RequiresUnreferencedCode` annotations.

### Fixed

- `FlareGantt` attaches its drag and resize gestures once per mode, so a re-render no longer stacks duplicate listeners.

## [0.55.0] - 2026-11-10

### Added

- `FlareDataGrid` tree rows keep their expansion in a controlled `ExpandedItems` set, report every change through `ExpandedItemsChanged` and `OnExpandedChanged`, and use `DataGridTreeConfig.KeySelector` to survive recreated items.
- Tree sorting is hierarchical by default: a header sorts each sibling group and children stay under their parents. `DataGridTreeConfig.SortMode` accepts `Flat` for the previous flat order.
- Tree rows can be dragged before, after or inside another row. `DataGridRowReorder` carries `Parent`, `Position` and `Depth`, the keyboard moves among siblings, and rows expose `aria-level` and `aria-expanded` in a `treegrid`.
- `FlareScheduler` month events show their start time before the title, and `SchedulerTokens.MonthCellMaxHeight` caps a busy day cell.
- `FlareScheduler` month view draws a multi-day event as one continuous bar per week; single-day events stay in the day cells, the start time appears only on the first day, and `SchedulerTokens.MonthBarHeight` sets the bar height.

### Fixed

- `FlareCalendar` event chips no longer carry the calendar root class, so the root width, border and overflow rules do not leak onto events.
- Collapsing a tree row that `InitiallyExpanded` opened no longer reopens it, and the toggle updates the rows immediately.
- The scheduler month view fills its surface instead of a 400px strip, keeps event titles on one line, and scrolls a day with more events rather than wrapping text letter by letter.

## [0.54.0] - 2026-11-09

### Added

- `FlareDataGrid` can present each row as a compact stacked record on a narrow container through `Presentation` and `PresentationBreakpoint`; sorting, filtering, selection and virtualization keep working, and the table remains the default.
- `FlareGanttPanel` exposes `ItemClass`, `CellClass`, `RegionClass` and `MarkerClass`, so a consumer can scope token overrides to its own classes instead of the package element classes.

### Fixed

- Row and cell classes from `RowClassFunc` and `Column.ClassFunc` can override the stacked DataGrid card surface, so conditional background formatting survives the responsive presentation.

## [0.53.0] - 2026-11-07

### Added

- Scheduler views, navigation and event editing can be composed independently. The default composition still provides a surface, toolbar and dialog. Custom layouts can use an inline form, drawer or dialog with the same edit session. The shared all-day band supports multi-day events and configurable overflow.

### Breaking changes

- Scheduler customization moves from root parameters to the components that render the views, toolbar and editor. View event templates receive `SchedulerEventContext<TItem>`. Selecting a time slot and creating an event are separate actions. The all-day lane token is now `AllDayRowHeight`. See the [Scheduler upgrade guide](https://github.com/jrfrigat/Flare/blob/main/docs/en/scheduler.md#upgrading-from-0520).

### Changed

- Components share flattened theme tokens, and unchanged theme inputs reuse their generated CSS. Semantic colors reuse their CSS class strings.
- Plain `FlareText` renders without managed allocations after warm-up, including when it inherits typography. Buttons and checkboxes allocate less during rendering and updates. Checkboxes without a label or error retain less memory.
- Built-in fields with standard validation output refresh when their displayed error changes. In a Chromium WebAssembly benchmark with 80 fields, one edit that produced a new validation error allocated about 80% less. Date and time pickers, `FlareNumericField` and `FlareMaskedField` allocate less during text entry.
- Tables reuse grouping buffers, and DataGrid builds fewer temporary objects for rows and cells. Virtual lists read `IReadOnlyList<T>` items without copying the entire source. Transfer and Kanban allocate less when updating their items or moving them.
- Charts reuse drawing and category hit geometry when its inputs match. Gantt reuses row layout during scrolling, and gauges reuse scale marks when only the reading changes. Calendar reuses its month data, and Scheduler allocates less when switching views or editing events.

### Fixed

- Flare packages accept .NET 10 Blazor and localization dependencies from 10.0.0 onward, so applications can keep their chosen 10.0.x patch.
- Concurrent JS module requests share a single import. A viewport subscription is released if its initial callback fails. Fields detach from the previous `EditContext` when the context changes.

## [0.52.0] - 2026-11-05

### Added

- Scoped live localization through `IFlareLocalization` and `FlareLocalizationProvider`: standard `IStringLocalizer<T>` application overrides, partial additional languages and separate UI/format cultures across core and add-on packages. Gallery demonstrates switching without reload while preserving open editors and popups; the EN/RU localization guide covers hosting and migration.
- `Flare.Components.Scheduler` provides seven calendar views, windowed providers over application models, resources, templates and cancellable editing. It composes Calendar, Gantt and the shared drag/resize controls. Backend occurrences work without an RFC dependency; `Flare.Components.Scheduler.Ical` adds optional bounded local recurrence. See the EN/RU Scheduler guide and Gallery examples.
- `CssVarMap.FlattenTokens` maps independent `[CssVar]` records into the normal theme token map, without a core dependency on component packages. Gantt and the other add-ons expose typed override records.
- `FlareDialogCloseGuard` confirms discarding unsaved changes, using the surrounding `EditContext` or an explicit flag, localized default text, and optional custom labels or confirmation handler. `DialogCloseContext` lets content register its own guards. Gallery examples and the EN/RU dialog guide cover editing, saving, cancelling and navigation.
- `FlareEmptyState.HeadingLevel` sets the level of the title's heading, 1 to 6, so an empty state right under a page's `h1` can be an `h2` and the outline skips no level; the default stays 3 and the title looks the same at every level.
- `TabsTokens.InactiveHoverColor` (`--flare-tabs-inactive-hover-color`) colors an inactive tab's label and icon under the pointer; it defaults to the resting inactive color, and Material Design 3 Expressive sets on-surface as its spec asks.
- `ListTokens.ItemRadiusHover`, `ItemRadiusFocus`, `ItemRadiusPressed` and `ItemRadiusSelected` give a list row its shape per state; each defaults to the resting `ItemRadius`. Material Design 3 Expressive rows now rest at 4dp, round to 12dp under the pointer and to 16dp when focused, pressed or selected, as its spec asks.
- `TabsTokens.OutlinedStripBg`, `OutlinedTabRadius`, `OutlinedBorderColor`, `OutlinedActiveBg` and `OutlinedIndicatorColor` let a theme reshape `Outlined` tabs: the plane behind the strip, the top corners, the frame, the fill of the active tab and an accent line inside it. The defaults keep today's folder tabs, so a recessed strip with frameless filled tabs and an accent line is now a theme choice rather than app CSS.

### Changed

- Gallery's obsolete custom-theme editor and its navigation/search entries have been removed. The library's theme APIs and customization examples remain available.
- Add-on component tokens now fall back to semantic base tokens where used, and inherit `DesignTokens.Extended` or theme-service overrides. Themes need no add-on-specific values. QR and barcode scan colors retain their scan-safe defaults.
- **Breaking:** IDE resizing uses `FlareSplitter`; remove direct `IIdeJsService`/`IdeJsService` and `flare-ide.js` usages. `AddFlareIde` remains compatible; shared interaction services come from `AddFlare`. Theme customizations targeting the removed private IDE resizer classes should use Splitter tokens.
- **Breaking:** Replace `FlareGantt.Texts`, `EffectiveTexts` and `GanttTexts` with standard application localizers for `GanttStrings`. Captions and announcements follow the scoped UI culture; `GanttStrings.Describe` accepts an optional localizer. Date/number defaults follow the formatting culture, with explicit component `Culture` taking priority. Null dialog/IDE captions and QueryBuilder `Labels` select live resource defaults; explicit strings remain application-owned. See the localization migration guide.

- **Breaking:** replace `FlareDialogInstance` and `DialogReference` `Close`/`Cancel` calls with awaited `CloseAsync`/`CancelAsync`. They now consult `BeforeClose` and registered guards, return whether closure was accepted, and retain the first accepted result. Inline dialogs expose `CloseAsync`; internal navigation uses the same guards through the new `Programmatic` and `Navigation` close reasons.
- The add-on packages (Barcode, Carousel, Gantt, IDE, Kanban, Media, QrCode, Query, RichTextEditor, Transfer) are marked trimmable, so a WebAssembly app publishing with trimming drops what it does not use from them as it already did from the core; in the Gallery, which uses all ten, they shrink from 166 KB to 156 KB compressed.

### Fixed

- BottomNav wrap mode shares width according to caption content so five destinations remain readable at 200% text. `BottomNavTokens.LabelLineHeight` defaults to the base label-medium typography and controls the label, expanded bar and pinned spacer together.
- Link buttons prevent Space from scrolling the page even when disabled or when the key repeats, without activating a disabled button or dispatching duplicate clicks.
- After a Select popup closes inside a dialog or drawer, the next Escape reaches its parent immediately, including the Server interval before popup-layer cleanup completes.
- The API reference includes inherited component commands, including FileUpload upload/cancel/retry/remove and field focus methods. Generic signatures and inherited XML comments resolve correctly, overridden/hidden methods appear once, and framework/lifecycle methods stay out of the command list.
- Gallery's missing-route page follows the selected language and provides a localized page title.
- Shortcuts dispatch only to their owning component, isolating Server circuits. Multiple and nested scopes keep working when another scope is removed or its keys change. Custom `IUiJsService` adapters must now accept the owner id in shortcut registration/removal; the static `FlareShortcutEntry.HandleKeyDown` entry point has been removed.
- Field captions now use native label associations or appropriate ARIA/group names. Select, MultiSelect, TagField, Slider and DateRangePicker no longer emit unassociated labels; native field labels can be clicked to focus their controls.
- FileUpload prevents file-drop navigation and forwards dropped files through the regular InputFile pipeline. Queued progress no longer renders an invalid attribute, selecting the same file again works, retries requested during an active queue run are processed, and removed/disposed queued work is not uploaded.
- Gallery no longer requests the nonexistent scoped stylesheet `Flare.Gallery.styles.css`.
- Calendar indexes its events once per parameter update, including the twelve-month view. SignaturePad resolves semantic stroke colors against the current theme for every new stroke and applies changed stroke parameters after rendering.
- Dialogs, sheets, confirm/alert/prompt windows, drawers, overlays and other backdrop surfaces require both press and release on the same backdrop before dismissing. Selecting text or dragging from content onto the backdrop no longer closes the surface.
- A query opened in `FlareQueryBuilder` keeps the grouping and ordering of each function-call column: two calls of the same function on different fields (`lower(r.route)`, `lower(r.method)`) are no longer both grouped, and an ordering by a call without an output name is no longer dropped.
- `FlareDataGrid`'s status region states the new row count when the page hands it another `Items` list, as it does after a column filter, instead of keeping the count from before; the first render and an unchanged count announce nothing.
- `FlareTabs` with `HeaderStart`/`HeaderEnd` no longer flips its end zone between lines on a narrow screen: the scroll arrows and the tab bar now share one item of the row, so showing the arrows only takes room from the bar instead of pushing the end zone onto the next line, which then made room, hid the arrows and pulled the zone back.
- A click on the title or any other text inside `FlareDataGrid`'s column filter menu no longer closes the menu: the browser handed focus to the grid's table outside the menu, and that counted as leaving it.

## [0.51.0] - 2026-10-23

### Added

- `FlareColor.OnCssValue` gives the readable color drawn on an accent or status role (`var(--flare-color-on-primary)` for `Primary`), and `null` for the other roles and custom colors.

### Changed

- A `FlareOverlay` stands on the shared layer ladder's modal rung (`--flare-z-modal`) and dims by the theme's scrim opacity (`--flare-scrim-opacity`) by default, so toasts, tooltips and a dragged item stay above it and every backdrop of a theme matches; `--flare-overlay-scrim-layer` and `--flare-overlay-scrim-opacity` are no longer required theme tokens, and an explicit `ZIndex` or `Opacity` still wins.
- `TabsTokens.PrimaryIndicatorInset` defaults to a step of the shared spacing scale and is no longer a required theme token.
- For theme authors: 0.49.0 and 0.50.0 made a theme that builds `DesignTokens` from scratch set new members, and the compiler reports each one missing as CS9035. Since 0.49.0: `EmptyState` (`IconOpacity`, `DescriptionMaxWidth`) and the avatar sizes and text sizes (`SizeXs`-`SizeXl`, `FontXs`-`FontXl`). Since 0.50.0: `Carousel` (`ArrowBlur`), the tab part sizes (`ScrollIconSize`, `CloseSize`, `CloseIconSize`, `BadgeSize`) and `SpacingTokens.S20`. A theme derived from a shipped one with `with { ... }` inherits all of them; the overlay layer and opacity and the tab indicator inset now have defaults.
- Alert and snackbar intents default to the status containers (`--flare-color-success-container`, `-warning-container`, `-info-container`) in a theme that does not set them. Material Design 2 and 3, Aero and Liquid Glass keep the accent containers they drew before; Visual Studio's alerts now match its snackbar.
- Keyboard reordering in `FlareDataGrid` and `FlareTreeView` is `Alt+ArrowUp`/`Alt+ArrowDown`, which moves the focused row or item one place at once, the way editors move a line. The 0.49.0 pick-up step on `Alt+Space` is gone: Windows opens the window menu on that chord before the page can refuse it.
- `FlareText` keeps only the spacing parameters (`Padding`, `Margin` and their per-side forms) and a `MaxWidth` for the measure of its lines. The size, flex, overflow, paint, position, containment and `FillHeight` parameters 0.49.0 gave it belong to the box around the text: wrap the text in a `FlareStack` that takes them. Razor passes an unknown parameter through as an HTML attribute instead of failing the build, so search for these names on `FlareText` when upgrading. A text run that sets none of these builds no style string any more.

### Fixed

- On a right-to-left page, `FlarePagination`'s Previous, Next, First and Last chevrons point the way the page reads again: the 0.49.0 flip turned back the arrows the browser already mirrors.
- `TokensToCss.Minify` keeps the space before a pseudo-class, so a descendant selector such as `.a :hover` no longer turns into `.a:hover`.
- A grouped `FlareTable` expands and collapses each group with a native button that takes focus, answers Enter and Space and reports `aria-expanded`; a collapsed group's chevron points along the reading direction instead of up. Its `Columns` header cells carry `scope="col"`, and a group row there spans the column count instead of `ColSpan`.

## [0.50.0] - 2026-10-23

### Added

- `FlareDateTimePicker.Inline` renders the calendar and time pane under the field instead of in a popup: no toggle, no scrim, no focus trap, and OK commits without closing.

### Changed

- `TimePickerVariant.List` now draws a real list of times in `FlareDateTimePicker`'s time pane, with the same rows, keyboard handling and scrolling as `FlareTimePicker`, instead of falling back to number fields.
- `MinuteStep` now applies to every way a minute is entered - number fields, keyboard entry and the clock dial - in both `FlareDateTimePicker` and `FlareTimePicker`; `HourStep` stays on the number fields and columns because a 12-hour dial's 1-12 cells have no stepped grid.

- `FlareCheckbox.Value` is `TValue` and `ValueChanged` is `EventCallback<TValue>` instead of nullable, so a two-state checkbox no longer reads as nullable in the API reference; a handler now names `bool` or `bool?` explicitly.
- The query designer's captions come from the package's English and Russian resources and follow the current UI culture through `QueryBuilderLabels.Default` and the new `QueryBuilderLabels.For(culture)`, while the AND and OR connectors stay query-language tokens.
- IDE components take their accessible names and default labels from the package's English and Russian resources and follow the current UI culture; a label the host passes explicitly still wins.
- `FlareCarousel` takes its container, arrow and dot geometry, colors and focus ring from `CarouselTokens`, and the new `--flare-spacing-20` step (2.5rem) sizes the arrows from the shared spacing scale.
- A `FlareButton` with a text label takes a themed minimum width from `ButtonTokens.MinWidth`; icon-only buttons and the buttons inside composite controls are exempt, and Material Design 2 sets the redline 64px.
- An extended `FlareFloatingActionButton` with a label takes its own block and inline padding from `FabTokens`, so Material Design 2 draws it 48px tall instead of deriving 56px from the circular FAB's padding.
- The tab strip's scroll arrow, close control, badge and primary-indicator inset take their sizes from `TabsTokens` instead of literals in the core stylesheet.
- The Gantt's scale rows, tree toggle, drag handles and legend samples take their sizes from the spacing scale, and its hairline legend rules from the border token; the scale height and connector weight remain the chart's own geometry.
- `ProgressTokens.TrackColor` defaults to the secondary container role, so a theme no longer has to set the unfilled track.
- Alert severities, the filled, tonal and elevated button variants and the FAB paint through their own tokens (`--flare-alert-{info,success,warning,error}-{bg,color,border}`, `--flare-btn-{filled,tonal,elevated}-*`, `--flare-fab-*`), whose defaults are the roles the core drew before; Fluent UI 2 paints alert severities on its status containers, like its snackbar.
- The time picker's selected cell, active hour/minute field and selected AM/PM button, and the colour picker's accent and focus ring, paint through their own tokens (`--flare-timepicker-selected-*`, `--flare-timepicker-period-selected-*`, `--flare-colorpicker-accent`, `--flare-colorpicker-focus-ring`); the defaults are the roles the core drew before.
- The DataGrid's group-count chip, filter counter, AND/OR connector, filter-group rail and editing-row paint come from `DataGridTokens`, whose defaults keep the previous roles; the selected row still uses the shared selected layer.

### Fixed

- On a right-to-left page, a panel placed at the `LeftStart`, `LeftEnd`, `RightStart` or `RightEnd` side lines up its top or bottom edge with the anchor instead of the opposite one: start and end follow the writing direction only on the top and bottom sides.
- A virtualized `FlareGantt` follows a scrolling ancestor outside its own scroll box, including nested containers, instead of keeping a stale row window.
- `FlareCalendar` exposes a real accessibility grid - weekly rows, full-name column headers and `aria-selected` cells - and announces the displayed month, without changing its layout.

## [0.49.0] - 2026-10-21

### Added

- `flare-query-container` makes an element the container its children's container-width utilities measure, and `flare-hidden--container-below-md` hides a child when that container is narrower than the md breakpoint even on a wide viewport - a documentation aside yields its width to the content once the chrome around it grows at 200% text.
- `FlareBottomNav.LabelMode="Wrap"` gives each item label up to two lines and grows the bar, and the space a pinned bar reserves, to the height those lines need, so the labels of a narrow bar stay readable at 200% text.
- `--flare-layout-appbar-control-max-size` sets the ceiling for an icon control in the layout app bar and for the glyph inside it, and defaults to the bar's height, so a bar stays one row when the root font size grows.
- `FlareListItem.Mono` renders its text in the monospace font, so an identifier keeps the item's title slot and row typography.
- `FlareSkeleton.Announce` marks one placeholder as the loading indicator of its region.
- Data grid rows and tree items reorder from the keyboard with `Alt+Space` to pick up or put down and `Alt+ArrowUp`/`Alt+ArrowDown` to move, without taking over the keys those surfaces use for selection, navigation and expanding.
- `FlareOverlay.OnBackdropClick` fires only when the backdrop is clicked, so an action inside the content no longer dismisses the surface; `OnClick` keeps its surface-wide bubbling.
- `FlareSkeleton` draws a visible Rect placeholder with no sizes of its own: the height comes from the new `--flare-skeleton-rect-height` token, one line of body text by default, and an explicit `Height` or `Width` still wins.
- `--flare-scroll-top-panel-offset` reserves the height of an app's own bottom bar under the scroll-to-top button, so the button sits above that bar instead of on top of it.
- A `FlareEmptyState` takes its icon opacity and description width from `--flare-empty-state-icon-opacity` and `--flare-empty-state-description-max-width`, so a theme sets them without app CSS.
- `--flare-fab-menu-offset` sets the distance between a floating action button and its menu, so a theme tunes the gap without a CSS override.
- `FlareSpacer` takes a `Height` and `Width` from the spacing scale (or an explicit value), so a fixed gap is a parameter instead of an empty styled paragraph.
- `FlareSection` gives a page a named section: a heading at the requested level, an anchor id and `aria-labelledby`, while the look of the heading stays the theme's typography role.
- `FlareStack` and `FlareCard` expose `FocusAsync()`, so a panel can take focus without a raw element.
- `FlareVisuallyHidden` renders a region that exists for assistive technology only, with an optional role and live mode.
- `FlareOnThisPage.RefreshAsync()` rescans the content for headings added or replaced after the first render, and a change to `Root`, `HeadingSelector` or `ScrollRoot` re-registers the table automatically.
- Layout boxes (`FlareStack`, `FlareGrid`, `FlareCol`, `FlareCard`, `FlareText`) take padding and margin on every side (including logical inline start/end), size bounds, `FlexGrow`, `Overflow`, `MaxHeight`, `Background`/`Foreground`, `Sticky` and `Relative` as parameters, so a page lays itself out without inline CSS.
- `FlareText.Inherit` renders a run in the surrounding typography, `Block` makes an inherited run start its own line, and `LetterSpacing` adjusts display tracking - the three pieces an inline `<strong>`, `<code>` or custom heading needed.
- `FlareTable.Columns` and `FlareTableColumn<TItem>` describe a typed table by header, field or cell template, with `FooterCells` for totals, so the table renders its own `thead`/`tbody`/`tfoot` instead of asking the page for raw table markup.
- `FlareIdeLayout.Height` sizes the IDE frame as a CSS length, so the layout can be one panel of a page instead of always filling the viewport.
- `FlareSlider.Length` sets the slider's length along its axis, so a vertical slider or a fixed-width horizontal one no longer needs an inline token override.
- `BreadcrumbItem.Icon` puts an icon before an item's label, so a trail can start with a home glyph without hand-written list markup.
- `FlareColorScope` makes a custom or dynamic `FlareColor` the local color of a subtree, publishing `--fc-main`, `--fc-on`, `--fc-container` and `--fc-on-container` to its descendants.
- `FlareStack.RootElement` and `FlareCard.RootElement` hand out the rendered element for JS interop that observes or measures the component.
- Layout boxes also take `Contain` (e.g. `layout paint` to pin a fixed app bar to a frame) and `FlareProgressCircular.Diameter` sizes one ring beyond the shared size step.
- Layout boxes take `FlexBasis`, and `FlareStack.Block` lays its children out in normal block flow while keeping the box parameters.
- `FlareOnThisPage` takes the layout box parameters itself (sticky rail, width, max height, overflow), so an empty table of contents no longer reserves a column.

### Changed

- `FlareAvatar` takes its five diameters and text sizes from the theme (`--flare-avatar-size-*` and `--flare-avatar-font-*`), and an avatar group uses the theme's overlap unless `Spacing` is set.
- A `FlareOverlay` takes its stacking layer and backdrop opacity from the theme (`--flare-overlay-scrim-layer` and `--flare-overlay-scrim-opacity`); an explicit `ZIndex` or `Opacity` still wins.
- `FlareTransfer` panel titles follow the interface language instead of fixed English text; `SourceTitle` and `TargetTitle` fall back to the localized default when not set.
- A `FlareSkeleton` is decorative by default and no longer announces itself; set `Announce` or put one status on the loading region.
- The `FlareChip` body is a native button and the close button is its sibling; a selectable chip announces `aria-pressed`, and Enter or Space on the close button no longer toggles the chip.
- `FlareListItem` stays a list item and moves its click action into a native button, announcing selection with `aria-pressed`, or `aria-current` on a static selected item.
- An icon-only `FlareButton` keeps its square shape while `Loading` is true.
- A 360px `FlareLayoutAppBar` keeps its brand, the color-mode toggle and two icon buttons on one row at 200% text: the icon controls stop at the bar's height and the title truncates instead of sliding under the trailing block.
- The active indicator pill in `FlareBottomNav` is capped at its item's width instead of painting over the neighbouring items at a large root font size.
- A `FlareMeter` legend takes its swatch size from the spacing scale and its value weight from label-medium, so each theme's own type scale reaches the legend instead of a fixed weight.
- A `FlarePasswordField` judges the password once per render, so a custom `StrengthEvaluator` runs a single time and the meter, its colour and the announced text always agree.
- A disabled `FlareNavLink` drops its `href`, reports `aria-disabled` and leaves the tab order.
- A `FlareResizable` handle shows a splitter-style grip at rest, so the drag zone is findable without hover and on touch.
- `FlareProgressCircular.Diameter` sizes the ring through its size variable, so a theme-drawn wave scales with the ring instead of being masked to the step size.

### Fixed

- The Material Design 3 circular progress stroke no longer grows to 8px at Lg while Xl stays at 5px: the ramp is 3/3/4/4/5 and a guard checks every theme never shrinks the ring or its stroke as the step grows.
- `FlarePagination` draws its Previous/Next chevrons in the reading direction and spaces the rows selector with a logical margin.
- `FlareNavMenu` mirrors the group indent, chevron and active bar in RTL through logical properties.
- `FlareChip` mirrors the leading avatar and close-button spacing in RTL, and the avatar inset is a component token instead of a literal.
- A disabled or loading `FlareButton` rendered as a link no longer invokes its click handler and uses the same disabled paint as the native button.
- A `FlareNavLink` in a mini-rail keeps its label in the accessibility tree without a `Tooltip`; the labeled rail still shows the caption.
- `FlareOverlay` applies `Opacity` to its backdrop only, so the content stays fully opaque and usable at any opacity.
- `FlareEmptyState` forwards `Style` and additional attributes to its root, and consumer attributes can replace its region role and live setting.
- A `FlarePagination` info line no longer reads backwards when `PageSize` is not set: the page size is derived from `TotalItems` and `TotalPages`, and a current page outside the range is clamped.
- A `FlareTocLink` refuses a script-bearing `Href` (`javascript:`, `vbscript:`) the same way the other link components do, keeping relative, HTTP(S), mailto and fragment addresses.
- A `FlareButton` rendered as a link now answers Space like the button its role promises, without scrolling the page; Enter still activates it once.
- A third-party `IUiJsService` implementation compiles again: the three tab keyboard members have no-op defaults, like the rest of the optional surface, instead of forcing every custom implementation to grow new members.
- A `FlareDatePicker` entry it cannot accept - an impossible date, an incomplete one, or a date outside Min/Max/IsDateDisabled - stays in the field with a localized reason and `aria-invalid` instead of being silently replaced by the last committed value.
- The `FlareTabs` keyboard keeps working when the module that owns it cannot load: the arrows, Home and End fall back to a C# handler for as long as the module is missing, and the focus reveal no longer calls into the failed module and terminates the circuit.
- A `FlareStepper` focus reveal into a stale module that no longer has it is ignored instead of terminating the circuit.
- `FlareCarousel` follows the reading direction: the track shifts along the RTL flow, the arrows swap sides and mirror their chevrons, and the keys and swipe move the way the reader looks.
- A `FlarePagination` keeps an active page when `TotalPages` shrinks, treats zero or negative page counts as an empty bar with disabled navigation, and computes its range without integer overflow at extreme counts.
- A `FlareSkeleton` applies later changes to its class, style, extra attributes and `Announce` instead of keeping the first markup.
- A `FlareSkeleton` stops its wave and pulse under reduced motion, leaving a still placeholder; the normal mode and `Animation=None` are unchanged.
- A smooth programmatic scroll - including the `FlareScrollTop` return to the top - jumps instead when the reader asked for reduced motion, and still animates otherwise.
- `FlareOnThisPage` forwards `id`, `aria-*` and `data-*` attributes to its navigation, and `FlareTocLink.Style` styles the link itself while the indent stays on the list item.
- A `FlareDescriptionList` with `Striped` or `Bordered` styles only its own rows, so a nested list keeps its own stripes and dividers.
- A `FlareDescriptionList` fits a narrow parent: the label column gives way, long terms wrap, a `LabelWidth` is a preference rather than a floor, and a nested list keeps a width.
- A `FlareKanban` column count is announced in the interface language with the right plural form, including the Russian one/two-to-four/five-plus rules.
- A `FlareQrCode` names its image in the interface language, and the too-long notice is still an image with a localized name instead of unnamed graphics.
- A `FlareCarousel` keeps arrow keys inside a slide's fields and editors; the focused carousel and its arrow and dot controls still navigate.
- A `FlareTimeline` announces itself as a list, so its items belong to a list assistive technology can see; a nested timeline is its own list.
- A nested `FlareTimeline` keeps its own alignment and connector style, and the outer last item no longer hides its lines.
- A `FlareScrollTop` sits clear of the screen's safe area on the bottom edge and on the side it occupies, and clears the left inset in RTL, so a notch or a gesture bar no longer covers the button.
- The `FlareDataGrid` column filter menu closes on a click outside it - it is the same standard anchored popup as the rest of Flare now, so the page background, another control or Escape dismisses it without applying the filter.
- A `FlareOnThisPage` whose `Root` is not in the page shows an empty table instead of collecting every heading of the page, and a rescan replaces the previous scroll listeners.

## [0.48.0] - 2026-10-20

### Fixed

- A notification address containing a backslash is refused instead of opening another origin.
- A JavaScript module that failed to import is imported again on the next call instead of staying broken until the page reloads.
- A replaced event handler inside `InputAttributes` or `AdditionalAttributes` reaches the DOM even when a closed picker skips its parameter render.
- A theme scope carries inherited high-contrast and RTL state into its subtree and announces its own parameter changes to scoped subscribers.
- `FlareDateTimePicker`, `FlareMonthPicker`, `FlareWeekPicker`, `FlareMultiDatePicker` and `FlareTimePicker` take the accessible name from a rich `LabelContent` instead of the placeholder.
- A JSON grid export gives columns with the same title distinct keys instead of silently overwriting one value with another.
- A ribbon starts on its first enabled tab and leaves a tab that becomes disabled; an inactive tab no longer points at a panel that is not rendered.
- Gantt axis captions read the same Gregorian calendar the axis counts, and week captions follow the culture's date order instead of a fixed `dd.MM`.
- A `FlareColumn.Width` is exact: compact columns keep their width on a wide grid, columns without one share the rest, and a table whose every column declares a plain width stops at their sum instead of spreading the spare width over every column.
- A mouse click on an option of `FlareSelect` or `FlareMultiSelect` inside a dialog or drawer selects it and keeps focus in the dialog instead of closing the list before the click.
- Escape inside a select in a temporary `FlareDrawer` closes only the list first; the next Escape closes the drawer. A popup that has not registered its layer yet no longer takes the drawer down with it.
- A mini `FlareDrawer` expands when it receives keyboard focus and stays open while focus moves inside it; a modal drawer locks scrolling behind it.
- `FlareLayout`, `FlareGrid` and `FlareBottomNav` keep their content inside their containers and follow the writing direction: the bottom bar reserves the safe area, a grid falls back to its narrow container, floating drawers swap edges in right-to-left layouts, and a drawer or responsive mode changed after mount updates the layout tracks.
- `FlareResizable` and `FlareSplitter` honor their CSS minimum and maximum sizes and the writing direction, and changed edges or limits replace the drag handlers instead of stacking them.
- A long tooltip wraps inside a narrow viewport and the pointer can move onto its bubble; Escape hides it until the pointer leaves and returns. A popover keeps its style and attributes on the panel, re-places when `MatchWidth` changes, and links a click trigger's keyboard activator to the panel.
- A dialog keeps its panel on screen while dragged or resized, keeps the close button and actions reachable at narrow widths, and exposes dragging and resizing to the keyboard; its geometry comes from the theme.
- Updating a snackbar replaces its auto-hide deadline with the new lifetime, and the provider keeps its own class, style and attributes off each toast.
- An alert waits for the exit animation its theme plays before it closes, and a repeated close raises each callback once.
- Progress and meter treat non-finite values as indeterminate instead of rendering `NaN`, and very large meter weights keep their proportions.
- Breadcrumbs keep the current page when they collapse and give the keyboard a focus target among the revealed crumbs; the validation summary links each message to its control and follows a changed `EditContext`.
- Small component contracts close: a linked card runs `OnClick` alongside navigation, a radio keeps `Class` and `Style` on its root while its control attributes reach the input, a typed date commit moves the reopened calendar to it, a text divider is not `aria-hidden`, `FlareHidden` honors its inverted tiers at the extremes, and a link without `href` renders as plain text.
- The shared placement engine mirrors its preferred side in right-to-left layouts, and a tooltip dismissed with Escape stays hidden instead of reopening.

## [0.47.0] - 2026-10-20

### Added

- `FlareMultiSelect` toggles select-all from the keyboard: `Ctrl+A` (`Cmd+A` on macOS) selects or clears every visible
  enabled option while the list is open, `aria-keyshortcuts` announces the shortcut and the select-all row reports
  `aria-checked="mixed"` for a partial selection.
- `FlareRadio.InputAttributes` forwards attributes to the native radio input, while `Class`, `Style` and unmatched
  attributes land on the label; the group name, value and state attributes stay owned by the component.
- `FlareSlider` range endpoints have accessible names of their own; `RangeStartLabel` and `RangeEndLabel` override
  the localized minimum and maximum.
- `FlareSplitButton.AriaLabel` and `AriaLabelledBy` name an icon-only main action while the dropdown trigger keeps
  its own name.
- `FlareToggleGroup` is announced as a named group through `AriaLabel`/`AriaLabelledBy`; its buttons keep their own
  pressed states and the group stays deselectable or multi-select rather than becoming a radio group.

### Fixed

- A pending combobox search is canceled when the popup is dismissed, the field becomes disabled or read-only, or
  Escape closes it; the canceled result no longer reopens the list.
- `FlareCombobox` and `FlareSelect` raise `OpenChanged` when the list opens from focus, an arrow key or an async
  search, not only from a click.
- Selects and tag fields apply a changed grouping, ranking function or `MaxSelections` after the first render instead
  of keeping the policy they started with.
- An async combobox result survives a parent re-render instead of being replaced by the unfiltered source.
- `FlareTagField` stops committing, searching and opening the list once it becomes disabled or read-only; its
  `MinChars` threshold behaves the same for local and async suggestions, and suggestions are searched past the
  number rendered in the list.
- Select, multi-select and tag field `aria-labelledby` follows a rich `LabelContent`, and invalid selection fields
  report `aria-invalid`.
- `FlareSelect.InputAttributes` reaches the search input in searchable mode, not only the wrapper.
- Type-ahead in `FlareSelect` and `FlareMultiSelect` starts a new buffer after `TypeaheadResetMs` of inactivity and is
  reset by Home, End, Escape, typing and closing the list, so a later key no longer completes an old prefix.
- `FlareNumericField` lets the native number input own arrow stepping in number mode, so one press steps once; decimal
  and long values keep their precision and an overflowing value no longer turns into another number; a pasted
  percentage is parsed back into its fraction, and a pending debounce is canceled before a clamped commit.
- `FlareMaskedField` keeps its display in step when `Value`, `Pattern` or `AutoApply` changes, and an explicit
  `Placeholder` wins over the mask hint.
- `FlareRadioGroup` passes its validation error to every radio through `aria-describedby` and `aria-invalid`.
- `FlareCarousel` keeps a valid current slide when items shrink or disappear; Prev/Next and GoTo no longer leave the
  index outside the item list.
- The floating action button menu closes on Escape and returns focus to its trigger.
- A date picker keeps the calendar cursor on the date typed into the field instead of moving it elsewhere.
- A snackbar pauses its auto-hide while it has focus or the pointer is over it, so it is not removed while being read.
- A closed persistent drawer and collapsed disclosure content leave the Tab order; the drawer's focus trap follows its
  real modal state instead of the parameter that requested it.
- A collapsed navigation group returns focus to its header.
- The hidden scroll-to-top button leaves the Tab order.
- Chip selection classes stay in step when the group's selection changes.
- A menu opens its submenus from the keyboard and keeps Escape inside the open submenu; Enter and Space activate
  menu items, and Tab releases the menu; a link item activates through the link itself.
- Closing a submenu with the pointer clears its item registrations, so the next open does not mix in stale entries;
  items removed from an open menu leave the keyboard registry and the focus moves to a surviving item.
- An open `FlareMenu` releases its placement layer when it is removed from the page, so listeners and top-layer
  registrations do not outlive it.
- Nested actions inside a clickable card no longer activate the card, and link attributes stay on the card's link.
- A popover closes on Escape through the shared overlay layer; a tooltip's description follows the focusable trigger
  and stays current when it is replaced.
- The file upload zone shows the theme's focus ring when reached from the keyboard.
- A selected chip in `FlareMultiSelect` can be removed even when its option is disabled; `ValuesChanged` is raised
  only when the selection actually changes.
- `FlareOtpField` ignores Delete, Backspace, typing and paste while it is read-only or disabled. Deleting a middle
  digit keeps that cell in place, and an autofilled or pasted full code fills the cells from the focused one, clears
  the old tail and completes once.
- Both panes of `FlareTransfer` are named listboxes with a single tab stop; arrows, Home/End and Space/Enter select
  rows from the keyboard.
- `FlareCheckbox` and `FlareSwitch` pass `InputAttributes` to their native input and announce a validation error
  through `aria-describedby`/`aria-invalid` without adding the error to the accessible name. The checkbox's `Color`
  now also paints the indeterminate state, with the matching on-color.
- The switch handle follows the writing direction and keeps its centre while pressed in RTL.
- The clear button of a `FlareSelect` or `FlareMultiSelect` sits next to the expand arrow at the trailing edge
  instead of floating in the middle of a wide field.
- A `FlareColumn` whose `Title` changes after the first render (a language switch) updates the grid header and the
  column lists instead of keeping the old title.
- A slider's label, helper text and validation error are linked to its handles through
  `aria-labelledby`/`aria-describedby`, and an invalid slider reports `aria-invalid`.
- A collapsible `FlareButtonGroup` renders its overflow panel without duplicate ids, keeps a controlled toggle in
  step across the fold and returns focus to the group when the fold disappears.
- The FAB speed dial has a full keyboard contract: Enter/Space opens it, arrows and Home/End move between enabled
  actions, Escape closes it and returns focus, and Tab leaves it.
- The FAB speed dial is placed by the shared overlay engine, so it leaves a clipping ancestor, flips when the
  preferred side has no room, stays inside the viewport, wraps long labels and follows the writing direction for
  Start/End; a pinned FAB keeps clear of safe-area insets.
- A single-select `FlareToggleGroup` can represent "nothing selected": a nullable value type (`int?`, an enum or
  `Guid?`) makes the default an ordinary choice and clearing yields null, while a non-nullable value type throws
  with guidance instead of silently selecting its default.
- The rich text editor's toolbar labels and its link field's accessible name follow the current UI culture; English
  and Russian are filled in.
- The video player's controls follow the current UI culture, and the fullscreen button announces whether it enters
  or leaves fullscreen.
- A selection over `MaxFiles` no longer breaks the upload change event, and every file a limit keeps out is
  explained with a localized alert next to the control; a selection with nothing usable leaves the previous files
  and queue untouched.
- `FlareUploadFileList` forwards `Class`, `Style`, `id`, `aria-label` and unmatched attributes to its list element.
- The split button's outer corners follow the writing direction in right-to-left layouts.
- A horizontal `FlareForm` places labels and controls in a grid with the controls aligned, an inline form aligns
  its fields, and a narrow viewport stacks them so the form does not overflow.
- A link (`Href`) button reports its toggle state through `aria-pressed`, as the button element does.
- An accordion panel opened by its parent takes the single-expand slot, a removed panel no longer blocks the next
  toggle, and switching to single expand keeps the last opened panel while honouring a panel's veto.
- Accordion, collapse and menu-item titles align to the text direction, and a submenu chevron points at the side
  its flyout opens on in right-to-left.
- The segmented toggle group's frame, seam and rounded ends follow the writing direction; a selected single
  segment keeps its corners, and a vertical single segment uses the vertical radius token.
- A card that is both a link and a selectable control is rejected with an explanation instead of silently
  dropping the selection.
- A pending debounced write in a text input is canceled by a commit, an external value change, disabling the
  field or changing the debounce, so older text no longer lands late.
- `FlareTextInput` forwards its `Class` to the input or textarea beside `ControlClass`.
- An avatar picks up later changes to `Class`, `Style` and unmatched attributes, and a group shows an avatar
  that was hidden when its `Max` grows.
- An avatar whose image fails to load falls back to its initials, fallback content or icon; a new source is
  tried again.
- Avatar initials split on any whitespace and keep whole text elements, so repeated spaces, tabs, surrogate
  pairs and combining marks no longer break them.
- `FlareTextArea` hides the manual resize handle while `AutoGrow` is on and restores the `Resize` setting when it
  is turned off.
- `AutoGrow` with `MaxLines` caps the text area at the real text lines for its size and typography, with the
  theme's padding included.
- Badge offsets come from the theme's tokens in all four origins for counts and dots, instead of fixed corner
  values.
- `FlarePasswordField.InputAttributes` reaches the native password input, so `name`, `form`, `autofocus` and
  `aria-*` work there.
- A standalone badge follows the same size scale as a corner badge at every size, and a dot stays round.
- The password reveal button is disabled together with the field; a read-only field still allows revealing.

## [0.46.0] - 2026-10-18

### Added

- `TypographyTokens.WeightBold` (`--flare-font-weight-bold`), the weight for emphasis such as an active navigation
  label. It is `required`: a theme that builds `TypographyTokens` from scratch has to set it.

### Changed

- A component token that base tokens express is no longer `required`: 422 of them now default to their base
  token, for example `AccordionTokens.HeaderBg` to `var(--flare-color-surface)` and `MenuTokens.ItemGap` to
  `var(--flare-spacing-6)`. A size or type grid is optional as a whole, and every step reads from one type role
  or one step of a base scale - `BadgeTokens.LabelSizeXs` defaults to `Typography.LabelSmall.Size`,
  `BottomNavTokens.LabelFontWeight` to `Typography.LabelMedium.Weight`. A theme whose specification differs
  states its own value. A theme sets one only to differ; the in-box themes stopped repeating
  them and look exactly as before. A theme that still sets them keeps working. Tokens with a literal value of
  their own (sizes, opacities) stay `required`.
- `FlareGantt` takes its text size, line widths and line style from the base tokens
  (`--flare-typescale-body-small-size`, `--flare-border-width`, `--flare-border-width-emphasis`,
  `--flare-border-style`), so its text follows the theme: smaller in Aero and Visual Studio, larger in Liquid
  Glass. A focused bar or expand button wears the theme's focus ring, and the bar a link starts from wears it
  dashed. `--flare-gantt-focus`, `--flare-gantt-focus-width` and `--flare-gantt-focus-offset` are gone; restyle
  the focus through `--flare-focus-ring`.
- **Breaking for custom overlay services: `IOverlayJsService` has two more members.** `PushPopupLayerAsync` and
  `RemovePopupLayerAsync` register a dismissible popup with the overlay engine, so Escape reaches the newest
  popup instead of whatever element holds the focus. The in-box `OverlayJsService` implements both; a custom
  implementation has to add them.

### Fixed

- Escape in an open `FlareMenu` inside a dialog closes the menu and keeps the dialog open. Menus and every other
  dismissible popup now register as layers of one overlay stack, and the newest layer owns Escape. The engine used
  to look for `aria-expanded` on the focused element, and a menu moves the focus into its own panel, so the key
  reached the dialog and left the menu open. Two open popups close one at a time, the top one first.
- Removing a component runs its `IDisposable` cleanup. Blazor calls only `DisposeAsync` when a component
  implements both contracts, so overriding `Dispose` alone did nothing; a removed `FlareRibbon` tab, for example,
  left the ribbon with no active tab.
- Closing a dialog right after opening it no longer leaves the page scroll locked. Registration of the scroll lock
  and the focus trap crosses an asynchronous gap, and a close that landed in that gap released nothing. Opening
  and closing are serialized now, and a registration that fails releases what it has already taken.
- A collapsed `FlareNavGroup` takes its items out of the Tab order with `inert`; `aria-hidden` stopped screen
  readers, but the keyboard still walked into the hidden links.
- A virtualized `FlareGanttPanel` draws a dependency only when both of its rows are drawn. A link that reached
  outside the window used to produce a line from a row that was not on screen.

## [0.45.0] - 2026-10-17

### Added

- `FlareToggleGroup.FullWidth` stretches the group across its container with equal segments. A label longer than
  its segment is shortened with an ellipsis; without `FullWidth` the group keeps scrolling as before.
- `ProgressTokens.TrackColor` (`--flare-progress-track-color`) sets the color of the unfilled track of linear and
  circular progress, so a theme can change it without changing a palette role. It is required: a custom theme
  built with `new ProgressTokens { ... }` has to set it (the in-box themes keep the secondary-container color).
- `FlareDataTree` works from the keyboard as a WAI-ARIA tree: `AriaLabel` names it, one row is in the Tab order,
  the arrow keys, Home and End move between visible rows (scrolling a virtualized row into view), Right and Left
  open, close and walk the hierarchy, and Enter or Space act like a click. The expand button left the Tab order.
- `FlareRibbon` tabs work from the keyboard: Left and Right (mirrored in right-to-left text) and Home and End move
  between the enabled tabs and open them. A disabled tab is announced as unavailable, looks dimmed and is
  skipped; the first enabled tab starts active.
- `FlareKanban.Virtual` renders only the cards in view in each column, for columns of hundreds of cards. The
  columns stretch to the board's height and scroll on their own, so the board needs a bounded height (for example
  `Style="height:70vh"`). Dragging, the drop highlight and auto-scroll work as before, and a card lands beside the
  one it was dropped on even in a column scrolled to its middle. Keyboard moves reach the cards currently
  rendered. `VirtualItemSize` and `OverscanCount` tune the window.
- `FlareStat` shows one labelled metric: `Label`, `Value`, `Unit`, `Icon`, a `Delta` colored by `DeltaColor`
  (Success, Warning, Error, Info or a custom color) and a `Caption`, in three `Size` steps; `LabelContent` and
  `CaptionContent` take markup instead of text. Screen readers name it "label: value unit". It is the content,
  not the surface: put it in a `FlareCard` for a tile and lay tiles out with `FlareGrid`.
- `FlarePageHeader` is the top of a page: an `Eyebrow` (or `EyebrowContent`, such as a `FlareBreadcrumb`), a
  `Title` rendered as a real heading (`HeadingLevel`, h1 by default), a `Description` and `ActionsContent`. A
  header narrower than 600px shrinks the title and moves the actions under the text - measured on the header,
  so it works in a narrow column too. `PageHeaderTokens` set its padding, gaps, background, bottom border and
  the eyebrow's casing (capitals in Material Design 2). The record is required on `DesignTokens`: a custom
  theme built with `new DesignTokens { ... }` has to set `PageHeader`.
- `IFlareNotifications` shows a system notification from the open page, without a JS module of the
  application's own: `GetPermissionAsync`, `RequestPermissionAsync` and `ShowAsync` with a
  `BrowserNotification` (title, text, tag, icon and the address a click opens). A click brings the tab forward
  and opens an address in the app without reloading it. A missing permission, a browser without notifications
  or a page that is not interactive yet is reported in `NotificationShowResult` instead of thrown. `AddFlare`
  registers it.
- `FlareSplitter.Value` turns the splitter into the control of one length, such as a sticky header column that
  many elements read, instead of the split between its two neighbours. The browser writes the size to
  `ValueVariable` on the `ValueScope` ancestor while the pointer moves, and `OnSizeChanged` reports it once when
  the drag, key or step ends. Home and a double click restore `DefaultValue`.
- `FlareResizable` and `FlareSplitter` resize without dragging. The resizable handle is a focusable separator
  with decrease and increase buttons; the splitter takes the arrow keys with its `KeyboardStep`, reports its size
  to screen readers and offers -/+ step targets for the pointer.
- `TreeFlattener.Flatten` turns a hierarchy into the visible rows of a tree view, with depth and expansion; the
  tree data grid uses it.
- New package `Flare.Components.Gantt`: `FlareGantt` lays out a task tree, people, rooms or machines in time on one
  axis, with several panels sharing the scale, the scroll and the selection (`FlareGanttPanel`), dependencies with
  cascading and the critical path, summary bars, cells, regions, markers, an endless axis and virtualization.
  Bars move, resize and link with the pointer or the keyboard; the chart proposes changes and the application
  applies them. Register it with `AddFlareGantt()` and link `_content/Flare.Components.Gantt/css/gantt.css`.
  Its look is a set of `--flare-gantt-*` variables with defaults from the theme's semantic tokens, so a theme sets
  nothing for it; set them on `.flare-gantt` to restyle the chart.

### Fixed

- `FlareSplitter` applies `MinSize` and `MaxSize` changed after the first render; before, the limits it was
  registered with stayed in force.
- The `FlareIdeLayout` panel divider has a localized name, announces the region size, can be dragged with a
  finger or a pen as well as a mouse, offers a 24px grab area around its 5px line and shows a focus ring.
- Several `FlareToolPanel` components in one `FlareIdeLayout` region no longer re-render the layout endlessly. The
  collapsed rail lists every panel of the region, and the region floats only when all of its panels use auto-hide.
  The panels share the region's height and each scrolls its own content, so a long list in one of them no longer
  scrolls the whole region.
- Closing a dialog returns focus to the element that opened it, also when a field inside the dialog took autofocus.
  When that element is gone, focus moves to its nearest remaining container instead of the page body.
- Escape in an open select, combobox or menu button inside a dialog closes only that popup and keeps the dialog
  open.
- In high-contrast mode the page and the app root carry the same mode classes (`flare-mode-high-contrast` and
  `flare-mode-dark`), so menus, dialogs and toasts portaled to the body match the app. A palette without its own
  high-contrast scheme falls back to its dark colors instead of light ones, and the first frame painted before
  .NET starts honours a saved high-contrast mode.
- Selection, checked and pressed states are announced as "true" or "false" in `FlareSwitch`, `FlareCalendar`,
  `FlareCarousel`, `FlareTransfer` and the IDE tab strips (`FlareDocumentTabs`, `FlareRibbon`, `FlareSheetTabs`);
  they used to render an empty value or nothing. A collapsed `FlareNavGroup` hides its items from assistive
  technology, and an expanded one no longer carries `aria-hidden`.
- A card title or subtitle written as one long word wraps inside `FlareCardHeader` instead of running past the
  card; the avatar and the action keep their place.
- A button in the `Leading` or `Trailing` slot of a clickable `FlareListItem` no longer activates the item as
  well, whether it is clicked or pressed with Enter or Space.
- `FlareStepper` step indicators work from the keyboard: the arrow keys (mirrored in right-to-left text), Home and
  End move the focus between available steps without activating them. Several steppers on one page no longer share
  element ids, `GoTo` on an empty stepper no longer throws, long labels fit a narrow container, the vertical
  connector follows right-to-left text and the indicator size, and indicators stay in line with their connectors
  when labels differ in height.
- `FlareTabs`: the arrow keys activate and focus the next available tab by orientation and text direction, and the
  strip scrolls only itself to show it. The close button is no longer nested inside the tab button, and the focus
  moves to a neighbour after closing. The strip scrolls correctly in right-to-left text, `FlareTab` passes
  `Class`, `Style` and other attributes to its panel, and changed parameters such as `Lazy` take effect.
- `FlareConfirmDialogProvider` uses the shared modal: the focus stays inside and returns to the opener, Escape
  dismisses it, and a second `ConfirmAsync` waits for the first instead of losing its answer.
  `FlareMessageBoxProvider` returns an empty prompt as entered and gives every request its own answer. Long content
  scrolls while the buttons stay reachable in both.
- A dialog or drawer without focusable content takes the focus on its panel, so Tab and Escape stay inside it.

## [0.44.0] - 2026-10-13

### Added

- All 13 chart types support keyboard navigation and touch details, with accessible point descriptions.
  Scatter, bubble, heat map, radar, rose and polar charts now expose point details too.
- Chart data tables include the complete data set, including scatter, bubble and heat map values.

### Changed

- Chart pointer movement updates the tooltip without rebuilding chart geometry. Legends use shared button
  behavior, including keyboard activation and the pressed state for hidden series.
- The chart Gallery provides localized English and Russian examples for every chart type, resizing,
  dialogs, empty data, gaps and long labels. Chart API documentation reflects the supported parameters.

### Fixed

- Dense charts no longer stall when moving between adjacent points: hovering preserves the SVG drawing
  and accessible data table, and updates only the active point's details.
- Chart tooltips follow the current pointer position and remain correctly placed when scrolling, resizing,
  using transformed containers or opening charts in dialogs.
- Hidden chart series no longer affect radial totals, sectors, point details or axis scaling.
- Empty, non-finite and extreme chart values, degenerate axes and single full-circle slices are handled
  consistently. Missing values produce gaps instead of misleading zero-valued points.
- Chart labels render as literal text. Long legend and tooltip labels wrap within narrow containers.
- Chart zoom gestures use chart coordinates and finish or cancel reliably. Ordinary wheel and touch
  scrolling remain available; Ctrl+wheel zooms. Keyboard focus stays within the visible zoom window.
- Message boxes keep keyboard focus inside alerts, confirmations and prompts, preserve it through queued requests,
  and restore it to the opener or a surviving container when closed. Nested dialogs retain their own focus.

## [0.43.0] - 2026-10-08

### Added

- Time-picker columns select values with the mouse wheel or touch scrolling, including short lists.
  Scrolling respects steps and bounds, stops at the ends, and leaves confirmation to OK or Enter even with AutoClose.
  `FlareTimePicker.SecondStep` controls the seconds increment (default 1).

- `FlareDatePicker.PreRenderCalendar` optionally creates the calendar with its field and retains it while closed.
  The default remains lazy. Pre-rendering shifts work to mounting and updating the field, including hidden day templates.

- The month picker gained `ParseInput`; the week and multi-date pickers gained `DayTemplate` and `Calendar`; the
  multi-date picker gained `MaxShownDates`; `FlareMonthGrid` exposes `DayContent`, `MultiSelectable` and `FocusedDate`.

### Fixed

- Available dates from adjacent months keep readable contrast and remain distinct from disabled dates.
  Selected dates retain their full selection colors when shown outside the current month.
- Liquid Glass shows a visible keyboard focus outline on calendar days, months and years.
- Floating panels remain scrollable inside short viewports when their field scrolls off screen.
- Date fields with rich labels use their visible label as the accessible name.
- Date-picker year and month selection keeps keyboard focus in the next calendar view, so arrows and Escape remain usable.
- Selected calendar days, months and years keep readable selection colors on hover in light and dark modes.
  Range highlights also remain intact in Aero and Liquid Glass.
- Calendar popups keep their edges inside narrow screens, including the placement margins.
- Reopening or closing a picker during popup placement no longer duplicates dismissal handlers or loses placement.
- Opening the time columns with Enter no longer confirms a value on the opening key's release.
- JSON grid export preserves unsigned enum values above `long.MaxValue`, including `ulong.MaxValue`.
- JSON grid export preserves arrays, string-key dictionaries, binary data and JSON DOM values.
  Complex models and custom converters use a source-generated `SerializerContext`, also accepted by
  `DataGridExporters.Json<T>(context)`. Unsupported types throw before download instead of silently losing data.

### Changed

- File upload buttons and zones hide the built-in file list by default, with or without an `Uploader`.
  Set `ShowFileList="true"` to display selected files and upload progress. Selection callbacks and transfers are unchanged.
- Date and time pickers reuse calendar dates, labels and option rendering state between interactions.
  Focusing a time input no longer rerenders its field and popup; ordinary calendar cells avoid allocating class strings.
- Date range pickers skip unchanged parameter renders while keeping mutable day templates and predicates up to date.
  Range highlighting reuses class strings when no custom day class needs to be appended.
- Popup dismissal registration and option scrolling use in-process JS calls in WebAssembly while keeping asynchronous calls for server circuits.
- **Theme registration is explicit.** Removed `FlareOptions.RegisterAllBuiltInThemes` and assembly scanning.
  Set `DefaultTheme` or call `AddFlareTheme` for each theme; use `AddFlarePalette` for standalone palettes.
  Referencing a theme package alone no longer registers it. The composition package and theme packages support trimming.

- **Floating panels serialize placement options without reflection.** Selects, comboboxes, date-time
  pickers, menus and other anchored panels avoid building JSON type metadata on their first opening.
- **The core packages are trimmable.** `Flare.Abstractions`, `Flare.Theming`, `Flare.Infrastructure` and
  `Flare.Components` are marked `IsTrimmable`, so a Release publish of a WebAssembly app drops the parts it does
  not use: about 600 KB less to download for an app with a few pickers. The grid, the form builder, dialogs and
  browser storage keep the members of the types you pass them, and the JSON export of the grid no longer needs
  reflection. `ThemeJsonSerializer` still reads the whole token graph by reflection and now says so with a trim
  warning. Generic parameters of `IDialogService`, `IBrowserStorage` and the JS service interfaces carry
  `DynamicallyAccessedMembers`; an application that implements one of them itself and trims should annotate its
  own implementation the same way.
- **A click in a picker's field opens its popup, not only the toggle.** The date, date-time, month, week,
  multi-date and time pickers open on a click in the field and leave focus there, so typing goes on: Arrow Down
  moves into the calendar or the dial, Escape closes it. Opened this way the popup is not modal until focus moves
  into it; the toggle still opens it modal with focus inside. `FlareClockDial` gains `FocusOnOpen` and
  `FocusAsync` for a host that keeps focus elsewhere.
- **The date pickers follow the culture's own calendar.** `FlareDatePicker`, `FlareDateRangePicker`,
  `FlareDateTimePicker` and `FlareMonthGrid` draw, name and write dates on the culture's calendar - Persian
  months and years for fa-IR, Um al-Qura for ar-SA - where they used to swap it for the Gregorian one; the value
  stays a `DateOnly`. The new `Calendar` parameter picks another calendar the culture offers, for example
  `new GregorianCalendar()` for the previous behaviour or `new HebrewCalendar()` for he-IL (13 months in a leap
  year, dates written in letters - the field then takes free text). `FlareMonthGrid.ViewYear` and `ViewMonth`
  are numbered on that calendar. Thai Buddhist and Japanese cultures keep the Gregorian months.
- **Breaking for custom themes: the dropdown list's height is a token.** `InputTokens` now requires
  `DropdownMaxHeight` - the tallest the option list of a select, combobox or tag field grows before it scrolls -
  where the stylesheet used to hard-code `16rem`. The built-in themes set `16rem`, so nothing moves; a custom
  theme built with `new InputTokens { }` has to set it too.
- **Breaking for custom themes: the picker panels are sized by tokens.** `DateTimePickerTokens` now requires
  `PanelMinWidth`, `DialPanelMinWidth`, `SplitPanelMinWidth`, `PaneBasis`, `DialPaneWidth` and `TimeInputWidth`;
  `TimePickerTokens` requires `PanelMinWidth`, `DialPanelMinWidth`, `ColumnMaxHeight` and `CellMinWidth`; and
  `PickerTokens` requires `WeekNumberWidth`, `RangeFieldBasis`, `RangeCalendarMaxWidth`, `RangeSeparatorSize`,
  `CalendarPanelPadding`, `HeaderGap`, `ActionHeight`, `ActionPadding`, `ActionMargin`, `ActionBorder`,
  `TodayBorder` and `TodayWeight`.
  The built-in themes set the sizes the stylesheets used to hard-code, so nothing moves; a custom theme built with
  `new ... { }` has to set them too.
- **The arrow keys in a date picker calendar move a cursor instead of changing the value.** The day is chosen with
  Enter, Space or a click, as in the date-time and range calendars; keyboard focus follows the cursor, and a month
  shown without the value or today still has one day to Tab to.
- **`IElementJsService` has two more members**, `GetSelectionAsync` and `SetValueAndCaretAsync`; an application
  that implements the interface itself has to add them.
- **`IOverlayJsService` has a new member**, `PrepareAsync`, which loads the overlay script ahead of the first popup;
  an application that implements the interface itself has to add it.

### Added

- **`FlareWeekPicker` - a week as the value.** The value is a `DateOnly`, the first day of the week; a click or
  Enter on any day picks its week, painted whole. Weeks are numbered by the culture's rule ("Week 41, 2026") or, with
  `IsoWeeks`, by ISO 8601 ("2026-W41", the ISO year); the field takes `2026-W41` or a date. `FlareMonthGrid` gains
  `IsoWeekNumbers` for its week column.
- **`FlareMultiDatePicker` - several dates as the value.** `Values` is a sorted list of `DateOnly` without repeats
  (`@bind-Values`, like the other multi-value fields): days are toggled with a click, Enter or Space in the calendar,
  on the culture's calendar, or typed as a list with `;` between the dates. `MaxCount` turns the other days off once
  reached, the field lists up to three dates and counts more, and the grid tells assistive tech it is multi-select.
- **`FlareMonthPicker` - a month as the value.** The value is a `DateOnly`, the first day of the chosen month on the
  culture's calendar (or the one `Calendar` sets), so `For`, validation and Min/Max work as for a date. The month is
  typed on a `MM.yyyy` mask in the culture's order (`yyyy/MM` for ja-JP) or picked from a month and year view in a
  popup or inline; Min/Max turn off the months outside them, and ReadOnly still browses.
- **`FlareMonthYearGrid` - the month and year views on their own, with a keyboard.** The date picker's month and
  year views now use it: the arrows, Home and End move over the months or years that can be picked, and PageUp /
  PageDown page the year or the decade.
- **`FlareClockDial.MinuteSelected`** is raised once the minute is settled (released or typed), and
  `FlareTimePicker.AutoClose` now finishes the clock dial as well as the columns.
- **`Css.Classes.TimePicker.PanelDropdown`** names the panel of the columns popup.
- **`FlareDateTimePicker.ShowSeconds`, `HourStep`, `MinuteStep` and `IsDateDisabled`** work in
  `FlareDateTimePicker`: seconds in the field and the time pane, stepped hour and minute boxes,
  and days that cannot be picked, typed or confirmed.
- **`FlareDateRangePicker.Culture`, `ReadOnly`, `StartFor` and `EndFor`**: the range picker takes a culture
  (passed to its fields), a read-only state, and a form field per end, so an `EditForm` sees both ends change and
  the calendar shows their validation messages. Without `Culture` the range calendar now follows
  `CurrentUICulture`, like its fields and the single pickers, instead of `CurrentCulture`.
- **`FlareDateRangePicker.MinDays`, `MaxDays` and `AllowDisabledDatesInRange`** limit the length of a picked
  range (both ends counted) and, when disabled days may not lie inside, stop it at the first one. The calendar,
  the fields and the presets follow the same rules; a value bound from outside is shown as it is.
- **`DayTemplate`** on `FlareDatePicker`, `FlareDateTimePicker` and `FlareDateRangePicker` fills a day cell (an
  event mark, a price) while the picker keeps the cell's button, full-date label, focus and selection; and
  **`ParseInput`** on `FlareDatePicker` and `FlareDateTimePicker` reads typed free text with your own parser.
- **Calendar keys**: Home/End move to the start/end of the week and PageUp/PageDown by a month (with Shift by a
  year) in the date, date-time and range calendars. `FlareMonthGrid.FocusedDateChanged` reports the day the
  keyboard cursor actually sits on to a custom host.
- **Keyboard entry in the time picker's clock popup.** A button in the popup switches the dial to an hour and a
  minute text field (with AM/PM on a 12-hour clock) and back, as the Material time pickers do; Min/Max apply as on
  the dial. It is on by default and `FlareTimePicker.ShowKeyboardToggle` turns it off. The fields are the new
  `FlareTimeEntry`, which a custom host can place next to `FlareClockDial`.
- **`TimePickerVariant.List`**: the time picker as a combobox over a list of times, as in Fluent UI 2. The field
  keeps focus, the arrow keys move through the times from `Min` to `Max` every `MinuteStep` minutes and Enter picks
  one; the list is the same dropdown as `FlareSelect`'s, so every theme styles it alike. The column popup now
  announces the cell the keyboard is on (`aria-activedescendant`) and outlines it.

### Fixed

- **The first popup to open no longer waits for its script, and a picker popup opens and pages faster.** The
  overlay script is fetched with the page (`flare-bootstrap.js` preloads it) and loaded as the app starts, where the
  first popup, dialog or menu used to fetch it on the click that opened it. The calendar headers and the time popup's
  buttons are plain markup with the button classes rather than `FlareButton` components, and the clock dial no
  longer formats its geometry on every render.
- **A render of the theme provider's parent no longer redraws every Flare component on the page.** The provider
  told all of them that the theme had changed each time it rendered; they now render again only when the theme,
  palette or mode really changes.
- **A date or time picker no longer redraws when its parent renders with the same values.** A page of pickers used
  to redraw every one of them whenever one committed a value, because a callback lambda is new on every render.
  This covers `FlareDatePicker`, `FlareTimePicker`, `FlareDateTimePicker`, `FlareMonthPicker`, `FlareWeekPicker`
  and `FlareMultiDatePicker`.
- **The components inside a `FlareThemeScope` see a new `Theme`, `Palette` or `Mode` set on it.** They kept the theme
  the scope started with.
Date pickers: week numbers for a culture on the Persian or Hijri calendar are counted on the Gregorian calendar the grid shows, not on the culture's own calendar.
Date picker: the month and year views turn off the months and years that lie wholly outside Min and Max, and an inline calendar moves to the month of a value its parent sets.
Date pickers: the weekday headers are now column headers inside the calendar grid and give screen readers the full day name, the month label is announced when it changes, the date picker's header button title names the view it switches to, and the selected month and year are marked with aria-pressed.
Time picker: the keyboard now drives every column of the dropdown - Up/Down step the hour, minute or second over the offered cells, Home/End jump to the ends, Enter confirms - and the clock dial is a focusable slider that Up/Down/PageUp/PageDown/Home/End move and screen readers read. The popup toggles of the date, time and date-time pickers report aria-expanded as true/false.
- **`FlareTimePicker` shows and takes a 12-hour time on a 12-hour clock.** With `Use24Hour="false"` (or a 12-hour
  culture) the field still showed and took "14:30" while the dial showed 2:30 PM. The field now reads "02:30 PM"
  with the culture's designators, and typing a or p picks the period ("0230p"). The new `Culture` parameter of
  `FlareTimePicker`, `FlareClockDial` and `FlareTimeEntry` sets the default clock and the AM/PM text; it defaults
  to the current UI culture, so an app on a 12-hour culture now gets the 12-hour field.
- **A time or date-time field locked while its popup is open takes no value from it.** When the field became disabled
  or read-only after the popup opened, OK, Clear and the time list of `FlareTimePicker` and `FlareDateTimePicker`
  still wrote a new value. They are now disabled and change nothing; the popup still closes. `ClearAsync` on a locked
  field does nothing, as on `FlareDatePicker`. A disabled `FlareDatePicker` now disables its Clear, Today and month arrows; a
  read-only one disables Clear and keeps browsing.
- **The date-time popup closes on Escape from the calendar after the field is locked.** A `FlareDateTimePicker`
  popup left open when the field became disabled or read-only ignored Escape pressed on a day. It closes now, as the
  date picker's does.
- **The time list closes on Escape after the field is locked.** A `FlareTimePicker` list left open when the field
  became read-only ignored Escape. Escape now always closes it; the arrows and Enter still do nothing in a locked
  field.
- **The date and time tabs of `FlareDateTimePicker` are announced as tabs.** The Date / Time switch of the tabbed
  popup was two plain buttons, so a screen reader did not say which one was picked. It is now a labelled tab list
  with a tab panel; the arrow keys, Home and End switch tabs, and only the picked tab is in the Tab order.
- **The calendar relabels its days for a culture with the same name.** `FlareMonthGrid` cached the full-date labels of
  its day cells by culture name, so a cloned culture with other day or month names kept the old labels while the
  headers changed. It now rebuilds them for any new culture object.
- **A typed date range obeys its blackout days however long it is.** With `AllowDisabledDatesInRange` off, the
  fields of `FlareDateRangePicker` accepted an end more than ten years from the start with a disabled day in between,
  because they only looked that far for one. A typed start or end is now checked like a calendar pick.
- **The date-time picker lets you type the offset its format shows.** With a `DateTimeFormat` holding `zzz` or `K`
  the field dropped a typed offset and kept the old one, so `+02:00` became `+05:00` again. The focused field now
  edits the offset after the time (`15.10.2026 14:30 +05:00`) and commits the one typed.
- **The time picker keeps what it does not show.** Confirming the popup or editing the text dropped the fraction of a
  second, and without `ShowSeconds` the seconds too, so OK without a change moved 14:30:45.123 to 14:30:00. Those
  parts are kept now, as in the date-time picker, except where they alone would push a typed `Max` out of range.
- **A value the parent sets while a date or date-time field has focus is no longer overwritten.** A keystroke
  still waiting for its caret position used to commit the old typed text over the new value; now the new value
  wins and the field shows it in its editing form, as the time picker already did.
- **A date picker opened before its field was locked still closes.** If the parent made the field `Disabled` or
  `ReadOnly` while the calendar was open, `CloseAsync`, the scrim and Escape all left it open with its focus
  trap; now they close it, and the days stay unavailable.
- **The date-time picker no longer throws on the first and last day of the date range.** With an offset that
  pushes the picked time past the earliest or latest representable instant (1 January 0001 at +05:00), rendering
  the popup threw; now OK waits until the picked time is representable.
- **Popups no longer cover their field or run off a low screen.** A popup taller than the room on either side of its
  field - a time picker's columns in a 600px window, a date-time picker on a phone - was placed on the roomier side
  and then pushed back over the field it belongs to. Every anchored popup (pickers, select lists, colour picker,
  menus, popovers) now gets the room on the side it opens to and scrolls inside when it needs more; a list inside it
  shrinks first, so there is one scrollbar, not two. A popup that changes size while open - switching the date-time
  picker's tab - is placed again.
- **A confirmation from `IDialogService` can be dismissed.** `ConfirmAsync` and `AlertAsync` ignored a click on the
  scrim and the Escape key, and a route change neither closed the dialog nor ended the caller's wait. They now close
  the way every other Flare dialog does: `ConfirmAsync` returns `null` - the "dismissed without an answer" result its
  documentation always described - and `AlertAsync` returns. Code that only proceeds on `== true` needs no change;
  code that tells `false` from `null` sees `null` for a dismissal. For a confirmation that must be answered, open it
  with `ShowAsync` and `DialogOptions { CloseOnScrimClick = false, CloseOnEsc = false }`.
- **A second question no longer swallows the first.** Calling `IDialogService.ConfirmAsync` / `AlertAsync`, or any
  `IMessageBoxService` method, while another of its dialogs was open replaced it: the first dialog vanished and the
  code awaiting it never resumed. Requests now wait their turn - the next one opens when the current one is
  answered - and every caller gets the answer to its own question.
- **Typing into a date, time or date-time field keeps the caret and the other segments.** The mask no longer
  throws the caret to the end, rewrites a neighbouring hour or minute, or saves a half-typed value as a different
  date or time on blur; a field the user has left is never focused again, and a slow caret read that finishes
  after the user left, typed on or the value changed no longer brings the half-typed text back.
- **The date and time pickers respect their bounds and state.** Min/Max apply to the popups as well as to typing
  (the OK button stays off for a value outside them), a disabled or read-only inline calendar cannot be changed,
  range presets obey Min/Max and `IsDateDisabled`, and a date-time keeps its UTC offset and the seconds its
  format does not show, whether it is confirmed in the popup or typed (a `DateTimeFormat` with `z`/`K` takes the
  typed offset).
- **Calendars work at the ends of the `DateOnly` range**, put January 0001 in its weekday columns and stop
  navigating at 0001 and 9999 instead of throwing.
- **Changing `DateFormat`, `DateTimeFormat`, `Culture` or `ShowSeconds`** rewrites the shown text without waiting
  for a new value, and cultures that write the year first (ja-JP, sv-SE, ...) can type a date.
- **A date-time popup forced to `DateTimeVariant.Panels` fits a phone screen**: the calendar and time panes stack
  and the panel scrolls instead of running off the right and bottom edges.
- **Cultures with a non-Gregorian calendar name the date the grid shows.** The calendars are Gregorian; a
  culture whose months differ (fa-IR, ar-SA, ...) labelled the October grid with a Persian or Hijri month. Such
  a culture now formats, parses and labels on its Gregorian calendar, while Thai Buddhist and Japanese years are
  kept, also in the year view.
- **The date-time popup starts from the current value each time it opens**: a pick dismissed with the scrim or
  Escape is dropped, and a parent re-render no longer wipes a pick in progress.
- **Keyboard and screen readers**: the calendar grid has rows, full-date names and one tabbable day, the range
  calendar moves with the arrow keys, the arrows start from the focused day after a month change or a click, the popups are dialogs that hold Tab
  inside, close on Escape from any part of them without saving and give focus back to the field, the 12-hour clock
  dial announces 1-12 and names hours and minutes in the UI language, the date picker's toggle is announced as
  opening the picker rather than as "Today", and the time picker dial and columns show the keyboard focus ring.

## [0.42.0] - 2026-09-26

### Changed

- **Breaking for custom themes: `MotionTokens` describes motion by role.** The record used to be one design
  language's scale - eight durations and four curves - which Fluent 2 could not fill without dropping five of
  its nine curves, and Material 3 not without losing the emphasized-decelerate and emphasized-accelerate
  curves its dialogs and sheets are specified with. It now also requires six curves
  (`EasingEmphasizedDecelerate`, `EasingEmphasizedAccelerate`, `EasingSubtle`, `EasingSubtleDecelerate`,
  `EasingSubtleAccelerate`, `EasingLinear`), ten role durations (`DurationStateChange`, `DurationSmallMove`,
  enter and exit for small, medium and large regions, `DurationCycle`, `DurationCycleLong`) and the appearing
  and leaving motion of seven surface families - `Dialog`, `Sheet`, `Menu`, `Popover`, `Tooltip`, `Snackbar`,
  `Drawer` - each a `SurfaceMotionTokens` of two `MotionPhaseTokens` (delay, duration, curve, offset, scale,
  opacity, reveal, blur and a separately timed fade). They are published as `--flare-motion-*` variables
  such as `--flare-motion-dialog-enter-duration`. Every built-in theme fills them; a custom theme built with
  `new MotionTokens { ... }` has to set them too.
- **Breaking: the ordinal duration scale is gone.** `DurationShort1..4`, `DurationMedium1..2` and
  `DurationLong1..2`, with their `--flare-motion-duration-short1` ... `-long2` variables, are removed; every
  stylesheet now reads the role durations above, so a theme sets the pace of hover feedback, small moves and
  expanding regions each in one place. App CSS that read the scale switches to the role that matches what
  moves: colour, background, border and shadow changes to `--flare-motion-duration-state-change`; a thumb,
  indicator or other small element moving in place to `--flare-motion-duration-small-move`; a region opening
  to `--flare-motion-duration-enter-small`, `-medium` or `-large`.
- **`prefers-reduced-motion` is honoured by every component and theme.** One rule sets the transition and
  surface-motion durations to near zero when the user asks for reduced motion, so anything that reads a
  motion token stops moving; before, 11 of 66 stylesheets handled it. Spinners keep turning - they are how a
  page says it is still loading - and a tooltip keeps its hover delay.
- **Motion no longer hides literal timings.** 21 fixed durations and 20 fixed curves (an alert dismissing
  over `0.3s ease`, a table row, a resize handle, the Aero and Liquid Glass inputs) now take the theme's
  roles, and every spinner - button, autocomplete, virtual tree, circular progress - shares one rotation
  that turns at the theme's `DurationCycle` instead of 0.7s, 1s and 0.8s apiece.
- **Material Design 3 motion follows the published tokens.** `EasingEmphasized` is the curve the Material
  web components play, `cubic-bezier(0.3, 0, 0, 1)`. The baseline theme now springs on the standard motion
  scheme, which settles without a visible overshoot; the bouncier Expressive springs stay with Material
  Design 3 Expressive.
- **Fluent 2 eases ordinary transitions on `curveEasyEase`**, as its own components do. `EasingStandard` was
  `curveDecelerateMax`, which made every hover and state change start abruptly.
- **Breaking for custom themes: `ButtonTokens` requires nine more values.** `IconOnlyIconSizeXs..Xl` size the
  glyph of an icon-only button separately from an icon beside a label; `IconInset` and `TextIconInset` say how
  far a leading or trailing icon is tucked toward the edge, which was a fixed small spacing step;
  `OutlinedColor` and `OutlinedBorderColor` colour an outlined button with no `Color`, which was fixed to the
  neutral pair; `TonalUnselectedBg` and `TonalUnselectedColor` paint an unselected tonal toggle. The built-in
  themes other than Material Design 3 keep their look.
- **Breaking for custom themes: `ChipTokens` requires `BorderColor` and `LabelColor`.** They colour the outline
  and the label of a chip with no `Color`, which were fixed to the outline and on-surface-variant roles.
- **Breaking for custom themes: `InputTokens` requires `FocusBorderBottomColor`**, the colour of a field's
  bottom border while it has focus. It now outranks the hover colour, so a focused field under the pointer
  keeps its focus indicator.
- **Breaking for custom themes: dialogs, snackbars, tooltips, popovers and cards take their surfaces from the
  theme.** Their backgrounds, text colours and shadows were fixed to Material 3 roles, so no other theme could
  change them. `DialogTokens` now requires `Bg`, `Color` and `Shadow`; `SnackbarTokens` requires `Bg`,
  `Color`, `ActionColor`, `Shadow` and `PaddingInline`; `TooltipTokens` requires `Bg`, `Color` and `Padding`
  for the plain tooltip and `RichBg`, `RichColor`, `RichShadow` and `RichPadding` for the rich one;
  `PopoverTokens` requires `Bg`, `Color` and `Shadow`; `CardTokens` requires `FocusRing` and a hover
  elevation for the filled, outlined and tonal variants (`FilledElevationHover`, `OutlinedElevationHover`,
  `TonalElevationHover`). The built-in themes keep their look, except as listed under Fixed.
- **Breaking: `Md3Palettes` and `Md3TonalGenerator` moved to `Flare.Theme.MaterialDesign3.Tokens`** (namespace
  `Flare.Theme.MaterialDesign3.Tokens`), from `Flare.Theme.MaterialDesign3Expressive`. The baseline
  `Flare.Theme.MaterialDesign3` package referenced the Expressive package only for them, so installing
  Material 3 also installed Material 3 Expressive with its stylesheet. Both Material 3 themes now take the
  colour system from the shared tokens package, which references `Flare.Theming`. Add
  `using Flare.Theme.MaterialDesign3.Tokens;` where you use `Md3Palettes`.
- **Breaking for custom themes: `ColorScheme` requires the Material 3 add-on roles** `SurfaceBright`,
  `SurfaceDim` and, for each of primary, secondary and tertiary, `*Fixed`, `*FixedDim`, `On*Fixed` and
  `On*FixedVariant` - fourteen roles published as `--flare-color-surface-bright`, `--flare-color-primary-fixed`
  and so on. Fixed roles keep one colour in light and dark schemes. Material 3 uses the published values; the
  other built-in themes and the palette generators derive them from their own roles (the fixed fill is the light
  container, the dim step the dark accent). `PaletteFactory` gains `WithPrimaryFixedFromPrimary` and
  `WithTertiaryFixedFromTertiary` for palettes that recolour a base scheme's accents.
- **Breaking for custom themes: the theme decides what `Variant="Filled"` and `Variant="Outlined"` fields look
  like.** Their colours, radius and focus rings were Material 3 values fixed in the core stylesheet, so a field
  with an explicit variant looked like Material 3 under every theme. `InputTokens` now requires ten values for
  each variant (`FilledVariantBg`, `FilledVariantBorderColor`, `FilledVariantBorderBottomColor`,
  `FilledVariantRadius`, `FilledVariantFocusRing`, `FilledVariantFocusBorderColor`,
  `FilledVariantFocusBorderBottomColor`, `FilledVariantErrorBorderColor`, `FilledVariantErrorBorderBottomColor`,
  `FilledVariantErrorFocusRing`, and the same ten `OutlinedVariant*`), plus the theme's own `FocusBorderColor`,
  `ErrorBorderColor`, `ErrorBorderBottomColor` and `ErrorFocusRing`, which replace the error colouring the core
  applied to every field.
- **Breaking for custom themes: a disabled button is repainted with `ButtonTokens`, and `DisabledLayer` is
  gone.** The layer lay over the variant's own fill, so a translucent disabled colour tinted it instead of
  replacing it, and the label and outline could not be repainted at all. `ButtonTokens` now requires
  `DisabledRepaint` - how far the button is repainted, `0%` to keep the variant's colours (a theme that fades
  with `DisabledOpacity`) and `100%` to replace them - and the colours it repaints to: `DisabledContainer` for
  filled, tonal, elevated and floating action buttons, `DisabledContent` for every label and icon, and
  `DisabledStroke` for outlined buttons. Replace `DisabledLayer` with `DisabledContainer` and set
  `DisabledRepaint` to `100%`, or to `0%` if the layer was `transparent`.
- **Breaking for custom themes: severity snackbars take their colours from the theme.** Error, success, warning
  and info snackbars were painted with Material 3 roles fixed in the core stylesheet. `SnackbarTokens` now
  requires `ErrorBg`, `ErrorColor`, `SuccessBg`, `SuccessColor`, `WarningBg`, `WarningColor`, `InfoBg` and
  `InfoColor`. The built-in themes keep their look.
- **Breaking for custom themes: picker panels take their surface from the theme.** The date, time and date-time
  picker panels were fixed to Material 3's surface-container-high at elevation 3. `PickerTokens` now requires
  `PanelBg`, `PanelColor` and `PanelShadow`; each pane of a split date-time picker uses them too, with the
  picker's `PanelRadius`. The colour picker panel now draws the popover surface (`PopoverTokens` `Bg`, `Color`,
  `Radius`, `Shadow`), which it already matched in Material 3.
- **Breaking for custom themes: `TooltipTokens` requires `Shadow`**, the shadow under the plain tooltip - `none`
  for a dark tooltip chip, a real shadow for a light one.
- **Breaking for custom themes: `ButtonTokens` requires `IconOnlySizeXs` to `IconOnlySizeXl`.** An icon-only button
  was always as tall as a labelled button of its size, so Material Design 2 drew a 36px icon button with an 18px
  glyph where its spec has a 48px one with a 24px icon. The icon-only side is now the theme's own: Material Design 2
  icon buttons are 32 / 40 / 48 / 56 / 64px from xs to xl with a 24px icon, and every other built-in theme keeps
  them as tall as its labelled buttons.
- **Breaking for custom themes: `ButtonTokens` requires `IconOnlyRadiusXs` to `IconOnlyRadiusXl`.** An icon-only
  button - `FlareIconButton`, or a `FlareButton` with an icon and no label - took the radius of a labelled button
  of its size, so Material Design 2 drew its icon buttons as 4px rounded squares instead of circles. The icon-only
  radius is now the theme's own; Material Design 2 icon buttons are round, and every other built-in theme keeps
  rounding them like its labelled buttons. An explicit `Shape` and the selected state still take precedence.
- **Breaking for custom themes: `SplitterTokens` requires `GripColor` and `GripRadius`.** The grip bar inside a
  `FlareSplitter` was always painted in the outline colour as a pill, whatever the theme set for its size; a
  theme now chooses both. Every built-in theme keeps the outline pill.
- **Breaking for custom themes: the splitter grip has a pressed state.** `SplitterTokens` requires
  `GripPressedColor`, `GripPressedThickness`, `GripPressedLength` and `GripPressedRadius`, applied while the
  handle is held and for the whole drag. Material Design 3 and 3 Expressive darken the grip to on-surface, as
  their drag handle does; Fluent 2 moves it to the pressed neutral stroke. Material Design 2, Aero, Liquid
  Glass and Visual Studio keep it unchanged.
- **Material Design 3 splitters follow the drag handle spec.** The gutter is 24px instead of 8px and the grip
  4 x 48px instead of 2 x 28px, and while held the grip widens to 12 x 52px with a medium corner. At rest the gutter
  is transparent, so the panes are separated by the gap rather than a filled band; hover and keyboard focus still
  tint it. Material Design 3 Expressive follows; Aero and Liquid Glass keep the narrow filled splitter.
- **Breaking for custom themes: `LayoutTokens` requires the drawer toggle's geometry.** `AppBarToggleSize`,
  `AppBarToggleGlyphWidth`, `AppBarToggleGlyphHeight`, `AppBarToggleBarThickness` and `AppBarToggleRadius`
  size and shape the app bar's burger button and its three bars, which were a fixed 36px circle with an 18x14
  glyph in every theme. Material Design 3 and 3 Expressive now draw it as their 40px icon button with an 18x12
  glyph, Material Design 2 as a 48px one, and Fluent 2 as its 32px Hamburger with 1px bars and 4px corners;
  Aero, Liquid Glass and Visual Studio keep the 36px round burger.
- **Breaking: a theme names its parent instead of a style family.** One `StyleFamilyId` could name only one
  ancestor, so a theme three generations deep whose middle generation brought its own stylesheets lost the
  CSS of either its base or its parent. `ITheme.Base` now names the theme this one is built on, and the root
  carries one `flare-theme-{id}` class per generation (`ThemeLineage.RootClasses`), so every ancestor's CSS
  applies. `ITheme.StyleFamilyId`, `FlareThemeBuilder.WithStyleFamily`, the `styleFamilyId` argument of
  `Derive` and `Css.Classes.Theme.ForTheme(themeId, styleFamilyId)` are removed: `Derive` sets `Base` itself,
  a built theme calls `WithBase(parent)`, and a theme written as a class implements `Base`.
- **Breaking: `Derive` adds `styleAssets` and `scriptAssets` to the base theme's instead of replacing them.**
  They load after the base's, so a derived theme's rule wins over its base's for the same property. A list
  that already starts with the base's assets gives the same result as before; to drop the base's stylesheets,
  pass `inheritStyleAssets: false`. `FlareThemeBuilder.WithBase` loads the parent's assets first the same way.
- **Breaking: `ThemeJsonSerializer` writes the parent's id (`baseId`).** `ImportTheme` takes the themes to find
  the parent in (`ImportTheme(json, themeService.Themes)`) and throws when it is not there, rather than
  returning a theme without its CSS. An export written with `styleFamilyId` imports with that theme as its parent.
- **Breaking for JS-interop adapters:** `IThemeJsService.SetThemeClassesAsync(themeId, styleFamilyId, ...)` is
  replaced by `SetThemeClassesAsync(themeLineage, paletteId, isDark)`, and the ancestor map passed to
  `FlareBootstrap.GenerateScript` lists every ancestor of a theme (`IReadOnlyList<string>`) instead of one family.

### Fixed

- **A focused splitter shows the focus ring.** Keyboard focus on `FlareSplitter` removed the outline and only
  tinted the gutter, the same tint a mouse passing over gives. It now draws the theme's focus ring inside the handle,
  like every other control.
- **The app bar's burger button lights up like the other controls.** Hovering it painted a fixed
  surface-container-highest fill, and pressing or keyboard-focusing it showed nothing beyond the focus ring. It
  now takes the theme's hover, focus and pressed state layers, in the button's own shape.
- **A derived theme's tokens no longer lose to its base theme's.** The generated token stylesheet listed themes
  in registration order, and a derived theme's root also answers to its base's class, so a base registered
  after it - or pulled in by a `FlareThemeScope` - overrode the derived theme's values. A theme's tokens are
  now always emitted after those of every theme it is built on.
- **Fluent 2 and Visual Studio dialogs, toasts, tooltips and popovers follow Fluent.** They sit on the neutral
  background with Fluent's shadows (shadow64 for dialogs, shadow16 for popovers and rich tooltips, shadow8 for
  toasts and tooltips) instead of Material 3's inverse and container surfaces; a toast's action takes the brand
  colour, and error, success, warning and info toasts use the theme's status colours.
- **Material Design 2 dialogs, snackbars, tooltips and popovers follow Material Design 2.** Dialogs and menus sit
  on the surface colour, popovers at 8dp, snackbars on on-surface mixed into surface, and tooltips are the
  translucent black chip with white text.

- **The colour picker panel matches the theme's popovers**, where its radius and shadow were Material 3's in
  every theme - Aero and Visual Studio now give it their small radius and deeper shadow, Fluent 2 its small
  radius and Liquid Glass its large one.
- **The panes of a split date-time picker are rounded like the other picker panels**, instead of taking the
  popover's radius.

- **Disabled Material 3 buttons are grey, as the spec draws them.** The container is on-surface at 12% and the
  label on-surface at 38%, where the whole button used to fade to a pale copy of its colour.
- **Disabled Fluent 2 and Visual Studio buttons match Fluent.** Text and outlined buttons keep a transparent
  fill instead of the grey one the filled buttons take, and Visual Studio repaints the label, which stayed
  white on the grey fill.

- **Fields keep their design language with an explicit variant.** In Fluent 2 a filled field is the neutral
  filled-darker field with the brand bar on focus and an outlined field is Fluent's own; Material Design 2 and
  Visual Studio draw their own filled and outlined fields too.
- **Material 3 and Material Design 2 fields show an error the way the spec does.** A filled field in error turns
  its bottom indicator red instead of drawing a red frame on all four sides, and a Material 3 outlined field
  focuses with a 3px primary outline instead of a 1px ring inside a grey border.

- **Material Design 3 buttons match the baseline spec.** A default-size button, icon button and segmented
  button is 40px tall instead of 48px, with an 18px icon beside a label, a 24px icon in an icon button and a
  16px inset on the icon side. The outlined button draws its label in the primary colour on the outline
  role. A selected toggle keeps its shape, and filled and tonal toggles mark the unselected state on
  `surface-container-highest` as the spec does, instead of showing Expressive colours. Material Design 3
  Expressive is unchanged except that its icons are no longer tucked toward the edge, which its size tables
  do not specify.
- **A switch handle grows from its centre when pressed.** It used to grow from its left edge, so the pressed
  handle drifted toward the far end of the track. The Material Design 3 handle also rests centred in the
  track at both ends, where it sat 2px off.
- **Material Design 3 chips match the spec**: an outline-variant border and a label-large label with its
  medium weight and tracking, instead of the stronger outline role and the surrounding text's weight.
- **Material Design 3 fields and menus match the spec.** A focused filled field shows a 2px primary
  indicator instead of 3px of primary above a grey line, and an invalid field hovers to on-error-container.
  Menus sit at elevation 2 with 8px above and below the items, as the baseline menu does; Material Design 3
  Expressive keeps its 2px inset.
- **Material Design 3 tabs and navigation bar match the spec.** Tabs are 48px tall with 16px at the sides,
  where their height followed the content (46 to 51px) and the sides were 20px, and the navigation bar
  drops the divider line the spec's tonal container does not have.
- **Material Design 3 elevated cards lift to elevation 2 on hover**, not 3, and the large (52px) circular
  progress draws the spec's 8px stroke instead of the 4px of the smaller sizes.
- **Material Design 3 date and time pickers use the spec's fades and spacing**: days outside the month and
  unavailable days fade to 38%, where they were 40% and 30%, and the time picker headline is spaced 0.5px
  as label-medium is, instead of growing with its font size.
- **Material Design 3 stays on its own type scale in components the spec does not cover.** Chart labels
  are 11px label-small instead of 9px, below the smallest step of the scale; the navigation badge, the
  "On this page" title, the one-time-code digits and the active "On this page" item use the scale's
  weights (500 and 700) instead of 600; and a calendar's days outside the month fade to 38%, as the date
  picker's do.

- **Material Design 3 letter spacing matches the type scale.** The tracking of all fifteen type styles was
  written in `em` while Material 3 gives it in `rem`, so it grew with the font size: Display Large was spaced
  -0.89px instead of -0.25px, and small labels came out tighter than specified. Both Material Design 3 and
  Material Design 3 Expressive now use the published values.
- **Material Design 3 rich tooltips and clickable cards match the spec.** A rich tooltip draws its text in
  on-surface-variant at elevation 2, where it was on-surface at elevation 3, and clickable filled and
  outlined cards lift to elevation 1 on hover, where only the elevated card moved.
- **Clickable cards in Fluent 2, Material Design 2 and Visual Studio show their theme's focus ring**, instead
  of the 3px secondary-colour outline Material 3 uses.

## [0.41.0] - 2026-09-24

### Added

- **`IFlareWebPush`: browser notification permission and Web Push subscription.** Registered by
  `AddFlare`. It reports whether the browser can receive push messages, reads the notification permission
  without asking, asks for it only when called (from a user action - browsers ignore a request made
  without one), and reads, creates and cancels the push subscription of the app's service worker with the
  server's public VAPID key. Subscribing never opens the permission prompt on its own: without a granted
  permission it returns `WebPushSubscribeStatus.PermissionNotGranted`, and every other outcome - no
  service worker, a subscription made with another key, a browser refusal - is a status, not an
  exception. `WebPushSubscription` serializes to the browser's `PushSubscription.toJSON()` shape, which
  server-side web-push libraries accept as it is. The service worker, sending and storing subscriptions
  stay with the app.

### Changed

- **Breaking: a vertical slider's length now includes its icons.** `--flare-slider-length` used to be the
  length of the track alone, and the start and end icons with their gaps were added on top, so a
  vertical slider with icons came out taller than the same slider without them (13rem became 13rem plus
  two icons and two gaps). The length is now the whole row and the track takes what is left - the way a
  horizontal slider already fits its icons into its width. Without icons nothing changes; with icons the
  track is shorter by the icons and their gaps. An app that sized the length for the track alone adds the
  icons to it.

## [0.40.0] - 2026-09-23

### Added

- **`FlareDragHandle`: pick an item up by its grip only.** Placed anywhere inside a `FlareDraggable`,
  it becomes the one place a pointer starts a drag from; the rest of the item is an ordinary surface
  again - it takes clicks, lets text be selected and scrolls under a finger. It renders the
  drag-indicator icon unless given content of its own. Nothing changes on `FlareDraggable`: an item
  without a handle is still picked up anywhere, and the keyboard reorder works on the item either way.
- **`FlareButtonGroup` is a named group.** The root now carries `role="group"`, and the new
  `AriaLabel` gives it the name a screen reader announces on entering it - "Filter by status" for a
  row of filter buttons. It used to be an anonymous `div`, named only through `AdditionalAttributes`.
- **`Tooltip` on `FlareButton` and `FlareIconButton`.** The hover hint, rendered as the native
  `title` - the same parameter `FlareTab`, `FlareLinkTab`, `FlareNavLink` and `FlareBottomNavItem`
  already have. An icon button is where it matters most, since the icon alone rarely says what the
  button does. For a styled bubble, wrap the button in `FlareTooltip` as before.
- **`FlareTimelineItem` shows the entry's state on the title's line.** `Status` puts a short state -
  "Running", "Completed" - next to the title as a badge in the item's own `Color`, so the dot and the
  badge are colored from one value instead of the caller mapping the same state twice. `StatusContent`
  takes any markup in the same place when a single badge is not enough. The state used to have nowhere
  to go but the top of the body, under the title. An item without a state renders exactly as before.
- **`InputVariant.Bare`: a field without a surface of its own.** Next to `Filled` and `Outlined`, the
  bare variant drops the container, the border and the indicator, so the row around the field paints
  the surface - an identifier strip, a search in a toolbar. The field keeps everything else: value,
  placeholder, adornments, `Clearable`, validation, keyboard. With no border the library's focus ring
  is what shows focus, and an error still colors the edge. It is a variant of the whole field family,
  so a select or a date picker takes it too. Until now such a row had to be a raw `<input>` with CSS
  of its own, losing what the field guarantees.
- **`Mono` on `FlareTextField` and `FlareTextArea`.** Sets the entered text in the monospace font
  (`--flare-font-mono`) - for identifiers, paths, templates and prompts - the same switch `FlareText`
  already has. An explicit `Typo` still sets the font.

### Changed

- **Breaking: `FlareTooltip.Placement` takes the shared `Placement`.** The tooltip had a vocabulary of its
  own, `TooltipPlacement` with four sides, while `FlarePopover` and the speed-dial menu use `Placement`
  with twelve. `TooltipPlacement` is removed: write `Placement.Bottom` where you wrote
  `TooltipPlacement.Bottom`. The tooltip also gains the alignments it lacked - `TopStart`, `BottomEnd`
  and the rest line the bubble up with an edge of the trigger instead of centring it.
- **Breaking for custom themes: `PopoverTokens` gains a required `Offset`** (`--flare-popover-offset`),
  the distance between a popover and its anchor. The built-in themes set `0.5rem`, the distance the
  popover used before. `FlarePopover.Offset` becomes `int?`: left unset, the theme decides; a number
  still sets it on that instance. It used to be a fixed 8 that no theme could change.
- **A hover popover opens from the keyboard.** `Trigger="Hover"` listened to the pointer only, so a
  keyboard reader could not open it at all. Focus entering the anchor now opens it the way hovering does,
  focus leaving closes it after the same `HideDelay`, and Escape closes it.
- **Breaking for custom themes: `MenuTokens` gains a required `PanelOffset`** (`--flare-menu-offset`),
  the distance between a menu - or a submenu flyout - and what it opens from. It was a hard 4px in every
  theme, in two places that had to agree: the placement engine and the CSS that holds the panel for the
  frame before it is placed. Both now read the token. The Material themes set it to `0px`, so a menu sits
  flush against its button as MDC and material-web place it; Fluent 2 and Visual Studio keep `0.25rem`.
  A zero needs its unit: the value is used inside `calc()`.

### Fixed

- **A click on a draggable reaches it again.** The drag gesture took pointer capture on the press, so
  the release - and with it the click - went to the drag context's root instead of the element that was
  pressed. The 4px threshold that was meant to keep a click a click did not: every `@onclick` inside a
  draggable was dead. That covered a clickable card in a `FlareDraggable` or on a `FlareKanban`, a row
  click in `FlareDataGrid` with `RowReorderable`, sorting by a header click with
  `ReorderableColumns`, and selecting a `Draggable` tree node with the mouse. The pointer is now
  captured only once it has travelled far enough to start a drag; a real drag still ends without a
  click.
- **`FlareTabs` shows a tab's new label and badge in the same render.** The tab bar is drawn by
  `FlareTabs` from its `FlareTab` children, and a render of the page reached the bar before it reached
  the tabs, so a count in a label or a badge showed the previous render's value until something else
  re-rendered the bar. A tab now tells the bar when what it draws there has changed.
- **A tooltip opened by a click or by `Open` sits as far from its trigger as a hovered one.** The hover
  path read the theme's `--flare-tooltip-offset`; the path that opens from code handed the placement
  engine a 4px default, so the same tooltip stood at two distances depending on how it was opened.
- **`FlareToggleGroup`'s border scrolls with its buttons.** A group narrower than its buttons scrolled
  them underneath a border that stayed put, and a group stretched by its parent - a grid cell, a
  stretching flex column - drew its border past the last button. The border is now drawn by the buttons
  themselves, so it ends where they end and moves with them when the group scrolls.

## [0.39.0] - 2026-09-22

### Added

- **`FlareChoiceGroup<TValue>` and `FlareChoiceCard<TValue>`: a selectable option card.** The catalog
  knew only linear choosers - `FlareRadioGroup` draws a control-and-label row, `FlareOptionList` is a
  listbox and `FlareToggleGroup` a compact segmented switch - so the card-with-title-and-hint grid a
  policy picker wants was assembled in the application's own markup and its own CSS. The group owns the
  value and lays the cards out in a `Columns`-wide grid (default 3); each card contributes its `Value`
  and reports a `Title` and a `Hint`, and the whole card is the click target. The option is a native
  radio input inside the card, so a group is one tab stop, the arrow keys move the selection and the
  accessible tree carries `radio` with its checked state without a line of JavaScript; the group itself
  is `role="radiogroup"`. `Disabled` works on the group and on a single card. The look is tokens only -
  the card reads the card surface and selection tokens (`--flare-card-selected-border`,
  `--flare-card-selected-bg`, `--flare-card-state-layer`) and the control the radio's - so a consumer
  needs no CSS of its own and a theme needs no change to adopt it.

### Changed

- **The head gets the active theme's stylesheet, not every registered theme's.**
  `FlareStyles.ActiveOnly` now defaults to `true`, which is what `FlareThemeProvider` renders in its
  `Automatic` mode. An app that registers several themes was paying a request per sheet for CSS nothing
  was painting with - on the Gallery, six theme sheets of which one was in use, about 40 KB of the
  other five - and in a WebAssembly app those requests leave only after .NET has started, the most
  expensive moment of the load. Switching theme at run time is unaffected: the provider already asks
  the browser for the incoming theme's sheet and waits for it before swapping the classes on the root,
  which is the same path `ThemeStylesheets.Manual` has always taken. Set `ActiveOnly="false"` if CSS of
  your own reads an inactive theme's variables, or if you switch theme without the provider.
- **Breaking: `FlareMenu` hands the menu button's ARIA to the activator.** `Activator` is now a
  `RenderFragment<FlareMenuActivatorContext>`, and the three attributes it carries -
  `aria-haspopup="menu"`, `aria-expanded` and `aria-controls` - belong on the element inside the slot
  that actually takes the focus: `<FlareButton @attributes="context.Attributes">`. They used to sit on
  the wrapper the menu renders around the slot, a `div` with no role that cannot be focused, where ARIA
  announces nothing at all - a screen reader said "button, More actions" and neither that there was a
  menu nor whether it was open, on every menu in the library including the caret of `FlareSplitButton`.
  Markup keeps compiling as it was, because Razor supplies the implicit `context`; what changes is that
  an activator has to pass the attributes on, and one that does not still renders and clicks but stays
  silent. A fragment assigned from code (`Activator="@fragment"`) needs the context parameter, and an
  activator whose scope already has a `context` names its own with `Context="act"`. The context also
  says whether the menu is `Open`, for an activator that turns a chevron. Closing the menu now hands
  the focus back to the activator as well, which nothing did before: Escape emptied the panel and left
  the focus on the document body.

## [0.38.0] - 2026-09-20

Upgrading a custom theme or a stylesheet that names Flare classes? See
[Migrating to 0.38](docs/en/migrating-to-0.38.md).

### Added

- **A stacking ladder, so detached surfaces stop disagreeing about what covers what.** `LayerTokens`
  names seven rungs - `Chrome`, `Drawer`, `Dropdown`, `Modal`, `Toast`, `Tooltip`, `Drag` - and every
  pinned bar, drawer, anchored panel, modal, toast and drag preview now reads one instead of naming a
  number in its own stylesheet. The numbers had drifted apart: a fixed `FlareBottomNav` sat at 1100
  over a dialog scrim at 1000, so on a phone the actions of a bottom-anchored dialog were painted
  under the bar and could not be pressed, and a select's listbox tied with that same scrim at 1000,
  where the winner is decided by document order rather than by intent. A theme owns where the ladder
  sits and how far apart the rungs are, which is what an application embedding Flare beside chrome of
  its own needs to move; the order itself is the same in every design language and is held by a guard
  test. Rungs are spaced so a component can lift one of its own parts with
  `calc(var(--flare-z-drawer) + 1)` - a drawer panel over its own scrim, a submenu over its parent
  menu - without reaching the rung above.
- **`DeclaredOptions.ParseOrNull`** returns `null` when child content declares no `<option>`, which is
  the question the select family actually asks: "were options declared", not "is there a fragment".
- **A monospace face a theme can choose.** `TypographyTokens.MonoFont` (`--flare-font-mono`) is read by
  `FlareText` in mono, inline `FlareCode`, `FlareCodeBlock` and code inside markdown, all four of which
  said `font-family: monospace` outright. A generic family is the user agent's choice, not a design
  language's, and a theme that set a code face watched every mono run ignore it. The in-box value keeps
  the generic - doubled, because a generic standing alone makes several engines use their own
  "monospace default size" - so nothing moves until a theme names a face.
- **The nav item's colours, all five of them.** `NavTokens` gains `ActiveColor`, `ItemColor`,
  `ItemHoverColor`, `GroupColor` and `MetaColor`. The active indicator was already a token while the
  text on it was fixed in core to the on-secondary-container role, so a theme could choose the pill and
  not what is read against it.
- **The shell's planes and the drawer's shadow.** `LayoutTokens` gains `ShellBg`, `DrawerBg`, `RailBg`,
  `ContentBg` and the three-part `DrawerShadowOffset` / `DrawerShadowBlur` / `DrawerShadowColor`. Core
  picked the colour role for the drawer, gave the content none at all, and offered no way to separate
  the panel from the canvas by depth. The shadow is three parts rather than one shorthand because it has
  a side: core gives it its sign, so it lands on the edge facing the content for either anchor and under
  either writing direction, and a theme never has to know which edge it is on.
- **`FlareLayoutDrawer.ContentPadding` / `ContentPaddingValue`**, on the same `FlareSpacing` scale as
  `FlareDrawer` - by sharing its six modifier classes, so the same step is the same inset by
  construction. Getting an inset used to mean wrapping the content in a `FlarePaper`, which brings a
  background, an elevation and a radius a panel does not want.
- **`ChipInteraction`**, and with it a chip that is a tag when nothing is wired to it.
- **`ColorScheme.SurfaceContainerLowest`** (`--flare-color-surface-container-lowest`), the sixth surface
  plane. Five containers plus `Background` meant a shell wanting its chrome on the darkest plane and its
  canvas on `surface` had to spend `Background` - the colour of the document - as a substitute for a
  panel, leaving nothing to describe the document itself. The colour page now shows all six side by side.
- **`FlareText.Transform`** (`TextTransform`), the casing a type scale does not carry. An eyebrow label
  set in capitals needed an inline style or a stylesheet of its own.
- **`FlareText.MaxLines`**, which caps the text and ends it with an ellipsis. One parameter rather than a
  `Truncate` flag beside a count: at one line the text stops wrapping, which keeps the element's own
  display type, and past one it needs a clamp, which does not - asking for the count lets the component
  pick the mechanism the caller would otherwise have had to know.
- **A declarative `<option disabled>`** is now read by the select family, so the declarative and the
  `Items` paths express the same thing. An option meant to be visible but not selectable used to force a
  move to `Items` plus three delegates for the sake of one row.

### Fixed

- **Empty `ChildContent` no longer silently discards `Items`** in `FlareSelect`, `FlareCombobox` and
  `FlareMultiSelect`. The source was chosen on `ChildContent is not null`, and a wrapper component
  that writes `@ChildContent` between the tags compiles to a fragment that is never null - so a field
  built on `Items` rendered an empty list while nothing was wrong at the call site. Content that
  declares no option now leaves `Items` in charge; real `<option>` markup still takes precedence.
- **`FlareLinkTabs` no longer pushes its neighbours off a narrow screen.** The bar would not shrink in
  a flex row, so on a 390px app bar the eight route tabs kept their full 759px run and everything
  after them - a language picker, an account menu - ended up past the right edge with no way to reach
  it. The strip now gives way and scrolls its own run, as `FlareTabs` has since 0.35.0.
- **The password field's reveal button exists for a screen reader.** `FlareField` wrapped its whole
  icon slot in `aria-hidden`, so anything interactive a caller put there left the accessibility tree
  while staying in the tab order: focus landed on a control that announced nothing. The slot no longer
  hides its contents - a decorative icon already hides itself - and the button is now a proper toggle,
  with a localized name and `aria-pressed` for its state instead of an English label that swapped.
- **`FlareRichTextEditor.ReadOnly` reaches the editor, not just the toolbar.** The init script set
  `contentEditable` unconditionally, so a read-only editor still took typing and still raised
  `ValueChanged`; `aria-readonly` was bound to a bool, which lands in the DOM as an empty attribute, and
  an accessibility tree read the read-only example as settable. Both are rendered from the component
  now, so they are right on the first paint and follow the parameter without the editor being
  re-initialised.
- **A nav item's active text is the theme's to choose.** Fluent UI 2, Visual Studio and Aero mark the
  selected item with a left accent bar and no pill, so core was painting the label in the
  on-secondary-container role with no container under it. Measured against the in-box palettes the old
  pairing still cleared AA - those three put on-secondary-container close to on-surface - so this is a
  structural fix rather than a contrast one: what it unblocks is a theme whose containers diverge, or
  whose indicator is a different role entirely, which could not reach the label at all.
- **Thirty-seven command buttons no longer submit the form around them.** A `<button>` with no `type` is
  a submit button by default, so a calendar's month arrows, a pagination strip, a tab, a stepper's next
  button, a carousel arrow and the whole rich-text toolbar posted the nearest `EditForm` when pressed.
  `FlareButton` was never affected - it renders its `ButtonType` - and the raw ones simply bypassed that
  contract. A guard now reads the markup for any `<button>` that declares no type.
- **A checkbox and a radio can be resized by a theme.** Their xs/sm/lg/xl steps were literals in core's
  own stylesheet, so a theme owned only the middle one - a hardwired opinion in a theme-agnostic core.
  `CheckboxTokens` and `RadioTokens` now carry the whole ramp (`SizeXs`..`SizeXl`) plus
  `StateLayerSize` for the halo, whose diameter core also fixed. Every in-box theme states the numbers
  core used to hold, so nothing moves; measured in the browser, all five steps and the halo are
  unchanged at 14/16/18/22/26px and 16/18/20/24/28px.
- **`ChipTokens` describes the label, not just the box.** It carried radius, height, icon, avatar and
  padding but nothing about type, so a chip could only ever be set in the theme's UI face - and a chip is
  as often an identifier as a word. `LabelFont`, `LabelWeight`, `LabelSpacing` and a `LabelSize` ramp
  join the ones the neighbours already had. The defaults reproduce what core held: the sizes are the
  typescale steps it used, and weight and spacing are `inherit`/`normal` because the chip declared
  neither and took them from around it.
- **A checkbox and a radio can be resized by a theme.** Their xs/sm/lg/xl steps were literals in core's
  own stylesheet, so a theme owned only the middle one - a hardwired opinion in a theme-agnostic core.
  `CheckboxTokens` and `RadioTokens` now carry the whole ramp (`SizeXs`..`SizeXl`) plus
  `StateLayerSize` for the halo, whose diameter core also fixed. Every in-box theme states the numbers
  core used to hold, so nothing moves; measured in the browser, all five steps and the halo are
  unchanged at 14/16/18/22/26px and 16/18/20/24/28px.

### Changed

- **Breaking for custom themes: `DesignTokens` gains a required `Layer`** (`LayerTokens`), and
  `BottomNavTokens.ZIndex` is removed. The bar's stacking order was the one value of its kind exposed
  per component, every in-box theme set it to a number that covered the overlays, and a theme had no
  way to see where those overlays were. It is now the shared `Chrome` rung. The CSS variable
  `--flare-z-appbar` is likewise replaced by `--flare-z-chrome`.
- **Breaking for custom themes: `TypographyTokens` gains a required `MonoFont`, `NavTokens` five
  required colours and `LayoutTokens` seven required members.** Each replaces a value core had already
  chosen; the in-box themes set them to what core used to hardcode, so a theme copying those values
  renders identically.
- **Breaking: a `FlareChip` with nothing wired to it is no longer a button.** It rendered
  `role="button"`, a tab stop and hover, focus and pressed layers whether or not anything listened, so
  a screenful of identifiers and version labels was a screenful of fake controls and tab stops. A chip
  is now a control when `OnClick` or `SelectedChanged` is bound or it belongs to a `FlareChipGroup`,
  and a tag otherwise; `Interaction="ChipInteraction.Button"` forces the old behaviour, which is what a
  handler arriving by attribute splatting needs. The root element is a `<span>` rather than a `<div>`,
  since a chip is an inline run and painted as one already.
- **The shell drawer's divider follows the writing direction.** It was `border-right` (and
  `border-left` when end-anchored), which put it on the wrong edge of a start-anchored drawer in an RTL
  document; both are logical now.
- **`FlareRichTextEditor` follows `Value` after the first render.** `setContent` ran on the first
  render alone, so the only route from the parameter to the DOM closed after the first paint: a
  controlled binding or a form reset re-rendered the component and left the old HTML on screen. The
  editor now tracks the last HTML it and the caller agreed on, which is also what stops its own
  keystrokes coming back through the same door and collapsing the caret.
- **Breaking: every control size constant is named `SizeXs`..`SizeXl`.** Three schemes were in use -
  `SizeXs` for some types, bare `Xs` for others, and a mix of both inside `Chip`, `Pagination` and
  `Avatar`. In a type that also holds `Disabled` and `Error`, `SizeSm` says what it is and `Sm` does
  not. `Container` keeps its bare `Xs`..`Xl`: those are breakpoint max-widths, not a control size.
- **Breaking: the medium size now has a class of its own.** It used to be the absence of one, so nothing
  in the DOM said what size a control was and no stylesheet could reach the default step except by
  excluding all four others by name. `Css.Classes.X.SizeMd` exists for every scale, components emit it,
  and a matching `.flare-x--md` rule states the size rather than marking it. The base rule still
  resolves the medium step, so markup written by hand is unaffected. Two guards hold it: every scale
  names its middle step, and that name follows the scale's own spelling.
- **Breaking: `CheckboxTokens.Size` and `RadioTokens.Size` are replaced by `SizeMd`.** One value for
  "the size" beside another for "the medium size" are two ways to say the same thing.
- **Breaking: `FlareRichTextEditor` filters its `Value` by default.** The value was assigned straight to
  `innerHTML`, so an editor whose content survives a round trip through storage re-ran whatever was
  smuggled into it on every later view. Markup arriving from `Value`, and markup pasted into the
  surface, is now filtered against an allowlist; `Sanitize="false"` is the informed opt-out for markup
  the application produced itself.
  <br/>The filtering happens in the browser, on the parsed tree, using `Element.setHTML()` where the
  engine has it and an inert `DOMParser` walk otherwise - not on the string in .NET, which would be
  guessing at the tree a browser builds from it.

## [0.37.0] - 2026-09-13

### Added

- **`FlareThemeProvider.Stylesheets` lets an app link the theme CSS in its own head.** By default
  (`ThemeStylesheets.Automatic`) the provider writes the links for `ITheme.StyleAssets` itself, which
  in a WebAssembly app means they arrive only after .NET has started - a second wave of requests
  before the first styled frame. With `ThemeStylesheets.Manual` the app puts those links in
  `index.html`, the browser fetches them with the page, and the provider writes none of its own, so
  nothing is applied twice. It still waits for the active theme's and palette's sheets and adds any
  that are missing, such as a theme or a palette with its own `StyleAsset` the user switches to.
  Measured on the gallery: the theme CSS moved from after the .NET runtime into the first wave, and
  only the linked theme is fetched up front rather than every registered one. A link already on the
  page is now matched by its resolved address, so `/_content/...` and `_content/...` count as the same sheet. See
  [Getting started](docs/en/getting-started.md).

### Changed

- **Breaking for custom themes: `TimePickerTokens` gains eight `required` properties** - `DialSize`,
  `DialCenterSize`, `DialTrackWidth`, `DialHandleSize`, `TimeFieldWidth`, `TimeFieldHeight`,
  `PeriodWidth` and `PeriodHeight`. The clock dial was drawn at a fixed 256px with its centre written
  into the pointer maths, so no theme could size it, and it stayed the same size when the user
  enlarged text while the numbers on it grew. A press is now resolved against the dial as rendered,
  so any length works. Material 3 - and Aero and Liquid Glass, which follow it - now matches its
  time-picker spec: the selected number sits in a 48dp handle instead of 36px, the hour and minute
  fields are 96 by 80dp with 57pt digits instead of 80 by 52 with 44px, and the AM/PM selector is 52
  by 80dp. The dropdown variant's header digits use the same size. Material 2 and Fluent keep their
  previous geometry.

- **Breaking for custom themes: `PickerTokens` gains nine `required` properties** - `PanelMinWidth`,
  `PanelRadius`, `HeaderHeight`, `NavIconSize`, `WeekdayHeight`, `WeekdayFontSize`, `DaySize`,
  `DayLayerSize` and `DayFontSize`. The calendar of `FlareDatePicker`, `FlareDateRangePicker` and
  `FlareDateTimePicker` was sized in the core stylesheet, so every theme drew the same 288px panel with
  36px days. A day is now a cell of `DaySize` holding a circle of `DayLayerSize`; the cells touch,
  so a selected range reads as one unbroken band instead of squares with gaps, and its two ends are
  circles. A panel wider than the screen narrows its columns instead of overflowing. Material 3 - and
  Aero and Liquid Glass, which follow it - now matches its docked date-picker spec: a 360dp panel with
  16dp corners, a 64dp header with 18dp arrows, 48dp day cells with a 40dp circle, and day and weekday
  labels in body large. Material 2 and Fluent keep their previous geometry; their panel is 2px taller.

- **Breaking for custom themes: `SplitButtonTokens.TriggerWidth` is now `TriggerWidthXs..Xl`.** One
  width could not describe a trigger that is wider than it is tall at the two small sizes and square
  from medium up, which is what Material 3 Expressive specifies. Set all five to the old value to
  keep a fixed width; `auto` still means square. In Material 3 Expressive the trigger is now 48dp
  wide at extra small and small (it was square: 32 and 40px) and the caret follows the split-button
  table - 22, 22, 26, 38 and 50dp - instead of borrowing the button's icon size (20, 20, 24, 32 and
  40px). The split-button sizes demo now shows all five sizes.

- **Breaking for custom themes: `NavTokens` gains `IconSize` and `ItemHeight`.** A nav link and a nav
  group header set their icon size on a wrapper, which sizes nothing, so the glyph took whatever the
  caller passed or the icon component's own default, and the row was as tall as its padding made it.
  Both now come from the theme and reach an icon placed in `IconContent` without a `Size`. Material 3,
  with Aero and Liquid Glass, draws navigation rows 56dp tall with 24dp icons, as its drawer spec
  does (they were 40px); Fluent and Visual Studio keep 40px rows with 20px icons; Material 2 uses its
  24dp icons. In a rail the icon uses the same size instead of a separate fixed one.

- **Menu icons follow the right Material generation.** Baseline Material 3 menu icons are 24dp and
  Expressive ones 20dp; both themes drew 20px. A submenu's chevron now takes the menu item icon size
  instead of a fixed 18px, so it matches the icons beside it in every theme.

- **Breaking for custom themes: `ListTokens` gains `ItemIconSize`, and `BottomNavTokens` gains
  `IndicatorWidth` and `ItemGap`.** An icon in a list item's leading or trailing slot fell back to the
  icon component's 22px default; it now takes the theme's size - 24dp in Material 3 and Material 2,
  20px in Fluent. An avatar or image there keeps its own size. The bottom navigation bar's active
  pill was as wide as its padding made it, 48px, and sat 2px above its label; Material 3 now draws the
  64 by 32dp pill 4dp above the label, and Material 3 Expressive its shorter 64dp bar with a 56dp
  pill. Fluent and Material 2 keep their previous bar.

- **Breaking for custom themes: new `required` tokens for things a theme could not set.**
  `CardTokens` gains `FilledElevation`, `OutlinedElevation`, `TonalElevation` and `TextElevation` -
  every card variant used to take the elevated card's shadow, so an outlined card cast one although
  both Material generations draw it flat. `TabsTokens.LabelSpacing` carries the tab label's
  letter-spacing, `SnackbarTokens.MinWidth` / `MaxWidth` the snackbar's width range (a fixed 320 to
  576px until now), `LayoutTokens.AppBarShadow` a shadow under the layout's app bar, and
  `ChipTokens.PaddingInlineXs..Xl` the chip's side padding. Material 3 cards now shadow only the
  elevated variant, as its spec gives level 0 to filled and outlined cards, and Liquid Glass follows it; the other values keep
  every theme where it was.

- **Material 2 measured against its own implementation, page by page.** Where the guidelines publish
  no number, Material Components for the Web does, and Flare now follows it: the checkbox box is 18px
  (the 24dp in the guidelines is the icon around it, so the box had been drawn a third too large),
  tab labels carry the button type's 1.25px tracking, chips have 12px side padding and a 20px leading
  icon, a two-line list row is 64px rather than 67, dense rows are 40 and 60px, an outlined card is
  flat, menus are a plain list with 8px above and below and no gaps or rounded rows, the snackbar is
  344 to 672px wide and 48px tall with its action, the layout drawer is 256dp, and the layout app bar
  sits 4dp above the page so a white bar no longer disappears into a white background.

- **Breaking for apps that link theme CSS by hand: an in-box theme now ships all of its own CSS as one
  stylesheet, `_content/Flare.Theme.<Name>/css/components.css`.** A theme used to list each of its files
  in `StyleAssets` - five for Material 3 Expressive, seven for Aero and Liquid Glass - so an app writing
  the links into its own head (`ThemeStylesheets.Manual`) had to know and repeat every one of them, in
  order, and do it again whenever a theme gained a file. The build now concatenates a theme's parts into
  one sheet, the way it already builds `flare-components.css`, and the parts are no longer in the
  package. Replace links to `md3-base.css`, `md2-base.css`, `aero-base.css`, `liquid-glass-base.css`,
  `fluent2-base.css`, `vs-base.css` or anything under `css/components/` with the one `components.css`;
  an app on the default `Automatic` mode has nothing to change. The Material 3 Expressive, Aero, Liquid
  Glass and Fluent 2 base files also `@import`ed component files that `StyleAssets` linked a second
  time, so those rules were loaded twice; now each arrives once.

- **Breaking for custom themes: `SliderTokens` gains `FocusOutline` and `FocusOutlineOffset`.** They draw
  a stroke round the slider while its handle has keyboard focus, for a design language whose thumb has
  no halo; set `none` and `0px` to keep focus on the state layer alone, which is what Material 2,
  Material 3 and Visual Studio do. Fluent 2 now follows its own spec: the slider thumb no longer grows
  a Material-style halo on hover, press and focus, and keyboard focus is Fluent's neutral 2px stroke
  round the control instead. Its menu items' focus ring changes the same way, from a 3px ring in the
  secondary colour to the neutral 2px stroke - black in light mode, white in dark.

- **Material 2's Indigo, Teal, Blue, Pink and Green palettes are written out by hand.** They were
  derived from one seed colour, so all five kept the baseline's teal secondary and lilac inverse primary
  (in `md2-teal` the primary and secondary were the same colour), their primary container was a pale
  tint while Purple's is the deep `primaryVariant`, and the info colour took the brand colour. Each now
  comes from the Material 2 swatches with its own accent: indigo with pink, teal with deep purple, blue
  with purple, pink with indigo and green with pink. Containers are the 700 variant as in Purple,
  inverse primary comes from the palette's own swatch, and info, success, warning and error stay the
  theme's. Custom palettes generated from a seed are unchanged.

### Fixed

- **A closed `FlareDrawer` could still be tabbed into.** A temporary drawer was closed only by sliding
  it off the edge, so its links and buttons stayed in the tab order and in the accessibility tree:
  measured in the component gallery at 375px, Tab walked through five controls of each closed side
  drawer the reader could not see, and a screen reader listed them as part of the page. A closed
  `Temporary` drawer, and a closed `Responsive` one at any width, is now `inert` and
  `visibility: hidden`. The hide waits for the slide to finish, so closing still animates, and opening
  is visible from the first frame. Something that focused an element inside a drawer before opening
  it will find it unfocusable now - open the drawer first. `Permanent`, `Mini` and `Persistent` are
  unchanged.

- **A selected text button looked exactly like an unselected one.** Since 0.36.0
  `FlareButton Selected="true"` and `FlareToggleButton` with `Variant="ButtonVariant.Text"` kept the
  transparent background and primary label of the unselected state, so a text toggle showed no state
  at all. They take the theme's selected colours again, or the `Color` set on the button; the
  per-size text padding added in 0.36.0 is unchanged.

- **A linear progress indicator with content drew its moving bar outside the track.** Since 0.36.0
  giving `FlareProgressLinear` a `ChildContent` switched the track's clipping off entirely, so the
  indeterminate and `Query` bars, which travel past both ends, painted over neighbouring content and
  could widen the page's scroll area. The track now clips along its length and lets only the content
  overflow above and below it.

- **Material 3 Expressive: the wave on a determinate circular indicator ignored reduced motion.** With
  `prefers-reduced-motion: reduce` it kept travelling round the ring; it now stands still, as the linear
  wave and the indeterminate indicators already did.

- **A slider in a left-to-right region of a right-to-left page shifted its labels the wrong way.** Since
  0.36.0 the slider took its direction from any `dir="rtl"` ancestor, so inside a `dir="ltr"` form or
  editor in an RTL app the value labels, tick marks and bubble sat off their positions, and
  `dir="rtl"` set on the slider itself was not honoured. The slider now follows the direction it
  actually resolves to.

- **`FlareDateTimePicker.OpenAsync()` and `ToggleAsync()` did not show the popup.** The picker marked
  itself open but did not render, so the panel appeared only after something else re-rendered the
  component; opening it with its own button was unaffected. Both calls now show the panel at once.

- **In side-by-side mode `FlareDateTimePicker` drew its Clear and OK buttons over the page.** With
  `Mode="DateTimeVariant.Panels"`, and with `Auto` from the medium breakpoint up, the calendar and the
  time are two separate cards and the popup around them has no background, but the buttons sat in that
  popup below the cards, so their labels landed on whatever the page had underneath. They are now at
  the bottom of the time card.

- **An open menu drew a focus ring round its whole panel.** Using the keyboard in `FlareMenu` put the
  global focus ring on the panel as well as on the item, in every theme - the panel takes focus only to
  receive the arrow keys. The ring round the panel is gone; the item's own ring is unchanged, and a
  `FreeContent` panel keeps its ring.

- **A saved derived theme painted its first frame unstyled.** A theme made with `Derive` is styled by
  its base theme's stylesheets, which answer to the base theme's class, but both boot scripts put only
  the saved theme's own class on the page, so until .NET started the page showed no theme CSS at all.
  `flare-bootstrap.js` and the `FlareBootstrap` component now add the family class too; for a
  hand-pasted script, `FlareBootstrap.GenerateScript` has an overload that takes the families. The
  guide also shows how to add a stylesheet on top of a base theme without leaving its family.

- **Visual Studio: checkboxes, radio buttons and menu items showed no keyboard focus.** Their focus rings
  come from Fluent 2 and name Fluent's focus-stroke colours, which the Visual Studio theme did not
  define, so the browser dropped the ring. They now draw Fluent's two-stroke ring - black inside white in
  light mode, the reverse in dark.

- **Chart bars, gauges and pull-to-refresh never animated.** Their motion named an easing curve that no
  theme defines, which invalidated the whole `animation` or `transition`: `FlareChart` bars appeared
  without growing, a `FlareGauge` jumped to a new value instead of sweeping, and `FlarePullToRefresh`
  snapped back instead of settling. They now use the theme's decelerate curve.

- **`FlareQueryBuilder` connectors had no keyboard focus ring, and `FlareQueryEditor` problems were not
  indented.** Both stylesheets named variables that do not exist. The connector now shows the theme's
  focus ring like every other control, and the problem list has its indent.

## [0.36.0] - 2026-09-13

### Added

- **`FlareProgressCircular` and `FlareProgressLinear` take `ChildContent`.** A percentage in the
  middle of a ring is the commonest thing anyone wants there, and until now every caller wrote the
  same relative-positioned wrapper and kept it centred by hand. The content is an overlay, not a
  layout child, so the indicator's own geometry is untouched: the ring still measures itself and the
  bar still fills by width. A linear track does not grow to fit a label - it is a few pixels tall by
  design - so the label rides across it; keep it short. Its type size is a per-size theme token
  (`ProgressTokens.ContentSizeXs..Xl`, plus `ContentColor`), so a label dropped into the smallest
  indicator still fits it, and anything placed inside overrides it. The content is `aria-hidden`:
  the indicator already announces its value and a reader would otherwise say the number twice - set
  `aria-valuetext` when the content says something the value does not.

### Changed

- **Breaking for custom themes: `ProgressTokens` has six new `required` properties** -
  `ContentColor` and `ContentSizeXs..Xl`, the colour and per-size type of the content an indicator
  now centres on itself (see Added). A theme outside this repository must state all six.

- **Breaking for custom themes: `FabTokens` gains `IconSizeSm` / `IconSizeMd` / `IconSizeLg` and
  `TabsTokens` gains `IconSize`.** Neither component ever set an icon size, so the glyph fell back to
  the icon component's own default - 22px on every FAB and every tab, whatever the size. On a FAB
  that is worse than a wrong glyph: a FAB is its glyph plus padding, so the container was off too.
  Material 3 Expressive's FABs measured 38, 54 and 78px against the 40, 56 and 96dp the spec
  gives; with the spec glyph they are 40, 56 and 96, corners 12, 16 and 28. The large step also
  takes 30dp of padding, because its 28dp corner makes it the large FAB rather than the medium one.
  Tabs now draw a 24dp leading icon in Material 3 and Material 2 and 20px in Fluent, each from its
  own spec; a speed dial's action buttons read the small FAB size instead of a hardcoded 20px. Aero
  and Liquid Glass follow Material 3, Visual Studio follows Fluent.

- **BREAKING: `PopoverPlacement` is now `Placement`, and `FlareFloatingActionMenu.Direction` is now
  `Placement` of that same type.** A speed dial could say which side of its FAB the actions open on,
  but not how they line up along it - they were always centred, so a FAB pinned to a screen corner
  opened a menu that hung half its width past the edge the button sat against. That is exactly what
  a popover already expressed, with a side and an alignment, so the speed dial takes the popover's
  type instead of growing a second one: `TopStart` lines up the left edges, `TopEnd` the right, a
  bare `Top` centres as before, and the left and right sides line up top or bottom edges the same
  way. The type drops its popover prefix because it no longer belongs to one component. Replace
  `PopoverPlacement.X` with `Placement.X`, and `Direction="FabMenuDirection.Up"` with
  `Placement="Placement.Top"` (`Down`, `Left`, `Right` become `Bottom`, `Left`, `Right`). Measured
  on the gallery with real clicks: the list's left edge meets the button's at `TopStart`, the
  centres meet at `Top`, the right edges at `TopEnd`.

- **Breaking for custom themes: `ChipTokens` has ten new `required` properties.**
  `IconSizeXs..Xl` sizes a chip's leading and trailing icons and `AvatarSizeXs..Xl` its avatar. The
  chip never had an icon size, so the glyph fell back to the icon component's own default and drew
  22px on a 32dp chip - taller than wide, too - where Material asks for 18dp; the close glyph drew
  12.6px. Both ends now read one ramp, since a language sizes the icon at one end the way it sizes
  it at the other, and they read it through the library-wide icon property rather than a chip-only
  one. The avatar ramp was already right and already correct at 24dp; it was just five literals in
  the component stylesheet that no theme could reach. Measured afterwards on a medium chip: icon
  18x18, close glyph 18px, avatar 24x24, height still 32.

- **BREAKING: `ButtonTokens.TextPaddingInline` is now a ladder of five - `TextPaddingInlineXs`
  through `TextPaddingInlineXl`.** The single property never reached a button. Two rules in
  `button.css` wrote the same local property at equal specificity, and the one that won was the size
  class - which every button carries - so a text button silently took the contained variant's
  padding. Measured on the component gallery in Material 2: the theme handed over `0.5rem` and the
  button painted `16px`. The variant now outranks the size, and the token is per size for the same
  reason the contained padding is: the tightening that reads right beside a small label is cramped
  beside a large one. A custom theme replaces its one value with five.

- **BREAKING: `Md3` and `Fluent2` are gone; use `MaterialDesign3Tokens` and `FluentUI2Tokens`.** Both
  were wrappers that forwarded `DesignReference` / `LightColors` / `DarkColors` to types that are
  already public in the reference-tokens packages, and both lived in a *theme* package - so reaching
  a lineage baseline meant depending on a theme, which is the coupling the reference packages exist
  to avoid. `Md3.DesignReference` becomes `MaterialDesign3Tokens.Design`, `Fluent2.LightColors`
  becomes `FluentUI2Tokens.LightColors`, and so on. `Aero`, `LiquidGlass` and `VisualStudio` keep
  theirs: those wrap internal types and are the only public way in.

- **Breaking for custom themes derived from `MaterialDesign3Tokens`: the reference package now holds
  baseline Material 3, not Expressive.** It is what
  every Material 3 theme derives from, and it carried Expressive's opinions: buttons whose label
  ramps to title-medium / headline-small / headline-large with the container, and the Expressive
  "island" menu - a 16dp panel with rounded items and each group its own elevated surface. Baseline
  Material 3 uses one button type style at every size and one classic 4dp panel with square items.
  The baseline theme had to subtract those again, so it derived from the Expressive assembly to get
  back to values the reference should have had. The Expressive theme now states them itself, which
  is what "Expressive overrides only what it changes" is supposed to mean. Neither theme moves: all
  979 of the baseline theme's token values and all 983 of Expressive's are unchanged, compared
  before and after.

- **A text button is now tighter than a contained one, which is what every theme had already asked
  for.** Because the old token never applied, text buttons rendered with the contained padding; they
  now take the value their theme declares. In Material 3 Expressive a medium text button goes from
  24px to 12px, in Material 2 from 16px to 8px. Icon-only buttons are untouched - they zero their
  padding with a direct declaration rather than through the token.

- **The Aero and Liquid Glass menus are the classic Material 3 menu again.** Both take the reference
  menu as it stands, so both had been drawing Expressive's island groups - inherited, never chosen.
  Eleven menu tokens change for each: the panel drops from 16dp to 4dp, items lose their 4dp corners
  and 2dp gaps, and a group stops being a separate elevated surface. A theme that wants the island
  back says so in eleven lines.

### Fixed

- **Material 3 Expressive now matches its own tables for the slider handle and the menu row.**
  Three measurements disagreed with the published spec. The slider handle ramp reads 44/44/44/68/108dp
  - flat for the first three steps, growing only for large and extra-large - and the medium step was
  52px against the table's 44dp. A menu row is 44dp in Expressive
  (`md.comp.menus.menu-item.height`) where baseline Material 3 keeps its 48dp list row
  (`md.comp.menu.list-item.container.height`), and the first and last rows take a 12dp outer
  corner so the ends of the list mirror the panel, against the 4dp every row between them takes.
  Measured on the rendered page afterwards: panel 16px, five rows at 44px, ends 12px, middles 4px.
  Baseline Material 3 is untouched - still a 48px row, square ends, a 4px panel - and so is every
  other theme, each of which states its own handle heights.

- **A meter separates its parts wherever the theme separates a progress bar's.** `FlareMeter`
  already borrows the linear progress track tokens for its height, rounded ends and resting
  background - the gap was the one member of that set it did not read, so under Material 3
  Expressive a meter and a progress bar sat on the same page with one showing a 4dp gap and the
  other running its parts together. The track now reads `--flare-progress-gap` too, rather than
  owning a second token for the same distance. A theme that draws no gap (Fluent UI 2, Aero, Liquid
  Glass, Visual Studio all set it to zero) gets the solid meter it had. Each part takes its own
  rounded ends exactly when there is a gap to justify them, at half the track height - a real
  length, because a 9999px corner beside a smaller one makes the browser scale the set down and
  paint it square. Measured at 8x on the component gallery: a 2px part stays a lozenge.

- **A slider under RTL fills from the correct end.** Its track, fill, zones, stop dots, marks and
  value bubble were all placed with physical `left` / `right` / `margin-right` - about a dozen and a
  half declarations in the stylesheet, plus the inline styles that position every band on the rail.
  Under RTL the native input flips its own value axis, so the thumb moved right-to-left while the
  paint stayed anchored to the left: the fill and the handle ended up at opposite ends of the same
  track. Everything is now logical, corners included - a band names `border-start-start-radius`
  rather than a corner order that only reads correctly left-to-right. Measured on the component
  gallery with a real click a quarter of the way in from the left edge: left-to-right it sets 25 and
  the fill hugs the left edge, right-to-left it sets 75 and the fill hugs the right, with the stop
  dots and marks landing on the same percentages in both. A vertical slider runs along the block
  axis and is unchanged. `slider.css` now sits under `LogicalDirectionTests` with progress and
  meter; the guard was confirmed to fail on a planted `left:` and `margin-right:` before it passed.

## [0.35.0] - 2026-09-12

### Changed

- **BREAKING: `MaterialDesignTokens` is now `MaterialDesign3Tokens`.** The public token base in
  `Flare.Theme.MaterialDesign3.Tokens` carries Material 3's opinions - tonal colour roles, pill
  shapes, surface-tint elevation - and its old name said only "Material", which is what let a
  Material 2 theme build on it. A custom theme that derives from it renames the reference; no value
  it exposes changed.
- **Breaking for custom themes: `TabsTokens` and `ChipTokens` have five new `required` properties.**
  `TabsTokens.TabHeight` / `TabMinWidth` / `TabPaddingInline` and `ChipTokens.FilledBg` /
  `ElevatedBg`. Tab height, minimum width and inline padding were literals in the stylesheet, and
  the chip carried only a radius and a height - so a language whose tab strip is a fixed 48dp, or
  whose chip is a grey pill rather than a tinted surface, could not say so. A theme outside this
  repository must state all five. Every built-in theme keeps the look it had.
- **Breaking for applications that relied on the boot script's default theme.** `flare-bootstrap.js`
  used to fall back to one
  specific theme and palette when a visitor had nothing saved yet, so every application on any other
  theme painted its whole first frame in the wrong one - and in the wrong colour mode - before .NET
  booted and corrected it. That is the flash the script exists to prevent, and guessing made it
  worse than not guessing. It now applies only what is saved, or what you name yourself:

  ```html
  <script src="_content/Flare.Components/js/flare-bootstrap.js"
          data-default-theme="md3-expressive" data-default-palette="md3-violet"></script>
  ```

  Set those two to the theme and palette you register in `Program.cs`. Without them the first frame
  is unthemed until the application boots - correct, but bare.
- **The theme engine's interop module is fetched while the runtime loads.** Every Flare application
  needs `flare-theme.js`, but nothing could ask for it until the whole .NET runtime had finished
  loading, so applying the theme waited on a round trip that had no reason to be late. The boot
  script now preloads it, which takes that round trip off the path to the first themed frame.

- **The component styles now reach the browser as one stylesheet instead of 108.**
  `flare-components.css` used to be a 3 KB file of 107 `@import` rules, and an `@import` is the one
  thing a browser cannot start early: it only learns the imports exist after fetching and parsing
  the file that names them, so the whole set arrived in a second, serialized wave that blocked
  first paint. Measured on the component gallery, that wave ran from 18 ms to 89 ms of a 96 ms
  DOM-interactive. The build now concatenates the parts, in the same order, into the single
  stylesheet the package ships: **108 requests became 1, and DOM-interactive went from 96 ms to
  28 ms.** No application change is needed - the stylesheet keeps its name and path.
- **The shipped stylesheet carries no comments.** They are written for whoever edits the source,
  which is not the browser: they were 190 KB of the 525 KB bundle and, compressed, 55 KB of the
  89 KB that crossed the network. The bundle is now **339 KB, 34 KB over the wire**, with the same
  2067 rules. The authored files keep every comment.
- **Breaking for applications linking a component stylesheet directly: the package no longer ships
  the individual component stylesheets.** They are authored sources
  that the build concatenates; nothing fetched them once the bundle existed, and shipping them put
  107 files plus their gzip and brotli variants into the package and into every consumer's publish
  output. An application linking one of them directly - none is documented - should link
  `_content/Flare.Components/css/flare-components.css` instead.

### Fixed

- **The Material Design 2 theme now matches the published Material 2 specification.** It had been
  built by eye, and an audit against the generated spec found eleven values that disagreed with it.
  The visible ones: the fallback button radius was a pill, which made the confirm-dialog and message
  box buttons the only capsules in a theme whose every other button is a 4dp rectangle; the large
  shape category was 8dp where Material 2 meets the screen edge square at 0dp; the light background
  was grey where the baseline is white, so a card was told apart from the page by a tint rather than
  by its shadow; and the dark theme's on-surface colour was Material 3's, carried in from the
  reference package. Elevation was the deepest of them - a dialog rests at 24dp, a navigation drawer
  at 16dp, a snackbar and a resting FAB at 6dp, a card at 1dp, and all of them were arriving at 4dp
  or 8dp, because the shared six-step scale has no room for those values. The selection controls
  followed: a checkbox is 24dp rather than Material 3's 18dp, and the switch is a 20dp thumb riding
  over a 34x14 rail rather than a thumb tucked inside a 52x32 pill. A navigation drawer is 256dp
  wide, not 360dp, and a card picked up by the pointer rises to 8dp, not 4dp. List rows shrank to
  48dp for one line and 64dp for two - Material 3 is what grew them to 56 and 72 - taken from the
  implementation, because the guidelines publish no list measurement at all. The dense pair is left
  alone and marked unsourced: neither the guidelines nor the implementation names a dense row.
- **The Material Design 2 theme no longer builds on Material 3 tokens.** It was written as a set of
  overrides on the Material 3 baseline, so every value nobody thought to override arrived as Material
  3 - which is how Material 3 colours, shapes, elevations and control geometry ended up in a Material
  2 application. It now states all of its own tokens, the way the Fluent and Material 3 themes do, and
  a guard (`MaterialDesign2_DoesNotBuildOnMaterialDesign3Tokens`) refuses it a reference to any other
  theme package. The base it used to sit on is
  renamed in the same move, above. No token value changed here - 829 of them carried across
  untouched.
- **A chip is as tall as its height token says.** It stood 34px against a token reading 32, because
  the label plus the vertical padding plus the border beat the minimum the token set - so the token
  named a floor nothing ever reached. The vertical padding is gone; the label is centred by the
  flexbox, as it already was.
- **A switch's thumb may now be larger than its rail.** It was capped to the rail's height, which
  made the pre-Material-3 switch - a ball riding over a thin track, which is what Material 2, Fluent
  and most desktop toolkits draw - unreachable through tokens: a theme asking for a 20dp thumb on a
  14dp rail got 14dp. A theme states both numbers deliberately, so the cap is gone. No built-in
  theme changes: every one of them already sized its thumb under its rail.

- **A popup no longer opens underneath the on-screen keyboard.** The placement engine measured the
  window, and a keyboard shrinks the visual viewport without changing the window or firing a resize -
  so a list opened from the field the reader had just tapped, which is every select and every picker,
  was placed against a viewport whose lower half was covered, and had no event to move it afterwards.
  It now measures the visual viewport and follows it. Measured with a select open and the visible
  area cut to 380px: the list moved from 470-720, entirely behind the keyboard, to 126-376, and back
  again when the keyboard closed.
- **`FlareDateTimePicker`'s popup reaches the top layer like every other overlay.** It was the one
  floating surface not on the shared positioning path: it measured the field itself, assumed a fixed
  panel height, and left the popup a plain fixed-position box. Any ancestor with a `transform` - an
  animation, a `will-change`, a `filter` - therefore dragged it off the screen; measured on a card
  with `transform: translateZ(0)`, the panel hung 38px below the bottom edge with its OK and Clear
  buttons unreachable. It now flips, follows scrolling and clears every clipping ancestor the way
  `FlareDatePicker` already did.
- **A tab set with a title or a button beside the tabs no longer paints them over each other.** The
  bar asked for its whole tab run, so a narrow header row shrank every item in proportion, header
  zones included - and a flex item narrower than its content does not clip it, it overlaps whatever
  is next. At 375px a title in a 31px box painted across the tabs and an action button painted
  outside the tab set. The bar now gives up the space instead (it scrolls, which the zones cannot),
  and the row wraps the bar onto its own line when even that is not enough. Wide layouts are
  unchanged.
- A gallery page documenting two components no longer squeezes its heading to nothing: the API
  links wrap when they do not fit beside it, instead of spelling the title out one letter per line.

## [0.34.0] - 2026-09-11

### Added

- **A theme derived from another one is now styled by it.** `ITheme.StyleFamilyId` names the visual
  family whose stylesheets style a theme, and the root element carries it as a second class next to
  the theme's own. It defaults to `Id`, and `Derive` keeps the base theme's family. Previously a
  derived theme rendered unstyled: every theme stylesheet is scoped to the class its own id produces,
  and a derived theme's id produces a class no stylesheet mentions. Set it through
  `FlareThemeBuilder.WithStyleFamily`, the `styleFamilyId` argument of `Derive`, or by implementing
  the property; a theme that ships its own `StyleAssets` needs none of these.
- Themes can publish optional JavaScript modules through `ITheme.ScriptAssets`,
  `FlareThemeBuilder.WithScriptAsset(s)` and `ITheme.Derive`. Modules load when the theme becomes
  active, including when it is active only for a `FlareThemeScope` subtree. No built-in theme uses
  this: a theme's own rendering belongs in its stylesheet wherever CSS can express it.
- `ThemeJsonSerializer` now round-trips `ScriptAssets` and `StyleFamilyId`. A theme exported and
  re-imported previously lost both. A file written before these existed still imports, as a theme
  that is its own family with no modules.

### Changed

- **BREAKING: `FlareProgress` is now `FlareProgressLinear` and `FlareProgressCircular`.** One type
  drew four unrelated things, and the circular one needed a JavaScript observer to turn the ring's
  CSS lengths into a radius - so every linear bar on a page resolved that service and ran an
  after-render loop for geometry it never used. The parameters did not overlap either: `Zones`,
  `BufferValue` and the stop indicator only ever applied to the linear track, and the circular
  variant ignored them.

  Migration: `<FlareProgress />` becomes `<FlareProgressLinear />`;
  `<FlareProgress Variant="ProgressVariant.Circular" />` becomes `<FlareProgressCircular />`.
  `ProgressVariant` is replaced by `LinearProgressVariant`, which has only the linear shapes -
  `Bar` (was `Linear`), `Buffer` and `Query`. `Value`, `Size` and `Color` are unchanged and now live
  on a shared `FlareProgressBase`. CSS class names, tokens and the theme's wave class are untouched,
  so stylesheets and themes need no edit.
- **BREAKING: Removed `FlareProgress.Wavy`.** Theme-specific progress styles now use CSS classes such
  as `Flare.Css.Classes.Md3e.Progress.Wavy`, so themes can add variants without changing the core API.
- **BREAKING: `ProgressTokens` no longer carries the wave.** `WavyEnabled`, `WavyHeight`,
  `WaveLength`, `WaveAmplitude`, `WaveSpeed`, `RingWaves` and `RingWaveAmplitude` are gone, and
  `LinearIndeterminateDuration`, `LinearIndeterminateEasing`,
  `CircularIndeterminateRotationDuration` and `CircularIndeterminateProgressDuration` are new
  `required` members. Every theme carried seven wave properties, including Material Design 3 and
  Fluent UI 2, which have no wave. Migration: delete the seven, add the four; a theme derived from a
  reference package with `with` needs no edit. The MD3 Expressive wave tokens now live in that
  package, as `Flare.Css.Tokens.Md3e.Progress`.
- **BREAKING: Removed `Css.Classes.Progress.Wavy` and `Css.Classes.Progress.Wave`.** The wave is a
  theme's own class; use `Flare.Css.Classes.Md3e.Progress.Wavy`. `Css.Classes.Progress.Decoration`,
  added and never released, is gone with the markup hook it named.
- **BREAKING: `ITheme.Derive` takes two more optional arguments** (`scriptAssets`, `styleFamilyId`).
  Source-compatible; code compiled against 0.33.0 must be rebuilt.
- `IThemeJsService` gained `EnsureModuleAsync` and a `SetThemeClassesAsync` overload that also takes
  the style family. Both have default implementations, so an existing adapter still compiles.

### Fixed

- MD3 Expressive indeterminate progress now keeps the specified gap between every active segment and
  the remaining track in both linear and circular indicators, including wave mode. The circular active
  arc and inactive track now follow the same six-second cycle without drifting apart.
- `Flare.ApiDocGen` now refreshes both the Gallery API registry and `docs/api`; CI and release checks
  detect drift in either generated output.
- **The MD3 Expressive progress wave is drawn in CSS and needs no JavaScript.** It reads as a wave
  rather than a row of half-circles, the circular wave's remaining track stays a plain ring as the
  specification asks, and both waves keep the thickness and wave size of their size step. The wave
  no longer depends on a module having been loaded, so a page renders the same whichever theme the
  reader visited first.
- Theme stylesheets no longer leak into a nested theme. MD3 Expressive's progress rules now stop at
  the first nested root of another theme, so a Fluent UI 2 `FlareThemeScope` inside an Expressive app
  keeps Fluent's progress. Every other Expressive sheet already did this.
- `FlareThemeScope` now loads the stylesheets and modules of the theme it scopes to. A subtree themed
  differently from the application previously got that theme's tokens but none of its component CSS.
- The linear progress track, its trailing stop indicator, its zones and its buffer fill are placed
  with logical properties, so they sit at the trailing end under RTL instead of the left edge.
- `FlareChart.AnimateUpdates` now animates data updates when Blazor replaces the SVG drawing,
  including sparklines, bars and value labels. Updates during an animation continue from the
  visible position. Changes to the drawing's structure still take effect immediately.

## [0.33.0] - 2026-09-06

### Changed

- **BREAKING: `FlareCheckbox` is generic - `FlareCheckbox<TValue>`, where `TValue` is `bool` or
  `bool?`.** `Value` was always `bool?` while `For` was always `Expression<Func<bool>>`, so the two
  could never name the same property: a `bool` on the model took `For` but refused `@bind-Value`
  (the generated setter assigns `bool?` to `bool`), and a `bool?` took `@bind-Value` but had no
  expression `For` would accept. A validated consent box - the commonest checkbox there is - had to be
  written with an explicit `Value`/`ValueChanged` pair and a `v == true` lambda.

  Now the bound type is yours to choose and `For` follows it:

  ```razor
  <FlareCheckbox @bind-Value="_model.Accepted" For="@(() => _model.Accepted)" Label="I accept" />
  ```

  Migration: `@bind-Value` infers `TValue` and needs no edit. A checkbox with no binding at all
  (`<FlareCheckbox Label="..." />`) needs `TValue="bool"`. A `bool?` field keeps working as the
  tri-state checkbox it was - `null` is still the indeterminate state, and clicking still resolves it
  to true or false. A `TValue` that is neither `bool` nor `bool?` now throws on first render rather
  than drawing an unchecked box forever.

### Fixed

- **The API reference now reports parameter defaults for generic components.** Every one of them -
  `FlareSelect`, `FlareField`, `FlareDataGrid`, `FlareRadioGroup` and the rest - showed no default for
  any parameter, because a default is read off a constructed instance and an open generic type cannot
  be constructed. 144 defaults were missing (`Size = FieldSize.Md`, `VirtualizeThreshold = 50`,
  `Variant = InputVariant.Default`, ...). The same fix restores the intended parameter ordering on
  those pages: own parameters first, inherited ones after.

## [0.32.0] - 2026-09-06

### Changed

- **BREAKING: `FlareText.AnchorId` is gone.** It set an `id` and drew a "#" deep link, which made a
  text component depend on the navigation manager and, once the link learned to copy, on the clipboard
  as well. An id is what the `id` attribute is for - `<FlareText id="install">` splats it like any
  other attribute - and an anchor can point at any element, not only at text.

  Migration is one line per heading: `AnchorId="install"` becomes `id="install"`, plus whatever draws
  the link beside it if you want one. The Gallery's `SectionAnchor`, built out of `FlareText`,
  `IFlareClipboard` and `NavigationManager`, is a worked example.

  What this buys is not tidiness: every `FlareText` on a page - and a page has hundreds - resolved two
  scoped services for a feature a handful of headings used.

- **Every optional package now declares its own CSS class names.** `Css.Classes.Carousel`,
  `Css.Classes.Kanban`, `Css.Classes.Barcode`, `Css.Classes.QrCode`, `Css.Classes.SignaturePad`,
  `Css.Classes.VideoPlayer`, `Css.Classes.QueryBuilder`, `Css.Classes.QueryEditor`, `Css.Classes.Rte`
  and `Css.Classes.Transfer` are new: if you style one of the satellite components, its class names are
  constants you can reference rather than strings you retype.

  `Css.Classes.Transfer.Item` and `Css.Classes.Rte.Tool` moved out of `Flare.Abstractions` into those
  packages, together with the focus ring and coarse-pointer minimum the core stylesheet used to give
  them. The name and the namespace are unchanged, so source keeps compiling; the types now ship in the
  package assembly, so a binary compiled against the old location needs a rebuild.

### Added

- **A drag-and-drop model in the core: `FlareDragContext` / `FlareDraggable` / `FlareDropZone`, on
  pointer events.** Flare had no drag model - it had four, and three of them did not work on a touch
  screen at all. The Kanban board, the tree, and the data grid's rows and columns each reached for
  native HTML5 drag-and-drop, which fires no event whatsoever in a mobile browser; only the board wrote
  a touch path, so reordering a table column or a tree node on a phone was impossible. Pointer events
  cover mouse, pen and finger in one code path, which is exactly what HTML5 drag-and-drop does not.

  `FlareDropZone.Placement` says what a zone accepts, and therefore what a drop means: `Into` (a column
  that holds cards), `Between` (an ordered list where a drop resolves to an index) or `Both` (each item
  splits into thirds - before it, into it, after it - which is what a tree needs). The index is reported
  WITHOUT the dragged item, so it is the position the item will occupy and can go straight into
  `List.Insert`. The context's `CanDrop` and the zone's `Accepts` are asked once at the start of a drag,
  so a zone that refuses never lights up and never takes the drop; `Group` keeps two unrelated sets of
  things apart inside one context. Escape cancels.

  **The interop budget is three calls per drag, and it is a constant**: which targets accept the item,
  where it landed, the gesture is over. Nothing in between. The browser owns the gesture - hit testing
  under the pointer, the preview, the insertion line, the hover classes. That is not an optimisation
  detail but the difference between a drag and a network round trip on every `pointermove` under Blazor
  Server. The gesture binds once per context rather than per item, so a list of a thousand draggables
  registers once.

  New `DragTokens`, so a dragged card, row and tree node finally look related: each surface used to
  paint its own drag state out of its own component tokens.

- **`FlareKanban` is the first surface on the shared model, and its cards gained an order.** Cards can
  now be reordered WITHIN a column - the old "dropped on a column" handler had nowhere to express a
  position: it filtered a flat list by column id, and the drop carried no position at all.

- **A data grid can be reordered on a phone.** Both reorders - rows and columns - moved onto the shared
  model; they were HTML5 drag-and-drop with no touch path, so neither worked on a touch screen. The
  table keeps its own `tr` and `th` (a wrapper between `tbody` and `tr` is markup the browser hoists
  straight back out): it declares the model's attributes on its own elements and answers
  `FlareDragContext.ResolveItem`, which is new and exists for exactly this.

  The insertion line's axis is MEASURED from where the first two items sit rather than taken from a
  declaration: neither `table-header-group` nor `table-row-group` says which way its children run. So a
  column drop draws a vertical line between headers and a row drop a horizontal one between rows, with
  nothing to configure.

- **The tree is the last of the four surfaces on the shared model, and it loses an interop call per
  `dragover`.** It used to ask the browser on EVERY drag event which third of a row the pointer was in -
  continuously enough that it had grown a "no more than one measurement in flight" coalescer to stay
  usable. Those thirds ARE `DropPlacement.Both`; they resolve in the browser now, and a whole drag costs
  three calls.

  An expanded branch is its own drop zone, so a node dropped between two children lands among THEM
  rather than beside their parent - the old flat handler had no way to say that.

  Two behaviour changes worth naming. A drop on the empty part of a branch now does nothing, where the
  old code reported the target as the source as well when no drag was in progress - a state reachable
  only by dispatching `ondrop` by hand, and never meaningful. And the thirds are measured against the
  ROW rather than the `li`, which is as tall as the whole expanded subtree: on a 300px branch every
  point used to be in the "top third".

- **`FlareChart.StickyDomain`: a value axis that does not shrink back, so a live chart stops moving.**
  A chart handed a fresh data set on a timer derives its domain from that set alone, so the top of the
  plot is always the current maximum: the value that CHANGED stays pinned to the top edge while the
  values nobody touched crawl underneath it. That is backwards, and it is exactly why a live chart
  reads as noise - the points that move are the ones that did not change. `YMin`/`YMax` pin the window,
  but a metric whose range is not known in advance cannot use them, and `ScaleMode` (0.29.0) chooses
  which SERIES the domain is measured over, not whether to measure it again at all.

- **`FlareChart.AnimateUpdates`: the chart moves to the new data instead of being replaced by it.**
  A new `Data` swaps the whole drawing, so every point is somewhere else the instant it arrives and
  the one value that actually changed is invisible among nineteen that did not. This walks the geometry
  to its new place, so a change reads as a movement. It is not `Animate`: that one replays the ENTER
  animation, redrawing the series from nothing, which on a chart fed by a three-second timer is worse
  than no animation at all.

  It covers everything the chart draws - bars, slices, radar spokes, and the value labels that travel
  with them. A drawing whose SHAPE changed still jumps: a series that gained or lost a point is a
  different path, and walking one into the other would slide every point into its neighbour's place and
  read as data that did not change.

  **The interop cost of an animated update is zero.** The browser is told once, when the chart appears,
  to watch the plot; after that it reads geometry it wrote itself and nothing crosses to .NET per
  update. Duration and easing come from the theme's motion scale, a reader who asked for reduced motion
  gets the jump, and a chart that did not ask for this loads no script at all.

- **A `FlareDraggable` can be reordered from the keyboard.** Tab to it, space picks it up, the arrows
  walk it through every position it could take, space drops it there, escape lets it go. None of the
  four surfaces that reordered had this, and a control only a pointer can operate is one half the
  readers cannot use at all. On by default (`FlareDragContext.KeyboardReorder`), because an item that
  can be dragged and cannot be reached is a defect rather than a preference - turn it off for a list
  long enough that a tab stop per item is worse than no keyboard path.

  The arrows walk the order on screen, skip a refused zone exactly as the pointer does, and draw the
  same insertion line. The position is also spoken through a live region, because a keyboard move has
  no preview to watch. Space never scrolls the page under a draggable, and the arrows stop scrolling it
  only once something is picked up.

- **A drag scrolls the container it is running out of.** Hold the pointer near the edge of a scrolling
  board, list or page and it scrolls, so a card can reach a column that was off-screen when the drag
  began. Without it that was impossible rather than awkward: `elementFromPoint` outside the viewport
  returns null, so an unseen column is not a target at all - and on a phone, where a four-column board
  shows one and a half of them, that is most of the board.

### Fixed

- **The numeric stepper hung out of the bottom of its field on a phone.** Both arrows are 48px tall
  there, because a coarse pointer takes the touch-target minimum - but they are stacked inside a field
  whose height is the field's, so two of them needed 96px in a 56px box and the down arrow ended up
  below the border, over the next label. Reported on `FlareNumericField` with `ShowStepper`.

  The minimum now applies on one axis: the button takes the full 48px of width, comfortably past the
  24px WCAG 2.2 AA floor, and the height the field has to give, which is half of it.

- **Two controls were invisible on a touch screen, and one of them was still tappable.** A tree row's
  drag handle and the deep-link anchor beside a `FlareText` heading were both drawn at `opacity: 0`
  and faded in on hover. A phone has no hover, so neither could ever appear - and a transparent
  element still takes taps, which made the heading anchor a control nobody could see and anybody
  could hit by accident, navigating the page for no visible reason.

  Both now follow what the data grid's resize handle and the slider's hover thumb already did: the
  fade-in lives inside `@media (hover: hover)`, so a coarse pointer keeps the control visible.

- **A disabled file-upload zone handed the dropped file to the browser, and the application went with
  it.** Drop a file on a `FlareFileUploadZone` whose `Disabled` is true and the browser navigated away
  to the file: the page the reader was on was simply gone. Nothing was uploaded, which is right for a
  disabled control; losing the page is not. The zone declared itself a drop target unconditionally, but
  the thing that ACCEPTS a drop is the hidden input, and a disabled input takes no file - so the drop
  was permitted, nobody consumed it, and the browser fell back to its own default. It is reachable
  without meaning to: `Disabled="_busy"` is the normal way to lock the zone while the previous file is
  being read, so a second file dropped during a slow read took the application off the screen. A
  disabled zone now refuses the drop itself, and no longer lights up for one it cannot accept.

  Introduced in 0.29.0 by the drop fix, so 0.29.0 through 0.31.0 are affected.

- **A tree node could be dropped inside its own subtree.** The branch left the tree with everything in
  it and nothing in the interface put it back. Every branch under the dragged node is refused before
  the drag is even visible now, so those zones never light up and cannot take the drop.

  `FlareDragContext.RefusedTargets` is new and is what made this expressible: a component that declares
  its drop zones as markup rather than as `FlareDropZone` components names the zones that must refuse.
  `CanDrop` is only asked about registered zones, so a tree - whose zones are its own `ul` elements -
  could never be covered by it.

- **A theme can set how much of the screen a surface takes.** Nine rules across the dialog, the data
  grid's filter menu and filter-builder tree and the shortcuts panel carried the measurement as a
  number - `calc(100dvh - 3rem)`, `max-block-size: 60dvh`, `max-width: 90vw` - which a theme has no way
  to repoint. They read `OverlayTokens` now: MD3 keeps 3rem of air (2rem on a phone) and lets a panel
  take 70% of the screen, FluentUI 2 runs tighter at 2rem/1.5rem and 75%. That difference was the point.

- **Two components could emit a CSS class that does not exist.** `FlareHidden` built its class from the
  breakpoint name, so `Below="Breakpoint.Xs"` produced `flare-hidden--below-xs` and
  `Above="Breakpoint.Xxl"` produced `flare-hidden--above-xxl` - there is nothing below the smallest tier
  or above the largest, so neither rule exists and the element simply stayed visible with nothing to say
  why. `FlareSnackbarProvider` built `flare-snackbar--normal` the same way, for the severity that has no
  accent rule at all.

  Both are fixed, and the shape that produced them is gone: every class and every custom property a
  component sets is named from the registry rather than assembled from an enum or a number.

- **A drag with a real pointer started nothing.** `startDrag` handed `onStart` the move that crossed the
  threshold rather than the press, and by then pointer capture has been taken - so every pointer event
  is retargeted to the capturing container and `e.target` is the container, never what was pressed. The
  drag-and-drop layer reads `e.target` to learn which item was picked up, found nothing, and returned.
  It only ever worked where capture silently failed. `onStart` now receives the press, whose
  coordinates are also what a grab offset is measured from.

- **Every "fit the screen" cap in the library uses `dvh` rather than `vh`.** The dialog fix in 0.31.0
  moved its own caps; the same unit was still sizing the DataGrid's filter menu, its filter-builder
  tree and the shortcuts panel. On a phone `100vh` counts the space behind the browser chrome, so a
  `vh` cap is too generous exactly where a cap is needed, and the actions row a filter menu promises to
  keep reachable was measured against a viewport taller than the screen.

- **A ribbon tab panel told a screen reader it was named by an element that does not exist.**
  `FlareRibbonTab` set `aria-labelledby` to `flare-ribbon-tab-<id>` and nothing ever wrote that id:
  the ribbon's tab buttons carried no `id` at all. A dangling reference reads as no name, so the panel
  announced itself unnamed. Both ends of the link are built from one place now. `FlareDocumentTab` had
  the quiet half of the same defect - its panel carried no `aria-labelledby` whatsoever - and points at
  its own tab too.

## [0.31.0] - 2026-09-05

### Changed

- **`FlareDataGrid`'s size, paging and sticky header are three independent parameters, and `Scroll` is
  gone.** Scrolling was never a mode: a grid scrolls when its rows do not fit the height it was given.
  Modelling it as a flag produced a matrix in which `Height` was gated on that flag - so a PAGED grid
  ignored the parameter it declares a `400px` default for, grew to the full height of its page, and the
  only way out was application CSS. That is the defect this release starts from; the rest follows from
  taking the three questions apart.

  `Height` is now a budget for the WHOLE component - toolbar, pager and footer inside it, only the rows
  scrolling - and it applies in every mode, paged or not, virtualized or not. An absolute length is
  still a cap: a grid with fewer rows is as tall as its rows. A PERCENTAGE now works, because it sizes
  the component rather than capping it (a percentage `max-height` against a content-sized parent
  computes to `none`, which is why `Height="50%"` used to do nothing at all). `Height` is `string?`, and
  `null`, `"auto"` or `"none"` remove the cap so the page scrolls instead.

  `PageSize` is a page size rather than a mode: `0` - the new default - puts every row on one page and
  shows no pager, and a positive size brings the pager back WITHOUT taking the scrollbar away. A paged
  grid that is taller than its budget scrolls inside it, which is the combination the old flag made
  impossible.

  `StickyHeader` (new, default `true`) is the third question. Sticky used to be a side effect of the
  scroll mode and could not be turned off; it now answers only itself, covers the whole header group -
  band rows, column titles and the filter row - and leaves pinned rows and the aggregate footer alone.
  Setting it to `false` also restores the ordinary border under the header, instead of the inset shadow
  a sticky header needs.

- **Every data row is rendered by one fragment.** The grid carried THREE row renderers - the plain path,
  a poorer one for the virtual path and a poorer one still for the grouped path - so turning on
  `Virtual` or a grouping level, neither of which is supposed to change what a row is, changed it:
  no `role="row"`, no `aria-rowindex`, no `aria-selected`, no row reorder, no expandable detail row, and
  in the grouped case no inline editing either, because it called the read-only cell renderer. The split
  cut the other way too, and worse: the tree indent and the expand/collapse toggle existed ONLY in the
  virtual renderer, so an ordinary paged tree grid - the Gallery's own demo included - rendered a flat
  list with no expanders. All three paths now render the same fragment, and the row's index travels with
  the item so `Virtualize` can hand its window the same row the plain loop does.

- **`Virtual` decides how many rows are in the DOM, and nothing else.** It used to replace paging,
  outrank grouping and be cancelled by `InfiniteScroll`; now it composes with all three. A virtualized
  grid pages, and recycles the rows of its current page - a provider is asked for the window inside the
  page rather than the window inside the set. A grouped grid virtualizes over its render LINES, group
  headers included, instead of silently losing the grouping. An infinite list recycles what it has
  accumulated, which is the combination a long one needs, since accumulating without recycling ends with
  the whole set in the DOM.

  Two things follow. Column widths are now resolved from the header while rows are recycled
  (`table-layout: fixed`), because automatic layout measures the cells that exist and a recycled window
  is a different set of cells at every scroll position, so a column's width changed with the scroll.
  And `Virtual` is now `bool?`: left unset, the grid
  recycles an in-memory source of more than 500 rows when it has a height to scroll in. Set it to
  `false` when every row must be in the DOM for the browser's own find or for printing. With an
  `ItemsProvider` the choice stays yours, since deciding would mean fetching the whole set to find out
  how big it is.

### Added

- **`FillHeight` is one contract on the container family, not a parameter three components happen to
  have.** A screen-fit page is a chain of definite heights, and every container between the shell and
  the thing that scrolls has to spend the height it was given rather than growing to its content. The
  switch existed on `FlareDataGrid`, `FlareTabs` and `FlareLayoutContent` and nowhere else, so a grid
  inside a card, a stack or a layout column had no way to participate and the documentation's own
  advice was a magic number in an inline style.

  `FlareContainerBase` now declares the parameter once - same name, same default, same documentation -
  and `FlareCard`, `FlarePaper`, `FlareStack`, `FlareGrid` and `FlareCol` join the three that had it.
  The shared half of the behaviour is one CSS rule (`.flare-fill`); the half only a component knows -
  a tab set's panels, a data grid's table container, a card's content region - stays with that
  component.

  Two containers deliberately stay out. `FlareResizable` already hands its height down as an ordinary
  block box, so a switch there would turn on something that already happens, and it would
  contradict the component's own purpose, which is a height the user drags. An accordion panel animates
  its height open and closed, and "spend the height you were given" has no meaning while that number is
  moving; making it work is an animation question, not a parameter.

  `FlareDialog` joins them with a mechanism of its own, because the scrim it sits on is a ROW flex
  container and the shared rule would take over the panel's width rather than its height:
  `FillHeight` there means the panel spends the whole height available to it instead of the height of
  its content - what a dialog holding a data grid wants, where a content-sized panel leaves the grid a
  few rows tall in the middle of an empty screen.

  The chain holds end to end: a fixed-height box, a filling card inside it, a tab set, and a data grid
  whose table container scrolls its rows - with no application CSS anywhere in it.

  A box that declares a `height` in its `Style` keeps it: filling works by replacing an element's
  height with a share of its parent's, so the two are contradictory, and the written number - the one
  visible in the markup - wins while the fill is dropped.

### Fixed

- **The grid's sorted and filtered projection is cached until the data changes, not until the render
  ends.** It used to be dropped at both render-cycle boundaries, so every render the grid caused for
  ITSELF - a row selected, a detail row opened, a cell focused, a column resized - re-ran the whole
  filter and sort over the entire set. On a hundred rows that is invisible; on the sets this grid is now
  expected to hold, it is the render.

  What made the per-render memo necessary no longer holds: `Virtualize` was handed the list directly and
  needed a fresh reference each render, and it is now handed a new `IndexedRows` wrapper over it. What
  makes the cache safe is that every path which changes the data now clears it through one method -
  twenty-two call sites cleared the paged cache by hand, and a second cache next to them would have been
  correct in twenty-two places and stale in the twenty-third. The parameter set clears it too, which is
  what catches an application mutating the list it already handed over.

- **A field asks the phone for the right keyboard.** Which on-screen keyboard appears is decided by
  `inputmode`, not by the input's html type: `type="tel"` alone gets the phone keypad in some browsers
  and a full QWERTY in others, and on Android it is `inputmode` that decides whether the decimal
  separator is on the keypad at all - so a decimal field could not be filled in in any locale that uses
  one. Nothing derived it, so every field got the keyboard its browser happened to pick.

  `FlareField` and `FlareTextInput` now derive it from `Type` (tel, email, url, search, number), and
  `FlareNumericField` derives it from the type it is BOUND to - `numeric` for an integral field, which
  must not offer a separator it cannot accept, and `decimal` for the rest. An explicit `InputMode`
  still wins, which is how `FlareMaskedField` keeps deriving a better one from its mask. A search field
  also gets `enterkeyhint="search"`; the other types are deliberately left alone, because whether Enter
  means "go", "next" or "done" is the form's question and a wrong label is worse than the plain one.
  `EnterKeyHint` is a parameter for the cases the page does know.

- **A tall dialog no longer hangs off both ends of the screen.** `FlareDialog` had no height cap and
  sits on a scrim that is `position: fixed` and does not scroll, so a panel taller than the window did
  not push a scrollbar anywhere - it simply overflowed in both directions with its title and its
  buttons past the edge, unreachable. A dialog of eighty paragraphs came out taller than the
  window with its title above the top edge and its content region not scrolling at all. It is capped to
  the viewport now: the header and the actions stay on screen and the content region scrolls.

  The panel is a flex column capped at `calc(100dvh - 3rem)`, the header and the actions keep their
  size, and the content region is what gives way and scrolls. Dynamic viewport units rather than `vh`
  throughout the file, including the two rules that already had a cap: on a phone `100vh` counts the
  space behind the browser chrome, which puts the top and bottom of the dialog under the URL bar - the
  exact failure the cap exists to prevent. The small-screen rule had this fix for phones only, which is
  why it went unnoticed on a desktop.

- **Infinite scroll loads without being told a page size.** It reads `PageSize` as a CHUNK size, which
  is a different question from "how many rows are on a page" - and the two stopped agreeing the moment
  `PageSize` started defaulting to `0`, meaning "do not page". A chunk of zero asks the provider for
  nothing and never reaches the short chunk that ends the accumulation, so the grid loaded forever and
  showed nothing. The chunk falls back to 50 when no page size is given. Both the Gallery demo and the
  existing test set `PageSize` explicitly, which is exactly why the regression was invisible.

- **A row's expanded detail follows the row, not the row's position.** Expansion was stored by index
  within the page, so sorting, filtering or paging left the same SLOT open and the detail of one row
  appeared under another. It is keyed by `RowKey` now.

### Migration

- `Scroll="true"` - delete it. It is what the default does: `PageSize` `0` renders every row with no
  pager. Note that `FlareDataGrid` captures unmatched attributes, so a left-over `Scroll="true"` does
  NOT fail the build - it lands silently on the root element and does nothing.
- `Virtual` is `bool?`. `Virtual="true"` and `Virtual="false"` are unchanged; a grid that left it unset
  and relied on "no recycling" now recycles above 500 rows, and says so with `Virtual="false"`.
- `Virtual="true"` no longer hides the pager. A grid that used `Virtual` as a way to switch paging off
  needs `PageSize="0"` as well - which, with the new default, usually means deleting the page size.
- `PageSize` defaults to `0`, not `10`. A grid that relied on the default now shows every row; set
  `PageSize` explicitly to keep a pager.
- `Height` applies to paged grids too, and bounds the component rather than the table container. Grids
  that used to grow freely now scroll at `400px` unless given `Height="auto"`; grids with an explicit
  `Height` are that tall in total, toolbar and pager included, rather than that tall plus their chrome.
- With an `ItemsProvider` or `Queryable`, `PageSize="0"` is one request for the whole set. Set a page
  size, `Virtual` or `InfiniteScroll` when the source is large and remote.
- CSS: `.flare-datagrid__wrapper--scroll` is replaced by `.flare-datagrid__wrapper--sticky-head` (the
  sticky header) plus `.flare-datagrid--bounded` / `.flare-datagrid--sized` on the root (the height).

## [0.30.0] - 2026-09-04

### Changed

- **Every floating panel in the library now escapes whatever its component was placed in.** A menu, a
  dropdown, a tooltip or a filter panel is drawn outside the box it belongs to by definition - that is
  what makes it a popup - and a `FlareCard`, a scrolling grid and a dialog all hide what their children
  paint outside them. So a chart's tooltip lost its top half inside a card, and a DataGrid menu filter
  lost the row that carries "Apply", which made the filter impossible to apply with a mouse. Both were
  reported from a real application, and both are one defect: an absolutely-positioned panel is clipped
  by its ancestors and there was no way out.

  There is one now, and every panel goes through it. `IOverlayJsService.PositionAnchoredPanelAsync`
  measures the anchor, places the panel in viewport coordinates - flipping to the opposite side when it
  does not fit and clamping to the screen when it still does not - and promotes it to the browser's top
  layer, where nothing on the page can clip it or paint over it, a modal scrim included. It follows the
  anchor on scroll and resize. `AnchoredPanelOptions` carries the placement, the gap, an anchor that is
  a point inside an element (a chart's data point, a code editor's caret) or a viewport rectangle (a
  context menu on the pointer), and the option to stay out of the top layer.

  Converted: `FlareMenu` and `FlareSubMenu`, `FlareTooltip`, `FlarePopover`, the DataGrid's menu filter,
  column picker and advanced filter builder, `FlareChart`'s hover tooltip, and `FlareCodeBlock`'s
  completion list. The select family and the date, time and colour pickers were already on the
  positioning half and gain the top layer. A browser without the popover API keeps the fixed panel,
  which is what those five shipped before.

- **`FlareTooltip` and `FlarePopover` are always collision-aware; `SmartPosition` is gone.** It was a
  switch for behaviour nobody would decline - a bubble hanging off the screen is never what was wanted -
  and on the tooltip it never applied to hover at all, only to a controlled `Open`. Hover and focus are
  now placed by two delegated listeners for the whole document, so a page with two hundred tooltips
  costs two listeners and one interop call rather than one registration each. `SmartPosition` also
  never worked as advertised where it did apply: it wrote viewport coordinates while the stylesheet kept
  the resting `transform: translateX(-50%)`, so the panel landed half its own width to one side.

- **`FlareTooltip.Offset` is `int?` and defaults to the theme's token.** It used to be `int` = 8, which
  quietly overrode `--flare-tooltip-offset`; unset, the theme decides, and setting it overrides the
  token on that one instance so the resting CSS and the placement engine cannot disagree.

- **`FlarePopover.MatchAnchorWidth` grows past the anchor when its content needs the room** (capped at
  the viewport), matching the select family, instead of pinning the panel to the anchor's width.

### Fixed

- **A tooltip arrow pointed at the wrong side after a flip.** The arrow was keyed off the placement
  that was ASKED for; it follows the side the bubble actually landed on now (`data-flare-side`).
- **`FlareBusy`'s veil had no stacking order.** It declared `z-index: var(--flare-z-overlay)` and
  nothing in the library or in any theme defines that variable, so the declaration was invalid and the
  veil was stacked by source order - under anything positioned later in the same container.
- **The DataGrid's menu filter caps its own height** and scrolls, so a column with more distinct values
  than the screen has room for still shows its buttons.
- **A scrolling grid's sticky header lost the line under it the moment the body moved**, so the data ran
  up flush against the column titles - or, with the filter row on, against the filter inputs, which is
  what the report described as rows going "under" the filters. Under `border-collapse: collapse` the
  TABLE owns and paints every collapsed border, and a sticky cell moves while the table does not: the
  header kept its background and left its divider behind with the first row. The header, the bordered grid's column dividers and the aggregate footer now draw
  their edges as inset shadows, which belong to the element and travel with it; the whole table is
  deliberately NOT switched to `border-collapse: separate`, which would double every cell edge and
  change how the frozen columns paint. A theme still sets the width and the colour.

### Documentation

- **Flare's positioning is stated in both READMEs**: built by backend developers, for backend
  developers - you should not need HTML or CSS to build any screen, and full CSS customization stays
  available. It is written down so that a screen which cannot be built from parameters is a bug rather
  than a matter of taste.
- **`FlareDataGrid.Height` says what it is**: a `max-height` cap in an ABSOLUTE length, not a height.
  A percentage there resolves against a content-sized box, which CSS computes to `none` - so the cap
  silently does not exist, the container never scrolls, and a `Virtual` grid gets a scroller that cannot
  scroll. `FillHeight` is what a percentage height was reaching for. Also in getting-started, EN and RU.

## [0.29.0] - 2026-09-04

### Added

- **`FlareChart.ScaleMode`: switching a series off no longer rebuilds the chart around what is left.**
  Clicking a legend entry asks to see the rest without that series; what it did was measure the value
  axis from the visible series only, so one click moved the axis window, re-rounded the grid lines and
  shifted every remaining mark - the reader lost the picture they were comparing against.
  `ChartScaleMode.FitAll` measures the axis from the whole dataset instead, so the series disappears
  and nothing else does. The default `FitVisible` is the old behaviour, unchanged. The same switch
  governs the bar group, because "does hiding a series re-flow the plot" is one question in two
  dimensions: `FitVisible` closes the gap the hidden series left, `FitAll` keeps every series in its
  slot. Applies to line, area, bar, stacked bar, combo and radar; the radial types divide a total
  rather than span an axis, so it does not apply to them.

### Fixed

- **A rich tooltip laid itself out as a column the width of its trigger.** The plain bubble is
  `white-space: nowrap`, so it sizes to its text whatever surrounds it; the rich one wraps, and a
  wrapping absolutely positioned box shrink-to-fits against its containing block - which here is the
  tooltip wrapper, that is, the trigger. On a 133px button the panel came out 96px wide and 168px tall,
  one or two words per line, and `--flare-tooltip-max-width` never bound because the available width was
  already under it. It sizes to its own text first now, with the cap applied to that.
- **Dropping a file on `FlareFileUploadZone` had never worked.** The zone gets its drag-and-drop from
  the browser rather than from its own code - the hidden file input is stretched over the drop area for
  exactly that reason - and a file input takes a dropped file as the DEFAULT ACTION of the `drop` event.
  The root cancelled that event, so the drop was thrown away before the input could assign `files`: no
  files, no `change`, and `change` was the only path to the handler. The stuck highlight was the same
  cause seen from the other end - `drop` and `dragleave` are mutually exclusive, so after a cancelled
  drop nothing was left to clear it. Clicking the zone and picking the same file always worked, which is
  why it read as "drag-and-drop is broken" rather than "upload is broken". The root now cancels
  `dragover`/`dragenter` only - without those the region is not a drop target at all - and clears the
  highlight from its own `drop`; the file list, the one part of the zone with no input beneath it,
  cancels its own drop so a miss there still cannot navigate the app away to the dropped file.
- **A drag over the zone re-rendered it on every `dragover` event**, which the browser fires
  continuously while a file is held there. The assignment was idempotent but the render was not skipped;
  it now costs one render per drag instead of one per event.
- **`FlareTimeSpanPicker` was the one field in the family with no field around it.** It put its
  segments straight into the chrome's field slot, so it had no border, no background, no edge padding
  and no height from the family ramp - beside any other field it did not read as a field at all, and
  its own stylesheet claimed the opposite ("segments inside the shared field frame"). It now draws the
  shared `.flare-input__field` well like every sibling: measured at 30 / 36 / 56 / 64 / 76px across the
  Xs..Xl ramp, matching the field next to it. Its segment row is the family's third structurally
  different control - beside TagField's chip input and the combobox trigger - so it joins them in the
  size grid and takes the same edge padding; the first digit used to sit against the border.
- **A hidden tooltip and a closed speed dial still took up the room they occupy when open, and gave a
  phone a sideways scrollbar.** Both are hidden by paint - `visibility: hidden` on the bubble, a faded
  item in the dial - which leaves the box in the layout at whatever its PLACEMENT put it. For a
  right-hand placement on an anchor near the window edge that is off the edge, and the collision engine
  only moves the bubble once it is shown. Measured at 375px: the tooltip page had 13px of horizontal
  scroll and the speed-dial page 91px, with nothing open on either. Both now collapse while hidden
  (`content-visibility`, restored before the show so the collision engine and the first painted frame
  still measure the real size) and both pages measure 0, closed and open. The close still animates -
  `transition-behavior: allow-discrete` holds the collapse until the fade has finished.

### Changed

- **`IScrollService`'s listener contract was written three ways and only one of them was true.** The
  interface said one throttled listener per subscription; the JS backend's own header and the service's
  remarks said one per scroll target, fanned out. The code did the first. Per subscription is now the
  chosen contract everywhere, and it is the right one on the numbers: sharing a listener between the
  subscribers of a target saves exactly one passive registration per extra subscriber and nothing else,
  because each subscription carries its own throttle - so the timers cannot be shared - and each already
  receives its own small position per window. What it would cost is a refcounted registry on the path
  where a disposed circuit and a live one have to unwind independently. Two subscribers on one target register two
  listeners, and disposing one unsubscribes exactly that one while the other keeps delivering.

## [0.28.0] - 2026-09-03

### Added

- **A screen-fit page is now three parameters and no CSS.** A page that fills the window instead of
  scrolling - a grid under a filter bar, two halves side by side - used to require four rules in the
  application's own stylesheet, each of them knowledge of a Flare internal: `min-height: 0` on the
  right flex item, `:not(.flare-tab-panel--hidden)` to keep inactive panels hidden, percentages
  against a definite parent. The chain is one of definite heights, and it was broken in three places,
  so each gets the same switch under the same name. `FlareLayoutContent.FillHeight` gives the frame
  around the page the height of the visible area - the shell is `100dvh` and the content region is a
  `1fr` row of it, but the frame between them had none, so every percentage below resolved against
  `auto`. `FlareTabs.FillHeight` stretches the panel container and makes the visible panel a flex
  column. `FlareDataGrid.FillHeight` drops the `Height` cap and lets the table container take what is
  left under the toolbar and over the pager. Each needs the one above it: a missing link resolves to
  `auto` and the whole chain collapses back to content height. Documented as a pattern in
  [Getting started](docs/en/getting-started.md), demonstrated on the Tabs page.
- **`FlareDataGrid.Scroll`: every row, no pager, one scrollbar and a sticky header.** Between paging
  and `Virtual` there was no supported middle, so applications reached it with `PageSize="100000"` and
  a copy of the library's own virtual-wrapper recipe. It is the right mode from a few hundred to a few
  thousand rows, and not only for the scrollbar: every row is really in the DOM, so browser find,
  keyboard navigation and printing reach all of them, which row recycling cannot offer. `Virtual` and
  `InfiniteScroll` still win when both are set - each already replaces paging, and both do it by
  recycling, which is the opposite of what this mode promises.
- **A chart series can now be absent from part of the axis.** `double.NaN` in `ChartSeries.Values`
  marks a missing point: the line breaks rather than dropping to the axis, no bar is drawn, the point
  is left out of the axis range and out of the tooltip. That is what lets a seasonal product share a
  twelve-month axis with a year-round one without a run of zeros reading as "sold none" - a zero is a
  value, and it drags the scale down to it. `ChartSeries.Gaps` builds the list from nullable data, so
  the series is written the way it is held: `[null, null, 12, 18, null]`. A value alone between two
  gaps has no segment to be drawn as, so it is marked with a dot rather than being silently invisible.
  Line, area, bar, stacked bar and combo; the radial types still read a gap as zero.
- **`ChartAnnotation.Layer`** decides which side of the data an overlay is on. Annotations always drew
  on top, which is wrong for the band kinds: a translucent "fact / plan" band over the values washes
  out the numbers it was drawn to frame, while the same band behind them reads as the background of
  the period. `ChartAnnotationLayer.Under` draws it after the grid and before the series; `Over`
  remains the default, so nothing moves unless it is asked to.
- **`FlareCsv`: the export pipeline without a grid.** The exporters take the grid's columns and the
  grid's rows, which is right for "export what I see" and has no answer for the two other ordinary
  cases - the full set behind a filtered view, and data that has no grid at all. `FlareCsv.Build`
  writes CSV from any rows and columns with the same escaping and CSV-injection guard the grid
  exporter uses, and `FlareCsv.DownloadAsync` hands it to the browser in one call.
- **`FlareCsvOptions`: separator, line ending, formula guard, culture and byte order mark.** The
  standard exporter was comma-only, so a spreadsheet in a locale whose decimal mark is a comma opened
  the file through an import wizard and applications wrote their own CSV to avoid it.
  `FlareCsvOptions.Spreadsheet` reads the current culture's list separator and number format and asks
  for the byte order mark; `FlareCsvOptions.Rfc4180` is the machine-readable end. `DataGridExporters.Csv(options)`
  passes either to the grid.
- **`FlareAccordion.HeadingLevel` / `FlareAccordionPanel.HeadingLevel`.** The panel titles were bare
  buttons, so screen reader heading navigation - the way a screen reader user skims a page - walked
  straight past the accordion's structure. The toggle now sits inside an element with heading
  semantics, as the WAI-ARIA accordion pattern requires. The level is a parameter because the right
  one depends on the surrounding document; 0 drops the semantics for an accordion that is a control
  rather than a section of the document.
- **`FlareCollapse.RegionLabel`** names the content region so it becomes a landmark a screen reader
  can navigate to.

### Fixed

- **A headerless `FlareCollapse` announced an unnamed landmark.** It emitted `role="region"`
  unconditionally, and in headerless mode there was no header id to point `aria-labelledby` at - which
  put an entry in the screen reader's landmark list with nothing to identify it by. The role is now
  emitted only when the region has a name: its header, or the new `RegionLabel`.

### Changed

- **Breaking: `DataGridExportColumn<TItem>` is now `FlareExportColumn<TRow>`.** The standalone export
  path needs the same column descriptor the grid path uses - a title, a value accessor and an optional
  formatter - and two parallel types would have meant a formatter written for one was unusable in the
  other. Rename at the call site; the shape is unchanged, plus a `TextOf(row, provider)` overload and
  an `Of(title, text)` shorthand.
- **Breaking for stylesheets that target grid internals: `.flare-datagrid__wrapper--virtual` is now
  `.flare-datagrid__wrapper--scroll`** (and `Css.Classes.DataGrid.WrapperVirtual` is `WrapperScroll`).
  The class marks a table container that scrolls in its own box with a sticky header, which three
  modes now share; naming it after one of them was already misleading before the third arrived.

## [0.27.0] - 2026-09-03

### Fixed

- **A field's height was set by whatever its well happened to hold, so the family did not line up.** The
  shared well was measured from its content, and the tallest thing in it won - which for a combobox
  trigger is the chevron, not the text. The misalignment was everywhere: under Material the trigger stood 2px OVER the text field at Xs/Sm/Md/Lg and 5px
  UNDER it at Xl (the sign inverts because the text line grows with the type step and the glyph does
  not); under Fluent the text field was 4px taller at every step, and the same `FlareSelect` was 4px
  taller with a leading icon than without. `FlareTagField` named a `2.75rem` literal of its own and sat
  10px under the field beside it, inverted between its own Sm and Md. The well now takes its height from
  a `--flare-input-height-{xs..xl}` ramp: a single-line well is exactly that tall, and a definite height
  is not measured from its content, so a chevron, a clear button, a picker toggle, a numeric stepper or a
  larger type step have nothing left to push against. Padding places the content inside that height
  instead of defining it, so every field in the family is one height per size in every shipped theme.
- **The chevron on a select and the chevron on a combobox were the same glyph at half the size.** Neither
  told the icon layer how big it was: `.flare-input__arrow` set no `--_flare-icon-size` at all, so it
  inherited a TYPOGRAPHY step (`--flare-typescale-title-large-size`), and `.flare-autocomplete__icon`
  carried a `0.75rem` literal - 12px against the arrow's 22px for the identical `expand_more`. Both now
  read `--flare-input-icon-size`, the token the leading/trailing icons and the picker toggles already
  used, as does the clear button, which had never stated a size either.

### Added

- `InputTokens.Height{Xs,Sm,Md,Lg,Xl}` (`--flare-input-height-*`): the field family's height ramp. A
  theme owns the five values and their ordering; a single-line well is exactly the step tall, and the
  two wells whose height is legitimately their content - `FlareTextArea` and `FlareTagField` - take it as
  a floor via the new `flare-input__field--grow` marker.

### Changed

- **Breaking for custom themes.** `InputTokens` has five new `required` properties, so a theme that
  builds the record from scratch must supply `HeightXs` through `HeightXl`; a theme deriving from a
  shipped one with `with` needs no change. Both reference themes measure their ramp off their own padding
  ramp, so nothing shrinks: Material lands on `56px` at Md - the M3 field height, which the text field
  had been missing by 2px - and Fluent on `46px`.

## [0.26.3] - 2026-09-03

### Fixed

- **A virtualized client-side `FlareDataGrid` showed only the first page.** `Virtual="true"` with an
  `Items` list and no banded composite fed `Virtualize` the output of `Sorted()`, which is paged: the grid
  handed over `PageSize` rows - ten by default - and Blazor correctly reported it had rendered all of them,
  leaving a zero-height end spacer and nothing to scroll. Sorting and filtering ran over the whole set and
  were then paged back down to ten, so the order looked right while the data was missing. The path now
  takes `SortedUnpaged()`, as the other two `Virtualize` call sites already did, and passes
  `ItemSize` - which also makes the documented `VirtualItemSize` parameter take effect there.
- **The TSV and Markdown exporters did not encode their cells.** A tab or newline in a value added a column
  or a row to the TSV, changing the file's shape rather than one value; a pipe broke a Markdown row and a
  newline ended it early, shifting every later value into the wrong column. TSV now writes `\`, `\t`, `\r`
  and `\n` escapes, which are reversible and keep the record count exact, and applies the same
  leading-character guard against spreadsheet formula injection that the CSV exporter already had. The
  Markdown exporter escapes pipes per the GFM tables extension and flattens newlines, leaving emphasis and
  other non-structural markdown alone.
- **`FlareSelect` and `FlareMultiSelect` were shorter than every field beside them.** The combobox trigger
  set its own `--flare-spacing-6`/`-8` padding instead of the family's `--flare-input-padding-md`, and the
  shared size ramp had no `md` entry to correct it, so the default and an explicit `Size="Md"` both missed
  the token - 6px shorter than a text field in MD3, 8px in Aero, and unreachable for a theme.
- **A striped `FlareDataGrid` hid the selection on even rows.** The stripe selector scored (0,3,2) against
  the selected row's (0,1,0) and won the cascade, so clicking an even row changed its state and not its
  appearance - except while hovered, where the selected-hover compound happens to tie the stripe and win on
  source order, which made selection appear under the cursor and vanish when it left. The stripe is now
  wrapped in `:where()`, which zeroes its specificity and leaves it as the row's base paint with the state
  layers above it.
- **`FlareAccordionPanel` ignored the `Expanded` parameter after the first render** and could not be driven
  by a controlled parent at all. It now runs the same mirror as `FlareCollapse`: a controlled panel follows
  the parameter on every set, an uncontrolled one keeps local state until the parameter itself changes - so
  a sibling-driven re-render still passes through without reopening a panel the accordion just collapsed.
- **Single-expand auto-collapse bypassed `OnBeforeToggle`.** Opening a sibling called straight into
  `CollapseAsync`, so "confirm before closing a panel with unsaved edits" did nothing in exactly the case
  that fires it. The guard now runs, and a refusal keeps the old panel open *and* stops the new one opening,
  rather than leaving two open. A panel declared `Expanded` in markup also registers with the accordion,
  which it never did - previously the first toggle of another panel found nothing to close.
- **`FlareField` and `FlareTextArea` rendered an empty supporting-text row.** Both always supplied the
  chrome a named `CounterContent` fragment whose body was conditional; the chrome decides the row exists by
  testing that fragment for null, and a fragment that renders nothing is still not null. The row and its
  column gap added 4px to every text field with no helper, error or counter. Both now pass the fragment
  only when there is a counter to show.

- **Inline code inside bold was not parsed.** `MarkdownParser` encoded an emphasis body flat instead of
  parsing it, so anything nested inside came out as literal markers: `` **`FlareSelect` was shorter** ``
  rendered the backticks as text. Emphasis bodies now recurse through the inline renderer, the way link
  text always did - code, italic-inside-bold and bold-inside-italic all resolve. Literal text still
  reaches the encoder on the way through, so nesting is not a hole in it, and a code span still binds
  tighter than emphasis, leaving `**` inside backticks alone.
- **One row that threw took down a whole `FlareDataGrid` render.** An `Auto`-typed column infers its type
  by running the caller's `Field` lambda, and it scans `Items` - the whole set - while the grid renders
  only the current page. A selector like `s => s.Latest!.Value` against an optional parent is safe for
  every row on screen and still threw on one the user could not see, killing the render batch with no
  hint of which column caused it. A throwing row is now skipped during inference; the app still sees the
  exception if it renders that row's cell, which is where it can act on it. The inferred type is also
  memoized per column now - the filter row was re-running an O(rows) scan for every column on every
  render.
- **An `FlareAccordionPanel` clipped content taller than a theme's ceiling.** The panel animated
  `max-height` to `--flare-accordion-content-max-height`, which had to be a number big enough for any
  content - both shipped themes named the same `2000px` - and anything taller stayed cut off while
  expanded. It now animates a grid track from `0fr` to `1fr`, the technique `FlareCollapse` already used,
  which expands to the content's own height whatever that is. The block padding animates with the track,
  because padding is part of a grid item's minimum contribution and would otherwise hold a closed panel
  open at exactly its own padding. Verified at 3672px of content: opens in full, closes to zero.
- **`FlareScrollTop` ignored its parameters after the first render.** The subscription was built once, so
  a parent that later moved `Selector` left the listener watching the old container while the click
  scrolled the new one, and a changed `ThrottleMs` never reached the listener at all. Both now
  resubscribe, and a changed `Threshold` re-tests the position already known instead of waiting for the
  next scroll event. A re-render that touches none of the three still keeps the same subscription.

### Changed

- Gallery: a **Virtual Scrolling** demo on the DataGrid page - 2000 client-side rows, no pager, scrolling
  in its own box. The configuration that broke above had no demo, which is why it broke unnoticed.

### Removed

- `AccordionTokens.ContentMaxHeight` (`--flare-accordion-content-max-height`). It existed only to give
  the old `max-height` animation a target, both themes set it to the same arbitrary `2000px`, and the
  grid-track animation that replaced it needs no ceiling. A theme that set it can drop the line.

## [0.26.2] - 2026-08-31

### Fixed

- **`Smooth` drew values the data does not contain.** The curve was a uniform Catmull-Rom spline, whose
  tangent at each point is `(p[i+1] - p[i-1]) / 6` - a slope that knows nothing about what happens between
  the points it connects. A flat run followed by a spike therefore had to dip below the flat run to arrive
  at the peak with the required slope: on a series sitting at 0 all month before a spike of 6500, the
  segment between two zero points was drawn through -1100. `FlareChart` now uses monotone cubic
  interpolation (Fritsch-Carlson). Its tangent limiter puts both control points of a segment between that
  segment's own endpoints, so by the convex-hull property the whole cubic stays there: a flat run stays
  flat, a peak stays at the peak, and a rising run never turns back. Cost is unchanged - one pass, one
  `double[n]`.
- **`Dashed`, `Dotted` and `DashDot` painted as solid lines.** Every line carried `pathLength="1"`, which
  rescales the unit that *all* dash lengths on that path are measured in - it was there so the draw-on
  animation could stroke a "1 long" dash across a path of any real length. A themed dash array lands in
  those same units, so `6 4` meant six whole path lengths of ink (one solid line) and `0.1 4` meant a tenth
  of the line and nothing after it. `pathLength` is now emitted only for a solid line, and the draw-on rule
  is scoped to `[pathLength]` accordingly - a patterned line keeps its own units and forgoes the draw-on,
  which it never actually got, since its inline dash array already outranked the animation's.
- **Dash arrays did not survive a theme changing the line width.** A round line cap adds half a stroke
  width to *both* ends of every dash, so the painted dash grows by one width and the painted gap shrinks by
  one. The Material arrays were authored against a stroke of 2; MD3 Expressive draws at 3, which left 9-long
  dashes separated by 1. They are now expressed in stroke widths -
  `calc(var(--flare-chart-line-width) * 2)` and `* 3` - and paint as 3w of ink and 2w of air at any width a
  theme picks. FluentUI2 is unaffected: it uses butt caps, where the cap costs nothing.

### Changed

- **The Gallery's first line chart carries a `Smooth` switch**, so the straight and smoothed rendering of
  the same series can be compared in place.

## [0.26.1] - 2026-08-31

### Fixed

- **Every anchored overlay inside an open drawer rendered off-screen.** A select, menu, tooltip,
  autocomplete or date picker opened inside a `FlareDrawer` was offset by the drawer's own origin -
  measured at 896px past the right edge of a 1600px window, which reads to a user as a dropdown that
  opens empty rather than as a layout bug. The cause was one declaration:
  `.flare-drawer--open { transform: translate(0, 0) !important; }`. That value and `none` paint
  identically and behave differently - any transform other than `none` makes the element the containing
  block for its `position: fixed` descendants, so Flare's correct viewport coordinates were measured
  from the drawer's corner. The open state now uses `transform: none`; the slide is unchanged, because
  interpolating a transform against `none` uses the identity matrix. An application cannot fix this from
  the outside: overriding the rule while the drawer is already open only retargets the running
  transition, which outranks an author `!important`.
- **The same defect in four more places**, none of which the report reached: the RTL drawer states
  (where the fix would otherwise not have applied), `FlareLayoutDrawer` in its floating and temporary
  variants - the navigation drawer of a whole application - a FAB menu action at rest, and the
  scroll-to-top button.
  Dialog, listbox, menu, snackbar and tab were checked and are clean: each animates in with a keyframe
  and no fill mode, so nothing is left holding a transform once it settles.

## [0.26.0] - 2026-08-30

### Breaking

- **`ViewportSubscribeOptions.ThrottleMs` and `ElementObserveOptions.ThrottleMs` are now `DebounceMs`.**
  Both were documented as a trailing throttle - "rapid resize events are coalesced so the callback runs at
  most once per window" - and neither is one. Each event restarts the timer, so dragging a window edge
  reports **nothing** until the drag settles, then reports the final size once. That is the right choice
  for a layout consumer and the wrong name for it; `IScrollService` genuinely throttles, so one name meant
  two guarantees. `ScrollSubscribeOptions.ThrottleMs` is unchanged.

### Added

- **`FlareGauge`** - radial, arc and linear on one shared arc geometry, factored out of `FlareChart` so
  the two cannot drift. Bands are `FlareZone` children rather than a gauge-only range type, and the
  needle is a `Target` value rather than a child component; the margin the scale needs is derived from
  the tick and label tokens instead of being a constant the theme cannot reach.
- **`Flare.Components.Barcode`** - a new add-on package with `FlareBarcode`: seven linear symbologies
  (Code 128 with automatic A/B/C subset switching, EAN-13, EAN-8, UPC-A, Code 39, ITF-14, Codabar)
  encoded in managed code, no JavaScript and no external encoder. `TryEncode` never throws, so an input
  a symbology cannot represent renders nothing rather than an unscannable symbol.
- **Five small components the parity batch called for**: `FlareBusy` (a delayed, minimum-duration busy
  overlay that never flashes), `FlareTimeSpanPicker` (a segmented duration field), `FlareNavigationGuard`
  (beforeunload plus Blazor's own location-changing handler behind one confirm), `FlarePullToRefresh`
  (pointer events with rubber-banding, and one scroll-position read per gesture), and
  `FlarePasswordRules.Evaluate`, which scores a password by distinct characters rather than character
  classes so a long passphrase outranks a short substituted word.
- **The upload row is finished**: `AllowRemove` and `OnRemove` for a queued or failed file, a
  `FileTemplate` for the row, and the two events the queue raised nowhere - `OnUploadStarted` and
  `OnUploadProgress`.

- **`DrawerVariant.Persistent` and `DrawerVariant.Responsive` now do something.** Both were documented
  variants that emitted no class and had no CSS: they rendered at `translateX(-100%)` with no way back,
  so two of the five variants had never been visible. Persistent is in the layout flow and collapses to
  zero width when closed (the content beside it takes the room back); Responsive is persistent above the
  medium breakpoint and the temporary overlay below it. The existing tests covered only the three
  variants that worked; all five are covered now.
- **A tablet shell in the Gallery** (`/mobile-shells`): the drill-down inbox at 768px, with a persistent
  drawer behind an app-bar toggle and the list and detail side by side - the same app in the form factor
  the phone shell has to drill down to reach.
- **Broken `<see cref="..."/>` and unknown Razor tags now fail the build** (`CS1574`/`CS1580`/`CS1584`
  and `RZ10012`). Both are warnings a full rebuild surfaces and an incremental one hides, and both are
  invisible at runtime: a dead cref is a dead doc link, and an unknown tag compiles to literal markup, so
  a mistyped component renders as nothing at all.

### Fixed

- **Every field dropped the consumer's `Class`.** All thirteen render `FlareFieldChrome` as their root
  and each forwarded `Style` and the splatted attributes while omitting `Class`, so the parameter
  compiled, appeared in the API reference and did nothing - on `FlareField`, `FlareTextArea`,
  `FlareSelect`, `FlareMultiSelect`, `FlareCombobox`, `FlareTagField`, `FlareNumericField`,
  `FlareMaskedField`, `FlareOtpField`, `FlareDatePicker`, `FlareDateTimePicker`, `FlareTimePicker` and
  `FlareTimeSpanPicker`. Any consumer styling a field through a utility class got nothing back. It
  surfaced as the Gallery's own search box overflowing a phone: the field asked to be hidden below the
  `Sm` breakpoint and the class never reached the DOM.
- **Eleven components could be wider than the container holding them**, measured at 375px and now
  capped: `flare-btn-group` ran 281px past the viewport with every button beyond the edge unreachable,
  a date range's two fields 199px, the OTP row 73px, the tab bar's end zone 42px, the toggle group 38px.
  A standard button group wraps; a connected group and a toggle group scroll inside their own frame,
  because a segmented control that wraps grows rounded corners in the middle of the run. Field roots,
  `FlareTabs` and `FlareOnThisPage` take `max-inline-size: 100%`, and the flex items inside them can
  finally shrink.
- **The chart's screen-reader table gave the page 49px of horizontal scroll.** It uses the standard
  visually-hidden recipe, which fails on a `<table>` twice over: automatic table layout treats `width`
  as a minimum, and a table is at least as wide as its caption - so a "1px" element measured 368px, and
  an absolutely positioned box still counts toward its container's scrollable area. Both that table and
  `.flare-visually-hidden` are now pinned to the origin.
- **The IDE's document-tab close button was invisible on a touch screen and still took taps.** It sat at
  `opacity: 0` until hover; a close control nobody can find and can hit by accident. Now hidden only
  where hovering exists, with a finger-sized hit area where it does not.
- **The generated API reference had been stale for six components.** `FlareGauge`, `FlareBusy`,
  `FlareBarcode`, `FlareNavigationGuard`, `FlarePullToRefresh` and `FlareTimeSpanPicker` were missing
  and three Gallery-internal enums were documented as public API. The generator now skips application
  assemblies, so it produces the same registry wherever it is run, and CI checks the file on every push
  instead of only at a release tag - where 0.26.0's first attempt failed.
- **Row-shaped touch targets were 32-40px**: a tree row, a listbox option, a transfer item, a nav link
  and a menu entry now take the touch-target minimum in height. A full-width row is as wide as its list,
  so only its height was ever the question.

- **Thirty-eight attributes across the Gallery were not parameters of the components they sat on.**
  `FlareStack` had been renamed (`Direction`/`Spacing`/`AlignItems` -> `Row`/`Gap`/`Align`) and fourteen
  demos still used the old spellings; three export demos put `Exporters` and `ExportFileName` on the grid
  instead of the `DataGridExport` control in its toolbar, so **no export control rendered at all**;
  `FlareAvatar` was given `Icon`, `Label` and a `Variant` that does not exist. All were silent.
- **`FlareUploadFileList` passed `Indeterminate` to `FlareProgress`, which has no such parameter.** A
  queued file showed a determinate bar at zero instead of an indeterminate one; `FlareProgress` reports
  indeterminate by having no `Value`.
- **Eight DataGrid demos rendered nowhere.** Five are now on the page (the advanced filter builder,
  resizable columns, loading indicators, Excel/JSON/TSV export and a custom exporter); three duplicated a
  registered demo or contradicted their own names and are removed. The Gallery is the documentation, so a
  demo that renders nowhere is a gap that looks like coverage.
- **The Gallery's build-version label had stopped being rendered by anything.** Restored to the secondary
  nav's footer, where there is room to read it.
- **`flare-mode-light` was never applied.** It carries `color-scheme: light`, and the theme provider
  emitted a class for dark and for high contrast and null for light. With a dark color-scheme inherited
  from the host page or the UA, Flare rendered its own surfaces light while the native controls inside
  them - scrollbars, select popups, date pickers - stayed dark.
- **`FlarePaper` ignored `Padding="FlareSpacing.None"`.** It mapped None to no class at all, which is
  correct only while nothing else gives `.flare-paper` a padding - an application stylesheet that did
  would find the parameter did nothing.
- **An in-flow drawer anchored right drew its divider on the window side**, where nothing sits, rather
  than against the content beside it.
- **A persistent drawer announced itself as a modal dialog.** `role="dialog"` and `aria-modal="true"` told
  a screen reader the rest of the page was inert while it sat in the layout beside it.
- **Five `<see cref="..."/>` links pointed at parameters renamed in 0.25.0**, and a Gallery select shipped
  with an invented `<FlareOption>` tag that compiled to literal markup, so it had no options at all.

### Changed

- **DataGrid column resize runs on pointer events.** It listened for `mousedown`/`mousemove`, which a
  touch drag never fires, and the handle was additionally hidden behind `:hover` - invisible and inert
  on a phone at once. It now uses the same `startDrag` primitive as the splitter, the resizable
  container and the dialog move, and the handle stays visible where there is no hover to reveal it.
- **`FlareMaskedField` asks for the right on-screen keyboard.** Every preset is digits - phone, date,
  time, IP, credit card, SSN - and all of them opened a full QWERTY. The hint is derived from the mask
  rather than the preset, so a custom all-digit mask gets it too and a mask with letter placeholders
  correctly keeps the full keyboard.
- **Touch targets on the dense chrome.** The drawer toggle, tab overflow arrows and small buttons grow
  to `--flare-touch-target-min`; a chip's delete, a tab's close and a field's dropdown arrow keep their
  size and gain a centred hit area, because growing those icons would grow the chip and the tab with
  them. The calendar day is deliberately not in either group: at a 48px minimum its seven `1fr` columns
  demand 360px inside a 295px panel, so the day can only reach the minimum once the panel is responsive.

- **The JS layer's shared plumbing moved into one module** (`flare-dom.js`): a teardown registry, a
  `listen` that hands back its own removal, and the element resolution that had been written three times.
  Fifteen near-identical `Map` registries collapse onto it, and registering twice can no longer leak the
  first registration. This closes the JS audit.

## [0.25.0] - 2026-08-29

### Breaking

- **Twenty-one content slots are renamed to `XxxContent`.** Razor decides that a child element is a
  named slot by matching its tag name against the component's `RenderFragment` parameters, so an
  application component called `Icon` written inside a Flare component that has an `Icon` slot bound to
  the slot and never rendered - with no diagnostic, because both spellings are legal. Rename in markup:

  | Component | Was | Now |
  | :-- | :-- | :-- |
  | Alert, FloatingActionButton, Dialog, EmptyState, FileUploadZone, BottomNavItem, NavLink, Step | `Icon` | `IconContent` |
  | Drawer, NavMenu, OptionList | `Header` | `HeaderContent` |
  | NavMenu | `Footer` | `FooterContent` |
  | CardHeader, Chip | `Avatar` | `AvatarContent` |
  | CardHeader | `Action` | `ActionContent` |
  | Dialog | `Actions` | `ActionsContent` |
  | NavLink | `Badge` | `BadgeContent` |
  | Lazy | `Placeholder` | `PlaceholderContent` |
  | OptionList | `Empty` | `EmptyContent` |
  | FieldChrome | `Counter` | `CounterContent` |
  | Image | `Fallback` | `FallbackContent` |

  `Icon` was two problems, not one: eight components exposed it as a fragment while eight others exposed
  `Icon` as a `FlareIcon` **value**, so the same parameter name meant different things depending on which
  component you were reading. An `Icon` of type `FlareIcon` is unchanged - it is a value, not a slot, and
  `Icon` now always means an icon. Deliberately kept: `Columns` and `Grouping` on the data grid (collection
  slots every grid library spells this way), and `Leading` / `Trailing` / `Zones` / `Composite` /
  `Activator` (positional or domain terms nobody names a component after).
- **`--flare-fab-radius` is now `--flare-fab-radius-md`.** The constant behind it was already called
  `Radius.Md`; the CSS name did not say so.

### Added

- **`FlareFileUpload*` uploads, and the transfer belongs to the application.** `Uploader` takes a
  `Func<FlareUploadContext, Task>` - the file, a progress sink and a cancellation token - so anything an
  `HttpClient` can do works, including a presigned `PUT`, a resumable protocol and a token that refreshes
  mid-upload. Flare owns the queue, `Concurrency`, cancellation, retry and the whole visual state:
  per-file progress, an error row, cancel and retry affordances, six tokens for the row states. A `Url`
  convenience remains for the simple case (`IFlareUpload.To("/api/files")`), but it is no longer the
  contract, because a URL and a header dictionary cannot express any of the cases above.
- **Mobile shells in the Gallery** (`/mobile-shells`): a list/detail drill-down where the back affordance
  is bound to whether there *is* anywhere to go back to, and a phone-width form shown as a pair - the
  default field size beside `Size="FieldSize.Sm"` at 360px, so the density question can be judged at the
  viewport it was reported at rather than argued about.
- **`Css.Tokens.LocalVars`** - the seventeen per-instance channels a component writes on its own element
  and its own CSS reads back (a clock hand's angle, a grid cell's span, a tree row's indent). They are not design tokens and a theme
  does not set them.

### Fixed

- **`FlareProgress` read all eight of its wave and ring tokens by string literal.** A token read by name
  is the one corner of this problem that fails silently: the read returns its fallback and the wavy
  progress bar simply never switches on. They are read by constant now.
- **Every open overlay attached its own document listener.** A `documentBus` keeps one listener per event
  type alive while its registry is non-empty.
  **Three open dialogs now add one listener instead of three, and two popups one instead of two.**
  Because attaching is tied to the
  registry being non-empty, a caller can no longer leak a listener by forgetting to remove one.

## [0.24.0] - 2026-08-29

### Breaking

- **Theme packages gain a required `DesignTokens.Scrollbar`** and will not compile until it is set.
  Themes that derive from the MD3 or Fluent packages need no change.
- **Scrollbars are now painted by the theme rather than the browser.** On a dark theme that replaces a
  light system scrollbar with a muted one; a theme that wants the browser's own back sets
  `--flare-scrollbar-width` to `auto` and the colours to `auto`. An application that does not link
  `reset.css` is unaffected, which is the existing opt-out for everything else in that file.

### Added

- **A scrollbar scale.** Six tokens: `--flare-scrollbar-width`, `-size`, `-thumb`, `-thumb-hover`,
  `-track`, `-radius`. Scrollbars were the last surface in a Flare application the browser painted on its own,
  which on a dark page meant a light scrollbar and the loudest thing on screen. Two mechanisms are fed
  from the six tokens because neither covers every engine - the standard `scrollbar-color` pair and the
  `::-webkit-scrollbar` pseudo-elements Safari still needs. The declaration sits on `html` and
  `scrollbar-color` inherits, so one rule reaches the shell panel, the grid body, every listbox, code
  block and dialog.
- **Content written between the tags now means something on every component that renders caller text.**
  `ChildContent` where the caller's text is the whole of what the component renders - `FlareChip`,
  `FlareCheckbox`, `FlareRadio`, `FlareSwitch`, `FlareDivider`, `FlareLinkTab` - and `XxxContent` where
  it is one named part: `FlareSlider.LabelContent`, and `LabelContent` on **all thirteen fields** from a
  single parameter on `FlareFieldBase` forwarded through the shared chrome. A label is so often more
  than a string - a unit, a link in a consent line, a help affordance - and until now writing one was
  silently discarded.
- **`FlareColumnBase.TitleContent`** - a DataGrid column or band header can carry markup, on both the
  plain and the banded header path. `Title` stays required and unchanged: it is not only the heading but
  the column's identity and its name in the export, the filter menu, the column picker, the aggregate
  rows and the edit dictionaries, all of which need text.

### Fixed

- **Content between the tags of a component with no slot was silently dropped.** The build stayed
  green throughout. A first pass over the `.razor` files found 21 such components; walking the assembly by
  reflection found 15 more, because the whole field family declares `Label` on `FlareFieldBase` and a
  text search cannot see an inherited parameter. All of them now either take a fragment or are exempt
  for a stated reason.

## [0.23.0] - 2026-08-29

### Breaking

- **Remove the `flare-components.js` script tag from your host page.** The line to delete is
  `<script src="_content/Flare.Components/js/flare-components.js"></script>`.
  That file is now an ES module the services import on first use, so leaving the tag in place is
  a syntax error in the browser. It was the one manual setup step Flare had, and forgetting it failed
  silently at runtime: a frozen DataGrid column, a lazy block, a table of contents, an OTP field, a
  clipboard fallback or a download would throw `Could not find 'FlareDataGrid.updateFrozenOffsets'` the
  first time it reached for JS, with nothing at compile time to warn you. This was found in a production
  application that had hit exactly that. `flare-bootstrap.js` still belongs in `<head>` - it is
  unchanged.
- **`IOverlayJsService.RegisterOutsideClickAsync` and `RemoveOutsideClickAsync` are gone.** Use
  `RegisterDismissAsync` / `RemoveDismissAsync`, which had the identical pointerdown handler plus a
  `focusout` that also dismisses when focus leaves by keyboard.

### Added

- **`IScrollService` derives the horizontal axis too.** `ScrollPosition` always reported `Left`,
  `ScrollWidth` and `ClientWidth`, but only the vertical half was turned into anything usable. Now
  `HorizontalProgress`, `AtHorizontalStart`, `AtHorizontalEnd`, `OverflowsHorizontally` and
  `OverflowsVertically` sit beside their vertical counterparts, `ScrollChange` carries `HorizontalDelta`
  and `HorizontalDirection`, `ScrollDirection` gained `Left` and `Right`, and
  `ScrollSubscribeOptions.Axis` chooses which axis a `DirectionOnly` filter watches. A carousel, a
  horizontal timeline or a Gantt chart gets the same derived values a reading pane already got. Under a
  right-to-left writing mode the browser reports a negative `scrollLeft`, so horizontal progress is
  measured as distance travelled rather than distance from the visual left.
- **`FlareChip` takes its label as child content.** `<FlareChip>42</FlareChip>` now renders, and content
  between the tags wins over the `Label` string.

### Fixed

- **Content written between the tags of a component with no `ChildContent` was silently dropped**, with
  a clean build. Every Flare component inherits an `AdditionalAttributes` catch-all, so Razor emits the
  child fragment as an untyped attribute instead of failing to compile; it lands in the unmatched
  dictionary and splatting discards it. `FlareChip` is fixed; the twenty other components that display
  caller text and accept no children have the same shape.
- **Fourteen of the twenty JS callbacks into .NET were unguarded**, so a navigation, a disposal or a
  dropped connection produced unhandled promise rejections. Three more were guarded with a `try/catch`
  that only ever caught a synchronous throw and never the rejected promise. All twenty now handle both.
- The Gallery's changelog page parses release bodies as they come near the viewport rather than all at
  once: **47 entries, 14 parsed on load** instead of 47.

### Changed

- The scroll service page demonstrates both axes on a box it owns, so it can be exercised without the
  page itself being long enough to scroll.

## [0.22.0] - 2026-08-29

### Breaking

- **Material Design 3 no longer draws a rule around the shell chrome.** The app bar, the drawer and the
  nav menu's header and footer all lost theirs. Core CSS had `border-bottom: 1px solid ...` written into
  the shell itself, so every
  theme inherited a separator the M3 specification does not describe - M3 separates a top app bar by
  raising its container tone and a drawer by its surface tone, not with a line. Those five edges are now
  tokens (see Added); MD3 sets them to `none` and Fluent UI 2 keeps its 1px stroke. To put a rule back,
  set the token: `style="--flare-layout-appbar-border: 1px solid gray"`.
- **`--flare-input-padding` is now `--flare-input-padding-md`**, and `InputTokens.Padding` is
  `InputTokens.PaddingMd`. The medium step gained four sized siblings, and an unsuffixed name beside them
  reads as a base the others modify rather than as one step of a ramp.
- **Theme packages gain required members and will not compile until they are set**: the whole new
  `DesignTokens.Border` scale, `AppBarTokens.Border`, `LayoutTokens.AppBarBorder` / `DrawerBorder`,
  `DrawerTokens.Border` / `SectionBorder`, and `InputTokens.PaddingXs` / `PaddingSm` / `PaddingLg` /
  `PaddingXl`. Themes that derive from the MD3 or Fluent packages need no change.
- **`setupCollision` is gone from `flare-collision.js`.** It added a window `scroll` and a window `resize`
  listener on every call and removed neither in its own `destroy()`. Nothing called it - `ICollisionService`
  only ever invoked the pure `calculatePlacement`, which is unchanged. Anchored panels that follow their
  anchor are positioned by `positionAnchoredPanel` in `flare-overlay.js`.

### Added

- **A border scale: `--flare-border-width`, `-width-emphasis`, `-style`, `-divider`, `-outline`.** Whether
  a design language separates things with a hairline, a heavier rule, a dashed line or nothing at all is
  one decision, and until now core CSS made it in 86 places. The colour beside each of those literals was
  already a token, which is exactly why they read as harmless. Five tokens now answer it for the whole
  library; a component whose rule has its own colour composes the width and style with that colour.
- **Five tokens for the shell chrome edges**: `--flare-appbar-border`, `--flare-layout-appbar-border`,
  `--flare-layout-drawer-border`, `--flare-drawer-border` and `--flare-drawer-section-border`. The last is
  shared by the drawer header and the nav menu's header and footer, because the rule under a panel header
  is one decision wherever the panel comes from.
- **A per-size field padding token for every step**: `--flare-input-padding-xs` through `-xl`. The size
  grid used to hold four literal lengths in core CSS while the theme owned only the medium step, so a ramp
  half-owned by core could not stay ordered around it.

### Fixed

- **Under Material Design 3, `FieldSize.Lg` rendered a field 4px SHORTER than the default.** Large carried
  14px of block padding, authored in core against a shorter medium, while MD3's medium is the 56dp field's
  16px - at the same font size, so the large size did nothing but shrink. The ramp now reads 26 / 32 / 52 /
  60 / 75px. The bug was theme-dependent: under Fluent UI 2, whose medium is 12px, the same literals
  happened to be ordered.
- **The tab bar crossed the interop boundary on every scroll event.** It reports three booleans, so a drag
  from one end of an overflowing bar to the other has two interesting frames out of a hundred. Coalesced
  to a frame and gated on an actual change, so 60 scroll events that change nothing now produce **1**
  interop call instead of 60.

### Changed

- **81 literal border declarations across 30 core stylesheets now read the border scale.** Every one was
  verified to expand back to exactly the value it replaced, so nothing changes visually until a theme
  decides otherwise - which is the point.

## [0.21.0] - 2026-08-29

### Breaking

- **`IUiJsService.RegisterScrollTopAsync`, `RemoveScrollTopAsync` and `ScrollToTopAsync` are gone.** Scroll
  watching and scroll-to-top moved to the new `IScrollService`. The old handler crossed the interop
  boundary on every single scroll event with no throttle at all; the port throttles in the browser, before
  the crossing. Inject `IScrollService` and call `SubscribeAsync` / `ScrollToTopAsync` instead.
- **`IOverlayJsService.LockBodyScrollAsync` and `UnlockBodyScrollAsync` are gone.** The body scroll lock
  moved to `IScrollService.LockAsync()`, which returns a token: dispose it to release. One counter has to
  own `body.style.overflow`, or two modules take turns restoring each other's saved value. Replace the
  paired calls with `_lock = await Scroll.LockAsync()` and `await _lock.DisposeAsync()`.
- **A chart's value axis now rounds itself to whole steps by default.** A line over 94..470 used to run
  from exactly 94 to exactly 470, labelled 94 / 188 / 282 / 376 / 470 with the data touching both frame
  edges; it now runs 0..500 labelled 0 / 100 / 200 / 300 / 400 / 500. Set `NiceScale="false"` for the old
  behaviour. An axis pinned by both `YMin` and `YMax` is unaffected - it was never rounded.

### Added

- **`IScrollService` - one port for observing and driving scroll.** Throttled subscriptions on the page or
  on any container, programmatic scrolling, scroll-into-view, and a reference-counted body lock. It is
  shaped like `IBrowserViewportService` on purpose, so there is one idiom to learn: `IAsyncDisposable`
  tokens instead of an observer interface, no `DotNetObjectReference` to create, throttling in JS before
  the interop crossing, and prerender-safe getters. Until now an application could not observe scroll at
  all without writing its own JS module next to the five Flare already shipped.
- **`ScrollChange` carries what a handler actually branches on** - `Top`, `Delta`, `Direction`,
  `DirectionChanged`, `Progress`, `AtStart`, `AtEnd` - so no subscriber recomputes them from raw offsets.
  `ScrollSubscribeOptions.DirectionOnly` wakes a handler only when the reader turns around, and
  `DirectionThreshold` stops a trackpad's jitter from flapping it: a hide-on-scroll app bar is those two
  options and four lines.
- **`ScrollTarget`** - the page by default; an `ElementReference` or a CSS selector converts implicitly.
  A selector is what an app shell usually needs, because the scrolling panel belongs to the layout rather
  than to the component doing the scrolling.
- **`FlareChart.YAxisTickCount`** - the number of horizontal grid lines. Null (the default) derives the
  count from the plot height on the same budget rule the X axis has used since 0.19.1, so a 120px chart
  draws three lines where a 600px one draws nine, instead of both drawing five. A default 220px chart
  still draws the five it always did.
- **`FlareChart.NiceScale`** - axis rounding on the 1/2/2.5/5/10 progression, on by default. This is what
  makes a tick count worth having: seven lines over 94..470 without it reads 94 / 156.7 / 219.3, which is
  worse than the five it replaced. Round numbers win over an exact count, so the drawn total can differ
  by one; turn it off for exactly the count you asked for.
- **`FlareChart.YAxisMinorTicks` and `ShowVerticalGrid`** - lighter divisions between two major lines, and
  a grid line down the plot at each labelled category. The vertical lines share the X projection and the
  label budget of the axis labels, so they stand under their own label and track a zoom.
- **`--flare-chart-grid-minor-color` and `--flare-chart-grid-minor-width`** - the minor grid line's own
  colour and width, so a theme can push it as far back as it wants or hide it outright. Both themes ship
  it as the major line at 45% alpha.
- **`FlareScrollTop.ThrottleMs`** - how often the button re-checks the threshold. Default 100.

### Fixed

- **A chart Y axis over data in the thousands printed the same unreadable label on every line.** The
  default format was `G3`, which turns 1002 into `1E+03`; the labels now use fixed point at the precision
  the axis actually carries, falling back to the compact form only when a value would overflow the left
  padding. `YAxisFormat` is unchanged.
- **A horizontal bar chart ignored the tick count** and drew five lines regardless, because its value axis
  runs along the width and was written separately. Its line count is now budgeted against the width.
- **The body scroll lock could be released twice for one open.** `FlareDialog` and `FlareLayoutDrawer`
  unlocked on close and again on dispose; the token returned by `LockAsync` makes the second release a
  no-op. The lock now also compensates for the scrollbar's width, so fixed chrome no longer jumps sideways
  when a dialog opens.

### Changed

- **Grid lines and their labels now come off one resolved axis.** Bounds, rounding and line count are
  interdependent - the nice step depends on how many lines were asked for, and the count finally drawn
  depends on where the rounding landed - so computing them apart let a label name a value its line was not
  drawn at. Line, bar, stacked bar, scatter and combo all resolve through the same path.

## [0.20.0] - 2026-08-28

### Breaking

- **`GridColumn<TItem>` is now `DataGridColumn<TItem>`.** The type is what the new context hands out, so it
  takes the name every other public type in the family already uses (`DataGridState`, `DataGridSort`,
  `DataGridFilter`). Rename the usages; nothing else about the type changed.
- **`FlareDataGrid.ToggleSelection`, `SelectAll` and `DeselectAll` are gone.** They mutated the selection
  without raising `SelectedItemsChanged` or re-rendering, so calling them left the checkboxes showing the
  old selection. Use `SetRowSelectedAsync`, `SelectAllAsync` and `SetSelectionAsync([])`, or the same
  commands on `DataGridContext<TItem>`.
- **An unmatched attribute on a field now lands on the field's root, everywhere.** It used to depend on
  which field you wrote it on: seven put it on the root, four (`FlareField`, `FlareTextArea`,
  `FlareDatePicker`, `FlareTimePicker`) put it on the inner control, and `FlareMaskedField` put it on
  both - so the same `data-testid` appeared on a wrapper, on an input, or twice. The rule is now the one
  every other Flare component follows, and the new `InputAttributes` puts attributes on the control
  deliberately. If you wrote `data-testid` on one of those four and select it in a test, move it to
  `InputAttributes`.

### Added

- **`DataGridContext<TItem>` - the DataGrid is now drivable from outside.** Declare a context, pass it as
  `Context` to the grid, and any component on the page can read the grid's state (columns, sorts, filters,
  page, selection, group keys), change it (sort, filter, page, show/hide and reorder columns, select,
  reset, refresh) and be told when it changed. Nothing has to be nested inside the grid, and adding a new
  control does not touch `FlareDataGrid`. `Snapshot()` and `ToRequest()` project the state for persistence
  or for an external query editor.
- **`FlareDataGridControl<TItem>` - a base class for those controls.** It resolves which grid it belongs to
  (explicit `Context`, explicit `Grid`, or the cascade), subscribes, re-renders on the changes it names in
  `Observes`, and unsubscribes on dispose. The five built-in satellites - pager, column picker, quick
  filter, export, filter presets and filter builder - are now written against it, so a third-party control
  and a Flare one are the same kind of thing.
- **`DataGridChange`** - the bit mask a change notification carries. A control names the kinds it cares
  about and is not woken for the rest: the export buttons ignore every change, the pager ignores selection,
  the column picker ignores filtering.
- **`FlareDataGrid.ColumnDefinitions`** - columns as data. Hand the grid a list of `DataGridColumn<TItem>`
  instead of (or alongside) `<FlareColumn>` markup to generate columns from metadata, keep them in a field,
  share them between grids or reorder them in C#. Markup columns come first and win a key collision.
- **`InputAttributes` on the whole field family.** A dictionary splatted onto the field's inner control -
  the `<input>`, `<textarea>` or combobox element - so `data-testid`, `name`, `form`, `tabindex` and extra
  `aria-*` land where they belong instead of on the wrapper. Supported by every field except
  `FlareOtpField`, which is several equal inputs and has no single control.
- New public grid commands used by the context and available directly: `SetSortsAsync`,
  `SetTypedFilterAsync`, `SetColumnVisibleAsync`, `SetColumnOrderAsync`, `MoveColumnAsync`,
  `SetRowSelectedAsync`, `SetSelectionAsync`, `SelectAllAsync`, `ResetQueryAsync`, `RefreshAsync`.

### Fixed

- **The quick filter did nothing on a server-side grid.** `DataGridRequest.QuickFilter` was documented as
  carrying the search text to the provider and was never populated, so typing in `FlareDataGridQuickFilter`
  filtered a client-side grid and silently filtered nothing at all on a provider or `Queryable` one. All
  three request paths now carry it.
- **The quick-filter box did not empty when the filter was cleared elsewhere.** It showed what had been
  typed into it rather than the grid's actual filter, so a "Clear filters" command from another control
  left stale text in the box. It now follows the grid, except while a keystroke is still debouncing.
- **The select and multi-select dropdown arrows are out of the accessibility tree.** They were named
  buttons (`aria-label`, `aria-expanded`) nested inside a `role="combobox"` element - allowed by ARIA 1.2
  but announced differently by every screen reader, and they only duplicate the combobox's own
  activation. They are `aria-hidden` now; they were already `tabindex="-1"`, so nothing is stranded.
- **`FlareToggleButton` mirrored its parameter only inside two branches** of `OnParametersSet`, so a
  grouped toggle whose `Toggled` also changed could adopt a stale value once it left the group. The mirror
  is now assigned unconditionally, which is what the two-way contract says.

### Changed

- The grid no longer builds the `OnStateChanged` / `OnSortChanged` / `OnFilterChanged` payloads when
  nothing is subscribed. The state payload alone copies seven collections, and it was being built on every
  keystroke of a filter box whether or not anyone had set the callback.
- Visible columns are computed once per column rebuild instead of on every read; external controls read
  them on every render.

## [0.19.1] - 2026-08-28

### Fixed
- **A bar chart's top value label disappeared.** 0.19.0 wrapped every cartesian renderer's data marks in
  a clip path so a zoomed window could not paint over the axes - but it applied the clip to every chart,
  zoomed or not, and clipped it to the plot rectangle on all four sides. A bar that reaches the top of the
  plot draws its `ShowValues` label three units ABOVE the plot, so the label of the tallest bar was cut
  away; a marker circle or a bubble centred on the plot edge lost its outer half the same way. The clip
  now applies only while a zoom window is actually in force, and only horizontally - zoom moves the X axis
  and nothing else, so the vertical edges never needed cutting. An unzoomed chart is not clipped at all,
  which is what it was before 0.19.0.
- **Wide charts showed fewer x-axis labels than narrow ones used to.** The tick step was a fixed fraction
  of the visible category count, which made sense while every chart was 400 units wide and stopped making
  sense the moment `Fluid` let one be 1200. It is now a budget of one label per 56 units of plot width, so
  a wide chart labels every category and a narrow one thins them out instead of overlapping.

## [0.19.0] - 2026-08-28

### Breaking

Read this before upgrading: three of these change how EXISTING markup renders, without a compiler error
to point at them.

- **Every chart changes shape.** `FlareChart.Fluid` defaults to `true`, so a chart now fills its container
  at exactly `Height` px tall instead of scaling a 400 x `Height` drawing into the available width. That is
  the point of the change, but it means every chart in an existing app renders at a different size after
  the upgrade. `Fluid="false"` restores the old behaviour exactly (with `Width="400"`, the old default).
  A fluid chart also measures itself through JS interop, which a chart never did before; it degrades to the
  authored aspect ratio when JS is unavailable.
- **Every page gets a CSS reset.** `reset.css` ships inside `flare-components.css` and zeroes the body
  margin, sets `box-sizing: border-box` globally, paints the body from the theme's background/on-background
  roles, and makes `img`/`video`/`canvas`/`iframe` block-level. An app that was compensating for the
  browser's 8px body gutter will now have a doubled correction. Every rule is `:where()`-wrapped at zero
  specificity, so anything the app declares still wins.
- **`FlareCardActions` wraps by default.** A row that used to overflow its card now reflows onto a second
  line. `Wrap="false"` restores the single line.
- **`ChartAnnotation` no longer has a positional constructor.** Build annotations through the factories -
  `ChartAnnotation.Threshold(y, label)`, `.Band(from, to)`, `.Marker(x)`, `.Arrow(...)`, `.At(...)` - which
  name the coordinates each kind reads. `Value`/`Value2` are now `X`/`Y`/`X2`/`Y2`.
- **`ChartSeries.Color` and `ChartAnnotation.Color` are `FlareColor`, not `string?`.** Passing a CSS string
  still compiles (implicit conversion); READING the property returns a `FlareColor`, and a `?? fallback`
  over it no longer compiles.
- **`ResizableEdge` is a top-level enum.** `FlareResizable.ResizableEdge.Right` becomes `ResizableEdge.Right`.
- **`CardActionsAlign` gained `Center` and `Stretch` in reading order**, which shifts the numeric values of
  `End` and `Between`. Only matters if the enum was persisted as an integer.

### Added
- **`FlareChart` fills its container instead of scaling into it.** The chart drew into a fixed
  `viewBox="0 0 400 {Height}"` with `height: auto`, which pinned its ASPECT RATIO: in a 1200px column a
  220-tall chart rendered 1200x660, and no parameter changed it - only sparkline mode escaped, which is
  why a sparkline could be made narrow and a normal chart could not. Two parameters now: `Width` (viewBox
  units) authors the aspect ratio for `Fluid="false"`, and `Fluid` (default true) measures the plot
  through the existing `IBrowserViewportService` port and sets the viewBox width to match, so one viewBox
  unit is one CSS pixel. The chart is then exactly `Height` px tall at any width, nothing is stretched -
  text, markers and stroke widths included - and dragging a splitter reflows it. Before the first
  measurement (prerender, static SSR, no JS) it falls back to the authored ratio and renders exactly as
  `Fluid="false"` would, so there is no letterbox and no blank frame.
- **Line options moved from the chart to the series.** `Smooth`, `Area`, `ShowMarkers` and the new
  `LineStyle` are nullable on `ChartSeries` and fall back to the chart-level parameter, so one chart can
  mix a smoothed filled actual, a dashed plan and a dotted last-year line. `ChartLineStyle` is
  `Solid | Dashed | Dotted | DashDot`, and the dash arrays behind them are theme tokens
  (`--flare-chart-line-dash-*`) rather than literals.
- **Charts zoom and pan.** `Zoomable` turns on drag-across-the-plot to zoom into a range, `Ctrl`+wheel to
  zoom around the pointer, drag to pan once zoomed, double-click to reset, and a three-button toolbar;
  `Zoom` / `ZoomChanged` make the window bindable. It is domain windowing, not a CSS transform: the chart
  re-projects and redraws at full quality, data marks are clipped to the plot rectangle, and the axis
  re-derives its ticks from the VISIBLE window - so zooming in reveals more labels rather than stretching
  the same six. Works on line, area, bar, stacked bar, combo, scatter and bubble.
- **Directional and positional annotations.** `ChartAnnotationKind` gains `Segment`, `Arrow`, `Point` and
  `VerticalBand` alongside the three axis-parallel kinds, so a trend, a leader line or a callout can be
  drawn at all. `ChartAnnotation` now carries named data coordinates (`X`, `Y`, `X2`, `Y2`) and is built
  through factories - `Threshold`, `Marker`, `Band`, `VerticalBand`, `Segment`, `Arrow`, `At` - each of
  which names the coordinates its kind reads. Annotations project through the same X mapping as the data,
  so they track a zoom.
- **`FlareCardActions` is a layout, not just an alignment.** It was a flex row with three alignments and
  nothing else, so long buttons ran past the card edge on a phone and the only way out was to rebuild the
  row from `FlareContainer` + `FlareStack` and lose the card's own action padding and spacing. It now
  wraps by DEFAULT (`Wrap="false"` for the deliberate single line) and gains `Vertical`, `FullWidth`,
  `Reverse`, `Gap`, and `Align` values for `Center` and `Stretch`. `StackBelow` stacks the actions and
  makes them fill the width once the CARD is narrower than a given tier - a container query, not a
  viewport one, so a card in a narrow column stacks on a wide screen too, which is the case a media query
  gets wrong.
- **`FlareBottomNav` has a fixed mode.** `Position` (`Static` / `Sticky` / `Fixed`) pins the bar with its
  safe-area inset intact at a themed z-index, and `ReserveSpace` (default true) keeps a same-height
  spacer in the flow so the last row of content is never hidden behind it. That is the app-shell CSS
  every PWA was writing by hand - and getting the safe area wrong in. The Gallery gains a phone-sized
  shell demo showing it.
- **`FlareSelect<T>` can express "no value".** `NullOption` prepends a selectable row - "All ingredients",
  "Any" - that sets `Value` to null and shows its own text in the closed field instead of leaving it
  blank. Without it a filter select had two bad options: put a fake item of type `T` in `Items` and filter
  it out everywhere, or let `null` be selectable and render a blank row with no label. The row is
  *pinned*: it stays at the top and survives typing, because a row meaning "no filter" that disappears
  when you search is useless. `NullOptionTemplate` is the rich form, `Clearable` composes with it, and it
  participates in keyboard navigation like any other row. Setting it on a non-nullable value type throws
  with the reason, since `default(int)` is a real value and cannot mean "none".
  Pinning is a policy on the shared combobox engine (`ComboboxPolicy.Pinned`), so any list built on it can
  hold a command row.
- **`FlareColor` on chart series and annotations.** `ChartSeries.Color` and `ChartAnnotation.Color` were
  `string?`, which is the one type that cannot express a semantic role: a threshold could not say "error"
  and a revenue series could not say "success" without freezing a literal the theme has no say in. Both
  are `FlareColor` now, so a role resolves through the theme and a raw CSS string still works through the
  implicit conversion. `FlareColor` gains `CssValue` for the SVG case, where a class cannot be applied and
  a color expression is what is needed.
- **Flare now normalizes the document, not just the components.** A new `reset.css` ships in the global
  bundle: `box-sizing: border-box`, the body margin zeroed, and the body background, text color and
  type scale taken from `--flare-color-background` / `--flare-color-on-background` / the body typescale
  tokens. Every rule is wrapped in `:where()`, so its specificity is zero and any application rule wins
  without `!important`; nothing in it carries a value that is not a token. A library that ships a theme
  engine and paints surfaces from tokens has to own the page those surfaces sit in - until now every app
  inherited the browser's `body { margin: 8px }` gutter and was left to find and delete it.
- **The Gallery answers "several columns under one heading" directly.** The DataGrid page opens its
  feature section with a `FlareColumnBand` demo that does exactly that and nothing else. The two band
  demos that existed - a nested multi-level header and a banded virtual grid - both look like a
  different, larger feature, so the simple case was effectively undocumented. The chart page gains four
  sections for the work above: sizing, per-series line styles, zoom, and annotations.

### Changed
- **`ResizableEdge` is a top-level enum.** It was nested inside `FlareResizable`'s `@code` block, so
  every call site had to write `FlareResizable.ResizableEdge.Right` while every other Flare enum is
  reachable by its own name.

### Fixed
- **DataGrid icons rendered as the words `check_box`, `edit` and `arrow_upward`.** Three call sites
  survived the move to SVG icon descriptors and still emitted a Material Symbols *ligature span* - a
  `<span class="material-symbols-rounded">` whose text content the web font is supposed to substitute
  with a glyph: the read-only boolean cell, the row edit/save/cancel buttons, and the sort arrow inside
  a composite sub-header. In an app that does not load that font they were words, in the same grid whose
  other sort arrow was a glyph. `FlareCarousel` (2 spans) and `FlareRichTextEditor` (7) had the same
  leftover. All of them now render `FlareIconView`, `BuildIconButton` takes a `FlareIcon` instead of an
  icon name, so a call site cannot pass a ligature again. Nine icons were added to
  `FlareIcons` for it; `FlareIcons.Colorize` was also registered under the id `content_copy`, so it
  overwrote the copy icon in the by-id lookup.
- **`FlareCollapse` closed itself whenever anything else on the page re-rendered.** `Toggle()` wrote the
  parameter mirror with the *local* value, so after the user opened an unbound collapse the mirror said
  `true` while `Expanded` still said `false` - and the next `OnParametersSet`, which fires on any parent
  re-render for any reason, read that disagreement as an external change and shut the region. The mirror
  now only ever tracks the parameter, and the component tells controlled from uncontrolled: a parent
  that listens to `ExpandedChanged` and declines to move `Expanded` keeps the region shut, which is what
  a controlled component has to do and what the previous code could not express. `FlareToggleButton`'s
  imperative `SetToggledAsync` and `FlareColorPicker` had the same defect. The contract is written down
  in `docs/ru/component-conventions.md`.
- **`AddFlare()` did not register `TimeProvider`, so `FlareCalendar` and the three date pickers threw on
  first render** in any app that had not registered one itself. It is now registered with `TryAddSingleton`,
  so an application's own clock (or a test fake) still wins. The rule behind it: `AddFlare()` must be
  sufficient on its own, and no component may depend on a registration the application is expected to
  guess.
- **A stale cached script could take the whole render down.** 29 best-effort JS calls caught
  `InvalidOperationException` (prerender) and `JSDisconnectedException` (circuit gone) but not
  `JSException` - which is exactly what a component gets when the browser is running an older
  `_content/…/*.js` than the assembly, the ordinary PWA/service-worker skew, since those asset URLs are
  not fingerprinted. A frozen DataGrid column, a splitter, a tooltip or the theme injector would then
  throw into the renderer over an enhancement the page could simply have gone without. All of them now catch it.
- **Card action stacking is scoped to the cards that ask for it.** `container-type: inline-size`, which the
  `StackBelow` container query needs, also applies inline-size containment - it makes a box's width
  independent of its contents, which is harmless for a card the layout sizes and wrong for one that
  shrink-wraps. It now applies only to a card that actually contains a stacking action row.
- **Icon size was ignored where the host set `font-size` directly.** `.flare-datagrid__sort-icon`,
  `.flare-datagrid__bool` and the rich-text toolbar sized their icons with `font-size`, which `.flare-icon`
  overrides with its own declaration, so those icons drew at the fallback size. They now pass the size
  through `--_flare-icon-size`, the property the icon actually reads.

## [0.18.1] - 2026-08-23

### Fixed
- **136 components in the API reference described themselves as "Base class for all Flare components".**
  `FlareButton`'s page said it, and so did 135 others. A component written as a `.razor` file has no
  type-level XML doc unless someone writes a code-behind partial to carry one - 8 of 183 did - and the
  doc reader, finding nothing, walked up the inheritance chain and used `FlareComponentBase`'s summary.
  Inheriting a doc is right for a MEMBER, where the base's text describes the very thing being shown;
  a type is not its base class, and the result was a reference that introduced almost every page with a
  sentence about something else. Type docs no longer fall back to a base unless an explicit
  `<inheritdoc/>` asks for it, so a component with nothing of its own now shows nothing - honest, and
  the only signal that it still owes a summary. Twenty components got theirs written in this release;
  the rest are tracked.
- **Twenty public components were missing from the API reference.** `Flare.ApiDocGen` decided what to
  document by walking for `FlareComponentBase` in the inheritance chain, so every component that sits
  directly on `ComponentBase` - because it needs none of the theme cascade - was invisible to it. That
  was not a short list of oddities: `FlareRadio`, `FlareColumn` and its band/row siblings, `FlareStep`,
  `FlareZone`, `FlareMeterSegment`, `FlareMonthGrid`, `FlareShortcuts`, the three DataGrid parts, and
  every provider and root component - `FlareThemeProvider`, `FlareThemeScope`,
  `FlareMessageBoxProvider`, `FlareConfirmDialogProvider` - including ones the setup guide tells people
  to place by hand. Discovery now follows the library's own naming convention instead: a public
  `ComponentBase` subclass whose name is `Flare`-prefixed, which keeps the internal composition helpers
  next to them (`DataGridExport`, `QueryConditionEditor`) out on the same rule that keeps them out of
  user code. The reference goes from 161 to 181 components, and `FlareThemeProvider.IconMorph` - the
  switch that turns 0.18.0's icon transitions on library-wide - is documented where a reader looks for
  it.

### Toolchain
- **The API reference is regenerated by the release path, not by every build.** `pages.yml` now re-runs
  `Flare.ApiDocGen` before publishing the gallery, so the deployed reference is built from the sources
  being deployed rather than from whatever was last committed; `release.yml` re-runs it on a tag and
  refuses the release if the committed file disagrees with its own sources, which is the failure this
  release was itself an example of. It stays out of the ordinary build on purpose: the generator
  reflects over the built assemblies, so wiring it in would put an inner build on every Debug F5 to keep
  pages current that only the deployed site shows. Locally it is still one flag:
  `dotnet build samples/Flare.Gallery/Flare.Gallery.csproj -p:RunApiDocGen=true`.
- **`llms.txt` described the API reference as a docfx site.** docfx was replaced by the gallery two
  releases ago; the URL survived deliberately, the description did not.
- **The Docker images had silently stopped building.** Pinning the SDK floor to 10.0.400 in 0.18.0 gave
  the `mcr.microsoft.com/dotnet/sdk:10.0` base image nothing to satisfy it with - that floating tag
  currently carries 10.0.301 - so `dotnet restore` exited 155 before reading a project. Compose keeps the
  previous container when a build fails, so both demo sites went on serving a week-old image with nothing
  visibly wrong. Both Dockerfiles now pin the SDK tag to the version `global.json` floors, which is the
  only setting that can stay true: the floor exists because the Gallery's source generator references a
  Roslyn newer than 10.0.301's compiler, so on that image the generator would be dropped with a warning
  and the publish would fail far away on the types it stopped generating.

## [0.18.0] - 2026-08-22

### Added
- **Icons can transition when they change.** `FlareIconView` gains `Morph`
  (`Fade`/`Scale`/`Rotate`): the outgoing and incoming glyphs share one grid cell and trade places
  instead of the glyph being repainted on a single frame. It works for any pair of icons from any
  provider, and it is pure CSS - a keyed slot per glyph is what makes the browser INSERT the incoming
  node rather than patch the path data into the existing one, and an animation fires on insertion
  without anything imperative. There is no teardown step at all: `animation-fill-mode: both` parks the
  outgoing glyph at zero opacity and the next swap recycles it, so the component holds no timer, no
  animation-end callback and no JS, and the slot count is bounded at two. Off unless asked for - with
  no mode in effect the view renders exactly what it always did, with no wrapper and no change
  tracking.
- **One switch turns icon transitions on library-wide.** `FlareThemeProvider.IconMorph` (or a plain
  `CascadingValue<FlareIconMorph?>` for one region) sets the default for every `FlareIconView` beneath
  it that has no `Morph` of its own - Flare's own chrome included, from an expander's chevron to a
  select's caret, since all 95 icon call sites in the library already route through the view. An
  explicit `Morph` still wins, `None` included, so a single icon can opt out of a scope that is on.
  This is deliberately an app decision rather than a theme one: the theme owns how a swap MOVES,
  while whether icons transition at all is a statement about the app's character.
- **`FlareMorphIcon`: the outline itself interpolates.** A second, narrower kind of morph - one
  `<path>` element stays in the document while its geometry flows, which is the effect people usually
  picture. It uses the CSS `d` property, so it costs no JavaScript, and the geometry is emitted as the
  `d` attribute as well, so a browser without that property still draws the icon and simply lands the
  change in one frame. It only works between outlines drawn against each other - path interpolation
  requires the same command list on both sides - so `FlareMorphIcons` ships pairs authored that way
  (`Plus`/`Minus`, `ChevronDown`/`ChevronUp`) and padded with degenerate segments, because a mismatched pair does not fail loudly, it stutters.
  `FlareIconView` recognises the type and stands its cross-fade down even when a mode is on:
  cross-fading would replace the very element whose geometry is being interpolated.
- **Four theme tokens for the motion.** `IconTokens` adds `--flare-icon-morph-duration`,
  `--flare-icon-morph-easing`, `--flare-icon-morph-scale` and `--flare-icon-morph-rotate`. The
  easing times the MOVEMENT only - the cross-fade underneath rides the theme's standard easing,
  because a spring overshoots and an opacity driven past its endpoint finishes about a third of the
  way in, which turns the hand-off between two glyphs into a pop. A theme parks the duration to keep
  icon swaps instant everywhere, or parks the two geometry tokens to make `Scale` and `Rotate` plain
  cross-fades.

### Changed
- **BREAKING for custom themes: `DesignTokens` gains `Icon`.** `IconTokens` is `required` like every
  other component record, so a custom theme will not compile until it answers the four tokens above.
  Material Design 3 rides its fast spring; Fluent UI 2 takes a short decelerated fade with both
  geometry axes parked, because that language has no icon overshoot in it. The themes derived from
  Material inherit its values, and because those values reference the motion scale rather than
  literals, each one resolves through its own springs.
- **`FlareIconView.Morph` is `FlareIconMorph?`, not `FlareIconMorph`.** Unset now means "inherit the
  scope" rather than "none". Call sites that pass a value are unaffected.

### Fixed
- **Three chips in the Gallery rendered with no icon at all.** `ChipGroupIconDemo` still used the
  pre-migration idiom `<FlareIconView>check_circle</FlareIconView>`. `FlareIconView` takes a typed
  `FlareIcon` and has no `ChildContent`, and the Razor compiler drops content passed to a component
  that cannot accept it **without a diagnostic** - so the build stayed green while the icons silently
  did not exist. Swept the rest of the Gallery for the same shape; this was the only one.
- **The API reference had been missing `FlareQueryBuilder` and `FlareQueryEditor`.** `Flare.ApiDocGen`
  probes its own output directory, and its project did not reference `Flare.Components.Query` - the
  exact failure the comment above that reference list warns about. The two components are documented
  again, along with two `FlareTagField` parameters whose docs had drifted.

### Toolchain
- **The SDK floor is pinned at 10.0.400** (`global.json`, `rollForward: latestFeature`). The Gallery's
  source generator references `Microsoft.CodeAnalysis.CSharp`, and a generator may not reference a
  Roslyn newer than the compiler loading it: the SDK drops the analyzer with CS9057 - a warning - and
  the build then fails far away with CS0103 on the types that quietly stopped being generated. CI
  floats to the newest SDK and so could never reproduce it.
- Every build warning is cleared, and the build is warning-free across all target frameworks.

## [0.17.0] - 2026-08-16

### Changed
- **BREAKING for custom themes: the selected state is a layer, like every other state.** `StateTokens`
  gains `SelectedLayer` and `SelectedHoverLayer`, `DesignTokens` gains `Touch`, and
  `DataGridTokens.RowSelectedHoverPct` is replaced by `RangeLayer` - all `required`, so a custom theme
  will not compile until it answers them. Selection was the last interaction state the core still
  computed on every theme's behalf, mixing the primary colour at the selected opacity in four
  stylesheets. Now the core says where the paint goes and the theme says what it is, and the pairing a
  selected row makes with hover gets its own token for the same reason focus-while-hovered did: two
  translucent washes stacked is not what either language means by "the selected row you are pointing
  at". Under the in-box themes nothing moves - the DataGrid's selected row was measured before and
  after and composites to the same colour, because mixing into `transparent` over a surface backdrop
  and mixing into `surface` are the same arithmetic. It now also paints correctly over a stripe or a
  group tint, which the old "mix into surface" could only guess at.
- **Three states that were reading the wrong axis.** The tab's close button and the breadcrumb's
  expander painted their HOVER from the selected opacity - darkening by the amount the design language
  reserves for "chosen" - and the listbox's keyboard-highlighted option painted an accent wash from it,
  above the layer rather than through it. They read the hover and focus layers now. Under MD3 the
  close button and expander lighten from 12% to 8%, and the highlighted option changes from primary at
  12% to the content colour at 10%: the highlight is roving focus, which is neither an accent nor a
  selection.
- **The vertical tab's active wash is the theme's, not the core's.** It was a literal 8% of primary; it
  is the selected layer now, which under MD3 reads 12%. A theme could not previously retune it at all.
- **Aero and Liquid Glass stopped switching the core's state layer off.** Both suppressed it with
  `opacity: 0 !important` on the button's `::before` - the theme fighting the core - where the honest
  form is to name the paint: the layer tokens are `transparent` there now. The old declaration also
  outranked the DISABLED layer, so it had been deciding that too; both themes park `DisabledLayer` at
  `transparent`, so nothing moves on screen.

### Added
- **`TouchTokens.TargetMin` - the minimum a control presents to a finger.** Read only inside the core's
  `@media (pointer: coarse)` rules, where the square icon-sized controls take it as a minimum size.
  Measured at 375px beforehand: 36 of 36 interactive controls on the DataGrid page were shorter than
  44px. The CONTROL grows rather than a transparent hit area drawn over it - the usual advice, and
  wrong here, because each of these sits in a row of its own kind and an expanded target overlaps its
  neighbours, with the later sibling silently winning the tap. The reflow is confined to devices whose
  primary pointer is coarse; a laptop with a touchscreen reports `fine`.
- **Every theme package documents its design system's component mapping.** Each
  `Flare.Theme.*/README.md` now carries a table taking that design system's own vocabulary to the Flare
  component and the parameter that selects it - Material's "common buttons" to
  `FlareButton Variant=...`, Fluent's Dropdown-vs-Combobox split to `FlareSelect` and `FlareCombobox`,
  Aero's Win32 common controls, Visual Studio's shell parts to the IDE family. `Flare.Theme.MaterialDesign3`
  and `Flare.Theme.MaterialDesign2` had no README at all and now have one, so every theme package
  arrives on nuget.org describing itself. Each also states what the theme changes beyond colour, which
  is the part a token list cannot show.
- **The gallery serves those mappings at `/themes/{id}`.** The README file itself is embedded rather
  than copied, so the page and the package description are the same text and cannot drift; the page
  strips the install block, renders the rest with `FlareMarkdown`, and offers to switch to the theme
  you are reading about. The nav lists one entry per registered theme that ships a README, so adding a
  theme package adds its page without editing a list. Each README has a Russian translation beside it
  (`README.ru.md`), served by UI culture with a fall back to English, the same way the changelog works.

### Fixed
- **A tag chip forced white label text.** `FlareTagField` wrote a caller's `ChipColor` straight onto
  `background-color` and pinned the label to `#fff` - the last hardcoded colour in any component's
  markup, and the core deciding a foreground it cannot know is legible: a pale tag rendered white on
  white. The colour now goes through the chip's own custom-colour contract (`--fc-main` fills,
  `--fc-on` labels), so an unset label colour falls back to the theme's on-colour, and the new
  `ChipTextColor` callback lets the caller - the only one who knows what colour it picked - say
  otherwise.
- **The DataGrid clipped its own columns on a phone.** At 375px the grid measured 600px inside a 343px
  container with `overflow-x: visible` all the way up, so the columns past the viewport were not off to
  the side - they were cut off and unreachable by touch. The small-screen rule put its minimum width on
  `.flare-datagrid`, the outer flex column, instead of on the table that scrolls inside
  `.flare-datagrid__wrapper`: the scroller grew with the component and had nothing left to scroll. The
  minimum is `max-content` on the table now, so a narrow grid still fits without a scrollbar and a wide
  one scrolls by exactly what it needs. 293px visible, 394px scrollable.
- **The gallery's section drawer could not be closed on a phone.** Below the Md bound every drawer
  floats over the content, and the section column was given `Open` one-way with no `OpenChanged` - so
  the scrim tap, Escape, and the layout's own "close floating drawers on navigation" were all raised
  into nothing, and the next render put it straight back. It covered a 375px viewport with no way out.

## [0.16.1] - 2026-08-15

### Fixed
- **Every relative link rendered as `about:blank`.** The href guard allow-listed URL *shapes* - a leading
  `/` or `#`, or an `http`/`https`/`mailto`/`tel` scheme - so an internal link written the way the Blazor
  project template writes one (`href="counter"`, `href=""` for home) failed the check and was swapped for
  `about:blank`. It went unnoticed while every link in the gallery began with `/`, and a leading slash is
  exactly what an app cannot use once it is hosted under a sub-path, because it resolves against the
  origin and ignores `<base href>`: serving the gallery from `/Flare/` killed 112 of its 140 links at
  once. The guard now blocks by SCHEME instead of by shape - a relative reference is always safe, an
  absolute URL only when its scheme cannot run script - and it sees through what a shape allow-list
  never had to consider: leading whitespace, `JaVaScRiPt:`, and a tab dropped inside the word
  `javascript`, which a browser strips before it parses the scheme. `FlareMenuItem`,
  `FlareBottomNavItem` and `FlareNavLink` each carried a private copy of the old check; all six
  link-bearing components share `CssValidator` now. `IsImageSrcSafe` gets the same model, still refusing
  `data:` for anything that is not an image.

### Changed
- **GitHub Pages serves the gallery; the docfx site is gone.** docfx turned the XML docs into roughly
  eight thousand HTML pages that nothing in the repo ever linked to, and a component library's site
  should be its components: the gallery renders every one of them live, in every theme, and already
  carries the generated API reference and the changelog. `docs.yml` becomes `pages.yml` and publishes
  the WASM app; `docfx.json`, `filterConfig.yml`, the docfx landing page, its tocs and its template go
  with it. The markdown guides under `docs/` are no longer built into HTML - they stay in the repo,
  which is where the README already pointed at them. Deploys drop from 119 MB to 18 MB.
- **The gallery's own links are base-relative.** A project Pages site is served from `/Flare/`, so the
  navigation, the home page cards, the API links and the search index drop their leading slash and the
  home link becomes `""`. The same build now serves correctly from a site root (the Docker image) and
  from a sub-path.

## [0.16.0] - 2026-08-15

### Changed
- **BREAKING visually under MD3 Expressive: the button size ramp is the spec's.** Heights were
  32/40/48/56/64dp against a spec of 32/40/56/96/136dp, which made large and extra-large near-duplicates
  of medium and quietly threw away the size axis Expressive exists to offer - an extra-large button is a
  display-scale control for one hero action, not a slightly bigger button. Leading and trailing space
  (12/16/24/48/64dp) and the icon-label gap (8/8/8/12/16dp) move with them. The ramp lives on the
  Expressive theme rather than the shared Material bundle, because baseline M3 has exactly one button -
  "small", 40dp - and keeps its own gentler steps.
- **The button no longer reshapes on hover, which is what let the press be seen.** Material's shape-morph
  section has one trigger - "when pressed, buttons can morph to become more square" - and its corner
  table has three rows: round, square, pressed. Flare's Expressive theme also shrank the corners to a
  third of the height on hover, and that did more than add an unspecified state: a medium button
  travelled 24px to 16px on hover and then only 16px to 12px on press, so the one shape change Material
  asks for was reduced to the last quarter of its range and a pointer user never saw the rest. Corners
  now hold their resting shape until the press, and the press runs the full 28px to 12px.
- **BREAKING for custom themes: a toggle button is a button now, and the tokens follow.** `FlareToggleButton`
  renders a `FlareButton` carrying `flare-btn--selected` instead of a control of its own, so it takes the
  button's height, padding, typography, corners, focus ring and every variant - and a toggle dropped into a
  `FlareButtonGroup` is a segment on exactly the terms a plain button is. It gains `Variant`, `Shape`,
  `FullWidth`, `Typo` and `TrailingIcon` for free. `ToggleButtonTokens` drops from thirty members to four,
  losing the twenty-six that
  restated what `ButtonTokens` already said (heights, paddings, gap, rest and selected radii, rest colours,
  disabled opacity) and keeps only what the segmented container adds: its border, its two corner radii and
  its divider. A bespoke theme setting the old members will not compile; the values it wants are the
  button's. The `flare-toggle-btn` class family is gone from the DOM with them.
- **BREAKING for custom themes: thirty-nine new required token members across the button and the group.**
  `ButtonTokens` goes from 39 members to 62 and `ButtonGroupTokens` from 6 to 20.
  `ButtonTokens` gains `SelectedRadiusXs..Xl`, `SelectedRadiusSquare`, `SelectedBg` and `SelectedColor`;
  `ButtonGroupTokens` replaces `StandardGap` with a five-step ramp, `ConnectedInnerRadius` with one, adds
  `ConnectedPressedRadiusXs..Xl` and `ConnectedSelectedRadius`, and keeps `ConnectedGap`,
  `ConnectedOverlap`, `ConnectedOuterRadius` and `ZActive` as single values. Which families ramp is not
  arbitrary: a capsule is half the segment's own height and one token spells it at every size, while
  Material's interior corners and standard gaps are ramps no arithmetic on a height reproduces - and one
  of them tightens as the buttons grow, which no default would have guessed.
- **Selection changes shape, in the direction the shape decides.** Material states it as a swap - a
  selected button goes round to square, or square to round - so `flare-btn--selected` tightens a round
  button to the per-size selected corner and opens an explicitly square one out to whatever the theme
  calls its square-selected radius. Both directions are tokens rather than arithmetic, which is what lets
  Fluent UI 2 and Visual Studio answer selection with a repaint and no movement at all while Material
  Expressive travels the full swap.
- **The Expressive button group carries the spec's per-size numbers.** Standard gaps ramp 18/12/8/8/8dp,
  connected keeps a 2dp seam at every size, interior corners run 8/8/8/16/20dp and tighten to 4/4/4/12/16dp
  under a press. Those pressed corners used to be literals in the theme's stylesheet backed by an
  `!important`; they are tokens the base stylesheet reads now, and dropping the `!important` is what lets a
  pressed or selected segment be seen at all when the pointer is already over it.
- **A collapsed button group folds into a menu.** The segments that no longer fit used to appear in a
  bare popover panel; they now open from `FlareMenu`, which brings the surface, the backdrop that
  closes on an outside click, and the escape and focus handling a dropdown is expected to have. What
  is inside has not changed and is the point of the design: the panel holds the same buttons the bar
  declared, so a folded button keeps its own handlers and state because it *is* the same component.
  The hide rule that decides which of the two places each segment appears in is now scoped to the
  group, so it wins on specificity rather than on which stylesheet the bundle happens to load last.
- **The overflow ellipsis turns with the group.** A row folds into a vertical ellipsis and a column
  into a horizontal one - the dots run across the bar they fold, which is the convention an app bar
  and a navigation rail already follow.

### Added
- **A toggle button's colour now follows its variant, which is what Material's second colour table says
  it should.** "The default and toggle buttons use different colors", and every variant lands somewhere
  its own default never goes when selected: elevated fills with the accent, filled returns to it, tonal
  steps down from the container to the tone itself, and outlined inverts the surface. Ten new required
  `ButtonTokens` members carry it - four selected pairs plus one UNselected pair, because filled is the
  one variant that also differs before anything is chosen: a filled toggle at rest is a neutral
  container, not the primary fill a filled button is, or every option in a row would read as already
  selected. That distinction is keyed off `aria-pressed`, the attribute that already answers "is this a
  toggle?", so a command button cannot match it.
- **A per-size outline width.** `md.comp.button.<size>.outlined.outline.width` ramps 1/1/1/2/3dp - a
  stroke that reads as a hairline beside a small label is a thread beside a 32pt one - and the core had
  it hardcoded at 1px, which was both a spec miss and geometry the core is not entitled to own. Five new
  required `ButtonTokens` members; the width is reserved on every variant, not only the outlined one, so
  switching variant still never shifts layout.
- **`FlareToggleButton.OnLabel`, so the words can change with the state and not just the icon.** A toggle
  whose two states are different verbs - Follow and Following, Mute and Unmute - says what will happen
  and what already has, which one label cannot. Left null the label stays put across both states, which
  is what a toggle that signals itself with colour and shape wants.
- **`FlareMenu.FreeContent`, for a panel that holds content rather than menu items.** A menu panel
  keeps the focus on itself and moves a highlight over its items, which is the only way items that
  cannot take focus can be reached - and exactly wrong for content that is focusable in its own
  right, where swallowing Tab, Enter and Space leaves everything reachable by nothing but Escape.
  Setting `FreeContent` announces the panel as a group instead of a menu and lets those keys through.
  A button group's overflow is the first caller: its folded segments are buttons, not menu items.
  Menus of `FlareMenuItem` are untouched - the roving highlight, the panel role and the keys it
  claims are all as they were.

### Fixed
- **An icon-only toggle button was not square.** `FlareButton` decides "icon-only" by its `ChildContent`
  being null, and the rebuilt toggle handed its label over as markup between the tags - which compiles to
  a fragment that renders nothing but is not null. So a toggle with only an icon kept a full-width
  container, an empty label span and a gap beside its glyph: 78px wide where it should have been a 56px
  square. The label is passed as a parameter now, and a null label is genuinely null.
- **A selected toggle was invisible in four themes at one variant.** Giving every variant the same
  selected paint works only if no variant already rests there - and the tonal button rests on exactly the
  `secondary-container` those themes had chosen for "on", so a selected tonal toggle was pixel-identical
  to an unselected one in Fluent UI 2, Visual Studio, Aero, Liquid Glass and Material 2. Selection in
  those languages is the accent now, whatever the variant, and the filled toggle starts from a neutral
  container rather than from the accent it ends on. All four variants read distinctly in each theme.
- **Pressing the first or last button of a standard group made the group itself wider.** The press trade
  is meant to be a trade: the pressed segment takes space and the segments beside it give exactly that
  much up, so the row's width never changes and nothing around it moves. It only balanced in the middle
  of a row - at either end there is one neighbour rather than two, and the group grew by the step the
  missing neighbour never paid. A medium group measures 304.4px at rest, 310.4px on a first or last
  press. The pressed segment now takes a step from each side that HAS a neighbour to take it from, so an
  end button expands inward and the row measures 304.4px in every position. The same correction applies
  to a vertical group's height, and to a collapsed group, where the last visible segment is followed by
  the overflow control rather than by a segment - a case no first/last-child rule could have described.
- **Pressing a toggle segment grew its neighbours instead of shrinking them.** A standard group trades
  width on a press: the pressed segment takes a step and the segments beside it give one up. The trade is
  written against the button's own padding token, and a toggle button was not a button - it carried a
  padding token of its own - so the rule reached it holding a value from the wrong family and the
  neighbours jumped outward. Pressing a medium segment now takes it from 82.9px to
  94.9px (the spec's 15%), its neighbour gives up 6px, and a segment that is not adjacent does not move.
- **A selected segment of a connected group did not go round.** Material makes it fully round - "selected
  inner corner size 50%" - but no rule said so, and the theme's hover capsule carried an `!important` that
  no non-important rule could have outranked anyway. A selected medium segment now measures 24px on all
  four corners against its own 48px height.
- **A selected item of a segmented `FlareToggleGroup` lost its fill.** The container clears its segments'
  backgrounds so the group reads as one object, and that rule outranks the button's selected paint on both
  specificity and load order; the selected item is repainted at the container's own weight again.

## [0.15.0] - 2026-08-09

### Changed
- **BREAKING for custom themes: five required token members added, one removed, one changed
  meaning.** `SliderTokens.DisabledActiveColor` and `DisabledInactiveColor`,
  `TabsTokens.SecondaryIndicatorThickness` and `SecondaryActiveColor`, and
  `StripeTokens.Background` (a new top-level `DesignTokens.Stripe`) are all new, and a bespoke
  theme - one not deriving from an in-box theme - must set them or it will not compile.
  `TableTokens.StripeOpacity` is gone, replaced by that shared stripe. **`ButtonGroupTokens` renamed
  its four geometry members** to `Connected*` and added `StandardGap`, and the four CSS variables
  moved with them (`--flare-btn-group-gap` is now `--flare-btn-group-connected-gap`, and so on) -
  the old names described one of two models while claiming to describe the component.
  **`TabsVariant` renumbered:**
  `Secondary` was inserted next to `Primary` where it belongs rather than appended, so `Text`,
  `Tonal`, `Filled` and `Outlined` moved from 3-6 to 4-7. Markup naming the members is unaffected;
  anything that persisted the *numeric* value - a stored setting, a query string - reads back one
  variant off. `CardTokens.StateLayer` now
  holds the **whole** hover layer rather than a colour the core mixed at a fixed 8%, so a custom
  theme setting a bare colour there will paint it opaque: point it at `var(--flare-state-hover-layer)`
  for the previous look, or name a translucent value of its own. Anything built with `with` from an
  in-box theme is unaffected.
- **One stripe token instead of three answers.** A striped table, a striped data grid and a striped
  description list all mean the same thing, and painted it three different ways: the table mixed
  `on-surface` at `--flare-table-stripe-opacity`, the description list mixed the same thing with the
  4% hardcoded, and the data grid stepped to `surface-container-low` - a different mechanism
  entirely. Only the table's was themeable at all. All three now read `--flare-stripe-bg`, which
  holds the whole paint rather than an opacity, because the two in-box answers to "what is a stripe"
  differed in more than strength. The table and the description list are pixel-identical; the data
  grid's stripe moves onto the wash, which measures **1 unit per channel in dark and at most 4 in
  light** - the two answers were nearly the same colour by different routes, which is the argument
  for there being one.
- **Seven hovers that invented their own paint now use the theme's.** The calendar's month arrows, a
  chip's close button, a dialog's close button, a chip's remove button in a multi-select or tag
  field, a snackbar's close button, the date picker's month and year buttons, and a picker day each
  mixed their own colour at their own percentage - anywhere from 8% to 15% for what is one concept -
  so hovering two affordances a few pixels apart could read differently, and no theme could change
  any of it. All seven read `--flare-state-hover-layer` now. Two of them, the date picker's
  month/year buttons and the picker day, mixed **primary**: picking a month lit up in the accent
  while the day beside it lit up neutral, an accent hover no spec asks for. They are neutral now,
  like the rest of the library.
- **`CardTokens.StateLayer` holds the layer, not a colour.** Same shape as the seven above, but the
  card had a token already - it just named the colour while the core kept the 8%. Both halves are
  the theme's now, which is what the token was for.
- **The virtualized tree reads the tree's selection tokens.** `TreeTokens.SelectedBg` and
  `SelectedColor` already held `color-mix(primary 16%, transparent)` and `primary` - the exact two
  values the virtual tree had written into its own stylesheet. So restyling a tree restyled one of
  them and not the other, and the two would have drifted the first time a theme touched either. Same
  pixels in every in-box theme; one token now reaches both.

- **Table and DataGrid row hover moved onto the state-layer model.** These were the last two core
  stylesheets computing an interaction state themselves - `color-mix(on-surface x hover-opacity,
  surface)`, i.e. core deciding what hover *means* for every theme - and they had been left behind on
  the strength of an assumption that turned out to be wrong. The assumption was that the paint has to
  stay on the cells, so each cell would need a `::before` layer and therefore a stacking context of
  its own, which would trap any popover opened from inside a cell - including Flare's own inline-edit
  dropdowns. A row needs none of that. It has one background and one `currentColor`, so the paint
  moved up to the `<tr>` and is simply `var(--flare-state-hover-layer)`: no layer, no isolation, and
  one tint per row instead of one per cell, which is what a row whose cells a consumer had coloured
  used to get. The striped rule moved to the row with it, because a cell background is the one thing a
  row-wide paint cannot get above.
- **A frozen DataGrid column highlights in the same colour as the row it belongs to.** It is the one
  cell that cannot take the row's paint - it is sticky, so it needs an opaque background of its own or
  the rows scrolling underneath read through it - and it used to be repainted on hover from `surface`
  while its idle state came from `surface-container`, so the pinned column shifted tone family
  whenever the pointer crossed its row. It now carries the same layer over its own background. This is
  the only cell in either component that takes one, and being sticky it was already a stacking
  context, so nothing new is isolated.

### Added
- **`FlareButtonGroup.Collapsible` - the segments that no longer fit fold into a "..." at the trailing
  end, and unfold when the room comes back.** Whether something fits is a question only the browser
  can answer, so this is the one part of the group measured in script rather than decided in CSS; a
  `ResizeObserver` reports it and the component is told how many folded. The fold is written as a
  `data-` attribute rather than a class or an inline style, because those two are Blazor's to rewrite
  and a decision written into either would be silently undone on the next render - and it is
  re-applied after every render anyway, which covers a segment being replaced outright.
  The overflow panel holds a second copy of the same content: with `ChildContent` an opaque fragment
  the group cannot relocate a button it never enumerated, but it can render the fragment twice and let
  the measurement show each item in exactly one of the two places. Nothing is on screen twice, and a
  folded button keeps its own handlers and state because it *is* the same component, declared once.
  Suits the standard model, which hugs its buttons and so can run out of room.
- **A button group's segments can be toggle buttons.** `FlareToggleButton` inside a `FlareButtonGroup`
  now gets the group's geometry - the seam, the shared corners, the raised z-index under the pointer -
  where before it was invisible to every one of those rules and rendered as a loose button in a row.
  A connected group of toggles is what Material means by a group that "helps people select options,
  switch views, or sort elements". The group's selectors say `:is(.flare-btn, .flare-toggle-btn)`,
  which costs the same specificity they already had, and they became CHILD selectors in the process,
  so the overflow panel's own buttons are not mistaken for segments.
- **`FlareButtonGroup.Connected` - the second of Material's two group models, and a theme now dresses
  both.** Until now Flare had one button group that behaved like both at once, and `ButtonGroupTokens`
  described one geometry, so whichever look a theme chose, the other model wore it. Fluent UI 2's
  bundle is written as the segmented control, so a *standard* Fluent group rendered joined - which is
  the opposite of what standard means.

  The models differ in what a press does: a standard group's segments respond to each other, so
  pressing one changes its width and its neighbours give up the space; a **connected** group's
  segments are independent, and pressing one changes only its shape. Flare applied the width trade to
  every group, which is wrong for half of them.

  `ButtonGroupTokens` now describes both - **unevenly, on purpose**. Connected keeps the whole seam
  vocabulary (`ConnectedGap`, `ConnectedOverlap`, `ConnectedOuterRadius`, `ConnectedInnerRadius`),
  because it is one control whose shape the group owns. Standard gets `StandardGap` and nothing else,
  because it is separate buttons standing together: every corner is the button's own, which is also
  what lets a standard group's buttons keep their own shape and their own hover and press morphs.
  Corner tokens for standard would describe a shape the model does not have. Measured: an Expressive
  standard group is three 24px pills 8px apart, its connected group a 2dp-seamed bar with capsule ends
  and 8dp interior corners; a Fluent standard group is three 4px buttons 8px apart, its connected group
  the joined control with a -1px seam.

  Standard stays the default, so existing markup is unchanged, and the rendered group names its model
  (`flare-btn-group--standard` / `--connected`) rather than one being the absence of the other.
- **`TabsVariant.Secondary` - the tab level below `Primary`.** A full-width indicator instead of one
  that hugs the label, thinner, and an active label in the content colour rather than the accent, so
  a secondary strip nested under a primary one reads as subordinate instead of competing with it.
  Both differences are tokens - `TabsTokens.SecondaryIndicatorThickness` and `SecondaryActiveColor` -
  because how far apart a design language sets its two tab levels is its answer, not the core's.
  Against the MD3 spec: primary active `#6750A4` at 3dp, secondary active `#1D1B20` with a
  2dp `#6750A4` indicator, all matching.
- **A theme states how a disabled slider looks.** `SliderTokens.DisabledActiveColor` and
  `DisabledInactiveColor`. The filled track, the thumb and the rail were three fixed fades of
  `on-surface` written into the core - one design language's disabled recipe - which is why Fluent
  UI 2 shipped a whole `slider.css` doing nothing but forcing its flat greys back over them with
  `!important`. That file is now four lines: three of its five rules became token assignments and
  every `!important` in it is gone. What stays is the disabled label colour, for one reason:
  no CSS value means "leave this as painted", so a token for it would have to name a
  colour, which is the theme's decision to make.

### Fixed
- **A pressed button group's neighbours give up the space the pressed segment takes.** The Material
  Expressive press grew the pressed segment and left the rest alone, so the group got wider on every
  press and the neighbours were displaced rather than compressed. The token table has one row for
  this - `pressed width multiplier` 15% - and on its own it is not a complete description: a standard
  group hugs the buttons inside it and is meant to animate without disturbing the layout around it,
  so the 15% has to come from the segments on either side. Each neighbour now gives up half a step
  per side, which is exactly what the pressed one gains, so a group with a neighbour on both sides
  holds its size to the pixel. At the ends only one neighbour can pay and the group gives a little,
  which is how an elastic row behaves anyway.
- **The pressed corner is the group's own, not the lone button's.** A grouped segment tightens to
  `md.comp.button-group.connected.<size>.pressed.inner-corner-size` - 4/4/4/12/16dp - where this had
  been borrowing the button family's pressed corner (8/8/12/16/16dp), so every size below large
  under-tightened.
- **A vertical button group presses along its own axis.** The grow was side padding regardless of
  direction. In a column the cross axis is horizontal and its items stretch to the widest, so
  pressing any segment widened the entire stack instead of lengthening the one pressed. The spec's
  "width multiplier" is a main-axis measurement, and in a column that is the height; a vertical group
  now trades height, and its width no longer moves. Measured: pressing the middle segment of a
  three-button column takes it from 48px to 60px while its neighbours go to 42px and the column's
  height and width both stay put.
- **An inactive tab is no longer as dark as the active one under Material.** The theme set the
  inactive label to `on-surface`, where MD3 specifies `on-surface-variant` at rest for both tab
  levels and `on-surface` only under hover or focus. On a primary strip the accent hid it; on the new
  secondary strip, where the label colour is nearly the whole distinction, it would have been
  obvious. The audit had marked the primary tab faithful, which it was on every axis but this one.
- **A grouped table's group header hovers in its own colour again.** `.flare-table--hover tbody
  tr:hover td` reaches three elements deep and outranked `.flare-table__group-row:hover td`, so in a
  hoverable table - the default - a group header showed the ordinary row wash instead of the
  `surface-container-high` step written for it. The rule was never wrong; it just never won. With the
  row wash on the row, the group's own opaque cell sits above it and the rule applies.
- **A group header in a striped table keeps its group colour.** Same shape of defect: the stripe was
  two classes deeper than the group tint and both painted on the cell, so an even-numbered group
  header rendered as a striped data row. The stripe is on the row now, the group tint on the cell, and
  they no longer compete.

## [0.14.0] - 2026-08-09

### Added
- **`ListTokens`, `AccordionTokens` and `CollapseTokens`.** These three components had no token record
  at all: they were assembled out of primitives - raw spacing steps, literal `3.5rem`/`4.5rem` row
  heights, a `0.875rem` chevron, a magic `2000px` open ceiling - and both the list and the accordion
  read the **card's** radius, so a theme could not reshape a card without reshaping them too. Every
  value a design language could have an opinion about is now a `--flare-list-*`, `--flare-accordion-*`
  or `--flare-collapse-*` token, 48 in all. The in-box themes set them to what the core used to paint,
  so nothing changes appearance; what changes is that it can now be changed. Accordion and collapse
  keep separate records on purpose - one is a filled section inside a bordered container, the other a
  transparent standalone control, and a theme is entitled to size and weight them differently.

### Changed
- **List rows, expandable headers, tabs, tree rows and the DataGrid's chrome use the state-layer
  model.** Their hover was computed in core as `color-mix(on-surface x hover-opacity, ...)` - core
  deciding what hover *means* for every theme, which is why a language with a discrete neutral fill
  had to override the whole rule with `!important`. They now carry a `::before` layer painted from
  `--flare-state-*-layer`, like the button and the menu item; list rows and expandable headers also
  gain focus, pressed and focus-while-hovered states they did not have. Three theme overrides moved
  from repainting the element to naming the layer: Fluent UI 2's `!important` tab wash, Aero's
  gradient tab hover and Visual Studio's tab wash - Aero's being the proof that the token takes a
  gradient as readily as a colour. The table's and the DataGrid's **row** hovers are deliberately
  unchanged: they paint on the cells, whose content is whatever the consumer put there, and a layer
  over a bare text node needs a per-cell stacking context that would change how a popover inside a
  cell stacks.
- **Nine more surfaces follow: nav links and group headers, pagination buttons, stepper navigation,
  the colour-mode toggle, virtual-tree rows and their toggles, calendar and time-picker cells, the
  field clear button and the numeric stepper.** Four more theme overrides became token assignments -
  Aero's glass pagination and calendar hovers, Liquid Glass's tinted ones - and two of those shed an
  `!important` with the move. The stepper's filled button lost its hand-written
  `color-mix(primary 92%, on-primary)` entirely: the shared layer is content-coloured, so it tints
  with the button's own label without a rule of its own.
- **The current page and the current nav destination no longer light up under the cursor**, which
  they briefly would have: the rules that used to suppress them were a class less specific than the
  rule that turns the layer on, so they lost regardless of order. The layer now excludes them instead
  of switching off afterwards. Two more `!important`s went with it.
- **The sweep finishes: listbox options, the eyedropper, the date picker's month label and range
  presets, the confirm-dialog and message-box buttons, the scroll-to-top button and the snackbar
  action.** Every core stylesheet except two now leaves the paint to the theme, and the Fluent UI 2
  theme's stylesheet contains no `!important` at all. The confirm dialog and the message box each lost
  one of their two hover rules: the layer is content-coloured, so cancel tints with its primary label
  and confirm with its on-primary label over its own fill - which is what the two hand-written
  `color-mix`es computed. Only the table's and the DataGrid's **row** hovers remain, for the reason
  above.
- **A hover on a list-box option is a neutral wash rather than a primary tint** in Material-lineage
  themes (also the eyedropper and the clickable month label). Core was mixing `primary` there - an
  accent hover no spec asks for, that no theme could change, and that made a select option hover in a
  different colour from the menu item beside it. A useful side effect: the keyboard-active row keeps
  its accent fill, so the two are now told apart at a glance instead of both reading violet.
- **BREAKING for custom themes: four more required token members.** `CheckboxTokens.DisabledOpacity`,
  `RadioTokens.DisabledOpacity`, `MenuTokens.ItemDisabledOpacity` and
  `ToggleButtonTokens.DisabledOpacity`. Each replaces a fade the core used to apply on every theme's
  behalf, continuing the button's treatment from 0.13.0: a language that signals disabled by fading
  sets the shared state value, one that repaints in a flat palette sets `1` and carries the change in
  its own stylesheet. That removed four `opacity: 1 !important` overrides from the Fluent UI 2 theme.
  A bespoke theme must set the four or it will not compile; in-box themes and anything built from
  them with `with` are unaffected and none of the six changes appearance.
- **BREAKING for custom themes: `DesignTokens` gains `List`, `Accordion` and `Collapse`.** Required,
  like every other component record. A bespoke theme must supply all three; anything built from an
  in-box theme with `with` inherits them.
- **BREAKING for custom themes: eight more required token members, and no theme forces opacity any
  more.** `NavTokens.LinkDisabledOpacity`, `TabsTokens.TabDisabledOpacity` and `ScrollDisabledOpacity`,
  `PaginationTokens.BtnDisabledOpacity`, `LinkTokens.DisabledOpacity`,
  `BottomNavTokens.ItemDisabledOpacity`, `InputTokens.DisabledOpacity` and
  `SliderTokens.DisabledOpacity`. With these the disabled model is finished: **every
  `opacity: 1 !important` is gone from every in-box theme**, where before Fluent UI 2 needed twelve
  selectors' worth of them to undo a fade the core applied on its behalf. What is left in the theme is
  the disabled foreground colour, which cannot become a token - no CSS value means "leave this as
  painted". The tab and its overflow scroll button get separate members on purpose: a language may
  mute a spent affordance more heavily than an unavailable destination.

### Fixed
- **The chevron on a combobox, select or multi-select opens and closes the list.** On
  `FlareAutocomplete` it did nothing at all - it was a decorative `<span>` with no handler, and only
  focusing the input opened the list, which is why the dead affordance went unnoticed. On a
  **searchable** select or multi-select the container's click handler could only ever open, so the
  chevron could not close what it had opened while visibly pointing up. It is a real `<button>` in all
  three now, with `aria-expanded` and a label, kept out of the tab order (the field is the tab stop)
  and with `mousedown` suppressed so clicking it never pulls focus out of the input.
- **The wavy ring flows.** Its crests now travel round the indicator while the arc stays where the
  value put it. The flow rotates the path a full turn and walks `stroke-dashoffset` by the matching
  arc length to cancel it - which is what the first attempt did, and it came apart because the dash
  array was a single window rather than a repeating pattern: its period shared no common measure with
  the path, so the sweep dragged the visible arc onto the trailing gap and it changed length and
  position every frame. The array is now two values summing to exactly the path length, so the pattern
  repeats once per lap and the sweep lands back on itself. Rotation is linear in angle and arc length
  is not, so the arc's endpoints breathe by about a quarter of a percent of the circumference - a
  fraction of a pixel, and it cancels each wave rather than accumulating. One cycle is one lap, so the
  ring and the linear bar pulse at the same rate off the same `wave-speed` token. Honours
  `prefers-reduced-motion`, which stills the crests and keeps the gap.
- **`FlareProgress.Wavy` and the circular gap were being ignored by every theme.** Both are computed in
  C# rather than in CSS, because an SVG path has to be built from numbers - and the reader looked only
  in `DesignTokens.Extended`, which those values left when they became typed `ProgressTokens` members
  during the token-mandate work. Every lookup fell through to its fallback, so `Wavy` drew a flat bar
  and the ring drew no break between the indicator and the track. The reader now asks the same
  flattened design the emitted CSS is built from, so what the component computes and what the
  stylesheet paints cannot disagree again.
- **Pressing a button, a split button or a group segment now shows its morph.** The corners and the
  group's width grow rode the same 300ms spring as the hover morph, and an ordinary click holds
  `:active` for a fraction of that - measured at about two frames. The shape moved a hair and sprang
  back, so a press looked exactly like a hover, which is what it was: only the hover morph was ever
  visible. Entering the pressed state now uses a short duration so it arrives while the finger is
  still down; leaving it keeps the spring, which is where the overshoot belongs.

## [0.13.0] - 2026-08-08

### Changed
- **BREAKING for custom themes: six more required token members.** `StateTokens.FocusHoverLayer`,
  `ButtonTokens.DisabledOpacity` and `DisabledLayer`, and `RadioTokens.FocusOutline`,
  `FocusOutlineOffset` and `FocusShadow`. A bespoke theme - one not deriving from an in-box theme -
  must set them or it will not compile, which is the mandate working rather than an oversight: each
  replaces something the core used to decide on every theme's behalf. In-box themes and anything
  built with `with` from them are unaffected, and none of the six in-box themes changes appearance
  because of them.

### Added
- **A theme states how a disabled button looks, instead of forcing it.** `ButtonTokens` gained
  `DisabledOpacity` and `DisabledLayer`. A design language that signals disabled by fading sets a
  fraction and parks the layer at transparent; one that repaints in a flat palette stays fully opaque
  and puts its fill in the layer. Both sides are real values - parking a token at `initial` is banned
  here, and for good reason. The repaint is a layer rather than a background colour precisely because
  transparent is then a genuine no-op, where overriding the element background has none. FluentUI2's
  disabled button drops its forced opacity and container repaint; its foreground and stroke stay in
  theme CSS, because neither `color` nor `border-color` has a value meaning "leave this alone".
- **Pressing a segment in a button group widens it, so its neighbours flinch.**
  `md.comp.button-group.standard.<size>.pressed.item.width.multiplier` asks for 15%; the spec says
  nothing about the neighbours because it does not have to - they move because layout moves them.
  That is also why it had to be a layout property: a transform would leave them exactly where they
  were and stretch the label besides. On a live group the pressed segment grows to the
  spec figure and the neighbour overshoots its resting place by a pixel before settling, which is
  the flinch. Side padding stands in for the width multiplier, since a percentage of an item's own
  width is not something CSS can name without measuring each segment in script.
- **A theme can now state its own interaction model for the button, instead of overriding the core.**
  `StateTokens` gained `FocusHoverLayer` - the layer painted while an element is hovered AND focused,
  the one pairing the design languages genuinely disagree about (pressed outranks both everywhere
  else). A language whose focus is a fill resolves it to focus; one whose focus is a stroke resolves
  it to the hover fill so the ring and the fill coexist. FluentUI2 uses this to drop the
  `opacity: 0 !important` blocks that used to suppress the core state layer before repainting the
  button underneath: each variant assigns the layer tokens instead. Identical pixels - the black
  overlay and the old darkened repaint agree to 0.0001 per channel - with the difference now living
  in token values, which is the point.
  The menu item followed in the same release, which leaves the FluentUI2 theme with no state-layer
  suppressions at all. List, tab and listbox items keep a one-line hover override each: they paint
  their hover straight onto the element rather than through a state layer, so there is no token to
  assign - an accepted coupling rather than an oversight.

- **`FlareSlider.HandleOnHover` turns the slider into a media scrubber.** A seek bar was expressible
  already - a zone paints the buffered range, `MouseWheel` seeks - but the handle sat there at rest,
  so it never looked like one and apps hand-rolled a raw `<input type="range">` instead. The handle
  now stays hidden until the control is hovered, focused or dragged. Only its paint is hidden: the hit
  area, the tab order and the reported value are untouched, and where the pointer cannot hover the
  handle stays visible rather than leaving a bar nobody can grab.

### Fixed
- **The button and menu item labels sit above their state layer.** The layer is an absolutely positioned
  `::before`, so it painted over the label; that only ever went unnoticed because every state layer
  so far was translucent. A theme whose states are opaque fills would have covered its own text.
- **The radio ring reads focus tokens, like every other selection control.** Its focus indicator was
  a literal in the core stylesheet - 2px primary - while the checkbox and the switch drew theirs from
  tokens at 3dp secondary, so the family disagreed with itself and no theme could reach the radio to
  say otherwise. `RadioTokens` gained `FocusOutline`, `FocusOutlineOffset` and `FocusShadow`,
  mirroring the checkbox, and each in-box theme now gives its radio the same focus it already states
  for its checkbox.
- **The clipboard's copied tick is visible on a filled button.** The copied state tinted the whole
  control primary, including its foreground - so on a filled primary copy button the tick was drawn
  primary on a primary container and could not be seen at all. The tint now skips the filled variant,
  where the foreground belongs to the fill and the icon swap is the confirmation on its own. This was
  specific to `FlareClipboard`: it is the only component that repaints the foreground of a button root.
- **The split button and the button group morph on press, not only on hover.** Press was listed
  alongside hover and aimed at the same capsule, so pressing a half or a segment the pointer was
  already over changed nothing. It could not fall through to the button's own pressed corner either,
  because the hover capsule carries `!important` and outranks it whatever its specificity. Both now
  tighten to the button family's per-size pressed corner - 8dp at xs and sm, 12dp at md, 16dp at lg
  and xl - the same ramp a single button uses.

## [0.12.1] - 2026-08-08

### Changed
- **BREAKING: the shape morph is a theme token, and `PressMorph` is gone.** Whether a component
  reshapes its corners as you interact with it is a property of a design language, not of a call
  site - MD3 Expressive specifies it, Fluent 2 specifies the opposite - so a component parameter
  meant no theme could deliver its own behaviour without every usage opting in. `ShapeTokens` gained
  `MorphDuration` and `MorphEasing`: one pair for the whole library, because reshaping on interaction
  is a single statement a design language makes. A theme that reshapes gives the travel a duration,
  one that does not parks it at an instant. The `PressMorph` parameter on `FlareButton`,
  `FlareIconButton` and `FlareFileUploadButton`, the `flare-btn--morph` class, and the core's
  pressed-corner values that came with it are all removed - those radii were a theme opinion living
  in the core. The button, the toggle button, the split button and the button group all read the new
  pair, so under MD3 Expressive they now morph as its spec always said they should; the other five
  in-box themes are unchanged.
- **BREAKING for custom themes: the toggle button's rest radius is per size.**
  `ToggleButtonTokens.Radius` is replaced by `RadiusXs` through `RadiusXl`. A theme whose toggle
  button is a capsule has to express that as half the size's own height, and a single token cannot:
  it resolves once at the document root, where no size is in scope. Themes deriving from an in-box
  theme are unaffected.

### Fixed
- **A capsule that animates is half the height, not 9999px.** MD3 Expressive's button and toggle
  button expressed their rest shape through the full end of the shape scale. The browser clamps a
  radius that large when it paints, so the pill looked right standing still - but once those corners
  animated, nothing changed on screen until the interpolated value fell under the clamp, in the last
  thousandth of the duration. The morph read as a pause and then a jump. Both now use half the size's
  own height: the same pill, interpolating through values that are actually painted.
- **The browser no longer draws its own stepper inside a number field.** It appeared regardless of
  `FlareNumericField.ShowStepper` - two steppers side by side with it on, one the parameter said
  should not exist with it off. Three components render a number input and only the colour picker had
  suppressed it, so the DataGrid's numeric filter and the date-time picker's hour and minute boxes
  carried it too. Nothing is lost: the arrow keys already step the value.
- **A field's prefix, suffix, clear button and stepper stay inside the field.** A form control's
  `min-width: auto` resolves to its intrinsic width - about twenty characters - so as a flex item it
  refused to shrink and pushed whatever followed it past the field's edge, which is how a `kg` suffix
  ended up outside a numeric field while a shorter `%` happened to fit.

## [0.12.0] - 2026-08-08

### Added
- **Spring motion, which a cubic-bezier cannot express.** `MotionTokens` gained three spatial spring
  easings (fast / default / slow) and a matching duration for each. A cubic-bezier is monotone by
  construction, so it cannot describe a settling overshoot at all - which is why a design language built
  on springs previously rendered without any. Each easing must be used with its own duration: a spring is
  a shape *plus* the time it takes to settle, and pairing it with a different duration truncates the curve
  into a snap. MD3 ships the real curves, sampled from a damped harmonic oscillator at the Expressive
  scheme's parameters (a pronounced overshoot on the fast rung, restrained on the other two). They are read
  by the switch handle's travel and grow-on-press, the button's opt-in press morph, and the split button's
  seam morph and caret rotation. Colour deliberately stays on the plain ramp, since a spring on a colour
  overshoots past the target tone and clamps there instead of settling into it.
- **`FlareChip.Disabled`.** The chip was the one component with no way to switch it off - no parameter, no
  class, no styling - so a filter or choice chip that needed to show an unavailable option had to not
  render it. A disabled chip dims, leaves the tab order, reports `aria-disabled`, and fires none of its
  click, keyboard or close callbacks. Inside a `FlareChipGroup` it also stops taking part in selection, so
  one that is already selected stays selected and cannot be cleared by clicking it.
- **A reduced-motion guard on the switch**, matching the one the button's press morph already had.

### Changed
- **BREAKING for custom themes: `MotionTokens` grew six required members** (three spring easings, three
  spring durations). A bespoke theme - one not deriving from an in-box theme - must set them or it will not
  compile. In-box themes and anything built with `with` from them are unaffected. A theme whose language
  does not bounce is expected to answer that plainly by pointing the spring easings at its ordinary curve;
  that is what four of the six in-box themes do, and none of them changes visually.
- **`FlareQrCode` encodes up to 2953 bytes instead of 76.** See below - the cap was low enough to count as
  a defect rather than a limit.

### Fixed
- **`FlareQrCode` no longer refuses ordinary payloads.** The encoder stopped at symbol version 4, so
  anything past 76 bytes at correction level L (60 at M) drew "Value too long" instead of a code - under
  the length of a plain vCard and under many everyday URLs, which made the component unusable for its two
  most common jobs. It now covers the whole ISO/IEC 18004 range, versions 1 to 40, choosing the smallest
  symbol that fits: 2953 bytes at level L, 1273 at H. The message it shows when a payload genuinely does
  not fit is localized now, too.
- **Encoding a QR code no longer repeats on every parameter change.** It evaluates all eight mask patterns
  over the whole symbol, which is worth skipping when neither the payload nor the correction level moved -
  and at the larger versions now reachable, that is no longer a small saving.

## [0.11.0] - 2026-08-07

### Added
- **`Flare.Components.Query` - a visual query designer and a query text editor.** Two components over
  the [Querio](https://www.nuget.org/packages/Querio/) query model, which lives in its own repository and
  ships as its own package:
  - **`FlareQueryBuilder`** composes sources, joins, columns, aggregates, date truncation, grouping,
    nested AND/OR conditions, sorting and paging against a caller-supplied `QuerySchema`. It **builds a
    query and never runs one** - the output is a serializable `QuerySpec` that the consumer renders to
    SQL, translates to `IQueryable`, or posts to an API. What it offers is narrowed by an
    `IQueryCapabilities`, so a target that cannot do percentiles never lists them.
  - **`FlareQueryEditor`** writes the same query as text, with completion as you type (including
    navigation through foreign keys, `[r].[apiKeyId].[ownerId].[name]`, which no SQL dialect has) and
    every problem underlined in place rather than only the first.
  - **`QueryBuilderLabels`** holds every caption the designer shows in one record, so a host translates
    the whole set in a single assignment instead of parameter by parameter.
- **`FlareCodeBlock` became editable, and can advise.** `SuggestionProvider` supplies completions
  asynchronously, `Markers` underlines errors and warnings at exact offsets, `MaxSuggestions` caps the
  list, and `Wrap` soft-wraps long lines instead of scrolling them off the side.
- **Splitter tokens.** `SplitterTokens` - gutter thickness, grip thickness/length, idle and hover
  colour, centre-icon size and colour - so a theme owns how a splitter looks.

### Changed
- **BREAKING for custom themes: two token records grew required members.** `DesignTokens` gained
  `Splitter`, and `ToggleButtonTokens` gained `RadiusSelectedXs` / `RadiusSelectedXl`. A bespoke theme
  (one not deriving from an in-box theme) must set them or it will not compile. In-box themes and
  anything built with `with` from them are unaffected. This is the token mandate being enforced, not
  widened: those values previously came from core CSS, where no theme could reach them.
- **A dropdown now sizes to its content.** Anchored panels take the anchor's width as a minimum rather
  than as the width, grow to `max-content`, and stop at the viewport - so a select whose values are
  longer than its field no longer truncates them.
- **FluentUI2's toggle button no longer morphs its shape at the xs and xl sizes.** The theme states that
  selection changes colour only, and those two sizes were the ones it could not reach, so they had been
  rendering a shape morph against that intent.
- `Microsoft.AspNetCore.Components.Web` now floats to the newest patch of each target's major
  (`8.0.*` / `9.0.*` / `10.0.*`), rather than pinning net10.0 to one patch in two places at once.

### Fixed
- **Text and colour in the code editor no longer drift apart.** The editor is an invisible textarea over
  a coloured `<pre>`; the textarea soft-wrapped and the `<pre>` did not, so on any line after a wrap the
  caret landed on the wrong character and a selection highlighted text other than the one shown. Both
  layers now agree on wrapping, font, line height and scroll position.
- **The split button's trigger is square at every size, so MD3 Expressive draws it round.** Its width token
  is declared on `:root`, where the per-size button height does not exist, so "width = button height"
  resolved once against the medium fallback and inherited 48px to every size. At the large size that is a
  48x56 box, on which a half-height radius draws a stadium rather than a circle. The width now comes from
  the element's real height; a theme that wants a fixed-width trigger still sets one and is unaffected.
- **An icon inside a coloured button is no longer painted in the button's own fill.** A `Color` sets the
  role tokens on the button element, both inherit into its content, and an icon paints itself the role's
  main colour - which on a filled button is exactly the background beneath it, so
  `<FlareButton Variant="Filled" Color="Primary">` drew any icon invisibly. This is what hid the split
  button's caret. Icons in a button now take the button's own foreground, as part of its label.
- **A menu opened with the pointer no longer highlights its first item.** The highlight said "this one is
  selected" to someone who had just clicked somewhere else. A keyboard opening still starts on the first
  item, and the first arrow key after a click lands on the first item rather than skipping it.
- **The splitter and the toggle button's end sizes are the theme's again.** Seven splitter constants had
  no token record behind them, and the toggle's selected radius was declared for sm/md/lg while the CSS
  also read xs and xl, so those values shipped from core CSS where a theme could not change them.

## [0.10.0] - 2026-07-19

### Added
- **A polymorphic icon system: any icon provider fits any icon slot.** `FlareIcon` is an abstract icon
  descriptor; concrete providers carry their own options and drop into any parameter typed `FlareIcon`.
  `FlareSvgIcon` (inline SVG path/markup) is the only provider in core; the rest ship as opt-in packages so
  core depends on no third-party icon set:
  - `Flare.Icons.MaterialDesign3.Symbols` - `FlareMaterialDesign3Icon` (Material Symbols variable font:
    `Fill`/`Weight`/`Grade`/`OpticalSize`/`Family`).
  - `Flare.Icons.MaterialDesign2.Symbols` - `FlareMaterialDesign2Icon` (classic Material Icons webfont:
    Filled/Outlined/Round/Sharp/TwoTone).
  - `Flare.Icons.MaterialDesign2.Svg` - the full Material Icons (filled) set as inline SVG (`MaterialDesign2Icons`
    catalog, 2122 icons), generated by `tools/MaterialIconGen`.
  - `Flare.Icons.MaterialDesign3.Svg` - the full Material Symbols (rounded) set as inline SVG
    (`MaterialDesign3Icons` catalog, Regular + Filled, 3894 icons), generated by `tools/MaterialSymbolsGen`.
  - `Flare.Icons.FluentUI.Svg` - the full Fluent UI System Icons set as inline SVG (`FluentUIIcons` catalog,
    Regular + Filled, Size 24, ~5000 icons), generated by `tools/FluentIconGen`. Values are plain
    `FlareSvgIcon`, the same type the Material SVG packages use (no Fluent-specific icon type).
  - `Flare.Icons.FontAwesome.Symbols` - `FlareFontAwesomeIcon` (Font Awesome webfont: Solid/Regular/Light/
    Thin/Duotone/Brands).

  Render one standalone with `<FlareIconView>`. Each icon is its own static member and the SVG packages are
  marked `IsTrimmable`, so a trimmed (Blazor WebAssembly) publish downloads only the icons the app actually
  references - not the whole catalog - even under partial trim mode.
- **A built-in, dependency-free SVG icon set (`FlareIcons`).** 96 ready `FlareSvgIcon` members (`Home`,
  `ChevronLeft`, `ExpandMore`, `Close`, ...) rendered as inline SVG - no icon font, no network request, no
  FOUT, theme-agnostic. This is Flare's own set and it backs the default component chrome. Reference a member
  directly (`FlareIcons.Home`); `FlareIcons.All` / `FlareIcons.Find(id)` enumerate the set by id.

### Changed
- **BREAKING: the icon value types + catalogs moved to a new `Flare.Icons` package and namespace.**
  `FlareIcon`, `FlareSvgIcon` and the built-in `FlareIcons` set now live in a small **`Flare.Icons`** package
  (namespace `Flare.Icons`), and every provider catalog/type (`MaterialDesign2Icons`, `MaterialDesign3Icons`,
  `FluentUIIcons`, `FlareMaterialDesign3Icon`, ...) is in the `Flare.Icons` namespace too. The provider
  packages now depend on the tiny `Flare.Icons` (which needs only `Flare.Theming`) instead of the whole
  `Flare.Components`, so icons can be used with a far lighter footprint. Migration: add `using Flare.Icons`
  (or `@using Flare.Icons`). `FlareIconView` stays in `Flare.Components`.
- **BREAKING: the `<FlareIcon>` component is replaced by `<FlareIconView>` plus the `FlareIcon` descriptor.**
  `FlareIcon` is now the abstract icon-value type, so the standalone renderer is `<FlareIconView>`. It takes a
  typed `Value` (`<FlareIconView Value="@FlareIcons.Home" />`) plus `Size`/`Color`/`AriaLabel` overrides -
  there is **no `Name`/`Icon` string lookup and no implicit `string`->`FlareIcon` conversion** (a name lookup
  would defeat SVG-package trimming). Reference icons by their typed member everywhere.
- **BREAKING: `FlareIconButton.Icon` is now a `FlareIcon`, not a Material-name string**, so any provider
  works in an icon button. Pass a typed value: `Icon="@FlareIcons.Settings"`.
- **BREAKING: `FlareIcons.*` members are now `FlareSvgIcon` values, not name strings** - they render inline
  SVG. `FlareIcons.All` (icon ids) and `FlareIcons.Brands.FlareLogoShort` are unchanged.
- **Component chrome no longer forces the Material Symbols font.** Every default icon Flare draws itself -
  tree/submenu/nav chevrons, dialog and tab close, scroll-to-top and stepper marks, data-grid sort/filter/
  group/tree toggles, file-upload and split-button glyphs, and more - now renders as built-in SVG, so a
  non-MD3 theme (or an app that never loads the Material Symbols font) shows correct chrome with no external
  icon dependency and no FOUT. Zero raw `material-symbols` spans remain in the components.
- **BREAKING: icon parameters across components become `FlareIcon?` (any provider).** `FlareMenuItem`,
  `FlareSubMenu`, `FlareTreeItem`, `FlareNavGroup`, `FlareTimelineItem`, `FlareSplitter` (`Icon`/`HoverIcon`),
  `FlareFloatingActionMenuItem`, `FlareAvatar` (`FallbackIcon`), `FlareSlider` (`StartIcon`/`EndIcon`) and
  `DataGridTreeConfig` (`CollapsedIcon`/`ExpandedIcon`), and the optional `Flare.Components.IDE` package's
  ribbon/backstage/document-tab icons now take a `FlareIcon` rather than a Material-name string. Pass a typed
  value (`Icon="@FlareIcons.Home"`). No raw `material-symbols` spans remain anywhere in `src/`.

### Fixed
- **The DataGrid export menu, date/time picker triggers and combobox spinner show their icons again.** These
  chrome icons referenced Material Symbols ids (`data_object`, `grid_on`, `picture_as_pdf`, `table`,
  `calendar_month`, `calendar_clock`, `progress_activity`, `fullscreen`) that were not in the built-in
  `FlareIcons` set, so after core stopped falling back to the Material font they rendered empty. The eight are
  now part of the built-in set (`FlareIcons` is 84 -> 92), so the default chrome is whole again without any
  icon-font dependency.
- **A snackbar error now interrupts a screen reader; success/info/warning still wait their turn.** The
  provider was one `aria-live="polite"` container, so every notice - errors included - was announced
  politely and could be missed. A stack mixes politeness levels and a container can only carry one, so the
  live semantics move onto each toast: `role="alert"` (assertive) for `Error`, `role="status"` (polite) for
  the rest, `aria-atomic` so the whole toast is read. No API change - `ISnackbarService.Show(...)` is
  unchanged; this is the transient-notification service the `toast-snackbar` request asked for, now with the
  assertive-error behaviour it wanted.

## [0.9.0] - 2026-07-17

### Changed
- **BREAKING: `BadgeTokens` gains a per-size ramp.** `MinWidth`, `Height`, `DotSize` and `PaddingX` become
  `*Xs`/`*Sm`/`*Md`/`*Lg`/`*Xl`, and the indicator's font size joins them as `LabelSize*` - the same shape
  `ButtonTokens` already uses.

  It was one set. The theme named the default size and `badge.css` hardcoded the other four in literals, so
  four of the five sizes were core's opinion and no theme could reach them - a badge simply could not be
  resized by a theme. xs/sm/md/lg/xl still paint 12/14/16/20/24px with a 4/5/6/8/10px dot
  and a 9/10/11/12/14px label, identical to the literals they replace; and setting
  `--flare-badge-height-xs` from a theme now moves the box, which it never did before.

  Migration: `Badge = ... with { Height = "1rem" }` -> name the step you mean (`HeightMd = "1rem"`), or all
  five. `Radius`, `Offset` and `DotOffset` are unchanged - they do not vary by size.
- **BREAKING: `SwitchTokens` gains a per-size ramp.** The eight geometry members - `TrackWidth`,
  `TrackHeight`, `ThumbOffSize`, `ThumbOnSize`, `ThumbPressedOffSize`, `ThumbPressedOnSize`, `ThumbOffLeft`,
  `ThumbOnLeft` - each become `*Xs`/`*Sm`/`*Md`/`*Lg`/`*Xl`, the same shape `ButtonTokens` uses.

  They were single. The theme named the md size and `switch.css` hardcoded xs/sm/lg/xl in literals, so four
  of the five sizes were core's opinion and no theme could reach them. Every size paints
  exactly as before under Material (track 34/40/52/64/76px across xs..xl), Fluent keeps its own compact md
  thumb, and setting e.g. `--flare-switch-track-width-lg` from a theme now resizes the lg switch, which it
  never could.

  Migration: a theme building `SwitchTokens` names all five steps per property (or derives via `with` and
  overrides the md step, as Visual Studio and Liquid Glass do). Positions (`ThumbOffLeft`/`ThumbOnLeft`) are
  ramped too, so a theme controls the thumb's inset per size rather than inheriting a fixed formula.
- **BREAKING: the field's border tokens now carry a colour, not a border shorthand.**
  `InputTokens.OutlinedBorder`, `FilledBorderBottom` and `HoverBorderBottom` become `BorderColor`,
  `BorderBottomColor` and `HoverBorderBottomColor` (`--flare-input-border` -> `--flare-input-border-color`,
  and likewise for the other two). A theme sets `BorderColor = "var(--flare-color-outline)"` now, not
  `"1px solid var(--flare-color-outline)"`; `none` becomes `transparent`.

  The width moved into the component CSS as `border: 1px solid transparent`, reserved on every variant. That
  is what fixes the bug below, and it takes the `1px solid` literals out of the variant classes so the token
  mandate holds. Migration: drop the `1px solid` from your three values (and turn `none` into
  `transparent`).

### Fixed
- **The Fluent theme's switch sizes were out of order.** Fluent overrode only its md switch to a compact
  thumb but let xs/sm/lg/xl inherit the Material ramp, so the on-thumb went 15/18/**14**/30/36px across
  xs..xl - md smaller than sm, and lg/xl a big Material ball on a Fluent switch. Fluent has its own compact
  ramp now (2:1 track, small thumb, scaled monotonically around its 40x20 md): 10/12/14/17/20px, md
  unchanged. Visual Studio, which derives from Fluent, follows it and is monotonic too.
- **A field changed height between its filled and outlined variants.** Filled drew a bottom border only,
  outlined drew all four - and since the field's height is content-driven, the extra top+bottom border made
  an outlined field 1px taller (measured 52px vs 53px under Material). The border width is reserved on every
  variant now, so both are the same height (measured 53px/53px under Material, 47px/47px under Fluent); only
  the colour differs, so filled still shows a bottom bar and outlined a full box.
- **A data-grid filter editor looked outlined but kept the theme's own focus treatment.** `datagrid.css`
  copied four of the six declarations that `.flare-input-variant--outlined` makes and dropped the two focus
  ones, so under a filled theme a filter editor drew an outlined box with a bottom-bar focus. The filter row
  and the advanced builder wear the variant class now instead of copying it, so they get all six - measured,
  the focus ring on a filter editor matches a real outlined field. No visual change under an already-outlined
  theme; the copied box geometry is byte-for-byte the variant's.
- **A theme could style a normal menu but never a dense one.** `menuitem.css` hardcoded the dense item's
  block padding and gap, so `FlareMenu.Dense` was core's opinion outright. `MenuTokens` gains
  `ItemPaddingBlockDense` and `ItemGapDense`; measured after, dense still paints 6px/8px and the theme can
  now move it.
- **The layout's geometry was a core default, not the theme's.** `layout-shell.css` opened with a `:root`
  block setting `--flare-layout-drawer-width`, `-drawer-rail-width`, `-appbar-height`,
  `-appbar-height-dense` and `-appbar-bg` to literals. That is a default baked into core, which the token
  mandate forbids - and a `:root` declaration can out-rank the theme's own block, so the theme's value need
  never render.

  Two of the five had no route out of core at all: `-appbar-height-dense` and `-appbar-bg` had a name in the
  registry, no `LayoutTokens` member and nothing emitting them, so the core literal was their only source
  and **no theme could change them**. Both are proper `LayoutTokens` members now (`AppBarHeightDense`,
  `AppBarBg`), wired through `CssVarMap` and supplied by the reference packages. Values are unchanged.

## [0.8.0] - 2026-07-17

### Changed
- **BREAKING: file upload moved from `Flare.Components.Media` to `Flare.Components`.** Uploading a file is
  not a media concern - it takes any file - and it is wanted often enough that an extra package reference to
  reach it is friction. `FlareVideoPlayer` and `FlareSignaturePad` stay; they are genuinely media.

  Nothing changes in your markup: `Flare.Components.Media` already declared
  `RootNamespace=Flare.Components`, so the types were `Flare.Components.FlareFileUpload*` all along. Drop the
  `Flare.Components.Media` reference if upload was the only thing you used it for.

  The move paid for itself: `fileupload.css` carried 11 literal token fallbacks, two of which gave the **same** token different values
  (`--flare-typescale-body-small-size` as `0.75rem` on one line, `0.875rem` on another). All stripped.
- **BREAKING: `FlareDropZone` is gone, folded into `FlareFileUploadZone`.** They were the same component
  written twice - same hidden input, same drag state, same default upload glyph, label and accept hint - in
  two different packages, and demoed side by side on the same Gallery page.

  `ChildContent` and `MaxFileSize` came across, so nothing DropZone did is lost. `/components/dropzone` is
  gone from the Gallery; the file upload page covers both forms.

  Migration: `<FlareDropZone OnFilesDropped="X" />` -> `<FlareFileUploadZone OnFilesChanged="X" />`. Two
  defaults change with it, both deliberately: `Multiple` is now `false` (the field's own default, and the
  HTML one) rather than `true`, and **`MaxFileSize` is unlimited** rather than 10MB. That 10MB cap silently
  discarded the user's file with no explanation; a cap now has to be asked for.

  The tokens follow the component: `DropzoneTokens` -> `FileUploadTokens`, and `--flare-dropzone-*` ->
  `--flare-file-upload-*`. Three knobs that were literals in the CSS are now tokens too -
  `--flare-file-upload-zone-min-height`, `--flare-file-upload-zone-radius` and
  `--flare-file-upload-file-icon-size`. Derived themes inherit all of it; only the two reference packages
  name the values.
- **BREAKING: `FlareFileUpload` is replaced by `FlareFileUploadZone` and `FlareFileUploadButton`**, and the
  `FileUploadVariant` enum is gone.

  One component could not be both. Its `Variant` already meant "drop zone or button", so it had no room for
  the `Variant` every other button takes - and `Size`/`Color` would have been visible but silently dead
  whenever the drop zone was chosen. A zone is a region that owns its footprint; a button is a control in a
  row, and a row has a size, a variant and a colour. They are now two components, sharing the input, the
  accept/multiple/limit rules and the file list through a common base.

  `FlareFileUploadButton` takes `FlareButton`'s own vocabulary - `Variant`, `Size`, `Color`, `OnColor`,
  `Shape`, `PressMorph`, `Typo`, `FullWidth`, `Loading`, `LoadingText`, `LoadingTemplate`, `LeadingIcon`,
  `TrailingIcon`, `ChildContent`, `AriaLabel` - under the same names, types and defaults. Measured: it now
  matches a `FlareButton` beside it at every size (32/40/48/56/64px for xs..xl); it used to be one fixed
  height that matched nothing.

  `ButtonText` is now `Text`. The old name is not kept as an alias: the tag has to be rewritten anyway
  (there is no `FlareFileUpload` left to migrate from), so a deprecated parameter would ship on a brand-new
  component's first day - the same reasoning that removed the `FlareSliderZone` shim in 0.7.0.

  It does not take `OnClick`: the click only opens the picker, while `OnFilesChanged` carries the files and
  arrives only once the user confirms. `Href`/`Target`/`Rel`/`Type` are likewise absent - it opens a picker,
  it does not navigate or submit.

  Migration: `<FlareFileUpload ... />` -> `<FlareFileUploadZone ... />`;
  `<FlareFileUpload Variant="FileUploadVariant.Button" ButtonText="Import" />` ->
  `<FlareFileUploadButton Text="Import" />`. `Accept`, `Multiple`, `Disabled`, `MaxFiles` and
  `OnFilesChanged` are unchanged on both. `DropText` stays on the zone; `ButtonText` is now `Text`.

### Fixed
- **`FlareFileUploadButton` sat a fraction lower than the buttons beside it.** Its label is an inline-level
  box, so inside the wrapping `<div>` it joined a line box and picked up that line's strut - half-leading
  and descender space from the wrapper's own font - leaving the wrapper taller than the button it holds and
  nudging the whole control down. It only surfaced where the button is short enough for the strut to matter,
  which is why it looked fine under Material (48px medium) and showed under Fluent (24px small). The wrapper
  is a flex container now, so the label is a flex item and there is no line box to inherit from. Measured
  across 16-96px button heights: the wrapper is exactly the button's height at every one.
- **`FlareFileUploadButton` had no hover, no press and no focus ring.** Its hidden file input was stretched
  over the whole trigger, so the pointer landed on the input and never on the label wearing the button
  classes - everything `.flare-btn` draws through `:hover` / `:active` was unreachable, and beside a real
  `FlareButton` it looked inert. The overlay was never needed here: `<label for>` opens the picker on its
  own. The input is now hidden out of the way, and keyboard focus (which still lands on it) paints the ring
  on the button the user sees. The drop zone keeps its overlay - that is what carries drag-and-drop.
- **The drop zone's hover was dead too.** `FlareDropZone` hung `:hover` on its root, an ancestor of the
  overlaying input, so hovering the input lit it. Folding it into `FlareFileUploadZone` moved that rule onto
  the label - the input's *sibling*, which the pointer never reaches. Hover hangs off the wrap again.
- **`.flare-btn` no longer borrows its look from being a `<button>`.** It leaned on the UA stylesheet for
  `text-align: center` and the block-padding reset, so the same classes on a `<label>` - which
  `FlareFileUploadButton` has to use - rendered left-aligned with different padding. Both are declared now.
- **`FlareClipboard.OnCopied` no longer waits for the confirmation animation.** It was raised after the
  two-second "copied" feedback, so a caller was told the copy had succeeded two seconds late - the callback
  was locked behind a purely decorative delay. It now fires as soon as the text is on the clipboard.

  Two neighbours went with it: a second click's confirmation is no longer cleared early by the first click's
  timer still counting down, and the feedback length is now `FeedbackDurationMs` rather than a hardcoded
  2000ms.
- **Icon sizes set by a theme now actually reach the icon.** A component that takes an icon as a fragment
  (`FlareButton.LeadingIcon`, `FlareDialog.Icon`, `FlareBottomNavItem.Icon`) wraps it in its own element and
  styled that wrapper's `font-size`. But `FlareIcon` sets `font-size` on itself, and a declaration on an
  element always beats what it would inherit - so the wrapper sized nothing and every such icon painted at
  the `title-large` baseline (22px) regardless of what the theme asked for.

  The size now travels as `--_flare-icon-size`, a custom property, which cascades **into** the icon instead
  of competing with it. Three sets of theme tokens that had never rendered come alive:
  `--flare-btn-icon-size-{xs..xl}`, `--flare-dialog-icon-size` and `--flare-bottom-nav-icon-size`.

  Visible change under the in-box themes: button icons ramp 20/20/24/32/40px with the button size (they were
  a flat 22px, and overflowed their own 20px box at `xs`), and the dialog and bottom-nav icons move 22px ->
  24px. All of those are the values the themes were already declaring. An icon with no host asking for a
  size still renders at the baseline, unchanged. Components that render their own raw icon glyph (menu item,
  tree, switch, stepper, timeline, dropzone, splitter) were never affected and are untouched.

  A theme can now size any icon from any ancestor by setting `--_flare-icon-size`, without a specificity war.

### Added
- **`InputTokens.IconSize`** (`--flare-input-icon-size`) - the size of a field's leading/trailing icons. It
  also drives the expand toggle that `FlareDatePicker`, `FlareDateTimePicker` and `FlareTimePicker` put in
  the trailing slot: that toggle is the same field affordance, so it reuses the field's token rather than
  inventing one. In-box values: 24px (Material Design 3), 20px (Fluent UI 2) - each taken from its own spec.

  Those three pickers previously hardcoded `font-size:1.25rem` inline in their markup, which no theme could
  reach; that was the last inline dimension left in any component's markup. Field icons move 22px -> 24px
  under Material Design 3, and the picker toggles 20px -> 24px.
- **`IFlareButtonAppearance`** - the look and interactive state every button-shaped control shares
  (`Variant`, `Size`, `Color`, `Disabled`, `Loading`). `IFlareButton` now extends it, adding only `OnClick`,
  so a control whose action is not a plain press can still speak the button vocabulary. `FlareClipboard` and
  `FlareFileUploadButton` take the appearance; `FlareButton`, `FlareIconButton` and `FlareSplitButton` take
  the full contract.

  `FlareIconButton` and `FlareSplitButton` already matched it exactly and simply never declared it - now
  they do, so they cannot drift. `FlareClipboard` gains the `Disabled` and `Loading` it was missing.
- **`ButtonCssClasses`** - the `ButtonVariant`/`ButtonSize`/`ButtonShape` -> `flare-btn--*` mapping, now
  shared. `FlareButton` reads it, and so does `FlareFileUploadButton`, which cannot nest a `FlareButton`
  (a `<button>` inside its `<label for>` would not open the file picker) and so wears the classes directly.

## [0.7.0] - 2026-07-17

### Changed
- **BREAKING: `FlareSliderZone` is removed.** It had been an `[Obsolete]` alias since 0.3.0 - a thin subclass
  of `FlareZone` kept so existing `<FlareSliderZone Start End Color />` markup would still compile while
  callers moved over. 0.6.0 then dropped `SliderSize` and `FlareProgress.Thickness` outright, so keeping one
  deprecation shim while breaking its neighbours only made the surface harder to reason about.

  Migration: replace `<FlareSliderZone .../>` with `<FlareZone .../>`. Identical parameters and behaviour -
  the alias never did anything of its own - and `FlareZone` additionally works inside `FlareProgress`.

### Added
- **`FlareDrawer.ContentPadding`** - the content region's horizontal inset, on the shared `FlareSpacing`
  scale (the same steps `FlareStack.Gap` uses, so a drawer and a stack asking for the same step get the same
  value from the theme). `ContentPaddingValue` takes a raw CSS length for `FlareSpacing.Custom`.

  The drawer's content is full-bleed while its header is inset, so anything placed in a drawer ran to the
  panel edge and a form did not line up with the header above it. Every caller writing a form into a drawer
  was overriding `.flare-drawer__content` - a Flare-internal class - to fix it.

  The inset is opt-in rather than the new default, because the drawer cannot know what it holds and the two
  cases want opposite things: measured in MD3, a nav menu's item highlight sits flush at the panel edge (0px)
  and would be pushed to 24px by a default inset, while a form field sits at 0px and wants the header's 24px.
  `ContentPadding="FlareSpacing.Large"` gives the form case exactly the header's inset; the default leaves
  every existing drawer where it is. Flare's own drawer demo had been faking it with a hand-written
  `padding:1rem` and now just asks for the step.

### Removed
- **43 dead strings from the Gallery's resources**, left behind by the rewritten Getting Started page and the
  removed About page. They were still shipping: a resx string is embedded in the assembly *and* in the
  Russian satellite, so they cost download size in a WASM app for nothing. Also dropped
  `ChangelogService.LatestVersion`, a property nothing read.

### Fixed
- **BREAKING (visual): the drawer's width is the theme's again - 360px, not 280px.** `FlareDrawer` wrote
  `width:280px` inline on every render from a C# default, and an inline style beats the stylesheet - so
  `--flare-drawer-width` could never render. The theme shipped the spec-exact MD3 nav-drawer width (360dp)
  and the component overrode it with a hardcoded literal at every size. `Width` now defaults to `null` and
  only goes inline when a caller sets one; the resting width comes from the theme.

  Migration: pass `Width="280px"` on any drawer that must keep its old size.
- **The split button's corner ramp was emitted and then thrown away.** The per-size seam tokens ramp
  4/4/4/8/12px - exactly what MD3 Expressive specifies - but the theme's own `split-button.css` pinned every
  seam corner to `shape-small` (8px) with `!important`, so five tokens painted nothing and only `lg` was
  right by luck. The override existed for a real reason: a 9999px pill radius sharing an edge with a small
  corner makes the browser scale *both* toward zero, so the seam rendered square while `getComputedStyle`
  still reported its px. That fix (a `calc(height/2)` outer end) stays; it just no longer takes the seam
  with it. 4/4/4/8/12px across xs..xl.
- **`InputTokens.FocusBorder` / `FocusBorderBottom` are removed.** Nothing read them. The focus indicator has
  been `--flare-input-focus-ring` + `--flare-input-focus-outline` for some time; these two were left behind by
  that change, so five themes were filling in values that went nowhere and a theme author tuning focus through
  them got silence. **Breaking for a custom theme that sets them** - delete the two lines; the ring/outline
  pair already carries the behaviour.
- **A hover popover closed under the cursor the moment you reached its content.** Any interactive panel - a
  volume slider, a menu, a form - was unusable: crossing the `Offset` gap between anchor and panel started the
  `HideDelay` countdown, and arriving inside the panel did not stop it, so the popover vanished under the
  pointer. Raising `HideDelay` only postponed that.

  The generation counter is the only cancellation there is, and `HandleMouseEnter` returned on its
  `|| Open` guard *before* bumping it - so the one case that must cancel a pending hide, re-entering an open
  popover, was exactly the case that never did. The guard was right; its position was not. `HideDelay`'s own
  documentation calls it "a short grace period so brief gaps between anchor and panel do not close it", which
  is the behaviour it could not deliver.
- **The same mistake, mirrored: a pointer passing straight over an anchor still opened the popover.** With a
  hover `Delay` set, leaving during the delay could not cancel the pending open, because while that delay runs
  the popover is still closed and `HandleMouseLeave`'s `!Open` guard also sat before the generation bump. So
  `Delay` did not prevent a pass-through from opening the panel - it only delayed it, onto a pointer that was
  already gone.

  Both handlers now bump the generation first and guard afterwards.
- **Core docs stated a design system's measurements, and were already wrong.** `SwitchSize.Md` was documented
  as the "52x32dp" switch - Material Design 3's number - while FluentUI2 draws it 40x20, so the doc lied under
  a shipped theme. `FabSize` promised a "40dp / 56dp / 96dp container" for a component that has no size token
  at all: a FAB is sized by the padding around its glyph. `FlareBadge`, `FlareCheckbox` and `FlarePaper` did
  the same, and `FlareSwitch.Size` additionally claimed the enum had two members when it has five.

  This is 0.6.0's token-doc fix applied where it was still missing - the components' own `[Parameter]` and
  enum docs. A size step is a *label*: each theme maps it onto its own tokens, so a doc that pins a number to
  it is unowned prose that goes stale. The docs now say what a step is for and leave the geometry to the
  theme.
- **The Gallery's slider size demo was labelled in MD3's dp**, which is wrong under four of the seven themes -
  FluentUI2 in particular draws one slider geometry at every step, so the demo renders five identical sliders
  there while the labels claim 16dp through 96dp. The labels now name the step, and the demo says why the
  same step looks different per theme.

- **The Gallery's API pages still described the pre-0.6.0 progress API** - `Size` as an `int` of pixels, plus
  a `Thickness` parameter that 0.6.0 had removed - and listed no `Size` on `FlareMeter`. The generated API
  registry had not been regenerated after that change, so the reference documented an API the release no
  longer had. (Gallery only: the registry drives the demo site's API pages, not any shipped package.)

## [0.6.0] - 2026-07-17

### Changed
- **BREAKING: `FlareSlider`, `FlareProgress` and `FlareMeter` now share one size scale, `TrackSize`.** The
  three are one family - a meter already read the progress track tokens - but sizing them was three different
  stories: the slider took a `SliderSize` enum, progress took an `int` of pixels, and a meter had no size at
  all. Progress's `int` was the only pixel-valued `Size` in the library (every other component uses an enum),
  and it meant two things at once: a diameter for the circular variant, while the linear thickness lived in a
  separate `Thickness` parameter.

  - **`SliderSize` -> `TrackSize`.** Same members (`Xs`..`Xl`), same behaviour; replace the type name.
  - **`FlareProgress.Size` is now `TrackSize`, not `int`.** One step drives both variants - linear thickness
    and circular diameter + stroke.
  - **`FlareProgress.Thickness` is removed.** It set the linear height in pixels; `Size` covers it, and the
    theme owns the values.
  - **`FlareMeter.Size` is new**, reading the progress ramp so a meter and a bar at the same step match by
    construction rather than by two themes agreeing.

  Migration: `Size="40"` -> `Size="TrackSize.Md"` (the old default), `Size="24"` -> `TrackSize.Xs`,
  `Thickness="8"` -> the nearest step. **Nothing moves at the default**: every theme's `Md` is exactly what it
  drew before, verified against the rendered values in MD3 and Fluent.

  Progress and meter default to `Md`, not `Xs` like the slider: their ramp runs both ways, because an inline
  spinner in a table row needs to go finer than the resting size as much as a hero bar needs to go heavier.
  Flare's own `FlareDataGrid` proved the point - it was asking for 28px and 36px spinners, below the 40px
  default, and a scale that only climbed would have had nothing to offer it.

  The steps are labels, not measurements: each theme maps them onto its own ramp. Only two steps of each ramp
  are anchored in a spec (MD3 names a 4dp bar with an 8dp "thick", and a 40dp ring with a 52dp "thick";
  Fluent names a 2px bar with a 4px "large", and eight spinner sizes). The rest is each theme's own
  interpolation, and the token comments say which is which.
- **Fixed as a side effect: the `CircularSize` theme token never rendered.** `FlareProgress` wrote
  `width:{Size}px;height:{Size}px` inline on every circular spinner, and inline style beats the stylesheet -
  so `--flare-progress-circular-size` was dead and the core's hardcoded `40` overrode whatever a theme asked
  for. It went unnoticed because both reference themes happen to say 40px. The geometry is now entirely the
  theme's, and a test asserts the component writes no inline width/height.
- **Token docs no longer state what a theme sets the token to.** Core token records documented their members
  by quoting a value - `/// <summary>Gap xs token (0.25rem).</summary>` - across `ButtonTokens`, `FabTokens`,
  `MenuTokens`, `SplitButtonTokens`, `ToggleButtonTokens`, `InputTokens` and `SpacingTokens`. The core owns no
  value, so such a doc is unowned prose that drifts the moment either side is edited, and it had drifted:
  **27 of the 84 quoting docs contradicted the shipping MD3 theme** (that one said `0.25rem` while the theme
  used `0.5rem`; `MenuTokens.ItemHeight` said `0` while the theme used `3rem`). The summaries also restated
  the member name instead of explaining it. Each now says what the token is *for* - "Space between the icon
  and the label at the xs size" - and the value is left to the themes, which are the only place it is true.
  Naming a *special* value semantically is still fine and still done ("a theme with flat filled buttons parks
  this at `none`"), because that describes the token's own contract rather than one theme's taste.
- **BREAKING: every in-box theme class is now named after its package.** Two broke the rule the other five
  followed, and both were the only thing standing between a reader and a guessable name:
  - `Md3Theme` -> **`MaterialDesign3ExpressiveTheme`** (package `Flare.Theme.MaterialDesign3Expressive`).
    It also read like the *base* MD3 theme, which sits right next to it as `MaterialDesign3Theme`.
  - `Fluent2Theme` -> **`FluentUI2Theme`** (package `Flare.Theme.FluentUI2`).

  Both classes already lived in files with the new names (`MaterialDesign3ExpressiveTheme.cs`,
  `FluentUI2Theme.cs`), so only the type names were out of step. With these two fixed, the rule now holds
  with no exceptions: `AeroTheme`, `FluentUI2Theme`, `LiquidGlassTheme`, `MaterialDesign2Theme`,
  `MaterialDesign3Theme`, `MaterialDesign3ExpressiveTheme`, `VisualStudioTheme`.

  Migration: replace `new Md3Theme()` with `new MaterialDesign3ExpressiveTheme()`, and `new Fluent2Theme()`
  with `new FluentUI2Theme()`. Nothing else changes - same ids (`md3-expressive`, `fluent2`), same tokens,
  same palettes. The ids are deliberately untouched, so a user's saved theme choice survives the upgrade.

  The `Md3Palettes` / `Fluent2Palettes` classes are **not** renamed. Palette class names have no convention
  today (`Md2Palettes` and `Md3Palettes` are short, `AeroPalettes` and `VisualStudioPalettes` follow the
  package), and settling that is a separate decision - not one to smuggle in under a theme rename.
- **`Microsoft.Extensions.Localization` bumped to 10.0.10**, matching the rest of the ASP.NET Core 10.0.10
  packages picked up in 0.5.0.

### Fixed
- **The Material Design 2 slider had no visible rail - at every size, in every release that shipped the
  theme.** Only the handle drew; the track and the fill were both absent. The cause was one missing unit:
  the theme set `SliderTokens.Gap = "0"` where every other theme writes `"0px"`. `FlareSlider` builds each
  rail segment with `calc(100% - <pct> + var(--flare-slider-gap))`, and inside a `calc()` a bare `0` is a
  `<number>`, not a `<length>` - the "zero needs no unit" leniency only applies to a literal written straight
  into a property. So the sum was `<percentage> + <number>`, invalid at computed-value time, and the browser
  dropped the whole declaration: `right` fell back to `auto` and an empty absolutely-positioned box
  shrink-to-fits to width 0.

  The value was present, non-empty and not parked, so it passed every guard 0.5.0 added - those ask whether a
  value was supplied, and this is the question after it: whether the value is the CSS *type* the declaration
  substitutes it into. The debugging trail actively misleads, too: `getComputedStyle` reports
  `right: 464px` on the collapsed segment, which reads like a deliberate position but is only the used value
  implied by `width: 0`, while the rail height and fill colour both measure correct.
- **The docs shipped a `Program.cs` that no longer compiles, straight to NuGet.** The repo README still
  opened with `new Md3Theme()`, and it is the packaged readme for the seven packages that have no readme of
  their own (`Flare.Abstractions`, `Flare.Theming`, `Flare.Infrastructure`, `Flare.Theme.MaterialDesign3`,
  `Flare.Theme.MaterialDesign2`, and the two token packages) - so the rename above would have landed on
  nuget.org next to a quick-start that fails to build. Fixed in both languages.
- **Component counts were wrong everywhere, in two directions.** `Flare.Components` advertised
  **67 components** on NuGet while its own readme next to it said 100+; the real figure from the project's
  own `ApiDocGen` is **131** in that package (159 across all Flare packages), so the headline number
  undersold the library by half. Everything now reads `130+`, consistently: both readmes, `index.md`, the
  `api/` index, the getting-started and ai-agents docs (EN + RU), the two package descriptions, and the
  Gallery's home stat. The `+` form is deliberate - an exact count is what rotted into `67`.
- **Docs pointed at `Flare.Core`, a package that does not exist** (it was retired in 0.1.0 when the rings
  were split). The Gallery's install snippet named it as the home of the abstractions; the
  abstractions live in `Flare.Abstractions`.
- **The Gallery's API pages were missing every component added since 12 July** (`FlareMeter`,
  `FlareMeterSegment`, `FlareZone`), because the generated API registry had not been regenerated since.
- **`FlareMeter` under-filled its track whenever the segment values summed to less than 1.** The raw value
  went straight into `flex-grow`, but flex only distributes *all* the free space when the grow factors sum
  to at least 1 (CSS Flexbox 1, 7.1.1); below that each segment takes only its own fraction and the bar
  stops early - in correct proportions, which is what made it easy to miss. That is not an edge case for a
  component fed raw measurements: it is the whole sub-1 range of any unit (fractions of a millisecond,
  ratios, bytes under a byte). A real 0.3955 ms call filled 40% of its track. The factors are now scaled to
  a fixed total inside the component, so raw values stay declarable as-is and the browser still does the
  division - one factor per segment, no rounding gaps.
- **`FlareMeter` announced values that `ShowValues` was hiding, at full round-trip precision.** The
  `aria-label` was built from every segment's value unconditionally, so a meter that deliberately hid its
  numbers still read them out - and the `"G"` default format meant a 0.0627 ms slice was announced as
  `0.06269999999999998`. Values in the label now follow `ShowValues`, exactly as the legend and tooltip
  already did, and `Format` defaults to a bounded `0.##`. Segments are joined with `"; "` so a decimal-comma
  culture does not use the same character for both separators.

  Note for callers that relied on the old default: values shown with no explicit `Format` now render as
  `0.##` rather than `"G"` round-trip precision. Pass `Format` to choose your own.

## [0.5.0] - 2026-07-16

0.4.0 moved the slider / pagination / rating ramps into the themes and banned "parking" a token at
`initial`. That made an old assumption safe at last, so this release finishes the job: **the component CSS
now carries no default that belongs to a theme, and a test keeps it that way.**

### Fixed
- **89 dead fallbacks removed from the component CSS** (`button`, `togglebutton`, `fab`, `a11y`,
  `datagrid`, `timepicker`, `datepicker`, `splitter`, `splitbutton`, `input`, `breadcrumb`). Each sat on a
  token every theme is required to supply - `var(--flare-btn-gap-xs, 0.25rem)` - so it could never render:
  dead code that quietly kept a theme's opinion inside the core, and let a theme get away with not
  supplying a value. Rendering is unchanged (that is what "dead" means); verified by measuring every button,
  toggle, FAB and toggle-group size against the theme's own values.

  Notably the sweep is **not** "strip every `var(--flare-*, ...)`": 38 fallbacks were deliberately kept.
  A `--flare-*` var is not automatically a theme token - `--flare-col-span` on a grid cell,
  `--flare-slider-length` on a vertical slider and the `--flare-ide-*` pane sizes are set by the CONSUMER,
  never by a theme, so their fallback is the real default. Removing those would have broken the grid.

### Changed (theme authors)
- **A custom theme may no longer rely on a component default.** With the fallbacks gone, a theme that parks
  a token at `initial` (or leaves it empty) now renders nothing for that property instead of quietly getting
  the core's value. Supply a real value for every token; if it is size-dependent, set the per-size members.
  In-box and derived themes are unaffected - this only bites a theme that was leaning on the core.

## [0.4.0] - 2026-07-16

Two corrections, both about a value living in the wrong place.

**The zone model** (from 0.3.0): the slider / progress / meter band was unified into one `FlareZone` whose
meaning depended on its parent - so half its parameters were dead in any given host, and a mismatched one
was silently dropped. The mechanism stays shared; the two kinds of band are now separate types, each
carrying only what applies to it.

**Component geometry** (broken since 0.2.0): the slider, pagination and rating lost their sizing under
Material Design 3 - the default theme - because a theme cannot express a per-size ramp through a single
token, so it punted the values into the component CSS, where a later cleanup removed them as "dead". Every
size ramp now lives in the theme, one token per size.

### Changed
- **BREAKING: `FlareZone` and meter parts are now separate types.** A zone and a meter part are not the
  same thing: a zone is an absolute range on a scale the **host owns** (`FlareSlider`'s Min..Max,
  `FlareProgress`'s 0-100), while a meter part is a weight that helps **define** the scale. So:
  - `FlareZone` keeps `Start`/`End`/`Color` and is for `FlareSlider` / `FlareProgress`. Its `Value` and
    `Label` parameters are **gone**.
  - New **`FlareMeterSegment`** (`Value`/`Label`/`Color`) is what `FlareMeter` takes.

  Migration: inside a `FlareMeter`, replace `<FlareZone Value="12.4" Label="DB" />` with
  `<FlareMeterSegment Value="12.4" Label="DB" />`. Slider and progress markup is unchanged.
- **A mismatched band now fails loudly.** Putting the wrong kind inside a host previously rendered nothing
  at all, with no explanation; it now throws with a message naming the host and the type it expects.

### Added
- **`FlareZoneBase` / `IFlareZoneHost`**: both kinds derive from one base and register through one host
  contract, so all three hosts keep sharing a single registration path and band model - the 0.3.0
  consolidation is intact, only the author-facing surface split.

### Fixed
- **`FlareSlider`, `FlarePagination` and `FlareRating` lost their geometry under Material Design 3**
  (the default theme), since 0.2.0. The slider's visual rail collapsed to **0px** at every size, pagination
  buttons lost their fixed size and size ramp, and the rating star lost its size ramp.

  The root cause was a token-model gap, not a missing fallback. A single `:root` token cannot hold five
  per-size values, so these themes "parked" their geometry tokens at `initial` - meaning "I do not override
  this; use the component's own per-size default" - which pushed the ramp into the component CSS as literal
  fallbacks. That contradicts the token mandate (the theme supplies every value; the core carries no
  defaults), and it broke outright when the 0.2.0 pass stripped those fallbacks as "dead code": they look
  dead because every theme emits the token, but `initial` is the guaranteed-invalid value for a custom
  property, so the fallback was the live path. Without it the substitution yields nothing and the whole
  declaration is invalid at computed-value time.

  Fixed properly: size-dependent geometry is now **one token per size** - `--flare-slider-track-height-xs`
  ... `-xl` (likewise track radius, handle height, the flanking `--flare-slider-icon-size-*`,
  `--flare-rating-size-*` and `--flare-pagination-size-*`), the shape `FlareButton` already used for its
  per-size gaps and heights. The theme emits all five and the component's size class only selects which to
  read, so the ramp lives in the theme, the component CSS holds no geometry values at all, and a theme can
  now express a real ramp instead of one flat value. The vertical slider's default length moved to
  `--flare-slider-length` for the same reason - a consumer still overrides it per instance with an inline
  value, which wins over the theme's. Rendering is unchanged in every theme.
- **`FlareSlider` zones ignored the track's shape: squared-off ends, no separation, and no gap at the
  handle.** A zone was painted as a raw rectangle - no radius, no notch inset, and never cut by the handle.
  So a zone reaching the track end covered the rail's rounded corner (the track looked square wherever
  zones reached the edge - i.e. always, for a full-scale gauge), adjacent zones touched with no separation,
  and a zone under the handle painted straight through the notch, filling the very gap the rail leaves.
  A zone is a band on the same rail as the active/inactive segments, so it is now cut by the same notches
  and shaped by the same theme tokens: an edge on the track's outer end keeps the full track radius, every
  interior edge takes the gap radius and is inset by the notch gap, and a zone spanning the handle renders
  as two spans with the gap between them. Zone separation therefore matches the active/inactive split
  exactly (2x`--flare-slider-gap`) in themes that define a notch gap - Material Design 3 / Expressive - and
  stays flush where the gap is 0 (FluentUI2, Visual Studio). No per-theme CSS.

### Changed (theme authors)
- **`SliderTokens`, `RatingTokens` and `PaginationTokens` gained per-size members.**
  - Replaced: `SliderTokens.TrackHeight` / `TrackRadius` / `HandleHeight` by `TrackHeightXs..Xl` /
    `TrackRadiusXs..Xl` / `HandleHeightXs..Xl`; `RatingTokens.Size` and `PaginationTokens.Size` by
    `SizeXs..Xl`.
  - New required members on `SliderTokens`: `IconSizeXs..Xl` (the icons flanking the track) and `Length`
    (a vertical slider's default length) - both previously hardcoded in the component CSS.

  A theme that wants one value for every size sets the same value five times. Parking a token at `initial`
  is no longer supported - supply a real value.

  Themes that derive from the in-box reference themes via `with` are unaffected unless they override these
  members. A theme that constructs `SliderTokens` / `RatingTokens` / `PaginationTokens` directly must set
  the new members (they are `required`, so the compiler points at every one).

## [0.3.0] - 2026-07-16

A consolidation release around one idea: **a colored band on a track is one concept**. The slider's zones
grow into a single `FlareZone` shared by the slider, the progress bar and a new segmented `FlareMeter`, so
the three no longer each reinvent the same band. Plus a new part-to-whole meter, and hardening that keeps a
theme's token mismatch from breaking a control.

### Added
- **`FlareMeter`**: a segmented part-to-whole bar - how a whole divides into proportional colored parts
  (a request-timing breakdown, a storage quota, a pass/fail/skip test ribbon). Non-interactive. Parts are
  `<FlareZone Value="..." Color="..." Label="..." />` children, sized in proportion to their sum, with an
  optional legend (`ShowLegend`, `ShowValues`, `Format`). Its track reuses the `FlareProgress` linear-track
  tokens (height, rounded ends, resting background), so a meter and a progress bar line up visually.
- **One `FlareZone` for the whole track family**: the slider-only `FlareSliderZone` is generalized into a
  single `FlareZone` that works in `FlareSlider`, `FlareProgress` and `FlareMeter`. The host decides how a
  zone is read: a **scale** host (slider / progress) takes an absolute `Start`/`End` range on its own scale,
  while a **proportional** host (meter) takes a `Value` weight. `Color` and `Label` are shared. The new
  `IFlareZoneHost` contract lets any component host zones with one shared registration path.
- **`FlareProgress` colored zones**: a declarative `<Zones>` slot for static bands on the 0-100 track
  (threshold / danger ranges, a loaded-so-far band), drawn under the active bar - the same layering the
  slider uses. Because zones need an uninterrupted track, using them renders a continuous track instead of
  the split (gap + trailing stop dot) one.
- **`FlareClipboard.Color`**: the copy control forwards a semantic color to its inner button, so it can be
  an emphasized call-to-action (e.g. a filled Primary "copy your new secret"). It previously forwarded only
  `Variant` and `Size` and silently dropped the color.
- **`IFlareButton.Color`**: the shared button contract now carries the semantic color alongside
  `Variant`/`Size`, so button wrappers forward the full appearance surface instead of dropping part of it.

### Changed
- **`FlareSliderZone` is deprecated** in favour of `FlareZone`. It still works - it is now a thin subclass
  of `FlareZone` - so existing `<FlareSliderZone Start End Color />` markup keeps compiling; it just warns.
  A media "buffered" band is expressed as a plain zone from the track start to the loaded point, so no
  dedicated buffer parameter is needed on the slider.

### Fixed
- **`FlareSwitch` thumb can no longer overflow its rail in any theme**: the handle is now clamped to the
  track height in the core CSS, so a theme that pairs a compact rail with a larger grow-on-check thumb
  degrades gracefully instead of rendering a ball bulging out of the track. This is a no-op for every
  built-in size (their thumbs already fit) and complements the Visual Studio theme's own token fix in 0.2.0
  by protecting any future theme from the same class of mismatch.

## [0.2.1] - 2026-07-13

A correctness patch for the optional `Flare.Components.QrCode` package: it generated QR codes that looked
valid but did not scan on any conforming reader, for every input. Three encoder defects are fixed and the
generator is now covered by a scannability regression suite.

### Fixed
- **`FlareQrCode` produced unscannable codes**: three independent bugs in the pure-C# encoder, each on its
  own enough to break decoding on a standard reader:
  - Reed-Solomon error-correction codewords were computed with an off-by-one in the systematic division
    (the generator's leading coefficient was not skipped), corrupting the EC of every code.
  - The error-correction block structure was wrong for two version/level combinations (version 3 at level
    M, version 4 at level Q), so a reader de-interleaving by the standard structure failed.
  - The level-H format-information constants for masks 5, 6 and 7 were wrong, so the recorded mask did not
    match the applied mask and the reader could not un-mask the data.
  Codes now decode correctly across all error-correction levels (L/M/Q/H) and supported versions (1-4),
  verified by an independent Reed-Solomon round-trip decoder.

## [0.2.0] - 2026-07-13

A fields, slider and theme-fidelity release: gaps found while building real apps on Flare (the Weir admin
and the PlaylistShared / Deka player) - colored slider zones, keyboard events across the field family, and
focus/visibility fixes - plus a pass over the in-box FluentUI2 and Material Design 3 Expressive themes so
they render faithfully, and a first step to decouple the core engine from any one theme's model.

### Added
- **`FlareSlider` colored zones**: a declarative `<Zones>` slot with `<FlareSliderZone Start End Color />`
  children - static colored regions on the track (safe/warning/danger gauges, a media-buffer band, or
  per-step coloring), each in its own `FlareColor`. Zones are drawn under the active fill (which always
  shows the current value on top) and work in single, range and vertical modes.
- **Keyboard events on the field family**: `OnKeyDown` / `OnKeyUp` on `FlarePasswordField`,
  `FlareMaskedField`, `FlareTextArea` and `FlareNumericField` (forwarded to the inner input), so patterns
  like "press Enter in the password field to submit the form" work without a wrapper handler.
  `FlareNumericField` raises them after its built-in ArrowUp/ArrowDown stepping.

### Changed
- **Theme authoring**: `InputTokens` gains required `FocusRing`, `FocusOutline` and `FocusOutlineOffset`
  fields - the field focus indicator, either a box-shadow ring or a real CSS outline. Custom themes that
  construct `InputTokens` directly must supply them; themes derived from the in-box themes via `with` inherit them.
- **Theme-agnostic state layer**: `StateTokens` gains required `HoverLayer`, `FocusLayer`, `PressedLayer`
  and `DraggedLayer` fields - the paint (colour + alpha) of the hover / focus / pressed / dragged overlay.
  The core no longer bakes a translucent-currentColor state layer; each theme now chooses its state model
  (a Material wash, or a discrete Fluent fill). Custom themes that construct `StateTokens` directly must
  supply them; themes derived via `with` inherit them. Component CSS also no longer carries baked literal
  fallbacks - every visual value now comes from the theme's tokens, so the core carries no theme opinion.

### Fixed
- **`FlareSwitch` in the Visual Studio 2026 theme** rendered with the "on" thumb overflowing the rail:
  the theme carried Material Design 3 thumb sizes (a 24px thumb) on a compact 40x20 rail. It now uses the
  Fluent v9 geometry - a 14px thumb, the same size in both states, that fits the rail.
- **Field focus indicator restored**: every `FlareField`-based control (`FlareField`, `FlarePasswordField`,
  `FlareTextArea`, `FlareNumericField`, `FlareSelect`, the pickers) had no focus affordance on mouse or
  keyboard. A layout-neutral, token-driven indicator is now drawn on `:focus-within`, configurable per theme
  and per variant - a box-shadow ring (a bottom active indicator or a full ring) or a real CSS outline. MD3
  and Fluent use the ring; Visual Studio uses an outline; the filled/outlined variants pick their own.
  Invalid fields get an error-colored ring.
- **FluentUI2 theme fidelity**: disabled controls now use Fluent's flat disabled palette (a discrete grey
  fill / foreground / stroke) instead of a 40%-faded copy of the enabled look; hover and pressed use
  Fluent's discrete fills (the neutral subtle greys, a darkened brand on filled buttons, a darkened stroke
  on outlined) instead of a translucent Material state layer; non-filled buttons get Fluent's neutral
  double focus ring. In the gallery the palette follows the active theme's own default, so Fluent shows its blue.
- **Material Design 3 Expressive theme fidelity**: outlined cards use the outline-variant role; the field
  focus indicator is the Expressive 3dp active indicator (was 2dp); the navigation active label uses weight
  700; the checkbox rest outline uses on-surface-variant (matching radio); list items take the one/two-line
  heights (56 / 72dp) and the selected item uses the secondary-container role; menu item height is 48dp.
- **Rich tooltips were unclickable** (every theme): the tooltip surface suppressed pointer events and never
  re-enabled them for the rich variant, so its actions could not be clicked. Rich tooltips are now
  interactive and use the medium shape.

## [0.1.9] - 2026-07-12

A polish release: gap follow-ups surfaced while building real apps on Flare (the Weir dashboard and the
PlaylistShared / Deka design), turning Style-only escape hatches into first-class parameters.

### Added
- **`FlareLayoutAppBar`**: `Height` (any CSS length) and `Dense` (a slimmer 48px bar for tool-window /
  IDE-style shells) - both drive the `--flare-layout-appbar-height` token; plus a dedicated
  `--flare-layout-appbar-bg` token so an app or theme can lift the nav surface above the canvas without
  inline CSS.
- **Date/time pickers**: `Autofocus` on `FlareDatePicker` / `FlareTimePicker` / `FlareDateTimePicker`
  (focuses the input on first render), matching the editable field family.

### Changed
- **`FlareChart` sparkline height is now fixed pixels**: in `Sparkline` mode `Height` pins the SVG's CSS
  pixel height (full-width, non-scaling) instead of scaling with the container width - the real sparkline
  contract. Non-sparkline charts keep the width-driven aspect ratio.

### Fixed
- **Icon-only buttons** (`FlareIconButton` and friends) rendered the glyph ~2px off-center: the
  leading/trailing optical tuck (meant for an icon next to a label) was not reset for the label-less
  icon-only case. The lone glyph is now centered; icon+label buttons keep the intentional tuck.

## [0.1.8] - 2026-07-11

An overlay/dialog release: cross-framework audit follow-ups (vs MudBlazor / Blazorise / DevExpress /
Fluent UI Blazor) across the whole overlay family - tooltip, menu, snackbar, popover and dialog.

### Added
- **`FlareTooltip`**: `Delay` (hover-intent show delay), independent `ShowOnHover` / `ShowOnFocus` /
  `ShowOnClick` triggers, an `Arrow`, and `Disabled` (the rich variant is now wired when `TooltipContent`
  is set).
- **`FlareMenu` context menu**: `Activation="RightClick"` turns it into a context menu (suppressing the
  browser menu), `PositionAtCursor` pins the panel to the pointer, `MaxHeight` scrolls a long list, and
  `FlareMenuItem.AutoClose="false"` keeps the menu open for toggle-style / multi-action items.
- **Snackbar**: `SnackbarOptions.PreventDuplicate` de-dupes repeats, `ISnackbarService.Remove(id)` and
  `Clear()` dismiss one or all programmatically, and `Show(RenderFragment, ...)` renders a custom,
  component-based body instead of plain text.
- **`FlarePopover`**: `Trigger="Hover"` (with `Delay` / `HideDelay`), `MaxHeight` scrolling, and
  `MatchAnchorWidth` (dropdown-style width that tracks the anchor); `MinWidth` / `MaxWidth` are now applied.
- **`FlareDialog`**: `ShowCloseButton` (built-in header X), a cancelable `BeforeClose` guard (veto a
  scrim / Escape / close-button dismissal, e.g. for unsaved changes), and `Draggable` + `Resizable` (drag
  the header, resize from a bottom-right gripper).

### Changed
- Dialogs now dismiss automatically on navigation by default (`CloseOnNavigation`, opt-out) - matching
  MudBlazor and Fluent UI Blazor.

## [0.1.7] - 2026-07-11

A date/time + charts release: cross-framework audit follow-ups for the pickers, and a ground-up
expansion of `FlareChart` (still native SVG, zero-JS, token-themed throughout).

### Added
- **Date/time pickers - public imperative API** on `FlareDatePicker` / `FlareTimePicker` /
  `FlareDateTimePicker`: `OpenAsync()`, `CloseAsync()`, `ToggleAsync()`, `ClearAsync()`, `FocusAsync()`,
  plus `Opened` / `Closed` events.
- **`FlareDatePicker`**: `OpenTo` (Day/Month/Year - jump straight to the year grid for far-back dates),
  `AutoClose`, `Inline` (an always-open calendar in normal flow), `ShowWeekNumbers`, an explicit
  `FirstDayOfWeek` override, and `DayClassFunc` for per-day custom CSS (holidays, highlights).
- **`FlareTimePicker`**: `ShowSeconds`, `Min` / `Max` time (out-of-range cells disabled), and `HourStep`.
- **`FlareChart` grew from 4 to 13 chart types** - added `Area`, `StackedBar`, `Scatter`, `Bubble`,
  `Radar`, `HeatMap`, `Rose`, `PolarArea` and `Combo` (per-series `ChartSeriesKind` bar/line/area).
- **`FlareChart` sparkline & fills**: `Sparkline` (chromeless, edge-to-edge with a crisp stroke), `Area`
  gradient fill, `Smooth` curves, `ShowMarkers`, and granular `ShowGrid` / `ShowLegend` /
  `ShowXAxisLabels` / `ShowYAxisLabels` / `LegendPosition` / `Padding` toggles.
- **`FlareChart` config & interactivity**: `YMin` / `YMax`, `YAxisFormat`, `XAxisTitle` / `YAxisTitle`,
  `Horizontal` bars, `ShowValues`, `OnPointClick`, `DonutRingRatio`, `BarWidthRatio`, an interactive
  legend (click a label to toggle a series), `TrendLine` (least-squares overlay) and `Annotations`
  (threshold / target / band overlays).
- **`FlareChart` polish**: `Animate` (token-driven, `prefers-reduced-motion`-aware enter animation - a
  differentiator vs Chart.js's JS animation and MudBlazor's none) and `DataTable` (a visually-hidden data
  table so screen readers can read the values).

## [0.1.6] - 2026-07-11

A field-family release: follow-ups from a cross-framework audit (vs MudBlazor / Blazorise / Fluent UI
Blazor) applied across the whole text/input field family.

### Added
- **`FocusAsync()` across the editable field family** - a new `FlareEditableFieldBase` gives `FlareField` /
  `FlareTextField`, `FlarePasswordField`, `FlareNumericField`, `FlareMaskedField` and `FlareTextArea` a
  programmatic `FocusAsync()`; `FlareOtpField` focuses its first cell. Plus `SelectAsync()` / `BlurAsync()`
  (and `SelectRangeAsync()` on `FlareField`), backed by three new `IElementJsService` helpers.
- **`Autofocus`** (focus on first render) and **`OnFocus` / `OnBlur`** events on the text-entry fields.
- **`Pattern`** (regex) and **`InputMode`** on `FlareField` / `FlareTextField`; **`Autocomplete`** and
  **`Spellcheck`** on the text fields; **`DataList`** (native `<datalist>` suggestions).
- **`Clearable` on every editable field** (was `FlareField`-only) plus **`OnClearButtonClick`**.
- **`FlareNumericField`**: public **`Increment()` / `Decrement()`** and **`SelectAllOnFocus`**.
- **`FlareTextArea`**: **`Resize`** (None/Vertical/Horizontal/Both) and **`Spellcheck`**.
- **`HelperTextOnFocus`** - shows the helper text only while the field is focused.

### Changed
- **`FlareOtpField` now composes the shared field chrome** (`FlareFieldChrome`) like the rest of the
  family: it gains `Label`, `HelperText` / `ErrorText` (a real message row, not just the red-cell `Error`
  bool), `Required`, `ReadOnly` and `EditContext` / `For` validation - an error message now also reddens
  the cells. The cell row itself is unchanged.

## [0.1.5] - 2026-07-11

A button-family release: follow-ups from a cross-framework audit (vs MudBlazor / Blazorise / Fluent UI
Blazor) applied across the whole button family.

### Added
- **`FlareButton`**: `FocusAsync()` (programmatic focus via a captured `ElementReference`),
  `LoadingTemplate` (custom loading content replacing the default spinner), and an explicit `Rel`.
- **`FocusAsync()` across the button family** - `FlareIconButton`, `FlareToggleButton`, `FlareSplitButton`
  (focuses the primary action) and `FlareFloatingActionButton`.
- **`ButtonEdge`** (`None`/`Start`/`End`) on `FlareIconButton` and `FlareToggleButton` - optical edge
  alignment (a negative inline margin) for app bars, toolbars and list-item leading/trailing slots.
- **`FlareToggleButton.Toggle()` / `SetToggledAsync(bool)`** - programmatic toggle control.
- **`FlareToggleGroup.Mandatory`** (single-select cannot be cleared) and **`CheckMark`** (a leading check
  on the selected item).
- **`FlareSplitButton`**: `Loading`, `FullWidth`, `Href`/`Target`/`Rel` (the primary action as a link),
  `Placement` (`MenuAnchor`), and public `Open()` / `Close()`. `FlareMenu` gains public
  `OpenAsync()` / `CloseAsync()`.
- **`FlareIconButton`**: `OnColor` and a `Rel` override.

### Changed
- **Link buttons default `rel="noopener noreferrer"` when `Target="_blank"`** (`FlareButton`,
  `FlareIconButton`, `FlareSplitButton`) - prevents reverse tabnabbing via `window.opener`. Override with
  the new `Rel` parameter.
- **`FlareFloatingActionButton` and `FlareFloatingActionMenuItem` `OnClick` are now
  `EventCallback<MouseEventArgs>`** (were the argument-less `EventCallback`), for consistency with the rest
  of the button family.

## [0.1.4] - 2026-07-11

### Added
- **`FlareDescriptionList` / `FlareDescriptionItem`** - a read-only key/value detail panel (the
  read-only analogue of `FlareDataGrid`), rendered as a semantic `<dl>` two-column grid so labels and
  values stay aligned across rows regardless of content width. `Striped`, `Bordered` and `LabelWidth`
  options; each item takes a plain `Label` or rich `LabelContent`, and lists nest by placing a
  `FlareDescriptionList` inside a value.
- **`FlareCode`** - a themed inline `<code>` chip (monospace on a subtle surface-container tonal chip,
  extra-small radius) for a code token mid-prose, matching the inline-code recipe used by the Markdown
  renderer so prose and standalone tokens read identically.
- **`FlareText.Mono`** - swaps `FlareText` to a monospace font while keeping the type-scale metrics;
  `code`, `kbd`, `samp` and `pre` are added to the element allow-list, so `<FlareText Element="kbd" Mono>`
  renders real keystrokes.
- **`FlareFileUpload.Variant`** (`FileUploadVariant.DropZone | Button`) - a compact button form factor
  that opens the OS file dialog with no drop area, reusing the same selected-file list, plus a localized
  `ButtonText`.
- **`FlareGrid.AutoFit`** - with `MinColumnWidth` set, emits `repeat(auto-fit, ...)` instead of
  `auto-fill` so the present cards stretch to fill the row with no empty trailing tracks.
- **`FlareStack.StretchLast`** - the mirror of `StretchFirst`: only the last child grows, for a fixed
  leading rail beside a pane that fills the rest.

## [0.1.3] - 2026-07-10

### Added
- **`IBrowserViewportService`** - one dependency-injected entry point for everything responsive: the
  current viewport size and breakpoint (`GetViewportSizeAsync`/`GetBreakpointAsync`), arbitrary CSS
  media-query matching (`MatchesAsync`), throttled window-resize and breakpoint-tier subscriptions
  (`SubscribeAsync`/`SubscribeBreakpointAsync`), and per-element `ResizeObserver` observation
  (`ObserveElementAsync`). Subscriptions return an `IAsyncDisposable` token - no observer interface to
  implement, no `DotNetObjectReference` to create, no subscription id to track: the service owns a single
  JS listener shared across all subscribers. Registered by `AddFlare()`; returns a configured fallback
  during prerender. New Gallery demo (EN + RU).
- **`Xxl` breakpoint** (default 2560px and up) on the shared breakpoint scale: `Breakpoint.Xxl` plus a
  matching `FlareCol.Xxl` column span, extending the responsive grid past the previous five-tier ceiling.

### Changed
- **`FlareMediaQuery`, `FlareLayout` and `FlareDateTimePicker`** now observe the viewport through
  `IBrowserViewportService` instead of each exposing its own `[JSInvokable] OnBreakpointChanged` callback -
  one shared, throttled resize listener instead of a per-component JS round-trip.

## [0.1.2] - 2026-07-07

### Added
- **Bottom-sheet dialogs.** `DialogOptions.Position` (`Center`/`Bottom`), `DialogOptions.ShowGrabber`,
  and `IDialogService.ShowSheetAsync<T>` present the same imperative component-dialog contract (typed
  parameters + cascaded `FlareDialogInstance` + `DialogResult`) as a slide-up bottom sheet: full-width,
  rounded top corners, grabber handle, safe-area padding. New `DialogOptions.PanelClass`/`ScrimClass`
  also let an app skin a specific dialog (e.g. glass) without global CSS. New Gallery demo (EN + RU).
- **`ColorScheme.OnSurfaceVariant2`** - a third, fainter neutral on-surface text tone below
  `on-surface-variant` for tertiary text (footnotes, counts, captions). Exposed as
  `FlareColor.OnSurfaceVariant2`, `Colors.OnSurfaceVariant2`, the `--flare-color-on-surface-variant2`
  variable and the `.flare-color-on-surface-variant2` utility. The `2` suffix leaves room for a future
  `OnSurfaceVariant3`. All in-box themes and the MD3/Fluent reference packages supply a value.

### Changed
- **Flare no longer draws a loading splash; each app owns its own** (background + animation).
  `flare-bootstrap.js` now only applies the saved theme/palette/mode classes to `<html>` before first
  paint and fires a readiness signal - `window.hideFlareSplash()` dispatches a `flare:ready` event and
  fades out the app's own splash element if it is tagged `id="flare-splash"` / `[data-flare-splash]`.
  The built-in spinner, theme-colored backdrop and the `data-splash-light`/`data-splash-dark`
  attributes are removed (`data-splash-timeout` is kept, also readable as `data-ready-timeout`). Apps
  that relied on the built-in splash should add their own to `index.html` (see the getting-started
  guide); `FlareThemeProvider.ManageSplash` and `revealApp`/`RevealAppAsync` are unchanged in name.

## [0.1.1] - 2026-07-06

A small follow-up release: mouse-wheel control on the Slider, a theme-aware SignaturePad stroke color, and
two component bug fixes.

### Added
- **`FlareSlider.MouseWheel`** - opt-in mouse-wheel control. When enabled, hovering the slider and turning
  the wheel moves `Value` by one `Step` (scroll up increases, down decreases) and page scrolling is
  suppressed over the track. In range mode a plain wheel moves the low handle (`Value`) and `Ctrl`+wheel
  moves the high handle (`ValueEnd`); neither handle can cross the other. New Gallery demo (EN + RU).

### Changed
- **`FlareSignaturePad.StrokeColor` is now a `FlareColor`** (was a raw CSS string). It accepts a semantic
  role (`FlareColor.Primary`), a custom color (`FlareColor.Custom("#e53935")` or the implicit string
  conversion) or a dynamic color, and defaults to `FlareColor.OnSurface`. Because a `<canvas>` cannot
  resolve CSS variables, the color is now resolved against the live theme before it is applied as the
  stroke style - so a role/token-based stroke actually renders (the previous `var(--flare-*)` default was
  passed straight to the canvas and silently fell back to black). The basic Gallery demo now strokes in the
  primary color.

### Fixed
- **`FlareMaskedField` no longer drops the first character on a mask that starts with a literal.** With a
  mask like `+# (###) ###-##-##` or `(###) ###-####`, the leading literal (`+`, `(`) meant the first typed
  digit was discarded and nothing appeared; the leading literal is now auto-filled, so typing `7` renders
  `+7 (`.
- **`FlareRichTextEditor` toolbar buttons work again.** Every toolbar command threw
  `ReferenceError: dotNetRef is not defined` (an out-of-scope reference in `execCommand`) and applied no
  formatting; it now uses the per-editor .NET reference, so bold/italic/lists/headings/links apply and the
  content change is reported back.

## [0.1.0] - 2026-07-06

Flare's theming API reaches completeness with this release: every value the component CSS reads is now a
themeable `--flare-*` token, the token registry is audit-clean and fully in sync with the CSS, and no
Material Design opinion remains baked into the core. That milestone is also a repositioning. Flare is a
theme-agnostic Blazor component library - a token-driven engine for building your own design system,
where components ship with zero baked-in styling and every color, shape, size, and motion comes from a
theme you control through one semantic token API. Seven production-ready preset themes (MD3 Expressive,
MD3, MD2, Fluent UI 2, Aero, Liquid Glass, Visual Studio 2026) ship as independent, optional packages -
pick one to start instantly, or build a fully custom theme from scratch; the umbrella `Flare.Blazor`
package ships no theme of its own.

### Added
- **14 new component token families make previously hard-coded component geometry themeable.** `AppBar`,
  `Breadcrumb`, `DateTimePicker`, `Dropzone`, `Form`, `Layout`, `Link`, `Otp`, `Picker`, `Scrim`,
  `ScrollTop`, `Skeleton`, `Table`, and `TimePicker` gained token records, and 13 existing families
  (`alert`, `button`, `calendar`, `checkbox`, `radio`, `menu`, `nav`, `stepper`, `tabs`, `toc`, `toggle`,
  `tree`, `splitter`) were extended to cover values the CSS still read as literals. Every newly wired
  value equals the prior CSS fallback, so the shipped themes render identically - the change is that a
  custom theme can now override these too.
- **Extended the semantic motion scale** with `short3` / `short4` durations, so components that needed an
  intermediate duration reference a scale token instead of a literal.

### Changed
- **`Flare.Css.Tokens` uses direct `--flare-*` string literals** instead of the `Vars.Flare` prefix
  indirection, and the breakpoint variables were aligned from `--flare-bp-*` to `--flare-breakpoint-*` to
  match the rest of the naming scheme.
- **Every wired token family was reconciled to CSS reality under the theme-agnostic mandate.** Where a
  per-component token merely forwarded a shared role, typescale, spacing, motion, or elevation token, the
  pass-through duplicate was deleted and the CSS now references the shared token directly; only genuine
  component-specific geometry was kept and wired. Families touched: `Avatar`, `Tooltip`, `DataGrid`,
  `Popover`, `Dialog`/`Drawer`/`Snackbar`, `Progress`, `Switch`, and `Input`.
- **Theme-private token names moved into the theme projects.** Names that only a specific theme consumes
  no longer live in the core, keeping the core registry limited to the shared, theme-agnostic surface.

### Fixed
- **The Liquid Glass iOS switch style now applies.** Its tokens were wired but never reached the rendered
  switch; reconciling the `Switch` token family connected them, so the Liquid Glass theme's switch renders
  as intended.

## [0.0.11] - 2026-07-06

The largest release since the token mandate landed. Flare's core is now fully theme-agnostic: the
Material Design 3 and FluentUI2 baselines were extracted into their own reference token packages, and the
core ships zero visual defaults - a theme must supply every value or the components render unstyled by
design. Alongside that, the Select family was rebuilt on a headless C# core, the field components
converged on one shared chrome, and a large CSS deduplication pass removed the last of the re-baked
Material literals.

### Added
- **Baseline token packages `Flare.Theme.MaterialDesign3.Tokens` and `Flare.Theme.FluentUI2.Tokens`.**
  The MD3 and Fluent baselines that used to live inside the core are now standalone reference packages. A
  theme derives from one of them (`<Ref>.Design with { ... }`) instead of inheriting a baked-in core
  baseline, so the two shipped themes are now genuinely independent rather than one being the default the
  other patches.
- **`FlareThemeBuilder` takes a base `DesignTokens`.** The builder now derives a theme from an explicit
  reference package's tokens; there is no longer an implicit MD3 baseline underneath every theme.
- **Headless Select core - `ComboboxState` / `ListCollection` / `SelectionManager`.** The selection,
  filtering and open/close logic now lives in plain C# with no DOM dependency, so it is unit-testable on
  its own and shared by every select-family shell.
- **`FlareSelect` / `FlareMultiSelect` uncontrolled use.** Both work without `@bind-Value` (they hold
  their own selection when no binding is supplied), and `FlareMultiSelect` now implements
  `IFlareMultiField` and participates in `EditContext` validation.

### Changed
- **The core is now fully theme-agnostic - roughly 28 component token records are `required`.** Spacing,
  Card, DataGrid, Switch, Progress, Input, Menu, Slider, Dialog, Button, Nav, Tabs, Alert, Badge, Chip,
  Radio, Fab, Checkbox, ToggleButton, Drawer, Snackbar, Tooltip, Popover and Avatar records, plus
  `CornerRadius` and the `ColorScheme` shadow set, no longer carry literal defaults. A theme must supply
  every value. Components render
  unstyled without a theme by design - the shipped themes are unaffected.
- **The Select family is now thin shells over the headless core.** `FlareSelect` and `FlareMultiSelect`
  are UI-only wrappers around `ComboboxState` and friends. Search moved into the trigger field (you type
  where the value shows, not in a separate box) and the keyboard/ARIA contract was hardened.
- **The field family shares one `FlareFieldBase` and one visual chrome.** Text, Password, Numeric, Masked,
  TextArea, DatePicker, TimePicker, DateTimePicker, TagField, Autocomplete, Select and MultiSelect all
  render the same label/helper/error, input well, and size + disabled/error state classes.
  `FlareInputControl` was renamed `FlareTextInput`.
- **Large CSS deduplication.** Shared `flare-input` / `flare-picker` / `flare-listbox` families back all
  the field and picker components; tabs and linktabs share one pill track; the DataGrid bars, nav icons
  and modal scrim were consolidated. `FlareButtonGroup` is now theme-agnostic via `ButtonGroupTokens`, the
  FAB adopts the shared `flare-btn` chrome, and hover state layers follow `--flare-state-hover-opacity`
  instead of per-component opacities.
- **Concrete theme names purged from the core** and roughly 100 remaining component literals promoted to
  themeable tokens, so the values that were previously hardcoded can now be retargeted by a theme.
- **ASCII-only source mandate completed.** Cyrillic comments were translated to English and stray UTF-8
  BOMs were stripped across the codebase.

### Fixed
- **A batch of accessibility and cross-theme bugs.** The `FlareBottomNav` Fluent pill regression,
  disabled-item keyboard safety, dialog ARIA naming, the layout drawer's modal semantics, and the
  password-field eye icon were all corrected.

## [0.0.10] - 2026-07-04

A quality and hardening release driven by a full component review against Flare's
theme-agnostic token mandate (Flare exposes tokens; themes own the values). It fixes a
batch of confirmed accessibility and cross-theme bugs and begins removing Material Design
opinion that had leaked into the core.

### Fixed
- **`FlareBottomNav` no longer renders a Material pill under FluentUI2.** The active-item
  indicator baked its own MD3 tokens with no theme override, so the bottom bar showed an
  MD3 pill even under Fluent (which flattens the shared nav indicator). Its indicator now
  defaults to the shared `--flare-nav-*` tokens, so a theme's nav override reaches it too.
- **Disabled items are keyboard-safe.** A disabled `FlareBottomNavItem` / `FlareLinkTab`
  kept a live `href`, stayed in the tab order and was activatable by keyboard. They now
  suppress the `href` and emit `aria-disabled="true"` + `tabindex="-1"`.
- **`FlareLinkTabs` is a navigation landmark, not a `role="tablist"`.** A tablist owning
  plain `<a>` links (no `role="tab"`, no keyboard contract) is invalid ARIA that a screen
  reader cannot map. It now renders a `<nav>` (with an optional `AriaLabel`) and relies on
  the anchors' existing `aria-current="page"`.
- **Header-less dialogs have an accessible name.** `FlareDialog` only rendered its title
  `<h2>` when `Title` was set but always pointed `aria-labelledby` at it, leaving a dangling
  reference (now a common case via the component-dialog API). `aria-labelledby` is emitted
  only when there is a title; a new `AriaLabel` parameter (surfaced through
  `DialogOptions.AriaLabel`) names header-less dialogs.
- **The temporary layout drawer is a proper modal.** An open `Temporary`/mobile-overlay
  `FlareLayoutDrawer` gained a focus trap, Escape-to-close, `role="dialog"` + `aria-modal`
  and body-scroll lock; a closed push drawer is now `inert` so its collapsed links leave the
  tab order instead of sitting focusable under `aria-hidden`.
- **`FlareCard` explicit `Elevation` no longer defeats the hover lift.** It set an inline
  `box-shadow` that outranked the `:hover` rule; the level is now applied through the
  `--flare-card-elevation` variable so a clickable card still lifts on hover.
- **`FlareAvatar` re-renders when only `FallbackContent` changes**, and
  **`FlarePasswordField` forwards `Class`/`Style`** to its inner field.

### Changed
- **The layout drawer no longer collides with the standalone `FlareDrawer` over
  `--flare-drawer-width`.** Its geometry tokens were renamed to `--flare-layout-drawer-width`
  / `--flare-layout-drawer-rail-width`.
- **`FlareColorPicker` chrome uses semantic color tokens** (`outline-variant` / `surface` /
  `outline`) instead of the mode-blind `#ccc` / `#fff` / `rgba(...)` literals, so it adapts
  to the active theme and light/dark mode.
- **Token records stop shipping hard theme literals where a scale exists:** Alert/Badge
  radius now reference the shape scale and the `Switch` thumb shadow references
  `--flare-elevation-1` (the same MD3 shadow, via the theme's elevation + shadow-color
  tokens). No visual change under the shipped themes.
- **~900 dead literal fallbacks were stripped from the component CSS** (e.g.
  `var(--flare-spacing-4, 0.5rem)` -> `var(--flare-spacing-4)`). Those scale tokens are
  always emitted, so the fallbacks were dead code that re-baked the Material values a second
  time; removing them has no visual effect.

## [0.0.9] - 2026-07-01

A bug-fix release. `FlarePasswordField` never propagated the typed value to a consumer's
`@bind-Value`, so it silently broke every login/registration form bound to it; this is fixed, and the
component now exposes the `FlareField` parameters most forms need.

### Fixed
- **`FlarePasswordField` two-way binding now works.** The inner field was bound with
  `@bind-Value="Value"`, which only assigned the component's local `Value` field and never invoked
  `FlarePasswordField`'s own `ValueChanged` - so a consumer's `<FlarePasswordField @bind-Value="model.Password" />`
  never received the typed value and `model.Password` stayed at its initial value. The inner change is
  now propagated to the component's `ValueChanged`, so `@bind-Value` behaves as expected.

### Added
- **`FlarePasswordField` typed pass-through parameters.** In addition to the existing ones, the
  component now surfaces `Immediate` (commit on every keystroke) and `DebounceInterval`, `Variant`
  (Filled/Outlined), `FullWidth`, `Margin`, and `For` (validation accessor), forwarded to the inner
  `FlareField` so a password field behaves like a text field. `Required` now emits the native
  `required` attribute on the input.
- Gallery: a **Live two-way binding** demo on the Password Field page that binds a `FlarePasswordField`
  to a field and echoes the bound value on every keystroke (the case that would have caught the bug).

## [0.0.8] - 2026-07-01

Migrating a real application (PlaylistShared) from MudBlazor to Flare surfaced a batch of small,
generally-useful API gaps in existing components. This release closes them. Every addition is purely
additive and backward-compatible.

### Added
- **`FlareIconButton`** - a dedicated icon-only button. A thin wrapper over `FlareButton` that renders
  an `Icon` (or custom `ChildContent`) as the button's leading icon with no label, so the square
  icon-only treatment applies automatically. Replaces the verbose
  `<FlareButton><LeadingIcon><FlareIcon/></LeadingIcon></FlareButton>` idiom. Defaults to the
  `Text` ("standard") variant and forwards `Variant`/`Size`/`Color`/`Shape`/`Disabled`/`Loading`/
  `Href`/`Target`/`AriaLabel`/`OnClick`.
- **`FlareCollapse`** - a standalone expand/collapse container for a single region (unlike
  `FlareAccordion`, which is a panel group). Driven by `@bind-Expanded`, or by an optional built-in
  toggle `Header` / `HeaderContent`. The region animates its height open/closed. New
  `flare-collapse*` classes and a Gallery page.
- **`FlareChip.Variant`** (new `ChipVariant`: `Outlined` (default) / `Filled` / `Elevated`). The
  existing `Elevated` boolean is now shorthand for `Variant="ChipVariant.Elevated"`. New
  `flare-chip--filled` / `flare-chip--outlined` classes.
- **`FlareAvatar.FallbackIcon`** (Material Symbols name, default `person`) and **`FallbackContent`**
  (`RenderFragment`) for the no-image/no-text case, replacing the previously hard-coded icon.
- **`FlareField.Error` / `FlareField.Invalid`** - force the invalid visual state (and `aria-invalid`)
  without requiring an `ErrorText` message. Inherited by `FlareTextField`.
- **`FlareField.FullWidth`** (default `true`; `false` sizes the field to its content) and
  **`FlareField.Margin`** (new `FieldMargin`: `None` / `Dense` / `Normal`), inherited by `FlareTextField`.
- **`FlareStack.StretchItems`** (every child shares the main axis equally) and **`StretchFirst`**
  (only the first child grows to fill the remaining space).
- **`FlareMenuItem.Target`** (for an external `Href`; `_blank` adds `rel="noopener noreferrer"`) and
  **`IconColor` / `LeadingIconColor`** to tint the leading icon.
- **`FlareToggleGroup.Size` / `Color` / `Disabled`** cascade to every child `FlareToggleButton`
  (set once on the group). `FlareToggleButton` gains a `Color` parameter that tints its selected state.
- **`FlareCard.Elevation`** (nullable `int`, 0-5 on the MD3 elevation scale, clamped) overrides the
  variant's shadow; `Elevation="0"` is flat.
- **`FlareSelect` declarative options** - populate a select with native
  `<option value="..">Label</option>` child markup as an alternative to the `Items` collection.
- **`ISnackbarService.Show(string, SnackbarOptions)`** - an options overload carrying per-message
  severity/timing/action plus a per-message `CssClass` and a `CloseAfterNavigation` flag (the snackbar
  is dismissed automatically on the next route change). New `SnackbarOptions` type; `SnackbarMessage`
  gains `CssClass` and `CloseAfterNavigation`.
- **`FlareLink.Typo`** - apply a `TypographyScale` to the link text (otherwise it inherits the
  surrounding typography).
- Gallery: new demos for each of the above (Chip variants, Avatar fallback, Card elevation, Stack
  stretch, Menu icon color & external links, Toggle group cascade, Field error state, Field width &
  margin, Link typography, Snackbar options, a "shown only in a band" `FlareHidden` example), a new
  Collapse page, and the Icon Button demos rebuilt on `FlareIconButton`.

### Notes
- `FlareHidden` already supported showing an element only within a breakpoint band via
  `Only` + `Invert`; this is now demonstrated on the Responsive page. `FlareSlider` already exposes a
  `Vertical` parameter, so no separate vertical-bar component was added.

## [0.0.7] - 2026-06-30

This release adds a **generic component-dialog service** - render any Blazor component as a modal and
await a typed result, instead of the inline `@bind-Visible` plumbing previously required - and makes
**`FlareStepper` able to drive wizards with bespoke navigation**: the active step can be controlled
and observed from outside the component, the built-in Back/Next buttons can be replaced wholesale with
custom controls, and individual steps can be marked skippable, so a wizard that previously had to be
hand-rolled in HTML (custom arrow buttons, wheel-scroll navigation) can be expressed with
`FlareStepper` directly. Existing steppers are unaffected.

### Added
- **`IDialogService.ShowAsync<TComponent>` / `Show<TComponent>`** - open any component as a modal
  dialog body and await its outcome. `ShowAsync` returns a `Task<DialogResult>`; `Show` returns a
  `DialogReference` whose `Result` can be awaited and which can also close the dialog from the caller
  side. The body component receives a cascaded `FlareDialogInstance` to close itself
  (`Dialog.Close(value)` / `Dialog.Cancel()`), and the dialog is rendered through the existing
  `FlareDialogProvider` (a `DynamicComponent` host) with the same visuals, sizing, scrim, focus-trap
  and Escape handling as `FlareDialog`.
- **`DialogParameters`** - a fluent bag (`Add(name, value)`) binding values to the body component's
  `[Parameter]`s; **`DialogResult`** (`Ok(payload)` / `Cancel()` with `Cancelled` and a typed
  `GetData<T>()`); and **`DialogOptions`** (`Size`, `CloseOnScrimClick`, `CloseOnEsc`, `Divider`).
- Gallery: a new **Component dialog** demo on the Dialog page (an edit-profile dialog that receives
  initial values and returns an edited model).
- **`FlareStepper.ActiveIndex` two-way binding** (`@bind-ActiveIndex`, backed by the new
  `ActiveIndex` parameter and `ActiveIndexChanged` callback). The component writes the new index out
  on every navigation and adopts an externally assigned value (e.g. from a consumer's own controls)
  on the next render, so the active step can be controlled and observed externally. An out-of-range
  value is clamped to the registered step count. (`ActiveIndex` was previously a read-only property;
  reading it still works.)
- **`FlareStepper.ActionContent`** (`RenderFragment<StepperContext>`) - optional navigation content
  rendered in place of the built-in Back/Next buttons, letting consumers render bespoke controls
  (custom icon buttons, wheel/keyboard navigation, ...). The new `StepperContext` exposes the active
  position (`ActiveIndex`, `Count`, `IsFirst`, `IsLast`, the current `Step`) plus the same navigation
  operations the built-in controls use (`NextAsync`, `BackAsync`, `GoToAsync`, `CanGoTo`), each of
  which still runs the `OnStepChanging` guard. When `ActionContent` is not supplied the built-in
  buttons render exactly as before.
- **`FlareStep.Skippable`** - allows forward navigation (a step-indicator click or `GoTo`) to jump
  past the step in a linear stepper without it being completed. In a linear stepper a forward jump is
  permitted only when every step skipped over is `Skippable`; the immediately next step is always
  reachable. No effect in a non-linear stepper, where every step is already reachable.
- Gallery: two new Stepper demos - **Custom navigation & wheel scroll** (arrow icon buttons plus
  mouse-wheel navigation via `ActionContent` and `@bind-ActiveIndex`) and **Bound index & skippable
  step** (external buttons driving the stepper through the binding, with a skippable optional step).

### Changed
- **`DialogSize` moved from the `Flare.Components` namespace to `Flare.Abstractions`** (it is now a
  shared dialog contract used by `DialogOptions`). Code that imports both namespaces (the usual setup)
  is unaffected; code that referenced `Flare.Components.DialogSize` by its full name should update the
  namespace. The existing `ConfirmAsync` / `AlertAsync` helpers are unchanged.

## [0.0.6] - 2026-06-30

This release reworks the **layout and navigation API** - a breaking change - and adds a large batch
of component features and accessibility improvements. The single-drawer `FlareLayout` is replaced by
a composition model where each `FlareLayoutDrawer` owns its own state, enabling multi-drawer
(two-pane) layouts.

### Added
- **`FlareLayoutDrawer` - a self-owned, composable layout drawer.** Each drawer owns its open state
  via `@bind-Open` and registers a grid track with the parent `FlareLayout`. New parameters: `Variant`
  (`Persistent` / `Mini` / `Temporary` / `Responsive` / `Permanent`), `Anchor` (`Left` / `Right`),
  `Width`, `RailWidth`, `HoverExpand`; plus `IsOpen`, `IsCollapsedRail`, `SetOpenAsync`, `ToggleAsync`.
  Compose two drawers for a two-pane (rail + section) layout. A collapsed `Mini` rail can hover- or
  focus-expand to full width as a floating overlay without reflowing the content. New
  `flare-layout-drawer--{persistent,mini,temporary,responsive,permanent,end,floating,hover-expand}`
  classes and a `--flare-layout-appbar-height` (64px) token.
- **`FlareNavMenu.Mode`** (new `NavMenuMode` enum: `Full`, `Rail`, `RailLabeled`). `RailLabeled`
  renders an MD3 navigation rail (icon with a stacked caption); `Mode` takes precedence over the
  `Rail` flag and the drawer-driven auto-rail. New `flare-nav-menu--rail-labeled` class.
- **`FlareDateRangePicker` inline calendar mode and date constraints.** A new `Mode`
  (`DateRangePickerMode.Fields`, default / `Calendar`): Calendar mode is a single inline range
  calendar - click the start day then the end day, with the days between highlighted and a live hover
  preview while choosing the end. New `Min` / `Max` / `IsDateDisabled` constraints apply in both modes.
  New `flare-daterangepicker__calendar` / `__day--start` / `__day--end` / `__day--in-range` classes.
- **`FlarePopover.Trigger`** (new `PopoverTrigger` enum: `Manual`, default / `Click`). `Click` toggles
  the popover from its anchor with no extra wiring. While open, the popover now traps `Tab` focus
  inside the panel and restores focus to the trigger on close.
- **`FlareStepper.OnStepChanging`** - an async navigation guard (`Func<StepperChange, Task<bool>>`)
  run before the active step changes on any Next/Back/click; return `false` to veto the move (e.g.
  per-step validation). The new `StepperChange` readonly record struct carries the `From`/`To` indices,
  so a handler can allow backward moves while validating forward ones.
- **`FlareAccordionPanel.OnBeforeToggle`** - an async guard (`Func<bool, Task<bool>>`) run with the
  proposed expanded state before a panel toggles; return `false` to block it (e.g. confirm before
  collapsing a panel with unsaved edits).
- **Relevance-ranked filtering on `FlareAutocomplete` and `FlareMultiSelect`** - new `Fuzzy` and
  `RankFunc` parameters. `Fuzzy=true` ranks matches best-first via the new scorer (so typing "lo"
  surfaces "London" above "Los Angeles"); `RankFunc((item, query) => score)` supplies a custom scorer
  (positive scores only, best-first). Both apply only when a query is present (and are ignored when a
  `SearchFunc` owns the ordering).
- **`FlareSearch`** - a new public static relevance-scoring utility. `Score(text, query)` returns a
  banded `0..1000` score (exact > prefix > word-start > substring > subsequence), and
  `Rank(items, score)` keeps positive scores ordered best-first - usable to build custom `RankFunc`
  delegates.
- **`FlareFormBuilder` two-way model binding** - a new `ModelChanged` callback enables `@bind-Model`,
  so resetting the form (which swaps in a fresh model instance) updates a bound parent field instead
  of being overwritten by a stale reference on the next render.
- **WCAG contrast tooling.** `FlareColorCustomizer` shows a live contrast preview for the selected
  primary color (an "Aa" sample of the auto on-color, the numeric ratio, and an AA/AAA/AA-Large/Fail
  badge), gated by the new `ShowContrast` parameter (default `true`). New
  `Flare.Theming.ColorMath.WcagLuminance(hex)` and `ColorMath.ContrastRatio(a, b)` helpers.
- **Gallery:** a Settings -> Navigation tab to choose a labeled vs icon-only collapsed rail (persisted
  via a new `RailLabelService`, restored before first paint); new demos for Autocomplete fuzzy ranking,
  the DateRangePicker inline calendar and built-in-plus-custom presets, the Stepper async guard, and
  the `FlareColorCustomizer` on the Color page. All new strings localized (EN + RU).

### Changed
- **Layout / navigation API redesigned (breaking).** `FlareLayout` is now a composition-only shell:
  place a `FlareLayoutAppBar`, one or more `FlareLayoutDrawer`, and a `FlareLayoutContent` as
  `ChildContent` instead of the old `<AppBar>` / `<Drawer>` / `<Content>` slots, and the layout no
  longer owns drawer state. `FlareLayoutContext` (now `sealed`) is rewritten from a single-drawer
  holder into a multi-drawer registry/coordinator (`Register`/`Unregister`, `GridTemplateColumns`,
  `PrimaryDrawer`, `TogglePrimaryAsync`, `AnyOverlayOpen`, `CloseOverlaysAsync`); the shell is one CSS
  grid driven by a published `--flare-layout-cols` variable. `FlareLayoutAppBar.DrawerToggle` now
  toggles the layout's primary drawer (the first non-temporary start drawer). See **Removed** for the
  dropped members; the Gallery and both samples were migrated to the new API.
- **`FlareMenu` keyboard focus and screen-reader support.** An open menu now focuses its panel (so the
  arrow / Home / End / Tab handler actually receives keys), starts the active item on the first enabled
  item, and exposes it via `aria-activedescendant` (each item now has a stable id). Previously the
  panel was never focused, so keyboard navigation did not start at all.
- **`FlareDateRangePicker.DefaultPresets`** is now a public static property (was a private field), so
  callers can keep the built-in quick-ranges and append their own:
  `Presets="[.. FlareDateRangePicker.DefaultPresets, .. myPresets]"`. It is rebuilt on each access so
  the localized labels follow the current culture.
- **Performance.** `IThemeService.Themes` / `Palettes` now return cached read-only snapshots (rebuilt
  only on registration or a dynamic-palette change) instead of allocating a fresh list per read, and
  `FlareComponentBase.BuildCssClass` has a fast path that returns the root class directly when there
  are no modifier classes and no user `Class` - cutting per-render allocations.

### Fixed
- **`FlareAccordion` two-way binding stays in sync** when a sibling auto-collapses in single-expand
  mode: the collapsed panel now raises `ExpandedChanged(false)` (and auto-collapse is skipped when it
  is already collapsed), so a parent bound via `@bind-Expanded` no longer desyncs.
- **`FlareListItem` clickable items are keyboard-operable** - a clickable item (`role="button"`,
  `tabindex="0"`) now activates on Enter and Space, satisfying WCAG 2.1.1.
- **`FlareDatePicker` arrow-key navigation skips disabled dates** (`Min` / `Max` / `IsDateDisabled`)
  instead of landing on them, and stops rather than looping when an entire range is disabled.
- **`FlareDateRangePicker` (Fields mode) can no longer produce a start later than the end** - the inner
  pickers' bounds are clamped to the linked value.
- **`FlareCarousel` autoplay honors a changed `AutoPlayIntervalMs`** at runtime (the timer is recreated
  when autoplay turns on or the interval changes).
- **`FlareDataTree` caches lazily loaded children** across collapse/expand, avoiding a redundant
  `ChildrenProvider` call on every re-expand.
- **`FlareAutocomplete` returns focus to the input** after the clear button is used.

### Security
- **`FlareRichTextEditor` restricts inserted link URLs to a safe scheme allowlist** (relative,
  fragment, `http(s)`, `mailto`, `tel`), blocking `javascript:` / `data:` / `vbscript:` links that
  would otherwise be stored XSS in the edited HTML; an unsafe or empty URL leaves the link input open
  for correction instead of inserting.
- **`FlareImage` sanitizes its composed inline style** (`AspectRatio` / `BorderRadius` / `Style`)
  through `CssValidator.StripDangerous`, consistent with the other style-injecting components.

### Removed
- **Breaking - `FlareLayout` slot and single-drawer API.** Removed the `AppBar`, `Drawer`, `Content`,
  `ContentClass`, `ContentStyle`, `ContentMaxWidth` and `ContentAlignment` slot parameters,
  `DrawerOpen` / `DrawerOpenChanged`, and `MiniRail`; and `FlareLayoutContext.DrawerOpen` / `MiniRail`
  / `RailCollapsed` / `ToggleDrawer`. Migrate to the composition API (`FlareLayoutDrawer` with
  `@bind-Open` + `Variant`).
- **Breaking - old layout CSS classes.** Removed `flare-layout--drawer-open`, `flare-layout__body`,
  `flare-layout__main`, `flare-layout--mini-rail` and the matching `Css.Classes.Layout.DrawerOpen` /
  `Body` / `Main` / `MiniRail` constants; the shell now uses `flare-layout--mobile` / `--scrim-open`
  and the `flare-layout-drawer--*` variant classes.

## [0.0.5] - 2026-06-28

### Added
- **`FlareNavMenu` framed layout** with new `Header` / `Footer` slots. Setting either slot pins that
  region while `ChildContent` scrolls between them, filling the menu's container height; the pinned
  regions hold ordinary nav items so they still collapse to icons in a mini-rail. New
  `flare-nav-menu--framed` / `__header` / `__scroll` / `__footer` / `__meta` CSS classes.
- **`IVersionCheckService.CurrentVersion`** - the version the app is currently running (in
  service-worker mode the first version read from the deployed assets manifest, otherwise the
  configured `CurrentVersion`), distinct from `LatestVersion`, which is only set once a newer build
  is detected.
- **Snackbar update-in-place**: a new `ISnackbarService.Show(SnackbarMessage)` overload that
  preserves the message `Id`, an `Update(SnackbarMessage)` method and `OnUpdate` event that replace
  a shown snackbar in place (keeping its position in the stack), and a `SnackbarMessage.ShowProgress`
  flag that renders an indeterminate progress bar below the message - e.g. morphing a "new version
  available" toast into an "updating..." one. New `flare-snackbar--with-progress` / `__progress`
  classes.

### Changed
- **Ribbon command heights aligned** (`Flare.Components.IDE`): icon-only, icon + label and dropdown
  commands now all stretch to the group height instead of floating at their intrinsic sizes; large
  commands stack the icon over the label via `.flare-btn__label`, and the dropdown caret no longer
  inherits the large icon size.
- **Gallery: IDE components split into their own pages** (Backstage, DocumentTabs, FormulaBar,
  MenuBar, PropertyGrid, QuickAccessToolbar, Ribbon, SheetTabs, StatusBar, ToolPanel, Toolbar) with
  focused per-component demos, replacing the single combined IDE page.
- **Gallery: new Settings page** consolidating the design-system / palette / mode theme switcher and
  the language toggle, reachable from the nav menu, which now also surfaces the running Gallery
  version.

### Fixed
- **A PWA on-demand update no longer lands back on the old version.** The service worker now calls
  `clients.claim()` on activate, and `flare-version-check.js` drives the pending worker through
  `skipWaiting` and reloads on the single resulting `controllerchange` instead of a fixed 10s timer -
  so the reload is always served by the new worker and never falls back onto the stale cache (the
  cause of the "dev"/previous version that previously needed a hard reload). The samples'
  `service-worker.published.js` adds the matching `clients.claim()`.
- **No stray focus ring on the page heading after navigation.** Blazor's `FocusOnNavigate` focuses
  the page heading (`tabindex="-1"`) after every navigation, which Chrome's `:focus-visible`
  heuristic painted a ring on even though it was not a keyboard interaction; the ring is now
  suppressed on focused `h1`-`h6[tabindex="-1"]` headings, while real interactive controls keep
  theirs.

## [0.0.4] - 2026-06-27

### Changed
- **Anti-FOUC splash is now revealed automatically by `FlareThemeProvider`** (new `ManageSplash`
  parameter, default `true`). The provider waits for the theme stylesheets (`load` event) and the
  document's web fonts (`document.fonts.ready`), then fades the bootstrap splash out after the first
  themed frame - so apps no longer flash unstyled content and no longer need to call
  `window.hideFlareSplash()` by hand. `IThemeJsService.EnsureStylesheetAsync` now resolves only once
  the stylesheet has loaded; new `WhenFontsReadyAsync` / `RevealAppAsync`. A safety timeout in
  `flare-bootstrap.js` (overridable via `data-splash-timeout`) reveals the page even without the
  provider.
- The Gallery and Legacy samples drop their hand-written `hideFlareSplash()` wiring; the splash is now
  revealed by `FlareThemeProvider` out of the box.

### Fixed
- **A PWA update no longer crashes the render when a stale service-worker cache serves a previous
  `flare-theme.js`.** Because `_content/.../js` modules load at a fingerprint-free URL (unlike the
  fingerprinted framework files), an updated build's C# could call `whenFontsReady`/`revealApp` on an
  older cached module and throw a `JSException` in `OnAfterRenderAsync`. `FlareThemeProvider` now
  catches it and falls back to the global `window.hideFlareSplash()`, so the app is never crashed or
  stranded during an update; the full fonts-ready + framed-fade path resumes once the new worker
  activates.

## [0.0.3] - 2026-06-27

### Added
- **Two new design systems**: **Material Design 3** (baseline, non-Expressive) and **Material Design 2**.
  Flare now ships 7 themes (MD3 Expressive, MD3, MD2, Fluent UI 2, Aero, Liquid Glass, Visual Studio 2026).
- **Dynamic Color palette** (`Palette.DynamicId`): an opt-in palette generated at runtime from the
  OS/browser accent color (Windows/macOS accent, Android Material You via the CSS `AccentColor`
  system color) through the *active theme's* generator, so it adapts to every theme. Enabled via
  `FlareOptions.UseDynamicPalette` / `DynamicPaletteFallbackSeed`; falls back to a seed where the
  accent is unavailable. New `IThemeService.ApplyDynamicPaletteAsync` / `IsDynamicPalette` and
  `IThemeJsService.GetAccentColorAsync`.

### Changed
- **Token model cleanup**: common component tokens that themes set through the `Extended` bag now
  have typed homes - new `NavTokens`, plus added `InputTokens` hover, `MenuTokens` group/island and
  `ProgressTokens` track/stop/wave fields. All themes set these via typed `DesignTokens` records;
  `Extended` is reserved for genuinely theme-specific keys.
- **Fluent UI 2** typography and motion aligned to the official Fluent 2 design tokens (Semibold
  heading ramp, real `fontSize`/`lineHeight`/duration values; emphasized easing = `curveEasyEase`).
- Solution folders split into `src/Core` and `src/Themes`.

### Fixed
- **MD3 Expressive** palette aligned to the updated spec: light-mode `on-*-container` roles now use
  tone 30 (were tone 10), in both the static palette and the tonal generator.
- **Visual Studio 2026** connected document tabs - the active tab now takes the editor surface color
  (was a lighter floating gray in dark mode).
- Gallery home "design systems" stat is now bound to the registered theme count (was hardcoded).

## [0.0.2] - 2026-06-27

### Architecture
- Rebuilt as a clean onion / ports-and-adapters stack with 5 rings - `Flare.Abstractions`
  (contracts + design-token model + CSS registry), `Flare.Theming` (engine), `Flare.Infrastructure`
  (JS-interop/storage/feedback adapters), `Flare.Components` (UI only) and `Flare.Blazor` (composition
  root). Dependencies point strictly inward; `Flare.Components` no longer ships service implementations,
  and the old `Flare.Core` grab-bag was retired. Namespaces realigned to the rings.

### Added
- **Multi-targeting**: the libraries are .NET 10-first but now also target **net8.0** and **net9.0**
  (per-TFM ASP.NET Core versions; no net10 regression - identical code).
- **`ITheme.Derive(...)`** to tweak a built-in theme by composition instead of subclassing.
- **Id constants** on every theme (`<Theme>.ThemeId`) and palette set (`<Palettes>.<Name>Id`) for
  string-free theme/palette switching.
- **`[CssVar]`** attribute linking every token value to its `--flare-*` name,
  and typed `Vars.Var(Css.Tokens.*)` token values instead of magic `var(--flare-*)` strings.

### Changed
- Compound components (Tree, Menu/SubMenu, FAB) standardised on a single typed cascading context.

### Fixed
- `FlareColorModeToggle` instances now stay in sync: the toggle reflects the live theme mode, so
  switching the mode anywhere updates every toggle.

## [0.0.1] - 2026-06-23

Initial public release of Flare - a production-ready Blazor component library for .NET 10.

### Components
- 100+ components across inputs, layout, navigation, data display, feedback, display and utilities,
  all inheriting `FlareComponentBase` with unified `Class`/`Style`/attribute forwarding.
- Inputs: Button, Input, TextArea, Checkbox, Switch, Radio/RadioGroup, Select, MultiSelect,
  Autocomplete, NumericField, Slider (single + range, sizes XS-XL, vertical, steps, value bubble),
  Rating, ColorPicker, TagInput, InputMask, PasswordInput, DatePicker, TimePicker, DateRangePicker,
  ToggleButton, ButtonGroup, SplitButton, FileUpload, FormBuilder/Form with `DataAnnotationsValidator`.
- Select & MultiSelect share a fully themed popover dropdown (rounded surface, elevation, grouping,
  keyboard navigation) via the shared `flare-listbox` styles, with an `ItemTemplate` for custom
  option markup.
- Layout: Stack, Grid/Col, Container, Hidden, Card, Paper, Divider, and the Layout/AppBar/Drawer set.
- Navigation: AppBar, NavMenu/NavGroup/NavLink (nested, auto-expanding), Tabs, Accordion, Breadcrumb,
  Pagination, Stepper, Drawer.
- Data display: DataGrid, Table, VirtualList, InfiniteScroll, TreeView, VirtualTree, List, Timeline,
  Chart (SVG line/bar/pie/donut, no dependency), Calendar, Carousel, Kanban, Transfer.
- Feedback: Dialog/DialogProvider, MessageBoxProvider, Alert, Snackbar, Progress, Skeleton, Tooltip,
  Overlay, EmptyState.
- Display: Typography (FlareText), Avatar/AvatarGroup, Badge, Chip/ChipGroup, Icon, Image, Link,
  Popover, Highlighter, ScrollTop.
- Utilities: Menu/MenuItem, SpeedDial, DropZone.
- Full XML documentation on every public type and `[Parameter]` for IntelliSense.

### Theming
- Runtime theme switching across three independent axes - design system, color palette, and
  light/dark/auto mode - with no page reload and no flash of unstyled content.
- Five design systems shipped as independent packages: Material Design 3 Expressive, Fluent UI 2,
  Aero, Liquid Glass, and Visual Studio 2026. The umbrella `Flare` package ships no theme of its own.
- 28 built-in palettes across the themes; each palette carries light + dark (and optional
  high-contrast) color schemes.
- Class-toggle delivery (default) swaps theme classes on `<html>`; CSS-variable injection available
  as a fallback (`ThemeDelivery`).
- Auto dark mode tracks `prefers-color-scheme`; a one-line bootstrap script applies the saved
  selection before first paint.
- Palette generation from a seed color (`Palette.FromColors`, `IThemeService.GeneratePalette`) using
  each design system's color rules (MD3 tonal / Fluent ramp).
- Runtime customization: `CustomizeColors`, `CustomizeDesign`, and per-token overrides; RTL and
  high-contrast support via CSS logical properties. `FlareThemeBuilder` and JSON theme serialization.

### Color API
- Unified `FlareColor` color parameter on every color-aware component: a semantic role
  (`FlareColor.Primary`) maps to a cached theme class, or any custom value
  (`FlareColor.Custom("#E91E63")`) emits sanitized inline tokens. Implicit conversion from `string`.

### DataGrid
- State-driven architecture (`DataGridState<T>` + `DataGridCommands` + single-pass pipeline + cache).
- Multi-sort, column resize/reorder, row reorder, row selection, type-aware inline editing, batch
  editing, and Excel-like cell selection (keyboard active cell, range selection, Ctrl+C/Ctrl+V).
- Type-aware columns (`ColumnDataType`, `Format`, alignment), per-column sort/filter strategies, and
  stable column identity used consistently for sort/filter/visibility/order/persistence.
- Filtering: auto filter row and Excel-style header filter menu (searchable distinct-value list),
  standalone AND/OR filter builder, named filter presets, debounced quick filter, and value-aware
  comparison for numbers/dates/times.
- Grouping with footer aggregates, column bands (nested), composite columns (banded / card),
  tree-grid, conditional row/cell formatting, virtualization, interactive column visibility.
- `IQueryable`/EF Core server-side translation (`DataGridQuery`) and exporters for
  CSV/TSV/JSON/Markdown/Excel (.xlsx)/PDF (dependency-free), with a pluggable `IDataGridExporter`.
- Keyboard navigation, ARIA grid roles, and localized (EN/RU) screen-reader announcements.

### Packages
- Core: `Flare.Core`, `Flare.Components`, `Flare` (umbrella, `AddFlare`/`AddFlareTheme`/`AddFlarePalette`).
- Themes: `Flare.Theme.MaterialDesign3Expressive`, `Flare.Theme.FluentUI2`, `Flare.Theme.Aero`,
  `Flare.Theme.LiquidGlass`, `Flare.Theme.VisualStudio`.
- Optional component families: `Flare.Components.Carousel`, `.Kanban`, `.Transfer`, `.QrCode`,
  `.RichTextEditor`, `.Media` (SignaturePad, VideoPlayer, FileUpload), `.IDE` (Ribbon, DocumentTabs,
  ToolPanel, Splitter, StatusBar, MenuBar).
- `Flare.Icons` (~10,700 Material Symbols paths, recommended to lazy-load in WASM apps).

### Services
- `IVersionCheckService` (`AddFlareVersionCheck`) - a headless service that polls for a newer app
  version on a configurable interval and raises `NewVersionAvailable`; the consumer decides how to
  surface it (e.g. a toast). Renders nothing itself. Built-in `UseServiceWorker` mode registers the
  service worker (`ServiceWorkerPath`), reads the deployed version from the Blazor PWA assets
  manifest, and applies a waiting update via `ApplyUpdateAsync` - so apps need no service-worker
  registration/update JS of their own. Or supply your own `CheckForLatestVersion` probe (e.g. a
  `version.json` poll) for the non-PWA case.

### Tooling & platform
- Targets .NET 10. Blazor Server, WebAssembly and SSR compatible; JS interop is prerender-guarded.
- No Bootstrap or third-party CSS - all styles use `var(--flare-*)` tokens.
- Interactive Gallery PWA with EN/RU switching, syntax-highlighted examples, and a live theme
  switcher; Docker-ready (`docker compose up --build`).
- NuGet packaging with SourceLink, symbol packages, and MinVer-derived versioning.
