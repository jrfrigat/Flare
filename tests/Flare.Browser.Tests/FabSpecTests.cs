using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>The Expressive FAB keeps the spec's three container sizes and gives the extended FAB its
/// own large redline: a 96dp container with 28dp side insets, a 16dp icon-label gap and a
/// headline-small label. A press settles back onto the resting shadow rather than staying lifted.</summary>
public sealed class FabSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ExpressiveFabSizesAndExtendedRedlines()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/fab-spec");
        await page.WaitForSelectorAsync("#fab-square-md");
        await BrowserReady.WaitAsync(page);
        // The FAB's radius is transitioned with the Expressive morph, so the theme application
        // animates it from its pre-theme value. Wait until the baseline step sits on its radius.
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#fab-square-md'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
            """);

        var boxes = await page.EvaluateAsync<double[]>("""
            () => ['#fab-square-sm', '#fab-square-md', '#fab-square-lg', '#fab-ext-md', '#fab-ext-lg']
              .map(s => {
                const el = document.querySelector(s);
                const cs = getComputedStyle(el);
                const rect = el.getBoundingClientRect();
                return [rect.width, rect.height, parseFloat(cs.borderTopLeftRadius),
                        parseFloat(cs.paddingLeft), parseFloat(cs.columnGap)];
              })
              .flat()
            """);

        // Small, baseline and large square FABs: 40/56/96 with 24/24/36 glyphs.
        AssertClose(40, boxes[0]);
        AssertClose(40, boxes[1]);
        AssertClose(12, boxes[2]);    // corner medium
        AssertClose(8, boxes[3]);     // padding sm
        AssertClose(56, boxes[5]);
        AssertClose(56, boxes[6]);
        AssertClose(16, boxes[7]);    // corner large
        AssertClose(16, boxes[8]);    // padding md
        AssertClose(96, boxes[10]);
        AssertClose(96, boxes[11]);
        AssertClose(28, boxes[12]);   // corner extra large
        AssertClose(30, boxes[13]);   // padding lg

        // Extended baseline stays the 56dp extended container with the spec's 8dp gap.
        AssertClose(56, boxes[16]);
        AssertClose(16, boxes[17]);
        AssertClose(16, boxes[18]);
        AssertClose(12, boxes[19]);   // baseline icon-label gap

        // Extended large: 36dp glyph plus 30dp block padding, 28dp insets and a 16dp gap.
        AssertClose(96, boxes[21]);
        AssertClose(28, boxes[22]);
        AssertClose(28, boxes[23]);
        AssertClose(16, boxes[24]);

        var labels = await page.EvaluateAsync<double[]>("""
            () => ['#fab-ext-md .flare-fab__label', '#fab-ext-lg .flare-fab__label']
              .map(s => {
                const cs = getComputedStyle(document.querySelector(s));
                return [parseFloat(cs.fontSize), parseFloat(cs.fontWeight)];
              })
              .flat()
            """);

        AssertClose(14, labels[0]);   // label-large, baseline
        AssertClose(500, labels[1]);
        AssertClose(24, labels[2]);   // headline-small
        AssertClose(400, labels[3]);

        // Extended small and baseline insets, and an extended FAB with no icon keeps the redline height.
        var insets = await page.EvaluateAsync<double[]>("""
            () => ['#fab-ext-sm', '#fab-ext-md', '#fab-ext-md-noicon']
              .map(s => {
                const el = document.querySelector(s);
                const cs = getComputedStyle(el);
                return [el.getBoundingClientRect().height, parseFloat(cs.paddingLeft), parseFloat(cs.paddingRight), parseFloat(cs.columnGap)];
              })
              .flat()
            """);
        AssertClose(56, insets[0]);
        AssertClose(16, insets[1]);
        AssertClose(16, insets[2]);
        AssertClose(8, insets[3]);    // small gap
        AssertClose(56, insets[4]);
        AssertClose(16, insets[5]);
        AssertClose(20, insets[6]);   // baseline trailing
        AssertClose(12, insets[7]);   // baseline gap
        AssertClose(56, insets[8]);   // no-icon extended FAB keeps the 56dp height
        AssertClose(16, insets[9]);
        AssertClose(20, insets[10]);

        var smallLabel = await page.EvaluateAsync<double[]>("""
            () => { const cs = getComputedStyle(document.querySelector('#fab-ext-sm .flare-fab__label')); return [parseFloat(cs.fontSize), parseFloat(cs.fontWeight)]; }
            """);
        AssertClose(16, smallLabel[0]);   // title-medium, small extended
        AssertClose(500, smallLabel[1]);
    }

    [Fact]
    public async Task FabMenuActionItemsAndCloseButtonFollowTheSpec()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.SetViewportSizeAsync(800, 720);
        await page.GotoAsync($"{fixture.BaseUrl}/fab-spec");
        await page.WaitForSelectorAsync("#fab-menu-spec");
        await BrowserReady.WaitAsync(page);

        await page.Locator("#fab-menu-spec").ClickAsync();
        await page.WaitForSelectorAsync(".flare-fab-menu__list--open");
        await page.WaitForFunctionAsync("""
            () => {
                const el = document.querySelector('#fab-menu-action .flare-fab-menu__item');
                return el && getComputedStyle(el).transform === 'none';
            }
            """);

        var values = await page.EvaluateAsync<double[]>("""
            () => {
                const action = document.querySelector('#fab-menu-action button[role=menuitem]');
                const acs = getComputedStyle(action);
                const label = action.querySelector('.flare-fab-menu__label');
                const lcs = getComputedStyle(label);
                const icon = action.querySelector('.flare-icon');
                const ics = getComputedStyle(icon);
                const close = document.querySelector('#fab-menu-spec');
                const ccs = getComputedStyle(close);
                const cicon = close.querySelector('.flare-icon');
                const cics = getComputedStyle(cicon);
                const rect = action.getBoundingClientRect();
                const crect = close.getBoundingClientRect();
                return [
                    rect.height,
                    parseFloat(acs.paddingLeft),
                    parseFloat(acs.paddingRight),
                    parseFloat(acs.columnGap),
                    parseFloat(acs.borderTopLeftRadius),
                    parseFloat(lcs.fontSize),
                    parseFloat(lcs.fontWeight),
                    parseFloat(ics.fontSize),
                    crect.width,
                    crect.height,
                    parseFloat(cics.fontSize),
                    parseFloat(ccs.borderTopLeftRadius),
                ];
            }
            """);

        AssertClose(56, values[0]);       // action container height
        AssertClose(24, values[1]);       // leading space
        AssertClose(24, values[2]);       // trailing space
        AssertClose(8, values[3]);        // icon-label space
        AssertClose(28, values[4]);       // circular pill
        AssertClose(16, values[5]);       // label text
        AssertClose(500, values[6]);
        AssertClose(24, values[7]);       // action icon
        AssertClose(56, values[8]);       // close button
        AssertClose(56, values[9]);
        AssertClose(20, values[10]);      // close icon
        AssertClose(28, values[11]);

        // Paint resolves from the primary-container and primary roles.
        var colors = await page.EvaluateAsync<bool>("""
            () => {
                const action = document.querySelector('#fab-menu-action button[role=menuitem]');
                const close = document.querySelector('#fab-menu-spec');
                const probe = document.createElement('span');
                action.appendChild(probe);
                probe.style.color = 'var(--flare-color-primary-container)';
                const itemBg = getComputedStyle(probe).color;
                probe.style.color = 'var(--flare-color-on-primary-container)';
                const itemFg = getComputedStyle(probe).color;
                probe.style.color = 'var(--flare-color-primary)';
                const closeBg = getComputedStyle(probe).color;
                probe.style.color = 'var(--flare-color-on-primary)';
                const closeFg = getComputedStyle(probe).color;
                probe.remove();
                const acs = getComputedStyle(action);
                const ccs = getComputedStyle(close);
                return acs.backgroundColor === itemBg && acs.color === itemFg
                    && ccs.backgroundColor === closeBg && ccs.color === closeFg;
            }
            """);
        Assert.True(colors, "FAB menu actions use primary-container and the close button uses primary");
    }

    [Fact]
    public async Task PressedFabSettlesBackToItsRestingShadow()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/fab-spec");
        await page.WaitForSelectorAsync("#fab-square-md");
        await BrowserReady.WaitAsync(page);
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#fab-square-md'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
            """);

        var rest = await page.EvaluateAsync<string>(
            "() => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow");

        await page.Locator("#fab-square-md").HoverAsync();
        await page.WaitForFunctionAsync("""
            rest => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow !== rest
            """, rest);

        await page.Mouse.DownAsync();
        try
        {
            await page.WaitForFunctionAsync("""
                rest => getComputedStyle(document.querySelector('#fab-square-md')).boxShadow === rest
                """, rest);
        }
        finally
        {
            await page.Mouse.UpAsync();
        }
    }

    private static void AssertClose(double expected, double actual) =>
        Assert.InRange(actual, expected - 0.6, expected + 0.6);
}
