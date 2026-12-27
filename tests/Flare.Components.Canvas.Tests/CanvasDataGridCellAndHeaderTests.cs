using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The Quas parity features of the canvas grid: the shared cell-click payload, semantic per-cell
/// states, the two-line typed header and indexed (row-number) values with their export and copy rules.
/// </summary>
public sealed class CanvasDataGridCellAndHeaderTests : CanvasGridTestContext
{
    [Fact]
    public async Task CellClick_RaisesSharedPayloadAndLeavesCellEditingAlone()
    {
        var rows = SampleRows();
        DataGridCellClick<CanvasRow>? click = null;
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.EditMode, DataGridEditMode.Cell);
            p.Add(g => g.OnCellClick, EventCallback.Factory.Create<DataGridCellClick<CanvasRow>>(this, c => click = c));
        });

        Assert.True(await cut.InvokeAsync(() => cut.Instance.BeginCanvasEdit(0, 1, null)));
        await cut.InvokeAsync(() => cut.Instance.OnCanvasCellClick(0, 1, 2, true, false, false, false));

        Assert.NotNull(click);
        Assert.Same(rows[0], click!.Item);
        Assert.Equal("name", click.ColumnKey);
        Assert.Equal("Name", click.ColumnTitle);
        Assert.Equal(0, click.RowIndex);
        Assert.Equal(1, click.ColumnIndex);
        Assert.Equal(2, click.ClickCount);
        Assert.True(click.IsDoubleClick);
        Assert.True(click.ShiftKey);
        Assert.False(click.CtrlKey);
        Assert.False(click.AltKey);
        Assert.False(click.MetaKey);
        Assert.Single(cut.FindAll("[data-flare-cgd-editor-cell]"));

        click = null;
        await cut.InvokeAsync(() => cut.Instance.OnCanvasCellClick(99, 0, 1, false, false, false, false));
        Assert.Null(click);

        // The callback is optional: without a handler a click still does nothing else.
        var plain = RenderGrid();
        await plain.InvokeAsync(() => plain.Instance.OnCanvasCellClick(0, 0, 1, false, false, false, false));
    }

    [Fact]
    public async Task CellClick_WithMultipleSelectionAndCellSelection_RaisesBothCallbacksAndTogglesRow()
    {
        var rows = SampleRows();
        DataGridCellClick<CanvasRow>? click = null;
        CanvasRow? rowClicked = null;
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.CellSelection, true);
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.OnCellClick, EventCallback.Factory.Create<DataGridCellClick<CanvasRow>>(this, c => click = c));
            p.Add(g => g.RowClick, EventCallback.Factory.Create<CanvasRow>(this, r => rowClicked = r));
        });

        // The renderer raises the cell click and then the row click for the same body click, like the
        // DOM grid's delegated cell listener plus the row's click handler.
        var changes = new List<DataGridChange>();
        cut.Instance.ActiveContext.Changed += changes.Add;
        await cut.InvokeAsync(() => cut.Instance.OnCanvasCellClick(1, 1, 1, false, false, false, false));
        await cut.InvokeAsync(() => cut.Instance.OnCanvasRowClick(1));

        Assert.NotNull(click);
        Assert.Same(rows[1], click!.Item);
        Assert.Same(rows[1], rowClicked);
        Assert.Contains(rows[1], cut.Instance.ActiveContext.SelectedItems);
        Assert.Contains(changes, c => c.HasFlag(DataGridChange.Selection));
    }

    [Fact]
    public async Task CellState_SubtitleAndHeaderDisabled_ReachTheRendererAndTheWindow()
    {
        var rows = SampleRows();
        var columns = BasicColumns();
        columns[3] = new CanvasGridColumn<CanvasRow>
        {
            Id = "note",
            Title = "Note",
            Subtitle = "nvarchar",
            HeaderDisabled = true,
            Value = r => r.Note,
            NullText = "(null)",
            Width = "120px",
            CellState = r => r.Note is null
                ? CanvasGridCellState.Muted
                : r.Id == 2 ? CanvasGridCellState.Disabled : CanvasGridCellState.Normal,
        };
        var cut = RenderGrid(rows: rows, columns: columns);

        Assert.Equal(["", "", "", "nvarchar"], Js.Subtitles);
        Assert.Equal([false, false, false, true], Js.HeaderDisabled);
        Assert.True(Js.ColumnHeadersCalls > 0);

        var window = await cut.Instance.RequestCanvasWindowData(0, 3, 3, 1);
        Assert.Equal(["(null)", "n", "x"], window.Texts);
        Assert.Equal(
            [(int)CanvasGridCellState.Muted, (int)CanvasGridCellState.Disabled, (int)CanvasGridCellState.Normal],
            window.States);

        // The text-only window entry point keeps its contract.
        Assert.Equal(["(null)", "n", "x"], await cut.Instance.RequestCanvasWindow(0, 3, 3, 1));

        // A value changed in place and refreshed recomputes the state for the next window.
        rows[1].Note = null;
        await cut.InvokeAsync(() => cut.Instance.RefreshAsync());
        window = await cut.Instance.RequestCanvasWindowData(0, 3, 3, 1);
        Assert.Equal(
            [(int)CanvasGridCellState.Muted, (int)CanvasGridCellState.Muted, (int)CanvasGridCellState.Normal],
            window.States);
    }

    [Fact]
    public async Task IndexedValue_CountsRowsInDisplayedOrderAcrossSortFilterAndPaging()
    {
        var rows = new[]
        {
            new CanvasRow { Id = 1, Name = "Delta" },
            new CanvasRow { Id = 2, Name = "Alpha" },
            new CanvasRow { Id = 3, Name = "Charlie" },
            new CanvasRow { Id = 4, Name = "Bravo" },
        };
        var columns = new List<CanvasGridColumn<CanvasRow>>
        {
            new()
            {
                Id = "row", Title = "#", IndexedValue = (_, index) => index + 1, Type = ColumnDataType.Number,
                Width = "48px", Frozen = true, ExcludeFromCellSelection = true,
            },
            new() { Id = "name", Title = "Name", Value = r => r.Name, Sortable = true, Filterable = true, Width = "120px" },
        };
        var cut = RenderGrid(rows: rows, columns: columns, configure: p => p.Add(g => g.CellSelection, true));

        var window = await cut.Instance.RequestCanvasWindowData(0, 4, 0, 2);
        Assert.Equal(["1", "Delta", "2", "Alpha", "3", "Charlie", "4", "Bravo"], window.Texts);

        await cut.InvokeAsync(() => cut.Instance.SortByAsync(columns[1]));
        window = await cut.Instance.RequestCanvasWindowData(0, 4, 0, 2);
        Assert.Equal(["1", "Alpha", "2", "Bravo", "3", "Charlie", "4", "Delta"], window.Texts);

        await cut.InvokeAsync(() => cut.Instance.FilterByAsync("name", "l"));
        window = await cut.Instance.RequestCanvasWindowData(0, 3, 0, 2);
        Assert.Equal(["1", "Alpha", "2", "Charlie", "3", "Delta"], window.Texts);

        // The row-number column takes no part in the quick search.
        await cut.InvokeAsync(() => cut.Instance.ApplyQuickFilter("2"));
        var empty = await cut.Instance.RequestCanvasWindowData(0, 4, 0, 2);
        Assert.Empty(empty.Texts);

        await cut.InvokeAsync(() => cut.Instance.ClearAllFiltersAsync());
        window = await cut.Instance.RequestCanvasWindowData(0, 4, 0, 2);
        Assert.Equal(["1", "Alpha", "2", "Bravo", "3", "Charlie", "4", "Delta"], window.Texts);

        // Copying skips the excluded row-number column and keeps the visible name text.
        Js.SelectionRange = [0, 0, 1, 1];
        Assert.True(await cut.InvokeAsync(() => cut.Instance.CopyCellRangeAsync()));
        Assert.Equal("Alpha\nBravo", Clipboard.Text);

        var export = cut.Instance.GetExportData("rows");
        Assert.Equal(["#", "Name"], export.Columns.Select(c => c.Title));
        Assert.Equal(["1", "Alpha"], new[] { export.Columns[0].TextOf(export.Rows[0]), export.Columns[1].TextOf(export.Rows[0]) });
        Assert.Equal("4", export.Columns[0].TextOf(export.Rows[3]));
        Assert.Equal("Delta", export.Columns[1].TextOf(export.Rows[3]));
    }

    [Fact]
    public async Task IndexedValue_ContinuesAcrossPagesAndExportStaysUnpaged()
    {
        var rows = Enumerable.Range(1, 5).Select(i => new CanvasRow { Id = i, Name = $"R{i}" }).ToArray();
        var columns = new List<CanvasGridColumn<CanvasRow>>
        {
            new() { Id = "row", Title = "#", IndexedValue = (_, index) => index + 1, Frozen = true, ExcludeFromCellSelection = true },
            new() { Id = "name", Title = "Name", Value = r => r.Name },
        };
        var cut = RenderGrid(rows: rows, columns: columns, configure: p => p.Add(g => g.PageSize, 2));

        var first = await cut.Instance.RequestCanvasWindowData(0, 2, 0, 2);
        Assert.Equal(["1", "R1", "2", "R2"], first.Texts);

        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(1));
        var second = await cut.Instance.RequestCanvasWindowData(0, 2, 0, 2);
        Assert.Equal(["3", "R3", "4", "R4"], second.Texts);

        var export = cut.Instance.GetExportData("rows");
        Assert.Equal(5, export.Rows.Count);
        Assert.Equal("5", export.Columns[0].TextOf(export.Rows[4]));
    }
}
