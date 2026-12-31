using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The column filter popup as a user meets it: the header affixes sit on the text's line, the panel can
/// be resized and remembers that size, and a grid of hundreds of rows does not re-render while someone
/// types or checks values in the popup.
/// </summary>
public sealed class DataGridFilterPopupTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private async Task<IPage> OpenAsync(string path)
    {
        var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1000, Height = 800 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}{path}");
        await BrowserReady.WaitAsync(page);
        return page;
    }

    [Fact]
    public async Task HeaderAffixes_ShareTheLabelLine()
    {
        var page = await OpenAsync("/datagrid-filter");
        var header = page.Locator("th").First;
        await header.ClickAsync(); // apply a sort, which reveals the sort arrow

        var label = await header.Locator($".{DataGrid.ThLabel}").BoundingBoxAsync();
        var sort = await header.Locator($".{DataGrid.SortIcon}").BoundingBoxAsync();
        var trigger = await header.Locator($"button.{DataGrid.FilterTrigger}").BoundingBoxAsync();

        Assert.NotNull(label);
        Assert.NotNull(sort);
        Assert.NotNull(trigger);
        var center = label!.Y + label.Height / 2;
        Assert.InRange((double)(sort!.Y + sort.Height / 2), center - 1.5, center + 1.5);
        Assert.InRange((double)(trigger!.Y + trigger.Height / 2), center - 1.5, center + 1.5);
    }

    [Fact]
    public async Task FilterMenu_IsResizable_AndRemembersItsSize()
    {
        var page = await OpenAsync("/datagrid-filter-big");
        var trigger = page.Locator($"button.{DataGrid.FilterTrigger}").First;
        var menu = page.Locator($".{DataGrid.FilterMenu}");

        await trigger.ClickAsync();
        await Expect(menu).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(menu).Not.ToHaveAttributeAsync("data-flare-popup-pending", string.Empty);
        // The shared resize grip; the panel grows away from its top-left anchor. Wait for the gate to
        // be armed before pressing it, and for the stored size's render before measuring.
        var grip = menu.Locator($".{DataGrid.FilterResizer}");
        await Expect(grip).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, $".{DataGrid.FilterMenu} .{DataGrid.FilterResizer}", "pointerdown");
        var before = await menu.BoundingBoxAsync();
        Assert.NotNull(before);

        var handle = await grip.BoundingBoxAsync();
        Assert.NotNull(handle);
        var x = handle!.X + handle.Width / 2;
        var y = handle.Y + handle.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x + 140, y + 90, new() { Steps = 12 });
        await page.Mouse.UpAsync();
        await Expect(menu).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(DataGrid.FilterMenuSized));

        var resized = await menu.BoundingBoxAsync();
        Assert.NotNull(resized);
        Assert.True(resized!.Width > before.Width + 60, $"width {before.Width} -> {resized.Width}");
        Assert.True(resized.Height > before.Height + 40, $"height {before.Height} -> {resized.Height}");

        // The resize re-renders the panel with its size style; the placement engine's fixed position
        // must survive that render, or the panel falls back into the header and disappears. The
        // re-place may shift or flip the panel, so assert it stays fixed and inside the viewport
        // rather than pinning its old coordinates.
        var position = await menu.EvaluateAsync<string>("el => getComputedStyle(el).position");
        Assert.Equal("fixed", position);
        await Expect(menu).ToBeVisibleAsync();
        Assert.True(resized.X >= -1 && resized.X + resized.Width <= 1001,
            $"the panel left the viewport horizontally: {resized.X:0.#}+{resized.Width:0.#}");
        Assert.True(resized.Y >= -1 && resized.Y + resized.Height <= 801,
            $"the panel left the viewport vertically: {resized.Y:0.#}+{resized.Height:0.#}");

        // Closing and reopening applies the remembered size.
        await page.Keyboard.PressAsync("Escape");
        await Expect(menu).ToBeHiddenAsync();
        await trigger.ClickAsync();
        await Expect(menu).ToBeVisibleAsync();
        var reopened = await menu.BoundingBoxAsync();
        Assert.NotNull(reopened);
        Assert.InRange(reopened!.Width, resized.Width - 2, resized.Width + 2);
        Assert.InRange(reopened.Height, resized.Height - 2, resized.Height + 2);

        // And so does a reload, which is the persistence half.
        await page.ReloadAsync();
        await BrowserReady.WaitAsync(page);
        await trigger.ClickAsync();
        await Expect(menu).ToBeVisibleAsync();
        var afterReload = await menu.BoundingBoxAsync();
        Assert.NotNull(afterReload);
        Assert.InRange(afterReload!.Width, resized.Width - 2, resized.Width + 2);
        Assert.InRange(afterReload.Height, resized.Height - 2, resized.Height + 2);
    }

    [Fact]
    public async Task FilterMenu_AtItsMinimumSize_KeepsTheActionsInside()
    {
        var page = await OpenAsync("/datagrid-filter-big");
        var trigger = page.Locator($"button.{DataGrid.FilterTrigger}").First;
        var menu = page.Locator($".{DataGrid.FilterMenu}");
        await trigger.ClickAsync();
        await Expect(menu).ToHaveAttributeAsync("data-flare-placed", "");

        var grip = menu.Locator($".{DataGrid.FilterResizer}");
        await Expect(grip).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, $".{DataGrid.FilterMenu} .{DataGrid.FilterResizer}", "pointerdown");
        var handle = await grip.BoundingBoxAsync();
        Assert.NotNull(handle);
        var x = handle!.X + handle.Width / 2;
        var y = handle.Y + handle.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x - 400, y - 400, new() { Steps = 12 });
        await page.Mouse.UpAsync();
        await Expect(menu).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(DataGrid.FilterMenuSized));

        var panel = await menu.BoundingBoxAsync();
        var apply = await menu.Locator($".{DataGrid.FilterMenuActions} button").Last.BoundingBoxAsync();
        Assert.NotNull(panel);
        Assert.NotNull(apply);
        // The panel is the scroller for the controls; a squeezed panel must not clip the actions.
        Assert.True(apply!.Y >= panel!.Y - 1,
            $"the actions start above the panel: actions {apply.Y:0.#}, panel {panel.Y:0.#}");
        Assert.True(apply.Y + apply.Height <= panel.Y + panel.Height + 1,
            $"the actions are clipped: actions bottom {apply.Y + apply.Height:0.#}, panel bottom {panel.Y + panel.Height:0.#}");
    }

    [Fact]
    public async Task FilterMenu_GripResizesWithTheKeyboard()
    {
        var page = await OpenAsync("/datagrid-filter-big");
        var trigger = page.Locator($"button.{DataGrid.FilterTrigger}").First;
        var menu = page.Locator($".{DataGrid.FilterMenu}");
        await trigger.ClickAsync();
        await Expect(menu).ToHaveAttributeAsync("data-flare-placed", "");
        await Expect(menu).Not.ToHaveAttributeAsync("data-flare-popup-pending", string.Empty);

        var grip = menu.Locator($".{DataGrid.FilterResizer}");
        await Expect(grip).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, $".{DataGrid.FilterMenu} .{DataGrid.FilterResizer}", "keydown");
        var before = await menu.BoundingBoxAsync();
        Assert.NotNull(before);

        await grip.FocusAsync();
        await Expect(grip).ToBeFocusedAsync();
        for (var i = 0; i < 4; i++) await page.Keyboard.PressAsync("ArrowRight");
        for (var i = 0; i < 3; i++) await page.Keyboard.PressAsync("ArrowDown");
        await page.WaitForFunctionAsync("""
            ([sel, minW, minH]) => {
                const el = document.querySelector(sel);
                if (!el) return false;
                const r = el.getBoundingClientRect();
                return r.width >= minW && r.height >= minH;
            }
            """, new object[]
            {
                $".{DataGrid.FilterMenu}",
                (double)before.Width + 50d,
                (double)before.Height + 35d,
            });

        var after = await menu.BoundingBoxAsync();
        Assert.NotNull(after);
        Assert.True(after!.Width >= before!.Width + 50, $"width {before.Width} -> {after.Width}");
        Assert.True(after.Height >= before.Height + 35, $"height {before.Height} -> {after.Height}");
    }

    [Fact]
    public async Task TypingSearchingAndChecking_DoNotReRenderTheGrid()
    {
        var page = await OpenAsync("/datagrid-filter-big");
        var probe = page.Locator(".header-probe");
        var renders = await probe.GetAttributeAsync("data-renders");
        Assert.False(string.IsNullOrEmpty(renders));

        await page.Locator($"button.{DataGrid.FilterTrigger}").First.ClickAsync();
        var menu = page.Locator($".{DataGrid.FilterMenu}");
        await Expect(menu).ToBeVisibleAsync();
        await Expect(menu).Not.ToHaveAttributeAsync("data-flare-popup-pending", string.Empty);
        await ListenerWait.ForAsync(page, $".{DataGrid.FilterMenu} .{DataGrid.FilterResizer}", "pointerdown");
        // Let the one-time placement/presentation observers settle; they may render the grid once.
        await page.WaitForTimeoutAsync(600);
        var opened = await probe.GetAttributeAsync("data-renders");

        var firstRow = page.Locator("tbody tr").First;
        var rowClass = await firstRow.GetAttributeAsync("class");
        var pageProbe = page.Locator("#page-probe");
        var pageRenders = await pageProbe.GetAttributeAsync("data-renders");

        var search = menu.Locator($".{DataGrid.FilterMenuField}").First.Locator("input");
        await search.PressSequentiallyAsync("S", new() { Delay = 40 });
        await page.WaitForTimeoutAsync(200);
        Assert.Equal(pageRenders, await pageProbe.GetAttributeAsync("data-renders")); // the page did not re-render
        Assert.Equal(rowClass, await firstRow.GetAttributeAsync("class"));             // the body did not re-render
        Assert.Equal(opened, await probe.GetAttributeAsync("data-renders"));           // after one search character

        await search.PressSequentiallyAsync("KU-01", new() { Delay = 40 });
        Assert.Equal(opened, await probe.GetAttributeAsync("data-renders")); // after search typing
        await Expect(menu.Locator($".{DataGrid.FilterMenuListScroll} input").First).ToBeVisibleAsync();

        var value = menu.Locator($".{DataGrid.FilterMenuField}").Nth(2).Locator("input");
        await value.PressSequentiallyAsync("123", new() { Delay = 40 });
        Assert.Equal(opened, await probe.GetAttributeAsync("data-renders")); // after value typing

        await menu.Locator($".{DataGrid.FilterMenuListScroll} input").First.ClickAsync();
        Assert.Equal(opened, await probe.GetAttributeAsync("data-renders")); // after a checkbox
    }

    [Fact]
    public async Task ValueChecklist_IsVirtualized()
    {
        var page = await OpenAsync("/datagrid-filter-big");
        await page.Locator($"button.{DataGrid.FilterTrigger}").First.ClickAsync();
        var menu = page.Locator($".{DataGrid.FilterMenu}");

        var boxes = menu.Locator($".{DataGrid.FilterMenuListScroll} input[type=checkbox]");
        await Expect(boxes.First).ToBeVisibleAsync();
        var rendered = await boxes.CountAsync();
        // 500 distinct values, and only the window the scroller can show is mounted.
        Assert.InRange(rendered, 1, 100);
    }
}
