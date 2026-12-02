using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The Simple filter row buffers its text in the cell, not in the grid: a keystroke re-renders the
/// field, the filter applies once after the column's debounce, and an external value change replaces
/// whatever was pending.
/// </summary>
public class DataGridFilterInputTests : FlareTestContext
{
    private sealed record Person(string Name);

    private static readonly Person[] _items = [new("Alice"), new("Bob"), new("Alan")];

    private static RenderFragment Grid(int debounceMs, Action? onHeader = null) => b =>
    {
        b.OpenComponent<FlareDataGrid<Person>>(0);
        b.AddAttribute(1, "Items", _items.AsEnumerable());
        b.AddAttribute(2, "FilterMode", DataGridFilterMode.Simple);
        b.AddAttribute(3, "Columns", (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareColumn<Person>>(10);
            inner.AddAttribute(11, "Title", "Name");
            inner.AddAttribute(12, "Field", (Func<Person, object?>)(p => p.Name));
            inner.AddAttribute(13, "Filterable", true);
            inner.AddAttribute(14, "FilterDebounceMs", debounceMs);
            if (onHeader is not null)
            {
                // Runs on every grid render, so a test can count them.
                inner.AddAttribute(15, "TitleContent", (RenderFragment)(header =>
                {
                    onHeader();
                    header.AddContent(0, "Name");
                }));
            }
            inner.CloseComponent();
        }));
        b.CloseComponent();
    };

    [Fact]
    public void Typing_ReRendersTheFieldOnly_UntilTheDebounceFires()
    {
        var headerRenders = 0;
        var cut = Render(Grid(300, () => headerRenders++));
        var atStart = headerRenders;

        var input = cut.Find($".{Css.Classes.DataGrid.FilterRow} input");
        input.Input("A");
        input.Input("Al");

        Assert.Equal(atStart, headerRenders);
        Assert.Equal(3, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count); // nothing applied yet
    }

    [Fact]
    public void DebouncedText_AppliesAfterThePause()
    {
        var cut = Render(Grid(80));
        cut.Find($".{Css.Classes.DataGrid.FilterRow} input").Input("Al");

        Assert.Equal(3, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);

        // Wait for the applied filter instead of assuming a fixed pause is enough: the 80 ms timer
        // can reach the renderer late on a loaded CI runner.
        cut.WaitForAssertion(
            () => Assert.Equal(2, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count),
            TimeSpan.FromSeconds(10));
        var body = cut.Find("tbody").TextContent;
        Assert.Contains("Alice", body);
        Assert.Contains("Alan", body);
        Assert.DoesNotContain("Bob", body);
    }

    [Fact]
    public async Task ExternalClear_ReplacesTheInputText()
    {
        var cut = Render(Grid(0));
        cut.Find($".{Css.Classes.DataGrid.FilterRow} input").Input("Al");
        Assert.Equal(2, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);

        await cut.InvokeAsync(() => cut.FindComponent<FlareDataGrid<Person>>().Instance.ClearAllFiltersAsync());

        Assert.Equal(3, cut.FindAll($"tr.{Css.Classes.DataGrid.Row}").Count);
        Assert.True(string.IsNullOrEmpty(
            cut.Find($".{Css.Classes.DataGrid.FilterRow} input").GetAttribute("value")));
    }
}
