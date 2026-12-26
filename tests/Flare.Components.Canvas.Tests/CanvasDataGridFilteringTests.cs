using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Filtering through the simple filter row (text, number, date, select) and through the shared
/// header menu filter, plus the distinct-value cache the select editors and the menu read.
/// </summary>
public sealed class CanvasDataGridFilteringTests : CanvasGridTestContext
{
    [Fact]
    public async Task NumberFilterRowAppliesATypedEqualsFilter()
    {
        var changes = new List<IReadOnlyList<DataGridFilter>>();
        var cut = RenderGrid(configure: p => p.Add(g => g.OnFilterChanged,
            EventCallback.Factory.Create<IReadOnlyList<DataGridFilter>>(this, list => changes.Add(list))));
        var grid = cut.Instance;

        var amountInput = cut.Find(".flare-canvas-grid__filter-cell[data-flare-cgd-col=\"2\"] input");
        Assert.Equal("number", amountInput.GetAttribute("type"));
        amountInput.Input("12.5");

        Assert.Equal(["Alpha"], NamesInWindow(grid));
        var filter = Assert.Single(Assert.Single(changes));
        Assert.Equal("amount", filter.Key);
        Assert.Equal(FilterOperator.Equals, filter.Operator);
        Assert.Equal("12.5", filter.Value);

        amountInput.Input("");
        Assert.Equal(3, grid.RowCount);
        Assert.Empty(Assert.Single(changes, list => list.Count == 0));
    }

    [Fact]
    public async Task DateFilterRowAppliesATypedEqualsFilter()
    {
        var columns = new List<CanvasGridColumn<CanvasRow>>
        {
            new() { Id = "name", Title = "Name", Value = r => r.Name, Width = "120px" },
            new()
            {
                Id = "when", Title = "When", Value = r => r.When, Type = ColumnDataType.Date,
                Filterable = true, FilterDebounceMs = 0, Width = "120px",
            },
        };
        var cut = RenderGrid(columns: columns);
        var grid = cut.Instance;

        var dateInput = cut.Find(".flare-canvas-grid__filter-cell[data-flare-cgd-col=\"1\"] input");
        Assert.Equal("date", dateInput.GetAttribute("type"));
        dateInput.Input("2026-01-02");

        var names = await grid.RequestCanvasWindow(0, 1, 0, 1);
        Assert.Equal(["Alpha"], names);
        Assert.Equal(1, grid.RowCount);
    }

    [Fact]
    public async Task SelectFilterUsesDistinctValuesAndStoresAnInFilter()
    {
        var changes = new List<IReadOnlyList<DataGridFilter>>();
        var columns = BasicColumns();
        columns = [new CanvasGridColumn<CanvasRow>
        {
            Id = "role", Title = "Role", Value = r => r.Role, Filterable = true, FilterType = ColumnFilterType.Select, Width = "140px",
        }];
        var cut = RenderGrid(columns: columns, configure: p => p.Add(g => g.OnFilterChanged,
            EventCallback.Factory.Create<IReadOnlyList<DataGridFilter>>(this, list => changes.Add(list))));
        var grid = cut.Instance;

        var multi = cut.FindComponent<FlareMultiSelect<string>>();
        Assert.Equal(["Designer", "Engineer"], multi.Instance.Items!.ToArray());

        await cut.InvokeAsync(() => multi.Instance.ValuesChanged.InvokeAsync(["Engineer"]));

        Assert.Equal(2, grid.RowCount);
        var filter = Assert.Single(Assert.Single(changes));
        Assert.Equal("role", filter.Key);
        Assert.Equal(FilterOperator.In, filter.Operator);
        Assert.Equal(["Engineer"], filter.Values);

        multi = cut.FindComponent<FlareMultiSelect<string>>();
        Assert.Equal(["Engineer"], multi.Instance.Values!);
        await cut.InvokeAsync(() => multi.Instance.ValuesChanged.InvokeAsync(Array.Empty<string>()));
        Assert.Equal(3, grid.RowCount);
    }

    [Fact]
    public void SelectFilterUsesExplicitFilterOptionsOverDistinctValues()
    {
        var columns = BasicColumns();
        columns = [new CanvasGridColumn<CanvasRow>
        {
            Id = "role", Title = "Role", Value = r => r.Role, Filterable = true, FilterType = ColumnFilterType.Select,
            FilterOptions = ["Manager", "Analyst"], Width = "140px",
        }];
        var cut = RenderGrid(columns: columns);

        var multi = cut.FindComponent<FlareMultiSelect<string>>();
        Assert.Equal(["Manager", "Analyst"], multi.Instance.Items!.ToArray());
    }

    [Fact]
    public void DistinctValuesAreSortedUniqueAndNonEmpty()
    {
        var rows = SampleRows().Append(new CanvasRow { Id = 4, Name = "", Role = "Engineer" }).ToArray();
        var cut = RenderGrid(rows: rows);
        var grid = cut.Instance;

        Assert.Equal(["Alpha", "Alpine", "Beta"], grid.DistinctValues("name"));
        Assert.Empty(grid.DistinctValues("missing"));
        Assert.Equal(["n", "x"], grid.DistinctValues("note"));
    }

