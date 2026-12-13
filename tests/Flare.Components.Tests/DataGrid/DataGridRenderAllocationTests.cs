using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The remaining per-render work in the grid: the paged window object, the width decisions and the
/// header classes. Each depends on the column set or the page, not on the render, and is built once.
/// </summary>
public sealed class DataGridRenderAllocationTests : FlareTestContext
{
    private sealed record Row(string Name);

    private static List<Row> Rows(int count) =>
        Enumerable.Range(1, count).Select(i => new Row($"row {i:000}")).ToList();

    private static RenderFragment NameColumn(string? width = null) => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        b.AddAttribute(3, "Sortable", true);
        if (width is not null) b.AddAttribute(4, "Width", width);
        b.CloseComponent();
    };

    [Fact]
    public void PagedGridKeepsItsWindowAcrossInternalRenders()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(100))
            .Add(x => x.PageSize, 10)
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.Columns, NameColumn()));

        var builds = cut.Instance.PageWindowBuilds;
        Assert.True(builds > 0, "The page window has to be built at least once.");

        cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[0].Click();
        cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[1].Click();

        Assert.Equal(builds, cut.Instance.PageWindowBuilds);
    }

    [Fact]
    public async Task ChangingThePageBuildsANewWindow()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(100))
            .Add(x => x.PageSize, 10)
            .Add(x => x.Columns, NameColumn()));

        var builds = cut.Instance.PageWindowBuilds;
        await cut.InvokeAsync(() => cut.Instance.GoToPageAsync(1));

        Assert.True(cut.Instance.PageWindowBuilds > builds);
        Assert.Contains("row 011", cut.Markup, StringComparison.Ordinal);
    }

    [Fact]
    public void HeaderClassesFollowTheColumnSetNotTheRender()
    {
        var width = "100px";
        RenderFragment columns = b =>
        {
            b.OpenComponent<FlareColumn<Row>>(0);
            b.AddAttribute(1, "Title", "Name");
            b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
            b.AddAttribute(3, "Sortable", true);
            b.AddAttribute(4, "Width", width);
            b.CloseComponent();
        };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(20))
            .Add(x => x.Columns, columns));

        var builds = cut.Instance.HeaderClassBuilds;
        Assert.True(builds > 0);

        cut.Find($"th.{Css.Classes.DataGrid.ThSortable}").Click();
        Assert.Equal(builds, cut.Instance.HeaderClassBuilds);

        width = "200px";
        cut.Render(p => p.Add(x => x.Columns, columns));
        cut.WaitForAssertion(() => Assert.True(cut.Instance.HeaderClassBuilds > builds,
            "A column change has to rebuild the header classes."));
        Assert.Contains("width:200px", cut.Markup, StringComparison.Ordinal);
    }
}
