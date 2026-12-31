using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>The Material standard icon button marks selection with its glyph alone - no container,
/// primary icon - while the filled and tonal variants keep their selected container pairs. The
/// selected shape swaps the round rest shape for the size's square radius.</summary>
public sealed class IconButtonSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task SelectedIconButtonsUseTheirSpecPaintAndShape()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/icon-button-spec");
        await page.WaitForSelectorAsync("#icon-standard");
        await BrowserReady.WaitAsync(page);
        // The selected shape is transitioned with the Expressive morph; wait for the theme to land.
        await page.WaitForFunctionAsync("""
            () => { const el = document.querySelector('#icon-standard'); return el && !el.getAnimations().some(a => a.playState === 'running') && Math.abs(parseFloat(getComputedStyle(el).borderTopLeftRadius) - 16) < 0.6; }
            """);

        var values = await page.EvaluateAsync<string[]>("""
            () => {
              const resolve = (el, name) => {
                const probe = document.createElement('span');
                probe.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(probe);
                const c = getComputedStyle(probe).color;
                probe.remove();
                return c;
              };
              const std = document.querySelector('#icon-standard');
              const filled = document.querySelector('#icon-filled');
              const tonal = document.querySelector('#icon-tonal');
              const scs = getComputedStyle(std), fcs = getComputedStyle(filled), tcs = getComputedStyle(tonal);
              const rect = std.getBoundingClientRect();
              return [
                String(rect.width), String(rect.height), String(parseFloat(scs.borderTopLeftRadius)),
                scs.backgroundColor, scs.color,
                resolve(std, '--flare-color-primary'),
                fcs.backgroundColor, fcs.color,
                resolve(filled, '--flare-color-primary'), resolve(filled, '--flare-color-on-primary'),
                tcs.backgroundColor, tcs.color,
                resolve(tonal, '--flare-color-secondary'), resolve(tonal, '--flare-color-on-secondary')
              ];
            }
            """);

        Assert.InRange(double.Parse(values[0]), 55.4, 56.6);   // the medium icon-button container
        Assert.InRange(double.Parse(values[1]), 55.4, 56.6);
        Assert.InRange(double.Parse(values[2]), 15.4, 16.6);   // selected round -> the size's square radius
        Assert.Equal("rgba(0, 0, 0, 0)", values[3]);           // no container on the standard variant
        Assert.Equal(values[5], values[4]);                    // glyph takes the primary role
        Assert.Equal(values[8], values[6]);                    // filled selected = primary container
        Assert.Equal(values[9], values[7]);                    // filled selected = on-primary content
        Assert.Equal(values[12], values[10]);                  // tonal selected = secondary container
        Assert.Equal(values[13], values[11]);                  // tonal selected = on-secondary content
    }
}
