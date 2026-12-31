using Microsoft.Playwright;

namespace Flare.Browser.Tests;

// A theme class or attribute can land before its token stylesheet, and the static bundle is written
// after the first render. Measuring layout or resolving a token before it lands reads an unstyled box.
// This waits until the class-scoped CSS covers the provider and every theme scope on the page, the
// provider's theme/palette/mode classes have reached <html> (portaled overlays read them there),
// every stylesheet has loaded, and the fonts of the measured subtree are ready.
internal static class BrowserReady
{
    public static async Task WaitAsync(IPage page, ILocator? root = null)
    {
        await page.WaitForFunctionAsync("""
            () => {
                const style = document.getElementById('flare-theme-static');
                if (!style || !style.textContent) return false;
                const css = style.textContent;
                const roots = [...document.querySelectorAll('[data-flare-theme]')];
                if (roots.length === 0) return false;
                for (const root of roots) {
                    const themeId = root.getAttribute('data-flare-theme');
                    if (themeId && !css.includes('.flare-theme-' + themeId)) return false;
                    for (const cls of root.classList) {
                        if (cls.startsWith('flare-palette-') && !css.includes('.' + cls)) return false;
                    }
                }
                const outer = roots.find(r => r.classList.contains('flare-root'));
                if (outer) {
                    for (const cls of outer.classList) {
                        if ((cls.startsWith('flare-theme-') || cls.startsWith('flare-palette-')
                            || cls.startsWith('flare-mode-'))
                            && !document.documentElement.classList.contains(cls)) return false;
                    }
                }
                return [...document.querySelectorAll('link[rel="stylesheet"][href]')]
                    .every(link => link.disabled || link.sheet !== null);
            }
            """);
        await BrowserFonts.WaitAsync(root ?? page.Locator("body"));
    }
}
