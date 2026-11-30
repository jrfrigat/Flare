using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The Simple filter row keeps its draft text in the cell: typing re-renders the field, the filter
/// applies once after the column's debounce, and the table is not re-rendered per keystroke.
/// </summary>
public sealed class DataGridFilterSimpleTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Typing_FiltersOnceAfterTheDebounce_WithoutReRenderingTheGrid()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter-simple");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");

        var probe = page.Locator(".header-probe");
        var renders = await probe.GetAttributeAsync("data-renders");
        Assert.False(string.IsNullOrEmpty(renders));
        var firstRow = page.Locator("tbody tr").First;
        var rowClass = await firstRow.GetAttributeAsync("class");

        var input = page.Locator($"tr.{DataGrid.FilterRow} input").First;
        await input.PressSequentiallyAsync("SKU-0100", new() { Delay = 40 });

        // The last keystroke restarted the 300 ms timer; nothing has reached the grid yet.
        Assert.Equal(renders, await probe.GetAttributeAsync("data-renders"));
        Assert.Equal(rowClass, await firstRow.GetAttributeAsync("class"));
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(500);

        // Once the pause elapses the filter applies, the grid renders and only the match remains.
        await Expect(page.Locator("tbody tr")).ToHaveCountAsync(1);
        await Expect(page.Locator("tbody tr").First).ToContainTextAsync("SKU-0100");
        Assert.NotEqual(renders, await probe.GetAttributeAsync("data-renders"));
    }
}
