using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The column resize handle is a focusable separator: the arrow keys change the width without a
/// pointer and the ARIA range follows the measured column.
/// </summary>
public sealed class DataGridColumnResizeTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Theory]
    [InlineData("visualstudio")]
    [InlineData("fluent2")]
    public async Task ResizeHandle_IsAKeyboardSeparator(string theme)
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

        var handle = page.Locator($".{DataGrid.ResizeHandle}").First;
        await Expect(handle).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, "." + DataGrid.ResizeHandle, "keydown");
        await Expect(handle).ToHaveAttributeAsync("role", "separator");
        await Expect(handle).ToHaveAttributeAsync("tabindex", "0");
        await Expect(handle).ToHaveAttributeAsync("aria-orientation", "vertical");
        await Expect(handle).ToHaveAttributeAsync("aria-valuemin", "40");
        Assert.False(string.IsNullOrWhiteSpace(await handle.GetAttributeAsync("aria-label")));

        var header = page.Locator("th").First;
        var before = await WidthAsync(header);

        await handle.FocusAsync();
        await Expect(handle).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("ArrowRight");

        var after = await WidthAsync(header);
        Assert.True(after >= before + 7, $"Expected the column to grow by the 8px step, {before} -> {after}.");
        Assert.Equal(after, await ValueAsync(handle), 1);
    }

    private static Task<double> WidthAsync(ILocator element) =>
        element.EvaluateAsync<double>("el => el.getBoundingClientRect().width");

    private static Task<double> ValueAsync(ILocator element) =>
        element.EvaluateAsync<double>("el => Number(el.getAttribute('aria-valuenow'))");
}
