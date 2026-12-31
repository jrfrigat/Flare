using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Tests;

/// <summary>
/// The opt-in row-header slot: a leading th scope=row outside the data columns, carrying the
/// logical visual index through virtualization, paging, sorting, filtering, grouping and providers,
/// and staying out of cell selection, clipboard copy and export.
/// </summary>
public class FlareDataGridRowHeaderTests : FlareTestContext
{
    private sealed record Row(string Name, int Score, string Team);

    private static readonly Row[] _rows =
    [
        new("Charlie", 30, "A"),
        new("Alice", 10, "B"),
        new("Bob", 20, "A"),
    ];

    private sealed class CapturingClipboard : IFlareClipboard
    {
        public string? Text;
        public string? Html;
        public ValueTask CopyAsync(string text) { Text = text; Html = null; return default; }
        public ValueTask CopyHtmlAsync(string text, string html) { Text = text; Html = html; return default; }
        public ValueTask<string> ReadAsync() => new(string.Empty);
    }

    private static RenderFragment Cols(bool sortable = false, bool filterable = false, string? width = null) => inner =>
    {
        var s = 0;
        inner.OpenComponent<FlareColumn<Row>>(s++);
        inner.AddAttribute(s++, "Title", "Name");
        inner.AddAttribute(s++, "Field", (Func<Row, object?>)(r => r.Name));
        if (sortable) inner.AddAttribute(s++, "Sortable", true);
        if (filterable) inner.AddAttribute(s++, "Filterable", true);
        if (width is not null) inner.AddAttribute(s++, "Width", width);
        inner.CloseComponent();

        inner.OpenComponent<FlareColumn<Row>>(s++);
        inner.AddAttribute(s++, "Title", "Score");
        inner.AddAttribute(s++, "Field", (Func<Row, object?>)(r => r.Score));
        if (width is not null) inner.AddAttribute(s++, "Width", width);
        inner.CloseComponent();
    };

    private static RenderFragment<DataGridRowHeader<Row>> Probe() => ctx => b =>
    {
        b.OpenElement(0, "span");
        b.AddAttribute(1, "class", "row-header-probe");
        b.AddAttribute(2, "data-index", ctx.Index);
        b.AddAttribute(3, "data-ordinal", ctx.Ordinal);
        b.AddContent(4, ctx.Item.Name);
        b.CloseElement();
    };

    private static string[] HeaderOrdinals(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.FindAll($"tbody th[scope=row] span.row-header-probe")
            .Select(e => e.GetAttribute("data-ordinal")!)
            .ToArray();

    private static string[] HeaderItems(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.FindAll($"tbody th[scope=row] span.row-header-probe")
            .Select(e => e.TextContent)
            .ToArray();

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(
        Action<ComponentParameterCollectionBuilder<FlareDataGrid<Row>>>? extra = null,
        IEnumerable<Row>? items = null,
        bool withHeader = true,
        bool sortable = false,
        bool filterable = false,
        string? width = null,
        RenderFragment? columns = null)
        => Render<FlareDataGrid<Row>>(p =>
        {
            p.Add(x => x.Items, (items ?? _rows).AsEnumerable());
            p.Add(x => x.Columns, columns ?? Cols(sortable, filterable, width));
            if (withHeader)
            {
                p.Add(x => x.RowHeaderTemplate, Probe());
                p.Add(x => x.RowHeaderTitle, "#");
            }
            extra?.Invoke(p);
        });

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void RowHeader_RendersOneSemanticHeaderPerRow(int count)
    {
        var cut = RenderGrid(items: _rows.Take(count));

        var headers = cut.FindAll("thead th[scope=col]");
        Assert.Equal(3, int.Parse(cut.Find("table").GetAttribute("aria-colcount")!));
        Assert.Contains(headers, h => h.ClassList.Contains(Css.Classes.DataGrid.RowHeader));
        Assert.Equal("columnheader", headers.First(h => h.ClassList.Contains(Css.Classes.DataGrid.RowHeader)).GetAttribute("role"));

        var cells = cut.FindAll("tbody th[scope=row]");
        Assert.Equal(count, cells.Count);
        Assert.All(cells, c =>
        {
            Assert.Equal("rowheader", c.GetAttribute("role"));
            Assert.Contains(Css.Classes.DataGrid.RowHeader, c.ClassList);
            Assert.Null(c.GetAttribute("aria-selected"));
        });
        Assert.Equal(Enumerable.Range(1, count).Select(n => n.ToString()).ToArray(), HeaderOrdinals(cut));
        Assert.Equal(Enumerable.Range(0, count).Select(n => n.ToString()).ToArray(),
            cells.Select(c => c.QuerySelector(".row-header-probe")!.GetAttribute("data-index")!).ToArray());

        if (count == 0)
        {
            var empty = cut.Find("tbody td." + Css.Classes.DataGrid.Empty);
            Assert.Equal("3", empty.GetAttribute("colspan"));
        }
    }

    [Fact]
    public void WithoutTemplate_NoRowHeaderColumnIsRendered()
    {
        var cut = RenderGrid(withHeader: false);

        Assert.Empty(cut.FindAll("th[scope=row]"));
        Assert.Empty(cut.FindAll("." + Css.Classes.DataGrid.RowHeader));
        Assert.Equal("2", cut.Find("table").GetAttribute("aria-colcount"));
    }

    [Fact]
    public void SortAndFilter_RenumberTheCurrentView()
    {
        var cut = RenderGrid(sortable: true, filterable: true);
        Assert.Equal(["1", "2", "3"], HeaderOrdinals(cut));

        // Sorting reorders the rows and keeps one-based ordinals from 1.
        var nameHeader = cut.FindAll("thead th").First(th => th.TextContent.Contains("Name"));
        nameHeader.Click();
        Assert.Equal(["Alice", "Bob", "Charlie"], HeaderItems(cut));
        Assert.Equal(["1", "2", "3"], HeaderOrdinals(cut));

        // Filtering narrows the view and renumbers it again from 1.
        cut.Find($".{Css.Classes.DataGrid.FilterRow} .{Css.Classes.Input.Control}").Input("i");
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(["Alice", "Charlie"], HeaderItems(cut));
            Assert.Equal(["1", "2"], HeaderOrdinals(cut));
        });
    }

