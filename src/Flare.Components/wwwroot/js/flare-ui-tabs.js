// Tab scroller and keyboard navigation helpers for Flare components.
import { all, listen, registry } from './flare-dom.js';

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
