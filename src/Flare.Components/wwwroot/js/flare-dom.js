// Flare shared DOM plumbing. The pieces every other module in this folder needs: teardown registries,
// listener attachment that hands back its own removal, and the "which object do I measure and listen
// on" resolution.
//
// None of this is a component behaviour. It is here because it was previously written out once per
// feature - fifteen near-identical Map registries and three separate answers to element resolution -
// and each copy was a place to forget a removeEventListener. One dead code path did exactly that and
// leaked two window listeners per call before it was noticed.

// A registry holds one teardown closure per id. `keep` replaces any previous entry by running its
// teardown first, so registering twice cannot leak the first registration; `drop` runs and forgets.
// Teardown is structural rather than remembered: the only way to put something in is to have already
// produced the way to take it back out.
export function registry() {
    const entries = new Map();
    return {
        keep(id, teardown) {
            const prev = entries.get(id);
            if (prev) { entries.delete(id); prev(); }
            entries.set(id, teardown);
        },
        drop(id) {
            const teardown = entries.get(id);
            if (!teardown) return false;
            entries.delete(id);
            teardown();
            return true;
        },
        has(id) { return entries.has(id); },
        keys() { return [...entries.keys()]; },
        clear() { for (const id of [...entries.keys()]) this.drop(id); },
        get size() { return entries.size; },
    };
}

// Attach a listener and return the function that removes it, with the same target, type, handler and
// options captured - the four things a hand-written removal has to repeat and can get wrong.
export function listen(target, type, handler, options) {
    if (!target) return () => { };
    target.addEventListener(type, handler, options);
    return () => target.removeEventListener(type, handler, options);
}

// Combine teardowns into one, run in reverse order of registration.
export function all(...teardowns) {
    return () => { for (let i = teardowns.length - 1; i >= 0; i--) teardowns[i]?.(); };
}


// The page's scroll state lives on the scrolling element, not on window: window carries the offsets
// but not the extents, and the two must come from the same object or a progress reading lands off by a
// viewport.
export function pageTarget() {
    return document.scrollingElement || document.documentElement;
}

// The page's scroll event fires on document, not on the scrolling element, so the listen target and
// the measure target are deliberately different objects.
export function listenTarget(element) {
    return element || window;
}

// A target arrives as an element reference OR a CSS selector; a selector is resolved at call time, so
// a panel that mounts after the caller did still resolves on the next call rather than never.
export function resolve(element, selector) {
    if (element) return element;
    if (selector) return document.querySelector(selector);
    return null;
}

// Nearest scrollable ancestor of el on the given axis, or null when the page itself scrolls. An
// element that merely declares overflow:auto does not count until it actually overflows, or a panel
// sized to its content would swallow the scroll the caller meant to watch.
export function scrollParent(el, axis) {
    const horizontal = axis === 'x';
    for (let p = el && el.parentElement; p; p = p.parentElement) {
        const style = getComputedStyle(p);
        const overflow = horizontal ? style.overflowX : style.overflowY;
        if (overflow !== 'auto' && overflow !== 'scroll') continue;
        if (horizontal ? p.scrollWidth > p.clientWidth : p.scrollHeight > p.clientHeight) return p;
    }
    return null;
}

// Grid cell editors let an open overlay own Enter/Tab/Escape: a popup's listbox or a dialog handles
// those keys itself. An element only parked in the DOM - an empty snackbar host, a closed menu - has
// no rendered box and is not open, and the snackbar stack is a status surface rather than a keyboard
// owner, so a visible toast must not swallow the cell editor's keys either.
const OVERLAY_SELECTOR =
    '[data-flare-top-layer], [data-flare-popup-layer], [role="dialog"], [role="listbox"], [role="menu"]';
const IN_OVERLAY_SELECTOR =
    '[data-flare-top-layer], [data-flare-popup-layer], [role="dialog"], [role="listbox"], [role="menu"], [role="tree"]';

function isRenderedOverlay(el) {
    if (el.getAttribute('data-flare-top-layer') === 'toast') return false;
    const rect = el.getBoundingClientRect();
    if (!(rect.width > 0 && rect.height > 0)) return false;
    return getComputedStyle(el).visibility !== 'hidden';
}

// True when the node sits inside an overlay: moving focus into a popup or a toast action must not
// read as leaving the cell editor that opened it.
export function inOverlay(node) {
    if (!(node instanceof Element)) return false;
    if (node.closest(IN_OVERLAY_SELECTOR)) return true;
    try { return !!node.closest(':popover-open'); } catch (_) { return false; }
}

// True when a visible overlay is open: a top-layer panel, a menu/dialog/listbox with a rendered box, or
// an open popover that is not the snackbar status layer.
export function hasOpenOverlay() {
    const candidates = document.querySelectorAll(OVERLAY_SELECTOR);
    for (let i = 0; i < candidates.length; i++) {
        if (isRenderedOverlay(candidates[i])) return true;
    }
    try {
        const popovers = document.querySelectorAll(':popover-open');
        for (let i = 0; i < popovers.length; i++) {
            if (isRenderedOverlay(popovers[i])) return true;
        }
    } catch (_) { }
    return false;
}
