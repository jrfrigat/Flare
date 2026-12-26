using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Cell-range selection and clipboard parity with FlareDataGrid: SelectAllCells, CopyCellRangeAsync,
/// Ctrl+V paste with and without OnPaste, and boolean columns rendered as check-box icons.
/// </summary>
public sealed class CanvasDataGridClipboardTests : CanvasGridTestContext
{
    [Fact]
    public void SelectAllCellsNeedsCellSelectionRowsAndSelectableColumns()
    {
        var cut = RenderGrid();
        Assert.False(cut.Instance.SelectAllCells());
        Assert.Equal(0, Js.SelectAllCalls);

        cut = RenderGrid(configure: p => p.Add(g => g.CellSelection, true));
        Assert.True(cut.Instance.SelectAllCells());
        Assert.Equal(1, Js.SelectAllCalls);

        var excluded = new List<CanvasGridColumn<CanvasRow>>
        {
            new() { Id = "id", Title = "ID", Value = r => r.Id, Type = ColumnDataType.Number, ExcludeFromCellSelection = true },
        };
        cut = RenderGrid(columns: excluded, configure: p => p.Add(g => g.CellSelection, true));
        Assert.False(cut.Instance.SelectAllCells());
        Assert.Equal(1, Js.SelectAllCalls);

        cut = RenderGrid(rows: [], configure: p => p.Add(g => g.CellSelection, true));
        Assert.False(cut.Instance.SelectAllCells());
        Assert.Equal(1, Js.SelectAllCalls);
    }

