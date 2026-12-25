using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// A field declared inside a composite column is a first-class sortable/filterable column through its
/// Host/Field key, so its SortComparison and FilterFunc must reach the pipeline like they do on a
/// regular FlareColumn.
/// </summary>
public sealed class DataGridCompositeStrategyTests : FlareTestContext
{
    private sealed record Person(string Name, string City);

    private static readonly Person[] People =
    [
        new("Alice", "Berlin"),
        new("Bob", "Paris"),
        new("Carol", "Athens"),
    ];

    private static readonly Dictionary<string, int> CityRank = new(StringComparer.Ordinal)
    {
        ["Paris"] = 0,
        ["Berlin"] = 1,
        ["Athens"] = 2,
    };

    private static RenderFragment Columns(Comparison<Person>? sortComparison = null,
        Func<Person, string, bool>? filterFunc = null) => cols =>
    {
        cols.OpenComponent<FlareColumn<Person>>(0);
        cols.AddAttribute(1, "Title", "Employee");
        cols.AddAttribute(2, "Composite", (RenderFragment)(comp =>
        {
            comp.OpenComponent<FlareColumnRow>(0);
            comp.AddAttribute(1, "ChildContent", (RenderFragment)(r =>
            {
                r.OpenComponent<FlareColumn<Person>>(0);
                r.AddAttribute(1, "Title", "Name");
                r.AddAttribute(2, "Field", (Func<Person, object?>)(p => p.Name));
                r.CloseComponent();

                r.OpenComponent<FlareColumn<Person>>(10);
                r.AddAttribute(11, "Title", "City");
                r.AddAttribute(12, "Field", (Func<Person, object?>)(p => p.City));
                r.AddAttribute(13, "Sortable", true);
                r.AddAttribute(14, "Filterable", true);
                r.AddAttribute(15, "FilterDebounceMs", 0);
                if (sortComparison is not null) r.AddAttribute(16, "SortComparison", sortComparison);
                if (filterFunc is not null) r.AddAttribute(17, "FilterFunc", filterFunc);
                r.CloseComponent();
            }));
            comp.CloseComponent();
        }));
        cols.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Person>> RenderComposite(
        Comparison<Person>? sortComparison = null, Func<Person, string, bool>? filterFunc = null)
        => Render<FlareDataGrid<Person>>(p => p
            .Add(x => x.Items, People)
            .Add(x => x.Columns, Columns(sortComparison, filterFunc)));

    private static string FirstNames(IRenderedComponent<FlareDataGrid<Person>> cut) =>
        string.Join("|", cut.FindAll($"tr.{Css.Classes.DataGrid.RecordRow}")
            .Select(r => r.QuerySelectorAll($"td.{Css.Classes.DataGrid.TdComposite}")[0].TextContent.Trim()));

    [Fact]
    public void CompositeField_SortComparisonOrdersRecords()
    {
        var cut = RenderComposite(sortComparison: (a, b) => CityRank[a.City].CompareTo(CityRank[b.City]));
        var cityTh = cut.FindAll($"th.{Css.Classes.DataGrid.ThComposite}").First(t => t.TextContent.Contains("City"));

        cityTh.Click();
        Assert.Equal("Bob|Alice|Carol", FirstNames(cut));

        cut.FindAll($"th.{Css.Classes.DataGrid.ThComposite}").First(t => t.TextContent.Contains("City")).Click();
        Assert.Equal("Carol|Alice|Bob", FirstNames(cut));
    }

    [Fact]
    public void CompositeField_FilterFuncFiltersRecords()
    {
        Func<Person, string, bool> filter = (p, text) => text.Equals("europe", StringComparison.OrdinalIgnoreCase)
            ? p.City is "Berlin" or "Paris"
            : p.City.Equals(text, StringComparison.OrdinalIgnoreCase);
        var cut = RenderComposite(filterFunc: filter);
        Assert.Equal(3, cut.FindAll($"tr.{Css.Classes.DataGrid.RecordFirst}").Count);

        var cityTh = cut.FindAll($"th.{Css.Classes.DataGrid.ThComposite}").First(t => t.TextContent.Contains("City"));
        var input = cityTh.QuerySelector($".{Css.Classes.DataGrid.CompositeFilter} input");
        Assert.NotNull(input);
        input!.Input("europe");

        var records = cut.FindAll($"tr.{Css.Classes.DataGrid.RecordFirst}");
        Assert.Equal(2, records.Count);
        Assert.DoesNotContain("Carol", cut.Markup);
        Assert.Contains("Alice", cut.Markup);
        Assert.Contains("Bob", cut.Markup);
    }
}
