using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// A typed column keeps its value type through the grid's projection: sorting and filtering use the
/// native values, and the column behaves like an ordinary one for heading, formatting and rendering.
/// </summary>
public sealed class DataGridTypedColumnTests : FlareTestContext
{
    private sealed record Employee(string Name, decimal Salary, DateTime Hired, int Score);

    private static readonly List<Employee> Employees =
    [
        new("Alice", 90000m, new DateTime(2021, 3, 14), 92),
        new("Bob", 70000m, new DateTime(2019, 11, 2), 78),
        new("Carol", 120000m, new DateTime(2022, 6, 30), 85),
        new("Dave", 70000m, new DateTime(2020, 1, 20), 60),
    ];

    private static RenderFragment Columns() => b =>
    {
        b.OpenComponent<FlareTypedColumn<Employee, string>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Employee, string>)(e => e.Name));
        b.AddAttribute(3, "Sortable", true);
        b.CloseComponent();

        b.OpenComponent<FlareTypedColumn<Employee, decimal>>(4);
        b.AddAttribute(5, "Title", "Salary");
        b.AddAttribute(6, "Field", (Func<Employee, decimal>)(e => e.Salary));
        b.AddAttribute(7, "Sortable", true);
        b.AddAttribute(8, "Filterable", true);
        b.CloseComponent();

        b.OpenComponent<FlareTypedColumn<Employee, DateTime>>(9);
        b.AddAttribute(10, "Title", "Hired");
        b.AddAttribute(11, "Field", (Func<Employee, DateTime>)(e => e.Hired));
        b.AddAttribute(12, "Sortable", true);
        b.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Employee>> RenderGrid()
        => Render<FlareDataGrid<Employee>>(p => p
            .Add(x => x.Items, Employees)
            .Add(x => x.Columns, Columns()));

    private static string FirstColumn(IRenderedComponent<FlareDataGrid<Employee>> cut) =>
        string.Join("|", cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Select(r => r.QuerySelectorAll("td")[0].TextContent.Trim()));

    private static void ClickHeader(IRenderedComponent<FlareDataGrid<Employee>> cut, string title)
        => cut.FindAll($"th.{Css.Classes.DataGrid.ThSortable}").First(t => t.TextContent.Contains(title, StringComparison.Ordinal)).Click();

    [Fact]
    public void TypedDecimalColumn_SortsAscendingThenDescending()
    {
        var cut = RenderGrid();

        ClickHeader(cut, "Salary");
        Assert.Equal("Bob|Dave|Alice|Carol", FirstColumn(cut));

        ClickHeader(cut, "Salary");
        Assert.Equal("Carol|Alice|Bob|Dave", FirstColumn(cut));
    }

    [Fact]
    public void TypedDateTimeColumn_SortsChronologically()
    {
        var cut = RenderGrid();

        ClickHeader(cut, "Hired");
        Assert.Equal("Bob|Dave|Alice|Carol", FirstColumn(cut));

        ClickHeader(cut, "Hired");
        Assert.Equal("Carol|Alice|Dave|Bob", FirstColumn(cut));
    }

    [Fact]
    public async Task TypedColumn_AppliesStructuredFilterThroughThePipeline()
    {
        var cut = RenderGrid();

        await cut.InvokeAsync(() => cut.Instance.ApplyAdvancedFilter(new DataGridFilterGroup(
            false, [new DataGridFilter("Salary", FilterOperator.GreaterThan, "80000")], [])));

        Assert.Equal("Alice|Carol", FirstColumn(cut));
    }

    [Fact]
    public async Task TypedColumn_SimpleTextFilterMatchesFormattedValue()
    {
        var cut = RenderGrid();

        await cut.InvokeAsync(() => cut.Instance.FilterByAsync("Salary", "70"));

        Assert.Equal("Bob|Dave", FirstColumn(cut));
    }

    [Fact]
    public async Task TypedColumn_QuickFilterUsesTypedText()
    {
        var cut = RenderGrid();

        await cut.InvokeAsync(() => cut.Instance.ApplyQuickFilter("ali"));
        Assert.Equal("Alice", FirstColumn(cut));

        await cut.InvokeAsync(() => cut.Instance.ApplyQuickFilter("120"));
        Assert.Equal("Carol", FirstColumn(cut));
    }
}
