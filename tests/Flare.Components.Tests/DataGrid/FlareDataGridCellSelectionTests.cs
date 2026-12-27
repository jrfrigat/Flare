using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

public class FlareDataGridCellSelectionTests : FlareTestContext
{
    private sealed class CapturingClipboard : IFlareClipboard
    {
        public string? Text;
        public string? Html;
        public string ReadText = string.Empty;
        public ValueTask CopyAsync(string text) { Text = text; Html = null; return default; }
        public ValueTask CopyHtmlAsync(string text, string html) { Text = text; Html = html; return default; }
        public ValueTask<string> ReadAsync() => new(ReadText);
    }

    private record Row(string Name, int A, int B);
    private static readonly Row[] _rows = [new("r1", 1, 2), new("r2", 3, 4), new("r3", 5, 6)];

    private static RenderFragment Cols() => inner =>
    {
        var s = 0;
        foreach (var (title, get) in new (string, Func<Row, object?>)[]
            { ("Name", r => r.Name), ("A", r => r.A), ("B", r => r.B) })
        {
            inner.OpenComponent<FlareColumn<Row>>(s++);
            inner.AddAttribute(s++, "Title", title);
            inner.AddAttribute(s++, "Field", get);
            inner.CloseComponent();
        }
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(CapturingClipboard? clip = null)
    {
        if (clip is not null) Services.AddScoped<IFlareClipboard>(_ => clip);
        return Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows.AsEnumerable())
            .Add(x => x.CellSelection, true)
            .Add(x => x.Columns, Cols()));
    }

    private static void Key(IRenderedComponent<FlareDataGrid<Row>> cut, string key, bool shift = false)
        => cut.Find($".{Css.Classes.DataGrid.Table}").KeyDown(new KeyboardEventArgs { Key = key, ShiftKey = shift });

    [Fact]
    public void ShiftArrow_ExtendsRange_HighlightsCells()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown");                 // init active cell (0,0)
        Key(cut, "ArrowRight", shift: true);   // extend to (0,1)
        Key(cut, "ArrowDown", shift: true);    // extend to (1,1) -> 2x2 block

        // 4 body cells in the 2x2 block are highlighted.
        Assert.Equal(4, cut.FindAll($"td.{Css.Classes.DataGrid.CellRange}").Count);
    }

    [Fact]
    public void CellRange_IsExposedThroughAriaSelected()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown");                 // (0,0)
        Key(cut, "ArrowRight", shift: true);   // (0,0)-(0,1)
        Key(cut, "ArrowDown", shift: true);    // (0,0)-(1,1)

        Assert.Equal(4, cut.FindAll("td[aria-selected='true']").Count);
        Assert.Equal(5, cut.FindAll("td[aria-selected='false']").Count);
        // Row selection keeps its own semantics: no row is selected in SelectionMode.None.
        Assert.Empty(cut.FindAll("tr[aria-selected]"));
    }

    [Fact]
    public void Escape_ClearsTheCellRange()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown");
        Key(cut, "ArrowRight", shift: true);

        Key(cut, "Escape");

        Assert.Empty(cut.FindAll($"td.{Css.Classes.DataGrid.CellRange}"));
        Assert.Empty(cut.FindAll("td[aria-selected='true']"));
        Assert.Equal(9, cut.FindAll("td[aria-selected='false']").Count);
    }

    [Fact]
    public async Task CtrlC_CopiesRangeAsTsvAndHtmlWithoutHeaders()
    {
        var clip = new CapturingClipboard();
        var cut = RenderGrid(clip);
        Key(cut, "ArrowDown");                 // (0,0)
        Key(cut, "ArrowRight", shift: true);   // -> (0,1): columns Name, A
        Key(cut, "ArrowDown", shift: true);    // -> (1,1): rows r1, r2
        await cut.Instance.HandleGridShortcutAsync("KeyC", false);

        Assert.Equal("r1\t1\nr2\t3", clip.Text);
        Assert.Equal("<table><tbody><tr><td>r1</td><td>1</td></tr><tr><td>r2</td><td>3</td></tr></tbody></table>", clip.Html);
    }

    [Fact]
    public async Task CtrlShiftC_CopiesReversedRangeWithHeaders()
    {
        var clip = new CapturingClipboard();
        var cut = RenderGrid(clip);
        Key(cut, "ArrowDown");
        Key(cut, "ArrowDown");
        Key(cut, "End");
        Key(cut, "ArrowUp", shift: true);
        Key(cut, "ArrowLeft", shift: true);

        await cut.Instance.HandleGridShortcutAsync("KeyC", true);

        Assert.Equal("A\tB\n1\t2\n3\t4", clip.Text);
        Assert.Equal("<table><thead><tr><th scope=\"col\">A</th><th scope=\"col\">B</th></tr></thead>" +
            "<tbody><tr><td>1</td><td>2</td></tr><tr><td>3</td><td>4</td></tr></tbody></table>", clip.Html);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SelectAll_UsesFilteredPagesAndVisibleColumnOrder(bool virtualize)
    {
        var clip = new CapturingClipboard();
        Services.AddSingleton<IFlareClipboard>(clip);
        DataGridColumn<Row>[] columns =
        [
            new() { Id = "row", Title = "#", Value = row => row.A, ExcludeFromCellSelection = true },
            new() { Id = "name", Title = "Data", Value = row => row.Name },
            new() { Id = "b", Title = "Data", Value = row => row.B },
            new() { Id = "secret", Title = "Hidden", Value = row => row.A },
        ];
        var selectedRows = new HashSet<Row> { _rows[1] };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PageSize, 1)
            .Add(x => x.Virtual, virtualize)
            .Add(x => x.QuickFilter, (Func<Row, bool>)(row => row.A != 3))
            .Add(x => x.CellSelection, true)
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectedItems, selectedRows)
            .Add(x => x.ColumnDefinitions, columns)
            .Add(x => x.HiddenColumns, ["secret"])
            .Add(x => x.ColumnOrder, ["row", "b", "name"]));

        await cut.Instance.HandleGridShortcutAsync("KeyA", false);
        await cut.InvokeAsync(() => Assert.True(cut.Instance.SelectAllCells()));
        Assert.Empty(cut.FindAll($"td.{Css.Classes.DataGrid.CellActive}"));
        Assert.Equal(2, cut.FindAll("td[aria-selected='true']").Count);
        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(1));
        Assert.Equal(2, cut.FindAll("td[aria-selected='true']").Count);
        await cut.Instance.HandleGridShortcutAsync("KeyC", true);

        Assert.Equal("Data\tData\n2\tr1\n6\tr3", clip.Text);
        Assert.Equal("<table><thead><tr><th scope=\"col\">Data</th><th scope=\"col\">Data</th></tr></thead>" +
            "<tbody><tr><td>2</td><td>r1</td></tr><tr><td>6</td><td>r3</td></tr></tbody></table>", clip.Html);
        Assert.Equal(_rows[1], Assert.Single(selectedRows));

        Key(cut, "Escape");
        Assert.Empty(cut.FindAll("td[aria-selected='true']"));
    }

    [Fact]
    public async Task CopySingleCell_PreservesDisplayTextAndSeparators()
    {
        var clip = new CapturingClipboard();
        Services.AddSingleton<IFlareClipboard>(clip);
        var value = "\u0442\u0435\u0441\u0442\t<img src=x>\r\n&\"'";
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, [new Row(value, 0, 0)])
            .Add(x => x.CellSelection, true)
            .Add(x => x.ColumnDefinitions, [new DataGridColumn<Row> { Title = "<Name>", Value = row => row.Name }]));
        Assert.False(await cut.Instance.CopyCellRangeAsync());
        Key(cut, "ArrowDown");
        Assert.True(await cut.Instance.CopyCellRangeAsync());
        Assert.Equal(value, clip.Text);
        Assert.True(await cut.Instance.CopyCellRangeAsync(true));
        Assert.Equal("<Name>\n" + value, clip.Text);
        Assert.Equal("<table><thead><tr><th scope=\"col\">&lt;Name&gt;</th></tr></thead><tbody>" +
            "<tr><td>\u0442\u0435\u0441\u0442&#9;&lt;img src=x&gt;<br>&amp;&quot;&#39;</td></tr></tbody></table>", clip.Html);
    }

    [Fact]
    public async Task HtmlOverBudget_StillCopiesCompletePlainText()
    {
        var clip = new CapturingClipboard();
        Services.AddSingleton<IFlareClipboard>(clip);
        var value = new string('<', 2_000_001);
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, [new Row(value, 0, 0)])
            .Add(x => x.CellSelection, true)
            .Add(x => x.Columns, Cols()));
        Key(cut, "ArrowDown");

        Assert.True(await cut.Instance.CopyCellRangeAsync());
        Assert.Null(clip.Html);
        Assert.Equal(value, clip.Text);
    }

    [Fact]
    public async Task OversizeCopy_LeavesClipboardUnchanged()
    {
        var clip = new CapturingClipboard { Text = "previous" };
        Services.AddSingleton<IFlareClipboard>(clip);
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, [new Row(new string('a', 4_000_001), 0, 0)])
            .Add(x => x.CellSelection, true)
            .Add(x => x.Columns, Cols()));
        Key(cut, "ArrowDown");

        Assert.False(await cut.Instance.CopyCellRangeAsync());
        Assert.Equal("previous", clip.Text);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SelectAll_WithProvider_DoesNotFetchRows(bool virtualize)
    {
        var clip = new CapturingClipboard();
        Services.AddSingleton<IFlareClipboard>(clip);
        var calls = 0;
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.ItemsProvider, _ =>
            {
                calls++;
                return Task.FromResult(new DataGridResult<Row>(_rows, 100));
            })
            .Add(x => x.Virtual, virtualize)
            .Add(x => x.CellSelection, true)
            .Add(x => x.Columns, Cols()));
        var before = calls;
        await cut.InvokeAsync(() => Assert.Equal(!virtualize, cut.Instance.SelectAllCells()));
        Assert.Equal(!virtualize, await cut.Instance.CopyCellRangeAsync());
        Assert.Equal(before, calls);
        Assert.Equal(virtualize ? null : "r1\t1\t2\nr2\t3\t4\nr3\t5\t6", clip.Text);
    }

    [Fact]
    public void PlainArrow_CollapsesRange()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown");                 // (0,0)
        Key(cut, "ArrowRight", shift: true);   // range (0,0)-(0,1)
        Key(cut, "ArrowDown");                 // plain move collapses to single cell (1,1)

        Assert.Single(cut.FindAll($"td.{Css.Classes.DataGrid.CellRange}"));
    }

    [Fact]
    public async Task MouseDrag_SelectsRectangularRange()
    {
        var cut = RenderGrid();
        await cut.InvokeAsync(() => cut.Instance.CommitCellRangeSelectionAsync(0, 0, 1, 1, shift: false));

        Assert.Equal(4, cut.FindAll($"td.{Css.Classes.DataGrid.CellRange}").Count); // 2x2 block
        Assert.Single(cut.FindAll($"td.{Css.Classes.DataGrid.CellActive}"));
        Assert.Equal(4, cut.FindAll("td[aria-selected='true']").Count);
    }

    [Fact]
    public void CellSelection_UsesDelegatedMouseHandlersInsteadOfPerCellHandlers()
    {
        var cut = RenderGrid();
        Assert.All(cut.FindAll("td[role='gridcell']"), td =>
        {
            Assert.False(td.HasAttribute("blazor:onmousedown"));
            Assert.False(td.HasAttribute("blazor:onmouseenter"));
        });
        Assert.False(cut.Find($".{Css.Classes.DataGrid.Table}").HasAttribute("blazor:onmouseup"));
        Assert.False(cut.Find($".{Css.Classes.DataGrid.Table}").HasAttribute("blazor:onmouseleave"));
    }

    [Fact]
    public async Task MouseDrag_WithExcludedColumn_StaysOnSelectableCells()
    {
        DataGridColumn<Row>[] columns =
        [
            new() { Id = "row", Title = "#", Value = row => row.A, ExcludeFromCellSelection = true },
            new() { Id = "name", Title = "Name", Value = row => row.Name },
            new() { Id = "b", Title = "B", Value = row => row.B },
        ];
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows.AsEnumerable())
            .Add(x => x.CellSelection, true)
            .Add(x => x.ColumnDefinitions, columns));

        var excluded = cut.FindAll("td[data-flare-no-select='true']");
        Assert.Equal(3, excluded.Count);
        Assert.Equal("1", excluded[0].TextContent);
        await cut.InvokeAsync(() => cut.Instance.CommitCellRangeSelectionAsync(0, 1, 1, 2, shift: false));
        Assert.Equal(4, cut.FindAll("td[aria-selected='true']").Count);
        Assert.All(cut.FindAll("td[data-flare-no-select='true']"), td => Assert.False(td.HasAttribute("aria-selected")));

        // An excluded index is rejected outright (the JS never sends one; the boundary still validates).
        await cut.InvokeAsync(() => cut.Instance.CommitCellRangeSelectionAsync(0, 0, 1, 2, shift: false));
        Assert.Equal(4, cut.FindAll("td[aria-selected='true']").Count);
    }

    [Fact]
    public async Task CtrlV_PastesTsv_AndRaisesOnPaste()
    {
        var clip = new CapturingClipboard { ReadText = "x\ty\nz\tw" };
        Services.AddScoped<IFlareClipboard>(_ => clip);
        DataGridPaste<Row>? received = null;
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows.AsEnumerable())
            .Add(x => x.CellSelection, true)
            .Add(x => x.OnPaste, EventCallback.Factory.Create<DataGridPaste<Row>>(this, dp => received = dp))
            .Add(x => x.Columns, Cols()));

        cut.Find($".{Css.Classes.DataGrid.Table}").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" }); // active cell (0,0)
        await cut.Instance.HandleGridShortcutAsync("KeyV", false);

        Assert.NotNull(received);
        Assert.Equal(4, received!.Cells.Count);
        // Pasted block maps onto Name (col 0) and A (col 1) of rows r1, r2.
        Assert.Contains(received.Cells, c => c.ColumnKey == "Name" && c.Value == "x");
        Assert.Contains(received.Cells, c => c.ColumnKey == "A" && c.Value == "y");
        Assert.Contains(received.Cells, c => c.ColumnKey == "A" && c.Value == "w");
    }
}
