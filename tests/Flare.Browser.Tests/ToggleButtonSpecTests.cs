using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>The Expressive toggle button paints its states from the Material toggle table - tonal
/// selected on secondary, tonal unselected on the tonal container, filled selected on primary and
/// filled unselected on surface-container - and swaps shape on selection: a round button takes the
/// size's square corner (16 at Md) and an explicit square becomes a capsule.</summary>
public sealed class ToggleButtonSpecTests(BrowserFixture fixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task ExpressiveTogglePaintsAndShapeFollowTheTable()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-button-spec");
        await page.WaitForSelectorAsync("#tg-tonal-on");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The selected radius is transitioned with the Expressive morph; wait for it to settle.
        await page.WaitForFunctionAsync("""
            () => Math.abs(parseFloat(getComputedStyle(document.querySelector('#tg-tonal-on')).borderTopLeftRadius) - 16) < 0.6
            """);

        var values = await page.EvaluateAsync<double[]>("""
            () => {
              const ids = ['tg-tonal-on', 'tg-tonal-off', 'tg-filled-on', 'tg-filled-off', 'tg-square-on'];
              return ids.flatMap(id => {
                const el = document.querySelector('#' + id);
                const cs = getComputedStyle(el);
                return [el.getBoundingClientRect().height, parseFloat(cs.borderTopLeftRadius)];
              });
            }
            """);

        for (var i = 0; i < 5; i++) Assert.InRange(values[i * 2], 55.4, 56.6); // every toggle is 56 tall at Md
        Assert.InRange(values[1], 15.4, 16.6);   // round tonal selected -> the size's square corner
        Assert.InRange(values[5], 15.4, 16.6);   // round filled selected -> the same corner
        Assert.InRange(values[9], 27.4, 28.6);   // explicit square selected -> capsule (height / 2)

        var colors = await page.EvaluateAsync<string[]>("""
            () => {
              const resolve = (el, name) => {
                const probe = document.createElement('span');
                probe.style.color = getComputedStyle(el).getPropertyValue(name).trim();
                document.body.appendChild(probe);
                const c = getComputedStyle(probe).color;
                probe.remove();
                return c;
              };
              return ['tg-tonal-on', 'tg-tonal-off', 'tg-filled-on', 'tg-filled-off', 'tg-square-on'].flatMap(id => {
                const el = document.querySelector('#' + id);
                const cs = getComputedStyle(el);
                return [cs.backgroundColor, cs.color,
                        resolve(el, '--flare-color-secondary'), resolve(el, '--flare-color-on-secondary'),
                        resolve(el, '--flare-color-secondary-container'), resolve(el, '--flare-color-on-secondary-container'),
                        resolve(el, '--flare-color-primary'), resolve(el, '--flare-color-on-primary'),
                        resolve(el, '--flare-color-surface-container'), resolve(el, '--flare-color-on-surface-variant')];
              });
            }
            """);

        // tonal on: secondary / on-secondary
        Assert.Equal(colors[2], colors[0]);
        Assert.Equal(colors[3], colors[1]);
        // tonal off: secondary-container / on-secondary-container
        Assert.Equal(colors[14], colors[10]);
        Assert.Equal(colors[15], colors[11]);
        // filled on: primary / on-primary
        Assert.Equal(colors[26], colors[20]);
        Assert.Equal(colors[27], colors[21]);
        // filled off: surface-container / on-surface-variant
        Assert.Equal(colors[38], colors[30]);
        Assert.Equal(colors[39], colors[31]);
        // square on keeps the tonal selected paint
        Assert.Equal(colors[42], colors[40]);
        Assert.Equal(colors[43], colors[41]);
    }

    [Fact]
    public async Task Md2OutlinedTogglePaintsTheCheckedWashAndPrimaryFrame()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync("localStorage.setItem('flare-theme', 'md2');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-button-spec");
        await page.WaitForSelectorAsync(".flare-theme-md2 #tg-outlined-on");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The theme applies after the first render, so the paint transitions into place.
        await page.WaitForFunctionAsync("""
            () => {
              const el = document.querySelector('#tg-outlined-on');
              const cs = getComputedStyle(el);
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue('--flare-color-primary').trim();
              document.body.appendChild(probe);
              const primary = getComputedStyle(probe).color;
              probe.remove();
              return cs.color === primary && cs.borderTopColor === primary;
            }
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
              const wash = (el) => {
                const probe = document.createElement('span');
                probe.style.color = 'color-mix(in srgb, '
                  + getComputedStyle(el).getPropertyValue('--flare-color-primary').trim() + ' 8%, transparent)';
                document.body.appendChild(probe);
                const c = getComputedStyle(probe).color;
                probe.remove();
                return c;
              };
              const on = document.querySelector('#tg-outlined-on');
              const off = document.querySelector('#tg-outlined-off');
              return [
                getComputedStyle(on).backgroundColor, wash(on),
                getComputedStyle(on).color, resolve(on, '--flare-color-primary'),
                getComputedStyle(on).borderTopColor,
                getComputedStyle(off).backgroundColor,
                getComputedStyle(off).color, resolve(off, '--flare-color-on-surface-variant'),
                getComputedStyle(off).borderTopColor, resolve(off, '--flare-color-outline-variant')
              ];
            }
            """);

        Assert.Equal(values[1], values[0]);           // checked container: primary at 8%
        Assert.Equal(values[3], values[2]);           // checked label: primary
        Assert.Equal(values[3], values[4]);           // checked frame: primary (md2-base.css)
        Assert.Equal("rgba(0, 0, 0, 0)", values[5]);  // unchecked container: transparent
        Assert.Equal(values[7], values[6]);           // unchecked label: on-surface-variant
        Assert.Equal(values[9], values[8]);           // unchecked frame: outline-variant
    }
}
