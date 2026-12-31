using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// A virtualized board (Aiko TASK-301): a column of 500 cards keeps only its visible window in the DOM, and a card
/// dragged onto the middle of that window lands beside the card it was dropped on, not at the position the window's
/// rendered cards count to.
/// </summary>
public sealed class KanbanVirtualTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task KeyboardReorder_ReachesTheThreeHundredthPositionOfFiveHundred()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/kanban-virtual");
        var source = page.Locator("[data-flare-drag='t0']");
        await source.FocusAsync();
        await page.Keyboard.PressAsync("Space");
        var status = page.Locator($".{Css.Classes.Drag.Context} [role=status]");
        await Expect(status).ToHaveTextAsync("Picked up. Arrow keys move it, space drops it, escape cancels.");
        for (var i = 0; i < 299; i++) await page.Keyboard.PressAsync("ArrowDown");
        await Expect(status).ToHaveTextAsync("Position 300 of 500.");
        await Expect(page.Locator("[data-flare-drag='t300']")).ToBeVisibleAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(page.Locator("#first-index")).ToHaveTextAsync("299");
        await Expect(source).ToBeFocusedAsync();
        // The column stays virtualized after the move. Its adaptive scroll cushion may legitimately hold
        // more than a resting overscan window right after the drag, so check the window itself rather
        // than a fixed row count that depends on how fast the recentre render landed.
        var virtualized = await page.EvaluateAsync<int[]>("""
            () => {
                const list = document.querySelector("[data-flare-drop='todo'] .flare-kanban__cards");
                const before = list?.querySelector('[data-flare-virtual-spacer="before"]');
                const after = list?.querySelector('[data-flare-virtual-spacer="after"]');
                return [
                    list ? list.querySelectorAll('[data-flare-drag]').length : -1,
                    Number(before?.dataset.flareWindowTotal || 0),
                    before ? 1 : 0,
                    after ? 1 : 0,
                ];
            }
            """);
        Assert.Equal(500, virtualized[1]);
        Assert.True(virtualized[0] > 0 && virtualized[0] < virtualized[1],
            $"The virtualized column rendered {virtualized[0]} of {virtualized[1]} cards.");
        Assert.Equal(1, virtualized[2]);
        Assert.Equal(1, virtualized[3]);
    }

    [Fact]
    public async Task CancellingAfterTheSourceLeavesTheWindow_RestoresItsFocusAndPosition()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/kanban-virtual");
        var source = page.Locator("[data-flare-drag='t0']");
        await source.FocusAsync();
        await page.Keyboard.PressAsync("Space");
        await Expect(page.Locator($".{Css.Classes.Drag.Context} [role=status]")).ToContainTextAsync("Picked up.");
        for (var i = 0; i < 100; i++) await page.Keyboard.PressAsync("ArrowDown");
        await Expect(page.Locator($".{Css.Classes.Drag.Context} [role=status]")).ToHaveTextAsync("Position 101 of 500.");
        await page.Keyboard.PressAsync("Escape");
        await Expect(page.Locator("#first-index")).ToHaveTextAsync("0");
        await Expect(source).ToBeFocusedAsync();
        await Expect(source).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AColumnOfHundredsOfCards_KeepsOnlyItsWindowInTheDom()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/kanban-virtual");
        await Expect(page.Locator("[data-flare-drag=\"t0\"]")).ToBeVisibleAsync();

        var m = await page.EvaluateAsync<double[]>(@"() => {
            const list = document.querySelector('[data-flare-drop=""todo""] .flare-kanban__cards');
            return [list.querySelectorAll('[data-flare-drag]').length, list.clientHeight, list.scrollHeight];
        }");

        Assert.True(m[0] < 60, $"the column rendered {m[0]} of 500 cards");
        Assert.True(m[2] > m[1] * 10, "the column should scroll over the full height of its cards");
    }

    [Fact]
    public async Task ACardDroppedInAScrolledColumn_LandsBesideTheCardUnderThePointer()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/kanban-virtual");
        await Expect(page.Locator("[data-flare-drag=\"d0\"]")).ToBeVisibleAsync();
        await page.WaitForFunctionAsync(
            "() => parseFloat(getComputedStyle(document.querySelector('[data-flare-drag=d0]')).paddingTop) > 0");
        await BrowserFonts.WaitAsync(page.Locator("#board"));
        await ListenerWait.ForAsync(page, $".{Css.Classes.Drag.Context}:has(#board)", "pointerdown");

        await page.EvaluateAsync(@"() => {
            const list = document.querySelector('[data-flare-drop=""todo""] .flare-kanban__cards');
            list.scrollTop = list.scrollHeight / 2;
        }");
        // Which card ends up in the middle depends on when Virtualize replaced its size estimate with measured
        // heights, and the window re-renders over the circuit after a scroll, late under load. So the rendered
        // window has to stay the same for a moment, and the card in the middle and a point in its upper half
        // ("before" it) are read in that same check - a separate read could land after one more re-render.
        // The check is synchronous and keeps what it saw between polls: an async predicate returns a promise,
        // which counts as true at once, so it would not wait at all.
        var stable = await page.WaitForFunctionAsync(@"() => {
            const list = document.querySelector('[data-flare-drop=""todo""] .flare-kanban__cards');
            const r = list.getBoundingClientRect();
            const middle = r.top + r.height / 2;
            // The middle of the column may fall into the gap between two cards: take the whole card nearest to it.
            const card = [...list.querySelectorAll('[data-flare-drag]')]
                .filter(e => { const b = e.getBoundingClientRect(); return b.top >= r.top && b.bottom <= r.bottom; })
                .sort((a, b) => Math.abs(a.getBoundingClientRect().top - middle) - Math.abs(b.getBoundingClientRect().top - middle))[0];
            const c = card?.getBoundingClientRect();
            const seen = card ? [card.dataset.flareDrag, c.top, [...list.querySelectorAll('[data-flare-drag]')].map(e => e.dataset.flareDrag).join()].join('|') : '';
            const last = window.__kanbanWindow;
            if (!last || last.seen !== seen) { window.__kanbanWindow = { seen, at: performance.now() }; return null; }
            if (!card || performance.now() - last.at < 250) return null;
            return [Number(card.dataset.flareDrag.slice(1)), c.left + c.width / 2, c.top + c.height / 4];
        }", null, new() { PollingInterval = 50 });
        var target = (await stable.JsonValueAsync<double[]>())!;
        Assert.True(target[0] > 100, $"the column should have scrolled into its middle, at t{target[0]}");

        var source = await page.Locator("[data-flare-drag=\"d0\"]").BoundingBoxAsync();
        await page.Mouse.MoveAsync(source!.X + source.Width / 2, source.Y + source.Height / 2);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(source.X + source.Width / 2 + 10, source.Y + source.Height / 2, new() { Steps = 2 });
        await page.Mouse.MoveAsync((float)target[1], (float)target[2], new() { Steps = 8 });
        // The card the board places the drop beside is the one under the pointer when it is released.
        var under = await page.EvaluateAsync<string?>(
            "([x, y]) => document.elementFromPoint(x, y)?.closest('[data-flare-drag]')?.dataset.flareDrag",
            new[] { target[1], target[2] });
        await page.Mouse.UpAsync();

        Assert.NotNull(under);
        await Expect(page.Locator("#result")).ToHaveTextAsync($"d0@{int.Parse(under![1..])}");
    }
}
