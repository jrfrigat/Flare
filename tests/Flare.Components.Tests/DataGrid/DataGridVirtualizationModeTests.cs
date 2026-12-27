using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// VirtualMode picks the engine on the simple client-side path: the measured scroll window by
/// default, or the fixed-item Blazor Virtualize as an escape hatch. Branches that always virtualize
/// through Blazor Virtualize ignore the scroll-window choice.
/// </summary>
public sealed class DataGridVirtualizationModeTests : FlareTestContext
{
    private sealed record Row(string Name, int Qty);

    private static readonly List<Row> Data = Enumerable.Range(1, 1000)
        .Select(i => new Row($"R{i}", i))
        .ToList();

    private static RenderFragment Columns(bool editable = false) => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        b.AddAttribute(3, "Sortable", true);
        if (editable) b.AddAttribute(4, "Editable", true);
        b.CloseComponent();
        b.OpenComponent<FlareColumn<Row>>(10);
        b.AddAttribute(11, "Title", "Qty");
        b.AddAttribute(12, "Field", (Func<Row, object?>)(r => r.Qty));
        if (editable) b.AddAttribute(13, "Editable", true);
        b.CloseComponent();
    };

    private static RenderFragment Grouping() => b =>
    {
        b.OpenComponent<DataGridGroup<Row>>(0);
        b.AddAttribute(1, "Key", "Qty");
        b.AddAttribute(2, "Selector", (Func<Row, object?>)(r => r.Qty % 2));
        b.CloseComponent();
    };

    private static void AddSimpleGrid(ComponentParameterCollectionBuilder<FlareDataGrid<Row>> p,
        DataGridVirtualizationMode? mode, IEnumerable<Row>? data = null,
        DataGridEditMode editMode = DataGridEditMode.None, RenderFragment? grouping = null)
    {
        p.Add(x => x.Items, data ?? Data)
         .Add(x => x.Virtual, true)
         .Add(x => x.Height, "400px")
         .Add(x => x.VirtualItemSize, 40f)
         .Add(x => x.OverscanCount, 5)
         .Add(x => x.Columns, Columns(editMode != DataGridEditMode.None));
        if (mode is not null) p.Add(x => x.VirtualMode, mode.Value);
        if (editMode != DataGridEditMode.None) p.Add(x => x.EditMode, editMode);
        if (grouping is not null) p.Add(x => x.Grouping, grouping);
    }

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(DataGridVirtualizationMode? mode,
        IEnumerable<Row>? data = null, DataGridEditMode editMode = DataGridEditMode.None)
        => Render<FlareDataGrid<Row>>(p => AddSimpleGrid(p, mode, data, editMode));

    private static int RowCount(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count;

    private static bool HasScrollWindow(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.FindAll("tr[data-flare-virtual-spacer='before']").Count > 0;

    private static string EditorValue(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value") ?? "";

    [Fact]
    public void Default_AndAuto_UseTheMeasuredScrollWindow()
    {
        var byDefault = RenderGrid(null);
        Assert.True(HasScrollWindow(byDefault));
        Assert.Equal("1000", byDefault.Find("tr[data-flare-virtual-spacer='before']")
            .GetAttribute("data-flare-window-total"));
        Assert.Equal(15, RowCount(byDefault));

        var auto = RenderGrid(DataGridVirtualizationMode.Auto);
        Assert.True(HasScrollWindow(auto));
        Assert.Equal(15, RowCount(auto));
    }

    [Fact]
    public void ScrollWindow_ForcesTheMeasuredScrollWindow()
    {
        var cut = RenderGrid(DataGridVirtualizationMode.ScrollWindow);
        Assert.True(HasScrollWindow(cut));
        Assert.Equal("0", cut.Find("tr[data-flare-virtual-spacer='before']")
            .GetAttribute("data-flare-window-start"));
        Assert.Equal(15, RowCount(cut));
    }

    [Fact]
    public void Virtualize_ForcesTheFixedItemVirtualizerOnTheSimplePath()
    {
        var cut = RenderGrid(DataGridVirtualizationMode.Virtualize);
        Assert.False(HasScrollWindow(cut));
        // Older TFMs render the whole set before JS measures; the point here is the engine, not the window size.
        Assert.True(RowCount(cut) > 0, "The fixed-item virtualizer renders rows.");
        Assert.Contains("R1", cut.Find("tbody").TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void GroupedGrid_KeepsVirtualizeWhenScrollWindowIsForced()
    {
        var rows = Data.Take(100).ToList();
        var cut = Render<FlareDataGrid<Row>>(p =>
            AddSimpleGrid(p, DataGridVirtualizationMode.ScrollWindow, rows, grouping: Grouping()));

        Assert.False(HasScrollWindow(cut));
        Assert.NotEmpty(cut.FindAll($"tr.{Css.Classes.DataGrid.GroupHeader}"));
    }

    [Fact]
    public async Task SwitchingModesAtRuntime_SwapsTheRendererAndDropsTheOldGeometry()
    {
        var cut = RenderGrid(DataGridVirtualizationMode.Auto);
        Assert.True(HasScrollWindow(cut));
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(400, 420, 16000, 23200, 40d));
        Assert.Equal("400", cut.Find("tr[data-flare-virtual-spacer='before']")
            .GetAttribute("data-flare-window-start"));

        cut.Render(p => AddSimpleGrid(p, DataGridVirtualizationMode.Virtualize));
        Assert.False(HasScrollWindow(cut));
        Assert.True(RowCount(cut) > 0);

        cut.Render(p => AddSimpleGrid(p, DataGridVirtualizationMode.ScrollWindow));
        Assert.True(HasScrollWindow(cut));
        Assert.Equal("0", cut.Find("tr[data-flare-virtual-spacer='before']")
            .GetAttribute("data-flare-window-start"));
        Assert.Equal(15, RowCount(cut));
    }

    [Fact]
    public void SortingAfterSwitchingFromVirtualizeToScrollWindow_DoesNotThrow()
    {
        var cut = RenderGrid(DataGridVirtualizationMode.Virtualize);
        cut.Render(p => AddSimpleGrid(p, DataGridVirtualizationMode.ScrollWindow));

        cut.Find($"th.{Css.Classes.DataGrid.ThSortable}").Click();

        Assert.True(HasScrollWindow(cut));
        Assert.NotEmpty(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    [Fact]
    public async Task VirtualizeMode_CellEditorOpensAndTabStaysInTheRenderedRow()
    {
        var cut = RenderGrid(DataGridVirtualizationMode.Virtualize, Data.Take(100).ToList(), DataGridEditMode.Cell);
        await cut.InvokeAsync(() => cut.Instance.HandleCellActivatedAsync(0, 0, 1, false, false, false, false));
        Assert.Equal("R1", EditorValue(cut));

        await cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync("Tab", false));
        Assert.Equal("1", EditorValue(cut));

        await cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync("Enter", false));
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.EditInput} input"));
    }

    [Fact]
    public void VirtualizeMode_ReplacingItemsWithAppendedRows_KeepsRendering()
    {
        var initial = Data.Take(100).ToList();
        var cut = RenderGrid(DataGridVirtualizationMode.Virtualize, initial);
        var appended = new List<Row>(initial);
        appended.AddRange(Enumerable.Range(101, 50).Select(i => new Row($"R{i}", i)));

        cut.Render(p => AddSimpleGrid(p, DataGridVirtualizationMode.Virtualize, appended));

        Assert.False(HasScrollWindow(cut));
        Assert.Equal("150", cut.Find("table").GetAttribute("aria-rowcount"));
        Assert.True(RowCount(cut) > 0);
    }
}
