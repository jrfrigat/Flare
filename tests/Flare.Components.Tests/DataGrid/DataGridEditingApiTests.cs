using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Tests;

/// <summary>
/// The public editing API and the default cell paste: a host button can start inline or batch editing,
/// and Ctrl+V writes through writable row members unless OnPaste replaces it.
/// </summary>
public class DataGridEditingApiTests : FlareTestContext
{
    private sealed class Row
    {
        public Row(string name, int score) { Name = name; Score = score; }
        public string Name { get; set; }
        public int Score { get; set; }
    }

    private static readonly Row[] _items = [new("Alice", 10), new("Bob", 20), new("Carol", 30)];

    private static RenderFragment Cols() => inner =>
    {
        inner.OpenComponent<FlareColumn<Row>>(10);
        inner.AddAttribute(11, "Title", "Name");
        inner.AddAttribute(12, "Field", (Func<Row, object?>)(r => r.Name));
        inner.AddAttribute(13, "Editable", true);
        inner.CloseComponent();
        inner.OpenComponent<FlareColumn<Row>>(20);
        inner.AddAttribute(21, "Title", "Score");
        inner.AddAttribute(22, "Field", (Func<Row, object?>)(r => r.Score));
        inner.AddAttribute(23, "Type", ColumnDataType.Number);
        inner.AddAttribute(24, "Editable", true);
        inner.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(
        DataGridEditMode mode = DataGridEditMode.Inline,
        HashSet<Row>? selected = null,
        RenderFragment? toolbar = null,
        EventCallback<IReadOnlyDictionary<Row, IReadOnlyDictionary<string, string>>> batchSave = default)
        => Render<FlareDataGrid<Row>>(p =>
        {
            p.Add(x => x.Items, _items);
            p.Add(x => x.Columns, Cols());
            p.Add(x => x.EditMode, mode);
            p.Add(x => x.SelectionMode, SelectionMode.Multiple);
            if (selected is not null) p.Add(x => x.SelectedItems, selected);
            if (toolbar is not null) p.Add(x => x.ToolbarContent, toolbar);
            if (batchSave.HasDelegate) p.Add(x => x.OnBatchSave, batchSave);
        });

    [Fact]
    public async Task BeginEditSelected_StartsInlineEditingTheSelectedRow()
    {
        var cut = RenderGrid(selected: [_items[0]]);

        await cut.InvokeAsync(() => cut.Instance.BeginEditSelectedAsync());

        Assert.Single(cut.FindAll($"tr.{Css.Classes.DataGrid.RowEditing}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.EditInput} input"));
    }

    [Fact]
    public async Task BeginBatchEdit_RendersEverySelectedRowWithEditors()
    {
        var cut = RenderGrid(DataGridEditMode.Batch, selected: [_items[0], _items[1]]);

        await cut.InvokeAsync(() => cut.Instance.BeginEditSelectedAsync());

        Assert.Equal(2, cut.FindAll($"tr.{Css.Classes.DataGrid.RowEditing}").Count);
        Assert.Equal(4, cut.FindAll($".{Css.Classes.DataGrid.EditInput} input").Count); // Name + Score per row
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Toolbar} button")); // batch save/cancel
    }

    [Fact]
    public async Task BatchSave_ReportsEditedValues()
    {
        IReadOnlyDictionary<Row, IReadOnlyDictionary<string, string>>? saved = null;
        var cut = RenderGrid(DataGridEditMode.Batch, selected: [_items[0]],
            batchSave: EventCallback.Factory.Create<IReadOnlyDictionary<Row, IReadOnlyDictionary<string, string>>>(
                this, d => saved = d));

        await cut.InvokeAsync(() => cut.Instance.BeginBatchEditAsync([_items[0]]));

        var nameInput = cut.Find($".{Css.Classes.DataGrid.EditInput} input");
        nameInput.Input("Alicia");

        // Save is the filled button of the batch actions row.
        cut.FindAll($".{Css.Classes.DataGrid.Toolbar} button")[^1].Click();

        Assert.NotNull(saved);
        Assert.True(saved!.TryGetValue(_items[0], out var values));
        Assert.Equal("Alicia", values!["Name"]);
    }

    [Fact]
    public void DefaultPaste_WritesWritableRowMembers()
    {
        Services.AddSingleton<IFlareClipboard>(new FakeClipboard("Pasted\t42"));
        var source = new[] { new Row("Alice", 10), new Row("Bob", 20) };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, source)
            .Add(x => x.Columns, Cols())
            .Add(x => x.CellSelection, true));

        var table = cut.Find("table");
        table.KeyDown(new KeyboardEventArgs { Key = "ArrowRight" }); // focus the first cell
        table.KeyDown(new KeyboardEventArgs { Key = "v", CtrlKey = true });

        Assert.Equal("Pasted", source[0].Name);
        Assert.Equal(42, source[0].Score);
        Assert.Contains("Pasted", cut.Find("tbody").TextContent);
        Assert.Contains("42", cut.Find("tbody").TextContent);
    }

    [Fact]
    public void OnPaste_ReplacesTheDefault()
    {
        Services.AddSingleton<IFlareClipboard>(new FakeClipboard("Ignored"));
        DataGridPaste<Row>? paste = null;
        var source = new[] { new Row("Alice", 10) };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, source)
            .Add(x => x.Columns, Cols())
            .Add(x => x.CellSelection, true)
            .Add(x => x.OnPaste, EventCallback.Factory.Create<DataGridPaste<Row>>(this, p => paste = p)));

        var table = cut.Find("table");
        table.KeyDown(new KeyboardEventArgs { Key = "ArrowRight" });
        table.KeyDown(new KeyboardEventArgs { Key = "v", CtrlKey = true });

        Assert.NotNull(paste);
        Assert.Equal("Ignored", paste!.Cells[0].Value);
        Assert.Equal("Alice", source[0].Name); // the default did not run
    }

    private sealed class FakeClipboard(string text) : IFlareClipboard
    {
        public ValueTask CopyAsync(string text) => ValueTask.CompletedTask;
        public ValueTask<string> ReadAsync() => ValueTask.FromResult(text);
    }
}