    [Fact]
    public async Task CopyCellRangeAsyncCopiesTheRendererSelectionRange()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.CellSelection, true));
        var grid = cut.Instance;
        Js.SelectionRange = [0, 0, 1, 2];

        Assert.True(await grid.CopyCellRangeAsync());
        Assert.Equal("Alpha\t12.50\nBeta\t3.00", Clipboard.Text);
        Assert.Equal(1, Js.GetSelectionRangeCalls);

        Assert.True(await grid.CopyCellRangeAsync(includeHeaders: true));
        Assert.Equal("Name\tAmount\nAlpha\t12.50\nBeta\t3.00", Clipboard.Text);
        Assert.Contains("<th scope=\"col\">Name</th><th scope=\"col\">Amount</th>", Clipboard.Html);

        Js.SelectionRange = null;
        Assert.False(await grid.CopyCellRangeAsync());
        Assert.Equal(3, Js.GetSelectionRangeCalls);
    }

    [Fact]
    public async Task CopyCellRangeAsyncRequiresCellSelection()
    {
        var cut = RenderGrid();
        Js.SelectionRange = [0, 0, 0, 1];

        Assert.False(await cut.Instance.CopyCellRangeAsync());
        Assert.Equal(0, Js.GetSelectionRangeCalls);
        Assert.Null(Clipboard.Text);
    }

    [Fact]
    public async Task PasteWithoutHandlerWritesThroughSetValueAndWritableMembers()
    {
        var rows = SampleRows();
        var columns = BasicColumns();
        columns.Add(new CanvasGridColumn<CanvasRow> { Id = "role", Title = "Role", Value = r => r.Role });
        var cut = RenderGrid(rows: rows, columns: columns, configure: p => p.Add(g => g.CellSelection, true));
        var grid = cut.Instance;
        Clipboard.ReadValue = "Pasted\t99.5\tnote\tLead\nSecond\t3.25\tx\tDesigner\n";

        await cut.InvokeAsync(() => grid.OnCanvasPaste(0, 1));

        Assert.Equal("Pasted", rows[0].Name);
        Assert.Equal(99.5m, rows[0].Amount);
        Assert.Equal("note", rows[0].Note);
        Assert.Equal("Lead", rows[0].Role);
        Assert.Equal("Second", rows[1].Name);
        Assert.Equal(3.25m, rows[1].Amount);
        Assert.Equal("x", rows[1].Note);
        Assert.Equal("Designer", rows[1].Role);
        Assert.Equal("Alpine", rows[2].Name);
    }

    [Fact]
    public async Task PasteSkipsExcludedColumnsAndOutOfRangeCells()
    {
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.CellSelection, true));
        var grid = cut.Instance;
        Clipboard.ReadValue = "Ignored\tName1\t7\nIgnored\tName2\t8";

        await cut.InvokeAsync(() => grid.OnCanvasPaste(0, 0));

        Assert.Equal(1, rows[0].Id);
        Assert.Equal("Name1", rows[0].Name);
        Assert.Equal(7m, rows[0].Amount);
        Assert.Equal("Name2", rows[1].Name);
        Assert.Equal(8m, rows[1].Amount);

        // Starting at the last row and column drops the rows and columns beyond the grid.
        Clipboard.ReadValue = "Z\tOut";
        await cut.InvokeAsync(() => grid.OnCanvasPaste(2, 3));
        Assert.Equal("Z", rows[2].Note);
    }

    [Fact]
    public async Task PasteWithOnPasteRaisesMappedCellsAndLeavesTheRowsToTheHandler()
    {
        var rows = SampleRows();
        DataGridPaste<CanvasRow>? payload = null;
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.CellSelection, true);
            p.Add(g => g.OnPaste, EventCallback.Factory.Create<DataGridPaste<CanvasRow>>(this, value => payload = value));
        });
        var grid = cut.Instance;
        Clipboard.ReadValue = "A\tB\r\nC\tD\r\n";

        await cut.InvokeAsync(() => grid.OnCanvasPaste(0, 1));

        Assert.NotNull(payload);
        Assert.Equal(4, payload!.Cells.Count);
        Assert.Same(rows[0], payload.Cells[0].Item);
        Assert.Equal("name", payload.Cells[0].ColumnKey);
        Assert.Equal("A", payload.Cells[0].Value);
        Assert.Equal("amount", payload.Cells[1].ColumnKey);
        Assert.Equal("B", payload.Cells[1].Value);
        Assert.Same(rows[1], payload.Cells[2].Item);
        Assert.Equal("name", payload.Cells[2].ColumnKey);
        Assert.Equal("C", payload.Cells[2].Value);
        Assert.Equal("amount", payload.Cells[3].ColumnKey);
        Assert.Equal("D", payload.Cells[3].Value);
        Assert.Equal("Alpha", rows[0].Name);
        Assert.Equal(12.5m, rows[0].Amount);
    }

    [Fact]
    public async Task PasteDoesNothingWithoutCellSelectionOrClipboardText()
    {
        var rows = SampleRows();
        Clipboard.ReadValue = "Changed";
        var cut = RenderGrid(rows: rows);
        await cut.InvokeAsync(() => cut.Instance.OnCanvasPaste(0, 1));
        Assert.Equal("Alpha", rows[0].Name);

        cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.CellSelection, true));
        Clipboard.ReadValue = "";
        await cut.InvokeAsync(() => cut.Instance.OnCanvasPaste(0, 1));
        Assert.Equal("Alpha", rows[0].Name);
    }

    [Fact]
    public async Task BooleanColumnsPushCheckboxFlagsAndCopyTrueFalseText()
    {
        var rows = SampleRows();
        var columns = BasicColumns();
        columns.Add(new CanvasGridColumn<CanvasRow>
        {
            Id = "active", Title = "Active", Value = r => r.Active, Type = ColumnDataType.Boolean, Width = "90px",
        });
        var cut = RenderGrid(rows: rows, columns: columns);
        var grid = cut.Instance;

        Assert.Equal([false, false, false, false, true], Js.BooleanColumn);
        Assert.Equal(["end", "start", "end", "start", "center"], Js.Aligns);
        Assert.Equal(["true", "false", "true"], await grid.RequestCanvasWindow(0, 3, 4, 1));

        await grid.OnCanvasCopy(0, 4, 2, 4, false);
        Assert.Equal("true\nfalse\ntrue", Clipboard.Text);
    }
}
