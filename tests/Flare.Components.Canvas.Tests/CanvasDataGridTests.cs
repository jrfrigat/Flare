using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Rendering, the data pipeline behind sorting and filtering, the formatted window the renderer
/// pulls and the clipboard copy. Editing lives in CanvasDataGridEditingTests; typed and menu
/// filtering in CanvasDataGridFilteringTests. The renderer itself is exercised by the browser suite.
/// </summary>
public sealed class CanvasDataGridTests : CanvasGridTestContext
{
    [Fact]
    public void RendersGridMarkupProbeAndPushesColumnsAndRows()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.TableAriaLabel, "Orders"));

        var scroller = cut.Find("[data-flare-cgd-scroller]");
        Assert.Equal("grid", scroller.GetAttribute("role"));
        Assert.Equal("Orders", scroller.GetAttribute("aria-label"));
        Assert.Equal("3", scroller.GetAttribute("aria-rowcount"));
        Assert.Equal("4", scroller.GetAttribute("aria-colcount"));
        Assert.Equal("false", scroller.GetAttribute("aria-multiselectable"));
        Assert.NotNull(cut.Find("[data-flare-cgd-canvas]"));
        Assert.NotNull(cut.Find("[data-flare-cgd-probe]"));
        Assert.Equal(1, Js.AttachCalls);
        Assert.Equal(20, Js.Overscan);
        Assert.Equal(["id", "name", "amount", "note"], Js.Keys);
        Assert.Equal(["end", "start", "end", "start"], Js.Aligns);
        Assert.Equal(["56px", "180px", "", "120px"], Js.Widths);
        Assert.Equal([false, false, false, false], Js.FilterMenu);
        Assert.Equal([false, false, false, false], Js.BooleanColumn);
        Assert.NotEmpty(Js.BoolOnPath);
        Assert.NotEmpty(Js.BoolOffPath);
        Assert.Equal(3, Js.LastRowCount);
        Assert.True(Js.RefreshCalls > 0);
    }

    [Fact]
    public void OverscanCountDenseDefaultAndCellSelectionDriveThePushedState()
    {
        RenderGrid(configure: p =>
        {
            p.Add(g => g.Dense, true);
            p.Add(g => g.CellSelection, true);
        });
        Assert.Equal(10, Js.Overscan);

        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.Dense, true);
            p.Add(g => g.OverscanCount, 40);
            p.Add(g => g.CellSelection, true);
        });
        Assert.Equal(40, Js.Overscan);
        Assert.Equal("true", cut.Find("[data-flare-cgd-scroller]").GetAttribute("aria-multiselectable"));
    }

    [Fact]
    public void ColumnWidthPassesCssLengthSpecsToTheRenderer()
    {
        var columns = BasicColumns();
        columns[0] = new CanvasGridColumn<CanvasRow> { Id = "id", Title = "ID", Value = r => r.Id, Width = "64" };
        columns[1] = new CanvasGridColumn<CanvasRow> { Id = "name", Title = "Name", Value = r => r.Name, Width = "12rem" };
        columns[2] = new CanvasGridColumn<CanvasRow> { Id = "amount", Title = "Amount", Value = r => r.Amount, Width = "20%" };
        RenderGrid(columns: columns);

        Assert.Equal(["64", "12rem", "20%", "120px"], Js.Widths);
    }

    [Fact]
    public void FrozenColumnsAreLaidOutFirst()
    {
        var columns = BasicColumns();
        columns[1] = new CanvasGridColumn<CanvasRow>
        {
            Id = "name", Title = "Name", Value = r => r.Name, Sortable = true, Filterable = true, Frozen = true, Width = "180px",
        };
        RenderGrid(columns: columns);

        Assert.Equal(["name", "id", "amount", "note"], Js.Keys);
        Assert.Equal([true, false, false, false], Js.Frozen);
        Assert.Equal([false, false, false, false], Js.FrozenRight);
    }

    [Fact]
    public void RightFrozenColumnsAreLaidOutLastAndLeftFrozenWins()
    {
        var columns = BasicColumns();
        columns[0] = new CanvasGridColumn<CanvasRow>
        {
            Id = "id", Title = "ID", Value = r => r.Id, Sortable = true, FrozenRight = true, Width = "56px",
        };
        columns[2] = new CanvasGridColumn<CanvasRow>
        {
            Id = "amount", Title = "Amount", Value = r => r.Amount, Frozen = true, FrozenRight = true, Width = "90px",
        };
        RenderGrid(columns: columns);

        Assert.Equal(["amount", "name", "note", "id"], Js.Keys);
        Assert.Equal([true, false, false, false], Js.Frozen);
        Assert.Equal([false, false, false, true], Js.FrozenRight);
    }

    [Fact]
    public void FilterRowRendersOnlyForFilterableColumns()
    {
        var cut = RenderGrid();

        var cells = cut.FindAll(".flare-canvas-grid__filter-cell");
        Assert.Equal(2, cells.Count);
        Assert.Equal("1", cells[0].GetAttribute("data-flare-cgd-col"));
        Assert.Equal("2", cells[1].GetAttribute("data-flare-cgd-col"));
    }

    [Fact]
    public void MenuFilterModePushesFilterMenuFlagsAndRendersTriggersInsteadOfFilterFields()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.FilterMode, DataGridFilterMode.Menu));

        Assert.Empty(cut.FindAll(".flare-canvas-grid__filter-cell"));
        Assert.Equal([false, true, true, false], Js.FilterMenu);
        var triggers = cut.FindAll($".flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}");
        Assert.Equal(2, triggers.Count);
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
        Assert.True(Js.SortCalls >= 3);
    }

    [Fact]
    public async Task SortByAsyncMirrorsTheHeaderClick()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;
        var changes = new List<IReadOnlyList<DataGridSort>>();
        var columns = BasicColumns();
        var cut2 = RenderGrid(columns: columns, configure: p =>
            p.Add(g => g.OnSortChanged, EventCallback.Factory.Create<IReadOnlyList<DataGridSort>>(this, list => changes.Add(list))));
        grid = cut2.Instance;

        await cut2.InvokeAsync(() => grid.SortByAsync(columns[1]));
        Assert.Equal([new DataGridSort("name", SortDirection.Ascending)], grid.ActiveSorts);
        await cut2.InvokeAsync(() => grid.SortByAsync(columns[1]));
        Assert.Equal([new DataGridSort("name", SortDirection.Descending)], grid.ActiveSorts);
        Assert.Equal(2, changes.Count);
    }

    [Fact]
    public async Task AdditiveSortAddsFlipsAndRemovesASecondaryColumn()
    {
        var rows = new[]
        {
            new CanvasRow { Id = 1, Name = "Alpha", Amount = 1m },
            new CanvasRow { Id = 3, Name = "Alpha", Amount = 2m },
            new CanvasRow { Id = 2, Name = "Beta", Amount = 3m },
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
    public async Task FilterByAsyncAndClearAllFiltersUseTheTextFilterPath()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.FilterByAsync("name", "beta"));
        Assert.Equal(["Beta"], NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.ClearAllFiltersAsync());
        Assert.Equal(3, grid.RowCount);
    }

    [Fact]
    public void QuickFilterParameterNarrowsRows()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.QuickFilter, (Func<CanvasRow, bool>)(r => r.Amount > 10m)));
        Assert.Equal(["Alpha", "Alpine"], NamesInWindow(cut.Instance));
    }

    [Fact]
    public async Task ApplyQuickFilterSearchesVisibleColumnText()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.ApplyQuickFilter("alp"));
        Assert.Equal(["Alpha", "Alpine"], NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.ApplyQuickFilter(null));
        Assert.Equal(3, grid.RowCount);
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
    public async Task CopyWritesTsvAndHtmlSkippingExcludedColumns()
    {
        var cut = RenderGrid();
        var grid = cut.Instance;

        await grid.OnCanvasCopy(0, 0, 1, 2, false);
        Assert.Equal("Alpha\t12.50\nBeta\t3.00", Clipboard.Text);
        Assert.Contains("<table><tbody><tr><td>Alpha</td><td>12.50</td></tr><tr><td>Beta</td><td>3.00</td></tr></tbody></table>", Clipboard.Html);

        await grid.OnCanvasCopy(0, 0, 1, 2, true);
        Assert.Equal("Name\tAmount\nAlpha\t12.50\nBeta\t3.00", Clipboard.Text);
        Assert.Contains("<th scope=\"col\">Name</th><th scope=\"col\">Amount</th>", Clipboard.Html);
    }

    [Fact]
    public async Task RowClickRaisesTheItemInDisplayOrder()
    {
        var clicked = new List<CanvasRow>();
        var cut = RenderGrid(configure: p => p.Add(g => g.RowClick, EventCallback.Factory.Create<CanvasRow>(this, row => clicked.Add(row))));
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

    [Fact]
    public async Task ColumnSortComparisonAndFilterFuncReachThePipeline()
    {
        var rows = SampleRows();
        var columns = BasicColumns();
        columns[1] = new CanvasGridColumn<CanvasRow>
        {
            Id = "name", Title = "Name", Value = r => r.Name, Sortable = true, Filterable = true,
            SortComparison = (a, b) => string.CompareOrdinal(b.Name, a.Name),
            FilterFunc = (r, text) => r.Name.Length == int.Parse(text, System.Globalization.CultureInfo.InvariantCulture),
        };
        var cut = RenderGrid(rows: rows, columns: columns);
        var grid = cut.Instance;

        await cut.InvokeAsync(() => grid.OnCanvasSort(1, false));
        Assert.Equal(["Beta", "Alpine", "Alpha"], NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.FilterByAsync("name", "5"));
        Assert.Equal(["Alpha"], NamesInWindow(grid));
    }
}
