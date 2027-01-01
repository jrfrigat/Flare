# Flare.Components.Canvas

Canvas data grid for the [Flare](https://github.com/jrfrigat/Flare) Blazor component library. Add-on
package that extends `Flare.Components` with a flat table whose visible cells are drawn on a single
canvas for very large data sets. Its parameters, column flags, filter and edit modes and callbacks
follow the names of `FlareDataGrid`, so a grid moves over by changing columns from markup to data.

```sh
dotnet add package Flare.Components.Canvas
```

Reference `Flare.Blazor` (which brings `Flare.Components` and the `AddFlare` DI entry point), a
`Flare.Theme.*` package and this package. Link both stylesheets and register the package services next
to `AddFlare()`:

```html
<link rel="stylesheet" href="_content/Flare.Components/css/flare-components.css" />
<link rel="stylesheet" href="_content/Flare.Components.Canvas/css/canvas-datagrid.css" />
```

```csharp
builder.Services.AddFlare(o => o.DefaultTheme = new MaterialDesign3ExpressiveTheme());
builder.Services.AddFlareCanvas();
```

```razor
<FlareCanvasDataGrid TItem="OrderRow"
                     Items="_rows"
                     ColumnDefinitions="_columns"
                     Height="480px"
                     Dense="true"
                     Striped="true"
                     Hoverable="true"
                     Bordered="true"
                     CellSelection="true"
                     FilterMode="DataGridFilterMode.Menu"
                     EditMode="DataGridEditMode.Cell"
                     TableAriaLabel="Orders" />

@code {
    private List<CanvasGridColumn<OrderRow>> _columns =
    [
        new() { Id = "id", Title = "#", Value = r => r.Id, Type = ColumnDataType.Number, Width = "56px", Frozen = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Customer", Value = r => r.Name, Sortable = true, Filterable = true, Resizable = true, Editable = true, Width = "200px", SetValue = (r, v) => r.Name = v is string s ? s : r.Name },
        new() { Id = "total", Title = "Total", Value = r => r.Total, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Width = "110px" },
    ];
}
```

## What it does

- Row and column virtualization: the renderer asks .NET for the visible slice only and draws the
  visible cells on canvas; the DOM keeps native scrollbars, the filter editors or header menu
  triggers, the typed editors of an edited cell or row, and one overlay per drawn cell's affordance.
- Sorting (click a sortable header; Shift adds a column to the stack; `SortByAsync`), filtering with
  the simple filter row (text, number, date and select editors) or the header menu
  (`FilterMode="DataGridFilterMode.Menu"`, reusing the shared filter popup with value checklist,
  operators and range), quick filters (`QuickFilter` and `ApplyQuickFilter`), column resizing (drag
  the header edge) and Excel-like cell-range selection (`CellSelection`, off by default like the
  DOM grid): click-drag and Shift+Click, Shift+Arrow/Home/End, Escape to clear, Ctrl+A to select all,
  Ctrl+C to copy tab-separated text and an HTML table, Ctrl+Shift+C to include column titles, and
  Ctrl+V to paste (through `OnPaste` or the columns' `SetValue` / writable members). `SelectAllCells`
  and `CopyCellRangeAsync` drive the same behavior from code. Boolean columns draw check-box icons
  (filled primary and outlined, from the theme's boolean-cell tokens) and edit with a checkbox.
- Row selection (`SelectionMode`, `SelectedItems` / `SelectedItemsChanged`): Single toggles the
  clicked row; Multiple draws a leading pinned checkbox column with a tri-state select-all header
  and toggles rows on click, checkbox, Space, Ctrl+A (with cell selection off) and Escape to clear;
  selected rows use the theme's selected layer. `SetRowSelectedAsync`, `SetSelectionAsync`,
  `SelectAllAsync`, `ClearSelectionAsync` and `BeginEditSelectedAsync` drive selection and batch
  editing of selected rows from code.
- Shared DataGrid context and companion controls: `Context` / `ActiveContext` bind the grid to the
  same `DataGridContext<TItem>` the DOM grid uses, and `ToolbarContent` / `FooterContent` cascade it,
  so `DataGridExport`, `DataGridColumnPicker`, `FlareDataGridPager`, `FlareDataGridQuickFilter`,
  `DataGridFilterBuilder` and `FlareDataGridFilterPresets` work inside the canvas grid or anywhere on
  the page through `Context`.
- Cell click, semantic cell states and typed headers: `OnCellClick` delivers the same
  `DataGridCellClick<TItem>` payload as the DOM grid (item, column key and title, row and column
  index, click count and modifiers); `CanvasGridColumn.CellState` paints a cell muted (null) or
  disabled (read-only) from theme tokens; `Subtitle` adds a second header line and `HeaderDisabled`
  dims a header. `CanvasGridColumn.IndexedValue` receives the displayed row index (counting across
  pages), so a row-number column stays correct under sorting, filtering and paging.
- Column visibility, order, paging, export and persistence: `HiddenColumns` / `ColumnOrder` and
  `ToggleColumnAsync`, `SetColumnVisibleAsync`, `SetColumnOrderAsync`, `MoveColumnAsync` (with header
  dragging when `ReorderableColumns` is set), `PageSize`, `RowsPerPageOptions`, `GoToPageAsync`,
  `SetPageSizeAsync`, `GetExportData`, and `PersistStateKey` with the same
  `DataGridPersistedState` shape the DOM grid writes, so one key can be shared across both engines.
- Layout supports leading and trailing frozen columns (`Frozen`, `FrozenRight`). `Width` accepts
  pixels (`"180px"` or a bare number), `rem`, `em`, `ch`, percent of the grid width (`"20%"`) and
  viewport units (`vw`/`vh`), resolved against the theme's fonts and the grid's viewport.
- Editing with Flare's typed editors: `EditMode="DataGridEditMode.Cell"` edits one cell at a time
  (double-click, Enter, F2 or a printable character; Enter/Tab commit and move, Escape cancels, blur
  commits), `Inline` edits a whole row from its first double-click with a floating save/cancel
  toolbar, and `Batch` adds double-clicked rows to a batch saved or cancelled together in the toolbar.
  Columns marked `Editable` enable inline row editing even without `EditMode`, like the DOM grid.
  `SetValue` writes the parsed value back to the row; `OnCellSaved`/`OnCellCancelled`,
  `OnRowSaved`/`OnRowCancelled`, `OnBatchSave`/`OnBatchCancel` and `GetEditValues()` mirror the DOM
  grid's callbacks, and `BeginEditAsync`, `BeginBatchEditAsync`, `SaveBatchEditAsync`,
  `CancelBatchEditAsync` drive editing from code. While an overlay editor is open the canvas leaves
  its cell's old content masked and keeps the theme background underneath (inline and batch rows
  also take the DOM grid's editing-row tint), so a transparent or translucent editor never shows the
  old value through. Scrolling clips the open editor to the visible body and frozen-column band, so
  it keeps focus and the typed value instead of committing; scrolling back restores it.
- The look comes from the active theme, not from the renderer: a hidden probe wears the real
  `FlareDataGrid` classes and modifiers, and the canvas paints the computed styles of that probe.
  Every `--flare-datagrid-*`, table and semantic token the DOM grid reads styles it too, including
  theme switches and user token overrides. The overlay editors and filter menu are Flare components,
  so they are styled by the same tokens.
- Keyboard navigation (arrows, Page Up/Down, Home/End, Ctrl+A, Ctrl+C, Space to toggle a row,
  Escape to clear) and an `aria-activedescendant` cell mirror keep the grid reachable without a
  pointer.

## Differences from FlareDataGrid

- Columns are data (`CanvasGridColumn<TItem>`): there are no cell, header or editor templates, and
  `Width` takes the supported CSS lengths above rather than arbitrary expressions (`calc()`, `minmax()`).
  The second header line is plain text (`Subtitle`), and per-cell emphasis uses the semantic
  `CanvasGridCellState` (muted, disabled) rather than CSS classes or inline styles.
- No server providers, grouping, column bands, tree rows, detail rows, pinned rows, aggregates or
  stacked presentation; quick-filter text and the advanced filter tree are not part of the persisted
  state (the same as the DOM grid).
- The Multiple selection checkbox column stays pinned to the leading edge while scrolling columns
  move beneath it; the DOM grid's selection column scrolls with the columns. Row selection marks
  rows on canvas only, so there is no per-row `aria-selected` attribute in the DOM.
- Clipboard paste writes through `SetValue` or a writable public member named by the column key, or
  raises `OnPaste`; there is no undo history.
- Rows are single-line at the theme's row height; wrapped text is not measured.
- Editing parses values by the column's value type in the current or invariant culture; empty text
  becomes null for nullable and string values. In row and batch modes, `SetValue` writes parsed
  values before the callback and the callback still receives the edited text through
  `GetEditValues()` or the batch snapshot.
- Layout is left-to-right; RTL is not supported yet.
- The scroll extent is a real element height, so the browser's maximum element height caps the
  reachable rows (hundreds of thousands at the dense row height).
- The grid is drawn on the client after the first render; static SSR output is the empty shell.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
