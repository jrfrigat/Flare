using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Grouped lines are rebuilt when the data, the page window, the collapsed set or the grouping
/// configuration changes - not on every render the grid causes for itself. The old builder regrouped
/// the whole page and recomputed every aggregate on each selection click.
/// </summary>
public sealed class DataGridGroupingCacheTests : FlareTestContext
{
    private sealed record Row(string Name);

    private static List<Row> Rows(int count) =>
        Enumerable.Range(1, count).Select(i => new Row($"row {i:000}")).ToList();

    private static RenderFragment NameColumn() => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        b.CloseComponent();
    };

    private static RenderFragment GroupByLength() => b =>
    {
        b.OpenComponent<DataGridGroup<Row>>(0);
        b.AddAttribute(1, "Key", "Length");
        b.AddAttribute(2, "Selector", (Func<Row, object?>)(r => r.Name.Length));
        b.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> GroupedGrid()
        => Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(20))
            .Add(x => x.SelectionMode, SelectionMode.Single)
            .Add(x => x.Grouping, GroupByLength())
            .Add(x => x.Columns, NameColumn()));

    [Fact]
    public void AGroupInternalRenderKeepsTheLines()
    {
        var cut = GroupedGrid();
        var builds = cut.Instance.GroupLinesBuildCount;
        Assert.True(builds > 0, "The grouped lines have to be built at least once.");

        cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[0].Click();
        cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[1].Click();

        Assert.Equal(builds, cut.Instance.GroupLinesBuildCount);
    }

    [Fact]
    public void TogglingAGroupRebuildsTheLines()
    {
        var cut = GroupedGrid();
        var builds = cut.Instance.GroupLinesBuildCount;

        cut.Find($"button.{Css.Classes.DataGrid.GroupToggle}").Click();

        Assert.True(cut.Instance.GroupLinesBuildCount > builds,
            "Collapsing a group changes which lines exist.");
    }

    [Fact]
    public void NewDataRebuildsTheLines()
    {
        var cut = GroupedGrid();
        var builds = cut.Instance.GroupLinesBuildCount;

        cut.Render(p => p.Add(x => x.Items, Rows(10)));

        Assert.True(cut.Instance.GroupLinesBuildCount > builds,
            "A new source produces new groups.");
    }
}
