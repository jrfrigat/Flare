using System.Globalization;
using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Flare.Components.Tests;

// Loading, appearance, resizing, editing and paging tests for the DataGrid.
public partial class FlareDataGridColumnPickerTests : FlareTestContext
{
    [Fact]
    public void Loading_SkeletonMode_ShowsSkeletonRows()
    {
        // Provider task left pending so the grid stays in its loading state.
        var tcs = new TaskCompletionSource<DataGridResult<GroupedPerson>>();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.ItemsProvider, _ => tcs.Task)
            .Add(x => x.LoadingIndicator, DataGridLoadingIndicator.Skeleton)
            .Add(x => x.Columns, GroupedCols));

        Assert.NotEmpty(cut.FindAll($"tr.{Css.Classes.DataGrid.PlaceholderRow}"));
        // Skeleton mode shows no spinner/text overlay.
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.Loading}"));
    }

    [Fact]
    public void Loading_SpinnerMode_ShowsRingOverlay()
    {
        var tcs = new TaskCompletionSource<DataGridResult<GroupedPerson>>();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.ItemsProvider, _ => tcs.Task)
            .Add(x => x.LoadingIndicator, DataGridLoadingIndicator.Spinner)
            .Add(x => x.Columns, GroupedCols));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Loading}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Progress.Circular}"));
    }

    private static RenderFragment EditableCols => inner =>
    {
        inner.OpenComponent<FlareColumn<GroupedPerson>>(0);
        inner.AddAttribute(1, "Title", "Role");
        inner.AddAttribute(2, "Field", (Func<GroupedPerson, object?>)(p => p.Role));
        inner.AddAttribute(3, "Editable", true);
        inner.CloseComponent();
        inner.OpenComponent<FlareColumn<GroupedPerson>>(10);
        inner.AddAttribute(11, "Title", "City");
        inner.AddAttribute(12, "Field", (Func<GroupedPerson, object?>)(p => p.City));
        inner.CloseComponent();
    };

    [Fact]
    public void Appearance_StripedHoverableDense_ApplyModifierClasses()
    {
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.Striped, true)
            .Add(x => x.Hoverable, true)
            .Add(x => x.Dense, true)
            .Add(x => x.Columns, GroupedCols));

        var root = cut.Find($".{Css.Classes.DataGrid.Root}");
        Assert.Contains(Css.Classes.DataGrid.Striped, root.ClassName);
        Assert.Contains(Css.Classes.DataGrid.Hoverable, root.ClassName);
        Assert.Contains(Css.Classes.DataGrid.Dense, root.ClassName);
    }

    [Fact]
    public void ResizableColumn_RendersResizeHandle()
    {
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.Columns, inner =>
            {
                inner.OpenComponent<FlareColumn<GroupedPerson>>(0);
                inner.AddAttribute(1, "Title", "Role");
                inner.AddAttribute(2, "Field", (Func<GroupedPerson, object?>)(p => p.Role));
                inner.AddAttribute(3, "Resizable", true);
                inner.CloseComponent();
            }));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.ResizeHandle}"));

        var handle = cut.Find($".{Css.Classes.DataGrid.ResizeHandle}");
        Assert.Equal("separator", handle.GetAttribute("role"));
        Assert.Equal("vertical", handle.GetAttribute("aria-orientation"));
        Assert.Equal("0", handle.GetAttribute("tabindex"));
        Assert.Equal("40", handle.GetAttribute("aria-valuemin"));
        Assert.Equal(string.Format(FlareStrings.DataGrid_ResizeColumn, "Role"), handle.GetAttribute("aria-label"));
    }

    [Fact]
    public void EditableColumn_AutoEnablesEditing_AndBuffersTypedValue()
    {
        var people = new[] { new GroupedPerson("Eng", "Berlin", 90) };
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, people.AsEnumerable())
            .Add(x => x.Columns, EditableCols));

        // An Editable column alone surfaces the edit (pencil) action - no InlineEdit needed.
        cut.Find($".{Css.Classes.DataGrid.TdEditActions} button").Click();

        // The editable cell now renders a FlareField; typing updates the edit buffer.
        var input = cut.Find($".{Css.Classes.Input.Control}");
        input.Input("Manager");
        Assert.Equal("Manager", cut.Instance.GetEditValues()["Role"]);
    }

    [Fact]
    public async Task InfiniteScroll_LoadsAndAppendsPagesOnTrigger()
    {
        var data = Enumerable.Range(1, 50)
            .Select(i => new GroupedPerson($"R{i}", "C", i))
            .ToList();
        Task<DataGridResult<GroupedPerson>> Provider(DataGridRequest r) =>
            Task.FromResult(new DataGridResult<GroupedPerson>(
                data.Skip(r.Page * r.PageSize).Take(r.PageSize), data.Count));

        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.ItemsProvider, Provider)
            .Add(x => x.InfiniteScroll, true)
            .Add(x => x.PageSize, 10)
            .Add(x => x.Columns, GroupedCols));

        // Initial load brings the first page.
        Assert.Equal(10, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);

        // Simulate the bottom sentinel becoming visible -> next page appends.
        await cut.InvokeAsync(() => cut.Instance.TriggerLoad());
        Assert.Equal(20, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    // Infinite scroll uses PageSize as its CHUNK size, which is a different question from "how many
    // rows are on a page" - and the two stopped agreeing when PageSize started defaulting to 0, meaning
    // "no paging". A chunk of zero asks the provider for nothing and never reaches the short page that
    // ends the accumulation, so the grid loads forever and shows nothing.
    [Fact]
    public async Task InfiniteScroll_LoadsWithoutAnExplicitPageSize()
    {
        var data = Enumerable.Range(1, 500).Select(i => new GroupedPerson($"R{i}", "C", i)).ToList();
        var asked = new List<int>();
        Task<DataGridResult<GroupedPerson>> Provider(DataGridRequest r)
        {
            asked.Add(r.PageSize);
            return Task.FromResult(new DataGridResult<GroupedPerson>(
                data.Skip(r.Page * r.PageSize).Take(r.PageSize), data.Count));
        }

        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.ItemsProvider, Provider)
            .Add(x => x.InfiniteScroll, true)
            .Add(x => x.Virtual, false)
            .Add(x => x.Columns, GroupedCols));

        Assert.All(asked, size => Assert.True(size > 0, "A chunk of zero rows asks the provider for nothing."));
        var first = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count;
        Assert.True(first > 0, "The first chunk has to arrive without the page telling the grid how big it is.");

        await cut.InvokeAsync(() => cut.Instance.TriggerLoad());
        Assert.True(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count > first,
            "Reaching the bottom appends the next chunk.");
    }

    [Fact]
    public void Loading_ProgressLineMode_ShowsThinLineWithoutOverlay()
    {
        var tcs = new TaskCompletionSource<DataGridResult<GroupedPerson>>();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.ItemsProvider, _ => tcs.Task)
            .Add(x => x.LoadingIndicator, DataGridLoadingIndicator.ProgressLine)
            .Add(x => x.Columns, GroupedCols));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.ProgressLine}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Progress.Linear}"));
        // ProgressLine keeps the table visible: no spinner/text overlay, no dim class.
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.Loading}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.DataGrid.TableLoading}"));
    }

    [Fact]
    public void RowKey_UsedAsStableRowIdentity()
    {
        // Two distinct items that compare equal by reference would collide; RowKey disambiguates.
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, _grouped.AsEnumerable())
            .Add(x => x.RowKey, g => g.Score)
            .Add(x => x.Columns, GroupedCols));

        Assert.Equal(4, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
    }

    [Fact]
    public void Virtual_WithoutItemSize_RendersWithoutThrowing()
    {
        // Virtualize throws on a non-positive ItemSize; the grid must supply a default row height
        // when ItemSize is left unset.
        var data = Enumerable.Range(1, 100).Select(i => new GroupedPerson($"R{i}", "C", i)).ToList();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, data.AsEnumerable())
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "300px")
            .Add(x => x.Columns, GroupedCols));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Root}"));
    }

    // The virtual grid must be handed the row set it is RESPONSIBLE for, whole. It renders its own
    // window from a scroll position, so being handed less than that set caps it silently - which is the
    // 0.26.3 bug: the client path fed Virtualize a paged list while paging was switched off, so the grid
    // stopped at ten rows with no pager and no way to reach row eleven.
    //
    // Which set that is depends on the page size, and both answers are asserted here: with no paging the
    // set is everything, and with a page size it is the page - reachable past its end through the pager,
    // which is the part the bug did not have. The scroll window itself renders only its first window in
    // bUnit (there is no JS measurement), so the source size is read from the window's total marker.
    [Theory]
    [InlineData(null, 100)]
    [InlineData(0, 100)]
    [InlineData(25, 25)]
    public void Virtual_IsHandedTheWholeSetItRenders(int? pageSize, int expectedRows)
    {
        var data = Enumerable.Range(1, 100).Select(i => new GroupedPerson($"R{i}", "C", i)).ToList();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p =>
        {
            p.Add(x => x.Items, data.AsEnumerable())
             .Add(x => x.Virtual, true)
             .Add(x => x.Height, "300px")
             .Add(x => x.Columns, GroupedCols);
            if (pageSize is not null) p.Add(x => x.PageSize, pageSize.Value);
        });

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}");
        var before = cut.Find("tr[data-flare-virtual-spacer='before']");
        Assert.Equal(expectedRows.ToString(CultureInfo.InvariantCulture), before.GetAttribute("data-flare-window-total"));
        Assert.InRange(rows.Count, 1, expectedRows);
        if (expectedRows == 100) Assert.True(rows.Count < expectedRows, "The first render must be a window, not the whole set.");
        // Every row past the window is reachable: by scrolling when there is one page, by the pager when
        // there are several.
        if (expectedRows < 100)
            Assert.NotEmpty(cut.FindAll($".{Css.Classes.DataGrid.Pagination}"));
    }

    private sealed record Reading(int? Value);
    private sealed record Sample(Reading? Latest);

    // An Auto-typed column infers its type by RUNNING the caller's Field lambda, and it scans Items -
    // the whole set - while the grid renders only the current page. So a selector that is safe for
    // every row on screen can still throw on one the user cannot even see, and that used to take out
    // the whole render batch with no hint of which column caused it.
    //
    // `s => s.Latest!.Value` against an optional parent is the ordinary way to write this binding, and
    // the null-forgiving operator compiles happily. Row 0 yields null (a present parent with no value),
    // which is what makes the sampler walk on to row 1, where the parent is missing and the selector
    // throws. PageSize 1 keeps row 1 off the page, so nothing renders it.
    [Fact]
    public void AutoColumnType_SurvivesASelectorThatThrowsOnARowOffThePage()
    {
        var data = new List<Sample> { new(new Reading(null)), new(null), new(new Reading(5)) };
        var cut = Render<FlareDataGrid<Sample>>(p => p
            .Add(x => x.Items, data.AsEnumerable())
            .Add(x => x.PageSize, 1)
            .Add(x => x.Columns, (RenderFragment)(inner =>
            {
                inner.OpenComponent<FlareColumn<Sample>>(0);
                inner.AddAttribute(1, "Title", "Latest");
                inner.AddAttribute(2, "Field", (Func<Sample, object?>)(s => s.Latest!.Value));
                inner.CloseComponent();
            })));

        Assert.Single(cut.FindAll($"tr.{Css.Classes.DataGrid.Row}"));
    }

    // Sorting a virtual grid must reorder the whole set and keep showing all of it. With a paged source
    // the grid sorted the hundred rows correctly and then displayed the first ten of the result, so the
    // ordering looked right and the data was still missing.
    [Fact]
    public void Virtual_SortsAcrossTheWholeSet()
    {
        var data = Enumerable.Range(1, 100).Select(i => new GroupedPerson($"R{i:D3}", "C", i)).ToList();
        var cut = Render<FlareDataGrid<GroupedPerson>>(p => p
            .Add(x => x.Items, data.AsEnumerable())
            .Add(x => x.Virtual, true)
            .Add(x => x.Height, "300px")
            .Add(x => x.Columns, (RenderFragment)(inner =>
            {
                inner.OpenComponent<FlareColumn<GroupedPerson>>(0);
                inner.AddAttribute(1, "Title", "Role");
                inner.AddAttribute(2, "Field", (Func<GroupedPerson, object?>)(p => p.Role));
                inner.AddAttribute(3, "Sortable", true);
                inner.CloseComponent();
            })));

        cut.Find($"th.{Css.Classes.DataGrid.Th}").Click();   // ascending
        cut.Find($"th.{Css.Classes.DataGrid.Th}").Click();   // descending

        var rows = cut.FindAll($"tr.{Css.Classes.DataGrid.Row}");
        Assert.True(rows.Count is > 0 and < 100, "The grid renders a window, not all 100 rows.");
        Assert.Contains("R100", rows[0].TextContent);      // the last item is now first
    }
}
