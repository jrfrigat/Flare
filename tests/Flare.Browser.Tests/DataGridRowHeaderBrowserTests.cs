using Flare.Css.Classes;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Row-header slot in a real browser: real th scope=row cells, logical ordinals across sorting,
/// filtering, paging, virtualization and providers, and working together with selection, copying,
/// frozen columns and resizable columns.
/// </summary>
public sealed class DataGridRowHeaderBrowserTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    private const string Route = "/datagrid-row-header";

    private async Task<IPage> OpenAsync(IBrowserContext context)
    {
        var page = await context.NewPageAsync();
        await page.GotoAsync(fixture.BaseUrl + Route);
        await Expect(page.Locator("#rh-basic tbody th[scope=row]")).ToHaveCountAsync(5);
        await BrowserReady.WaitAsync(page);
        return page;
    }

    private static ILocator RowHeaders(IPage page, string scope) =>
        page.Locator($"#{scope} tbody th[scope=row]");

    private static async Task<IReadOnlyList<string>> OrdinalsAsync(IPage page, string scope) =>
        await RowHeaders(page, scope).Locator(".rh-ordinal").AllTextContentsAsync();

    [Fact]
    public async Task BasicGrid_RendersSemanticRowHeadersAndRenumbersOnSortAndFilter()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-basic");

        await Expect(grid.Locator("table")).ToHaveAttributeAsync("aria-colcount", "3");
        await Expect(grid.Locator("thead th[scope=col]").Filter(new() { HasText = "#" })).ToHaveCountAsync(1);
        await Expect(grid.Locator("th[role=gridcell]")).ToHaveCountAsync(0);
        Assert.Equal(["1", "2", "3", "4", "5"], await OrdinalsAsync(page, "rh-basic"));
        Assert.Equal(["Delta", "Alpha", "Echo", "Bravo", "Charlie"],
            await RowHeaders(page, "rh-basic").Locator(".rh-ordinal").EvaluateAllAsync<string[]>(
                "els => els.map(e => e.dataset.item)"));

        await grid.Locator("thead th[data-flare-column-key='Name']").ClickAsync();
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First.Locator("td").First).ToHaveTextAsync("Alpha");
        Assert.Equal(["1", "2", "3", "4", "5"], await OrdinalsAsync(page, "rh-basic"));
        Assert.Equal(["Alpha", "Bravo", "Charlie", "Delta", "Echo"],
            await RowHeaders(page, "rh-basic").Locator(".rh-ordinal").EvaluateAllAsync<string[]>(
                "els => els.map(e => e.dataset.item)"));
        Assert.Equal(await grid.Locator($"tbody tr.{DataGrid.Row}").EvaluateAllAsync<string[]>(
                $"els => els.map(e => e.querySelector('td').textContent.trim())"),
            await RowHeaders(page, "rh-basic").Locator(".rh-ordinal").EvaluateAllAsync<string[]>(
                "els => els.map(e => e.dataset.item)"));

        await grid.Locator($".{DataGrid.FilterRow} input").FillAsync("a");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}")).ToHaveCountAsync(4);
        Assert.Equal(["1", "2", "3", "4"], await OrdinalsAsync(page, "rh-basic"));
    }

    [Fact]
    public async Task DenseGrid_KeepsTheRowsCompactAndSemantic()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);

        var regular = page.Locator("#rh-basic tbody th[scope=row]").First;
        var dense = page.Locator("#rh-dense tbody th[scope=row]").First;
        Assert.Contains(DataGrid.Dense, await page.Locator($"#rh-dense .{DataGrid.Root}").GetAttributeAsync("class") ?? "");
        await Expect(dense.Locator(".rh-ordinal")).ToHaveTextAsync("1");
        Assert.Equal("rowheader", await dense.GetAttributeAsync("role"));
        var regularHeight = await regular.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        var denseHeight = await dense.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        Assert.True(denseHeight < regularHeight,
            $"dense row header {denseHeight}px should be shorter than regular {regularHeight}px");
    }

    [Fact]
    public async Task VirtualGrid_NumbersLogicalRowsWhileScrolling()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-virtual");
        await Expect(grid.Locator($"tbody th[scope=row]").First.Locator(".rh-ordinal")).ToHaveTextAsync("1");

        var wrapper = grid.Locator($".{DataGrid.Wrapper}");
        var domRows = await grid.Locator($"tbody tr.{DataGrid.Row}").CountAsync();
        Assert.True(domRows < 200, $"Virtual grid should recycle rows, saw {domRows} DOM rows.");

        await wrapper.EvaluateAsync("el => { el.scrollTop = el.scrollHeight * 0.5; }");
        await page.WaitForFunctionAsync($$"""
            () => [...document.querySelectorAll('#rh-virtual tbody th[scope=row] .rh-ordinal')]
                .some(e => Number(e.textContent) > 50)
            """);

        var pairs = await grid.Locator($"tbody tr.{DataGrid.Row}").EvaluateAllAsync<string[]>(
            $$"""
            rows => rows.map(r => {
                const th = r.querySelector('th[scope=row] .rh-ordinal');
                const name = r.querySelector('td').textContent.trim();
                return [th.textContent.trim(), th.dataset.index, th.dataset.item, name].join('|');
            })
            """);
        Assert.NotEmpty(pairs);
        foreach (var pair in pairs)
        {
            var parts = pair.Split('|');
            var ordinal = int.Parse(parts[0]);
            var index = int.Parse(parts[1]);
            Assert.Equal(index + 1, ordinal);
            Assert.Equal($"Row {ordinal:000}", parts[2]);
            Assert.Equal(parts[2], parts[3]);
            Assert.InRange(ordinal, 1, 200);
        }
        Assert.True(pairs.Select(p => int.Parse(p.Split('|')[0])).Min() > 50,
            "The scrolled virtual window should show logical ordinals past the first 50 rows.");
    }

    [Fact]
    public async Task PagedGrid_ContinuesOrdinalsAcrossPages()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-paged");

        Assert.Equal(["1", "2", "3", "4", "5"], await OrdinalsAsync(page, "rh-paged"));
        await grid.Locator($".{Pagination.Root} button").Filter(new() { HasText = "2" }).ClickAsync();
        await Expect(RowHeaders(page, "rh-paged").Locator(".rh-ordinal")).ToHaveTextAsync(["6", "7", "8", "9", "10"]);
        await grid.Locator($".{Pagination.Root} button").Filter(new() { HasText = "3" }).ClickAsync();
        await Expect(RowHeaders(page, "rh-paged").Locator(".rh-ordinal")).ToHaveTextAsync(["11", "12"]);
    }

    [Fact]
    public async Task ProviderPagedGrid_UsesTheRemoteOffset()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-provider");

        await Expect(RowHeaders(page, "rh-provider").Locator(".rh-ordinal")).ToHaveTextAsync(["1", "2", "3", "4"]);
        await grid.Locator($".{Pagination.Root} button").Filter(new() { HasText = "2" }).ClickAsync();
        await Expect(RowHeaders(page, "rh-provider").Locator(".rh-ordinal")).ToHaveTextAsync(["5", "6", "7", "8"]);
        await grid.Locator($".{Pagination.Root} button").Filter(new() { HasText = "3" }).ClickAsync();
        await Expect(RowHeaders(page, "rh-provider").Locator(".rh-ordinal")).ToHaveTextAsync(["9", "10"]);
    }

    [Fact]
    public async Task InfiniteGrid_NumbersLoadedRowsWithUnknownTotal()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-infinite");
        var wrapper = grid.Locator($".{DataGrid.Wrapper}");
        await page.WaitForFunctionAsync($$"""
            () => document.querySelectorAll('#rh-infinite tbody th[scope=row]').length >= 3
            """);

        for (var load = 0; load < 3; load++)
        {
            var before = await RowHeaders(page, "rh-infinite").CountAsync();
            if (before >= 8) break;
            await wrapper.EvaluateAsync("el => { el.scrollTop = el.scrollHeight; }");
            await page.WaitForFunctionAsync($$"""
                before => document.querySelectorAll('#rh-infinite tbody th[scope=row]').length > before
                """, before);
        }
        await Expect(RowHeaders(page, "rh-infinite")).ToHaveCountAsync(8);
        Assert.Equal(Enumerable.Range(1, 8).Select(n => n.ToString()).ToArray(), await OrdinalsAsync(page, "rh-infinite"));
        Assert.Equal("8", (await OrdinalsAsync(page, "rh-infinite"))[^1]);
    }

    [Fact]
    public async Task SelectionAndClipboard_KeepTheRowHeaderOutOfData()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1280, Height = 900 },
            Permissions = ["clipboard-read", "clipboard-write"],
        });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-select");
        var table = grid.Locator("table");
        await Expect(table).ToHaveAttributeAsync("data-flare-grid-shortcuts-ready", "1");
        await ListenerWait.ForAsync(page, "#rh-select table[role=grid]", "mousedown");

        await grid.Locator("tbody td[role=gridcell]").First.ClickAsync();
        await table.PressAsync("Control+a");
        await Expect(grid.Locator("td[aria-selected='true']")).ToHaveCountAsync(6);
        await Expect(grid.Locator("th[aria-selected]")).ToHaveCountAsync(0);
        await table.PressAsync("Control+c");

        const string expected = "Alpha\t10\nBravo\t20\nCharlie\t30";
        var deadline = DateTime.UtcNow.AddSeconds(5);
        string actual = "";
        while (DateTime.UtcNow < deadline)
        {
            actual = (await page.EvaluateAsync<string>("async () => await navigator.clipboard.readText()")).ReplaceLineEndings("\n");
            if (actual == expected) break;
            await Task.Delay(25, TestContext.Current.CancellationToken);
        }
        Assert.Equal(expected, actual);
        Assert.DoesNotContain("row-header", actual);

        await RowHeaders(page, "rh-select").Nth(1).ClickAsync();
        await Expect(page.Locator("#rh-selected")).ToHaveTextAsync("Bravo");
    }

    [Fact]
    public async Task FrozenRowHeaderAndResizableColumn_StayAligned()
    {
        await using var context = await fixture.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 1280, Height = 900 } });
        var page = await OpenAsync(context);
        var grid = page.Locator("#rh-frozen");
        var wrapper = grid.Locator($".{DataGrid.Wrapper}");
        await Expect(grid.Locator($"tbody tr.{DataGrid.Row}").First).ToBeVisibleAsync();
        await page.WaitForFunctionAsync($$"""
            () => {
                const root = document.querySelector('#rh-frozen');
                const header = root.querySelector('thead th.{{DataGrid.RowHeader}}');
                const frozen = root.querySelector('thead th.{{DataGrid.ThFrozen}}:not(.{{DataGrid.RowHeader}})');
                return !!header && !!frozen && header.style.left === '0px'
                    && frozen.style.left !== '' && parseFloat(frozen.style.left) > 0;
            }
            """);

        var headerRow = grid.Locator($"thead tr").First;
        var rowHeaderTh = headerRow.Locator($"th.{DataGrid.RowHeader}");
        await Expect(rowHeaderTh).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(DataGrid.ThFrozen));
        await Expect(rowHeaderTh).ToHaveAttributeAsync("scope", "col");
        var headerBefore = await rowHeaderTh.BoundingBoxAsync();
        var nameHeader = headerRow.Locator("th[data-flare-column-key='Name']");
        var nameBefore = await nameHeader.BoundingBoxAsync();
        var roleHeader = headerRow.Locator("th[data-flare-column-key='Role']");
        var roleBefore = await roleHeader.BoundingBoxAsync();
        Assert.NotNull(headerBefore);
        Assert.NotNull(nameBefore);
        Assert.NotNull(roleBefore);

        await wrapper.EvaluateAsync("el => { el.scrollLeft = 160; }");
        await page.WaitForFunctionAsync($$"""
            () => {
                const root = document.querySelector('#rh-frozen');
                const frozen = root.querySelector('thead th.{{DataGrid.ThFrozen}}:not(.{{DataGrid.RowHeader}})');
                return frozen.style.left !== '';
            }
            """);
        var wrapperBox = (await wrapper.BoundingBoxAsync())!;
        var headerAfter = (await rowHeaderTh.BoundingBoxAsync())!;
        var nameAfter = (await nameHeader.BoundingBoxAsync())!;
        var roleAfter = (await roleHeader.BoundingBoxAsync())!;
        Assert.InRange(Math.Abs(headerBefore!.X - headerAfter.X), 0, 1);
        Assert.InRange(Math.Abs(nameBefore!.X - nameAfter.X), 0, 1);
        Assert.True(roleAfter.X < roleBefore!.X - 80, "The non-frozen column should scroll under the frozen ones.");
        Assert.InRange(headerAfter.X, wrapperBox.X, wrapperBox.X + 3);
        Assert.InRange(Math.Abs(nameAfter.X - (headerAfter.X + headerAfter.Width)), 0, 1.5);
        var bodyHeader = grid.Locator($"tbody tr.{DataGrid.Row}").First.Locator($"th.{DataGrid.RowHeader}");
        Assert.InRange(Math.Abs((await bodyHeader.BoundingBoxAsync())!.X - headerAfter.X), 0, 1.5);

        var handle = nameHeader.Locator($".{DataGrid.ResizeHandle}");
        await ListenerWait.ForAsync(page, $"#rh-frozen thead th[data-flare-column-key='Name'] .{DataGrid.ResizeHandle}", "keydown");
        var widthBefore = (double)(await nameHeader.BoundingBoxAsync())!.Width;
        await handle.FocusAsync();
        await page.Keyboard.PressAsync("ArrowRight");
        await page.Keyboard.PressAsync("ArrowRight");
        await page.WaitForFunctionAsync($$"""
            before => document.querySelector("#rh-frozen thead th[data-flare-column-key='Name']").getBoundingClientRect().width > before + 8
            """, widthBefore);
        var widthAfter = (await nameHeader.BoundingBoxAsync())!.Width;
        Assert.True(widthAfter > widthBefore + 8, $"Resize did not widen the column: {widthBefore} -> {widthAfter}.");
        var rowHeaderFinal = (await rowHeaderTh.BoundingBoxAsync())!;
        var nameFinal = (await nameHeader.BoundingBoxAsync())!;
        Assert.InRange(Math.Abs(rowHeaderFinal.X - headerAfter.X), 0, 1);
        Assert.InRange(Math.Abs(nameFinal.X - (rowHeaderFinal.X + rowHeaderFinal.Width)), 0, 1.5);
    }
}
