using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

public sealed class MultiSelectSelectAllTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task CtrlA_TogglesAllOptions_AndKeepsFocusOnTheCombobox()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/multiselect");
        await BrowserReady.WaitAsync(page);
        var combo = page.GetByRole(AriaRole.Combobox);
        await Expect(combo).ToHaveAttributeAsync("aria-keyshortcuts", "Control+A Meta+A");

        await combo.ClickAsync();
        var selectAll = page.GetByRole(AriaRole.Option, new() { Name = "Select all" });
        await Expect(selectAll).ToHaveAttributeAsync("aria-selected", "false");
        await Expect(selectAll).ToHaveAttributeAsync("aria-posinset", "1");
        await Expect(selectAll).ToHaveAttributeAsync("aria-setsize", "4");
        Assert.Null(await selectAll.GetAttributeAsync("aria-checked"));

        await combo.PressAsync("Control+a");
        await Expect(page.Locator("#selected")).ToHaveTextAsync("Berlin,Boston,Paris");
        await Expect(combo).ToBeFocusedAsync();
        await Expect(selectAll).ToHaveAttributeAsync("aria-selected", "true");
        var berlin = page.GetByRole(AriaRole.Option, new() { Name = "Berlin" });
        await Expect(berlin).ToHaveAttributeAsync("aria-posinset", "2");
        await Expect(berlin).ToHaveAttributeAsync("aria-setsize", "4");

        await combo.PressAsync("Control+a");
        await Expect(page.Locator("#selected")).ToHaveTextAsync("");
        await Expect(combo).ToBeFocusedAsync();

        await berlin.ClickAsync();
        await Expect(page.Locator("#selected")).ToHaveTextAsync("Berlin");
        var partial = page.GetByRole(AriaRole.Option, new() { Name = "Select all (some selected)" });
        await Expect(partial).ToHaveAttributeAsync("aria-selected", "false");
        await Expect(partial.Locator("[data-indeterminate=true]")).ToHaveCountAsync(1);

        var remove = page.GetByRole(AriaRole.Button, new() { Name = "Remove Berlin" });
        await Expect(remove).ToBeVisibleAsync();
        var box = await remove.BoundingBoxAsync();
        Assert.NotNull(box);
        Assert.True(box!.Width >= 24, $"Remove button width {box.Width} is below 24px.");
        Assert.True(box.Height >= 24, $"Remove button height {box.Height} is below 24px.");
        await remove.ClickAsync();
        await Expect(page.Locator("#selected")).ToHaveTextAsync("");
    }
}
