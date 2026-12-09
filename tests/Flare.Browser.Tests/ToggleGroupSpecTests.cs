using Flare.Css;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Expressive serves its connected button group with FlareButtonGroup; FlareToggleGroup keeps
/// the baseline segmented-control chrome - a full capsule with a 1px outline frame and dividers, the
/// selected segment painted secondary-container and an unselected one left transparent.</summary>
public sealed class ToggleGroupSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ExpressiveToggleGroupKeepsTheSegmentedControlChrome()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-group-spec");
        await page.WaitForSelectorAsync($"#tg-group .{Css.Classes.Button.Selected}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The theme lands after the first render, so the selected paint transitions into place.
        await page.WaitForFunctionAsync("""
            () => {
              const sel = document.querySelector('#tg-group .flare-btn--selected');
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(sel).getPropertyValue('--flare-color-secondary-container').trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return getComputedStyle(sel).backgroundColor === expected;
            }
            """);
        // The group radius is 9999px, and the morph spring overshoots it on the way in. Wait for the
        // first segment's outer corner to settle on the token value before reading anything else.
        await page.WaitForFunctionAsync("""
            () => {
              const el = document.querySelector('#tg-group > .flare-btn');
              return Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 9999) < 1;
            }
            """);

        var values = await page.EvaluateAsync<string[]>("""
            () => {
              const resolve = (el, name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              const group = document.querySelector('#tg-group');
              const segs = [...group.querySelectorAll(':scope > .flare-btn')];
              const first = getComputedStyle(segs[0]);
              const middle = getComputedStyle(segs[1]);
              const last = getComputedStyle(segs[2]);
              const selected = group.querySelector('.flare-btn--selected');
              const sc = getComputedStyle(selected);
              return [
                first.borderTopLeftRadius, first.borderTopRightRadius,
                middle.borderTopLeftRadius, middle.borderTopRightRadius,
                last.borderTopLeftRadius, last.borderTopRightRadius,
                first.borderTopWidth, first.borderTopColor, first.borderLeftWidth,
                first.borderRightWidth, first.borderRightColor,
                sc.backgroundColor, sc.color,
                resolve(selected, '--flare-color-secondary-container'),
                resolve(selected, '--flare-color-on-secondary-container'),
                resolve(selected, '--flare-color-outline'),
                first.backgroundColor
              ];
            }
            """);

        Assert.InRange(ParsePx(values[0]), 9998, 10000);  // first segment's outer end = the group radius
        Assert.Equal("0px", values[1]);                  // its seam corner stays square
        Assert.Equal("0px", values[2]);                  // middle segments stay square
        Assert.Equal("0px", values[3]);
        Assert.Equal("0px", values[4]);
        Assert.InRange(ParsePx(values[5]), 9998, 10000);  // last segment's outer end = the group radius
        Assert.Equal("1px", values[6]);                  // the group frame
        Assert.Equal(values[15], values[7]);             // frame colour = outline
        Assert.Equal("1px", values[8]);                  // the first segment carries the frame's start edge
        Assert.Equal("1px", values[9]);                  // the divider between segments
        Assert.Equal(values[15], values[10]);            // divider colour = outline
        Assert.Equal(values[13], values[11]);            // selected container = secondary-container
        Assert.Equal(values[14], values[12]);            // selected label = on-secondary-container
        Assert.Equal("rgba(0, 0, 0, 0)", values[16]);    // an unselected segment keeps no container
    }

    /// <summary>The baseline segmented-button table: the selected segment is secondary-container with
    /// on-secondary-container content, an unselected one is transparent with the neutral on-surface
    /// label, and the button ladder gives it the spec's 40dp height at Md.</summary>
    [Fact]
    public async Task Md3ToggleGroupKeepsTheSegmentedButtonChrome()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync(
            "localStorage.setItem('flare-theme', 'md3'); localStorage.setItem('flare-palette', 'md3-violet');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-group-spec");
        await page.WaitForSelectorAsync(
            $".{Css.Classes.Theme.ForTheme("md3")}.{Css.Classes.Theme.ForPalette("md3-violet")} #tg-group .{Css.Classes.Button.Selected}");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The theme lands after the first render, so both paints transition into place.
        await page.WaitForFunctionAsync("""
            () => {
              const group = document.querySelector('#tg-group');
              const segs = [...group.querySelectorAll(':scope > .flare-btn')];
              const resolve = (el, name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              return getComputedStyle(segs[0]).color === resolve(segs[0], '--flare-color-on-surface')
                  && getComputedStyle(segs[1]).backgroundColor === resolve(segs[1], '--flare-color-secondary-container');
            }
            """);

        var values = await page.EvaluateAsync<string[]>("""
            () => {
              const resolve = (el, name) => {
                const p = document.createElement('span');
                p.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(p);
                const c = getComputedStyle(p).color;
                p.remove();
                return c;
              };
              const group = document.querySelector('#tg-group');
              const segs = [...group.querySelectorAll(':scope > .flare-btn')];
              const first = segs[0];
              const selected = segs[1];
              return [
                getComputedStyle(first).color,
                resolve(first, '--flare-color-on-surface'),
                getComputedStyle(selected).backgroundColor,
                resolve(selected, '--flare-color-secondary-container'),
                getComputedStyle(selected).color,
                resolve(selected, '--flare-color-on-secondary-container'),
                String(first.getBoundingClientRect().height)
              ];
            }
            """);

        Assert.Equal(values[1], values[0]);   // unselected label = on-surface
        Assert.Equal(values[3], values[2]);   // selected container = secondary-container
        Assert.Equal(values[5], values[4]);   // selected label = on-secondary-container
        Assert.InRange(double.Parse(values[6]), 39.4, 40.6); // the segmented button's 40dp at Md
    }

    private static double ParsePx(string value) => double.Parse(value.Replace("px", ""));
}
