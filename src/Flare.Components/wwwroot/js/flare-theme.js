// Flare theming: CSS variables, theme/palette/mode classes, the static theme stylesheet, custom
// token overrides and the live system color-scheme subscription.

import { listen, registry } from './flare-dom.js';
// Every Flare application loads this module for theming, so it is the entry point that gives the
// page-wide link-button Space handler a guaranteed installation.
import './flare-link-button.js';
import './flare-backdrop.js';
import './flare-focus-proxy.js';
import './flare-file-upload.js';
import './flare-input-selection.js';

export function setCssVariables(vars) {
    const root = document.documentElement;
    for (const [name, value] of Object.entries(vars))
        root.style.setProperty(name, value);
}

export function modeClasses(dark, highContrast) {
    return highContrast ? ['flare-mode-high-contrast', 'flare-mode-dark'] : [dark ? 'flare-mode-dark' : 'flare-mode-light'];
}

// ClassToggle strategy: put the active theme/palette/mode classes on <html> so the
// generated CSS applies to everything, including overlays portaled to <body>.
// themeIds is the active theme's lineage: its own id first, then each ancestor's. A new name rather than
// the old setThemeClasses(themeId, familyId, ...), so a stale cached copy of this module fails loudly
// (a caught JSException) instead of binding the id list to the old parameters.
export function setThemeLineageClasses(themeIds, paletteId, dark, highContrast) {
    const r = document.documentElement;
    r.className = r.className
        .replace(/\bflare-theme-\S+/g, '')
        .replace(/\bflare-palette-\S+/g, '')
        .replace(/\bflare-mode-\S+/g, '')
        .replace(/\s+/g, ' ')
        .trim();
    // One class per generation, because every theme stylesheet is scoped to its own theme's class:
    // a derived theme is selectable by its own id and still styled by every theme it is built on.
    for (const id of themeIds) r.classList.add('flare-theme-' + id);
    r.classList.add('flare-palette-' + paletteId);
    // The same mode classes as the theme root (Css.Classes.Theme.ModeClasses): high contrast is dark too.
    for (const mode of modeClasses(dark, highContrast)) r.classList.add(mode);
    // flare-bootstrap.js paints the saved theme before .NET starts and cannot know its ancestors by
    // itself. Stored as "id ancestor ..." so it is only ever applied to the theme it was recorded for.
    try {
        localStorage.removeItem('flare-theme-family');
        if (themeIds.length > 1) localStorage.setItem('flare-theme-lineage', themeIds.join(' '));
        else localStorage.removeItem('flare-theme-lineage');
    } catch { /* storage unavailable: the first paint simply lacks the ancestor classes */ }
}

// Runtime safety net: make sure a stylesheet <link> is present (for themes/palettes registered
// after the initial <head> render) AND resolve only once it has actually loaded -- so a caller can
// reveal the UI without flashing unstyled content. Resolves on load, on error, or after a short
// safety timeout, so a missing/blocked asset can never strand the caller. No-op (resolved) when the
// sheet is already parsed. An existing link is matched by its resolved address, so one the app wrote
// by hand as "/_content/..." or "./_content/..." is reused rather than fetched and applied twice.
export function ensureStylesheet(href) {
    return new Promise((resolve) => {
        if (!href) { resolve(); return; }
        const url = new URL(href, document.baseURI).href;
        const existing = Array.from(document.querySelectorAll('link[rel~="stylesheet"]')).find(l => l.href === url);
        if (existing) {
            if (existing.sheet) { resolve(); return; } // already loaded and parsed
            existing.addEventListener('load', resolve, { once: true });
            existing.addEventListener('error', resolve, { once: true });
            setTimeout(resolve, 5000);
            return;
        }
        const l = document.createElement('link');
        l.rel = 'stylesheet';
        l.href = href;
        l.addEventListener('load', resolve, { once: true });
        l.addEventListener('error', resolve, { once: true });
        document.head.appendChild(l);
        setTimeout(resolve, 5000);
    });
}

const themeModules = new Map();

// Theme modules are optional behavior owned by a theme package. Dynamic import keeps them out of
// applications that never activate that theme, while the cache prevents duplicate initialization.
export function ensureModule(src) {
    if (!src) return Promise.resolve();
    const url = new URL(src, document.baseURI).href;
    let pending = themeModules.get(url);
    if (!pending) {
        pending = import(url).catch(error => {
            themeModules.delete(url);
            throw error;
        });
        themeModules.set(url, pending);
    }
    return pending;
}

// Resolves once the document's web fonts have finished loading (text typefaces + icon glyphs), or
// after a safety timeout so a slow/blocked font CDN can never strand the caller. Used to gate the
// startup splash so text is first painted in its final face -- no font-swap flash.
export function whenFontsReady(timeoutMs) {
    return new Promise((resolve) => {
        let settled = false;
        const done = () => { if (!settled) { settled = true; resolve(); } };
        try {
            if (document.fonts && document.fonts.ready) document.fonts.ready.then(done, done);
            else done();
        } catch { done(); }
        setTimeout(done, timeoutMs > 0 ? timeoutMs : 3000);
    });
}

