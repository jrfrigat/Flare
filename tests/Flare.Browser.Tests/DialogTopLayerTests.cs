using System.Text.Json;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A dialog inside a lazy wrapper and a query container has to cover the viewport: the wrapper's
/// containment must not become its containing block or clip it. The modal and toast surfaces live in
/// the top layer, so their order is the order they were shown in, except that a toast is always raised
/// above a modal.
/// </summary>
public sealed class DialogTopLayerTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static string Scrim => "." + Css.Classes.Dialog.Scrim;
    private static string Toast => "." + Css.Classes.Snackbar.Root;
    private static string ToastHost => "." + Css.Classes.Snackbar.Provider;
    private static string MsgBoxScrim => "." + Css.Classes.Msgbox.Scrim;
    private static string MsgBox => "." + Css.Classes.Msgbox.Root;

    [Fact]
    public async Task DialogInsideLazy_CoversViewport_AndIsInTopLayer()
    {
        var page = await OpenAsync();
        await page.Locator("#open-dialog").ClickAsync();
        await Expect(page.Locator(Scrim)).ToBeVisibleAsync();

        var info = await page.EvaluateAsync<JsonElement>(@"({ scrimSelector, panelSelector }) => {
            const s = document.querySelector(scrimSelector);
            const r = s.getBoundingClientRect();
            const p = s.querySelector(panelSelector).getBoundingClientRect();
            return {
                x: r.x, y: r.y, width: r.width, height: r.height,
                vw: innerWidth, vh: innerHeight,
                px: p.x, py: p.y, pw: p.width, ph: p.height,
                open: s.matches(':popover-open')
            };
        }", new { scrimSelector = Scrim, panelSelector = "." + Css.Classes.Dialog.Root });

        Assert.True(info.GetProperty("open").GetBoolean(), "the scrim has to be the top-layer popover");
        Assert.InRange(Math.Abs(info.GetProperty("x").GetDouble()), 0, 1);
        Assert.InRange(Math.Abs(info.GetProperty("y").GetDouble()), 0, 1);
        Assert.InRange(Math.Abs(info.GetProperty("width").GetDouble() - info.GetProperty("vw").GetDouble()), 0, 1);
        Assert.InRange(Math.Abs(info.GetProperty("height").GetDouble() - info.GetProperty("vh").GetDouble()), 0, 1);

        Assert.True(info.GetProperty("px").GetDouble() >= -1);
        Assert.True(info.GetProperty("py").GetDouble() >= -1);
        Assert.True(info.GetProperty("px").GetDouble() + info.GetProperty("pw").GetDouble()
            <= info.GetProperty("vw").GetDouble() + 1);
        Assert.True(info.GetProperty("py").GetDouble() + info.GetProperty("ph").GetDouble()
            <= info.GetProperty("vh").GetDouble() + 1);
    }

    [Fact]
    public async Task ToastRaisedByOpenDialog_IsAboveIt()
    {
        var page = await OpenAsync();
        await page.Locator("#open-dialog").ClickAsync();
        await Expect(page.Locator(Scrim)).ToBeVisibleAsync();
        await page.Locator("#dialog-toast").ClickAsync();
        var toast = page.Locator(Toast).First;
        await Expect(toast).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, ToastHost);

        Assert.True(await IsTopmostAsync(page, toast, Toast));
    }

    [Fact]
    public async Task ToastShownBeforeDialog_IsRaisedAboveItWhenTheDialogOpens()
    {
        var page = await OpenAsync();
        await page.Locator("#show-toast").ClickAsync();
        var toast = page.Locator(Toast).First;
        await Expect(toast).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, ToastHost);

        await page.Locator("#open-dialog").ClickAsync();
        await Expect(page.Locator(Scrim)).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, Scrim);

        Assert.True(await IsTopmostAsync(page, toast, Toast));
    }

    [Fact]
    public async Task MessageBoxOverInlineDialog_IsAboveIt()
    {
        var page = await OpenAsync();
        await page.Locator("#open-dialog").ClickAsync();
        await Expect(page.Locator(Scrim)).ToBeVisibleAsync();
        await page.Locator("#dialog-box").ClickAsync();
        var box = page.GetByRole(AriaRole.Alertdialog, new() { Name = "Box", Exact = true });
        await Expect(box).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, MsgBoxScrim);

        Assert.True(await IsTopmostAsync(page, box, MsgBox));
    }

    private async Task<IPage> OpenAsync()
    {
        var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/dialog-top-layer");
        await Expect(page.Locator("#open-dialog")).ToBeVisibleAsync();
        // The overlay module is evaluated on the first interop call; importing it waits for the same
        // module so a click cannot arrive before its exports exist.
        await page.EvaluateAsync("() => import('./_content/Flare.Components/js/flare-overlay.js')");
        return page;
    }

    private static Task WaitForTopLayerAsync(IPage page, string selector) =>
        page.WaitForFunctionAsync(
            "(selector) => document.querySelector(selector)?.matches(':popover-open') === true", selector);

    private static async Task<bool> IsTopmostAsync(IPage page, ILocator target, string surfaceSelector)
    {
        var rect = await target.EvaluateAsync<double[]>(
            "el => { const r = el.getBoundingClientRect(); return [r.x, r.y, r.width, r.height]; }");
        return await page.EvaluateAsync<bool>(@"({ x, y, selector }) => {
            const el = document.elementFromPoint(x, y);
            return !!el && !!el.closest(selector);
        }", new { x = rect[0] + rect[2] / 2, y = rect[1] + rect[3] / 2, selector = surfaceSelector });
    }
}
