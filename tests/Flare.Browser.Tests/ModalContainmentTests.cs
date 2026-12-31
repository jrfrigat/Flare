using System.Text.Json;
using System.Text.RegularExpressions;
using Flare.Css;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A drawer, the layout's floating drawer with its scrim, and a fixed overlay opened inside a lazy
/// wrapper and a query container have to cover the viewport and keep their panel usable: the
/// containment of an ancestor must not clip the scrim or pin the panel inside its box. An absolute
/// overlay is positioned inside its parent on purpose and stays there.
/// </summary>
public sealed class ModalContainmentTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private const string Drawer = "." + Css.Classes.Drawer.Root;
    private const string DrawerScrim = "." + Css.Classes.Drawer.Scrim;
    private const string LayoutScrim = "." + Css.Classes.Layout.Scrim;
    private const string LayoutDrawer = "." + Css.Classes.Layout.Drawer;
    private const string Overlay = "." + Css.Classes.Overlay.Root;
    private const string AbsoluteOverlay = "." + Css.Classes.Overlay.Absolute;

    [Fact]
    public async Task DrawerInsideLazy_CoversViewport_ClosesOnScrimClick_AndOnEscape()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await OpenAsync(context);

        await page.Locator("#open-drawer").ClickAsync();
        await Expect(page.Locator(DrawerScrim)).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, DrawerScrim);
        await WaitForTopLayerAsync(page, Drawer);
        await WaitForSettledAsync(page, Drawer);

        var scrim = await BoxAsync(page, DrawerScrim);
        AssertCoversViewport(scrim, 0);

        var panel = await BoxAsync(page, Drawer);
        Assert.True(panel.Right <= 900 + 1 && panel.Top >= -1 && panel.Bottom <= 700 + 1,
            "the drawer panel has to sit inside the viewport, not the contained box");
        Assert.True(panel.Height > 600, "the side drawer spans the viewport height");
        Assert.True(await IsTopmostAsync(page, panel.X + panel.Width / 2, panel.Y + panel.Height / 2, Drawer),
            $"the panel sits above its scrim: panel={panel}, hit={await HitAsync(page, panel.X + panel.Width / 2, panel.Y + panel.Height / 2)}");

        // A click on the scrim outside the panel closes the drawer.
        await page.Mouse.ClickAsync(880, 350);
        await Expect(page.Locator(DrawerScrim)).ToBeHiddenAsync();
        await Expect(page.Locator(Drawer)).Not.ToHaveClassAsync(new Regex(Css.Classes.Drawer.Open));

        await page.Locator("#open-drawer").ClickAsync();
        await WaitForTopLayerAsync(page, DrawerScrim);
        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator(DrawerScrim)).ToBeHiddenAsync();
    }

    [Fact]
    public async Task LayoutDrawerInsideLazy_CoversViewport_WithScrimBelowThePanel()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await OpenAsync(context);

        await page.Locator("#toggle-layout-drawer").ClickAsync();
        await Expect(page.Locator(LayoutScrim)).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, LayoutScrim);
        await WaitForTopLayerAsync(page, LayoutDrawer);
        await WaitForSettledAsync(page, LayoutDrawer);

        var scrim = await BoxAsync(page, LayoutScrim);
        AssertCoversViewport(scrim, scrim.Y);
        var panel = await BoxAsync(page, LayoutDrawer);
        Assert.True(panel.Left >= -1 && panel.Bottom <= 700 + 1,
            $"the floating layout drawer sits inside the viewport: panel={panel}, scrim={scrim}");
        Assert.True(panel.Height > 500, "the floating layout drawer spans the height below the app bar");
        Assert.True(await IsTopmostAsync(page, panel.X + panel.Width / 2, panel.Y + panel.Height / 2, LayoutDrawer),
            "the drawer panel sits above the layout scrim, not under it");

        await page.Mouse.ClickAsync(880, 650);
        await Expect(page.Locator(LayoutScrim)).ToBeHiddenAsync();
        await Expect(page.Locator(LayoutDrawer)).Not.ToHaveClassAsync(new Regex(Css.Classes.Layout.DrawerOpenMod));
    }

    [Fact]
    public async Task FixedOverlayInsideLazy_CoversViewport_AndBackdropDismisses()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await OpenAsync(context);

        await page.Locator("#open-overlay").ClickAsync();
        await Expect(page.Locator(Overlay)).ToBeVisibleAsync();
        await WaitForTopLayerAsync(page, Overlay);

        AssertCoversViewport(await BoxAsync(page, Overlay), 0);

        await page.Mouse.ClickAsync(20, 20);
        await Expect(page.Locator("#overlay-closed")).ToHaveTextAsync("1");
        await Expect(page.Locator(Overlay)).ToBeHiddenAsync();
    }

    [Fact]
    public async Task AbsoluteOverlay_StaysInsideItsParent()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 900, Height = 700 }
        });
        var page = await OpenAsync(context);

        await page.Locator("#open-absolute").ClickAsync();
        var overlay = page.Locator(AbsoluteOverlay);
        await Expect(overlay).ToBeVisibleAsync();
        Assert.Null(await overlay.GetAttributeAsync("popover"));

        // Read both boxes in one frame so a late font or layout shift cannot move one between reads.
        var rects = await page.EvaluateAsync<JsonElement>("""
            (selector) => {
                const box = el => {
                    const r = el.getBoundingClientRect();
                    return { x: r.x, y: r.y, width: r.width, height: r.height };
                };
                return { host: box(document.querySelector('#absolute-host')), overlay: box(document.querySelector(selector)) };
            }
            """, AbsoluteOverlay);
        var host = new Box(rects.GetProperty("host").GetProperty("x").GetDouble(),
            rects.GetProperty("host").GetProperty("y").GetDouble(),
            rects.GetProperty("host").GetProperty("width").GetDouble(),
            rects.GetProperty("host").GetProperty("height").GetDouble());
        var box = new Box(rects.GetProperty("overlay").GetProperty("x").GetDouble(),
            rects.GetProperty("overlay").GetProperty("y").GetDouble(),
            rects.GetProperty("overlay").GetProperty("width").GetDouble(),
            rects.GetProperty("overlay").GetProperty("height").GetDouble());
        Assert.InRange(Math.Abs(box.X - host.X), 0, 1);
        Assert.InRange(Math.Abs(box.Y - host.Y), 0, 1);
        Assert.InRange(Math.Abs(box.Width - host.Width), 0, 1);
        Assert.InRange(Math.Abs(box.Height - host.Height), 0, 1);
    }

    private async Task<IPage> OpenAsync(IBrowserContext context)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/modal-containment");
        await Expect(page.Locator("#open-drawer")).ToBeVisibleAsync();
        await BrowserReady.WaitAsync(page);
        // The overlay module is evaluated on the first interop call; importing it waits for the same
        // module so a click cannot arrive before its exports exist.
        await page.EvaluateAsync("() => import('./_content/Flare.Components/js/flare-overlay.js')");
        return page;
    }

    private sealed record Box(double X, double Y, double Width, double Height)
    {
        public double Left => X;
        public double Top => Y;
        public double Right => X + Width;
        public double Bottom => Y + Height;
    }

    private static async Task<Box> BoxAsync(IPage page, string selector)
    {
        var rect = await page.EvaluateAsync<JsonElement>(@"(selector) => {
            const el = document.querySelector(selector);
            if (!el) throw new Error('missing ' + selector);
            const r = el.getBoundingClientRect();
            return { x: r.x, y: r.y, width: r.width, height: r.height };
        }", selector);
        return new Box(rect.GetProperty("x").GetDouble(), rect.GetProperty("y").GetDouble(),
            rect.GetProperty("width").GetDouble(), rect.GetProperty("height").GetDouble());
    }

    private static void AssertCoversViewport(Box box, double expectedTop)
    {
        Assert.InRange(Math.Abs(box.X), 0, 1);
        Assert.InRange(Math.Abs(box.Y - expectedTop), 0, 1);
        Assert.InRange(Math.Abs(box.Width - 900), 0, 1);
        Assert.InRange(Math.Abs(box.Bottom - 700), 0, 1);
    }

    private static Task WaitForTopLayerAsync(IPage page, string selector) =>
        page.WaitForFunctionAsync(
            "(selector) => document.querySelector(selector)?.matches(':popover-open') === true", selector);

    // The sides slide in with a transform transition; measure the box once the slide has finished.
    private static Task WaitForSettledAsync(IPage page, string selector) =>
        page.WaitForFunctionAsync(
            "(selector) => { const el = document.querySelector(selector); if (!el) return false; "
            + "const t = getComputedStyle(el).transform; return t === 'none' || t === 'matrix(1, 0, 0, 1, 0, 0)'; }",
            selector);

    private static async Task<bool> IsTopmostAsync(IPage page, double x, double y, string surfaceSelector) =>
        await page.EvaluateAsync<bool>(@"({ x, y, selector }) => {
            const el = document.elementFromPoint(x, y);
            return !!el && !!el.closest(selector);
        }", new { x, y, selector = surfaceSelector });

    private static Task<string> HitAsync(IPage page, double x, double y) =>
        page.EvaluateAsync<string>(@"({ x, y }) => {
            const el = document.elementFromPoint(x, y);
            return el ? el.tagName + '.' + (typeof el.className === 'string' ? el.className : '') : 'null';
        }", new { x, y });
}