// Signals app readiness (via window.hideFlareSplash from flare-bootstrap.js: dispatches "flare:ready"
// and fades out the app's own tagged splash element), but only after two animation frames so the
// freshly applied theme classes/CSS have painted first. Flare itself draws no splash - the app owns
// it. Safe no-op when the bootstrap script was not included.
export function revealApp() {
    return new Promise((resolve) => {
        const reveal = () => {
            try { if (typeof window.hideFlareSplash === 'function') window.hideFlareSplash(); } catch { }
            resolve();
        };
        requestAnimationFrame(() => requestAnimationFrame(reveal));
    });
}

// ClassToggle strategy: keep the generated class-scoped theme CSS in a single <style>.
// Switching theme/palette/mode is then just a class change on the root element.
export function setStaticThemeCss(css) {
    let el = document.getElementById('flare-theme-static');
    if (!el) {
        el = document.createElement('style');
        el.id = 'flare-theme-static';
        document.head.appendChild(el);
    }
    el.textContent = css;
}

// Custom tokens must override the ClassToggle theme. The theme/palette/mode classes sit on BOTH
// <html> (for body-portaled overlays) and the FlareThemeProvider's .flare-root element, and that
// element re-declares the color/design tokens for its subtree -- so an inline custom value on <html>
// alone is shadowed inside the app. Write to both: <html> (covers overlays) and the outermost
// .flare-root (covers the in-app subtree); inline wins over the element's own class rules.
function flareTokenTargets() {
    const targets = [document.documentElement];
    const root = document.querySelector('.flare-root');
    if (root) targets.push(root);
    return targets;
}

export function setCustomTokens(tokens) {
    for (const el of flareTokenTargets())
        for (const [key, value] of Object.entries(tokens))
            el.style.setProperty(key, value);
}

export function clearCustomTokens(tokenNames) {
    for (const el of flareTokenTargets())
        for (const name of tokenNames)
            el.style.removeProperty(name);
}

export function getCssVariable(name) {
    return getComputedStyle(document.documentElement).getPropertyValue(name).trim();
}

export function prefersColorSchemeDark() {
    return window.matchMedia('(prefers-color-scheme: dark)').matches;
}

// Reads the OS/browser accent color exposed via the CSS `AccentColor` system color (Windows accent,
// macOS accent, Android dynamic color). Returns a #RRGGBB hex, or null when the real OS accent is not
// available -- the caller then falls back to the configured seed.
//
// IMPORTANT: Chromium (Chrome/Edge) deliberately does NOT expose the real OS accent on the open web
// to mitigate fingerprinting -- it returns a fixed default (#0075FF, rgb(0,117,255), identical in
// light and dark) for the `AccentColor` keyword regardless of the user's Windows/macOS accent, even
// in installed PWAs on current versions. Only Firefox returns the true accent broadly. So we treat
// that Chromium sentinel as "no real accent" and return null, so the Dynamic palette uses the app's
// configured seed (a deliberate brand color) instead of an arbitrary blue that is the same for every
// user. Where a browser DOES expose the genuine accent (e.g. Firefox), it flows through unchanged.
// Gated on CSS.supports so we never mistake an inherited text color for the accent.
const CHROMIUM_DEFAULT_ACCENT = '#0075FF'; // rgb(0,117,255): Chromium's placeholder, not a real OS accent

export function getAccentColor() {
    try {
        if (typeof CSS === 'undefined' || !CSS.supports || !CSS.supports('color', 'AccentColor')) return null;
        const el = document.createElement('span');
        el.style.cssText = 'color:AccentColor;position:absolute;opacity:0;pointer-events:none';
        document.body.appendChild(el);
        const c = getComputedStyle(el).color;
        el.remove();
        const m = c && c.match(/[\d.]+/g);
        if (!m || m.length < 3) return null;
        const hex = '#' + m.slice(0, 3).map(n => Math.round(parseFloat(n)).toString(16).padStart(2, '0')).join('').toUpperCase();
        return hex === CHROMIUM_DEFAULT_ACCENT ? null : hex;
    } catch {
        return null;
    }
}

// The OS accent has no dedicated change event; re-read on window focus (cheap) so a mid-session
// accent change is picked up the next time the app regains focus.
const _accentListeners = registry();

export function subscribeAccent(id, dotNetRef) {
    const handler = () => dotNetRef.invokeMethodAsync('OnAccentColorChanged').catch(() => { });
    _accentListeners.keep(id, listen(window, 'focus', handler));
}

export function unsubscribeAccent(id) {
    _accentListeners.drop(id);
}

const _schemeListeners = registry();

export function subscribeColorScheme(id, dotNetRef) {
    const mq = window.matchMedia('(prefers-color-scheme: dark)');
    const handler = (e) => dotNetRef.invokeMethodAsync('OnSystemColorSchemeChanged', e.matches).catch(() => { });
    _schemeListeners.keep(id, listen(mq, 'change', handler));
}

export function unsubscribeColorScheme(id) {
    _schemeListeners.drop(id);
}
