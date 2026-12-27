using System.Text.Json;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// Column visibility and order, header dragging, persisted layout (the shared DataGridPersistedState
/// contract) and paging on the canvas grid, mirroring the DOM grid's contract.
/// </summary>
public sealed class CanvasDataGridLayoutTests : CanvasGridTestContext
{
    private string LastSavedState(string key) =>
        (string)JSInterop.Invocations["localStorage.setItem"]
            .Last(i => (string?)i.Arguments[0] == key).Arguments[1]!;

    [Fact]
    public async Task HiddenColumnsAndOrder_FollowContextCommandsAndVisibleIndexes()
    {
        var ctx = new DataGridContext<CanvasRow>();
        var cut = RenderGrid(configure: p => p.Add(g => g.Context, ctx));

        Assert.True(ctx.IsAttached);
        Assert.Equal(["ID", "Name", "Amount", "Note"], ctx.Columns.Select(c => c.Title));
        Assert.Equal(["id", "name", "amount", "note"], Js.Keys);

        await cut.InvokeAsync(() => ctx.SetColumnVisibleAsync("amount", false));
        Assert.Equal(["id", "name", "note"], Js.Keys);
        Assert.Contains("amount", ctx.HiddenColumnKeys);
        Assert.Equal(["ID", "Name", "Note"], ctx.VisibleColumns.Select(c => c.Title));

        await cut.InvokeAsync(() => ctx.MoveColumnAsync("note", "name"));
        Assert.Equal(["id", "note", "name"], Js.Keys);
        var window = await cut.Instance.RequestCanvasWindowData(0, 1, 0, 3);
        Assert.Equal(["1", "(null)", "Alpha"], window.Texts);

        await cut.InvokeAsync(() => ctx.SetColumnVisibleAsync("amount", true));
        Assert.Equal(["id", "note", "name", "amount"], Js.Keys);
        Assert.Empty(ctx.HiddenColumnKeys);
    }

    [Fact]
    public async Task ControlledVisibilityAndOrder_WinAndReportChanges()
    {
        IReadOnlyCollection<string>? reportedHidden = null;
        IReadOnlyList<string>? reportedOrder = null;
        var cut = RenderGrid(configure: p =>
        {
            p.Add(g => g.HiddenColumns, (IReadOnlyCollection<string>)["note"]);
            p.Add(g => g.HiddenColumnsChanged,
                EventCallback.Factory.Create<IReadOnlyCollection<string>>(this, h => reportedHidden = [.. h]));
            p.Add(g => g.ColumnOrder, (IReadOnlyList<string>)["name"]);
            p.Add(g => g.OnColumnOrderChanged,
                EventCallback.Factory.Create<IReadOnlyList<string>>(this, o => reportedOrder = [.. o]));
        });

        Assert.Equal(["name", "id", "amount"], Js.Keys);

        await cut.InvokeAsync(() => cut.Instance.ToggleColumnAsync("amount"));
        Assert.Equal(["name", "id"], Js.Keys);
        Assert.NotNull(reportedHidden);
        Assert.Contains("note", reportedHidden!);
        Assert.Contains("amount", reportedHidden!);

        await cut.InvokeAsync(() => cut.Instance.MoveColumnAsync("id", "name"));
        Assert.Equal(["id", "name"], Js.Keys);
        Assert.Equal(["id", "name", "amount", "note"], reportedOrder);
    }

    [Fact]
    public async Task HeaderDrag_ReordersThroughTheRendererEntryPointOnlyWhenEnabled()
    {
        var cut = RenderGrid(configure: p => p.Add(g => g.ReorderableColumns, true));
        Assert.True(Js.LastReorderable);

        await cut.InvokeAsync(() => cut.Instance.OnCanvasMoveColumn(1, 0));
        Assert.Equal(["name", "id", "amount", "note"], Js.Keys);

        await cut.InvokeAsync(() => cut.Instance.OnCanvasMoveColumn(0, 4));
        Assert.Equal(["id", "amount", "note", "name"], Js.Keys);

        var plain = RenderGrid();
        Assert.False(Js.LastReorderable);
        await plain.InvokeAsync(() => plain.Instance.OnCanvasMoveColumn(1, 0));
        Assert.Equal(["id", "name", "amount", "note"], Js.Keys);
    }

