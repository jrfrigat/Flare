const workspaces = new WeakMap();
const tabSelector = '[data-flare-dock-tabs] [role="tab"]';

function observeTabFit(canvas) {
    const headers = new Map();
    const pending = new Set();
    const enabled = 'data-flare-dock-fit-enabled';
    // The shared tab compact contract: the attribute sits on the tab itself, exactly as the base
    // fit measurer writes it for FlareTabs. The dock CSS decides what a compact tab shows.
    const compactAttribute = 'data-flare-tab-compact';
    let frame = 0;

    const setCompact = (bar, compact) => {
        for (const tab of bar.querySelectorAll('[role="tab"]'))
            tab.toggleAttribute(compactAttribute, compact);
    };

    function update() {
        frame = 0;
        const rows = [];
        for (const strip of pending) {
            const bar = strip.querySelector('[data-flare-dock-tabs]');
            if (!strip.isConnected || !bar) continue;
            setCompact(bar, false);
            rows.push({ strip, bar });
        }
        pending.clear();

        // The strip includes the width taken by any arrows. Compare against that width so an
        // arrow cannot keep itself visible, or keep labels hidden, once the tabs fit without it.
        for (const row of rows) {
            row.limit = row.strip.clientWidth + 1;
            row.compact = row.bar.scrollWidth > row.limit;
        }
        for (const { bar, compact } of rows)
            setCompact(bar, compact);
        for (const row of rows)
            row.fits = !row.compact || row.bar.scrollWidth <= row.limit;
        for (const { strip, fits } of rows)
            strip.toggleAttribute('data-flare-dock-fits', fits);
    }

    function queue(strip) {
        pending.add(strip);
        if (!frame) frame = requestAnimationFrame(update);
    }

    const resize = new ResizeObserver(entries => {
        for (const { target } of entries) queue(target);
    });
    const refresh = () => {
        for (const { strip } of headers.values()) queue(strip);
    };

    function clearFit(strip) {
        pending.delete(strip);
        strip.removeAttribute('data-flare-dock-fits');
        const bar = strip.querySelector('[data-flare-dock-tabs]');
        if (bar) setCompact(bar, false);
    }

    function sync() {
        for (const [header, { strip, content }] of headers) {
            if (header.parentElement === canvas && header.hasAttribute(enabled)) continue;
            resize.unobserve(strip);
            content.disconnect();
            clearFit(strip);
            headers.delete(header);
        }
        for (const header of canvas.children) {
            if (!header.hasAttribute(enabled) || headers.has(header)) continue;
            const strip = header.querySelector('.flare-tabs__strip');
            if (!strip) continue;
            const content = new MutationObserver(() => queue(strip));
            content.observe(header, {
                subtree: true, childList: true, characterData: true,
                attributes: true, attributeFilter: ['class', 'style', 'dir', 'hidden']
            });
            headers.set(header, { strip, content });
            resize.observe(strip);
        }
    }

    const layout = new MutationObserver(sync);
    layout.observe(canvas, { childList: true });
    const policy = new MutationObserver(sync);
    policy.observe(canvas, { subtree: true, attributes: true, attributeFilter: [enabled] });
    document.fonts?.addEventListener('loadingdone', refresh);
    sync();
    return {
        refresh,
        dispose() {
            layout.disconnect();
            policy.disconnect();
            resize.disconnect();
            for (const { strip, content } of headers.values()) {
                content.disconnect();
                clearFit(strip);
            }
            document.fonts?.removeEventListener('loadingdone', refresh);
            cancelAnimationFrame(frame);
        }
    };
}

// The header is as tall as the theme's tabs; the body needs that height in CSS. Measure each header
// and publish it on the canvas, where the pane styles read it. Nothing here decides a height.
// The canvas style without the live splitter preview: those properties change on every pointer move
// and say nothing about a header.
function headerStyleSignature(canvas) {
    const parts = [];
    for (let index = 0; index < canvas.style.length; index++) {
        const property = canvas.style.item(index);
        if (property.startsWith('--flare-dock-preview-')) continue;
        parts.push(property + ':' + canvas.style.getPropertyValue(property));
    }
    return parts.join(';');
}