    [Fact]
    public async Task Paging_ContinuesOrdinalsAcrossPages()
    {
        var items = Enumerable.Range(1, 5).Select(i => new Row($"R{i}", i, "T")).ToArray();
        var cut = RenderGrid(extra: p => p.Add(x => x.PageSize, 2), items: items);

        Assert.Equal(["1", "2"], HeaderOrdinals(cut));
        Assert.Equal(["R1", "R2"], HeaderItems(cut));

        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(1));
        Assert.Equal(["3", "4"], HeaderOrdinals(cut));
        Assert.Equal(["R3", "R4"], HeaderItems(cut));

        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(2));
        Assert.Equal(["5"], HeaderOrdinals(cut));
        Assert.Equal(["R5"], HeaderItems(cut));
    }

    [Fact]
    public async Task ProviderPaging_UsesThePageOffset()
    {
        var items = Enumerable.Range(1, 5).Select(i => new Row($"P{i}", i, "T")).ToArray();
        Task<DataGridResult<Row>> Provider(DataGridRequest request) =>
            Task.FromResult(new DataGridResult<Row>(
                items.Skip(request.Page * request.PageSize).Take(request.PageSize), items.Length));

        var cut = RenderGrid(extra: p =>
        {
            p.Add(x => x.ItemsProvider, (Func<DataGridRequest, Task<DataGridResult<Row>>>)Provider);
            p.Add(x => x.PageSize, 2);
        });

        cut.WaitForAssertion(() => Assert.Equal(["1", "2"], HeaderOrdinals(cut)));
        Assert.Equal(["P1", "P2"], HeaderItems(cut));

        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(1));
        cut.WaitForAssertion(() => Assert.Equal(["3", "4"], HeaderOrdinals(cut)));
        Assert.Equal(["P3", "P4"], HeaderItems(cut));
    }

    [Fact]
    public async Task InfiniteScroll_NumbersLoadedRowsWhenRemoteTotalIsUnknown()
    {
        var items = Enumerable.Range(1, 5).Select(i => new Row($"I{i}", i, "T")).ToArray();
        Task<DataGridResult<Row>> Provider(DataGridRequest request) =>
            Task.FromResult(new DataGridResult<Row>(
                items.Skip(request.Page * request.PageSize).Take(request.PageSize), 0));

        var cut = RenderGrid(extra: p =>
        {
            p.Add(x => x.ItemsProvider, (Func<DataGridRequest, Task<DataGridResult<Row>>>)Provider);
            p.Add(x => x.InfiniteScroll, true);
            p.Add(x => x.PageSize, 2);
        });

        cut.WaitForAssertion(() => Assert.Equal(["1", "2"], HeaderOrdinals(cut)));
        await cut.InvokeAsync(() => cut.Instance.TriggerLoad());
        cut.WaitForAssertion(() => Assert.Equal(["1", "2", "3", "4"], HeaderOrdinals(cut)));
        await cut.InvokeAsync(() => cut.Instance.TriggerLoad());
        cut.WaitForAssertion(() => Assert.Equal(["1", "2", "3", "4", "5"], HeaderOrdinals(cut)));
    }

    [Fact]
    public void DenseAndRegular_KeepTheRowHeaderSemanticCell()
    {
        var regular = RenderGrid();
        Assert.DoesNotContain(Css.Classes.DataGrid.Dense, regular.Find("table").ClassList);
        Assert.Equal(3, regular.FindAll("tbody th[scope=row]").Count);

        var dense = RenderGrid(extra: p => p.Add(x => x.Dense, true));
        Assert.True(dense.Find($".{Css.Classes.DataGrid.Root}").ClassList.Contains(Css.Classes.DataGrid.Dense));
        Assert.Equal(["1", "2", "3"], HeaderOrdinals(dense));
    }

    [Fact]
    public async Task CellSelectionAndClipboard_ExcludeTheRowHeader()
    {
        var clip = new CapturingClipboard();
        Services.AddScoped<IFlareClipboard>(_ => clip);
        var cut = RenderGrid(extra: p => p.Add(x => x.CellSelection, true));

        // Data cells keep their gridcell roles and column indices; row headers are not gridcells.
        Assert.Equal(6, cut.FindAll("td[role=gridcell]").Count);
        Assert.Empty(cut.FindAll("th[role=gridcell]"));

        await cut.InvokeAsync(() => Assert.True(cut.Instance.SelectAllCells()));
        await cut.InvokeAsync(() => cut.Instance.CopyCellRangeAsync(includeHeaders: true));

        Assert.Equal("Name\tScore\nCharlie\t30\nAlice\t10\nBob\t20", clip.Text);
        Assert.DoesNotContain("row-header", clip.Html);
        Assert.DoesNotContain("Charlie", clip.Html!.Split("<tbody>")[0]);
    }

    [Fact]
    public void Export_ExcludesTheRowHeader()
    {
        var cut = RenderGrid();
        var data = cut.Instance.GetExportData("rows");

        Assert.Equal(["Name", "Score"], data.Columns.Select(c => c.Title).ToArray());
        Assert.Equal(3, data.Rows.Count);
    }

    [Fact]
    public void DetailSelectionFilterPinnedAndAggregates_KeepTheColumnsAligned()
    {
        RenderFragment<Row> detail = row => b => b.AddContent(0, row.Name + " detail");
        var pinned = new[] { new Row("Top", 99, "P") };
        var aggregates = new[] { new AggregateDefinition<Row> { ColumnTitle = "Score", Type = AggregateType.Sum } };
        var cut = RenderGrid(
            filterable: true,
            extra: p =>
            {
                p.Add(x => x.RowDetailTemplate, detail);
                p.Add(x => x.SelectionMode, SelectionMode.Multiple);
                p.Add(x => x.PinnedTopRows, pinned);
                p.Add(x => x.PinnedBottomRows, pinned);
                p.Add(x => x.Aggregates, aggregates);
            });

        // Total columns: row header + detail toggle + selection + two data columns.
        Assert.Equal("5", cut.Find("table").GetAttribute("aria-colcount"));
        Assert.Equal(5, cut.Find("thead tr").Children.Length);
        Assert.True(cut.Find("thead tr").Children[0].ClassList.Contains(Css.Classes.DataGrid.RowHeader));
        Assert.Equal(5, cut.Find($".{Css.Classes.DataGrid.FilterRow}").Children.Length);
        Assert.True(cut.FindAll("thead tr")[1].Children[0].ClassList.Contains(Css.Classes.DataGrid.FilterTh));

        var rows = cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}");
        Assert.Equal(3, rows.Count);
        Assert.All(rows, r => Assert.Equal("row", r.Children[0].GetAttribute("scope")));
        Assert.All(rows, r => Assert.Equal(5, r.Children.Length));

        cut.Find($".{Css.Classes.DataGrid.DetailBtn}").Click();
        var detailRow = cut.Find($"tr.{Css.Classes.DataGrid.DetailRow}");
        Assert.Equal("5", detailRow.QuerySelector("td")!.GetAttribute("colspan"));

        var pinnedRows = cut.FindAll($"tr.{Css.Classes.DataGrid.PinnedRow}");
        Assert.NotEmpty(pinnedRows);
        Assert.All(pinnedRows, r => Assert.Contains(Css.Classes.DataGrid.RowHeader, r.Children[0].ClassList));
        Assert.All(pinnedRows, r => Assert.Equal(5, r.Children.Length));

        var aggregateRow = cut.Find($"tr.{Css.Classes.DataGrid.AggregateRow}");
        Assert.Contains(Css.Classes.DataGrid.RowHeader, aggregateRow.Children[0].ClassList);
        Assert.Equal(5, aggregateRow.Children.Length);
    }

    [Fact]
    public void FrozenRowHeader_StacksBeforeFrozenDataColumns()
    {
        RenderFragment columns = b =>
        {
            b.OpenComponent<FlareColumn<Row>>(0);
            b.AddAttribute(1, "Title", "Name");
            b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
            b.AddAttribute(3, "Frozen", true);
            b.CloseComponent();
        };
        var cut = RenderGrid(columns: columns, extra: p => p.Add(x => x.RowHeaderFrozen, true));

        var table = cut.Find("table");
        Assert.Contains(Css.Classes.DataGrid.TableScrollX, table.ClassList);
        var header = cut.Find("thead tr").Children[0];
        Assert.Contains(Css.Classes.DataGrid.RowHeader, header.ClassList);
        Assert.Contains(Css.Classes.DataGrid.ThFrozen, header.ClassList);
        var nameHeader = cut.Find("thead tr").Children[1];
        Assert.Contains(Css.Classes.DataGrid.ThFrozen, nameHeader.ClassList);
        var bodyHeader = cut.Find("tbody tr").Children[0];
        Assert.Contains(Css.Classes.DataGrid.RowHeader, bodyHeader.ClassList);
        Assert.Contains(Css.Classes.DataGrid.TdFrozen, bodyHeader.ClassList);
    }

    [Fact]
    public void NonFrozenRowHeader_IsNotSticky()
    {
        var cut = RenderGrid();

        Assert.DoesNotContain(Css.Classes.DataGrid.ThFrozen, cut.Find("thead tr").Children[0].ClassList);
        Assert.DoesNotContain(Css.Classes.DataGrid.TdFrozen, cut.Find("tbody tr").Children[0].ClassList);
        Assert.DoesNotContain(Css.Classes.DataGrid.TableScrollX, cut.Find("table").ClassList);
    }

    [Fact]
    public void RowHeaderWidth_JoinsTheExactTableWidth()
    {
        var withWidth = RenderGrid(width: "80px",
            extra: p => p.Add(x => x.RowHeaderWidth, "48px"));
        var table = withWidth.Find("table");
        Assert.Contains(Css.Classes.DataGrid.TableWidthsExact, table.ClassList);
        Assert.Equal("width:calc(48px + 80px + 80px)", table.GetAttribute("style"));

        // Without an explicit width the automatic row header column cannot sum to an exact width.
        var withoutWidth = RenderGrid(width: "80px");
        Assert.DoesNotContain(Css.Classes.DataGrid.TableWidthsExact, withoutWidth.Find("table").ClassList);
    }

    [Fact]
    public void GroupedGrid_NumbersDataRowsOnlyAndCollapsesCleanly()
    {
        RenderFragment grouping = b =>
        {
            b.OpenComponent<DataGridGroup<Row>>(0);
            b.AddAttribute(1, "Key", "Team");
            b.AddAttribute(2, "Selector", (Func<Row, object?>)(r => r.Team));
            b.CloseComponent();
        };
        var cut = RenderGrid(extra: p => p.Add(x => x.Grouping, grouping));

        Assert.Equal(2, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.GroupHeader}").Count);
        Assert.Equal(3, cut.FindAll("tbody th[scope=row]").Count);
        Assert.Equal(["1", "2", "3"], HeaderOrdinals(cut));

        // Collapsing a group hides its rows; the remaining visible rows are renumbered.
        cut.Find($"button.{Css.Classes.DataGrid.GroupToggle}").Click();
        Assert.Equal(["1"], HeaderOrdinals(cut));
        Assert.Equal(["Alice"], HeaderItems(cut));
    }
}