    [Fact]
    public void MenuModeRendersDataGridFilterMenuWithItsParameters()
    {
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.FilterMode, DataGridFilterMode.Menu);
            p.Add(g => g.FilterMenuMaxHeight, "12rem");
        });

        var menus = cut.FindComponents<DataGridFilterMenu>();
        Assert.Equal(2, menus.Count);
        var nameMenu = Assert.Single(menus, m => m.Instance.ColumnKey == "name");
        Assert.Equal("Name", nameMenu.Instance.Title);
        Assert.Equal("12rem", nameMenu.Instance.MaxHeight);
        Assert.False(nameMenu.Instance.Active);
        Assert.Empty(cut.FindAll(".flare-canvas-grid__filter-cell"));
    }

    [Fact]
    public void MenuTriggerOpensTheSharedFilterPopup()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.FilterMode, DataGridFilterMode.Menu));
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));

        cut.Find($".flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}").Click();

        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterMenu}"));
    }

    [Fact]
    public async Task ApplyingTheMenuFilterNarrowsRowsRaisesChangedAndMarksTheTrigger()
    {
        var changes = new List<IReadOnlyList<DataGridFilter>>();
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.FilterMode, DataGridFilterMode.Menu);
            p.Add(g => g.OnFilterChanged, EventCallback.Factory.Create<IReadOnlyList<DataGridFilter>>(this, list => changes.Add(list)));
        });
        var grid = cut.Instance;

        cut.Find($".flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}").Click();
        var valueField = cut.FindAll($".{Css.Classes.DataGrid.FilterMenuField}")[2];
        valueField.QuerySelector("input")!.Input("alp");
        var apply = cut.FindAll($".{Css.Classes.DataGrid.FilterMenuActions} button")[^1];
        await cut.InvokeAsync(() => apply.Click());

        Assert.Equal(["Alpha", "Alpine"], NamesInWindow(grid));
        var filter = Assert.Single(Assert.Single(changes));
        Assert.Equal("name", filter.Key);
        Assert.Equal(FilterOperator.Contains, filter.Operator);
        Assert.Equal("alp", filter.Value);
        Assert.Single(cut.FindAll($".{Css.Classes.DataGrid.FilterTriggerActive}"));

        var menu = cut.FindComponent<DataGridFilterMenu>();
        Assert.True(menu.Instance.Active);
        Assert.NotNull(menu.Instance.Filter);

        // Applying an In filter directly from the menu clears and re-filters.
        await cut.InvokeAsync(() => menu.Instance.Applied.InvokeAsync(new DataGridFilter("name", FilterOperator.In, Values: ["Beta"])));
        Assert.Equal(["Beta"], NamesInWindow(grid));
        Assert.Equal(2, changes.Count);
        Assert.Equal(FilterOperator.In, changes[1][0].Operator);
    }

    [Fact]
    public async Task ClearingTheMenuFilterRestoresRows()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.FilterMode, DataGridFilterMode.Menu));
        var grid = cut.Instance;
        var menu = cut.FindComponent<DataGridFilterMenu>();
        await cut.InvokeAsync(() => menu.Instance.Applied.InvokeAsync(new DataGridFilter("name", FilterOperator.Contains, "alp")));
        Assert.Equal(2, grid.RowCount);

        cut.Find($".flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}").Click();
        var clear = cut.FindAll($".{Css.Classes.DataGrid.FilterMenuActions} button")[0];
        await cut.InvokeAsync(() => clear.Click());

        Assert.Equal(3, grid.RowCount);
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.FilterTriggerActive}"));
    }

    [Fact]
    public async Task ClearingAllFiltersAlsoClearsMenuFiltersAndQuickFilter()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.FilterMode, DataGridFilterMode.Menu));
        var grid = cut.Instance;
        var menu = cut.FindComponent<DataGridFilterMenu>();
        await cut.InvokeAsync(() => menu.Instance.Applied.InvokeAsync(new DataGridFilter("name", FilterOperator.Contains, "alp")));
        await cut.InvokeAsync(() => grid.ApplyQuickFilter("Alpha"));
        Assert.Single(NamesInWindow(grid));

        await cut.InvokeAsync(() => grid.ClearAllFiltersAsync());

        Assert.Equal(3, grid.RowCount);
        Assert.False(cut.FindComponent<DataGridFilterMenu>().Instance.Active);
    }

    [Fact]
    public async Task FilterChangedReportsTextFiltersBeforeTypedFilters()
    {
        var changes = new List<IReadOnlyList<DataGridFilter>>();
        var cut = RenderGrid(configure: p => p.Add(g => g.OnFilterChanged,
            EventCallback.Factory.Create<IReadOnlyList<DataGridFilter>>(this, list => changes.Add(list))));
        var grid = cut.Instance;

        cut.Find(".flare-canvas-grid__filter-cell[data-flare-cgd-col=\"1\"] input").Input("a");
        cut.Find(".flare-canvas-grid__filter-cell[data-flare-cgd-col=\"2\"] input").Input("12.5");

        var filters = changes[^1];
        Assert.Equal(2, filters.Count);
        Assert.Equal("name", filters[0].Key);
        Assert.Equal(FilterOperator.Contains, filters[0].Operator);
        Assert.Equal("amount", filters[1].Key);
        Assert.Equal(FilterOperator.Equals, filters[1].Operator);
    }
}