function syncHeaders(canvas, state) {
    if (!canvas) return;
    for (const header of canvas.querySelectorAll('[data-flare-dock-header]')) {
        const id = header.dataset.flareDockHeader;
        if (!id || !header.isConnected) continue;
        // A vertical strip's thickness is its width; a horizontal strip's is its height.
        const placement = header.dataset.flareDockTabPlacement;
        const vertical = placement === 'left' || placement === 'right';
        const bounds = header.getBoundingClientRect();
        const size = vertical ? bounds.width : bounds.height;
        if (size <= 0) continue;
        const property = '--flare-dock-' + id + '-header';
        const value = Math.round(size * 100) / 100 + 'px';
        if (canvas.style.getPropertyValue(property) !== value)
            canvas.style.setProperty(property, value);
    }
    if (state?.headerResize) {
        // Observe incrementally: re-observing an already observed header from this function's own
        // ResizeObserver callback schedules a fresh initial notification and loops forever.
        const current = new Set(canvas.querySelectorAll('[data-flare-dock-header]'));
        for (const header of state.observedHeaders) {
            if (current.has(header)) continue;
            state.headerResize.unobserve(header);
            state.observedHeaders.delete(header);
        }
        for (const header of current) {
            if (state.observedHeaders.has(header)) continue;
            state.headerResize.observe(header);
            state.observedHeaders.add(header);
        }
    }
}

// Layout lengths are resolved by the browser, not by C#: the tokens may be var() aliases or rem, and
// only the cascade knows their pixels. Two probes read the effective gutter and group minimum.
function measureTokens(canvas) {
    const gutter = document.createElement('div');
    gutter.style.cssText = 'position:absolute;visibility:hidden;pointer-events:none;block-size:0;' +
        'inline-size:var(--flare-dock-gutter, var(--flare-splitter-gutter-size, 12px));';
    const groupMin = document.createElement('div');
    groupMin.style.cssText = 'position:absolute;visibility:hidden;pointer-events:none;inline-size:0;' +
        'block-size:var(--flare-dock-group-min, 96px);';
    canvas.append(gutter, groupMin);
    const width = gutter.getBoundingClientRect().width;
    const height = groupMin.getBoundingClientRect().height;
    gutter.remove();
    groupMin.remove();
    return { gutter: width > 0 ? width : 12, groupMin: height > 0 ? height : 96 };
}

function setFocusedGroup(canvas, state, key) {
    if (state.focusedGroup === key) return;
    state.focusedGroup = key;
    for (const element of canvas.querySelectorAll('[data-flare-dock-group]')) {
        if (key !== null && element.dataset.flareDockGroup === key)
            element.setAttribute('data-flare-dock-focused', '');
        else
            element.removeAttribute('data-flare-dock-focused');
    }
}

function groupFocusTarget(canvas, event) {
    const active = event.type === 'focusin' ? event.target : event.relatedTarget;
    if (!(active instanceof Element) || !canvas.contains(active)) return null;
    return active.closest('[data-flare-dock-group]')?.dataset.flareDockGroup ?? null;
}

