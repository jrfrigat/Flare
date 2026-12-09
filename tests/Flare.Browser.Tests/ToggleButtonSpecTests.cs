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
              // A transition that has just landed can serialize as rgba(r, g, b, 1); reparse every
              // colour through an element so both sides of a comparison use one spelling.
              const norm = (value) => {
                const probe = document.createElement('span');
                probe.style.color = value;
                document.body.appendChild(probe);
                const c = getComputedStyle(probe).color;
                probe.remove();
                return c;
              };
              return ['tg-tonal-on', 'tg-tonal-off', 'tg-filled-on', 'tg-filled-off', 'tg-square-on'].flatMap(id => {
                const el = document.querySelector('#' + id);
                const cs = getComputedStyle(el);
                return [norm(cs.backgroundColor), norm(cs.color),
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
        await context.AddInitScriptAsync(
            "localStorage.setItem('flare-theme', 'md2'); localStorage.setItem('flare-palette', 'md2-purple');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-button-spec");
        await page.WaitForSelectorAsync(".flare-theme-md2.flare-palette-md2-purple #tg-outlined-on");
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

    [Fact]
    public async Task FluentToggleCheckedStatesFollowTheAppearanceTable()
    {
        await using var context = await fixture.Browser.NewContextAsync();
        await context.AddInitScriptAsync(
            "localStorage.setItem('flare-theme', 'fluent2'); localStorage.setItem('flare-palette', 'fluent-blue');");
        var page = await context.NewPageAsync();
        await page.GotoAsync($"{fixture.BaseUrl}/toggle-button-spec");
        await page.WaitForSelectorAsync(".flare-theme-fluent2.flare-palette-fluent-blue #tg-outlined-on");
        await page.EvaluateAsync<bool>("() => document.fonts.ready.then(() => true)");
        // The theme and palette land after the first render, so every paint transitions into place.
        // Wait until the checked secondary fill has reached the settled secondary-container value and
        // the checked outline frame is the 3px strokeWidthThicker marker.
        await page.WaitForFunctionAsync("""
            () => {
              const el = document.querySelector('#tg-default-on');
              const out = document.querySelector('#tg-outlined-on');
              if (!el || !out) return false;
              const probe = document.createElement('span');
              probe.style.color = getComputedStyle(el).getPropertyValue('--flare-color-secondary-container').trim();
              document.body.appendChild(probe);
              const expected = getComputedStyle(probe).color;
              probe.remove();
              return getComputedStyle(el).backgroundColor === expected
                && getComputedStyle(out).borderTopWidth === '3px'
                && getComputedStyle(out).borderTopColor !== 'rgba(0, 0, 0, 0)';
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
              // A transition that has just landed can serialize as rgba(r, g, b, 1); reparse every
              // colour through an element so both sides of a comparison use one spelling.
              const norm = (value) => {
                const probe = document.createElement('span');
                probe.style.color = value;
                document.body.appendChild(probe);
                const c = getComputedStyle(probe).color;
                probe.remove();
                return c;
              };
              const read = (id) => {
                const el = document.querySelector(id);
                const cs = getComputedStyle(el);
                return [norm(cs.backgroundColor), norm(cs.color), norm(cs.borderTopColor), cs.borderTopWidth,
                        resolve(el, '--flare-color-secondary-container'),
                        resolve(el, '--flare-color-on-secondary-container'),
                        resolve(el, '--flare-color-outline'),
                        resolve(el, '--flare-color-outline-variant'),
                        resolve(el, '--flare-color-on-surface-variant')];
              };
              return [...read('#tg-default-on'), ...read('#tg-outlined-on'),
                      ...read('#tg-text-on'), ...read('#tg-outlined-off')];
            }
            """);

        // Checked secondary: the neutral selected fill, its label and the 1px stroke it keeps.
        Assert.Equal(values[4], values[0]);           // container: secondary-container
        Assert.Equal(values[5], values[1]);           // label: on-secondary-container
        Assert.Equal(values[6], values[2]);           // frame: outline (colorNeutralStroke1)
        Assert.Equal("1px", values[3]);
        // Checked outline: transparent fill, the appearance's own label, the 3px frame.
        Assert.Equal("rgba(0, 0, 0, 0)", values[9]);
        Assert.Equal(values[17], values[10]);         // label: on-surface-variant (unchanged)
        Assert.Equal(values[16], values[11]);         // frame: outline-variant (unchanged colour)
        Assert.Equal("3px", values[12]);
        // Checked labelled subtle: the subtle selected fill and the selected neutral label.
        Assert.Equal(values[22], values[18]);         // container: secondary-container
        Assert.Equal(values[23], values[19]);         // label: on-secondary-container
        // The unchecked outline keeps its 1px frame.
        Assert.Equal("1px", values[30]);
    }
}
