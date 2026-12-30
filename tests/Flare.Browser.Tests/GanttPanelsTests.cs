using System.Globalization;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Resizable Gantt panes in the browser: the separator resizes its neighbours by pointer and keyboard inside
/// their min/max, the shares travel through PanelSizesChanged, the header and all panes share one horizontal
/// scroll, each pane virtualizes its own window and panels can be added or removed while the chart runs.
/// </summary>
public sealed class GanttPanelsTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private static readonly string Panel = $".{Css.Classes.Gantt.Panel}";
    private static readonly string PanelScroll = $".{Css.Classes.Gantt.PanelScroll}";
    private static readonly string PanelSplitter = $".{Css.Classes.Gantt.PanelSplitter}";
    private static readonly string Header = $".{Css.Classes.Gantt.Header}";
    private static readonly string Body = $".{Css.Classes.Gantt.Body}";
    private static readonly string Row = $".{Css.Classes.Gantt.Row}";

    private async Task<IPage> OpenAsync(IBrowserContext context)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/gantt-panels");
        await Expect(page.Locator($"#chart {Panel}").First).ToBeVisibleAsync();
        await BrowserFonts.WaitAsync(page.Locator("#chart"));
        // gantt.js attaches to the root, FlareSplitter registers the separator through the drag module.
        await ListenerWait.ForAsync(page, "#chart", "keydown");
        await ListenerWait.ForAsync(page, $"#chart {PanelSplitter}", "pointerdown");
        return page;
    }

    private static Task<double[]> PanelHeightsAsync(IPage page) =>
        page.EvaluateAsync<double[]>($"() => [...document.querySelectorAll('#chart {Panel}')].map(p => p.getBoundingClientRect().height)");

    private static async Task<Dictionary<string, double>> SizesAsync(IPage page)
    {
        var text = await page.Locator("#sizes").InnerTextAsync();
        return text.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Split('='))
            .ToDictionary(pair => pair[0], pair => double.Parse(pair[1], CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task DraggingTheSeparator_ResizesBothPanes_AndReportsNewShares()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);
        var before = await PanelHeightsAsync(page);
        Assert.Equal(2, before.Length);
        Assert.Equal(before[0], before[1], tolerance: 2.0);

        var splitter = page.Locator($"#chart {PanelSplitter}");
        var box = (await splitter.BoundingBoxAsync())!;
        var x = box.X + box.Width / 2;
        var y = box.Y + box.Height / 2;
        await page.Mouse.MoveAsync(x, y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync(x, y + 20, new() { Steps = 4 });
        await page.Mouse.MoveAsync(x, y + 40, new() { Steps = 4 });
        await page.Mouse.UpAsync();

        await Expect(page.Locator("#events")).ToHaveTextAsync("1");
        var after = await PanelHeightsAsync(page);
        Assert.True(after[0] > before[0] + 30, $"first pane {before[0]} -> {after[0]}");
        Assert.True(after[1] < before[1] - 30, $"second pane {before[1]} -> {after[1]}");
        Assert.Equal(before[0] + before[1], after[0] + after[1], tolerance: 2.0);

        var sizes = await SizesAsync(page);
        var ratio = after[0] / (after[0] + after[1]);
        Assert.Equal(ratio, sizes["tasks"], tolerance: 0.02);
        Assert.Equal(1 - ratio, sizes["people"], tolerance: 0.02);

        // Blazor owns the style again: no pixel flex sizes are left from the drag.
        var style = await page.Locator($"#chart {Panel}").First.GetAttributeAsync("style") ?? "";
        Assert.DoesNotContain("flex: 0 0", style);
    }

    [Fact]
    public async Task KeyboardResizing_StaysBetweenThePaneMinimumAndMaximum()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);
        var total = (await PanelHeightsAsync(page)).Sum();
        var splitter = page.Locator($"#chart {PanelSplitter}");
        await splitter.FocusAsync();

        // Tasks may not go below 100px and people may not go above 200px, so tasks at least total - 200;
        // people's default minimum of two rows (60px) leaves tasks at most total - 60.
        var min = double.Parse(await splitter.GetAttributeAsync("aria-valuemin") ?? "0", CultureInfo.InvariantCulture);
        var max = double.Parse(await splitter.GetAttributeAsync("aria-valuemax") ?? "0", CultureInfo.InvariantCulture);
        Assert.Equal(Math.Max(100, total - 200), min, tolerance: 2.0);
        Assert.Equal(total - 60, max, tolerance: 2.0);

        var start = await PanelHeightsAsync(page);
        await page.Keyboard.PressAsync("ArrowDown");
        await Expect(page.Locator("#events")).ToHaveTextAsync("1");
        var stepped = await PanelHeightsAsync(page);
        Assert.Equal(start[0] + 16, stepped[0], tolerance: 2.0);
        Assert.Equal(start[1] - 16, stepped[1], tolerance: 2.0);

        await page.Keyboard.PressAsync("End");
        await Expect(page.Locator("#events")).ToHaveTextAsync("2");
        await page.WaitForFunctionAsync($"() => Math.abs(document.querySelector('#chart {Panel}').getBoundingClientRect().height - {max.ToString(CultureInfo.InvariantCulture)}) < 2");
        var high = await PanelHeightsAsync(page);
        Assert.Equal(max, high[0], tolerance: 2.0);
        Assert.Equal(total - max, high[1], tolerance: 2.0);

        await page.Keyboard.PressAsync("Home");
        await Expect(page.Locator("#events")).ToHaveTextAsync("3");
        await page.WaitForFunctionAsync($"() => Math.abs(document.querySelector('#chart {Panel}').getBoundingClientRect().height - {min.ToString(CultureInfo.InvariantCulture)}) < 2");
        var low = await PanelHeightsAsync(page);
        Assert.Equal(min, low[0], tolerance: 2.0);
        Assert.Equal(total - min, low[1], tolerance: 2.0);
    }

    [Fact]
    public async Task HorizontalScroll_IsShared_HeaderStaysOnTop_AndTheSideColumnStaysPinned()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[0].scrollLeft = 120");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 2 && Math.abs(head.scrollLeft - 120) < 1 && Math.abs(panes[1].scrollLeft - 120) < 1;
        }}");

        // The row-header column sticks to the left edge of its own scrollport while the rows scroll sideways.
        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[0].scrollTop = 150");
        var geometry = await page.EvaluateAsync<double[]>($@"() => {{
            const chart = document.querySelector('#chart').getBoundingClientRect();
            const head = document.querySelector('#chart {Header}').getBoundingClientRect();
            const pane = document.querySelectorAll('#chart {PanelScroll}')[0];
            const side = pane.querySelector('.{Css.Classes.Gantt.Side}').getBoundingClientRect();
            const viewport = pane.getBoundingClientRect();
            return [head.top - chart.top, side.left - viewport.left, side.top - viewport.top, pane.scrollTop];
        }}");
        Assert.InRange(geometry[0], 0, 3);
        Assert.InRange(Math.Abs(geometry[1]), 0, 1.5);
        Assert.True(geometry[2] < -100, "the side column moved with its row vertically");
        Assert.Equal(150, geometry[3], tolerance: 1.0);

        // A horizontal scroll on another pane moves the header and the first pane too.
        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[1].scrollLeft = 200");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return Math.abs(head.scrollLeft - 200) < 1 && Math.abs(panes[0].scrollLeft - 200) < 1;
        }}");

        // At the far right the axis and the rows still end at the same place.
        await page.EvaluateAsync($"() => {{ const pane = document.querySelectorAll('#chart {PanelScroll}')[0]; pane.scrollLeft = 99999; }}");
        await page.WaitForFunctionAsync($@"() => {{
            const pane = document.querySelectorAll('#chart {PanelScroll}')[0];
            const head = document.querySelector('#chart {Header}');
            return Math.abs(head.scrollLeft - pane.scrollLeft) < 1;
        }}");
        var edgeGap = await page.EvaluateAsync<double>($@"() => {{
            const pane = document.querySelectorAll('#chart {PanelScroll}')[0];
            const scale = document.querySelector('#chart .{Css.Classes.Gantt.Scale}').getBoundingClientRect();
            const body = pane.querySelector('{Body}').getBoundingClientRect();
            return Math.abs(scale.right - body.right);
        }}");
        Assert.True(edgeGap <= 2.0, $"axis and body right edges differ by {edgeGap}px");

        // Alt + wheel over a pane scrolls the shared axis sideways.
        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[0].scrollLeft = 100");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return Math.abs(head.scrollLeft - 100) < 1 && Math.abs(panes[1].scrollLeft - 100) < 1;
        }}");
        var paneBox = (await page.Locator($"#chart {PanelScroll}").First.BoundingBoxAsync())!;
        await page.Mouse.MoveAsync(paneBox.X + paneBox.Width / 2, paneBox.Y + paneBox.Height / 2);
        await page.Keyboard.DownAsync("Alt");
        try { await page.Mouse.WheelAsync(0, 40); }
        finally { await page.Keyboard.UpAsync("Alt"); }
        await page.WaitForFunctionAsync($@"() => {{
            const pane = document.querySelectorAll('#chart {PanelScroll}')[0];
            const head = document.querySelector('#chart {Header}');
            const other = document.querySelectorAll('#chart {PanelScroll}')[1];
            return Math.abs(pane.scrollLeft - 140) < 2 && Math.abs(pane.scrollLeft - head.scrollLeft) < 1 && Math.abs(pane.scrollLeft - other.scrollLeft) < 1;
        }}");
    }

    [Fact]
    public async Task ScrollTo_MovesTheHeaderAndEveryPane_OnFirstAndRepeatedCalls()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);

        await page.Locator("#scroll-to-first").ClickAsync();
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 2 && Math.abs(panes[0].scrollLeft - 120) < 1
                && Math.abs(head.scrollLeft - panes[0].scrollLeft) < 1
                && Math.abs(panes[1].scrollLeft - panes[0].scrollLeft) < 1;
        }}");

        await page.Locator("#scroll-to-second").ClickAsync();
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 2 && Math.abs(panes[0].scrollLeft - 200) < 1
                && Math.abs(head.scrollLeft - panes[0].scrollLeft) < 1
                && Math.abs(panes[1].scrollLeft - panes[0].scrollLeft) < 1;
        }}");
    }

    [Fact]
    public async Task VirtualizedPanes_DrawSeparateWindowsAroundTheirOwnScrollports()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);
        await page.Locator("#virtual").ClickAsync();
        // Non-virtual renders all 30 and 10 rows; the switch first draws the whole first screen from the
        // 200-row lists and, once the reattached module reports what each pane shows, shrinks to a pane.
        await page.WaitForFunctionAsync($@"() => {{
            const bodies = document.querySelectorAll('#chart {Body}');
            if (bodies.length !== 2) return false;
            const tasks = bodies[0].querySelectorAll('{Row}').length;
            const people = bodies[1].querySelectorAll('{Row}').length;
            return tasks !== 30 && people !== 10 && tasks < 60 && people < 60;
        }}");

        var initial = await page.EvaluateAsync<int[]>($"() => [...document.querySelectorAll('#chart {Body}')].map(b => b.querySelectorAll('{Row}').length)");
        Assert.All(initial, count => Assert.InRange(count, 1, 59));

        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[0].scrollTop = 2000");
        await page.WaitForFunctionAsync($@"() => {{
            const bodies = document.querySelectorAll('#chart {Body}');
            const taskFirst = bodies[0].querySelector('{Row}');
            const people = bodies[1].querySelector('[data-row=""p0""]');
            const spacer = bodies[0].querySelector('.{Css.Classes.Gantt.Spacer}');
            const rows = bodies[0].querySelectorAll('{Row}');
            return taskFirst && !bodies[0].querySelector('[data-row=""t0""]') && people && spacer
                && parseFloat(spacer.style.height) > 0 && rows.length < 150;
        }}");
        var windows = await page.EvaluateAsync<string[]>($@"() => {{
            const bodies = document.querySelectorAll('#chart {Body}');
            const taskRows = bodies[0].querySelectorAll('{Row}');
            const peopleRows = bodies[1].querySelectorAll('{Row}');
            return [
                taskRows[0].dataset.row,
                String(taskRows.length),
                String(peopleRows.length),
                bodies[1].querySelector('{Row}').dataset.row
            ];
        }}");
        Assert.True(int.Parse(windows[0][1..], CultureInfo.InvariantCulture) > 10, $"first drawn task row {windows[0]}");
        Assert.InRange(int.Parse(windows[1], CultureInfo.InvariantCulture), 1, 149);
        Assert.InRange(int.Parse(windows[2], CultureInfo.InvariantCulture), 1, 149);
        Assert.Equal("p0", windows[3]);
    }

    [Fact]
    public async Task PanelsCanBeAddedAndRemoved_WhileScrollStaysShared()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await OpenAsync(context);
        await page.Locator("#add-third").ClickAsync();
        await Expect(page.Locator($"#chart {Panel}")).ToHaveCountAsync(3);
        await Expect(page.Locator($"#chart {PanelSplitter}")).ToHaveCountAsync(2);

        await page.WaitForFunctionAsync($@"() => {{
            const heights = [...document.querySelectorAll('#chart {Panel}')].map(p => p.getBoundingClientRect().height);
            return heights.length === 3 && Math.max(...heights) - Math.min(...heights) < 10;
        }}");

        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[2].scrollLeft = 80");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 3 && Math.abs(head.scrollLeft - 80) < 1 && Math.abs(panes[0].scrollLeft - 80) < 1;
        }}");

        await page.Locator("#toggle-people").ClickAsync();
        await Expect(page.Locator($"#chart {Panel}")).ToHaveCountAsync(2);
        await Expect(page.Locator($"#chart {PanelSplitter}")).ToHaveCountAsync(1);
        var headers = await page.EvaluateAsync<string[]>($"() => [...document.querySelectorAll('#chart .{Css.Classes.Gantt.PanelHeader}')].map(h => h.textContent.trim())");
        Assert.Equal(["Tasks", "Third"], headers);

        await page.WaitForFunctionAsync($@"() => {{
            const heights = [...document.querySelectorAll('#chart {Panel}')].map(p => p.getBoundingClientRect().height);
            return heights.length === 2 && Math.abs(heights[0] - heights[1]) < 10;
        }}");

        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[1].scrollLeft = 140");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 2 && Math.abs(head.scrollLeft - 140) < 1 && Math.abs(panes[0].scrollLeft - 140) < 1;
        }}");
    }

    [Fact]
    public async Task NarrowTouchViewport_KeepsPanesInsideTheChart_AndTheSeparatorTouchable()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 375, Height = 740 },
            HasTouch = true,
            IsMobile = true,
        });
        var page = await OpenAsync(context);

        var overflow = await page.EvaluateAsync<double>("() => document.documentElement.scrollWidth - document.documentElement.clientWidth");
        Assert.True(overflow <= 1, $"the page overflows by {overflow}px");

        var splitterBox = (await page.Locator($"#chart {PanelSplitter}").BoundingBoxAsync())!;
        Assert.True(splitterBox.Height >= 40, $"the touch separator is {splitterBox.Height}px tall");
        Assert.True(splitterBox.Width <= 376);

        var heights = await PanelHeightsAsync(page);
        Assert.Equal(2, heights.Length);
        Assert.All(heights, height => Assert.True(height >= 60, $"pane is {height}px tall"));

        var scrollHeight = await page.EvaluateAsync<double>($"() => document.querySelector('#chart .{Css.Classes.Gantt.Scroll}').getBoundingClientRect().height");
        Assert.Equal(420, scrollHeight, tolerance: 1.5);

        // A real touch drag resizes the panes on the narrow screen.
        var before = await PanelHeightsAsync(page);
        var cdp = await context.NewCDPSessionAsync(page);
        var x = splitterBox.X + splitterBox.Width / 2;
        var y = splitterBox.Y + splitterBox.Height / 2;
        await cdp.SendAsync("Input.dispatchTouchEvent", new() { ["type"] = "touchStart", ["touchPoints"] = new[] { new { x, y } } });
        await cdp.SendAsync("Input.dispatchTouchEvent", new() { ["type"] = "touchMove", ["touchPoints"] = new[] { new { x, y = y + 15 } } });
        await cdp.SendAsync("Input.dispatchTouchEvent", new() { ["type"] = "touchMove", ["touchPoints"] = new[] { new { x, y = y + 30 } } });
        await cdp.SendAsync("Input.dispatchTouchEvent", new() { ["type"] = "touchEnd", ["touchPoints"] = Array.Empty<object>() });
        await Expect(page.Locator("#events")).ToHaveTextAsync("1");
        var dragged = await PanelHeightsAsync(page);
        Assert.Equal(before[0] + 30, dragged[0], tolerance: 3.0);
        Assert.Equal(before[0] + before[1], dragged[0] + dragged[1], tolerance: 2.0);
        await cdp.DetachAsync();

        await page.Locator($"#chart {PanelSplitter}").FocusAsync();
        var start = await PanelHeightsAsync(page);
        await page.Keyboard.PressAsync("ArrowDown");
        await Expect(page.Locator("#events")).ToHaveTextAsync("2");
        var stepped = await PanelHeightsAsync(page);
        Assert.Equal(start[0] + 16, stepped[0], tolerance: 2.0);

        await page.EvaluateAsync($"() => document.querySelectorAll('#chart {PanelScroll}')[0].scrollLeft = 60");
        await page.WaitForFunctionAsync($@"() => {{
            const panes = document.querySelectorAll('#chart {PanelScroll}');
            const head = document.querySelector('#chart {Header}');
            return panes.length === 2 && Math.abs(head.scrollLeft - 60) < 1 && Math.abs(panes[1].scrollLeft - 60) < 1;
        }}");
        var pinned = await page.EvaluateAsync<double>($@"() => {{
            const pane = document.querySelectorAll('#chart {PanelScroll}')[0];
            const side = pane.querySelector('.{Css.Classes.Gantt.Side}').getBoundingClientRect();
            return Math.abs(side.left - pane.getBoundingClientRect().left);
        }}");
        Assert.InRange(pinned, 0, 1.5);
        Assert.True(await page.EvaluateAsync<double>("() => document.documentElement.scrollWidth - document.documentElement.clientWidth") <= 1);
    }
}
