using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

public class FlareDataGridCellEditTests : FlareTestContext
{
    private sealed class Row(string name, int score, string locked)
    {
        public string Name { get; } = name;
        public int Score { get; } = score;
        public string Locked { get; } = locked;
    }

    private static readonly Row[] _rows =
    [
        new("Alice", 10, "a"),
        new("Bob", 20, "b"),
        new("Carol", 30, "c"),
    ];

    private static RenderFragment Cols() => inner =>
    {
        var s = 0;
        void Col(string title, Func<Row, object?> get, ColumnDataType type, bool editable)
        {
            inner.OpenComponent<FlareColumn<Row>>(s++);
            inner.AddAttribute(s++, "Title", title);
            inner.AddAttribute(s++, "Field", get);
            inner.AddAttribute(s++, "Type", type);
            inner.AddAttribute(s++, "Editable", editable);
            inner.CloseComponent();
        }
        Col("Name", r => r.Name, ColumnDataType.Text, true);
        Col("Score", r => r.Score, ColumnDataType.Number, true);
        Col("Locked", r => r.Locked, ColumnDataType.Text, false);
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(
        DataGridEditMode mode = DataGridEditMode.Cell,
        EventCallback<DataGridCellEdit<Row>> saved = default,
        EventCallback<DataGridCellEdit<Row>> cancelled = default,
        EventCallback<DataGridCellClick<Row>> click = default,
        bool cellSelection = false)
        => Render<FlareDataGrid<Row>>(p =>
        {
            p.Add(x => x.Items, _rows);
            p.Add(x => x.Columns, Cols());
            p.Add(x => x.EditMode, mode);
            if (saved.HasDelegate) p.Add(x => x.OnCellSaved, saved);
            if (cancelled.HasDelegate) p.Add(x => x.OnCellCancelled, cancelled);
            if (click.HasDelegate) p.Add(x => x.OnCellClick, click);
            if (cellSelection) p.Add(x => x.CellSelection, true);
        });

    private static Task ActivateAsync(IRenderedComponent<FlareDataGrid<Row>> cut, int row, int col,
        int clickCount = 1, bool shift = false, bool ctrl = false, bool alt = false, bool meta = false)
        => cut.InvokeAsync(() => cut.Instance.HandleCellActivatedAsync(row, col, clickCount, shift, ctrl, alt, meta));

    private static void Key(IRenderedComponent<FlareDataGrid<Row>> cut, string key, bool shift = false)
        => cut.Find($".{Css.Classes.DataGrid.Table}").KeyDown(new KeyboardEventArgs { Key = key, ShiftKey = shift });

    private static Task EditorKeyAsync(IRenderedComponent<FlareDataGrid<Row>> cut, string key, bool shift = false)
        => cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync(key, shift));

    [Fact]
    public async Task CellMode_RendersEditorOnlyInTheActivatedCell()
    {
        var cut = RenderGrid();
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.TdEditActions}"));

