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

    [Fact]
    public void SelectedRow_KeepsTheSelectionAndStateClasses()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, new List<Row> { new("a", false), new("b", true) })
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectedItems, new HashSet<Row> { new("b", true) })
            .Add(x => x.RowStateFunc, r => r.Deleted ? TableRowState.Error : TableRowState.None)
            .Add(x => x.Columns, Columns()));

        var row = cut.FindAll($"tbody tr.{Css.Classes.DataGrid.Row}")[1];
        Assert.Contains(Css.Classes.DataGrid.RowSelected, row.ClassName);
        Assert.Contains(Css.Classes.DataGrid.RowStateError, row.ClassName);
    }

    [Fact]
    public void CompositeRecord_StatesEveryRecordRowAndLabelsTheFirstCellOnce()
    {
        var cut = Render(BandedGrid());

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.RecordRow}");
        Assert.Equal(4, rows.Count);
        Assert.DoesNotContain(Css.Classes.DataGrid.RowStateError, rows[0].ClassName);
        Assert.DoesNotContain(Css.Classes.DataGrid.RowStateError, rows[1].ClassName);
        Assert.Contains(Css.Classes.DataGrid.RowStateError, rows[2].ClassName);
        Assert.Contains(Css.Classes.DataGrid.RowStateError, rows[3].ClassName);

        var label = rows[2].QuerySelector($".{Css.Classes.Visually.Hidden}");
        Assert.NotNull(label);
        Assert.Equal(FlareStrings.Table_RowStateError, label!.TextContent);
        Assert.Empty(rows[3].QuerySelectorAll($".{Css.Classes.Visually.Hidden}"));
    }

    private static RenderFragment BandedGrid() => b =>
    {
        b.OpenComponent<FlareDataGrid<Row>>(0);
        b.AddAttribute(1, "Items", new List<Row> { new("a", false), new("b", true) });
        b.AddAttribute(2, "RowStateFunc", (Func<Row, TableRowState>)(r => r.Deleted ? TableRowState.Error : TableRowState.None));
        b.AddAttribute(3, "Columns", (RenderFragment)(cols =>
        {
            cols.OpenComponent<FlareColumn<Row>>(0);
            cols.AddAttribute(1, "Title", "Employee");
            cols.AddAttribute(2, "Composite", (RenderFragment)(comp =>
            {
                comp.OpenComponent<FlareColumnRow>(10);
                comp.AddAttribute(11, "ChildContent", (RenderFragment)(row =>
                {
                    row.OpenComponent<FlareColumn<Row>>(20);
                    row.AddAttribute(21, "Title", "Name");
                    row.AddAttribute(22, "Field", (Func<Row, object?>)(r => r.Name));
                    row.CloseComponent();
                }));
                comp.CloseComponent();
                comp.OpenComponent<FlareColumnRow>(30);
                comp.AddAttribute(31, "ChildContent", (RenderFragment)(row =>
                {
                    row.OpenComponent<FlareColumn<Row>>(40);
                    row.AddAttribute(41, "Title", "Deleted");
                    row.AddAttribute(42, "Field", (Func<Row, object?>)(r => r.Deleted));
                    row.CloseComponent();
                }));
                comp.CloseComponent();
            }));
            cols.CloseComponent();
        }));
        b.CloseComponent();
    };
}
