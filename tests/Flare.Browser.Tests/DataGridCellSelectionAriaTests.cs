using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The selected cell range is reported through aria-selected on the gridcells, independently of the
/// theme; Escape clears it again.
/// </summary>
public sealed class DataGridCellSelectionAriaTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("visualstudio")]
    [InlineData("fluent2")]
    public async Task CellRange_IsExposedThroughAriaSelected(string theme)
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        await context.AddInitScriptAsync($"localStorage.setItem('flare-theme', '{theme}');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter");
        await Expect(page.Locator("[data-flare-theme]")).ToHaveAttributeAsync("data-flare-theme", theme);

        var firstCell = page.Locator("tbody tr").First.Locator("td").First;
        await firstCell.ClickAsync();

        await Expect(page.Locator("td[aria-selected='true']")).ToHaveCountAsync(1);
        await Expect(page.Locator("td[aria-selected='false']")).ToHaveCountAsync(5);

        await firstCell.PressAsync("Escape");

        await Expect(page.Locator("td[aria-selected='true']")).ToHaveCountAsync(0);
        await Expect(page.Locator("td[aria-selected='false']")).ToHaveCountAsync(6);
    }
}