export function register(canvas, callback) {
    unregister(canvas);
    if (!canvas || !callback) return;
    const state = { resize: null, keyboard: null, middle: null, middleUp: null, middleTab: null, focus: null, direction: [], outside: null,
        headerResize: null, headerStyle: null, headerStyleSignature: '', tabFit: null, focusedGroup: null,
        observedHeaders: new Set() };
    const syncTabFit = () => {
        if (canvas.hasAttribute('data-flare-dock-adaptive-tabs')) {
            state.tabFit ??= observeTabFit(canvas);
        } else if (state.tabFit) {
            state.tabFit.dispose();
            state.tabFit = null;
        }
    };
    syncTabFit();
    let last = null;
    const report = () => {
        const width = canvas.clientWidth;
        const height = canvas.clientHeight;
        const rtl = getComputedStyle(canvas).direction === 'rtl';
        const tokens = measureTokens(canvas);
        const gutter = Math.max(1, Math.round(tokens.gutter));
        const groupMin = Math.max(1, Math.round(tokens.groupMin));
        syncHeaders(canvas, state);
        state.tabFit?.refresh();
        if (last && last.width === width && last.height === height && last.rtl === rtl &&
            last.gutter === gutter && last.groupMin === groupMin) return;
        last = { width, height, rtl, gutter, groupMin };
        callback.invokeMethodAsync('UpdateDockViewport', width, height, rtl, gutter, groupMin).catch(() => {});
    };
    state.resize = new ResizeObserver(report);
    state.resize.observe(canvas);
    // Blazor owns the canvas style attribute; a re-render replaces it and drops the measured header
    // variables. Measure again after such a change; the guard in syncHeaders prevents a write loop.
    if (typeof ResizeObserver !== 'undefined') {
        state.headerResize = new ResizeObserver(() => syncHeaders(canvas, state));
    }
    if (typeof MutationObserver !== 'undefined') {
        // A splitter drag writes its live preview variable on the canvas style on every pointer move.
        // Measuring every header for those writes turned the drag into a layout-thrash; only a change
        // outside the preview variables (a Blazor re-render replacing the style, a header measurement)
        // needs the header sync.
        state.headerStyleSignature = headerStyleSignature(canvas);
        state.headerStyle = new MutationObserver(records => {
            const adaptive = records.some(record => record.attributeName === 'data-flare-dock-adaptive-tabs');
            if (adaptive) syncTabFit();
            const signature = headerStyleSignature(canvas);
            if (!adaptive && signature === state.headerStyleSignature) return;
            state.headerStyleSignature = signature;
            syncHeaders(canvas, state);
        });
        state.headerStyle.observe(canvas, {
            attributes: true, attributeFilter: ['style', 'data-flare-dock-adaptive-tabs']
        });
    }
    // A direction change does not resize the canvas, so the ResizeObserver never sees it. Watch every
    // ancestor that can carry dir/class/style, including the document, for a live theme or locale flip.
    // The canvas itself is watched for dir/class only: its style carries the splitter preview, and a
    // pointer move must not turn into an interop call.
    if (typeof MutationObserver !== 'undefined') {
        const watch = (element, filter) => {
            if (!element) return;
            const observer = new MutationObserver(report);
            observer.observe(element, { attributes: true, attributeFilter: filter });
            state.direction.push(observer);
        };
        watch(canvas, ['dir', 'class']);
        for (let element = canvas.parentElement; element; element = element.parentElement)
            watch(element, ['dir', 'class', 'style']);
    }
    state.keyboard = event => {
        const tab = event.target.closest?.(tabSelector);
        if (event.defaultPrevented || !tab) return;
        if (tab.getAttribute('aria-haspopup') === 'menu' &&
            (event.key === 'ContextMenu' || (event.key === 'F10' && event.shiftKey))) {
            event.preventDefault();
            const rect = tab.getBoundingClientRect();
            const clientX = getComputedStyle(tab).direction === 'rtl' ? rect.right : rect.left;
            tab.dispatchEvent(new MouseEvent('contextmenu', {
                bubbles: true, cancelable: true, button: 2, clientX, clientY: rect.bottom
            }));
            return;
        }
        if (['ArrowLeft', 'ArrowRight', 'Home', 'End'].includes(event.key)) event.preventDefault();
    };
    canvas.addEventListener('keydown', state.keyboard);
    // A middle click closes the tab under the press; remember that tab so a release over another
    // tab (or a press that started outside the dock) is not delivered to Blazor as a close.
    // Suppressing the press default stops the browser's autoscroll and middle-click paste; the
    // capture listeners run before Blazor's delegated document handlers.
    state.middle = event => {
        if (event.button !== 1) return;
        const tab = event.target.closest?.(tabSelector);
        state.middleTab = tab && canvas.contains(tab) ? tab : null;
        if (state.middleTab) event.preventDefault();
    };
    document.addEventListener('mousedown', state.middle, true);
    state.middleUp = event => {
        if (event.button !== 1) return;
        const tab = event.target.closest?.(tabSelector);
        if (tab && tab !== state.middleTab) event.stopPropagation();
        state.middleTab = null;
    };
    canvas.addEventListener('mouseup', state.middleUp, true);
    state.groupFocus = event => setFocusedGroup(canvas, state, groupFocusTarget(canvas, event));
    canvas.addEventListener('focusin', state.groupFocus);
    canvas.addEventListener('focusout', state.groupFocus);
    const initialFocus = document.activeElement;
    if (initialFocus instanceof Element && canvas.contains(initialFocus)) {
        const initialGroup = initialFocus.closest('[data-flare-dock-group]');
        setFocusedGroup(canvas, state, initialGroup?.dataset.flareDockGroup ?? null);
    }
    // A pointer elsewhere dismisses the tab actions without another round trip to the trigger.
    state.outside = event => {
        if (!canvas.querySelector('[data-flare-dock-actions]')) return;
        const target = event.target;
        if (!(target instanceof Element)) return;
        if (target.closest('[data-flare-dock-actions], [data-flare-dock-actions-toggle]')) return;
        callback.invokeMethodAsync('CloseDockActions').catch(() => {});
    };
    document.addEventListener('pointerdown', state.outside, true);
    syncHeaders(canvas, state);
    workspaces.set(canvas, state);
}

