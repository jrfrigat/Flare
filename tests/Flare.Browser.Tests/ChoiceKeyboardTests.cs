using System.Text.RegularExpressions;
using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Choice cards keep their selection semantics in the real browser: radios navigate with arrow keys,
/// checkboxes toggle with Space and Tab, and a right-to-left group mirrors the card layout without
/// overflowing. bUnit can check the attributes; only a browser proves the native controls behave.
/// </summary>
public sealed class ChoiceKeyboardTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static Regex HasClass(string name) => new(Regex.Escape(name));

    [Fact]
    public async Task SingleSelectRadiosNavigateWithArrowKeys()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/choice-keyboard");
        await BrowserReady.WaitAsync(page);

        var radios = page.Locator("#single input[type=radio]");
        var cards = page.Locator($"#single .{Css.Classes.ChoiceCard.Root}");

        await cards.Nth(0).ClickAsync();
        await Expect(radios.Nth(0)).ToBeCheckedAsync();
        await Expect(cards.Nth(0)).ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));

        await radios.Nth(0).FocusAsync();
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(radios.Nth(1)).ToBeCheckedAsync();
        await Expect(cards.Nth(1)).ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));
        await Expect(cards.Nth(0)).Not.ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));

        await page.Keyboard.PressAsync("ArrowDown");
        await Expect(radios.Nth(2)).ToBeCheckedAsync();
        await Expect(cards.Nth(2)).ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));
    }

    [Fact]
    public async Task MultiSelectCheckboxesToggleWithSpaceAndTab()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/choice-keyboard");
        await BrowserReady.WaitAsync(page);

        var boxes = page.Locator("#multi input[type=checkbox]");
        var cards = page.Locator($"#multi .{Css.Classes.ChoiceCard.Root}");
        var status = page.Locator("#multi-status");

        await boxes.Nth(0).FocusAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(boxes.Nth(0)).ToBeCheckedAsync();
        await Expect(cards.Nth(0)).ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));
        await Expect(status).ToHaveTextAsync("a");

        await page.Keyboard.PressAsync("Tab");
        await Expect(boxes.Nth(1)).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(boxes.Nth(1)).ToBeCheckedAsync();
        await Expect(status).ToHaveTextAsync("a,b");

        await page.Keyboard.PressAsync("Shift+Tab");
        await Expect(boxes.Nth(0)).ToBeFocusedAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(boxes.Nth(0)).Not.ToBeCheckedAsync();
        await Expect(cards.Nth(0)).Not.ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));
        await Expect(status).ToHaveTextAsync("b");
    }

    [Fact]
    public async Task RightToLeftGroupMirrorsTheCardAndPaintsTheSelectedCheckbox()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/choice-keyboard");
        await BrowserReady.WaitAsync(page);

        var card = page.Locator($"#rtl .{Css.Classes.ChoiceCard.Root}").First;
        await Expect(card).ToBeVisibleAsync();
        await Expect(card).ToHaveClassAsync(HasClass(Css.Classes.ChoiceCard.Selected));

        var geometry = await page.EvaluateAsync<double[]>(
            $$"""
            () => {
                const card = document.querySelector('#rtl .{{Css.Classes.ChoiceCard.Root}}');
                const body = card.querySelector('.{{Css.Classes.ChoiceCard.Body}}');
                const control = card.querySelector('.{{Css.Classes.ChoiceCard.Control}}');
                const c = card.getBoundingClientRect();
                const b = body.getBoundingClientRect();
                const k = control.getBoundingClientRect();
                return [c.left, c.right, b.left, b.right, k.left, k.right, card.scrollWidth, card.clientWidth];
            }
            """);

        Assert.True(geometry[5] <= geometry[2] + 0.5,
            $"control right {geometry[5]} should sit left of the body left {geometry[2]} in RTL");
        Assert.True(geometry[4] >= geometry[0] - 0.5, "control escaped the card's left edge");
        Assert.True(geometry[3] <= geometry[1] + 0.5, "body escaped the card's right edge");
        Assert.True(geometry[6] <= geometry[7] + 1, $"card overflows horizontally: {geometry[6]} > {geometry[7]}");

        var controlSelector = $"#rtl .{Css.Classes.ChoiceCard.Root} .{Css.Classes.ChoiceCard.Control}";
        var selectedBackground = await page.EvaluateAsync<string>(
            "selector => getComputedStyle(document.querySelector(selector)).backgroundColor",
            controlSelector);
        Assert.NotEqual("rgba(0, 0, 0, 0)", selectedBackground);
    }
}
