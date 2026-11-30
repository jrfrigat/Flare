using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

public class FlareDataGridQuickFilterTests : FlareTestContext
{
    private record Row(string Name, string City);
    private static readonly Row[] _data = [new("Alice", "Berlin"), new("Bob", "London"), new("Carol", "Berlin")];

    private static RenderFragment Cols() => inner =>
    {
        inner.OpenComponent<FlareColumn<Row>>(10); inner.AddAttribute(11, "Title", "Name");
        inner.AddAttribute(12, "Field", (Func<Row, object?>)(r => r.Name)); inner.CloseComponent();
        inner.OpenComponent<FlareColumn<Row>>(20); inner.AddAttribute(21, "Title", "City");
        inner.AddAttribute(22, "Field", (Func<Row, object?>)(r => r.City)); inner.CloseComponent();
    };

    // A grid whose toolbar carries the quick filter, which resolves the grid through the cascade.
    private static RenderFragment GridWithQuickFilter(int debounceMs) => b =>
    {
        b.OpenComponent<FlareDataGrid<Row>>(0);
        b.AddAttribute(1, "Items", _data.AsEnumerable());
        b.AddAttribute(2, "Columns", Cols());
        b.AddAttribute(3, "ToolbarContent", (RenderFragment)(toolbar =>
        {
            toolbar.OpenComponent<FlareDataGridQuickFilter<Row>>(10);
            toolbar.AddAttribute(11, "DebounceMs", debounceMs);
            toolbar.CloseComponent();
        }));
        b.CloseComponent();
    };

    private static string InputSelector => $".{Css.Classes.DataGrid.Toolbar} input";

    [Fact]
    public async Task ApplyQuickFilter_MatchesAnyColumn_AndClears()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _data.AsEnumerable())
            .Add(x => x.Columns, Cols()));

        await cut.InvokeAsync(() => cut.Instance.ApplyQuickFilter("berlin")); // City match, case-insensitive
        Assert.Equal(2, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);

        await cut.InvokeAsync(() => cut.Instance.ApplyQuickFilter(null)); // clear
        Assert.Equal(3, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public void QuickFilterComponent_RendersSearchInput()
    {
        var cut = Render<FlareDataGridQuickFilter<Row>>(p => p.Add(x => x.DebounceMs, 0));
        Assert.NotEmpty(cut.FindAll("input"));
    }

    [Fact]
    public async Task ClearingDuringTyping_EmptiesTheBox_AndStaysCleared()
    {
        var cut = Render(GridWithQuickFilter(200));
        cut.Find(InputSelector).Input("ber");

        var grid = cut.FindComponent<FlareDataGrid<Row>>();
        await cut.InvokeAsync(() => grid.Instance.ClearAllFiltersAsync());

        cut.WaitForAssertion(() =>
            Assert.True(string.IsNullOrEmpty(cut.Find(InputSelector).GetAttribute("value"))));
        Assert.Equal(3, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);

        // Nothing comes back when the debounce would have fired.
        await Task.Delay(500, Xunit.TestContext.Current.CancellationToken);
        Assert.True(string.IsNullOrEmpty(cut.Find(InputSelector).GetAttribute("value")));
        Assert.Equal(3, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public async Task ExternalQuickFilter_ReplacesThePendingDraft()
    {
        var cut = Render(GridWithQuickFilter(200));
        cut.Find(InputSelector).Input("ber");

        var grid = cut.FindComponent<FlareDataGrid<Row>>();
        await cut.InvokeAsync(() => grid.Instance.ApplyQuickFilter("lon"));

        cut.WaitForAssertion(() => Assert.Equal("lon", cut.Find(InputSelector).GetAttribute("value")));
        Assert.Single(cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}"));

        // The canceled draft must not come back after its debounce.
        await Task.Delay(500, Xunit.TestContext.Current.CancellationToken);
        Assert.Equal("lon", cut.Find(InputSelector).GetAttribute("value"));
        Assert.Single(cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}"));
    }

    [Fact]
    public async Task AlreadyActiveQuickFilter_SeedsTheBoxWhenItMounts()
    {
        var cut = Render<LateFilterHost>();
        await cut.InvokeAsync(() => cut.Instance.Grid!.ApplyQuickFilter("ber"));
        Assert.Equal(2, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);

        cut.Instance.ShowFilter = true;
        cut.Render();

        Assert.Equal("ber", cut.Find("input").GetAttribute("value"));
        Assert.Equal(2, cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}").Count);
    }

    // A host that mounts the quick filter only on a later render, after the grid already has a quick
    // filter text. This is the case the box used to miss because it only synced on a change.
    private sealed class LateFilterHost : ComponentBase
    {
        public FlareDataGrid<Row>? Grid;
        public bool ShowFilter;

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent<FlareDataGrid<Row>>(0);
            builder.AddAttribute(1, "Items", _data.AsEnumerable());
            builder.AddAttribute(2, "Columns", Cols());
            builder.AddComponentReferenceCapture(3, r => Grid = (FlareDataGrid<Row>)r);
            builder.CloseComponent();

            if (ShowFilter)
            {
                builder.OpenComponent<FlareDataGridQuickFilter<Row>>(4);
                builder.AddAttribute(5, "Grid", Grid);
                builder.AddAttribute(6, "DebounceMs", 0);
                builder.CloseComponent();
            }
        }
    }
}
