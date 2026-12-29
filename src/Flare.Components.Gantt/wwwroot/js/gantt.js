// Flare Gantt: what the timeline cannot know from .NET alone - how wide it is on screen, which part of it is in
// view, where the pointer is, and the gestures on its bars. The row-header column is resized by a FlareSplitter.

import { startDrag } from '../../Flare.Components/js/flare-drag.js';

export function attach(root, dotnet, virtualize, endless) {
    const scroll = root.querySelector('.flare-gantt__scroll');
    const corner = root.querySelector('.flare-gantt__corner');
    const header = root.querySelector('.flare-gantt__header');

    // Resizable panes: the outer box holds a non-scrolling header and one scrollport per panel, so every
    // horizontal scroll is mirrored across the header and all panel scrollports, and the axis width is that
    // of a panel rather than the outer box.
    const isSplit = () => root.classList.contains('flare-gantt--panels');
    const panelScrolls = () => root.querySelectorAll('.flare-gantt__panel-scroll');
    const activeScroll = () => isSplit() ? (root.querySelector('.flare-gantt__panel-scroll') ?? header ?? scroll) : scroll;
    // The header reserves the panel's vertical scrollbar width on its right, so the scale and the rows end at
    // the same place at every horizontal scroll position.
    const alignHeader = () => {
        if (!isSplit() || !header) return;
        const first = root.querySelector('.flare-gantt__panel-scroll');
        if (!first) return;
        const bar = Math.max(0, first.offsetWidth - first.clientWidth);
        const padding = bar ? bar + 'px' : '';
        if (header.style.paddingRight !== padding) header.style.paddingRight = padding;
    };
    let syncedLeft = 0;
    const syncHorizontal = source => {
        if (!isSplit()) return;
        alignHeader();
        let x = source.scrollLeft;
        if (source === header) {
            // The header's right padding lets it reach the panes' maximum; a wheel over the header itself cannot
            // carry the panes further than their own scroll range.
            const first = root.querySelector('.flare-gantt__panel-scroll');
            const limit = first ? Math.max(0, first.scrollWidth - first.clientWidth) : x;
            if (x > limit) {
                x = limit;
                header.scrollLeft = limit;
            }
        }
        // A vertical scroll also fires a scroll event, and so does our own write to another scroller. Only a
        // horizontal offset that really moved is the new shared position; echoes and vertical scrolls leave it be.
        if (Math.abs(x - syncedLeft) <= 0.5) return;
        syncedLeft = x;
        if (header && header !== source && Math.abs(header.scrollLeft - x) > 0.5) header.scrollLeft = x;
        for (const el of panelScrolls()) if (el !== source && Math.abs(el.scrollLeft - x) > 0.5) el.scrollLeft = x;
    };

    const side = () => corner ? corner.getBoundingClientRect().width : 0;
    let sent = [-1, -1];
    let pending = 0;
    // .NET hears only a settled width: a menu or window animation changes it every frame, and redrawing the axis is costly.
    const send = () => {
        pending = 0;
        const active = activeScroll();
        const width = active ? active.clientWidth : scroll.clientWidth, column = side();
        if (Math.abs(width - sent[0]) < 1 && Math.abs(column - sent[1]) < 1) return;
        sent = [width, column];
        dotnet.invokeMethodAsync('Viewport', width, column).catch(() => { });
    };
    const report = () => {
        clearTimeout(pending);
        pending = setTimeout(send, 150);
    };
    const observer = new ResizeObserver(report);
    observer.observe(scroll);
    // The first measurement may land on a page layout that is not finished yet; it is repeated once it is.
    send();
    const settle = setTimeout(send, 300);
    window.addEventListener('resize', report);

    // A row drop zone covers the whole row; the unit under the pointer is lit here and resolved by .NET from the
    // last pointer position, so a chart of hundreds of rows needs one zone per row, not one per row and unit.
    const scale = root.querySelector('.flare-gantt__scale');
    let pointer = null;
    let frame = 0;
    const unitAt = x => [...root.querySelectorAll('.flare-gantt__scale-row:not(.flare-gantt__scale-row--major) > .flare-gantt__tick')]
        .find(t => x >= t.offsetLeft && x < t.offsetLeft + t.offsetWidth);
    const light = () => {
        frame = 0;
        const zone = root.querySelector('.flare-gantt__drop.flare-drop-zone--over');
        const unit = zone?.firstElementChild;
        if (!unit || !pointer || !scale) return;
        const tick = unitAt(pointer.x - scale.getBoundingClientRect().left);
        if (!tick) return;
        unit.style.left = tick.offsetLeft + 'px';
        unit.style.width = tick.offsetWidth + 'px';
    };
    const track = e => {
        pointer = { x: e.clientX, y: e.clientY };
        if (!frame && root.querySelector('.flare-drop-zone--candidate')) frame = requestAnimationFrame(light);
        // A drag that scrolled the chart left the drawn rows behind; once it is over, report where it ended.
        if (e.type === 'pointerup' && virtualize) setTimeout(() => visible(), 120);
    };
    document.addEventListener('pointermove', track, { capture: true, passive: true });
    document.addEventListener('pointerup', track, { capture: true, passive: true });

    // Alt + wheel scrolls the axis sideways; Shift + wheel and touchpads already do. In the pane layout the
    // wheel lands on a panel scrollport or the header instead of the outer box.
    const wheel = e => {
        if (isSplit() || !e.altKey || e.ctrlKey) return;
        e.preventDefault();
        scroll.scrollLeft += e.deltaY || e.deltaX;
    };
    scroll.addEventListener('wheel', wheel, { passive: false });
    const paneWheel = e => {
        if (!isSplit() || !e.altKey || e.ctrlKey) return;
        const target = e.target instanceof Element ? e.target.closest('.flare-gantt__panel-scroll, .flare-gantt__header') : null;
        if (!target || target.closest('.flare-gantt') !== root) return;
        e.preventDefault();
        target.scrollLeft += e.deltaY || e.deltaX;
        syncHorizontal(target);
    };
    root.addEventListener('wheel', paneWheel, { passive: false });

    // Virtualized panels draw only the rows near what is on screen: report, per panel body, which part of it is
    // visible - inside the chart's own scroll box, its scrolling ancestors and the window. Not while a drag is on:
    // the drag knows the drop zones it started with, and rows drawn later would not be among them.
    const clippingAncestors = () => {
        const result = [];
        for (let el = scroll.parentElement; el && el !== document.body && el !== document.documentElement; el = el.parentElement) {
            if (/(auto|scroll|hidden|clip)/.test(getComputedStyle(el).overflowY)) result.push(el);
        }
        return result;
    };
    const clipNodes = clippingAncestors();
    const clipBounds = () => {
        const box = scroll.getBoundingClientRect();
        let top = Math.max(box.top, 0), bottom = Math.min(box.bottom, innerHeight);
        for (const el of clipNodes) {
            const r = el.getBoundingClientRect();
            top = Math.max(top, r.top);
            bottom = Math.min(bottom, r.bottom);
        }
        return [top, bottom];
    };

    let windowTimer = 0;
    let target = null, retry = 0, clipObserver = null;
    const visible = () => {
        windowTimer = 0;
        if (root.querySelector('.flare-drop-zone--candidate')) return;
        const [top, bottom] = clipBounds();
        const split = isSplit();
        const ids = [], from = [], to = [];
        for (const body of root.querySelectorAll('.flare-gantt__body[data-panel]')) {
            const r = body.getBoundingClientRect();
            let bodyTop = top, bodyBottom = bottom;
            if (split) {
                // Each panel is its own vertical scrollport: only what is inside both the chart and the pane counts.
                const viewport = body.closest('.flare-gantt__panel-scroll');
                if (viewport) {
                    const v = viewport.getBoundingClientRect();
                    bodyTop = Math.max(bodyTop, v.top);
                    bodyBottom = Math.min(bodyBottom, v.bottom);
                }
            }
            ids.push(body.dataset.panel);
            from.push(bodyTop - r.top);
            to.push(bodyBottom - r.top);
        }
        if (virtualize && ids.length) dotnet.invokeMethodAsync('Visible', ids, from, to).catch(() => { });
        // The visible part of the time area: columns far from it are not drawn, and an endless axis grows near its edges.
        const active = activeScroll();
        dotnet.invokeMethodAsync('Horizontal', active ? active.scrollLeft : 0, Math.max(0, (active ? active.clientWidth : 0) - side())).catch(() => { });
    };
    const onScroll = () => { if (!windowTimer) windowTimer = setTimeout(visible, 60); };
    if (virtualize || endless) {
        scroll.addEventListener('scroll', onScroll, { passive: true });
        // Scroll events do not bubble, so a scrolling ancestor outside the chart is heard in the capture phase.
        document.addEventListener('scroll', onScroll, { capture: true, passive: true });
        window.addEventListener('resize', onScroll);
        clipObserver = new ResizeObserver(onScroll);
        for (const el of clipNodes) clipObserver.observe(el);
        visible();
    }
    // A panel scrollport can start or stop showing a vertical scrollbar, change height with a separator drag, or
    // appear later; watch each one for size changes and keep the horizontal scroll in step with the rest.
    let panelObserver = null;
    const observedPanels = new WeakSet();
    const observePanels = () => {
        if (!panelObserver) return;
        for (const el of panelScrolls()) {
            if (observedPanels.has(el)) continue;
            observedPanels.add(el);
            panelObserver.observe(el);
        }
    };
    if (typeof ResizeObserver !== 'undefined') {
        panelObserver = new ResizeObserver(() => {
            report();
            if (virtualize || endless) onScroll();
        });
        observePanels();
    }
    const onAnyScroll = e => {
        if (!isSplit()) return;
        const target = e.target;
        if (!(target instanceof Element)) return;
        if (target === header || target.classList.contains('flare-gantt__panel-scroll')) {
            syncHorizontal(target);
            if (virtualize || endless) onScroll();
        }
    };
    root.addEventListener('scroll', onAnyScroll, { capture: true, passive: true });
    let panelsObserver = null;
    if (typeof MutationObserver !== 'undefined') {
        const container = root.querySelector('.flare-gantt__panels');
        if (container) {
            panelsObserver = new MutationObserver(() => {
                if (!isSplit()) return;
                observePanels();
                alignHeader();
                const x = (header ?? scroll).scrollLeft;
                syncedLeft = x;
                for (const el of panelScrolls()) if (Math.abs(el.scrollLeft - x) > 0.5) el.scrollLeft = x;
                if (virtualize || endless) onScroll();
            });
            panelsObserver.observe(container, { childList: true });
        }
    }

    // Bars move, resize and link through the one gesture every Flare drag uses (flare-drag.js): the browser
    // draws the preview and .NET hears once, when the gesture ends - not on every pointer move.
    const BAR = '.flare-gantt__bar[data-key]';
    let gesture = null;
    const unitWidth = () => parseFloat(root.dataset.unit) || 1;
    const resetGesture = g => {
        g.bar.classList.remove('flare-gantt__bar--preview');
        // Only when nothing has redrawn the slot since the last preview frame: by the time .NET answers, Blazor may
        // already have written the bar's new place, and writing the old geometry back would move it home again.
        if (g.slot.getAttribute('style') === g.shown) {
            g.slot.style.transform = '';
            g.slot.style.left = g.left;
            g.slot.style.width = g.width;
        }
        g.draft?.remove();
    };
    const svgPoint = (svg, x, y) => {
        const r = svg.getBoundingClientRect();
        return [x - r.left, y - r.top];
    };
    const offGesture = startDrag(root, {
        threshold: 4,
        touchAction: null,
        filter(e) {
            const bar = e.target instanceof Element ? e.target.closest(BAR) : null;
            if (!bar || bar.closest('.flare-gantt') !== root) return false;
            if (e.target.closest('input,textarea,select,[contenteditable="true"],[data-gantt-no-drag]')) return false;
            if (bar.classList.contains('flare-gantt__bar--summary') || bar.classList.contains('flare-gantt__bar--suggested')) return false;
            return bar.closest('.flare-gantt__body')?.dataset.editable === 'true';
        },
        onStart(e) {
            const bar = e.target.closest(BAR);
            const slot = bar.closest('.flare-gantt__bar-slot') ?? bar;
            const body = bar.closest('.flare-gantt__body');
            const action = e.target.closest('.flare-gantt__link-handle') ? 'Link'
                : e.target.closest('.flare-gantt__handle--start') ? 'ResizeStart'
                : e.target.closest('.flare-gantt__handle--end') ? 'ResizeEnd' : 'Move';
            gesture = {
                bar, slot, body, action, units: 0, row: null, cancelled: false,
                key: bar.dataset.key, rowEl: bar.closest('.flare-gantt__row'),
                left: slot.style.left, width: slot.style.width,
                x: parseFloat(slot.style.left) || 0, w: parseFloat(slot.style.width) || 0,
                shown: slot.getAttribute('style'),
            };
            bar.classList.add('flare-gantt__bar--preview');
            if (action === 'Link') {
                const svg = body.querySelector('.flare-gantt__links');
                const draft = document.createElementNS('http://www.w3.org/2000/svg', 'path');
                draft.setAttribute('class', 'flare-gantt__link flare-gantt__link--draft');
                svg.appendChild(draft);
                const b = bar.getBoundingClientRect();
                gesture.svg = svg;
                gesture.draft = draft;
                gesture.from = svgPoint(svg, b.right, b.top + b.height / 2);
            }
        },
        onMove(dx, dy, e) {
            const g = gesture;
            if (!g || g.cancelled) return;
            if (g.action === 'Link') {
                const [x, y] = svgPoint(g.svg, e.clientX, e.clientY);
                g.draft.setAttribute('d', `M ${g.from[0]} ${g.from[1]} L ${x} ${y}`);
                return;
            }
            const unit = unitWidth();
            g.units = Math.round(dx / unit);
            const shift = g.units * unit;
            if (g.action === 'Move') {
                let rowShift = 0;
                g.row = null;
                if (g.body.dataset.rowChange === 'true') {
                    const over = document.elementFromPoint(e.clientX, e.clientY)?.closest('.flare-gantt__row');
                    if (over && over.closest('.flare-gantt__body') === g.body && over !== g.rowEl) {
                        g.row = over.dataset.row;
                        rowShift = over.getBoundingClientRect().top - g.rowEl.getBoundingClientRect().top;
                    }
                }
                g.slot.style.transform = `translate(${shift}px, ${rowShift}px)`;
            } else if (g.action === 'ResizeStart') {
                const cut = Math.min(shift, g.w - 2);
                g.slot.style.left = (g.x + cut) + 'px';
                g.slot.style.width = (g.w - cut) + 'px';
            } else {
                g.slot.style.width = Math.max(2, g.w + shift) + 'px';
            }
            g.shown = g.slot.getAttribute('style');
        },
        onEnd(e) {
            const g = gesture;
            gesture = null;
            if (!g) return;
            if (g.cancelled) { resetGesture(g); return; }
            const panel = g.body.dataset.panel;
            let call = null;
            if (g.action === 'Link') {
                const target = document.elementFromPoint(e.clientX, e.clientY)?.closest(BAR);
                if (target && target !== g.bar && target.closest('.flare-gantt__body') === g.body)
                    call = dotnet.invokeMethodAsync('LinkDragged', panel, g.key, target.dataset.key);
            } else if (g.units !== 0 || g.row) {
                call = dotnet.invokeMethodAsync('BarDragged', panel, g.key, g.action, g.units, g.row);
            }
            // The preview stays until .NET has answered, so the bar does not jump back before its new place is drawn.
            if (call) call.catch(() => { }).finally(() => resetGesture(g));
            else resetGesture(g);
        },
        onCancel() {
            const g = gesture;
            gesture = null;
            if (g) resetGesture(g);
        },
    });
    // Escape abandons a gesture; Ctrl+arrows on a bar move it, so they must not also scroll the page.
    const onKey = e => {
        if (e.key === 'Escape' && gesture) { gesture.cancelled = true; resetGesture(gesture); return; }
        if (e.ctrlKey && !e.altKey && !e.metaKey && !e.isComposing && e.key.startsWith('Arrow') && e.target instanceof Element) {
            const bar = e.target.closest(BAR);
            if (bar && (!bar.hasAttribute('data-gantt-own-interaction') || e.target.matches('[data-flare-edit-keys]'))) e.preventDefault();
        }
    };
    root.addEventListener('keydown', onKey);


    return {
        // While the panels are still drawing, the axis is narrow and the browser clamps the scroll; it is repeated once the width is ready.
        // The retry aims at the same moment: a shift from growth on the left in between moves the target with it.
        scrollTo(x) {
            target = Math.max(0, x);
            const active = activeScroll();
            if (active) {
                active.scrollLeft = target;
                if (isSplit()) {
                    syncedLeft = active.scrollLeft;
                    syncHorizontal(active);
                }
            }
            clearTimeout(retry);
            retry = setTimeout(() => {
                const current = activeScroll();
                if (target !== null && current && Math.abs(current.scrollLeft - target) > 1) {
                    current.scrollLeft = target;
                    if (isSplit()) {
                        syncedLeft = current.scrollLeft;
                        syncHorizontal(current);
                    }
                }
                target = null;
                if (virtualize || endless) visible();
            }, 300);
            if (virtualize || endless) visible();
        },
        // The axis grew on the left: keep the same moment under the eye, and tell .NET at once where the view is now.
        shift(px) {
            const active = activeScroll();
            if (active) {
                active.scrollLeft += px;
                if (isSplit()) {
                    syncedLeft = active.scrollLeft;
                    syncHorizontal(active);
                }
            }
            if (target !== null) target += px;
            if (virtualize || endless) visible();
        },
        // Combined height of the panels in the resizable pane layout, in pixels.
        panelsHeight() {
            let total = 0;
            for (const panel of root.querySelectorAll('.flare-gantt__panel')) total += panel.getBoundingClientRect().height;
            return total;
        },
        // Where the pointer was last seen, in pixels from the start of the time area; null before any movement.
        pointerX() { return pointer && scale ? pointer.x - scale.getBoundingClientRect().left : null; },
        // Moves the keyboard focus to a bar, after it moved into another row and was drawn there anew.
        focusItem(key) {
            root.querySelector(`.flare-gantt__bar[data-key="${CSS.escape(key)}"]`)?.focus();
        },
        dispose() {
            offGesture();
            root.removeEventListener('keydown', onKey);
            clearTimeout(windowTimer);
            clearTimeout(retry);
            scroll.removeEventListener('wheel', wheel);
            root.removeEventListener('wheel', paneWheel);
            root.removeEventListener('scroll', onAnyScroll, { capture: true });
            panelObserver?.disconnect();
            panelsObserver?.disconnect();
            scroll.removeEventListener('scroll', onScroll);
            document.removeEventListener('scroll', onScroll, { capture: true });
            window.removeEventListener('resize', onScroll);
            clipObserver?.disconnect();
            document.removeEventListener('pointermove', track, { capture: true });
            document.removeEventListener('pointerup', track, { capture: true });
            cancelAnimationFrame(frame);
            observer.disconnect();
            clearTimeout(settle);
            clearTimeout(pending);
            window.removeEventListener('resize', report);
        }
    };
}
