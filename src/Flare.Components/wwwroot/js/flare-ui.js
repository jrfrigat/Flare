import { all, listen, registry } from './flare-dom.js';

// Flare misc UI utilities: tab-bar overflow scroller, global keyboard shortcuts and the EyeDropper
// API. Extracted from the former flare-theme.js god-module.

// Scroll watching and scroll-to-top moved to flare-scroll.js (Flare.Components.IScrollService).
// Breakpoint / viewport detection moved to flare-viewport.js (Flare.Components.IBrowserViewportService).

export {
    registerTabKeyboard, removeTabKeyboard, registerTreeKeyboard, removeTreeKeyboard,
    registerFabMenuKeyboard, removeFabMenuKeyboard, focusTreeItem, revealFocusedTab,
    registerTabScroller, scrollTabs, revealActiveLinkTab, removeTabScroller,
} from './flare-ui-tabs.js';


// A button group that runs out of room folds its trailing segments into an overflow menu. Only the
// browser knows whether they fit, so the decision is made here and the component is told the count.
//
// The hiding is a data attribute rather than a class or an inline style, and that is not cosmetic:
// `class` and `style` are attributes Blazor renders and will rewrite on its next pass, so a decision
// written into either would be silently undone. Blazor never emits this attribute, so the two writers
// never collide - and the component re-applies after each of its renders anyway, which covers a
// segment being replaced outright.
const HIDDEN_ATTR = 'data-flare-bg-hidden';
const _groupCollapsers = registry();

// The panel is a second copy of the same declared content, so the ids inside it are a second copy too.
// Blazor did not write this rewrite, so its next render does not undo it; new nodes are handled on the
// next pass, and a reference is remapped only while it still names an original id.
const OVERFLOW_ID_PREFIX = 'flare-bg-overflow-';
let _overflowIdSeq = 0;
const _ID_REF_ATTRS = ['for', 'aria-labelledby', 'aria-describedby', 'aria-controls',
    'aria-activedescendant', 'aria-owns', 'aria-flowto', 'headers'];

function _uniqueOverflowIds(panel) {
    const map = new Map();
    for (const el of panel.querySelectorAll('[id]')) {
        let original = el.getAttribute('data-flare-bg-original-id');
        if (original === null) {
            original = el.id;
            el.setAttribute('data-flare-bg-original-id', original);
        }
        if (!el.id.startsWith(OVERFLOW_ID_PREFIX)) {
            el.id = `${OVERFLOW_ID_PREFIX}${++_overflowIdSeq}-${original}`;
        }
        map.set(original, el.id);
    }
    if (map.size === 0) return;

    for (const el of panel.querySelectorAll('*')) {
        for (const attr of _ID_REF_ATTRS) {
            const value = el.getAttribute(attr);
            if (!value) continue;
            const parts = value.split(/\s+/);
            let changed = false;
            const mapped = parts.map(part => {
                const next = map.get(part);
                if (next === undefined) return part;
                changed = true;
                return next;
            });
            if (changed) el.setAttribute(attr, mapped.join(' '));
        }
        for (const attr of ['href', 'xlink:href']) {
            const value = el.getAttribute(attr);
            if (!value || !value.startsWith('#')) continue;
            const next = map.get(value.slice(1));
            if (next !== undefined) el.setAttribute(attr, `#${next}`);
        }
    }
}

function _segments(root) {
    return Array.from(root.children).filter(el =>
        (el.classList.contains('flare-btn') || el.classList.contains('flare-toggle-btn')) &&
        !el.classList.contains('flare-btn-group__more'));
}

