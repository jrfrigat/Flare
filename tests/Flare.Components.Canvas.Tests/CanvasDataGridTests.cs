using System.Diagnostics.CodeAnalysis;
using Flare.Components.Canvas.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

/// <summary>
/// Behavior of the canvas data grid's .NET side: the data pipeline behind sorting and filtering, the
/// formatted window the renderer pulls, inline edit parsing and the clipboard copy. The renderer itself
/// is exercised by the browser suite; here the JS service is a recorder.
/// </summary>
public sealed class CanvasDataGridTests : FlareTestContext
{
    private readonly FakeCanvasJsService _js = new();
    private readonly FakeClipboard _clipboard = new();

    public CanvasDataGridTests()
    {
        Services.AddSingleton<ICanvasDataGridJsService>(_js);
        Services.AddSingleton<IFlareClipboard>(_clipboard);
    }

    private sealed class Row
    {
        public int Id { get; init; }
        public string Name { get; set; } = "";
        public decimal Amount { get; set; }
        public bool Active { get; set; }
        public DateOnly? When { get; set; }
        public string? Note { get; set; }
    }

    private sealed class FakeCanvasJsService : ICanvasDataGridJsService
    {
        public int AttachCalls;
        public int DetachCalls;
        public int RefreshCalls;
        public string[] Keys = [];
        public string[] Aligns = [];
        public double[] Widths = [];
        public bool[] Frozen = [];
        public bool[] Sortable = [];
        public bool[] Editable = [];
        public bool[] Selectable = [];
        public int[] SortColumns = [];
        public bool[] SortDescending = [];
        public int SortCalls;
        public int LastRowCount;
        public int LastRevision;
        public bool LastResetScroll;
        public int RowsCalls;

        public ValueTask AttachAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
            ElementReference host, DotNetObjectReference<T> dotNetRef, int rowCount, string sortUpPath, string sortDownPath,
            int rowOverscan) where T : class
        {
            AttachCalls++;
            return ValueTask.CompletedTask;
        }

        public ValueTask SetColumnsAsync(ElementReference host, string[] keys, string[] titles, double[] widths, string[] aligns,
            bool[] frozen, bool[] resizable, bool[] sortable, bool[] editable, bool[] selectable)
        {
            Keys = keys;
            Widths = widths;
            Aligns = aligns;
            Frozen = frozen;
            Sortable = sortable;
            Editable = editable;
            Selectable = selectable;
            return ValueTask.CompletedTask;
        }

        public ValueTask SetSortAsync(ElementReference host, int[] columns, bool[] descending)
        {
            SortColumns = columns;
            SortDescending = descending;
            SortCalls++;
            return ValueTask.CompletedTask;
        }

        public ValueTask SetRowsAsync(ElementReference host, int rowCount, int revision, bool resetScroll)
        {
            LastRowCount = rowCount;
            LastRevision = revision;
            LastResetScroll = resetScroll;
            RowsCalls++;
            return ValueTask.CompletedTask;
        }

        public ValueTask RefreshThemeAsync(ElementReference host)
        {
            RefreshCalls++;
            return ValueTask.CompletedTask;
        }

