using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Header menu filtering in a real browser: the trigger is painted over the drawn header cell, opens
/// the shared DataGridFilterMenu popup in the top layer, applies a filter that narrows the rows and
/// clears it again. A scrolling column's trigger hides while it lies under the frozen columns.
/// </summary>
public sealed class CanvasDataGridFilterMenuBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/canvas-datagrid-menu");
        await page.WaitForSelectorAsync("#canvas-grid .flare-canvas-grid");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        await page.WaitForFunctionAsync(
            "() => { const host = document.querySelector('#canvas-grid .flare-canvas-grid');" +
            " const c = host.querySelector('[data-flare-cgd-canvas]');" +
            " const m = host.querySelector('.flare-canvas-grid__menu-cell');" +
            " return c && c.width > 50 && c.height > 50 && m && m.style.left !== ''; }");
        return (context, page);
    }

    [Fact]
    public async Task MenuTriggerSitsOverTheHeaderAndAppliesAndClearsAFilter()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var triggers = page.Locator($"#canvas-grid .flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}");
        await Expect(triggers).ToHaveCountAsync(2);
        Assert.Empty(await page.Locator("#canvas-grid .flare-canvas-grid__filter-cell").AllAsync());

        var layout = await page.EvaluateAsync<string>("""
            () => {
                const host = document.querySelector('#canvas-grid .flare-canvas-grid');
                const scroller = host.querySelector('[data-flare-cgd-scroller]');
                const s = scroller.getBoundingClientRect();
                const th = host.querySelector('[data-probe="th"]').getBoundingClientRect().height;
                const trigger = host.querySelector('.flare-canvas-grid__menu-cell button').getBoundingClientRect();
                return JSON.stringify({
                    left: s.left, top: s.top, headerHeight: th,
                    tx: trigger.left, ty: trigger.top, tw: trigger.width, th2: trigger.height,
                });
            }
            """);
        using var layoutDoc = System.Text.Json.JsonDocument.Parse(layout);
        var root = layoutDoc.RootElement;
        double left = root.GetProperty("left").GetDouble();
        double top = root.GetProperty("top").GetDouble();
        double headerHeight = root.GetProperty("headerHeight").GetDouble();
        double tx = root.GetProperty("tx").GetDouble();
        double ty = root.GetProperty("ty").GetDouble();
        Assert.InRange(ty, top, top + headerHeight - root.GetProperty("th2").GetDouble() + 1);
        // The first menu belongs to the Name column, which starts after the 56px frozen # column.
        Assert.InRange(tx, left + 56, left + 56 + 180);
        Assert.InRange(tx + root.GetProperty("tw").GetDouble(), left + 56, left + 56 + 180 + 1);

        await triggers.First.ClickAsync();
        var popup = page.Locator($".{Css.Classes.DataGrid.FilterMenu}");
        await Expect(popup).ToBeVisibleAsync();
        var popupBox = await popup.BoundingBoxAsync();
        Assert.NotNull(popupBox);
        Assert.True(popupBox!.Width > 100);
        Assert.InRange(popupBox.X, 0, 1280 - popupBox.Width + 1);
        Assert.InRange(popupBox.Y, 0, 900 - 10);

        var valueInput = page.Locator($".{Css.Classes.DataGrid.FilterMenu} .{Css.Classes.DataGrid.FilterMenuField}").Nth(2).Locator("input");
        await valueInput.FillAsync("Row 0");
        await page.Locator($".{Css.Classes.DataGrid.FilterMenuActions} button").Last.ClickAsync();

        await Expect(page.Locator("#last-filter")).ToHaveTextAsync("name:Contains:Row 0");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-scroller]")).ToHaveAttributeAsync("aria-rowcount", "9");
        await Expect(page.Locator($".{Css.Classes.DataGrid.FilterMenu}")).ToHaveCountAsync(0);
        await Expect(page.Locator($"#canvas-grid .flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTriggerActive}")).ToHaveCountAsync(1);

        await page.Locator($"#canvas-grid .flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTrigger}")
            .First.ClickAsync();
        await page.Locator($".{Css.Classes.DataGrid.FilterMenuActions} button").First.ClickAsync();

        await Expect(page.Locator("#last-filter")).ToHaveTextAsync("");
        await Expect(page.Locator("#canvas-grid [data-flare-cgd-scroller]")).ToHaveAttributeAsync("aria-rowcount", "60");
        await Expect(page.Locator($"#canvas-grid .flare-canvas-grid__menu-cell .{Css.Classes.DataGrid.FilterTriggerActive}")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task ScrollableMenuTriggerHidesUnderFrozenColumns()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        await page.EvaluateAsync(
            "() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 190; }"); // clamps to the 188px range
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#canvas-grid .flare-canvas-grid__menu-cell[data-flare-cgd-col=\"1\"]')).visibility === 'hidden'");

        await page.EvaluateAsync(
            "() => { document.querySelector('#canvas-grid [data-flare-cgd-scroller]').scrollLeft = 0; }");
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#canvas-grid .flare-canvas-grid__menu-cell[data-flare-cgd-col=\"1\"]')).visibility === 'visible'");
    }
}
