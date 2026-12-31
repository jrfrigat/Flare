import { all, listen, registry } from './flare-dom.js';

// Flare misc UI utilities: tab-bar overflow scroller, global keyboard shortcuts and the EyeDropper
// API. Extracted from the former flare-theme.js god-module.

// Scroll watching and scroll-to-top moved to flare-scroll.js (Flare.Components.IScrollService).
// Breakpoint / viewport detection moved to flare-viewport.js (Flare.Components.IBrowserViewportService).

const _tabScrollers = registry();
const _tabKeyboards = registry();
const tabScrollBehavior = () => globalThis.matchMedia?.('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth';

export function registerTabKeyboard(bar, dotNetRef) {
    if (!bar) return;
    // A broken .NET call used to be swallowed, so the key was preventDefaulted and nothing happened.
    // Report it once per listener; the component's C# fallback cannot help here because this listener
    // is registered (it is the stale-circuit case), but the page is no longer silent about it.
    let reported = false;
    const reportFailure = error => {
        if (reported) return;
        reported = true;
        globalThis.console?.warn?.('Flare: tab keyboard navigation could not reach .NET.', error);
    };
    const keydown = e => {
        if (e.ctrlKey || e.metaKey || e.isComposing) return;
        const tab = e.target.closest('[role="tab"]');
        if (!tab || tab.closest('[role="tablist"]') !== bar || tab.disabled) return;
        const documentStrip = bar.hasAttribute('data-flare-reveal-active');
        if (documentStrip && e.target !== tab && e.target.closest('button,input,textarea,select,[contenteditable]')) return;
        if (e.altKey) {
            if (bar.dataset.flareTabReorder === 'true' && (e.key === 'ArrowLeft' || e.key === 'ArrowRight')) {
                e.preventDefault();
                dotNetRef.invokeMethodAsync('OnTabReorder', e.key, getComputedStyle(bar).direction === 'rtl').catch(reportFailure);
            }
            return;
        }
        if (e.key === ' ' && documentStrip) e.preventDefault();
        const vertical = bar.getAttribute('aria-orientation') === 'vertical';
        const handled = e.key === 'Home' || e.key === 'End' || (e.key === 'Delete' && tab.dataset.closeable === 'true')
            || (vertical ? e.key === 'ArrowUp' || e.key === 'ArrowDown'
                : e.key === 'ArrowLeft' || e.key === 'ArrowRight');
        if (!handled) return;
        e.preventDefault();
        dotNetRef.invokeMethodAsync('OnTabNavigation', e.key, getComputedStyle(bar).direction === 'rtl').catch(reportFailure);
    };
    _tabKeyboards.keep(bar, listen(bar, 'keydown', keydown));
}

export function removeTabKeyboard(bar) {
    _tabKeyboards.drop(bar);
}

// A virtual tree (FlareDataTree) moves focus in .NET; the browser's own handling of the same keys would scroll
// the tree's container under it. Only the keys the tree uses, and only from a tree row, are kept from the
// browser - Tab and anything typed into a row's own controls still reach their usual targets.
const _treeKeyboards = registry();
const TREE_KEYS = new Set(['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Home', 'End', ' ']);

export function registerTreeKeyboard(root, dotNetRef) {
    if (!root) return;
    const keydown = e => {
        if (e.ctrlKey && !e.altKey && !e.metaKey && !e.isComposing
            && ['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight'].includes(e.key)
            && e.target.matches?.('[data-flare-edit-keys]') && root.contains(e.target)) {
            e.preventDefault();
            return;
        }
        if (e.altKey || e.ctrlKey || e.metaKey || e.isComposing || !TREE_KEYS.has(e.key)) return;
        const treeItem = e.target.matches?.('[role="treeitem"]');
        const slotGrid = root.hasAttribute('data-flare-keyboard-grid');
        const gridRow = dotNetRef && e.target.matches?.('[role="row"][data-flare-tree-index], button[data-flare-tree-index]')
            && e.target.closest('[role="treegrid"], [role="grid"], [data-flare-keyboard-grid]') === root;
        if (!(treeItem || gridRow) || !root.contains(e.target)) return;
        e.preventDefault();
        let key = e.key;
        if (slotGrid && getComputedStyle(root).direction === 'rtl') {
            if (key === 'ArrowLeft') key = 'ArrowRight';
            else if (key === 'ArrowRight') key = 'ArrowLeft';
        }
        if (gridRow) dotNetRef.invokeMethodAsync('HandleTreeKeyAsync', Number(e.target.dataset.flareTreeIndex), key).catch(() => { });
    };
    _treeKeyboards.keep(root, listen(root, 'keydown', keydown));
}

export function removeTreeKeyboard(root) {
    _treeKeyboards.drop(root);
}

// Focuses the row at a flat index. A virtualized row far from the viewport is not in the DOM yet: the container
// is scrolled to where it would be, and the row is focused once the virtualizer renders it.
// A FAB speed-dial menu moves focus between its actions in .NET. The browser's own handling of the same
// keys would scroll the page under the focused action, so those keys are kept from it; Tab, Enter, Space
// and Escape still do what they do everywhere else.
const _fabKeyboards = registry();
const FAB_MENU_KEYS = new Set(['ArrowUp', 'ArrowDown', 'Home', 'End']);

export function registerFabMenuKeyboard(list) {
    if (!list) return;
    // The trigger sits beside the list, not inside it, and opens the menu with the same arrows: the
    // listener belongs on their common parent so both take the default scroll away.
    const root = list.parentElement || list;
    const keydown = e => {
        if (e.altKey || e.ctrlKey || e.metaKey || e.isComposing || !FAB_MENU_KEYS.has(e.key)) return;
        const onItem = e.target.closest?.('[role="menuitem"]');
        const onTrigger = e.key === 'ArrowUp' || e.key === 'ArrowDown'
            ? e.target.matches?.('button[aria-haspopup="menu"]')
            : false;
        if (onItem || onTrigger) e.preventDefault();
    };
    _fabKeyboards.keep(list, listen(root, 'keydown', keydown));
}

export function removeFabMenuKeyboard(list) {
    if (list) _fabKeyboards.drop(list);
}

export function focusTreeItem(root, index, timeoutMs = 1000) {
    if (!root) return Promise.resolve(false);
    const find = () => root.querySelector(`[data-flare-tree-index="${index}"]`);
    const focus = el => { el.focus({ preventScroll: false }); el.scrollIntoView?.({ block: 'nearest' }); return true; };
    const found = find();
    if (found) return Promise.resolve(focus(found));
    const row = root.querySelector('[data-flare-tree-index]');
    const height = row?.getBoundingClientRect().height || 0;
    if (root.hasAttribute('data-flare-tree-offset')) {
        // A variable-height treegrid supplies its model offset; its scroll container may surround the panel.
        const offset = Number(root.dataset.flareTreeOffset);
        let scroll = root.parentElement;
        while (scroll && !(['auto', 'scroll'].includes(getComputedStyle(scroll).overflowY)
            && scroll.scrollHeight > scroll.clientHeight)) scroll = scroll.parentElement;
        if (scroll) scroll.scrollTop += root.getBoundingClientRect().top - scroll.getBoundingClientRect().top + offset - scroll.clientHeight / 2;
        else window.scrollTo({ top: window.scrollY + root.getBoundingClientRect().top + offset - window.innerHeight / 2 });
    } else if (height > 0) root.scrollTop = Math.max(0, index * height - root.clientHeight / 2);
    return new Promise(resolve => {
        const observer = new MutationObserver(() => {
            const el = find();
            if (!el) return;
            observer.disconnect(); clearTimeout(timer); resolve(focus(el));
        });
        const timer = setTimeout(() => { observer.disconnect(); resolve(false); }, timeoutMs);
        observer.observe(root, { childList: true, subtree: true });
    });
}

export function revealFocusedTab(bar) {
    const tab = document.activeElement;
    if (!bar || !tab?.matches('[role="tab"]') || tab.closest('[role="tablist"]') !== bar) return;
    revealTab(bar, tab);
}

function revealTab(bar, tab) {
    // A tab can sit inside an item wrapper that also holds its actions (a dock tab's close button);
    // revealing only the button would still clip the action at the edge.
    const target = tab.parentElement?.parentElement === bar ? tab.parentElement : tab;
    const box = bar.getBoundingClientRect(), item = target.getBoundingClientRect();
    const horizontal = item.left < box.left ? item.left - box.left : item.right > box.right ? item.right - box.right : 0;
    const vertical = item.top < box.top ? item.top - box.top : item.bottom > box.bottom ? item.bottom - box.bottom : 0;
    if (horizontal || vertical) bar.scrollBy({ left: horizontal, top: vertical, behavior: 'auto' });
}

// The caller may hand the bar itself or a wrapper around it (the shared FlareTabScroller passes its
// root so the C# side needs no second element reference), so both forms resolve to the bar.
function tabBarOf(root) {
    if (!root) return null;
    if (root.matches?.('[role="tablist"]')) return root;
    // Tabs scroll their tablist; any other content scrolls the strip's own content row. A caller that
    // passes the bar directly (the legacy signature, and the JS tests) has neither, so it is its own bar.
    return root.querySelector?.('[role="tablist"]') ?? root.querySelector?.('[data-flare-scroller-bar]') ?? root;
}

// The bar reports three booleans, so the only scroll events worth crossing interop for are the ones
// that flip one of them - a drag from one end to the other has two interesting frames out of a
// hundred. Coalescing to a frame bounds the work per gesture; comparing against the last state
// removes the rest.
export function registerTabScroller(root, dotNetRef) {
    const bar = tabBarOf(root);
    if (!bar) return;
    let last = null, frame = 0;
    function update() {
        frame = 0;
        const overflowing = bar.scrollWidth > bar.clientWidth + 1;
        const extent = Math.max(0, bar.scrollWidth - bar.clientWidth);
        const offset = Math.min(extent, Math.max(0, getComputedStyle(bar).direction === 'rtl' ? -bar.scrollLeft : bar.scrollLeft));
        const atStart = offset <= 1;
        const atEnd = offset >= extent - 1;
        if (last && last[0] === overflowing && last[1] === atStart && last[2] === atEnd) return;
        last = [overflowing, atStart, atEnd];
        if (dotNetRef) dotNetRef.invokeMethodAsync('OnTabScrollState', overflowing, atStart, atEnd).catch(() => { });
    }
    const onScroll = () => { if (!frame) frame = requestAnimationFrame(update); };
    // A width change can push the active tab out of view without touching aria-selected or the tab
    // list, which is the one case the mutation observer below cannot see: a dock panel narrowing
    // until the selected tab is parked past the edge. Reveal the tab the user is on, or the focused
    // one when focus is already inside the strip, and leave a manual scroll alone otherwise.
    const revealCurrent = () => {
        if (!bar.hasAttribute('data-flare-reveal-active')) return;
        const focused = document.activeElement;
        const target = focused?.matches?.('[role="tab"]') && focused.closest('[role="tablist"]') === bar
            ? focused
            : bar.querySelector('[role="tab"][aria-selected="true"]');
        if (target) revealTab(bar, target);
    };
    const onResize = () => { revealCurrent(); onScroll(); };
    const ro = new ResizeObserver(onResize);
    ro.observe(bar);
    let observer;
    if (bar.hasAttribute('data-flare-reveal-active')) {
        const observeTabs = () => {
            ro.disconnect();
            ro.observe(bar);
            for (const child of bar.children) ro.observe(child);
            revealCurrent();
            onScroll();
        };
        observer = new MutationObserver(observeTabs);
        observer.observe(bar, { childList: true, subtree: true, attributes: true, attributeFilter: ['aria-selected'] });
        observeTabs();
    }
    // Redirect vertical wheel input only while the horizontal strip can move.
    const onWheel = e => {
        if (!e.cancelable || e.defaultPrevented || e.ctrlKey || e.shiftKey || e.altKey || e.metaKey ||
            bar.getAttribute('aria-orientation') === 'vertical') return;
        const mode = e.deltaMode;
        if (e.deltaX || !e.deltaY) return;
        const extent = bar.scrollWidth - bar.clientWidth;
        if (extent <= 1) return;

        const style = getComputedStyle(bar);
        const direction = style.direction === 'rtl' ? -1 : 1;
        const offset = direction * bar.scrollLeft;
        if (e.deltaY < 0 ? offset <= 1 : offset >= extent - 1) return;

        const unit = mode === 1 ? (parseFloat(style.lineHeight) || parseFloat(style.fontSize) || 16)
            : mode === 2 ? bar.clientWidth : 1;
        e.preventDefault();
        bar.scrollBy({ left: direction * e.deltaY * unit, behavior: 'auto' });
    };
    _tabScrollers.keep(bar, all(listen(bar, 'scroll', onScroll, { passive: true }), listen(bar, 'wheel', onWheel, { passive: false }), () => {
        ro.disconnect();
        observer?.disconnect();
        if (frame) cancelAnimationFrame(frame);
    }));
    update();
}

export function scrollTabs(root, dir) {
    const bar = tabBarOf(root);
    if (!bar) return;
    const sign = getComputedStyle(bar).direction === 'rtl' ? -1 : 1;
    bar.scrollBy({ left: sign * dir * bar.clientWidth * 0.8, behavior: tabScrollBehavior() });
}

export function revealActiveLinkTab(bar) {
    if (!bar?.isConnected) return;
    const active = Array.from(bar.querySelectorAll(':scope > a[aria-current="page"]'))
        .reduce((best, link) => !best || link.href.length > best.href.length ? link : best, null);
    if (!active) return;

    const viewport = bar.getBoundingClientRect();
    const link = active.getBoundingClientRect();
    const left = viewport.left;
    const right = viewport.right;
    const delta = link.width > right - left || link.left < left - 1
        ? link.left - left
        : link.right > right + 1 ? link.right - right : 0;
    if (Math.abs(delta) > 1) bar.scrollBy({ left: delta, behavior: tabScrollBehavior() });
}

export function removeTabScroller(root) {
    const bar = tabBarOf(root);
    if (bar) _tabScrollers.drop(bar);
}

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