    [Fact]
    public async Task PersistStateKey_RestoresAndSavesTheSharedStateContract()
    {
        const string key = "canvas-persist";
        const string saved = """
            {"sorts":[{"key":"name","direction":"Descending"}],"filters":{"name":"e"},
             "columnOrder":["name","id","amount","note"],"hiddenColumns":["note"],
             "columnWidths":{"name":222},"page":1,"pageSize":1}
            """;
        JSInterop.Setup<string?>("localStorage.getItem", key).SetResult(saved);

        var cut = RenderGrid(configure: p => p.Add(g => g.PersistStateKey, key));

        // Order, hidden set, width, sort, page size and page all came from storage.
        Assert.Equal(["name", "id", "amount"], Js.Keys);
        Assert.Equal(["222px", "56px", "", ], Js.Widths);
        Assert.Equal([0], Js.SortColumns);
        Assert.Equal([true], Js.SortDescending);
        Assert.Equal(1, cut.Instance.EffectivePageSize);
        Assert.Equal(1, cut.Instance.CurrentPageIndex);
        Assert.Equal(1, cut.Instance.RowCount);
        Assert.Contains("note", cut.Instance.HiddenColumnKeys);
        var window = await cut.Instance.RequestCanvasWindowData(0, 1, 0, 1);
        Assert.Equal(["Alpine"], window.Texts);

        // A user resize and a visibility change persist into the same payload shape.
        await cut.InvokeAsync(() => cut.Instance.OnCanvasColumnResized("name", 240));
        using (var doc = JsonDocument.Parse(LastSavedState(key)))
        {
            Assert.Equal(240, doc.RootElement.GetProperty("columnWidths").GetProperty("name").GetDouble());
            Assert.Equal("Descending", doc.RootElement.GetProperty("sorts")[0].GetProperty("direction").GetString());
        }

        await cut.InvokeAsync(() => cut.Instance.ToggleColumnAsync("amount"));
        using (var doc = JsonDocument.Parse(LastSavedState(key)))
        {
            var hidden = doc.RootElement.GetProperty("hiddenColumns").EnumerateArray().Select(e => e.GetString()).ToList();
            Assert.Contains("note", hidden);
            Assert.Contains("amount", hidden);
        }
        Assert.Equal(["name", "id"], Js.Keys);
        Assert.Equal(["240px", "56px"], Js.Widths);

        await cut.InvokeAsync(() => cut.Instance.ResetLayoutAsync());
        Assert.Equal(["id", "name", "amount", "note"], Js.Keys);
        Assert.Empty(cut.Instance.HiddenColumnKeys);
        using (var doc = JsonDocument.Parse(LastSavedState(key)))
        {
            Assert.Equal(JsonValueKind.Null, doc.RootElement.GetProperty("columnWidths").ValueKind);
            Assert.Empty(doc.RootElement.GetProperty("hiddenColumns").EnumerateArray());
        }
    }

    [Fact]
    public async Task Paging_SlicesTheDisplayedRowsAndDrivesThePagerThroughTheCascade()
    {
        var rows = Enumerable.Range(1, 5).Select(i => new CanvasRow { Id = i, Name = $"R{i}" }).ToArray();
        var pages = new List<int>();
        RenderFragment footer = fb =>
        {
            fb.OpenComponent<FlareDataGridPager<CanvasRow>>(0);
            fb.CloseComponent();
        };
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.PageSize, 2);
            p.Add(g => g.RowsPerPageOptions, (IReadOnlyList<int>)[2, 5]);
            p.Add(g => g.FooterContent, footer);
            p.Add(g => g.SelectionMode, SelectionMode.Multiple);
            p.Add(g => g.OnPageChanged, EventCallback.Factory.Create<int>(this, pages.Add));
        });

        Assert.True(cut.Instance.PagingEnabled);
        Assert.Equal(2, cut.Instance.EffectivePageSize);
        Assert.Equal(3, cut.Instance.PageCount);
        Assert.Equal(0, cut.Instance.CurrentPageIndex);
        Assert.Equal(2, cut.Instance.RowCount);
        Assert.Equal(2, Js.LastRowCount);
        var pagination = cut.FindAll($".{Css.Classes.DataGrid.Footer} .{Css.Classes.Pagination.Root}");
        Assert.NotEmpty(pagination);

        var pageTwo = pagination[0].QuerySelectorAll("button").First(b => b.TextContent.Trim() == "2");
        pageTwo.Click();
        cut.WaitForAssertion(() => Assert.Equal(1, cut.Instance.CurrentPageIndex));
        Assert.Equal([1], pages);
        Assert.Equal(2, Js.LastRowCount);
        var window = await cut.Instance.RequestCanvasWindowData(0, 2, 0, 1);
        Assert.Equal(["3", "4"], window.Texts);

        // Row selection uses the page-local row indexes the renderer knows.
        await cut.InvokeAsync(() => cut.Instance.SetRowSelectedAsync(rows[2], true));
        cut.WaitForAssertion(() => Assert.Equal([0], Js.SelectedRows));

        // A filter change returns to the first page; a new page size too.
        await cut.InvokeAsync(() => cut.Instance.FilterByAsync("name", "R"));
        Assert.Equal(0, cut.Instance.CurrentPageIndex);

        await cut.InvokeAsync(() => cut.Instance.SetPageSizeAsync(5));
        Assert.Equal(1, cut.Instance.PageCount);
        Assert.Equal(5, cut.Instance.RowCount);
        Assert.Equal(5, Js.LastRowCount);
    }

    [Fact]
    public void WithoutPageSize_NoPagerRendersAndTheWholeSetIsDisplayed()
    {
        RenderFragment footer = fb =>
        {
            fb.OpenComponent<FlareDataGridPager<CanvasRow>>(0);
            fb.CloseComponent();
        };
        var cut = RenderGrid(configure: p => p.Add(g => g.FooterContent, footer));

        Assert.False(cut.Instance.PagingEnabled);
        Assert.Equal(1, cut.Instance.PageCount);
        Assert.Equal(0, cut.Instance.EffectivePageSize);
        Assert.Equal(3, Js.LastRowCount);
        Assert.Empty(cut.FindAll($".{Css.Classes.Pagination.Root}"));
    }
}
