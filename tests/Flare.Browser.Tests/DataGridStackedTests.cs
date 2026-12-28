using System.Text.RegularExpressions;
using Flare.Css.Classes;
using static Microsoft.Playwright.Assertions;

namespace Flare.Browser.Tests;

/// <summary>
/// Auto is measured against the grid's own container: the narrow host stacks while the wide one
/// stays a table in the same page. The stacked cells are flex label/value lines whose labels come
/// from data-label, and the table must not overflow horizontally.
/// </summary>
public sealed class DataGridStackedTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task NarrowContainer_Stacks_AndWideContainer_KeepsTheTable()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1200, Height = 900 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-stacked");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");

        var narrowRoot = page.Locator($"#grid-narrow .{DataGrid.Root}");
        var wideRoot = page.Locator($"#grid-wide .{DataGrid.Root}");

        await page.WaitForSelectorAsync($"#grid-narrow .{DataGrid.Stacked}");
        await Expect(narrowRoot).ToHaveClassAsync(new Regex(DataGrid.Stacked));
        await Expect(wideRoot).Not.ToHaveClassAsync(new Regex(DataGrid.Stacked));

        var overflows = await narrowRoot.EvaluateAsync<bool>(
            $"el => {{ const w = el.querySelector('.{DataGrid.Wrapper}'); return w.scrollWidth > w.clientWidth + 1; }}");
        Assert.False(overflows);

        var tableMinWidth = await narrowRoot.Locator("table").EvaluateAsync<string>("el => getComputedStyle(el).minWidth");
        Assert.Equal("0px", tableMinWidth);

        var headerRowDisplay = await narrowRoot.Locator("thead > tr").First
            .EvaluateAsync<string>("el => getComputedStyle(el).display");
        Assert.Equal("flex", headerRowDisplay);

        var cell = narrowRoot.Locator($"tbody tr.{DataGrid.Row} td[data-label='Name']").First;
        var computed = await cell.EvaluateAsync<string[]>(
            "el => [getComputedStyle(el).display, getComputedStyle(el, '::after').content, getComputedStyle(el, '::after').order]");
        Assert.Equal("flex", computed[0]);
        Assert.Contains("Name", computed[1]);
        Assert.Equal("-1", computed[2]);

        var card = narrowRoot.Locator($"tbody tr.{DataGrid.Row}").First;
        Assert.Equal("solid", await card.EvaluateAsync<string>("el => getComputedStyle(el).borderTopStyle"));
        Assert.NotEqual("0px", await card.EvaluateAsync<string>("el => getComputedStyle(el).marginTop"));

        // The header remains the control bar: sorting still works after the layout changes. The locator
        // is not filtered by aria-sort, because the value it filters on changes with the click.
        var sortableHeader = narrowRoot.Locator($"thead th.{DataGrid.ThSortable}").First;
        await sortableHeader.ClickAsync();
        await Expect(sortableHeader).ToHaveAttributeAsync("aria-sort", "ascending");
        await Expect(narrowRoot).ToHaveClassAsync(new Regex(DataGrid.Stacked));

        // Selection and filtering keep working: the record checkbox still selects, and the filter row
        // is part of the control bar above the records.
        var firstRow = narrowRoot.Locator($"tbody tr.{DataGrid.Row}").First;
        await firstRow.Locator("input[type=checkbox]").First.ClickAsync();
        await Expect(firstRow).ToHaveAttributeAsync("aria-selected", "true");

        var filterInput = narrowRoot.Locator($"thead tr.{DataGrid.FilterRow} input").First;
        await filterInput.FillAsync("Ada");
        await Expect(narrowRoot.Locator($"tbody tr.{DataGrid.Row}")).ToHaveCountAsync(1);

        var wideCell = wideRoot.Locator($"tbody tr.{DataGrid.Row} td").First;
        Assert.Equal("table-cell", await wideCell.EvaluateAsync<string>("el => getComputedStyle(el).display"));
    }

    /// <summary>
    /// TASK-1388: every shipped theme pins row and header heights through tokens, and a table row reads
    /// a height as a floor. A stacked record is a block box instead, where the same height would clip
    /// the card and let the cells overlap the next one, so the stacked presentation must stay
    /// content-sized under a theme with fixed tokens, regular and dense, in both color modes.
    /// </summary>
    [Fact]
    public async Task StackedCards_StayContentSized_WithFixedRowHeightThemes()
    {
        await using var context = await fixture.Browser.NewContextAsync(new()
        {
            ViewportSize = new() { Width = 1200, Height = 1400 }
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/datagrid-stacked");
        await page.WaitForSelectorAsync("[data-flare-theme]");
        await page.EvaluateAsync("async () => { await document.fonts.ready; }");

        // #grid-narrow runs the default theme; the fluent grids run one with fixed row-height tokens
        // (44px regular, 28px dense) in light and dark mode. None may reach the stacked records.
        foreach (var rootId in new[] { "grid-narrow", "grid-fluent", "grid-fluent-dense" })
        {
            await page.WaitForSelectorAsync($"#{rootId} .{DataGrid.Stacked}");
            var root = page.Locator($"#{rootId} .{DataGrid.Root}");
            var rows = root.Locator($"tbody tr.{DataGrid.Row}");
            Assert.True(await rows.CountAsync() >= 2, $"#{rootId} did not render stacked records.");

            var layout = await rows.First.EvaluateAsync<double[]>(@"el => {
                const card = el.getBoundingClientRect();
                let contentBottom = card.top;
                for (const cell of el.querySelectorAll(':scope > td'))
                    contentBottom = Math.max(contentBottom, cell.getBoundingClientRect().bottom);
                const nextTop = el.nextElementSibling
                    ? el.nextElementSibling.getBoundingClientRect().top
                    : card.bottom + 100;
                return [card.height, contentBottom - card.top, nextTop - card.top];
            }");
            var cardHeight = layout[0];
            var contentHeight = layout[1];
            var nextOffset = layout[2];
            Assert.True(contentHeight <= cardHeight + 0.5,
                $"#{rootId}: stacked cells ({contentHeight:0.#}px) overflow the {cardHeight:0.#}px card.");
            Assert.True(nextOffset >= cardHeight - 0.5,
                $"#{rootId}: the next card starts at {nextOffset:0.#}px, inside the {cardHeight:0.#}px card.");

            // The control-bar cells are content-sized too: a fixed header token leaves the title cell
            // taller than its label, or crops a title that wraps in the narrow bar.
            var headerFit = await root.EvaluateAsync<bool>(@"root => {
                for (const th of root.querySelectorAll('thead th')) {
                    const inner = th.querySelector('.flare-datagrid__th-content');
                    if (!inner) continue;
                    const cs = getComputedStyle(th);
                    const needed = inner.getBoundingClientRect().height
                        + parseFloat(cs.paddingTop) + parseFloat(cs.paddingBottom);
                    if (Math.abs(th.getBoundingClientRect().height - needed) > 1) return false;
                }
                return true;
            }");
            Assert.True(headerFit, $"#{rootId}: a stacked control-bar cell is not content-sized.");
        }

        // The table presentation keeps the theme row height: it reads the token as a floor.
        var wideRow = page.Locator($"#grid-wide tbody tr.{DataGrid.Row}").First;
        var wideHeight = await wideRow.EvaluateAsync<double>("el => el.getBoundingClientRect().height");
        Assert.True(wideHeight >= 50, $"The table row lost its theme row height: {wideHeight:0.#}px.");
    }
}
