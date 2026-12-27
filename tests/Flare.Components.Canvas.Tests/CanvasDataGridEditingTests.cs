using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Editing through the real overlay editors: single-cell mode (commit, move, cancel, blur, reject),
/// inline row editing and batch editing, plus the shared parsing rules under different cultures.
/// </summary>
public sealed class CanvasDataGridEditingTests : CanvasGridTestContext
{
    private static string CellSelector(int row, int col)
        => $"[data-flare-cgd-editor-cell][data-flare-cgd-edit-row=\"{row}\"][data-flare-cgd-edit-col=\"{col}\"]";

    [Fact]
    public async Task CellEditCommitsOnEnterAndMovesDownToTheNextRow()
    {
        var edits = new List<CanvasGridCellEdit<CanvasRow>>();
        var rows = SampleRows();
        var columns = BasicColumns();
        var cut = RenderGrid(rows: rows, columns: columns, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Cell);
            p.Add(g => g.OnCellSaved, EventCallback.Factory.Create<CanvasGridCellEdit<CanvasRow>>(this, edit => edits.Add(edit)));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 2, null)));
        var editorCell = cut.Find(CellSelector(0, 2));
        var input = editorCell.QuerySelector("input")!;
        Assert.Equal("12.5", input.GetAttribute("value"));
        input.Input("99.25");

        var result = await cut.InvokeAsync(() => grid.OnCanvasEditorKey("Enter", false));
        Assert.Equal([1, 1, 2], result);
        Assert.Equal(99.25m, rows[0].Amount);

        var edit = Assert.Single(edits);
        Assert.Same(rows[0], edit.Item);
        Assert.Equal("amount", edit.ColumnKey);
        Assert.Equal("Amount", edit.ColumnTitle);
        Assert.Equal("99.25", edit.Value);
        Assert.Equal(12.5m, edit.OldValue);
        Assert.Equal(99.25m, edit.NewValue);
        Assert.Equal(0, edit.RowIndex);
        Assert.Equal(2, edit.ColumnIndex);
        Assert.Same(columns[2], edit.Column);

        // The editor moved to the same column of the next row with that row's seed.
        var nextInput = cut.Find(CellSelector(1, 2)).QuerySelector("input")!;
        Assert.Equal("3", nextInput.GetAttribute("value"));
        Assert.Equal("3", grid.GetEditValues()["Amount"]);
    }

    [Fact]
    public async Task CellEditMovesWithTabAndEscapeCancelsWithoutChangingTheRow()
    {
        var saved = new List<CanvasGridCellEdit<CanvasRow>>();
        var cancelled = new List<CanvasGridCellEdit<CanvasRow>>();
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Cell);
            p.Add(g => g.OnCellSaved, EventCallback.Factory.Create<CanvasGridCellEdit<CanvasRow>>(this, edit => saved.Add(edit)));
            p.Add(g => g.OnCellCancelled, EventCallback.Factory.Create<CanvasGridCellEdit<CanvasRow>>(this, edit => cancelled.Add(edit)));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, null)));
        cut.Find(CellSelector(0, 1)).QuerySelector("input")!.Input("Discarded");
        var moved = await cut.InvokeAsync(() => grid.OnCanvasEditorKey("Tab", false));
        Assert.Equal([1, 0, 2], moved);
        Assert.Equal("Discarded", rows[0].Name);
        Assert.Single(saved);

        var cancelledResult = await cut.InvokeAsync(() => grid.OnCanvasEditorKey("Escape", false));
        Assert.Equal([2, 0, 2], cancelledResult);
        var edit = Assert.Single(cancelled);
        Assert.Equal("amount", edit.ColumnKey);
        Assert.Equal("12.5", edit.Value);
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
    }

    [Fact]
    public async Task CellEditRejectsUnparseableTextAndKeepsTheEditorOpen()
    {
        var saved = 0;
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Cell);
            p.Add(g => g.OnCellSaved, EventCallback.Factory.Create<CanvasGridCellEdit<CanvasRow>>(this, _ => saved++));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 2, null)));
        cut.Find(CellSelector(0, 2)).QuerySelector("input")!.Input("not a number");
        var result = await cut.InvokeAsync(() => grid.OnCanvasEditorKey("Enter", false));

        Assert.Equal([0, 0, 2], result);
        Assert.Equal(12.5m, rows[0].Amount);
        Assert.Equal(0, saved);
        Assert.Single(cut.FindAll("[data-flare-cgd-editor-cell]"));
    }

    [Fact]
    public async Task CellEditBlurCommitsTheTypedValue()
    {
        var saved = new List<CanvasGridCellEdit<CanvasRow>>();
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Cell);
            p.Add(g => g.OnCellSaved, EventCallback.Factory.Create<CanvasGridCellEdit<CanvasRow>>(this, edit => saved.Add(edit)));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, null)));
        cut.Find(CellSelector(0, 1)).QuerySelector("input")!.Input("Changed");
        var result = await cut.InvokeAsync(() => grid.OnCanvasEditorBlur(0, 1));

        Assert.Equal([2, 0, 1], result);
        Assert.Equal("Changed", rows[0].Name);
        Assert.Equal("Changed", Assert.Single(saved).Value);
        var second = await cut.InvokeAsync(() => grid.OnCanvasEditorBlur(0, 1));
        Assert.Equal([3, 0, 1], second);
    }

    [Fact]
    public async Task CellEditShowsTypedEditorsAndStartsWithTypedCharacter()
    {
        var columns = BasicColumns();
        columns.Add(new CanvasGridColumn<CanvasRow>
        {
            Id = "active", Title = "Active", Value = r => r.Active, Type = ColumnDataType.Boolean,
            Editable = true, SetValue = (r, v) => r.Active = v is bool b && b,
        });
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, columns: columns, configure: p => p.Add(g => g.EditMode, DataGridEditMode.Cell));
        var grid = cut.Instance;

        // A printable character starts a text edit with that character replacing the seed.
        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, "Z")));
        Assert.Equal("Z", cut.Find(CellSelector(0, 1)).QuerySelector("input")!.GetAttribute("value"));

        await cut.InvokeAsync(() => grid.OnCanvasEditorKey("Escape", false));
        // A printable character is ignored for a non-text editor, which opens with its own seed.
        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 4, "Z")));
        Assert.NotNull(cut.Find(CellSelector(0, 4)).QuerySelector("input[type=\"checkbox\"]"));
        Assert.Equal("true", grid.GetEditValues()["Active"]);
    }

    [Fact]
    public async Task BeginEditAsyncInCellModeOpensTheFirstEditableCell()
    {
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.EditMode, DataGridEditMode.Cell));
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.BeginEditAsync(rows[1]));
        var cell = cut.Find(CellSelector(1, 1));
        Assert.Equal("Beta", cell.QuerySelector("input")!.GetAttribute("value"));
    }

    [Fact]
    public async Task CellEditIsDisabledWithoutEditableColumns()
    {
        var columns = BasicColumns();
        columns = [new CanvasGridColumn<CanvasRow> { Id = "id", Title = "ID", Value = r => r.Id, Type = ColumnDataType.Number }];
        var cut = RenderGrid(columns: columns);
        var grid = cut.Instance;

        Assert.False(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 0, null)));
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
    }

    [Fact]
    public async Task InlineRowEditShowsEveryEditableEditorAndSavesTestedValues()
    {
        var saved = new List<CanvasRow>();
        IReadOnlyDictionary<string, string>? bufferDuringSave = null;
        var rows = SampleRows();
        FlareCanvasDataGrid<CanvasRow> grid = null!;
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Inline);
            p.Add(g => g.OnRowSaved, EventCallback.Factory.Create<CanvasRow>(this, row =>
            {
                saved.Add(row);
                bufferDuringSave = grid.GetEditValues().ToDictionary(kv => kv.Key, kv => kv.Value);
            }));
            p.Add(g => g.OnRowCancelled, EventCallback.Factory.Create<CanvasRow>(this, _ => saved.Add(new CanvasRow { Id = -1 })));
        });
        grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, null)));
        Assert.Equal(3, cut.FindAll("[data-flare-cgd-editor-cell]").Count);
        Assert.NotNull(cut.Find("[data-flare-cgd-editor-bar]"));
        Assert.Empty(cut.FindAll("[data-flare-cgd-edit-actions]"));
        cut.Find(CellSelector(0, 1)).QuerySelector("input")!.Input("Updated");
        cut.Find(CellSelector(0, 2)).QuerySelector("input")!.Input("7.5");
        cut.Find(CellSelector(0, 3)).QuerySelector("input")!.Input("memo");

        await cut.InvokeAsync(() => cut.FindAll(".flare-canvas-grid__editor-bar button")[1].Click());

        Assert.Equal("Updated", rows[0].Name);
        Assert.Equal(7.5m, rows[0].Amount);
        Assert.Equal("memo", rows[0].Note);
        Assert.Same(rows[0], Assert.Single(saved));
        Assert.Equal("Updated", bufferDuringSave!["Name"]);
        Assert.Equal("7.5", bufferDuringSave["Amount"]);
        Assert.Equal("memo", bufferDuringSave["Note"]);
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
    }

    [Fact]
    public async Task InlineRowEditCancelRestoresAndRaisesOnRowCancelled()
    {
        var cancelled = new List<CanvasRow>();
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Inline);
            p.Add(g => g.OnRowCancelled, EventCallback.Factory.Create<CanvasRow>(this, row => cancelled.Add(row)));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, null)));
        cut.Find(CellSelector(0, 1)).QuerySelector("input")!.Input("Discarded");
        await cut.InvokeAsync(() => cut.FindAll(".flare-canvas-grid__editor-bar button")[0].Click());

        Assert.Equal("Alpha", rows[0].Name);
        Assert.Same(rows[0], Assert.Single(cancelled));
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-bar]"));
    }

    [Fact]
    public async Task BeginEditAsyncInInlineModeUsesRowEditing()
    {
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.EditMode, DataGridEditMode.Inline));
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.BeginEditAsync(rows[2]));
        var cell = cut.Find(CellSelector(2, 1));
        Assert.Equal("Alpine", cell.QuerySelector("input")!.GetAttribute("value"));
        Assert.Single(cut.FindAll("[data-flare-cgd-editor-bar]"));
    }

    [Fact]
    public async Task BatchEditAddsRowsAndSavesTheSnapshot()
    {
        var batchItems = new List<CanvasRow>();
        IReadOnlyDictionary<CanvasRow, IReadOnlyDictionary<string, string>>? snapshot = null;
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Batch);
            p.Add(g => g.OnBatchSave, EventCallback.Factory.Create<IReadOnlyDictionary<CanvasRow, IReadOnlyDictionary<string, string>>>(this, value =>
            {
                snapshot = value;
                batchItems.AddRange(value.Keys);
            }));
        });
        var grid = cut.Instance;

        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(0, 1, null)));
        Assert.True(await cut.InvokeAsync(() => grid.BeginCanvasEdit(2, 1, null)));
        Assert.Equal(6, cut.FindAll("[data-flare-cgd-editor-cell]").Count);
        Assert.Contains("2", cut.Find(".flare-canvas-grid__batch-count").TextContent);
        Assert.Equal(2, cut.FindAll("[data-flare-cgd-edit-actions]").Count);

        cut.Find(CellSelector(0, 1)).QuerySelector("input")!.Input("A2");
        cut.Find(CellSelector(2, 1)).QuerySelector("input")!.Input("C2");

        var buttons = cut.FindAll(".flare-canvas-grid__batch-bar button");
        await cut.InvokeAsync(() => buttons[buttons.Count - 1].Click());

        Assert.Equal("A2", rows[0].Name);
        Assert.Equal("C2", rows[2].Name);
        Assert.NotNull(snapshot);
        Assert.Equal(2, snapshot!.Count);
        Assert.Equal("A2", snapshot[rows[0]]["Name"]);
        Assert.Equal("C2", snapshot[rows[2]]["Name"]);
        Assert.Contains(rows[0], batchItems);
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
        Assert.Empty(cut.FindAll("[data-flare-cgd-batch-bar]"));
    }

    [Fact]
    public async Task BatchEditCanBeStartedProgrammaticallyAndCancelled()
    {
        var cancelled = 0;
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Batch);
            p.Add(g => g.OnBatchCancel, EventCallback.Factory.Create(this, () => cancelled++));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.BeginBatchEditAsync([rows[0], rows[1]]));
        Assert.Equal(6, cut.FindAll("[data-flare-cgd-editor-cell]").Count);
        cut.Find(CellSelector(1, 1)).QuerySelector("input")!.Input("Discarded");

        // The per-row close action removes only that row from the batch.
        await cut.InvokeAsync(() => cut.FindAll("[data-flare-cgd-edit-actions] button")[0].Click());
        Assert.Equal(3, cut.FindAll("[data-flare-cgd-editor-cell]").Count);
        Assert.Contains("1", cut.Find(".flare-canvas-grid__batch-count").TextContent);

        await cut.InvokeAsync(() => grid.CancelBatchEditAsync());
        Assert.Equal(1, cancelled);
        Assert.Equal("Beta", rows[1].Name);
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));
    }

    [Fact]
    public async Task SaveBatchEditAsyncSavesTheBatchStartedProgrammatically()
    {
        IReadOnlyDictionary<CanvasRow, IReadOnlyDictionary<string, string>>? snapshot = null;
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Batch);
            p.Add(g => g.OnBatchSave, EventCallback.Factory.Create<IReadOnlyDictionary<CanvasRow, IReadOnlyDictionary<string, string>>>(this, value => snapshot = value));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.BeginBatchEditAsync([rows[1]]));
        cut.Find(CellSelector(1, 1)).QuerySelector("input")!.Input("Bee");
        await cut.InvokeAsync(() => grid.SaveBatchEditAsync());

        Assert.Equal("Bee", rows[1].Name);
        Assert.Equal("Bee", snapshot![rows[1]]["Name"]);
    }

    [Fact]
    public async Task OverlayEditors_MarkInlineAndBatchRowsAndTheProbeCarriesTheEditingRow()
    {
        // Single-cell editing: the cell editor has no row-editing marker, like the DOM grid, which
        // adds RowEditing only to inline/batch rows. The style probe resolves the editing row paint.
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.EditMode, DataGridEditMode.Cell));
        Assert.True(await cut.InvokeAsync(() => cut.Instance.BeginCanvasEdit(0, 1, null)));
        var single = cut.Find(CellSelector(0, 1));
        Assert.False(single.HasAttribute("data-flare-cgd-row-editing"));
        var probeEditing = cut.Find("[data-probe=\"rowEditing\"]");
        Assert.Contains(Css.Classes.DataGrid.Row, probeEditing.ParentElement!.ClassList);
        Assert.Contains(Css.Classes.DataGrid.RowEditing, probeEditing.ParentElement.ClassList);
        Assert.Contains(Css.Classes.DataGrid.Td, probeEditing.ClassList);

        // Inline row editing: every typed row editor carries the marker.
        var inline = RenderGrid(rows: SampleRows(), configure: p => p.Add(g => g.EditMode, DataGridEditMode.Inline));
        Assert.True(await inline.InvokeAsync(() => inline.Instance.BeginCanvasEdit(0, 1, null)));
        var inlineCells = inline.FindAll("[data-flare-cgd-editor-cell]");
        Assert.Equal(3, inlineCells.Count);
        Assert.All(inlineCells, c => Assert.Equal("true", c.GetAttribute("data-flare-cgd-row-editing")));

        // Batch editing: the same marker on every editable cell of each batch row.
        var batch = RenderGrid(rows: SampleRows(), configure: p => p.Add(g => g.EditMode, DataGridEditMode.Batch));
        Assert.True(await batch.InvokeAsync(() => batch.Instance.BeginCanvasEdit(0, 1, null)));
        Assert.True(await batch.InvokeAsync(() => batch.Instance.BeginCanvasEdit(1, 1, null)));
        var batchCells = batch.FindAll("[data-flare-cgd-editor-cell]");
        Assert.Equal(6, batchCells.Count);
        Assert.All(batchCells, c => Assert.Equal("true", c.GetAttribute("data-flare-cgd-row-editing")));
    }

    [Fact]
    public void TypedParsingHandlesDatesTimesEnumsAndCultureFallback()
    {
        var dateColumn = new CanvasGridColumn<CanvasRow> { Value = r => r.When, Type = ColumnDataType.Date };
        var timeColumn = new CanvasGridColumn<CanvasRow> { Value = r => r, Type = ColumnDataType.Time };
        Assert.True(FlareCanvasDataGrid<CanvasRow>.TryParseEditedValue(dateColumn, new DateOnly(2026, 1, 2), "2026-03-04", out var date));
        Assert.Equal(new DateOnly(2026, 3, 4), date);
        Assert.False(FlareCanvasDataGrid<CanvasRow>.TryParseEditedValue(dateColumn, new DateOnly(2026, 1, 2), "nope", out _));
        Assert.True(FlareCanvasDataGrid<CanvasRow>.TryParseEditedValue(timeColumn, new TimeSpan(8, 30, 0), "09:45", out var time));
        Assert.Equal(new TimeSpan(9, 45, 0), time);
        Assert.True(FlareCanvasDataGrid<CanvasRow>.TryParseEditedValue(dateColumn, null, "", out var cleared));
        Assert.Null(cleared);
        Assert.False(FlareCanvasDataGrid<CanvasRow>.TryParseEditedValue(timeColumn, new TimeSpan(8, 30, 0), "", out _));
    }
}