export function applyButtonGroupOverflow(root, dotNetRef) {
    if (!root || !root.isConnected) return 0;
    const vertical = root.classList.contains('flare-btn-group--vertical');
    const more = root.querySelector(':scope > .flare-btn-group__more');
    const segs = _segments(root);
    if (segs.length === 0) return 0;

    // Measure with everything shown, or a segment hidden on the last pass would measure as zero and
    // never come back when the group grows again. The overflow control is un-hidden for the same
    // reason: its width is what the fold reserves, and a display:none element measures zero.
    segs.forEach(s => s.removeAttribute(HIDDEN_ATTR));
    if (more) more.removeAttribute(HIDDEN_ATTR);
    const size = el => vertical ? el.offsetHeight : el.offsetWidth;
    const available = vertical ? root.clientHeight : root.clientWidth;
    const styles = getComputedStyle(root);
    const gap = parseFloat(vertical ? styles.rowGap : styles.columnGap) || 0;

    const natural = segs.map(size);
    const total = natural.reduce((a, b) => a + b, 0) + gap * (segs.length - 1);

    let visible = segs.length;
    if (total > available + 0.5) {
        // The overflow control has to fit too, so it is reserved before anything is placed.
        const reserve = more ? size(more) + gap : 0;
        let used = 0;
        visible = 0;
        for (let i = 0; i < segs.length; i++) {
            const step = natural[i] + (i > 0 ? gap : 0);
            if (used + step + reserve > available + 0.5) break;
            used += step;
            visible++;
        }
        // Folding everything away leaves a lone "..." with no way back; keep one real segment.
        if (visible === 0) visible = 1;
    }

    for (let i = visible; i < segs.length; i++) segs[i].setAttribute(HIDDEN_ATTR, '');

    // The panel holds a second copy of the same content: it shows exactly what the bar hid.
    const panel = root.querySelector(':scope > .flare-btn-group__more .flare-btn-group__overflow-list');
    if (panel) {
        _uniqueOverflowIds(panel);
        const copies = Array.from(panel.children);
        copies.forEach((el, i) => {
            if (i < visible) el.setAttribute(HIDDEN_ATTR, '');
            else el.removeAttribute(HIDDEN_ATTR);
        });
    }

    const hidden = segs.length - visible;
    if (more && hidden === 0) more.setAttribute(HIDDEN_ATTR, '');
    if (dotNetRef && root.__flareBgHidden !== hidden) {
        root.__flareBgHidden = hidden;
        dotNetRef.invokeMethodAsync('OnOverflowChanged', hidden).catch(() => {});
    }
    return hidden;
}

export function registerButtonGroupCollapse(root, dotNetRef) {
    if (!root) return;
    const run = () => applyButtonGroupOverflow(root, dotNetRef);
    const ro = new ResizeObserver(run);
    ro.observe(root);
    if (root.parentElement) ro.observe(root.parentElement);
    // The panel is mounted by FlareMenu only while the menu is open, so its copy appears outside the
    // group's own render. The observer gives the new nodes their unique ids before they can be read.
    const mo = new MutationObserver(() => {
        const panel = root.querySelector(':scope > .flare-btn-group__more .flare-btn-group__overflow-list');
        if (panel) {
            _uniqueOverflowIds(panel);
            // The panel is a fresh copy of the content: give it the current fold state too instead of
            // leaving every segment visible until the next resize.
            applyButtonGroupOverflow(root, null);
        }
    });
    mo.observe(root, { childList: true, subtree: true });
    _groupCollapsers.keep(root, () => { ro.disconnect(); mo.disconnect(); });
    // No first pass from here: observe() already schedules one, and the component asks for another as
    // soon as this call returns. A third would only measure the same layout again.
}

export function removeButtonGroupCollapse(root) {
    _groupCollapsers.drop(root);
    if (!root) return;
    // Switching Collapsible off must bring back every segment the fold hid.
    root.querySelectorAll(`[${HIDDEN_ATTR}]`).forEach(el => el.removeAttribute(HIDDEN_ATTR));
    delete root.__flareBgHidden;
}

// A collapsible tab bar folds the tabs that no longer fit into its trailing overflow menu instead of
// scrolling them. The bar never scrolls in this mode, so the menu is the only way to reach a folded
// tab - which is why the visible window keeps the ACTIVE tab on screen, folding the leading tabs when
// the selection sits past the fold. That is the tab-bar equivalent of scrolling the active tab into
// view, and it is what makes a tab chosen from the menu land back in the bar.
const TABS_HIDDEN_ATTR = 'data-flare-tabs-hidden';
const _tabsCollapsers = new Map();

