using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Flare.Components.Tests;

/// <summary>
/// The shared DataGrid context contract on the canvas grid: state reads and commands through
/// DataGridContext, and the standard DataGrid companion controls (export, column picker, quick
/// filter, filter builder, filter presets, pager) working inside the canvas toolbar and footer.
/// </summary>
public sealed class CanvasDataGridContextTests : CanvasGridTestContext
{
    private sealed class CapturingDownload : IFlareDownload
    {
        public string? Content;
        public string? FileName;
        public ValueTask DownloadAsync(string filename, string content, string? mimeType = null, bool withBom = false)
        { FileName = filename; Content = content; return default; }
        public ValueTask DownloadCsvAsync(string filename, string csv)
        { FileName = filename; Content = csv; return default; }
        public ValueTask DownloadBytesAsync(string filename, byte[] bytes, string? mimeType = null)
        { FileName = filename; Content = System.Text.Encoding.UTF8.GetString(bytes); return default; }
    }

    [Fact]
    public async Task Context_DrivesTheCanvasGridReadsAndCommands()
    {
        var rows = SampleRows();
        var ctx = new DataGridContext<CanvasRow>();
        var cut = RenderGrid(rows: rows, configure: p => p.Add(g => g.Context, ctx));

        Assert.True(ctx.IsAttached);
        Assert.Equal(["ID", "Name", "Amount", "Note"], ctx.Columns.Select(c => c.Title));
        Assert.Equal(4, ctx.VisibleColumns.Count);
        Assert.Equal(3, ctx.FilteredCount);
        Assert.False(ctx.PagingEnabled);
        Assert.Equal(["Name", "Amount"], ctx.FilterableColumns.Select(c => c.Title));
        Assert.NotNull(ctx.GetExportData("rows"));

        await cut.InvokeAsync(() => ctx.SortByAsync("name"));
        var sorts = Assert.Single(ctx.Sorts);
        Assert.Equal("name", sorts.Key);
        Assert.Equal(SortDirection.Ascending, sorts.Direction);
        var window = await cut.Instance.RequestCanvasWindowData(0, 3, 1, 1);
        Assert.Equal(["Alpha", "Alpine", "Beta"], window.Texts);

        await cut.InvokeAsync(() => ctx.FilterAsync("name", "alp"));
        Assert.Equal("alp", ctx.Filters["name"]);
        Assert.Equal(2, ctx.FilteredCount);

        await cut.InvokeAsync(() => ctx.SetQuickFilterAsync("bet"));
        Assert.Equal("bet", ctx.QuickFilterText);
        Assert.Equal(0, ctx.FilteredCount);

        await cut.InvokeAsync(() => ctx.ClearFiltersAsync());
        Assert.Null(ctx.QuickFilterText);
        Assert.Empty(ctx.Filters);
        Assert.Equal(3, ctx.FilteredCount);

        await cut.InvokeAsync(() => ctx.SetTypedFilterAsync("amount",
            new DataGridFilter("amount", FilterOperator.GreaterThan, "20")));
        Assert.Equal("amount", Assert.Single(ctx.TypedFilters.Keys));
        Assert.Equal(1, ctx.FilteredCount);

        await cut.InvokeAsync(() => ctx.SetTypedFilterAsync("amount", null));
        Assert.Empty(ctx.TypedFilters);

        var advanced = new DataGridFilterGroup(false, [new DataGridFilter("name", FilterOperator.Contains, "alp")], []);
        await cut.InvokeAsync(() => ctx.ApplyAdvancedFilterAsync(advanced));
        Assert.NotNull(ctx.AdvancedFilter);
        Assert.Equal(2, ctx.FilteredCount);
        await cut.InvokeAsync(() => ctx.ApplyAdvancedFilterAsync(null));
        Assert.Null(ctx.AdvancedFilter);
        Assert.Equal(3, ctx.FilteredCount);

        await cut.InvokeAsync(() => ctx.SetSelectionAsync([rows[1]]));
        Assert.Contains(rows[1], ctx.SelectedItems);
        await cut.InvokeAsync(() => ctx.ClearSelectionAsync());
        Assert.Empty(ctx.SelectedItems);

        await cut.InvokeAsync(() => ctx.SetPageSizeAsync(2));
        Assert.True(ctx.PagingEnabled);
        Assert.Equal(2, ctx.PageSize);
        Assert.Equal(2, ctx.PageCount);
        await cut.InvokeAsync(() => ctx.GoToPageAsync(1));
        Assert.Equal(1, ctx.Page);
        Assert.Equal(3, ctx.FilteredCount); // still 3 rows filtered across pages

        var snapshot = ctx.Snapshot();
        Assert.Equal(4, snapshot.Columns.Count);
        Assert.Equal(3, snapshot.TotalCount);
        Assert.Equal(1, snapshot.Page);
        Assert.Equal(2, snapshot.PageSize);
        Assert.NotNull(ctx.ToRequest());

        await cut.InvokeAsync(() => ctx.SortByAsync("name"));
        await cut.InvokeAsync(() => ctx.ResetAsync());
        Assert.Empty(ctx.Sorts);
        Assert.Equal(0, ctx.Page);
        await cut.InvokeAsync(() => ctx.RefreshAsync());
    }