export function unregister(canvas) {
    const state = canvas && workspaces.get(canvas);
    if (!state) return;
    state.resize.disconnect();
    state.headerResize?.disconnect();
    state.headerStyle?.disconnect();
    state.tabFit?.dispose();
    for (const observer of state.direction) observer.disconnect();
    document.removeEventListener('pointerdown', state.outside, true);
    canvas.removeEventListener('keydown', state.keyboard);
    document.removeEventListener('mousedown', state.middle, true);
    canvas.removeEventListener('mouseup', state.middleUp, true);
    canvas.removeEventListener('focusin', state.groupFocus);
    canvas.removeEventListener('focusout', state.groupFocus);
    for (const element of canvas.querySelectorAll('[data-flare-dock-focused]'))
        element.removeAttribute('data-flare-dock-focused');
    workspaces.delete(canvas);
}

export function clearResize(canvas, property) {
    canvas?.style.removeProperty(property);
}

export function focusTab(canvas, id) {
    const tab = document.getElementById(id);
    if (!tab || !canvas?.contains(tab)) return;
    for (const entry of tab.closest('[role="tablist"]').querySelectorAll('[role="tab"]'))
        entry.tabIndex = entry === tab ? 0 : -1;
    tab.focus();
    revealTab(tab);
}

// Arrow-key focus lands on a tab by id, so the browser's own scroll-into-view cannot be relied on:
// the tab may have been laid out when it was outside the strip's scroll window. Move only the strip,
// and move it to the whole item so the tab's own action (its close button) comes along.
function revealTab(tab) {
    const bar = tab.closest('[role="tablist"]');
    if (!bar) return;
    const target = tab.parentElement?.parentElement === bar ? tab.parentElement : tab;
    const box = bar.getBoundingClientRect(), item = target.getBoundingClientRect();
    const horizontal = item.left < box.left ? item.left - box.left : item.right > box.right ? item.right - box.right : 0;
    if (horizontal) bar.scrollBy({ left: horizontal, behavior: 'auto' });
}

export function focusActions(canvas) {
    const first = canvas?.querySelector('[data-flare-dock-actions] button');
    if (first) first.focus();
}

export function focusElement(canvas, id) {
    const element = document.getElementById(id);
    if (element && canvas?.contains(element)) element.focus();
}

export function captureFocus(canvas) {
    const state = workspaces.get(canvas);
    if (!state) return;
    state.focus = null;
    const target = document.activeElement;
    if (!canvas.contains(target) || !target.closest('[data-flare-dock-pane]')) return;
    const selection = target.isContentEditable ? window.getSelection() : null;
    state.focus = {
        target,
        start: target.selectionStart,
        end: target.selectionEnd,
        direction: target.selectionDirection,
        scrollTop: target.scrollTop,
        scrollLeft: target.scrollLeft,
        anchor: target.contains(selection?.anchorNode) ? selection.anchorNode : null,
        anchorOffset: selection?.anchorOffset,
        focus: selection?.focusNode,
        focusOffset: selection?.focusOffset
    };
}

export function restoreFocus(canvas, fallbackId) {
    const state = workspaces.get(canvas);
    if (!state) return;
    const saved = state.focus;
    state.focus = null;
    if (saved && canvas.contains(saved.target) && !saved.target.closest('[hidden], [inert]')) {
        const { target, start, end, direction, scrollTop, scrollLeft, anchor, anchorOffset, focus, focusOffset } = saved;
        target.focus({ preventScroll: true });
        if (typeof start === 'number') target.setSelectionRange(start, end, direction);
        if (anchor && target.contains(anchor) && target.contains(focus)) {
            const anchorLength = anchor.nodeType === Node.TEXT_NODE ? anchor.length : anchor.childNodes.length;
            const focusLength = focus.nodeType === Node.TEXT_NODE ? focus.length : focus.childNodes.length;
            window.getSelection().setBaseAndExtent(anchor, Math.min(anchorOffset, anchorLength),
                focus, Math.min(focusOffset, focusLength));
        }
        target.scrollTop = scrollTop;
        target.scrollLeft = scrollLeft;
        return;
    }

    const fallback = fallbackId && document.getElementById(fallbackId);
    if (fallback && canvas.contains(fallback)) {
        if (fallback.matches('[role="tab"]')) focusTab(canvas, fallbackId);
        else fallback.focus();
    }
}