        await ActivateAsync(cut, 0, 0);

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Single(cut.FindAll($"td.{Css.Classes.DataGrid.TdEdit}"));
        Assert.Equal("Alice", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.TdEditActions}"));
        Assert.Empty(cut.FindAll($"tr.{Css.Classes.DataGrid.RowEditing}"));
    }

    [Fact]
    public async Task BlurCommit_ReportsValueForItemsWithoutWritableMembers()
    {
        DataGridCellEdit<Row>? saved = null;
        string? bufferDuringCallback = null;
        IRenderedComponent<FlareDataGrid<Row>>? cut = null;
        cut = RenderGrid(saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit =>
        {
            saved = edit;
            bufferDuringCallback = cut!.Instance.GetEditValues()["Name"];
        }));

        await ActivateAsync(cut, 0, 0);
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").Input("Alicia");
        await cut.InvokeAsync(() => cut.Instance.HandleCellEditBlurAsync(0, 0));

        Assert.NotNull(saved);
        Assert.Same(_rows[0], saved!.Item);
        Assert.Equal("Name", saved.ColumnKey);
        Assert.Equal("Name", saved.ColumnTitle);
        Assert.Equal("Alicia", saved.Value);
        Assert.Equal(0, saved.RowIndex);
        Assert.Equal(0, saved.ColumnIndex);
        Assert.Equal("Alicia", bufferDuringCallback);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
    }

    [Fact]
    public async Task Enter_CommitsAndMovesDownToTheSameColumn()
    {
        DataGridCellEdit<Row>? saved = null;
        var cut = RenderGrid(saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit => saved = edit));

        await ActivateAsync(cut, 0, 0);
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").Input("Alicia");
        await EditorKeyAsync(cut, "Enter");

        Assert.NotNull(saved);
        Assert.Equal("Alicia", saved!.Value);
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Equal("Bob", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
    }

    [Fact]
    public async Task Tab_CommitsAndMovesToTheNextEditableColumn()
    {
        var cut = RenderGrid();

        await ActivateAsync(cut, 0, 0);
        await EditorKeyAsync(cut, "Tab");

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Equal("10", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
        Assert.Single(cut.FindAll($"td.{Css.Classes.DataGrid.TdEdit}"));
    }

    [Fact]
    public async Task Escape_CancelsAndRestoresTheSeedValue()
    {
        DataGridCellEdit<Row>? cancelled = null;
        var savedCalled = false;
        var cut = RenderGrid(
            saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, _ => savedCalled = true),
            cancelled: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit => cancelled = edit));

        await ActivateAsync(cut, 0, 0);
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").Input("Alicia");
        await EditorKeyAsync(cut, "Escape");

        Assert.False(savedCalled);
        Assert.NotNull(cancelled);
        Assert.Equal("Alice", cancelled!.Value);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Contains("Alice", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[0].TextContent);
    }

    [Fact]
    public async Task TypingOnFocusedCell_StartsEditingWithTheTypedCharacter()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown"); // focuses (0,0)
        Key(cut, "X");

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Equal("X", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
    }

    [Fact]
    public async Task F2_StartsEditingTheFocusedCell()
    {
        var cut = RenderGrid();
        Key(cut, "ArrowDown");
        Key(cut, "F2");

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Equal("Alice", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
    }

    [Fact]
    public async Task ClickingAnotherCell_CommitsTheActiveCellAndStartsTheNewOne()
    {
        DataGridCellEdit<Row>? saved = null;
        var cut = RenderGrid(saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit => saved = edit));

        await ActivateAsync(cut, 0, 0);
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").Input("Alicia");
        await ActivateAsync(cut, 1, 1);

        Assert.NotNull(saved);
        Assert.Equal("Alicia", saved!.Value);
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
        Assert.Equal("20", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
    }

    [Fact]
    public async Task ClickingTheActiveEditor_DoesNotCommitOrRestartIt()
    {
        var saveCount = 0;
        var cut = RenderGrid(saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, _ => saveCount++));

        await ActivateAsync(cut, 0, 0);
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").Input("Alicia");
        await ActivateAsync(cut, 0, 0);

        Assert.Equal(0, saveCount);
        Assert.Equal("Alicia", cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value"));
    }

    [Fact]
    public async Task ClickingNonEditableCell_CommitsTheActiveCellWithoutOpeningAnotherEditor()
    {
        DataGridCellEdit<Row>? saved = null;
        var cut = RenderGrid(saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit => saved = edit));

        await ActivateAsync(cut, 0, 0);
        await ActivateAsync(cut, 0, 2);

        Assert.NotNull(saved);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
    }

    [Fact]
    public async Task OnCellClick_ReportsCellAndClickDetailsWithoutEditing()
    {
        DataGridCellClick<Row>? click = null;
        var cut = RenderGrid(DataGridEditMode.None, click: EventCallback.Factory.Create<DataGridCellClick<Row>>(this, c => click = c));

        await ActivateAsync(cut, 1, 0, clickCount: 2, shift: true);

        Assert.NotNull(click);
        Assert.Same(_rows[1], click!.Item);
        Assert.Equal("Name", click.ColumnKey);
        Assert.Equal("Name", click.ColumnTitle);
        Assert.Equal(1, click.RowIndex);
        Assert.Equal(0, click.ColumnIndex);
        Assert.Equal(2, click.ClickCount);
        Assert.True(click.IsDoubleClick);
        Assert.True(click.ShiftKey);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
    }

    [Fact]
    public async Task CellSelectionWithShiftClick_CommitsInsteadOfOpeningAnEditor()
    {
        DataGridCellEdit<Row>? saved = null;
        var cut = RenderGrid(
            cellSelection: true,
            saved: EventCallback.Factory.Create<DataGridCellEdit<Row>>(this, edit => saved = edit));

        await ActivateAsync(cut, 0, 0);
        await ActivateAsync(cut, 1, 1, shift: true);

        Assert.NotNull(saved);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput}"));
    }
}