    [Fact]
    public async Task CompanionControls_BindInsideTheCanvasToolbarAndFooter()
    {
        var download = new CapturingDownload();
        Services.AddScoped<IFlareDownload>(_ => download);
        var rows = SampleRows();
        var presets = new[]
        {
            new DataGridFilterPreset("Alps", new DataGridFilterGroup(false,
                [new DataGridFilter("name", FilterOperator.Contains, "alp")], [])),
        };
        RenderFragment toolbar = tb =>
        {
            tb.OpenComponent<DataGridExport<CanvasRow>>(0);
            tb.AddAttribute(1, "FileName", "rows");
            tb.AddAttribute(2, "Exporters", (IReadOnlyList<IDataGridExporter<CanvasRow>>)[DataGridExporters.Csv<CanvasRow>()]);
            tb.CloseComponent();
            tb.OpenComponent<DataGridColumnPicker<CanvasRow>>(10);
            tb.CloseComponent();
            tb.OpenComponent<FlareDataGridQuickFilter<CanvasRow>>(20);
            tb.AddAttribute(21, "DebounceMs", 0);
            tb.CloseComponent();
            tb.OpenComponent<DataGridFilterBuilder<CanvasRow>>(30);
            tb.CloseComponent();
            tb.OpenComponent<FlareDataGridFilterPresets<CanvasRow>>(40);
            tb.AddAttribute(41, "Presets", (IReadOnlyList<DataGridFilterPreset>)presets);
            tb.CloseComponent();
        };
        RenderFragment footer = fb =>
        {
            fb.OpenComponent<FlareDataGridPager<CanvasRow>>(0);
            fb.CloseComponent();
        };
        var ctx = new DataGridContext<CanvasRow>();
        var cut = RenderGrid(rows: rows, configure: p =>
        {
            p.Add(g => g.Context, ctx);
            p.Add(g => g.ToolbarContent, toolbar);
            p.Add(g => g.FooterContent, footer);
            p.Add(g => g.PageSize, 2);
            p.Add(g => g.RowsPerPageOptions, (IReadOnlyList<int>)[2, 5]);
        });

        // Column picker: opens, hides a column, the canvas follows visible order.
        cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button").Click();
        cut.FindAll($".{Css.Classes.DataGrid.ColumnPicker} input[type=checkbox]")[3].Change(false);
        Assert.Equal(["id", "name", "amount"], Js.Keys);
        Assert.Contains("note", ctx.HiddenColumnKeys);
        cut.Find($".{Css.Classes.DataGrid.ColumnPickerWrap} button").Click();

        // Export: the CSV comes from the canvas grid state (hidden Note column left out).
        var exportButton = cut.FindAll($".{Css.Classes.DataGrid.Toolbar} button")
            .First(b => b.TextContent.Contains("CSV", StringComparison.OrdinalIgnoreCase));
        exportButton.Click();
        Assert.Equal("rows.csv", download.FileName);
        Assert.Contains("Alpha", download.Content);
        Assert.DoesNotContain("Note", download.Content);

        // Quick filter: typing narrows the displayed rows through the cascade context.
        var search = cut.Find($".{Css.Classes.DataGrid.Toolbar} input");
        search.Input("alp");
        cut.WaitForAssertion(() => Assert.Equal(2, ctx.FilteredCount));
        var window = await cut.Instance.RequestCanvasWindowData(0, 2, 1, 1);
        Assert.Equal(["Alpha", "Alpine"], window.Texts);
        await cut.InvokeAsync(() => ctx.ClearFiltersAsync());
        cut.WaitForAssertion(() => Assert.Equal(3, ctx.FilteredCount));

        // Filter builder: its default condition filters the first filterable column (Name).
        cut.Find($".{Css.Classes.DataGrid.FilterBuilder} > button").Click();
        cut.Find($".{Css.Classes.DataGrid.FilterBuilderValue} .{Css.Classes.Input.Control}").Input("Beta");
        cut.FindAll($".{Css.Classes.DataGrid.FilterBuilderActions} button").Last().Click();
        cut.WaitForAssertion(() => Assert.Equal(1, ctx.FilteredCount));
        Assert.NotNull(ctx.AdvancedFilter);
        await cut.InvokeAsync(() => ctx.ClearFiltersAsync());

        // Filter presets: selecting the preset applies its advanced filter through the context.
        cut.Find($".{Css.Classes.Select.Control}").Click();
        cut.FindAll($".{Css.Classes.Select.Option}").First(o => o.TextContent.Contains("Alps")).Click();
        cut.WaitForAssertion(() => Assert.Equal(2, ctx.FilteredCount));
        await cut.InvokeAsync(() => ctx.ClearFiltersAsync());

        // Pager: page 2 shows the last page of the canvas grid.
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Footer} .{Css.Classes.Pagination.Root}"));
        var pageTwo = cut.FindAll($".{Css.Classes.DataGrid.Footer} .{Css.Classes.Pagination.Root} button")
            .First(b => b.TextContent.Trim() == "2");
        pageTwo.Click();
        cut.WaitForAssertion(() => Assert.Equal(1, cut.Instance.CurrentPageIndex));
        var last = await cut.Instance.RequestCanvasWindowData(0, 1, 1, 1);
        Assert.Equal(["Alpine"], last.Texts);
    }
}
