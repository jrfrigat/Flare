using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

// Column order overlay: an order restored from persisted state anchors columns declared after it was
// stored, while an explicit ColumnOrder parameter or SetColumnOrderAsync keeps unlisted columns at
// the end as documented. Every column survives the overlay, including columns sharing a key.
public class FlareDataGridColumnOrderTests : FlareTestContext
{
    private sealed record Row(string A, string B, string C);

    private static readonly Row[] _rows = [new("a1", "b1", "c1")];

    private static RenderFragment Columns(params (string? Id, string Title, Func<Row, object?> Field)[] columns) => b =>
    {
        var seq = 0;
        foreach (var (id, title, field) in columns)
        {
            b.OpenComponent<FlareColumn<Row>>(seq++);
            if (id is not null) b.AddAttribute(seq++, "Id", id);
            b.AddAttribute(seq++, "Title", title);
            b.AddAttribute(seq++, "Field", field);
            b.CloseComponent();
        }
    };

    private static readonly (string? Id, string Title, Func<Row, object?> Field)[] _declared =
    [
        ("new", "New", r => r.A),
        ("a", "A", r => r.A),
        ("b", "B", r => r.B),
        ("filler", "Filler", r => r.C),
    ];

    private static string[] Headers(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        [.. cut.FindAll("thead th").Select(th => th.TextContent.Trim())];

    private static string[] FirstRowCells(IRenderedComponent<FlareDataGrid<Row>> cut) =>
        [.. cut.FindAll("tbody tr:first-child td").Select(td => td.TextContent.Trim())];

    private static string SavedState(string columnOrder) =>
        "{\"sorts\":[],\"filters\":{},\"columnOrder\":[" + columnOrder + "],\"hiddenColumns\":[],\"page\":0,\"pageSize\":10}";

    [Fact]
    public void SavedOrder_KeepsNewLeadingColumnAtItsDeclaredPlace()
    {
        const string key = "order-new-leading";
        JSInterop.Setup<string?>("localStorage.getItem", key)
            .SetResult(SavedState("\"a\",\"b\",\"filler\""));

        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.Columns, Columns(_declared)));

        Assert.Equal(["New", "A", "B", "Filler"], Headers(cut));
    }

    [Fact]
    public void SavedOrder_AnchorsNewMiddleColumnToTheNextDeclaredColumn()
    {
        const string key = "order-new-middle";
        JSInterop.Setup<string?>("localStorage.getItem", key)
            .SetResult(SavedState("\"c\",\"a\",\"b\""));

        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.Columns, Columns(
                ("a", "A", r => r.A),
                ("new", "New", r => r.A),
                ("b", "B", r => r.B),
                ("c", "C", r => r.C))));

        Assert.Equal(["C", "A", "New", "B"], Headers(cut));
    }

    [Fact]
    public void SavedOrder_LeavesTrailingUnlistedColumnAtTheEnd()
    {
        const string key = "order-trailing";
        JSInterop.Setup<string?>("localStorage.getItem", key)
            .SetResult(SavedState("\"b\",\"a\""));

        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.Columns, Columns(_declared)));

        Assert.Equal(["B", "New", "A", "Filler"], Headers(cut));
    }

    [Fact]
    public void SavedOrder_IgnoresUnknownAndRepeatedKeys()
    {
        const string key = "order-stale-keys";
        JSInterop.Setup<string?>("localStorage.getItem", key)
            .SetResult(SavedState("\"gone\",\"b\",\"b\",\"a\""));

        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.Columns, Columns(
                ("a", "A", r => r.A),
                ("b", "B", r => r.B),
                ("c", "C", r => r.C))));

        Assert.Equal(["B", "A", "C"], Headers(cut));
    }

    [Fact]
    public void ExplicitOrder_KeepsUnlistedColumnsAfterListedOnes()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.ColumnOrder, ["b"])
            .Add(x => x.Columns, Columns(
                ("a", "A", r => r.A),
                ("b", "B", r => r.B),
                ("c", "C", r => r.C))));

        Assert.Equal(["B", "A", "C"], Headers(cut));
    }

    [Fact]
    public async Task SetColumnOrderAsync_KeepsUnlistedColumnsAfterListedOnes()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.Columns, Columns(_declared)));

        await cut.InvokeAsync(() => cut.Instance.SetColumnOrderAsync(["b"]));

        Assert.Equal(["B", "New", "A", "Filler"], Headers(cut));
    }

    [Fact]
    public async Task ControlledOrder_ReplacesRestoredSavedOrderRule()
    {
        const string key = "order-saved-then-controlled";
        JSInterop.Setup<string?>("localStorage.getItem", key)
            .SetResult(SavedState("\"a\",\"b\""));

        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.Columns, Columns(_declared)));
        Assert.Equal(["New", "A", "B", "Filler"], Headers(cut));

        cut.Render(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.PersistStateKey, key)
            .Add(x => x.ColumnOrder, ["a", "b"])
            .Add(x => x.Columns, Columns(_declared)));

        Assert.Equal(["A", "B", "New", "Filler"], Headers(cut));
    }

    [Fact]
    public void ColumnsSharingAKey_AreAllKeptWhenTheKeyIsListed()
    {
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(x => x.Items, _rows)
            .Add(x => x.ColumnOrder, ["Value", "Name"])
            .Add(x => x.Columns, Columns(
                (null, "Value", r => r.A),
                (null, "Value", r => r.B),
                ("name", "Name", r => r.C))));

        Assert.Equal(["Value", "Value", "Name"], Headers(cut));
        Assert.Equal(["a1", "b1", "c1"], FirstRowCells(cut));
    }
}