function _applyTabsFold(root, state) {
    if (!root || !root.isConnected) return;
    const dotNetRef = state?.dotNetRef;
    const activeIndex = state?.activeIndex ?? -1;
    const bar = root.querySelector('.flare-tabs__bar');
    if (!bar) return;
    const more = root.querySelector('.flare-tabs__more');
    const items = Array.from(bar.querySelectorAll(':scope > .flare-tabs__item'));
    if (items.length === 0) return;
    const vertical = root.classList.contains('flare-tabs--vertical');

    // Test whether every tab fits before letting the overflow button take space from the bar.
    items.forEach(el => el.removeAttribute(TABS_HIDDEN_ATTR));
    more?.setAttribute(TABS_HIDDEN_ATTR, '');
    const size = el => vertical ? el.offsetHeight : el.offsetWidth;
    const available = () => vertical ? bar.clientHeight : bar.clientWidth;
    const styles = getComputedStyle(bar);
    const gap = parseFloat(vertical ? styles.rowGap : styles.columnGap) || 0;
    const natural = items.map(size);
    const total = natural.reduce((a, b) => a + b, 0) + gap * (items.length - 1);

    let start = 0;
    let end = items.length;
    if (total > available() + 0.5 && items.length > 1) {
        more?.removeAttribute(TABS_HIDDEN_ATTR);
        const limit = available() + 0.5;

        // Fit the actual tabs around the selection. Keep the active tab even when it alone is
        // wider than the bar. The leading neighbors take priority, as in the default tab order.
        start = Math.min(Math.max(activeIndex, 0), items.length - 1);
        end = start + 1;
        let used = natural[start];
        while (start > 0 && used + gap + natural[start - 1] <= limit) {
            used += gap + natural[--start];
        }
        while (end < items.length && used + gap + natural[end] <= limit) {
            used += gap + natural[end++];
        }
    }

    for (let i = 0; i < items.length; i++) {
        if (i < start || i >= end) items[i].setAttribute(TABS_HIDDEN_ATTR, '');
    }
    if (!dotNetRef) return;
    // The window is unchanged: the shell already holds it, and reporting again would re-render the
    // whole tab bar for a measurement that decided nothing.
    const count = end - start;
    if (state.lastStart === start && state.lastCount === count) return;
    state.lastStart = start;
    state.lastCount = count;
    dotNetRef.invokeMethodAsync('OnTabsOverflowChanged', start, count).catch(() => { });
}

export function registerTabsCollapse(root, dotNetRef) {
    if (!root) return;
    removeTabsCollapse(root);
    const state = {
        activeIndex: -1, dotNetRef, observer: null, mutations: null, frame: 0,
        lastStart: -1, lastCount: -1,
    };
    const run = () => _applyTabsFold(root, state);
    const ro = new ResizeObserver(run);
    ro.observe(root);
    if (root.parentElement) ro.observe(root.parentElement);
    state.observer = ro;
    // A render can add, remove or replace tab items without resizing the root. The fold attributes
    // live on those items, so a structural change has to re-apply them.
    if (typeof MutationObserver !== 'undefined') {
        state.mutations = new MutationObserver(run);
        state.mutations.observe(root, { childList: true, subtree: true });
    }
    _tabsCollapsers.set(root, state);
    // No first pass from here: the component asks for one as soon as this call returns, and the
    // observer schedules another only when the layout actually changes.
}

export function applyTabsOverflow(root, dotNetRef, activeIndex) {
    if (!root) return;
    const state = _tabsCollapsers.get(root);
    if (!state) {
        _applyTabsFold(root, { dotNetRef, activeIndex, lastStart: -1, lastCount: -1 });
        return;
    }
    state.activeIndex = activeIndex;
    state.dotNetRef = dotNetRef;
    if (state.frame) return;
    if (typeof requestAnimationFrame !== 'function') {
        _applyTabsFold(root, state);
        return;
    }
    // One measurement per frame, however many renders asked for it.
    state.frame = requestAnimationFrame(() => {
        state.frame = 0;
        _applyTabsFold(root, state);
    });
}

export function removeTabsCollapse(root) {
    const state = _tabsCollapsers.get(root);
    if (!state) return;
    if (state.frame && typeof cancelAnimationFrame === 'function') cancelAnimationFrame(state.frame);
    state.observer?.disconnect();
    state.mutations?.disconnect();
    _tabsCollapsers.delete(root);
}

// A fitted tab bar never scrolls: the tabs share the width, their labels ellipsize in CSS, and a
// tab that has an icon drops to the icon alone once its share of the width is too small for text.
// That last decision depends on the bar width and the tab count, not on one element's content, so
// it is the part CSS cannot make. The attribute is a data attribute because Blazor owns the class
// attribute and would drop a class written here on its next render; the accessible name survives
// because the label is clipped, not removed.
// The thresholds are expressed in the tab's own font size, so a theme or text scale moves them.
// Leaving the icon-only state needs a wider tab than entering it: clipping labels changes the bar's
// max-content width, and a shrink-to-fit host could otherwise flip states forever.
const TABS_FIT_COMPACT_ATTR = 'data-flare-tab-compact';
const TABS_FIT_ICON_ATTR = 'data-flare-tab-icon';
const TABS_FIT_COMPACT_EM = 6;
const TABS_FIT_EXPAND_EM = 8;
const _tabsFitters = new Map();

