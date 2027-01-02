using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A MultiSelect with Chips grows by chip rows: the well's grid height is a floor, not a clip, so
/// four wrapped chips stay inside the control instead of spilling over the content below it.
/// </summary>
public sealed class MultiSelectChipWrapTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task FourWrappedChipsGrowTheWellAndStayInsideIt()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/multiselect-chips-wrap");
        await BrowserReady.WaitAsync(page);

        var chip = $".{Css.Classes.Multiselect.Chip}";
        var control = page.Locator($"#wrap-four .{Css.Classes.Multiselect.Control}");
        await Expect(control).ToBeVisibleAsync();
        var emptyHeight = (await control.BoundingBoxAsync())!.Height;

        await page.Locator("#wrap-four input[role=combobox]").ClickAsync();
        var chosen = new[] { "JavaScript", "TypeScript", "Kotlin", "Python" };
        for (var i = 0; i < chosen.Length; i++)
        {
            await page.GetByRole(AriaRole.Option, new() { Name = chosen[i], Exact = true }).ClickAsync();
            await Expect(page.Locator($"#wrap-four {chip}")).ToHaveCountAsync(i + 1);
        }
        await page.Keyboard.PressAsync("Escape");

        var chipCount = await page.Locator($"#wrap-four {chip}").CountAsync();
        Assert.Equal(4, chipCount);

        var geometry = await page.EvaluateAsync<double[]>(
            $$"""
            () => {
                const control = document.querySelector('#wrap-four .{{Css.Classes.Multiselect.Control}}');
                const controlRect = control.getBoundingClientRect();
                const chips = [...control.querySelectorAll('.{{Css.Classes.Multiselect.Chip}}')];
                const after = document.querySelector('#after').getBoundingClientRect();
                const maxChipBottom = Math.max(...chips.map(c => c.getBoundingClientRect().bottom));
                const minChipTop = Math.min(...chips.map(c => c.getBoundingClientRect().top));
                return [
                    controlRect.height,
                    maxChipBottom,
                    controlRect.bottom,
                    minChipTop,
                    after.top,
                    control.scrollWidth,
                    control.clientWidth,
                ];
            }
            """);

        Assert.True(geometry[0] > emptyHeight + 4, $"well height {geometry[0]} did not grow from {emptyHeight}");
        Assert.True(geometry[1] <= geometry[2] + 0.5, $"chips bottom {geometry[1]} exceed well bottom {geometry[2]}");
        Assert.True(geometry[3] >= geometry[2] - geometry[0] - 0.5, "chips escaped the well top");
        Assert.True(geometry[4] >= geometry[2] - 0.5, $"following content at {geometry[4]} overlaps well bottom {geometry[2]}");
        Assert.True(geometry[5] <= geometry[6] + 1, $"well overflows horizontally: {geometry[5]} > {geometry[6]}");
    }
}
