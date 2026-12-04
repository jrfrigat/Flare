using Flare.Css.Classes;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// A grid with no written Height spends the height its box gives it. bUnit can prove the classes; only
/// a browser can prove that `flex-basis` on a flex parent and `block-size` on a block one both resolve
/// to the box, that an auto-height parent still gives the grid its content height, and that a written
/// Height remains a cap.
/// </summary>
public sealed class DataGridFillTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1100, Height = 900 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-fill");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");
        return (context, page);
    }

    private static ILocator Grid(IPage page, string box) =>
        page.Locator($"#{box} .{DataGrid.Root}");

    private static async Task<double> HeightAsync(ILocator grid) =>
        await grid.EvaluateAsync<double>("el => el.getBoundingClientRect().height");

    [Fact]
    public async Task Grid_FillsABlockParentWithADefiniteHeight()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var grid = Grid(page, "block-box");
        await grid.Locator("tbody tr").First.WaitForAsync();
        Assert.InRange(await HeightAsync(grid), 299, 301);
    }

    [Fact]
    public async Task Grid_FillsTheRestOfAFlexParent()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var grid = Grid(page, "flex-box");
        await grid.Locator("tbody tr").First.WaitForAsync();
        // 300px box, 40px header and one 8px gap.
        Assert.InRange(await HeightAsync(grid), 250, 254);
    }

    [Fact]
    public async Task Grid_KeepsItsContentHeight_WhenTheParentHasNone()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var grid = Grid(page, "auto-box");
        await grid.Locator("tbody tr").First.WaitForAsync();
        var height = await HeightAsync(grid);
        Assert.True(height > 300, $"an unbounded grid must keep its content height, got {height}px");
    }

    [Fact]
    public async Task Grid_HeightStillCapsTheComponent()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var grid = Grid(page, "capped-box");
        await grid.Locator("tbody tr").First.WaitForAsync();
        Assert.InRange(await HeightAsync(grid), 119, 121);
    }

    [Fact]
    public async Task Grid_HeightAuto_OptsOutOfFilling()
    {
        var (context, page) = await OpenAsync();
        await using var _ = context;

        var grid = Grid(page, "optout-box");
        await grid.Locator("tbody tr").First.WaitForAsync();
        var height = await HeightAsync(grid);
        Assert.True(height > 300, $"Height=\"auto\" must keep the content height, got {height}px");
    }
}
