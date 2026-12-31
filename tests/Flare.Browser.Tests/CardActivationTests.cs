using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The stretched native control is what makes a card keyboard- and screen-reader-correct: a link card
/// is announced as a link and follows it, a selectable card is announced as a checkbox and Space
/// toggles it. Both are reached by Tab.
/// </summary>
public sealed class CardActivationTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private async Task<IPage> OpenAsync(IBrowserContext context)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/card-activation");
        await BrowserReady.WaitAsync(page);
        await Expect(page.Locator("#selectable-card")).ToBeVisibleAsync();
        return page;
    }

    [Fact]
    public async Task ASelectableCard_IsACheckboxThatSpaceToggles()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        var checkbox = page.GetByRole(AriaRole.Checkbox, new() { Name = "Selectable card" });
        await Expect(checkbox).ToHaveAttributeAsync("aria-checked", "false");

        await checkbox.FocusAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(checkbox).ToHaveAttributeAsync("aria-checked", "true");
        await Expect(page.Locator("#status")).ToHaveTextAsync("selected");
        await Expect(page.Locator("#selectable-card"))
            .ToHaveClassAsync(new Regex(Regex.Escape(Css.Classes.Card.Selected)));

        await page.Keyboard.PressAsync("Space");
        await Expect(checkbox).ToHaveAttributeAsync("aria-checked", "false");
        await Expect(page.Locator("#status")).ToHaveTextAsync("not selected");
    }

    [Fact]
    public async Task ALinkCard_IsALinkAndFollowsIt()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        var link = page.GetByRole(AriaRole.Link, new() { Name = "Linked card" });
        await Expect(link).ToBeVisibleAsync();
        await Expect(link).ToHaveAttributeAsync("href", "#target");

        await link.ClickAsync();
        await Expect(page).ToHaveURLAsync(new Regex("#target$"));
    }

    [Fact]
    public async Task AnInteractiveCard_PaintsThePressedLayerAndDropsTheHoverLift()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        const string layer = "() => getComputedStyle(document.querySelector('#selectable-card'), '::after').backgroundColor";
        var card = page.Locator("#selectable-card");

        await card.HoverAsync();
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('#selectable-card'), '::after').backgroundColor !== 'rgba(0, 0, 0, 0)'");
        var hoverLayer = await page.EvaluateAsync<string>(layer);

        var box = await card.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        try
        {
            // The outlined card rests at level 0, so its hover lift is gone while the card is pressed.
            await Expect(card).ToHaveCSSAsync("box-shadow", "none");
            var pressedLayer = await page.EvaluateAsync<string>(layer);
            Assert.NotEqual(hoverLayer, pressedLayer);
        }
        finally
        {
            await page.Mouse.UpAsync();
        }
    }

    [Fact]
    public async Task ASelectedCard_KeepsItsRingUnderThePointer()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        var checkbox = page.GetByRole(AriaRole.Checkbox, new() { Name = "Selectable card" });
        await checkbox.FocusAsync();
        await page.Keyboard.PressAsync("Space");

        var card = page.Locator("#selectable-card");
        await Expect(card).ToHaveClassAsync(new Regex(Regex.Escape(Css.Classes.Card.Selected)));

        // The ring colour transitions in after the class lands; wait for the accent before reading.
        // The probe goes INSIDE the card: the theme's variables live on the theme root, not on body.
        var primary = await card.EvaluateAsync<string>(
            """
            el => {
                const probe = document.createElement('span');
                probe.style.color = 'var(--flare-color-primary)';
                el.appendChild(probe);
                const value = getComputedStyle(probe).color;
                probe.remove();
                return value;
            }
            """);
        await page.WaitForFunctionAsync(
            "expected => getComputedStyle(document.querySelector('#selectable-card')).borderTopColor === expected",
            primary);

        await card.HoverAsync();
        var hovered = await card.EvaluateAsync<string[]>(
            "el => [getComputedStyle(el).borderTopColor, getComputedStyle(el).borderTopWidth]");
        Assert.Equal(new[] { primary, "2px" }, hovered);
    }

    [Fact]
    public async Task BothCards_AreInTheTabOrder()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        var link = page.GetByRole(AriaRole.Link, new() { Name = "Linked card" });
        var checkbox = page.GetByRole(AriaRole.Checkbox, new() { Name = "Selectable card" });

        await link.FocusAsync();
        await page.Keyboard.PressAsync("Tab");
        await Expect(checkbox).ToBeFocusedAsync();

        await page.Keyboard.PressAsync("Shift+Tab");
        await Expect(link).ToBeFocusedAsync();
    }
}
