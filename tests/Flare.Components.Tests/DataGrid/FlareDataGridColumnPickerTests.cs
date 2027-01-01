using System.Globalization;
using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

public partial class FlareDataGridColumnPickerTests : FlareTestContext
{
    [Fact]
    public void Default_RendersDatagridElement()
    {
        var cut = Render<FlareDataGrid<string>>();

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Root}"));
    }

    [Fact]
    public void Items_RendersDataRows()
    {
        var items = new[] { "Alpha", "Beta", "Gamma" };
        var cut = Render<FlareDataGrid<string>>(p => p
            .Add(x => x.Items, items));

        Assert.Equal(3, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public void PageSize_5_LimitsDisplayedRows()
    {
        var items = Enumerable.Range(1, 20).Select(i => $"Item {i}").ToArray();
        var cut = Render<FlareDataGrid<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.PageSize, 5));

        Assert.Equal(5, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    // Builds a <Grouping> fragment of <DataGridGroup> children (the post-refactor grouping API).
    private static RenderFragment GroupingFor<T>(params (string Key, Func<T, object?> Selector)[] levels) => b =>
    {
        var seq = 0;
        foreach (var (key, selector) in levels)
        {
            b.OpenComponent<DataGridGroup<T>>(seq++);
            b.AddAttribute(seq++, "Key", key);
            b.AddAttribute(seq++, "Selector", selector);
            b.CloseComponent();
        }
    };

    [Fact]
    public void Groups_SingleLevel_RendersGroupHeaderRows()
    {
        var items = new[] { "Apple", "Avocado", "Banana" };
        var cut = Render<FlareDataGrid<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.Grouping, GroupingFor<string>(("Letter", s => s.StartsWith("A") ? "A" : "B"))));

        Assert.NotEmpty(cut.FindAll($"tr.{Css.Classes.DataGrid.GroupHeader}"));
    }

    private record GroupedPerson(string Role, string City, int Score);

    private static readonly GroupedPerson[] _grouped =
    [
        new("Eng", "Berlin", 90),
        new("Eng", "Berlin", 80),
        new("Eng", "Paris", 70),
        new("QA", "Paris", 60),
    ];

    [Fact]
    public void Groups_NestedLevels_RenderHeadersForEachLevel()
    {
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.Grouping, GroupingFor<GroupedPerson>(
                ("Role", g => g.Role),
                ("City", g => g.City))));

        // 2 roles (Eng, QA) + 3 cities (Berlin, Paris under Eng; Paris under QA) = 5 group headers.
        Assert.Equal(5, cut.FindAll($"tr.{Css.Classes.DataGrid.GroupHeader}").Count);
        // All data rows still render under their leaf groups.
        Assert.Equal(4, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public void Groups_WithAggregates_RenderAggregateChips()
    {
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.Grouping, GroupingFor<GroupedPerson>(("Role", g => g.Role)))
            .Add(x => x.Aggregates, new[]
            {
                new AggregateDefinition<GroupedPerson> { ColumnTitle = "Max", Type = AggregateType.Max, ValueSelector = g => g.Score, Format = "N0" },
            }));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.GroupAggregate}"));
    }

    [Fact]
    public void Groups_ClickHeader_CollapsesChildRows()
    {
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.Grouping, GroupingFor<GroupedPerson>(("Role", g => g.Role))));

        Assert.Equal(4, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);

        // Collapse the first group (Eng, 3 rows) -> only the QA group's 1 row remains.
        cut.FindAll($"button.{Css.Classes.DataGrid.GroupToggle}")[0].Click();

        Assert.Single(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    // The Select filter applies on selection; the text/number filter row is debounced, so the
    // columns set FilterDebounceMs=0 to keep the tests synchronous.
    private RenderFragment FilterableGrid(bool showFilterBuilder = false) => b =>
    {
        b.OpenComponent<FlareDataGrid<GroupedPerson>>(0);
        b.AddAttribute(1, "Items", _grouped.AsEnumerable());
        if (showFilterBuilder)
        {
            // The builder resolves the grid from the cascade (ToolbarContent) - no explicit wiring.
            b.AddAttribute(2, "ToolbarContent", (RenderFragment)(tb =>
            {
                tb.OpenComponent<DataGridFilterBuilder<GroupedPerson>>(0);
                tb.CloseComponent();
            }));
        }
        b.AddAttribute(3, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<GroupedPerson>>(10);
            inner.AddAttribute(11, "Title", "Role");
            inner.AddAttribute(12, "Field", (Func<GroupedPerson, object?>)(p => p.Role));
            inner.AddAttribute(13, "Filterable", true);
            inner.AddAttribute(14, "FilterType", ColumnFilterType.Select);
            inner.CloseComponent();

            inner.OpenComponent<FlareColumn<GroupedPerson>>(20);
            inner.AddAttribute(21, "Title", "Score");
            inner.AddAttribute(22, "Field", (Func<GroupedPerson, object?>)(p => p.Score));
            inner.AddAttribute(23, "Filterable", true);
            inner.AddAttribute(24, "FilterType", ColumnFilterType.Number);
            inner.AddAttribute(25, "FilterDebounceMs", 0);
            inner.CloseComponent();
        }));
        b.CloseComponent();
    };

    // FlareSelect is a custom popover (not a native <select>): open the control, then click the
    // option by its visible text. Operator labels use the same FlareStrings the component renders.
    private static void PickSelect(IRenderedComponent<IComponent> cut, string scope, string optionText, bool last = false)
    {
        var controls = cut.FindAll($"{scope} .{Css.Classes.Select.Control}");
        (last ? controls[controls.Count - 1] : controls[0]).Click();
        cut.FindAll($"{scope} .{Css.Classes.Select.Option}")
            .First(o => o.TextContent.Trim() == optionText)
            .Click();
    }

    [Fact]
    public void SelectFilter_RendersMultiSelectWithDistinctValues()
    {
        var cut = Render(FilterableGrid());

        // The Select filter reuses FlareMultiSelect.
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.FilterTh} .{Css.Classes.Multiselect.Root}"));
        // Open the dropdown: 2 distinct roles (Eng, QA).
        cut.Find($".{Css.Classes.Multiselect.Control}").Click();
        Assert.Equal(2, cut.FindAll($".{Css.Classes.Multiselect.Option}").Count);
    }

    [Fact]
    public void SelectFilter_FiltersRowsOnSelection()
    {
        var cut = Render(FilterableGrid());

        Assert.Equal(4, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);

        cut.Find($".{Css.Classes.Multiselect.Control}").Click();
        cut.FindAll($".{Css.Classes.Multiselect.Option}").First(o => o.TextContent.Contains("QA")).Click();

        Assert.Single(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    [Fact]
    public void FilterBuilder_ToggleButton_OpensPanelWithOneCondition()
    {
        var cut = Render(FilterableGrid(showFilterBuilder: true));

        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderPanel}"));

        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderPanel}"));
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderRow}"));
    }

    [Fact]
    public void FilterBuilder_ApplyGreaterThan_FiltersRows()
    {
        var cut = Render(FilterableGrid(showFilterBuilder: true));
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        // Configure: Score greater-than 75 -> of {90,80,70,60} only 90 and 80 qualify.
        // Column + operator reuse FlareSelect (custom popover); value reuses FlareField.
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderField}", "Score");
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderOp}", FlareStrings.DataGrid_OpGreaterThan);
        cut.Find($".{Css.Classes.DataGrid.FilterBuilderValue} .{Css.Classes.Input.Control}").Input("75");
        // Actions order: Clear, Apply -> Apply is the last button.
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderActions} button").Last().Click();

        Assert.Equal(2, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public void FilterBuilder_DefaultField_FiltersWithoutReselecting()
    {
        // The first condition defaults its field to the first column (Role); the user only sets
        // the value and applies, without touching the field dropdown.
        var cut = Render(FilterableGrid(showFilterBuilder: true));
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        cut.Find($".{Css.Classes.DataGrid.FilterBuilderValue} .{Css.Classes.Input.Control}").Input("QA");
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderActions} button").Last().Click(); // Apply

        Assert.Single(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    [Fact]
    public void FilterBuilder_Connector_TogglesAndOr()
    {
        var cut = Render(FilterableGrid(showFilterBuilder: true));
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        var connector = cut.Find($".{Css.Classes.DataGrid.FilterBuilderConnector}");
        Assert.Equal(FlareStrings.DataGrid_And, connector.TextContent.Trim());

        connector.Click();
        Assert.Equal(FlareStrings.DataGrid_Or, cut.Find($".{Css.Classes.DataGrid.FilterBuilderConnector}").TextContent.Trim());
    }

    [Fact]
    public void FilterBuilder_AddGroup_AddsNestedGroup()
    {
        var cut = Render(FilterableGrid(showFilterBuilder: true));
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderGroup}"));

        // Group head buttons: [0] connector, [1] add condition, [2] add group.
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderGroupHead} button")[2].Click();

        Assert.Equal(2, cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderGroup}").Count);
    }

    [Fact]
    public void FilterBuilder_NestedOrGroup_FiltersRows()
    {
        var cut = Render(FilterableGrid(showFilterBuilder: true));
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();

        // Root condition: Score >= 90 (matches the single 90 row).
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderField}", "Score");
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderOp}", FlareStrings.DataGrid_OpGreaterOrEqual);
        cut.Find($".{Css.Classes.DataGrid.FilterBuilderValue} .{Css.Classes.Input.Control}").Input("90");

        // Add a nested group, set it to OR, add a condition Score <= 60 (matches the single 60 row).
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderGroupHead} button")[2].Click(); // add group
        // The nested group is the 2nd group; toggle its connector to Or.
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderConnector}")[1].Click();
        // Configure the nested condition (last field/op/value belong to the new group's seeded row).
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderField}", "Score", last: true);
        PickSelect(cut, $".{Css.Classes.DataGrid.FilterBuilderOp}", FlareStrings.DataGrid_OpLessOrEqual, last: true);
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderValue} .{Css.Classes.Input.Control}").Last().Input("60");

        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderActions} button").Last().Click(); // Apply

        // Root is AND of [Score>=90] and [OR group: Score<=60]. No row is both >=90 and <=60.
        Assert.Empty(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    private static RenderFragment GroupedCols => inner =>
    {
        inner.OpenComponent<FlareColumn<GroupedPerson>>(0);
        inner.AddAttribute(1, "Title", "Role");
        inner.AddAttribute(2, "Field", (Func<GroupedPerson, object?>)(p => p.Role));
        inner.CloseComponent();
    };
}
