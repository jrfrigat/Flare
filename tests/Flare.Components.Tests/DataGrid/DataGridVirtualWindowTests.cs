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

    private static RenderFragment EditableColumns() => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        b.AddAttribute(3, "Editable", true);
        b.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderEditableVirtualGrid(List<Row>? data = null)
        => Render<FlareDataGrid<Row>>(p =>
        {
            p.Add(x => x.Items, data ?? Data)
             .Add(x => x.Virtual, true)
             .Add(x => x.Height, "400px")
             .Add(x => x.VirtualItemSize, 40f)
             .Add(x => x.OverscanCount, 5)
             .Add(x => x.EditMode, DataGridEditMode.Cell)
             .Add(x => x.Columns, EditableColumns());
        });

    private static string EditorValue(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        cut.Find($".{Css.Classes.DataGrid.EditInput} input").GetAttribute("value") ?? "";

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

    [Fact]
    public async Task GeometryCallback_RendersTheExactRangeAndSpacerHeights()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);

        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(30, 52, 1234.5, 28900.25, 40d));

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}");
        Assert.Equal(22, rows.Count);
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("R31", rows[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("R52", rows[^1].TextContent, StringComparison.Ordinal);
        Assert.Contains("height:1234.5px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:28900.25px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GeometryCallback_ClampsTheRangeAndRejectsInvalidHeights()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);

        // The end past the set is clamped, NaN and negative spacer heights become zero.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(950, 5000, double.NaN, -12.5, 40d));
        Assert.Equal("950", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(50, RowCount(cut));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);

        // An end before the start still leaves one row so the window can be measured.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(700, 650, 10, 20, 40d));
        Assert.Equal("700", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(1, RowCount(cut));
        Assert.Contains("R701", cut.Find($"tr.{Css.Classes.DataGrid.Row}").TextContent, StringComparison.Ordinal);
        Assert.Contains("height:10px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:20px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task EmptySet_RendersZeroHeightSpacersAndIgnoresGeometry()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5, data: []);

        Assert.Equal(0, RowCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);

        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(10, 20, 100, 200, 40d));
        Assert.Equal(0, RowCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);

        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(0, 10, 40f));
        Assert.Equal(0, RowCount(cut));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task MeasuredGeometry_IsClampedToTheNewSetWhenTheRowSetShrinks()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(30, 45, 1200, 38000, 40d));
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        var before = cut.Find("tr[data-flare-virtual-spacer='before']");
        Assert.Equal("5", before.GetAttribute("data-flare-window-overscan"));
        var revision = before.GetAttribute("data-flare-window-revision");

        var smaller = Data.Take(100).ToList();
        cut.Render(p => p
            .Add(x => x.Items, smaller)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));

        // The old geometry belongs to the previous set: the same slice is clamped to the new total
        // with estimate spacers and the revision marker moves so JS rebuilds its height cache.
        Assert.Equal("100", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("height:1200px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:2200px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.NotEqual(revision, cut.Find("tr[data-flare-virtual-spacer='before']").GetAttribute("data-flare-window-revision"));
    }

    [Fact]
    public async Task GeometryCallback_KeepsWindowAndExtendsTrailingSpacerWhenRowsAreAppended()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(30, 45, 1200, 38000, 40d));
        var revision = WindowAttribute(cut, "data-flare-window-revision");

        var appended = new List<Row>(Data);
        appended.AddRange(Enumerable.Range(1001, 200).Select(i => new Row($"R{i}", i)));
        cut.Render(p => p
            .Add(x => x.Items, appended)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));

        Assert.Equal("1200", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(15, RowCount(cut));
        Assert.Contains("height:1200px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:46000px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.Equal(revision, WindowAttribute(cut, "data-flare-window-revision"));
    }

    [Fact]
    public async Task GeometryCallback_KeepsTheWindowButBumpsRevisionWhenRowsAreReplaced()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(30, 45, 1200, 38000, 40d));
        var revision = WindowAttribute(cut, "data-flare-window-revision");

        var replacement = Enumerable.Range(1, 1000).Select(i => new Row($"X{i}", i)).ToList();
        cut.Render(p => p
            .Add(x => x.Items, replacement)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));

        Assert.Equal("1000", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("X31", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[0].TextContent, StringComparison.Ordinal);
        Assert.NotEqual(revision, WindowAttribute(cut, "data-flare-window-revision"));
    }

    [Fact]
    public async Task EmptySet_ForgetsGeometrySoNewDataStartsAtTheTop()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(500, 520, 20000, 19200, 40d));

        cut.Render(p => p
            .Add(x => x.Items, new List<Row>())
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-total"));

        cut.Render(p => p
            .Add(x => x.Items, Data)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));
        Assert.Equal("1000", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
    }

    [Fact]
    public async Task EmptySet_ForgetsTheLegacyUniformScrollPositionToo()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowScroll(500, 10, 40f));
        Assert.Equal("495", WindowAttribute(cut, "data-flare-window-start"));

        cut.Render(p => p
            .Add(x => x.Items, new List<Row>())
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-total"));

        cut.Render(p => p
            .Add(x => x.Items, Data)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));
        Assert.Equal("1000", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Contains("R1", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[0].TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ShrinkWhileScrolled_KeepsTheOldWindowClampedToTheNewSet()
    {
        var cut = RenderGrid(height: "400px", itemSize: 40f, overscan: 5);
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(430, 560, 17200, 17600, 40d));

        var smaller = Data.Take(200).ToList();
        cut.Render(p => p
            .Add(x => x.Items, smaller)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));

        Assert.Equal("200", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("70", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(130, RowCount(cut));
        Assert.Contains("height:2800px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.Contains("R71", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("R200", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}")[^1].TextContent, StringComparison.Ordinal);

        var tiny = Data.Take(10).ToList();
        cut.Render(p => p
            .Add(x => x.Items, tiny)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.Columns, Columns()));
        Assert.Equal("10", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(10, RowCount(cut));
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task SmallSetWithoutGeometry_CellEditMovesAcrossRenderedRows()
    {
        var cut = RenderEditableVirtualGrid(Data.Take(10).ToList());
        Assert.Equal(10, RowCount(cut));
        await cut.InvokeAsync(() => cut.Instance.HandleCellActivatedAsync(0, 0, 1, false, false, false, false));
        Assert.Equal("R1", EditorValue(cut));

        await cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync("Enter", false));
        Assert.Equal("R2", EditorValue(cut));
    }

    [Fact]
    public async Task AppendOnlyAfterGeometry_KeepsCellEditNavigationWorking()
    {
        var cut = RenderEditableVirtualGrid();
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(0, 15, 0, 39400, 40d));
        await cut.InvokeAsync(() => cut.Instance.HandleCellActivatedAsync(0, 0, 1, false, false, false, false));
        Assert.Equal("R1", EditorValue(cut));
        await cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync("Enter", false));
        Assert.Equal("R2", EditorValue(cut));

        var appended = new List<Row>(Data);
        appended.AddRange(Enumerable.Range(1001, 200).Select(i => new Row($"R{i}", i)));
        cut.Render(p => p
            .Add(x => x.Items, appended)
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "400px")
            .Add(x => x.VirtualItemSize, 40f)
            .Add(x => x.OverscanCount, 5)
            .Add(x => x.EditMode, DataGridEditMode.Cell)
            .Add(x => x.Columns, EditableColumns()));
        Assert.Equal("1200", WindowAttribute(cut, "data-flare-window-total"));

        await cut.InvokeAsync(() => cut.Instance.HandleCellEditorKeyAsync("Enter", false));
        Assert.Equal("R3", EditorValue(cut));
    }
}
