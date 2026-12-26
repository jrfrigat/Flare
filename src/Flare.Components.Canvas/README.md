# Flare.Components.Canvas

Canvas data grid for the [Flare](https://github.com/jrfrigat/Flare) Blazor component library. Add-on
package that extends `Flare.Components` with a flat table whose visible cells are drawn on a single
canvas for very large data sets.

```sh
dotnet add package Flare.Components.Canvas
```

Reference `Flare.Components`, a `Flare.Theme.*` package and this package. Link both stylesheets and
register the package services next to `AddFlare()`:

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
                     Columns="_columns"
                     Height="480px"
                     Dense="true"
                     Striped="true"
                     Hoverable="true"
                     Bordered="true"
                     AriaLabel="Orders" />

@code {
    private List<CanvasGridColumn<OrderRow>> _columns =
    [
        new() { Id = "id", Title = "#", Value = r => r.Id, Type = ColumnDataType.Number, Width = 56, Frozen = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Customer", Value = r => r.Name, Sortable = true, Filterable = true, Resizable = true, Editable = true, Width = 200, SetValue = (r, v) => r.Name = v is string s ? s : r.Name },
        new() { Id = "total", Title = "Total", Value = r => r.Total, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Width = 110 },
    ];
}
```

## What it does

- Row and column virtualization: the renderer asks .NET for the visible slice only and draws the
  visible cells on canvas; the DOM keeps native scrollbars, the filter fields and one overlay editor.
- Sorting (click a sortable header; Shift adds a column to the stack), per-column filtering (a text,
  number or date field under the header), column resizing (drag the header edge), inline editing
  (double-click, Enter or F2; one overlay input; Enter/Tab commit, Escape cancels) and cell-range
  selection with Ctrl+C copying as tab-separated text and an HTML table.
- The look comes from the active theme, not from the renderer: a hidden probe wears the real
  `FlareDataGrid` classes and modifiers, and the canvas paints the computed styles of that probe.
  Every `--flare-datagrid-*`, table and semantic token the DOM grid reads styles it too, including
  theme switches and user token overrides.
- Keyboard navigation (arrows, Page Up/Down, Home/End, Ctrl+A, Ctrl+C) and an `aria-activedescendant`
  cell mirror keep the grid reachable without a pointer.

## First-version limits

- Flat tables only: no cell or header templates, grouping, column bands, tree rows, detail rows,
  pinned rows, aggregates, stacked presentation, column reordering or export.
- Rows are single-line at the theme's row height; wrapped text is not measured.
- Copied cells contain the text of the displayed values; Boolean values are displayed as their
  formatted text rather than a checkbox icon.
- The editor is one text input positioned over the cell. Numbers and dates parse by the column value
  type in the current or invariant culture; empty text becomes null for non-string values.
- Layout is left-to-right; RTL is not supported yet.
- The scroll extent is a real element height, so the browser's maximum element height caps the
  reachable rows (hundreds of thousands at the dense row height).
- The grid is drawn on the client after the first render; static SSR output is the empty shell.

Repository & docs: https://github.com/jrfrigat/Flare  -  MIT licensed.