        public ValueTask DetachAsync(ElementReference host)
        {
            DetachCalls++;
            return ValueTask.CompletedTask;
        }
    }

    private sealed class FakeClipboard : IFlareClipboard
    {
        public string? Text;
        public string? Html;

        public ValueTask CopyAsync(string text)
        {
            Text = text;
            Html = null;
            return ValueTask.CompletedTask;
        }

        public ValueTask CopyHtmlAsync(string text, string html)
        {
            Text = text;
            Html = html;
            return ValueTask.CompletedTask;
        }

        public ValueTask<string> ReadAsync() => ValueTask.FromResult(string.Empty);
    }

    private static Row[] SampleRows() =>
    [
        new() { Id = 1, Name = "Alpha", Amount = 12.5m, Active = true, When = new DateOnly(2026, 1, 2), Note = null },
        new() { Id = 2, Name = "Beta", Amount = 3m, Active = false, When = null, Note = "n" },
        new() { Id = 3, Name = "Alpine", Amount = 100m, Active = true, When = new DateOnly(2026, 2, 3), Note = "x" },
    ];

    private static List<CanvasGridColumn<Row>> Columns() =>
    [
        new() { Id = "id", Title = "ID", Value = r => r.Id, Type = ColumnDataType.Number, Sortable = true, Resizable = true, ExcludeFromCellSelection = true },
        new() { Id = "name", Title = "Name", Value = r => r.Name, Sortable = true, Filterable = true, Editable = true, SetValue = (r, v) => r.Name = v is string s ? s : "" },
        new() { Id = "amount", Title = "Amount", Value = r => r.Amount, Type = ColumnDataType.Number, Format = "N2", Sortable = true, Editable = true, SetValue = (r, v) => r.Amount = v is decimal d ? d : 0m },
        new() { Id = "note", Title = "Note", Value = r => r.Note, NullText = "(null)", Editable = true, SetValue = (r, v) => r.Note = v is string s ? s : null },
    ];

    private static string[] NamesInWindow(FlareCanvasDataGrid<Row> grid)
    {
        var count = grid.RowCount;
        var cells = grid.RequestCanvasWindow(0, count, 1, 1).Result;
        return cells;
    }

    private static string[] IdsAndNames(FlareCanvasDataGrid<Row> grid)
    {
        var count = grid.RowCount;
        var ids = grid.RequestCanvasWindow(0, count, 0, 1).Result;
        var names = grid.RequestCanvasWindow(0, count, 1, 1).Result;
        var result = new string[count];
        for (var i = 0; i < count; i++) result[i] = ids[i] + ":" + names[i];
        return result;
    }

    private IRenderedComponent<FlareCanvasDataGrid<Row>> RenderGrid(
        Row[]? rows = null,
        List<CanvasGridColumn<Row>>? columns = null,
        Action<ComponentParameterCollectionBuilder<FlareCanvasDataGrid<Row>>>? configure = null)
    {
        return Render<FlareCanvasDataGrid<Row>>(parameters =>
        {
            parameters.Add(p => p.Items, rows ?? SampleRows());
            parameters.Add(p => p.Columns, columns ?? Columns());
            configure?.Invoke(parameters);
        });
    }

    [Fact]
    public void RendersGridMarkupProbeAndPushesColumnsAndRows()
    {
        var cut = RenderGrid();

        var scroller = cut.Find("[data-flare-cgd-scroller]");
        Assert.Equal("grid", scroller.GetAttribute("role"));
        Assert.Equal("3", scroller.GetAttribute("aria-rowcount"));
        Assert.Equal("4", scroller.GetAttribute("aria-colcount"));
        Assert.NotNull(cut.Find("[data-flare-cgd-canvas]"));
        Assert.NotNull(cut.Find("[data-flare-cgd-probe]"));
        Assert.Equal(1, _js.AttachCalls);
        Assert.Equal(["id", "name", "amount", "note"], _js.Keys);
        Assert.Equal(["end", "start", "end", "start"], _js.Aligns);
        Assert.Equal(3, _js.LastRowCount);
        Assert.True(_js.RefreshCalls > 0);
    }

    [Fact]
    public void FrozenColumnsAreLaidOutFirst()
    {
        var columns = Columns();
        columns[1] = new CanvasGridColumn<Row>
        {
            Id = "name", Title = "Name", Value = r => r.Name, Sortable = true, Filterable = true, Frozen = true,
        };
        RenderGrid(columns: columns);

        Assert.Equal(["name", "id", "amount", "note"], _js.Keys);
        Assert.Equal([true, false, false, false], _js.Frozen);
    }

    [Fact]
    public void FilterRowRendersOnlyForFilterableColumns()
    {
        var cut = RenderGrid();

        var cells = cut.FindAll(".flare-canvas-grid__filter-cell");
        Assert.Single(cells);
        Assert.Equal("1", cells[0].GetAttribute("data-flare-cgd-col"));
    }

    [Fact]
    public async Task HeaderSortCyclesAscendingDescendingUnsorted()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        Assert.Equal([new DataGridSort("name", SortDirection.Ascending)], grid.ActiveSorts);
        Assert.Equal(["Alpha", "Alpine", "Beta"], NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        Assert.Equal([new DataGridSort("name", SortDirection.Descending)], grid.ActiveSorts);
        Assert.Equal(["Beta", "Alpine", "Alpha"], NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        Assert.Empty(grid.ActiveSorts);
        Assert.Equal(["Alpha", "Beta", "Alpine"], NamesInWindow(grid));
        Assert.True(_js.SortCalls >= 3);
    }

    [Fact]
    public async Task AdditiveSortAddsFlipsAndRemovesASecondaryColumn()
    {
        var rows = new[]
        {
            new Row { Id = 1, Name = "Alpha", Amount = 1m },
            new Row { Id = 3, Name = "Alpha", Amount = 2m },
            new Row { Id = 2, Name = "Beta", Amount = 3m },
        };
        var cut = RenderGrid(rows: rows);
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        await cut.InvokeAsync(() => grid.OnCanvasSort(0, true));
        Assert.Equal([new DataGridSort("name", SortDirection.Ascending), new DataGridSort("id", SortDirection.Ascending)], grid.ActiveSorts);
        Assert.Equal(["1:Alpha", "3:Alpha", "2:Beta"], IdsAndNames(grid));

        await cut.InvokeAsync(() => grid.OnCanvasSort(0, true));
        Assert.Equal([new DataGridSort("name", SortDirection.Ascending), new DataGridSort("id", SortDirection.Descending)], grid.ActiveSorts);
        Assert.Equal(["3:Alpha", "1:Alpha", "2:Beta"], IdsAndNames(grid));

        await cut.InvokeAsync(() => grid.OnCanvasSort(0, true));
        Assert.Equal([new DataGridSort("name", SortDirection.Ascending)], grid.ActiveSorts);
    }

    [Fact]
    public async Task FilteringNarrowsRowsRaisesChangedAndClearingRestores()
    {
        var changes = new List<IReadOnlyList<DataGridFilter>>();
        var cut = RenderGrid(configure: p => p.Add(g => g.OnFilterChanged, EventCallback.Factory.Create<IReadOnlyList<DataGridFilter>>(this, list => changes.Add(list))));
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnFilterInputAsync(1, "al"));
        Assert.Equal(2, grid.RowCount);
        Assert.Equal(["Alpha", "Alpine"], NamesInWindow(grid));
        var filter = Assert.Single(Assert.Single(changes));
        Assert.Equal("name", filter.Key);
        Assert.Equal(FilterOperator.Contains, filter.Operator);
        Assert.Equal("al", filter.Value);

        await cut.InvokeAsync(() => grid.OnFilterInputAsync(1, ""));
        Assert.Equal(3, grid.RowCount);
        Assert.Empty(Assert.Single(changes, list => list.Count == 0));
    }

    [Fact]
    public async Task WindowFormatsValuesHonorsNullTextAndClampsOutOfRange()
    {
        var cut = RenderGrid();
        var cells = await cut.Instance.RequestCanvasWindow(0, 4, 0, 4);

        Assert.Equal(16, cells.Length);
        Assert.Equal("12.50", cells[2]);
        Assert.Equal("(null)", cells[3]);
        Assert.Equal("3.00", cells[6]);
        Assert.Equal("n", cells[7]);
        Assert.All(cells.Skip(12), value => Assert.Equal(string.Empty, value));
    }

    [Fact]
    public async Task EditParsesWritesThroughSetterAndRaisesEvent()
    {
        var edits = new List<CanvasGridCellEdit<Row>>();
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
            p.Add(g => g.OnCellEdited, EventCallback.Factory.Create<CanvasGridCellEdit<Row>>(this, edit => edits.Add(edit))));
        var grid = cut.Instance;

        Assert.Equal("12.5", await grid.BeginCanvasEdit(0, 2));
        Assert.Equal("99.25", await grid.CommitCanvasEdit(0, 2, "99.25"));
        Assert.Equal(99.25m, rows[0].Amount);

        var edit = Assert.Single(edits);
        Assert.Same(rows[0], edit.Item);
        Assert.Equal("amount", edit.Column.Key);
        Assert.Equal(12.5m, edit.OldValue);
        Assert.Equal(99.25m, edit.NewValue);
    }

    [Fact]
    public async Task EditRejectsUnparseableTextAndKeepsValue()
    {
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows);
        var grid = cut.Instance;

        Assert.Null(await grid.CommitCanvasEdit(0, 2, "not a number"));
        Assert.Equal(12.5m, rows[0].Amount);
        Assert.Null(await grid.CommitCanvasEdit(0, 0, "7"));
    }

    [Fact]
    public async Task EditHandlesStringsNullsAndBooleans()
    {
        var rows = SampleRows();
        var columns = Columns();
        columns.Add(new CanvasGridColumn<Row>
        {
            Id = "active", Title = "Active", Value = r => r.Active, Type = ColumnDataType.Boolean, Editable = true,
            SetValue = (r, v) => r.Active = v is bool b && b,
        });
        var cut = RenderGrid(rows: rows, columns: columns);
        var grid = cut.Instance;

        Assert.Equal(string.Empty, await grid.BeginCanvasEdit(0, 3));
        Assert.Equal("hello", await grid.CommitCanvasEdit(0, 3, "hello"));
        Assert.Equal("hello", rows[0].Note);

        Assert.Equal("true", await grid.BeginCanvasEdit(0, 4));
        Assert.Equal("false", await grid.CommitCanvasEdit(0, 4, "0"));
        Assert.False(rows[0].Active);
        Assert.Null(await grid.CommitCanvasEdit(0, 4, "maybe"));
    }

    [Fact]
    public async Task CopyWritesTsvAndHtmlSkippingExcludedColumns()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;

        await grid.OnCanvasCopy(0, 0, 1, 2, false);
        Assert.Equal("Alpha\t12.50\nBeta\t3.00", _clipboard.Text);
        Assert.Contains("<table><tbody><tr><td>Alpha</td><td>12.50</td></tr><tr><td>Beta</td><td>3.00</td></tr></tbody></table>", _clipboard.Html);

        await grid.OnCanvasCopy(0, 0, 1, 2, true);
        Assert.Equal("Name\tAmount\nAlpha\t12.50\nBeta\t3.00", _clipboard.Text);
        Assert.Contains("<th scope=\"col\">Name</th><th scope=\"col\">Amount</th>", _clipboard.Html);
    }

    [Fact]
    public async Task RowClickRaisesTheItemInDisplayOrder()
    {
        var clicked = new List<Row>();
        var cut = RenderGrid(configure: p => p.Add(g => g.RowClick, EventCallback.Factory.Create<Row>(this, row => clicked.Add(row))));
        var grid = cut.Instance;

        await grid.OnCanvasRowClick(1);
        Assert.Equal(2, Assert.Single(clicked).Id);

        clicked.Clear();
        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        await grid.OnCanvasRowClick(0);
        Assert.Equal("Alpha", Assert.Single(clicked).Name);
    }

    [Fact]
    public void EmptyItemsShowEmptyStateAndZeroRows()
    {
        var cut = RenderGrid(rows: [], configure: p => p.Add(g => g.EmptyStateContent,
            (RenderFragment)(builder => builder.AddContent(0, "No rows"))));

        Assert.Equal("0", cut.Find("[data-flare-cgd-scroller]").GetAttribute("aria-rowcount"));
        Assert.Contains("No rows", cut.Markup);
    }
}
