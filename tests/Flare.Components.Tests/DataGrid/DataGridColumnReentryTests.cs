using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

/// <summary>
/// A grid re-render must not re-execute the caller's column descriptor fragment. Doing so creates fresh
/// delegates and filter arrays, and their parameter notifications schedule another grid render forever.
/// </summary>
public sealed class DataGridColumnReentryTests : FlareTestContext
{
    private sealed record Row(string Name);

    private static readonly Row[] _rows = [new("Alpha")];

    private sealed class DynamicColumnsHost : ComponentBase
    {
        [Parameter] public int Version { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            b.OpenComponent<FlareDataGrid<Row>>(0);
            b.AddComponentParameter(1, nameof(FlareDataGrid<Row>.Items), _rows);
            b.AddComponentParameter(2, nameof(FlareDataGrid<Row>.Columns), (RenderFragment)(cols =>
            {
                var version = Version;
                cols.OpenComponent<FlareColumn<Row>>(10);
                cols.AddComponentParameter(11, nameof(FlareColumnBase.Title), "Name");
                cols.AddComponentParameter(12, nameof(FlareColumn<Row>.Field),
                    (Func<Row, object?>)(row => $"{row.Name} {version}"));
                cols.AddComponentParameter(13, nameof(FlareColumn<Row>.Filterable), true);
                cols.AddComponentParameter(14, nameof(FlareColumn<Row>.FilterType), ColumnFilterType.Select);
                cols.AddComponentParameter(15, nameof(FlareColumn<Row>.FilterOptions), new[] { "A", "B" });
                cols.CloseComponent();
            }));
            b.CloseComponent();
        }
    }

    [Fact]
    public void AChangedDynamicColumn_ConvergesAfterOneProjectionRebuild()
    {
        var cut = Render<DynamicColumnsHost>(p => p.Add(x => x.Version, 1));
        var grid = cut.FindComponent<FlareDataGrid<Row>>().Instance;
        var before = grid.ColumnRebuildCount;

        Assert.Contains("Alpha 1", cut.Markup, StringComparison.Ordinal);

        cut.Render(p => p.Add(x => x.Version, 2));

        Assert.Contains("Alpha 2", cut.Markup, StringComparison.Ordinal);
        Assert.Equal(before + 1, grid.ColumnRebuildCount);
    }

    [Fact]
    public void AGridInternalRenderKeepsTheColumnDescriptorFragment()
    {
        var descriptorRenders = 0;
        RenderFragment columns = cols =>
        {
            descriptorRenders++;
            cols.OpenComponent<FlareColumn<Row>>(0);
            cols.AddComponentParameter(1, nameof(FlareColumnBase.Title), "Name");
            cols.AddComponentParameter(2, nameof(FlareColumn<Row>.Field), (Func<Row, object?>)(row => row.Name));
            cols.AddComponentParameter(3, nameof(FlareColumn<Row>.Sortable), true);
            cols.CloseComponent();
        };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.Columns, columns));
        var afterInitialRender = descriptorRenders;
        Assert.Equal(1, afterInitialRender);

        cut.Find("thead th").Click();

        Assert.Equal(afterInitialRender, descriptorRenders);
    }
}
