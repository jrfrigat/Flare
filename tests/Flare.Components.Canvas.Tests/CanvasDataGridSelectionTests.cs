using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Row selection: the selection column, row toggles, select-all, clearing, bound SelectedItems and
/// editing the selected rows. The renderer's drawing and pointer handling run in the browser suite.
/// </summary>
public sealed class CanvasDataGridSelectionTests : CanvasGridTestContext
{
    [Fact]
    public void SelectionModesDriveAriaColCountAndPushedRendererState()
    {
        var single = RenderGrid(configure: p => p.Add(g => g.SelectionMode, SelectionMode.Single));
        Assert.Equal("4", single.Find("[data-flare-cgd-scroller]").GetAttribute("aria-colcount"));
        Assert.True(Js.SelectionCalls > 0);
        Assert.Equal(1, Js.LastSelectionMode);
        Assert.Empty(Js.SelectedRows);

        var multiple = RenderGrid(configure: p => p.Add(g => g.SelectionMode, SelectionMode.Multiple));
        Assert.Equal("5", multiple.Find("[data-flare-cgd-scroller]").GetAttribute("aria-colcount"));
        Assert.Equal(2, Js.LastSelectionMode);
        Assert.Empty(Js.SelectedRows);
    }

    [Fact]
    public async Task MultipleClickTogglesRowsPushesDisplayedIndicesAndRaisesEvents()
    {
        var changes = new List<HashSet<CanvasRow>>();
        var clicks = new List<CanvasRow>();
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.SelectedItemsChanged, EventCallback.Factory.Create<HashSet<CanvasRow>>(this, set => changes.Add([.. set])));
            p.Add(g => g.RowClick, EventCallback.Factory.Create<CanvasRow>(this, item => clicks.Add(item)));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(0));
        Assert.Equal([0], Js.SelectedRows);
        Assert.Equal(1, Assert.Single(Assert.Single(changes)).Id);
        Assert.Equal(1, Assert.Single(clicks).Id);

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(2));
        Assert.Equal([0, 2], Js.SelectedRows);
        Assert.Equal(2, changes[^1].Count);
        Assert.Equal(2, clicks.Count);

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(0));
        Assert.Equal([2], Js.SelectedRows);
        Assert.Equal(3, Assert.Single(changes[^1]).Id);
        Assert.Equal(3, clicks.Count);

        // The pushed indices follow the displayed order after a sort.
        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        Assert.Equal([1], Js.SelectedRows);
    }

    [Fact]
    public async Task SingleSelectionReplacesOrClearsAndIgnoresSelectAll()
    {
        var changes = 0;
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Single);
            p.Add(g => g.SelectedItemsChanged, EventCallback.Factory.Create<HashSet<CanvasRow>>(this, _ => changes++));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(0));
        Assert.Equal([0], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.OnCanvasRowClick(1));
        Assert.Equal([1], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.OnCanvasRowClick(1));
        Assert.Empty(Js.SelectedRows);
        Assert.Equal(3, changes);

        await cut.InvokeAsync(() => grid.OnCanvasToggleSelectAll());
        await cut.InvokeAsync(() => grid.OnCanvasSelectAllRows());
        Assert.Empty(Js.SelectedRows);
        Assert.Equal(3, changes);
    }

    [Fact]
    public async Task MultipleSelectAllTogglesDisplayedRowsAndClearSelectionEmpties()
    {
        var changes = 0;
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.SelectedItemsChanged, EventCallback.Factory.Create<HashSet<CanvasRow>>(this, _ => changes++));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasToggleSelectAll());
        Assert.Equal([0, 1, 2], Js.SelectedRows);
        Assert.Equal(1, changes);

        await cut.InvokeAsync(() => grid.OnCanvasToggleSelectAll());
        Assert.Empty(Js.SelectedRows);
        Assert.Equal(2, changes);

        await cut.InvokeAsync(() => grid.OnCanvasSelectAllRows());
        Assert.Equal([0, 1, 2], Js.SelectedRows);
        Assert.Equal(3, changes);

        await cut.InvokeAsync(() => grid.OnCanvasSelectAllRows());
        Assert.Equal(3, changes);

        await cut.InvokeAsync(() => grid.ClearSelectionAsync());
        Assert.Empty(Js.SelectedRows);
        Assert.Equal(4, changes);

        await cut.InvokeAsync(() => grid.ClearSelectionAsync());
        Assert.Equal(4, changes);
    }

    [Fact]
    public async Task SelectAllCoversOnlyTheFilteredRowsAndClearSelectionIsAJsInvokable()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.SelectionMode, SelectionMode.Multiple));
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.FilterByAsync("name", "alp"));
        Assert.Equal(["Alpha", "Alpine"], NamesInWindow(grid));
        await cut.InvokeAsync(() => grid.OnCanvasToggleSelectAll());
        Assert.Equal([0, 1], Js.SelectedRows);

        await cut.InvokeAsync(() => grid.ClearAllFiltersAsync());
        Assert.Equal([0, 2], Js.SelectedRows);

        await cut.InvokeAsync(() => grid.OnCanvasClearSelection());
        Assert.Empty(Js.SelectedRows);
    }

    [Fact]
    public async Task SelectedItemsParameterIsTheSelectionSet()
    {
        var rows = SampleRows();
        var bound = new HashSet<CanvasRow> { rows[1] };
        HashSet<CanvasRow>? reported = null;
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.SelectedItems, bound);
            p.Add(g => g.SelectedItemsChanged, EventCallback.Factory.Create<HashSet<CanvasRow>>(this, set => reported = set));
        });
        var grid = cut.Instance;

        Assert.Equal([1], Js.SelectedRows);

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(0));
        Assert.Equal([0, 1], Js.SelectedRows);
        Assert.Same(bound, reported);
        Assert.Equal(2, bound.Count);

        await cut.InvokeAsync(() => grid.ClearSelectionAsync());
        Assert.Empty(Js.SelectedRows);
        Assert.Empty(bound);
    }

    [Fact]
    public async Task ProgrammaticSelectionMethodsMirrorTheContextCommands()
    {
        var changes = 0;
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.SelectedItemsChanged, EventCallback.Factory.Create<HashSet<CanvasRow>>(this, _ => changes++));
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[0], true));
        Assert.Equal([0], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[0], true));
        Assert.Equal(1, changes);
        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[2], true));
        Assert.Equal([0, 2], Js.SelectedRows);

        await cut.InvokeAsync(() => grid.SetSelectionAsync([rows[1]]));
        Assert.Equal([1], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.SetSelectionAsync([rows[1]]));
        Assert.Equal(3, changes);

        await cut.InvokeAsync(() => grid.SelectAllAsync());
        Assert.Equal([0, 1, 2], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[1], false));
        Assert.Equal([0, 2], Js.SelectedRows);
    }

    [Fact]
    public async Task ProgrammaticSingleSelectionReplacesTheRow()
    {
        var rows = SampleRows();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.SelectionMode, SelectionMode.Single));
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[0], true));
        Assert.Equal([0], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[2], true));
        Assert.Equal([2], Js.SelectedRows);
        await cut.InvokeAsync(() => grid.SetRowSelectedAsync(rows[2], false));
        Assert.Empty(Js.SelectedRows);
    }

    [Fact]
    public async Task BeginEditSelectedOpensTheSelectedRowAndIgnoredWithoutSelection()
    {
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.EditMode, DataGridEditMode.Inline);
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.BeginEditSelectedAsync());
        Assert.Empty(cut.FindAll("[data-flare-cgd-editor-cell]"));

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(1));
        await cut.InvokeAsync(() => grid.BeginEditSelectedAsync());
        var cell = cut.Find("[data-flare-cgd-editor-cell][data-flare-cgd-edit-row=\"1\"][data-flare-cgd-edit-col=\"1\"]");
        Assert.Equal("Beta", cell.QuerySelector("input")!.GetAttribute("value"));
    }

    [Fact]
    public async Task BeginEditSelectedInBatchModeAddsEverySelectedRow()
    {
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.EditMode, DataGridEditMode.Batch);
        });
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasRowClick(0));
        await cut.InvokeAsync(() => grid.OnCanvasRowClick(2));
        await cut.InvokeAsync(() => grid.BeginEditSelectedAsync());

        Assert.Equal(6, cut.FindAll("[data-flare-cgd-editor-cell]").Count);
        Assert.Contains("2", cut.Find(".flare-canvas-grid__batch-count").TextContent);
        Assert.Equal(2, cut.FindAll("[data-flare-cgd-edit-actions]").Count);
    }
}
