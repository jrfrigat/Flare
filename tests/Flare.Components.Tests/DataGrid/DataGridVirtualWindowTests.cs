using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The scroll-driven virtual window starts from an estimate of the visible rows instead of a fixed
/// 200 rows, and it covers only the rows visible at the current scroll position plus overscan on the
/// sides that exist. The spacer rows still hold the extent of the whole set.
/// </summary>
public sealed class DataGridVirtualWindowTests : FlareTestContext
{
    private sealed record Row(string Name, int Qty);

    private static readonly List<Row> Data = Enumerable.Range(1, 1000)
        .Select(i => new Row($"R{i}", i))
        .ToList();

    private static RenderFragment Columns() => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        b.CloseComponent();
    };

    private static int RowCount(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count;

    private static string WindowAttribute(IRenderedComponent<FlareDataGrid<Row>> cut, string name) =>
        cut.Find("tr[data-flare-virtual-spacer='before']").GetAttribute(name)!;

    private static string SpacerStyle(IRenderedComponent<FlareDataGrid<Row>> cut, string side) =>
        cut.Find($"tr[data-flare-virtual-spacer='{side}']").GetAttribute("style")!;

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(
        string? height = null, float? itemSize = null, int? overscan = null, List<Row>? data = null)
        => Render<FlareDataGrid<Row>>(p =>
        {
            p.Add(x => x.Items, data ?? Data)
             .Add(x => x.Virtual, true)
             .Add(x => x.Columns, Columns());
            if (height is not null) p.Add(x => x.Height, height);
            if (itemSize is not null) p.Add(x => x.VirtualItemSize, itemSize.Value);
            if (overscan is not null) p.Add(x => x.OverscanCount, overscan.Value);
        });

    [Fact]
    public void FirstRender_EstimatesVisibleRowsFromHeight_AndRendersOneSidedOverscan()
    {
        // ceil(400px / 40px) = 10 visible rows, plus 5 overscan below; no rows above the top edge.
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);

        Assert.Equal(15, RowCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal("1000", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:39400px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public void FirstRender_WithoutAReadableHeight_UsesTheViewportEstimate()
    {
        // No Height (fill) and a percentage both fall back to the 800px viewport estimate:
        // ceil(800px / 50px) = 16 visible rows, plus 4 overscan = 20 rows.
        var fill = RenderGrid(itemSize: 50f, overscan: 4);
        Assert.Equal(20, RowCount(fill));
        Assert.Equal("1000", WindowAttribute(fill, "data-flare-window-total"));

        var relative = RenderGrid(height: "100%", itemSize: 50f, overscan: 4);
        Assert.Equal(20, RowCount(relative));
    }

    [Fact]
    public async Task ScrollCallback_MovesTheWindowAndKeepsOverscanOnExploredSides()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        Assert.Equal(15, RowCount(cut));

        // Scroll to row 30: 5 overscan above and below 10 visible rows -> rows 25..44.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(30, 10, 40f));
        Assert.Equal(20, RowCount(cut));
        Assert.Equal("25", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("height:1000px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:38200px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.Contains("R26", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("R45", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[^1].TextContent, StringComparison.Ordinal);

        // Back at the top: only the overscan below remains rendered.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(0, 10, 40f));
        Assert.Equal(15, RowCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));

        // At the bottom: no rows below the last one, overscan only above.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(990, 10, 40f));
        Assert.Equal(15, RowCount(cut));
        Assert.Equal("985", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task ScrollCallback_AdoptsTheMeasuredRowHeight()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(30, 10, 40f));
        Assert.Contains("height:1000px", SpacerStyle(cut, "before"), StringComparison.Ordinal);

        // The same position with a measured row height of 30px: 25 rows before and 955 after.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(30, 10, 30f));
        Assert.Contains("height:750px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:28650px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Window_ClampsWhenTheSetShrinks()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(500, 10, 40f));
        Assert.Equal(20, RowCount(cut));

        var smaller = Data.Take(100).ToList();
        cut.Render(p => p
            .Add(x => x.Items, smaller)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));

        Assert.Equal("100", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Contains("R100", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[^1].TextContent, StringComparison.Ordinal);
        Assert.True(RowCount(cut) <= 100);
    }
}