export function registerTabsFit(root) {
    if (!root) return;
    removeTabsFit(root);
    const bar = root.querySelector('.flare-tabs__bar');
    if (!bar) return;

    let compact = null;
    const apply = () => {
        if (!root.isConnected) return;
        const tabs = Array.from(bar.querySelectorAll(':scope > .flare-tabs__item > [role="tab"]'));
        if (tabs.length === 0 || bar.clientWidth === 0) return;
        const fontSize = parseFloat(getComputedStyle(tabs[0]).fontSize) || 12;
        const share = bar.clientWidth / tabs.length;
        compact = compact === true ? share <= fontSize * TABS_FIT_EXPAND_EM : share < fontSize * TABS_FIT_COMPACT_EM;
        for (const tab of tabs)
            tab.toggleAttribute(TABS_FIT_COMPACT_ATTR, compact && tab.hasAttribute(TABS_FIT_ICON_ATTR));
    };

    // Resize covers the bar changing width; mutations cover tabs being added, removed or gaining an
    // icon, which changes which tabs may compact. Its attribute filter keeps the observer from
    // re-running on the attribute it writes itself.
    const resizes = new ResizeObserver(apply);
    resizes.observe(root);
    const mutations = new MutationObserver(apply);
    mutations.observe(bar, {
        childList: true,
        subtree: true,
        attributes: true,
        attributeFilter: [TABS_FIT_ICON_ATTR]
    });
    _tabsFitters.set(root, () => {
        resizes.disconnect();
        mutations.disconnect();
    });
    apply();
}

export function removeTabsFit(root) {
    const dispose = root && _tabsFitters.get(root);
    if (!dispose) return;
    dispose();
    _tabsFitters.delete(root);
    for (const tab of root.querySelectorAll(`[${TABS_FIT_COMPACT_ATTR}]`))
        tab.removeAttribute(TABS_FIT_COMPACT_ATTR);
}

const _shortcutOwners = new Map();

export function registerShortcutListener(id, dotNetRef) {
    _shortcutOwners.set(id, dotNetRef);
    document.addEventListener('keydown', _handleShortcutKeyDown);
}

export function removeShortcutListener(id) {
    _shortcutOwners.delete(id);
    if (!_shortcutOwners.size) document.removeEventListener('keydown', _handleShortcutKeyDown);
}

function _handleShortcutKeyDown(e) {
    if (!_shortcutOwners.size || e.target.closest?.('[data-flare-shortcut-capture]')) return;
    const parts = [];
    if (e.ctrlKey || e.metaKey) parts.push('ctrl');
    if (e.altKey) parts.push('alt');
    if (e.shiftKey) parts.push('shift');
    const key = e.key.toLowerCase();
    if (key !== 'control' && key !== 'alt' && key !== 'shift' && key !== 'meta') parts.push(key);
    const combo = parts.join('+');
    for (const dotNetRef of _shortcutOwners.values())
        dotNetRef.invokeMethodAsync('HandleKeyDown', combo).catch(() => {});
}

// One listener, toggled, rather than add/remove per call: a page may have several guarded forms and the
// browser only ever asks once, so what matters is whether ANY of them is dirty - which is the flag.
let _unloadOff = null;

export function setUnloadPrompt(enabled) {
    if (enabled && !_unloadOff) {
        // preventDefault is the modern spelling and returnValue the one older browsers still read; both
        // are required, and neither can choose the wording - browsers have shown their own since 2016.
        const handler = (e) => { e.preventDefault(); e.returnValue = ''; };
        _unloadOff = listen(window, 'beforeunload', handler);
    } else if (!enabled && _unloadOff) {
        _unloadOff();
        _unloadOff = null;
    }
}


// The longer of the computed animation and transition durations, in milliseconds. A component whose
// exit is an animation needs the theme's real duration, not a number baked into C#: a reduce rule or a
// slower theme both change it. Comma lists (one duration per animated property) are maxed.
export function getAnimationDurationMs(element) {
    if (!element) return 0;
    const style = getComputedStyle(element);
    const longest = value => Math.max(0, ...String(value || '')
        .split(',')
        .map(part => {
            const n = parseFloat(part);
            if (!Number.isFinite(n)) return 0;
            return part.trim().endsWith('ms') ? n : n * 1000;
        }));
    return Math.max(longest(style.animationDuration), longest(style.transitionDuration));
}

// Focuses an element chosen by id and brings it into view. Returns whether focus landed; the caller
// can fall back to another target when the element went away between the render and the call.
export function focusElement(elementId) {
    const el = elementId ? document.getElementById(elementId) : null;
    if (!el) return false;
    el.scrollIntoView?.({ block: 'nearest', inline: 'nearest' });
    el.focus({ preventScroll: true });
    return document.activeElement === el;
}

export function supportsEyeDropper() {
    return 'EyeDropper' in window;
}

export async function openEyeDropper() {
    if (!('EyeDropper' in window)) return null;
    try {
        const result = await new window.EyeDropper().open();
        return result.sRGBHex || null;
    } catch {
        return null;
    }
}
