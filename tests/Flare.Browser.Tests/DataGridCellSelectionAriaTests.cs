using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The selected cell range is reported through aria-selected on the gridcells, independently of the
/// theme; Escape clears it again.
/// </summary>
public sealed class DataGridCellSelectionAriaTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task GridShortcuts_SelectCopyAndPasteWithoutDependingOnTheTypedLetter()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            Permissions = ["clipboard-read", "clipboard-write"],
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter");
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await grid.PressAsync("Control+a");
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(6);
        Assert.Equal("", await page.EvaluateAsync<string>("() => getSelection().toString()"));

        await page.EvaluateAsync("""
            () => {
                const write = navigator.clipboard.writeText.bind(navigator.clipboard);
                navigator.clipboard.writeText = async text => {
                    await write(text);
                    document.body.dataset.gridClipboardWritten = 'true';
                };
            }
            """);
        await grid.DispatchEventAsync("keydown", new
        {
            code = "KeyC", key = "\u0421", ctrlKey = true, shiftKey = true, bubbles = true, cancelable = true,
        });
        await Expect(page.Locator("body")).ToHaveAttributeAsync("data-grid-clipboard-written", "true");
        Assert.Equal("Name\tCity\nAda\tLondon\nGrace\tNew York\nAlan\tManchester",
            (await page.EvaluateAsync<string>("() => navigator.clipboard.readText()")).ReplaceLineEndings("\n"));

        var firstCell = grid.GetByRole(AriaRole.Gridcell).First;
        await firstCell.ClickAsync();
        await page.EvaluateAsync("() => navigator.clipboard.writeText('Edited')");
        await firstCell.DispatchEventAsync("keydown", new
        {
            code = "KeyV", key = "\u043c", ctrlKey = true, bubbles = true, cancelable = true,
        });
        await Expect(firstCell).ToHaveTextAsync("Edited");
    }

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
