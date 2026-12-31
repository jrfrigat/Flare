using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A resizable handle reads changed limits, and a splitter with Value but no ValueVariable stays in
/// the value mode instead of silently resizing its neighbours.
/// </summary>
public sealed class ResizableSplitterTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Resizable_AppliesChangedLimits()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#resizable-box [role=separator]')?.hasAttribute('aria-valuenow')");

        var handle = page.Locator("#resizable-box [role='separator']");
        await ListenerWait.ForAsync(page, "#resizable-box [role=separator]", "keydown");
        await handle.FocusAsync();
        await page.Keyboard.PressAsync("End");
        await Expect(page.Locator($"#resizable-box .{Css.Classes.Resizable.Root}")).ToHaveCSSAsync("width", "300px");

        await page.Locator("#raise-max").ClickAsync();
        await Expect(page.Locator("#max-value")).ToHaveTextAsync("500px");
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#resizable-box [role=separator]')?.getAttribute('aria-valuemax') === '500'");
        await handle.FocusAsync();
        await page.Keyboard.PressAsync("End");
        await Expect(page.Locator($"#resizable-box .{Css.Classes.Resizable.Root}")).ToHaveCSSAsync("width", "500px");
    }

    [Fact]
    public async Task ResizableHandle_HoversWithTheSplitterTokens()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#resizable-box [role=separator]')?.hasAttribute('aria-valuenow')");

        var splitter = page.Locator("#splitter-row [role='separator']");
        await splitter.HoverAsync();
        var splitterHover = await WaitForBackgroundAsync(splitter);

        var handle = page.Locator("#resizable-box [role='separator']");
        await handle.HoverAsync();
        var handleHover = await WaitForBackgroundAsync(handle, splitterHover);
        Assert.Equal(splitterHover, handleHover);
    }

    // A transparent computed color is reported as oklab(0 0 0 / 0) as well as rgba(0, 0, 0, 0), so
    // compare real alpha and wait for the hover transition to settle before reading the paint.
    private static async Task<string> WaitForBackgroundAsync(ILocator element, string? expected = null)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (true)
        {
            var color = await element.EvaluateAsync<string>("""
                (el, expected) => {
                    const color = getComputedStyle(el).backgroundColor;
                    let alpha = 0;
                    if (color && color !== 'transparent') {
                        const slash = color.match(/\/\s*([0-9.]+)(%?)\s*\)/);
                        if (slash) alpha = slash[2] === '%' ? parseFloat(slash[1]) / 100 : parseFloat(slash[1]);
                        else {
                            const rgba = color.match(/^rgba?\(([^)]+)\)$/);
                            if (rgba) {
                                const parts = rgba[1].split(',').map(Number);
                                alpha = parts.length === 4 ? parts[3] : 1;
                            } else alpha = 1;
                        }
                    }
                    if (!(alpha > 0)) return null;
                    if (el.getAnimations().some(a => a.playState === 'running')) return null;
                    if (expected !== null && color !== expected) return null;
                    return color;
                }
                """, expected);
            if (color is not null) return color;
            if (DateTime.UtcNow > deadline)
                throw new TimeoutException($"No settled background on {element} (expected {expected ?? "opaque"}).");
            await Task.Delay(25);
        }
    }

    [Fact]
    public async Task Splitter_ValueWithoutVariable_StaysInValueMode()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            $"() => document.querySelector('#splitter-row [role=separator]')?.classList.contains('{Css.Classes.Splitter.Horizontal}')");

        var gutter = page.Locator("#splitter-row [role='separator']");
        await ListenerWait.ForAsync(page, "#splitter-row [role=separator]", "keydown");
        await gutter.FocusAsync();
        await page.Keyboard.PressAsync("End");

        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "500");
        await Expect(page.Locator("#split-size")).ToHaveTextAsync("500px");
        Assert.Equal(300, await page.Locator("#pane-a").EvaluateAsync<double>("el => el.getBoundingClientRect().width"));
        Assert.Equal(300, await page.Locator("#pane-b").EvaluateAsync<double>("el => el.getBoundingClientRect().width"));
    }

    [Fact]
    public async Task Resizable_DragClampsToLimitsAndKeysStep()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#resizable-box [role=separator]')?.hasAttribute('aria-valuenow')");

        var root = page.Locator($"#resizable-box .{Css.Classes.Resizable.Root}");
        var handle = page.Locator("#resizable-box [role='separator']");
        await ListenerWait.ForAsync(page, "#resizable-box [role=separator]", "pointerdown");
        await ListenerWait.ForAsync(page, "#resizable-box [role=separator]", "keydown");

        var box = await handle.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(box.X + box.Width / 2 - 150, box.Y + box.Height / 2, new() { Steps = 8 });
        await page.Mouse.UpAsync();
        await Expect(root).ToHaveCSSAsync("width", "100px");

        box = await handle.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(box.X + box.Width / 2 + 300, box.Y + box.Height / 2, new() { Steps = 8 });
        await page.Mouse.UpAsync();
        await Expect(root).ToHaveCSSAsync("width", "300px");

        await handle.FocusAsync();
        await page.Keyboard.PressAsync("Home");
        await Expect(root).ToHaveCSSAsync("width", "100px");
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(root).ToHaveCSSAsync("width", "116px");
        await page.Keyboard.PressAsync("End");
        await Expect(root).ToHaveCSSAsync("width", "300px");
    }

    [Fact]
    public async Task Splitter_HomeStepsShiftAndDragReportWithinLimits()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/resizable-splitter");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync(
            $"() => document.querySelector('#splitter-row [role=separator]')?.classList.contains('{Css.Classes.Splitter.Horizontal}')");

        var gutter = page.Locator("#splitter-row [role='separator']");
        var size = page.Locator("#split-size");
        await ListenerWait.ForAsync(page, "#splitter-row [role=separator]", "pointerdown");
        await ListenerWait.ForAsync(page, "#splitter-row [role=separator]", "keydown");

        await gutter.FocusAsync();
        await page.Keyboard.PressAsync("Home");
        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "200");
        await Expect(size).ToHaveTextAsync("200px");
        await page.Keyboard.PressAsync("ArrowRight");
        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "216");
        await page.Keyboard.PressAsync("Shift+ArrowRight");
        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "256");
        await Expect(size).ToHaveTextAsync("256px");
        await page.Keyboard.PressAsync("End");
        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "500");

        var box = await gutter.BoundingBoxAsync();
        await page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(box.X + box.Width / 2 - 100, box.Y + box.Height / 2, new() { Steps = 8 });
        await page.Mouse.UpAsync();
        await Expect(gutter).ToHaveAttributeAsync("aria-valuenow", "400");
        await Expect(size).ToHaveTextAsync("400px");
    }

    [Fact]
    public async Task SplitterNextToAScrollbar_DoesNotCaptureHoverOverTheScrollbar()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'fluent2');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/splitter-scroll");
        await page.WaitForSelectorAsync($".{Css.Classes.Theme.ForTheme("fluent2")} #splitter-columns [role=separator]");
        await BrowserReady.WaitAsync(page);

        // Fluent UI 2 has a 0.5rem gutter; the old 24px hit area reached eight pixels into each neighbour.
        foreach (var (group, scroll, horizontal) in new[]
                 {
                     ("#splitter-columns", "#scroll-left", true),
                     ("#splitter-rows", "#scroll-top", false),
                 })
        {
            var splitter = page.Locator($"{group} [role='separator']");
            var box = (await splitter.BoundingBoxAsync())!;
            Assert.InRange(horizontal ? box.Width : box.Height, 7.0, 9.0);
            var overflows = await page.Locator(scroll).EvaluateAsync<bool>(
                horizontal ? "el => el.scrollHeight > el.clientHeight" : "el => el.scrollWidth > el.clientWidth");
            Assert.True(overflows, $"{group}: the scroll port should overflow along the axis next to the splitter");

            await page.Mouse.MoveAsync(box.X + box.Width / 2, box.Y + box.Height / 2);
            await page.EvaluateAsync<bool>("() => new Promise(resolve => requestAnimationFrame(() => resolve(true)))");
            Assert.True(await splitter.EvaluateAsync<bool>("el => el.matches(':hover')"),
                $"{group}: the splitter itself must still take hover");

            var x = horizontal ? box.X - 4 : box.X + box.Width / 2;
            var y = horizontal ? box.Y + box.Height / 2 : box.Y - 4;
            await page.Mouse.MoveAsync(x, y);
            await page.EvaluateAsync<bool>("() => new Promise(resolve => requestAnimationFrame(() => resolve(true)))");
            Assert.False(await splitter.EvaluateAsync<bool>("el => el.matches(':hover')"),
                $"{group}: hovering the neighbouring scroll bar must not hover the splitter");
            var hitSplitter = await page.EvaluateAsync<bool>(
                "([x, y]) => document.elementFromPoint(x, y)?.closest('[role=separator]') !== null",
                new[] { (double)x, (double)y });
            Assert.False(hitSplitter, $"{group}: elementFromPoint inside the neighbour found the splitter");
        }
    }
}
