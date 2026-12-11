using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>TASK-1248: FlareTable applies the same row state in its column path, and FlareTableRow
/// lets raw and RowTemplate rows set it directly.</summary>
public sealed class FlareTableRowStateTests : FlareTestContext
{
    private sealed record Row(string Name, bool Deleted);

    private static readonly IReadOnlyList<FlareTableColumn<Row>> Columns =
    [
        new() { Header = "Name", Field = r => r.Name },
    ];

    [Fact]
    public void TypedRows_ApplyTheStateAndTheLabel()
    {
        var cut = Render<FlareTable<Row>>(p => p
            .Add(x => x.Items, new List<Row> { new("a", false), new("b", true) })
            .Add(x => x.Columns, Columns)
            .Add(x => x.RowStateFunc, r => r.Deleted ? TableRowState.Deleted : TableRowState.None));

        var rows = cut.FindAll($"tbody tr.{Css.Classes.Table.Row}");
        Assert.Equal(2, rows.Count);
        Assert.DoesNotContain(Css.Classes.Table.RowStateDeleted, rows[0].ClassName);
        Assert.Contains(Css.Classes.Table.RowStateDeleted, rows[1].ClassName);

        var label = rows[1].QuerySelector($".{Css.Classes.Visually.Hidden}");
        Assert.NotNull(label);
        Assert.Equal(FlareStrings.Table_RowStateDeleted, label!.TextContent);
    }

    [Fact]
    public void TableRow_AppliesTheStateAndTheLabelDirectly()
    {
        var cut = Render<FlareTableRow>(p => p
            .Add(x => x.State, TableRowState.Error)
            .Add(x => x.Class, "custom-row")
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenElement(0, "td");
                b.AddContent(1, "x");
                b.CloseElement();
            })));

        var row = cut.Find("tr");
        Assert.Contains(Css.Classes.Table.Row, row.ClassName);
        Assert.Contains(Css.Classes.Table.RowStateError, row.ClassName);
        Assert.Contains("custom-row", row.ClassName);
        Assert.Equal(FlareStrings.Table_RowStateError, row.GetAttribute("aria-label"));
    }

    [Fact]
    public void TableRow_ForwardsAdditionalAttributes()
    {
        var cut = Render<FlareTableRow>(p => p
            .Add(x => x.State, TableRowState.Info)
            .AddUnmatched("data-testid", "row")
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenElement(0, "td");
                b.AddContent(1, "x");
                b.CloseElement();
            })));

        Assert.Equal("row", cut.Find("tr").GetAttribute("data-testid"));
    }

    [Fact]
    public void TableRow_NoneHasNoStateClassOrLabel()
    {
        var cut = Render<FlareTableRow>(p => p
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenElement(0, "td");
                b.AddContent(1, "x");
                b.CloseElement();
            })));

        var row = cut.Find("tr");
        Assert.DoesNotContain(Css.Classes.Table.RowStateDeleted, row.ClassName);
        Assert.Null(row.GetAttribute("aria-label"));
    }
}
