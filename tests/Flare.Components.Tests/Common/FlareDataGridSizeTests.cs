using Flare.Abstractions;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareDataGridSizeTests : FlareTestContext
{
    private sealed record Row(string Name, int Value);

    private static readonly Row[] Data = [new("A", 1), new("B", 2)];

    private static RenderFragment Columns() => builder =>
    {
        builder.OpenComponent<FlareColumn<Row>>(0);
        builder.AddAttribute(1, "Title", "Name");
        builder.AddAttribute(2, "Field", (Func<Row, object?>)(row => row.Name));
        builder.AddAttribute(3, "Filterable", true);
        builder.CloseComponent();
        builder.OpenComponent<FlareColumn<Row>>(4);
        builder.AddAttribute(5, "Title", "Value");
        builder.AddAttribute(6, "Field", (Func<Row, object?>)(row => row.Value));
        builder.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(FlareSize? size) =>
        Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Data.AsEnumerable())
            .Add(x => x.Size, size)
            .Add(x => x.ShowColumnPicker, true)
            .Add(x => x.Columns, Columns()));

    [Fact]
    public void Grid_SizeAddsTableClassAndSizesItsChrome()
    {
        var cut = RenderGrid(FlareSize.Sm);

        Assert.Contains(Css.Classes.Table.SizeSm, cut.Find("table").ClassName);
        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.DataGrid.FilterRow} .{Css.Classes.Input.Root}").ClassName);
        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Grid_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<FlareDataGrid<Row>>(0);
                builder.AddAttribute(1, nameof(FlareDataGrid<Row>.Items), Data.AsEnumerable());
                builder.AddAttribute(2, nameof(FlareDataGrid<Row>.ShowColumnPicker), true);
                builder.AddAttribute(3, nameof(FlareDataGrid<Row>.Columns), Columns());
                builder.CloseComponent();
            }));

        Assert.Contains(Css.Classes.Table.SizeXs, cut.Find("table").ClassName);
        Assert.Contains(Css.Classes.Input.SizeXs, cut.Find($".{Css.Classes.DataGrid.FilterRow} .{Css.Classes.Input.Root}").ClassName);
        Assert.Contains(Css.Classes.Button.SizeXs,
            cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Grid_MediumKeepsTheDefaultMarkup()
    {
        var cut = RenderGrid(FlareSize.Md);

        var className = cut.Find("table").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.Table.SizeMd, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeXs, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeSm, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeXl, className);
        Assert.Contains(Css.Classes.Input.SizeMd, cut.Find($".{Css.Classes.DataGrid.FilterRow} .{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void Grid_WithoutSizeKeepsItsCompactChrome()
    {
        var cut = RenderGrid(size: null);

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.DataGrid.FilterRow} .{Css.Classes.Input.Root}").ClassName);
        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button.{Css.Classes.Button.Root}").ClassName);
    }
}
