using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Cell edit mode through the delegated JS interactions: a click opens one editor for the active
/// cell, Tab/Enter commit and move, Escape cancels, a blur commits, and OnCellClick reports the cell.
/// </summary>
public sealed class DataGridCellEditBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Click_Tab_Enter_Escape_Blur_AndCellClick_WorkThroughDelegatedEvents()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-cell-edit");

        await BrowserReady.WaitAsync(page);
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        var cells = grid.Locator("tbody td[role='gridcell']");
        await Expect(cells.First).ToBeVisibleAsync();
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(0);

        // Click an editable cell: one editor, focused, seeded from the cell.
        await cells.Nth(0).ClickAsync();
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(1);
        var input = grid.Locator($".{DataGrid.EditInput} input");
        await Expect(input).ToBeFocusedAsync();
        await Expect(input).ToHaveValueAsync("Alice");
        await Expect(page.Locator("#cell-click-log")).ToHaveTextAsync("0:0:Name:1");

        // Tab commits and opens the next editable column in the same row.
        await input.FillAsync("Alicia");
        await page.Keyboard.PressAsync("Tab");
        await Expect(page.Locator("#cell-edit-log")).ToHaveTextAsync("0:0:Name:Alicia");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("10");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToBeFocusedAsync();

        // Enter commits and moves down to the next row in the same column.
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:1:Score:10");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("20");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToBeFocusedAsync();
        var focusedCell = await grid.EvaluateAsync<string>(
            $"el => {{ const td = el.querySelector('td.{DataGrid.TdEdit}'); return td ? td.parentElement.dataset.flareRow + ':' + [...td.parentElement.children].filter(c => c.getAttribute('role') === 'gridcell').indexOf(td) : ''; }}");
        Assert.Equal("1:1", focusedCell);

        // Escape cancels without a save and clears the editor.
        await page.Keyboard.PressAsync("Escape");
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(0);
        await Expect(page.Locator("#cell-cancel-log")).ToHaveTextAsync("1:1:Score:20");

        // Clicking outside commits the active cell.
        await cells.Nth(0).ClickAsync();
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("Alice");
        await grid.Locator($".{DataGrid.EditInput} input").FillAsync("Bob");
        await page.Locator("#outside").ClickAsync();
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(0);
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:0:Name:Bob");

        // A click on a non-editable cell raises OnCellClick without opening an editor.
        await cells.Nth(2).ClickAsync();
        await Expect(page.Locator("#cell-click-log")).ToHaveTextAsync("0:2:Locked:1");
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(0);

        // Clicking another editable cell commits the active one and opens the clicked cell.
        await cells.Nth(0).ClickAsync();
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("Alice");
        await grid.Locator($".{DataGrid.EditInput} input").FillAsync("Click");
        await cells.Nth(4).ClickAsync();
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:0:Name:Click");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("20");
    }

    [Fact]
    public async Task SnackbarLayer_DoesNotBlockCellEditorKeys()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-cell-edit");

        await BrowserReady.WaitAsync(page);
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        var cells = grid.Locator("tbody td[role='gridcell']");
        await Expect(cells.First).ToBeVisibleAsync();

        // The empty provider is on the page from the start; the shown toast is a status layer and
        // must not swallow the cell editor keys either.
        await page.Locator("#toast").ClickAsync();
        var toast = page.Locator($".{Flare.Css.Classes.Snackbar.Root}");
        await Expect(toast).ToBeVisibleAsync();

        await cells.Nth(0).ClickAsync();
        var input = grid.Locator($".{DataGrid.EditInput} input");
        await Expect(input).ToBeFocusedAsync();
        await input.FillAsync("TabToast");
        await page.Keyboard.PressAsync("Tab");
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:0:Name:TabToast");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("10");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToBeFocusedAsync();

        await page.Keyboard.PressAsync("Enter");
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:1:Score:10");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("20");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToBeFocusedAsync();

        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator("#cell-cancel-log")).ToContainTextAsync("1:1:Score:20");
        await Expect(grid.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(0);
        await Expect(toast).ToBeVisibleAsync();
    }

    [Fact]
    public async Task VisibleOverlay_YieldsCellEditorKeysUntilItIsGone()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-cell-edit");

        await BrowserReady.WaitAsync(page);
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        var cells = grid.Locator("tbody td[role='gridcell']");
        await Expect(cells.First).ToBeVisibleAsync();

        await cells.Nth(0).ClickAsync();
        var input = grid.Locator($".{DataGrid.EditInput} input");
        await Expect(input).ToHaveValueAsync("Alice");
        await Expect(input).ToBeFocusedAsync();
        await page.EvaluateAsync("""
            () => {
                const overlay = document.createElement('div');
                overlay.id = 'test-overlay';
                overlay.setAttribute('role', 'dialog');
                overlay.setAttribute('aria-label', 'Overlay');
                overlay.style.cssText = 'position:fixed;left:8px;top:8px;width:120px;height:48px;pointer-events:none';
                document.body.append(overlay);
            }
            """);

        // An open overlay owns the keys: Enter does not commit the cell underneath.
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.Locator("#cell-edit-log")).ToHaveTextAsync("");
        await Expect(input).ToHaveValueAsync("Alice");
        await Expect(input).ToBeFocusedAsync();

        await page.EvaluateAsync("() => document.querySelector('#test-overlay')?.remove()");
        await page.Keyboard.PressAsync("Enter");
        await Expect(page.Locator("#cell-edit-log")).ToContainTextAsync("0:0:Name:Alice");
        await Expect(grid.Locator($".{DataGrid.EditInput} input")).ToHaveValueAsync("Bob");
    }
}
