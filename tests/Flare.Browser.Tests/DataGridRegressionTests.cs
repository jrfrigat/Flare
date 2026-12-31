using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// The DataGrid layout regressions from the Gallery: row detail, composite columns, inline editing and
/// skeleton rows must not change the table's column widths or height, and infinite scroll must keep
/// appending after the sentinel is re-rendered.
/// </summary>
public sealed class DataGridRegressionTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private async Task<(IBrowserContext Context, IPage Page)> OpenAsync(string route, string? initScript = null)
    {
        var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1280, Height = 900 }
        });
        var page = await context.NewPageAsync();
        if (initScript is not null) await page.AddInitScriptAsync(initScript);
        await page.GotoAsync($"{fixture.BaseUrl}{route}");
        await BrowserReady.WaitAsync(page);
        return (context, page);
    }

    private static async Task<double[]> HeaderWidthsAsync(ILocator grid) =>
        await grid.Locator("thead th").EvaluateAllAsync<double[]>(
            "els => els.map(e => Math.round(e.getBoundingClientRect().width * 10) / 10)");

    private static void AssertWidthsUnchanged(double[] before, double[] after)
    {
        Assert.Equal(before.Length, after.Length);
        for (var i = 0; i < before.Length; i++)
            // Subpixel table distribution can move a column by a pixel when the row's content box
            // changes; a real reflow (the bug this guards) moved columns by tens of pixels.
            Assert.True(Math.Abs(before[i] - after[i]) < 1.5,
                $"Column {i} changed width from {before[i]} to {after[i]}.");
    }

    [Fact]
    public async Task RowDetail_DoesNotChangeColumnWidths_AndSpansTheWholeTable()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#detail-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();

        var headers = await HeaderWidthsAsync(grid);
        Assert.Equal(4, headers.Length); // detail toggle + Name + Role + Score
        Assert.False(await grid.EvaluateAsync<bool>(
            $"el => {{ const w = el.querySelector('.{DataGrid.Wrapper}'); return w.scrollWidth > w.clientWidth + 1; }}"));

        await grid.Locator($".{DataGrid.DetailBtn}").First.ClickAsync();
        await Expect(grid.Locator($"tr.{DataGrid.DetailRow}")).ToHaveCountAsync(1);

        AssertWidthsUnchanged(headers, await HeaderWidthsAsync(grid));

        // The detail row spans every header column; a double-counted colspan used to widen the table.
        var detailCell = grid.Locator($"tr.{DataGrid.DetailRow} td").First;
        Assert.Equal("4", await detailCell.GetAttributeAsync("colspan"));
        Assert.False(await grid.EvaluateAsync<bool>(
            $"el => {{ const w = el.querySelector('.{DataGrid.Wrapper}'); return w.scrollWidth > w.clientWidth + 1; }}"));
    }

    [Fact]
    public async Task LastBodyRow_KeepsTheSameBottomBorderAsEveryOtherRow()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#detail-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();

        // The theme injects its variables after the first render; the border is a var() and stays
        // `none` until they land. Poll a computed declaration rather than the theme attribute.
        await page.WaitForFunctionAsync(
            "() => getComputedStyle(document.querySelector('td." + DataGrid.Td + "')).borderBottomStyle !== 'none'");

        // The detail-toggle cell is outside the measured columns and carries no divider of its own;
        // the row's first measured cell is what the rule paints.
        var borders = await grid.Locator($"tbody tr.{DataGrid.Row}").EvaluateAllAsync<string[]>(
            "rows => rows.map(r => getComputedStyle(r.querySelector('td." + DataGrid.Td + "')).borderBottomWidth)");

        Assert.True(borders.Length > 1);
        Assert.Equal(borders[0], borders[^1]);
        Assert.NotEqual("0px", borders[^1]);
    }

    [Fact]
    public async Task BooleanCells_PaintTheirIconWithoutChildElements()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#inline-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();
        var cell = grid.Locator($"td.{DataGrid.BoolCell}").First;
        await Expect(cell).ToBeVisibleAsync();

        Assert.Equal(0, await cell.EvaluateAsync<int>("el => el.children.length"));
        var label = await cell.GetAttributeAsync("aria-label");
        Assert.True(label is "true" or "false", $"Unexpected boolean cell aria-label: {label}.");

        var icon = await cell.EvaluateAsync<string[]>(
            "el => { const b = getComputedStyle(el, '::before'); return [b.maskImage || b.webkitMaskImage, b.width, b.height]; }");
        Assert.Contains("data:image/svg+xml", icon[0]);
        Assert.NotEqual("0px", icon[1]);
        Assert.Equal(icon[1], icon[2]);
    }

    [Fact]
    public async Task AltWheel_ScrollsTheGridBodyHorizontally_AndAPlainWheelStaysVertical()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        // Record what the document sees after the grid's own handler: a plain wheel must still be
        // the browser's, and an Alt+wheel must have been claimed by the grid.
        await page.EvaluateAsync("""
            () => {
                window.flareWheelSeen = {};
                document.addEventListener('wheel', e => { window.flareWheelSeen[e.altKey ? 'alt' : 'plain'] = e.defaultPrevented; }, { passive: true });
            }
            """);

        var wrapper = page.Locator($"#wide-grid .{DataGrid.Wrapper}");
        await Expect(wrapper).ToBeVisibleAsync();
        // Hover a narrow left cell, not the whole 1320px table: Playwright scrolls a wide hover
        // target into view and that horizontal scroll is not what this wheel test is measuring.
        var firstCell = page.Locator("#wide-grid tbody td").First;
        await Expect(firstCell).ToBeVisibleAsync();
        await firstCell.HoverAsync();

        await page.Mouse.WheelAsync(0, 120);
        await page.WaitForFunctionAsync(
            "() => document.querySelector('#wide-grid ." + DataGrid.Wrapper + "').scrollTop > 0");
        Assert.Equal(0, await wrapper.EvaluateAsync<double>("el => el.scrollLeft"));
        Assert.False(await page.EvaluateAsync<bool>("() => !!window.flareWheelSeen.plain"));
        Assert.False(await page.EvaluateAsync<bool>("() => !!window.flareWheelSeen.alt"));

        await firstCell.HoverAsync();
        await page.Keyboard.DownAsync("Alt");
        await page.Mouse.WheelAsync(0, 120);
        await page.Keyboard.UpAsync("Alt");

        await page.WaitForFunctionAsync(
            "() => document.querySelector('#wide-grid ." + DataGrid.Wrapper + "').scrollLeft > 0");
        Assert.True(await page.EvaluateAsync<bool>("() => window.flareWheelSeen.alt"));
    }

    [Fact]
    public async Task CompositeColumn_KeepsTheTableAsWideAsTheWrapper()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#composite-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();
        await Expect(grid.Locator("thead th")).ToHaveCountAsync(2);

        var table = grid.Locator("table");
        // clientWidth is the wrapper's content box; the border is not the table's to fill.
        var sizes = await grid.Locator($".{DataGrid.Wrapper}").EvaluateAsync<double[]>(
            "el => [el.querySelector('table').getBoundingClientRect().width, el.clientWidth]");
        var (width, wrapWidth) = (sizes[0], sizes[1]);

        Assert.True(width >= wrapWidth - 1, $"The table is {width}px wide inside a {wrapWidth}px wrapper.");
        // A composite column has no single width to sum, so the table must not switch to exact widths.
        Assert.DoesNotContain(DataGrid.TableWidthsExact, await table.GetAttributeAsync("class") ?? "");
        Assert.False(await grid.EvaluateAsync<bool>(
            $"el => {{ const w = el.querySelector('.{DataGrid.Wrapper}'); return w.scrollWidth > w.clientWidth + 1; }}"));
    }

    [Fact]
    public async Task InlineEditing_KeepsColumnWidths_AndUsesFlareDateInputs()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#inline-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();

        var headers = await HeaderWidthsAsync(grid);
        await grid.Locator($".{DataGrid.TdEditActions} button").First.ClickAsync();
        var editingRow = grid.Locator($"tbody tr.{DataGrid.RowEditing}");
        await Expect(editingRow).ToHaveCountAsync(1);
        await Expect(editingRow).ToBeVisibleAsync();

        AssertWidthsUnchanged(headers, await HeaderWidthsAsync(grid));

        // Typed editors are Flare controls, never the browser's native date control.
        await Expect(editingRow.Locator($"input[type=date]")).ToHaveCountAsync(0);
        await Expect(editingRow.Locator($".{Css.Classes.DatePicker.Root}")).ToHaveCountAsync(1);
        await Expect(editingRow.Locator($".{DataGrid.EditInput}")).ToHaveCountAsync(5);
    }

    [Fact]
    public async Task SkeletonRows_MatchTheLoadedRowsInCountAndHeight()
    {
        var (context, page) = await OpenAsync("/datagrid-skeleton");
        await using var _ = context;

        var grid = page.Locator($".{DataGrid.Root}");
        var placeholder = grid.Locator($"tbody tr.{DataGrid.PlaceholderRow}");
        await Expect(placeholder).ToHaveCountAsync(8); // PageSize

        var skeletonHeight = await placeholder.First.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        var skeletonCells = await placeholder.First.Locator("td").CountAsync();

        var loaded = grid.Locator($"tbody tr.{DataGrid.Row}:not(.{DataGrid.PlaceholderRow})");
        await page.WaitForFunctionAsync(
            $"() => document.querySelectorAll('tbody tr.{DataGrid.Row}:not(.{DataGrid.PlaceholderRow})').length === 8",
            null, new() { Timeout = 20_000 });
        await Expect(loaded).ToHaveCountAsync(8);

        var loadedHeight = await loaded.First.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        Assert.True(Math.Abs(skeletonHeight - loadedHeight) < 1,
            $"A skeleton row is {skeletonHeight}px tall, a loaded row is {loadedHeight}px.");
        Assert.Equal(skeletonCells, await loaded.First.Locator("td").CountAsync());
        Assert.Equal(4, skeletonCells);
    }

    [Fact]
    public async Task InfiniteScroll_AppendsAgainAfterTheSentinelIsReRendered()
    {
        var (context, page) = await OpenAsync("/datagrid-infinite");
        await using var _ = context;

        var grid = page.Locator($".{DataGrid.Root}");
        var rows = grid.Locator($"tbody tr.{DataGrid.Row}");
        await page.WaitForFunctionAsync(
            $"() => document.querySelectorAll('tbody tr.{DataGrid.Row}').length >= 25",
            null, new() { Timeout = 20_000 });

        // The first sentinel can already be visible while the loading placeholder is on screen, so
        // the observer may append a second chunk before the first scroll. Each scroll must append at
        // least one more chunk; the second scroll proves the observer was re-registered when the
        // sentinel element was replaced by the first append's render.
        for (var i = 0; i < 2; i++)
        {
            var before = await rows.CountAsync();
            await grid.Locator($".{DataGrid.Wrapper}").EvaluateAsync(
                "el => { el.scrollTop = el.scrollHeight; }");
            await page.WaitForFunctionAsync(
                $"before => document.querySelectorAll('tbody tr.{DataGrid.Row}').length > before",
                before, new() { Timeout = 20_000 });
        }
        Assert.True(await rows.CountAsync() >= 75,
            $"Infinite scroll only reached {await rows.CountAsync()} rows.");
    }

    [Fact]
    public async Task VirtualWindow_FirstPaintStaysSmall_AndScrollingReachesTheLastRow()
    {
        const string observe = """
            (() => {
                window.__maxVirtualRows = 0;
                const count = () => {
                    const grid = document.querySelector('#virtual-grid');
                    if (!grid) return;
                    const n = grid.querySelectorAll('tbody tr.flare-datagrid__row').length;
                    if (n > window.__maxVirtualRows) window.__maxVirtualRows = n;
                };
                new MutationObserver(count).observe(document, { childList: true, subtree: true });
            })();
            """;
        var (context, page) = await OpenAsync("/datagrid-regressions", observe);
        await using var _ = context;

        var grid = page.Locator($"#virtual-grid .{DataGrid.Root}");
        var rows = grid.Locator($"tbody tr.{DataGrid.Row}");
        await Expect(rows.First).ToBeVisibleAsync();

        // The first paint is an estimated window, not the old fixed 200 rows.
        var maxRows = await page.EvaluateAsync<int>("() => window.__maxVirtualRows");
        Assert.True(maxRows is > 0 and < 60, $"The first paint rendered up to {maxRows} rows.");
        var before = grid.Locator("tr[data-flare-virtual-spacer='before']");
        Assert.Equal("500", await before.GetAttributeAsync("data-flare-window-total"));

        var wrapper = grid.Locator($".{DataGrid.Wrapper}");
        await wrapper.EvaluateAsync("el => { el.scrollTop = el.scrollHeight; }");
        await page.WaitForFunctionAsync(
            "() => { const w = document.querySelector('#virtual-grid ." + DataGrid.Wrapper + "');"
            + " if (!w) return false; const s = w.querySelector('tr[data-flare-virtual-spacer=\"before\"]');"
            + " return s && Number(s.dataset.flareWindowStart || '0') > 400; }",
            null, new() { Timeout = 20_000 });

        Assert.InRange(await rows.CountAsync(), 1, 60);
        await Expect(rows.Last).ToContainTextAsync("Row 500");

        await wrapper.EvaluateAsync("el => { el.scrollTop = 0; }");
        await page.WaitForFunctionAsync(
            "() => { const w = document.querySelector('#virtual-grid ." + DataGrid.Wrapper + "');"
            + " if (!w) return false; const s = w.querySelector('tr[data-flare-virtual-spacer=\"before\"]');"
            + " return s && Number(s.dataset.flareWindowStart || '0') === 0; }",
            null, new() { Timeout = 20_000 });

        Assert.InRange(await rows.CountAsync(), 1, 60);
        await Expect(rows.First).ToContainTextAsync("Row 001");
    }

    [Fact]
    public async Task FilterMenuInputKeepsTextSelection_AndColumnHeadersStillDrag()
    {
        var (context, page) = await OpenAsync("/datagrid-regressions");
        await using var _ = context;

        var grid = page.Locator($"#filter-reorder-grid .{DataGrid.Root}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();

        var firstHeader = grid.Locator("th[data-flare-column-key='Name']");
        await firstHeader.Locator($".{DataGrid.FilterTrigger}").ClickAsync();
        var menu = grid.Locator($".{DataGrid.FilterMenu}");
        await Expect(menu).ToBeVisibleAsync();

        var search = menu.Locator("input").First;
        await Expect(search).ToBeVisibleAsync();
        await ListenerWait.ForAsync(page, $"#filter-reorder-grid .{Css.Classes.Drag.Context}", "pointerdown");
        await search.FillAsync("HelloWorld");

        // Drag across the input text from its end toward the start: text selection must win over the
        // column header drag that encloses the filter popup in the DOM.
        var box = await search.BoundingBoxAsync();
        Assert.NotNull(box);
        var y = (float)(box!.Y + box.Height / 2);
        await page.Mouse.MoveAsync((float)(box.X + box.Width - 8), y);
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync((float)(box.X + box.Width * 0.35), y, new() { Steps = 12 });
        var draggingWhileSelecting = await page.EvaluateAsync<bool>(
            $"() => !!document.querySelector('.{Drag.ItemDragging}, .{Drag.Preview}')");
        await page.Mouse.UpAsync();

        Assert.False(draggingWhileSelecting, "Dragging across the filter input started a drag-and-drop.");
        var selected = await search.EvaluateAsync<string>(
            "el => el.value.substring(el.selectionStart ?? 0, el.selectionEnd ?? 0)");
        Assert.True(selected.Length > 0, "Dragging across the filter input did not select text.");

        await firstHeader.Locator($".{DataGrid.FilterTrigger}").ClickAsync();
        await Expect(menu).ToHaveCountAsync(0);

        // A drag on the header label itself still reorders columns: name lands after Role.
        var role = grid.Locator("th[data-flare-column-key='Role']");
        var nameBox = await firstHeader.BoundingBoxAsync();
        var roleBox = await role.BoundingBoxAsync();
        Assert.NotNull(nameBox);
        Assert.NotNull(roleBox);
        await page.Mouse.MoveAsync((float)(nameBox!.X + 40), (float)(nameBox.Y + nameBox.Height / 2));
        await page.Mouse.DownAsync();
        await page.Mouse.MoveAsync((float)(roleBox!.X + roleBox.Width * 0.85), (float)(roleBox.Y + roleBox.Height / 2),
            new() { Steps = 15 });
        await page.Mouse.UpAsync();
        await page.WaitForFunctionAsync(
            "() => [...document.querySelectorAll('#filter-reorder-grid th[data-flare-column-key]')]"
            + ".map(th => th.dataset.flareColumnKey).join(',') === 'Role,Name,City'",
            null, new() { Timeout = 20_000 });
    }
}
