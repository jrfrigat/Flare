using Flare.Css.Classes;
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
    [InlineData(true)]
    [InlineData(false)]
    public async Task GridShortcuts_CopyWithPlainTextFallbackAndPasteWithoutDependingOnTheTypedLetter(bool richWrite)
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            Permissions = ["clipboard-read", "clipboard-write"],
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter");
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        await grid.PressAsync("Control+a");
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(6);
        Assert.Equal("", await page.EvaluateAsync<string>("() => getSelection().toString()"));

        await page.EvaluateAsync("""
            richWrite => {
                const writeText = navigator.clipboard.writeText.bind(navigator.clipboard);
                const write = navigator.clipboard.write.bind(navigator.clipboard);
                navigator.clipboard.writeText = async text => {
                    await writeText(text);
                    document.body.dataset.gridClipboardWritten = 'plain';
                };
                navigator.clipboard.write = async items => {
                    if (!richWrite) throw new DOMException('Rich write denied', 'NotAllowedError');
                    await write(items);
                    document.body.dataset.gridClipboardWritten = 'rich';
                };

                const host = document.getElementById('page-background');
                const rich = host.appendChild(document.createElement('div'));
                rich.id = 'rich-paste';
                rich.contentEditable = 'true';
                const plain = host.appendChild(document.createElement('textarea'));
                plain.id = 'plain-paste';
            }
            """, richWrite);
        await grid.DispatchEventAsync("keydown", new
        {
            code = "KeyC", key = "\u0421", ctrlKey = true, shiftKey = true, bubbles = true, cancelable = true,
        });
        const string expected = "Name\tCity\nAda\tLondon\nGrace\tNew York\nAlan\tManchester";
        await Expect(page.Locator("body")).ToHaveAttributeAsync("data-grid-clipboard-written", richWrite ? "rich" : "plain");
        Assert.Equal(expected,
            (await page.EvaluateAsync<string>("() => navigator.clipboard.readText()")).ReplaceLineEndings("\n"));
        var types = await page.EvaluateAsync<string[]>("async () => (await navigator.clipboard.read())[0].types");
        Assert.Contains("text/plain", types);
        Assert.Equal(richWrite, types.Contains("text/html", StringComparer.Ordinal));

        var richTarget = page.Locator("#rich-paste");
        await richTarget.PressAsync("Control+v");
        if (richWrite)
        {
            await Expect(richTarget.Locator("table th")).ToHaveTextAsync(["Name", "City"]);
            await Expect(richTarget.Locator("table td")).ToHaveTextAsync(["Ada", "London", "Grace", "New York", "Alan", "Manchester"]);
        }
        else
        {
            await Expect(richTarget).ToContainTextAsync("Manchester");
            await Expect(richTarget.Locator("table")).ToHaveCountAsync(0);
        }

        var plainTarget = page.Locator("#plain-paste");
        await plainTarget.PressAsync("Control+v");
        await Expect(plainTarget).ToHaveValueAsync(expected);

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
        await BrowserReady.WaitAsync(page);
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");

        var firstCell = page.Locator("tbody tr").First.Locator("td").First;
        await firstCell.ClickAsync();

        await Expect(page.Locator("td[aria-selected='true']")).ToHaveCountAsync(1);
        await Expect(page.Locator("td[aria-selected='false']")).ToHaveCountAsync(5);

        await firstCell.PressAsync("Escape");

        await Expect(page.Locator("td[aria-selected='true']")).ToHaveCountAsync(0);
        await Expect(page.Locator("td[aria-selected='false']")).ToHaveCountAsync(6);
    }

    [Fact]
    public async Task MouseDrag_PreviewsTheRangeLocallyAndCommitsOnceOnMouseUp()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter");
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        var cells = grid.Locator("tbody td[role='gridcell']");
        var from = await cells.Nth(0).BoundingBoxAsync();
        var to = await cells.Nth(3).BoundingBoxAsync();
        Assert.NotNull(from);
        Assert.NotNull(to);

        await page.Mouse.MoveAsync(from!.X + from.Width / 2, from.Y + from.Height / 2);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(to!.X + to.Width / 2, to.Y + to.Height / 2, new() { Steps = 4 });
        await Expect(grid.Locator($"td.{DataGrid.CellRange}")).ToHaveCountAsync(0);
        await Expect(grid.Locator($"tbody td.{DataGrid.CellPreviewRange}")).ToHaveCountAsync(4);
        await Expect(grid.Locator($"tbody td.{DataGrid.CellPreviewActive}")).ToHaveCountAsync(1);
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(0);

        await page.Mouse.UpAsync();
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(4);
        await Expect(grid.Locator($"td.{DataGrid.CellRange}")).ToHaveCountAsync(4);
        await Expect(grid.Locator($"td.{DataGrid.CellActive}")).ToHaveCountAsync(1);
        await Expect(grid.Locator($"tbody td.{DataGrid.CellPreviewRange}, tbody td.{DataGrid.CellPreviewActive}")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task ShiftClick_ExtendsTheRangeFromThePreviousAnchor()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-filter");
        var grid = page.GetByRole(AriaRole.Grid);
        await Expect(grid).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "table[role=grid]", "mousedown");
        var cells = grid.Locator("tbody td[role='gridcell']");
        await cells.Nth(0).ClickAsync();
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(1);

        await page.Keyboard.DownAsync("Shift");
        await cells.Nth(3).ClickAsync();
        await page.Keyboard.UpAsync("Shift");
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(4);
        await Expect(cells.Nth(3)).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(DataGrid.CellActive));
    }
}
