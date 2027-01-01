using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A filled OTP cell must accept a replacement digit without Delete first: the browser only replaces
/// text that is selected, so focus and click have to select the cell content while maxlength="1" stays.
/// </summary>
public sealed class OtpEditTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ClickingAFilledCellAndTypingReplacesTheDigit()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/otp-edit");
        await BrowserReady.WaitAsync(page);

        var cells = page.Locator("#otp-edit input");
        await Expect(cells).ToHaveCountAsync(6);
        await Expect(page.Locator("#otp-edit-value")).ToHaveTextAsync("123456");

        await cells.Nth(2).ClickAsync();
        await WaitForCellSelectionAsync(page, "#otp-edit input", 2);
        await page.Keyboard.PressAsync("9");

        await Expect(page.Locator("#otp-edit-value")).ToHaveTextAsync("129456");
        await Expect(cells.Nth(3)).ToBeFocusedAsync();
    }

    [Fact]
    public async Task TypingOverAFullCodeAfterAnErrorReplacesItAndClearsTheError()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/otp-edit");
        await BrowserReady.WaitAsync(page);

        var cells = page.Locator("#otp-error input");
        await Expect(cells).ToHaveCountAsync(6);
        await Expect(page.Locator("#otp-error-value")).ToHaveTextAsync("000000");
        await Expect(page.Locator("#otp-error-state")).ToHaveTextAsync("invalid");

        await cells.Nth(0).ClickAsync();
        await WaitForCellSelectionAsync(page, "#otp-error input", 0);

        const string code = "123456";
        for (var i = 0; i < code.Length; i++)
        {
            await page.Keyboard.PressAsync(code[i].ToString());
            if (i < code.Length - 1)
                await WaitForCellSelectionAsync(page, "#otp-error input", i + 1);
        }

        await Expect(page.Locator("#otp-error-value")).ToHaveTextAsync("123456");
        await Expect(page.Locator("#otp-error-state")).ToHaveTextAsync("valid");
    }

    private static Task WaitForCellSelectionAsync(IPage page, string selector, int index) =>
        page.WaitForFunctionAsync(
            """
            ([sel, i]) => {
                const el = document.querySelectorAll(sel)[i];
                return document.activeElement === el
                    && el.value.length === 1
                    && el.selectionStart === 0
                    && el.selectionEnd === 1;
            }
            """,
            new object[] { selector, index });
}
