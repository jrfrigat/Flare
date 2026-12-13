using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// A parent render repeats the same source, quick filter and columns on every pass. The grid keeps its
/// sorted projection, distinct-value cache and column projection across those passes and recomputes
/// them only when an input really changed: another source reference, another count, or a column
/// parameter a FlareColumn reports.
/// </summary>
public sealed class DataGridParameterInputTests : FlareTestContext
{
    private sealed record Row(string Name);

    private static List<Row> Rows(int count) =>
        Enumerable.Range(1, count).Select(i => new Row($"row {i:000}")).ToList();

    private static RenderFragment NameColumn(string? width = null) => b =>
    {
        b.OpenComponent<FlareColumn<Row>>(0);
        b.AddAttribute(1, "Title", "Name");
        b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
        if (width is not null) b.AddAttribute(3, "Width", width);
        b.CloseComponent();
    };

    [Fact]
    public void ARepeatedParameterSetKeepsTheProjection()
    {
        var calls = 0;
        var rows = Rows(20);
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, rows)
            .Add(x => x.QuickFilter, (Func<Row, bool>)(_ => { calls++; return true; }))
            .Add(x => x.Columns, NameColumn()));

        var afterFirstRender = calls;
        Assert.True(afterFirstRender > 0, "The pipeline has to have run at least once.");

        cut.Render(p => p.Add(x => x.Items, rows));

        Assert.Equal(afterFirstRender, calls);
    }

    [Fact]
    public void ANewItemsReferenceRerunsThePipeline()
    {
        var calls = 0;
        var rows = Rows(20);
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, rows)
            .Add(x => x.QuickFilter, (Func<Row, bool>)(_ => { calls++; return true; }))
            .Add(x => x.Columns, NameColumn()));

        var before = calls;
        cut.Render(p => p.Add(x => x.Items, rows.ToList()));

        Assert.True(calls > before, "A new source reference is new data.");
    }

    [Fact]
    public void AChangedItemCountRerunsThePipeline()
    {
        var calls = 0;
        var rows = Rows(20);
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, rows)
            .Add(x => x.QuickFilter, (Func<Row, bool>)(_ => { calls++; return true; }))
            .Add(x => x.Columns, NameColumn()));

        var before = calls;
        rows.Add(new Row("row 021"));
        cut.Render(p => p.Add(x => x.Items, rows));

        Assert.True(calls > before, "A changed count is new data even when the list is the same one.");
    }

    [Fact]
    public void AnUnchangedColumnSetIsNotRebuilt()
    {
        var width = "100px";
        RenderFragment columns = b =>
        {
            b.OpenComponent<FlareColumn<Row>>(0);
            b.AddAttribute(1, "Title", "Name");
            b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
            b.AddAttribute(3, "Width", width);
            b.CloseComponent();
        };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(5))
            .Add(x => x.Columns, columns));

        var rebuilds = cut.Instance.ColumnRebuildCount;
        cut.Render(p => p.Add(x => x.Columns, columns));

        Assert.Equal(rebuilds, cut.Instance.ColumnRebuildCount);
    }

    [Fact]
    public void AChangedColumnParameterRebuildsTheProjection()
    {
        var width = "100px";
        RenderFragment columns = b =>
        {
            b.OpenComponent<FlareColumn<Row>>(0);
            b.AddAttribute(1, "Title", "Name");
            b.AddAttribute(2, "Field", (Func<Row, object?>)(r => r.Name));
            b.AddAttribute(3, "Width", width);
            b.CloseComponent();
        };
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, Rows(5))
            .Add(x => x.Columns, columns));

        var rebuilds = cut.Instance.ColumnRebuildCount;
        width = "240px";
        cut.Render(p => p.Add(x => x.Columns, columns));

        cut.WaitForAssertion(() => Assert.True(cut.Instance.ColumnRebuildCount > rebuilds,
            "A column parameter change has to reach the projection."));
        Assert.Contains("width:240px", cut.Markup, StringComparison.Ordinal);
    }
}
