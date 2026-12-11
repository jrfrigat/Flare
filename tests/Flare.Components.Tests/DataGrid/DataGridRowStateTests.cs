using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>TASK-1248: a row state is semantic - it adds its class and the accessible label, and
/// leaves the existing row-class hook working.</summary>
public sealed class DataGridRowStateTests : FlareTestContext
{
    private sealed record Row(string Name, bool Deleted);

    private static RenderFragment Columns() => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Template", (RenderFragment<Row>)(r => builder => builder.AddContent(0, r.Name)));
        b.CloseComponent();
    };

    private IRenderedComponent<FlareDataGrid<Row>> RenderGrid(
        Func<Row, TableRowState>? state,
        Func<Row, string>? rowClass = null) =>
        Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, new List<Row> { new("a", false), new("b", true) })
            .Add(x => x.RowStateFunc, state)
            .Add(x => x.RowClassFunc, rowClass)
            .Add(x => x.Columns, Columns()));

    [Fact]
    public void State_AddsTheClassAndTheAccessibleLabel()
    {
        var cut = RenderGrid(r => r.Deleted ? TableRowState.Deleted : TableRowState.None);

        var rows = cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}");
        Assert.Equal(2, rows.Count);

        Assert.Contains(Css.Classes.DataGrid.RowStateDeleted, rows[1].ClassName);
        var label = rows[1].QuerySelector($".{Css.Classes.Visually.Hidden}");
        Assert.NotNull(label);
        Assert.Equal(FlareStrings.Table_RowStateDeleted, label!.TextContent);

        Assert.DoesNotContain(Css.Classes.DataGrid.RowStateDeleted, rows[0].ClassName);
        Assert.Empty(rows[0].QuerySelectorAll($".{Css.Classes.Visually.Hidden}"));
    }

    [Fact]
    public void State_DoesNotReplaceRowClassFunc()
    {
        var cut = RenderGrid(
            r => r.Deleted ? TableRowState.Error : TableRowState.None,
            r => r.Deleted ? "custom-row" : "");

        var row = cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[1];
        Assert.Contains(Css.Classes.DataGrid.RowStateError, row.ClassName);
        Assert.Contains("custom-row", row.ClassName);
    }

    [Fact]
    public void None_LeavesTheRowUnstyled()
    {
        var cut = RenderGrid(_ => TableRowState.None);

        var row = cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[0];
        Assert.DoesNotContain(Css.Classes.DataGrid.RowStateDeleted, row.ClassName);
        Assert.DoesNotContain(Css.Classes.DataGrid.RowStateError, row.ClassName);
        Assert.Empty(row.QuerySelectorAll($".{Css.Classes.Visually.Hidden}"));
    }
}
