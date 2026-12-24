// Flare.Components JS interop bundle.
// Consolidates the small per-component helpers (OTP, clipboard, infinite-scroll,
// data-grid resize, file download) into one module.
//
// These were `window.*` globals until 0.23.0, which made this the one file a host application had to
// add to its index.html by hand. Forgetting it was silent: the components compiled, rendered, and then
// threw a JSException the first time one of them reached for JS - a frozen DataGrid column, a lazy
// block, a table of contents, an OTP field, a download. Now the services import it like every other
// Flare module, so it loads on first use and cannot be left out. The exported names are unchanged, so
// the dotted call strings in the services still resolve.

import { all, listen, registry, scrollParent } from './flare-dom.js';
import { startDrag } from './flare-drag.js';
export { flareTimeColumns } from './flare-time-columns.js';

export const flareOtp = {
    focus: function (el) {
        if (el) { el.focus(); el.select(); }
    },
    getClipboardText: async function () {
        try { return await navigator.clipboard.readText(); } catch { return ''; }
    }
};

// A real click on the element, so a link keeps the browser's own navigation (target, rel, download).
// Keyboard activation of a menu item cannot reproduce that from C#: NavigationManager has no target.
export const flareDom = {
    click: function (el) { if (el) el.click(); }
};

// Focus is done natively from C# via ElementReference.FocusAsync; only the
// operations with no built-in Blazor equivalent live here.
export const flareField = {
    select: function (el) { if (el && el.select) el.select(); },
    blur: function (el) { if (el && el.blur) el.blur(); },
    selectRange: function (el, start, end) {
        if (el && el.setSelectionRange) {
            try {
                if (document.activeElement !== el) el.focus();
                el.setSelectionRange(start, end);
            } catch (_) { }
        }
    },
    // The caret/selection of a text control as [start, end), or null when it is not one. Read before a
    // masked field rewrites its value so the caret can be restored on the segment being edited.
    selection: function (el) {
        if (el && typeof el.selectionStart === 'number') {
            return [el.selectionStart, el.selectionEnd];
        }
        return null;
    },
    // Writes value to the control when the DOM differs from it and puts the caret at [start, end) while the
    // control has focus. Blazor skips the DOM write when the rendered text is unchanged, so a masked field
    // that rewrites its value on input (e.g. deleting a separator) uses this to keep the DOM in step with
    // the component. Focus is never moved: the call is deferred and may land after the user left the field.
    setValueAndCaret: function (el, value, start, end) {
        if (!el) return;
        try {
            if (el.value !== value) el.value = value;
            if (document.activeElement === el && typeof el.setSelectionRange === 'function') {
                el.setSelectionRange(start, end);
            }
        } catch (_) { }
    }
};

export const FlareClipboardFallback = {
    async tryCopyHtml(text, html) {
        if (!navigator.clipboard?.write || typeof ClipboardItem !== 'function') return false;
        try {
            await navigator.clipboard.write([new ClipboardItem({
                'text/plain': new Blob([text], { type: 'text/plain' }),
                'text/html': new Blob([html], { type: 'text/html' }),
            })]);
            return true;
        } catch (_) {
            return false;
        }
    },
    copy: function (text) {
        var ta = document.createElement('textarea');
        ta.value = text;
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.focus();
        ta.select();
        try { document.execCommand('copy'); } catch (_) { }
        document.body.removeChild(ta);
    }
};

export const FlareInfiniteScroll = (() => {
    const observers = registry();
    return {
        init(sentinel, dotNetRef, rootMargin) {
            if (!sentinel) return;
            const obs = new IntersectionObserver(entries => {
                if (entries[0].isIntersecting) {
                    dotNetRef.invokeMethodAsync('TriggerLoad').catch(() => { });
                }
            }, { threshold: 0.1, rootMargin: rootMargin || '0px' });
            obs.observe(sentinel);
            observers.keep(sentinel, () => obs.disconnect());
        },
        dispose(sentinel) {
            observers.drop(sentinel);
        }
    };
})();

export const FlareLazy = (() => {
    const observers = registry();
    return {
        init(el, dotNetRef, rootMargin, once, rootSelector) {
            if (!el) return;
            // A rootSelector watches the nearest matching scroll ancestor instead of the viewport,
            // so deferral also works for content inside an overflow:auto panel.
            const root = rootSelector ? el.closest(rootSelector) : null;
            const obs = new IntersectionObserver(entries => {
                const visible = entries[entries.length - 1].isIntersecting;
                dotNetRef.invokeMethodAsync('OnVisibilityChanged', visible).catch(() => { });
                // In "once" mode we only ever reveal, so stop observing after the first hit.
                if (visible && once) observers.drop(el);
            }, { root, rootMargin: rootMargin || '0px' });
            obs.observe(el);
            observers.keep(el, () => obs.disconnect());
        },
        dispose(el) {
            observers.drop(el);
        }
    };
})();

export const FlareDataGrid = {
    initResize(thEl, dotNetRef) {
        const handle = thEl.querySelector('.flare-datagrid__resize-handle');
        if (!handle) return;
        // The key travels with the header cell so the grid can persist the width it ends up with.
        // It is read at report time: Blazor reuses header cells when columns are reordered or hidden.
        const notify = width => {
            const columnKey = thEl.dataset.flareColumnKey || '';
            if (!dotNetRef || !columnKey || !(width > 0)) return;
            try { dotNetRef.invokeMethodAsync('OnColumnResized', columnKey, Math.round(width)).catch(() => { }); }
            catch (_) { }
        };
        // Focusable separator: the range the pointer drags by is also what the keyboard reports.
        const reflect = width => {
            // A grid in a hidden pane has no layout yet; reporting 0 would contradict the 40px floor.
            if (!width) return;
            const tableEl = thEl.closest('table');
            const max = Math.max(40, Math.round(Math.max(width, tableEl?.offsetWidth || 0)));
            handle.setAttribute('aria-valuemin', '40');
            handle.setAttribute('aria-valuemax', String(max));
            handle.setAttribute('aria-valuenow', String(Math.round(width)));
            handle.setAttribute('aria-valuetext', Math.round(width) + 'px');
        };
        if (!handle.dataset.flareResize) {
            handle.dataset.flareResize = '1'; // idempotent: attach once

            // The header cell is also a column-reorder drag item. A press on the resize handle is a
            // width gesture only, so stop it before the grid's drag context on the root sees it.
            handle.addEventListener('pointerdown', e => e.stopPropagation());

            let startW = 0;
            let startTableW = 0;
            let lastW = 0;
            let table = null;
            let exact = false;
            startDrag(handle, {
                cursor: 'col-resize',
                onStart() {
                    startW = thEl.offsetWidth;
                    lastW = startW;
                    table = thEl.closest('table');
                    startTableW = table.offsetWidth;
                    exact = table.classList.contains('flare-datagrid__table--widths-exact');
                },
                onMove(dx) {
                    const width = Math.max(40, startW + dx);
                    lastW = width;
                    thEl.style.width = width + 'px';
                    // An exact-width table is as wide as the sum of its columns; the drag has to move the
                    // table too, or the spare width returns to the columns and the column cannot shrink.
                    if (exact) table.style.width = startTableW + width - startW + 'px';
                    FlareDataGrid.updateFrozenOffsets(table);   // sticky offsets stay right during the drag
                    reflect(width);
                },
                onEnd() {
                    // A press that never moved is not a resize; a real drag is reported once it ends.
                    if (lastW !== startW) notify(lastW);
                },
            });

            // ArrowLeft/ArrowRight give the pointer gesture a keyboard twin. The event stops here: the
            // grid's own arrow navigation must not act on a key pressed on the resize handle. Shift
            // narrows the step to one pixel for fine sizing.
            handle.addEventListener('keydown', e => {
                if (e.key !== 'ArrowLeft' && e.key !== 'ArrowRight') return;
                e.preventDefault();
                e.stopPropagation();
                const tableEl = thEl.closest('table');
                const startWidth = thEl.offsetWidth;
                const startTableWidth = tableEl?.offsetWidth || 0;
                const step = e.shiftKey ? 1 : 8;
                const width = Math.max(40, startWidth + (e.key === 'ArrowRight' ? step : -step));
                thEl.style.width = width + 'px';
                if (tableEl?.classList.contains('flare-datagrid__table--widths-exact')) {
                    tableEl.style.width = startTableWidth + width - startWidth + 'px';
                }
                FlareDataGrid.updateFrozenOffsets(tableEl);
                reflect(width);
                notify(width);
            });

            // Double-click clears the saved width and returns the column to its declared width. The key
            // is read at call time, like notify: Blazor reuses the header cell when columns move.
            handle.addEventListener('dblclick', e => {
                e.preventDefault();
                e.stopPropagation();
                const columnKey = thEl.dataset.flareColumnKey || '';
                if (!dotNetRef || !columnKey) return;
                try { dotNetRef.invokeMethodAsync('ResetColumnWidth', columnKey).catch(() => { }); }
                catch (_) { }
            });
        }
        reflect(thEl.offsetWidth);
    },
    initAllResizeHandles(tableEl, dotNetRef) {
        tableEl?.querySelectorAll('th').forEach(th => FlareDataGrid.initResize(th, dotNetRef));
    },
    initShortcuts(table, dotNetRef) {
        if (!table || table.dataset.flareGridShortcutsReady) return;
        table.dataset.flareGridShortcutsReady = '1';
        table.addEventListener('keydown', e => {
            if (!e.ctrlKey || e.altKey || e.metaKey || e.isComposing || !e.cancelable || e.defaultPrevented) return;
            const mode = table.dataset.flareGridShortcuts;
            if (!mode) return;
            const target = e.target;
            if (target.isContentEditable || (target !== table &&
                (!target.matches('td[role="gridcell"]') || target.closest('table') !== table))) return;

            const selectAll = e.code === 'KeyA' && !e.shiftKey && (mode === 'cells' || mode === 'rows');
            const range = table.hasAttribute('data-flare-grid-range') &&
                (e.code === 'KeyC' || (e.code === 'KeyV' && !e.shiftKey));
            if (!selectAll && !range) return;

            e.preventDefault();
            dotNetRef.invokeMethodAsync('OnGridShortcut', e.code, e.shiftKey).catch(() => { });
        });
    },
    // Cumulative sticky offsets for left-frozen columns: each frozen cell's `left` is
    // the summed width of the frozen cells before it in its row (so multiple frozen
    // columns stack correctly instead of all pinning at 0).
    updateFrozenOffsets(tableEl) {
        if (!tableEl) return;
        tableEl.querySelectorAll('tr').forEach(row => {
            let left = 0;
            row.querySelectorAll('.flare-datagrid__th--frozen, .flare-datagrid__td--frozen').forEach(cell => {
                cell.style.left = left + 'px';
                left += cell.getBoundingClientRect().width;
            });
            // Right-frozen columns stack from the right edge inward (process right-to-left).
            let right = 0;
            const rightCells = row.querySelectorAll('.flare-datagrid__th--frozen-right, .flare-datagrid__td--frozen-right');
            for (let i = rightCells.length - 1; i >= 0; i--) {
                rightCells[i].style.right = right + 'px';
                right += rightCells[i].getBoundingClientRect().width;
            }
        });
    },
    // Alt+wheel is a horizontal gesture for the grid body. The wheel is claimed only while the
    // container can actually move that way - at either edge, without horizontal overflow, or without
    // Alt the browser keeps it. A Chromium Alt+wheel arrives as a horizontal delta on some systems,
    // so either axis is accepted once Alt names the gesture.
    initHorizontalWheel(wrapperEl) {
        if (!wrapperEl || wrapperEl.dataset.flareAltWheel) return;
        wrapperEl.dataset.flareAltWheel = '1'; // idempotent: attach once, and Blazor never rewrites it
        wrapperEl.addEventListener('wheel', e => {
            if (!e.altKey || e.ctrlKey || e.metaKey || !e.cancelable || e.defaultPrevented) return;
            const delta = e.deltaY || e.deltaX;
            if (!delta) return;
            const extent = wrapperEl.scrollWidth - wrapperEl.clientWidth;
            if (extent <= 1) return;

            const style = getComputedStyle(wrapperEl);
            const direction = style.direction === 'rtl' ? -1 : 1;
            const offset = direction * wrapperEl.scrollLeft;
            if (delta < 0 ? offset <= 1 : offset >= extent - 1) return;

            const unit = e.deltaMode === 1 ? (parseFloat(style.lineHeight) || parseFloat(style.fontSize) || 16)
                : e.deltaMode === 2 ? wrapperEl.clientWidth : 1;
            e.preventDefault();
            wrapperEl.scrollBy({ left: direction * delta * unit, behavior: 'auto' });
        }, { passive: false });
    },
    // Infinite scroll: observe a bottom sentinel within an optional scroll-root (the grid
    // wrapper) so it fires on inner scrolling, not just page scroll.
    _infObs: registry(),
    initInfinite(sentinel, root, dotNetRef, rootMargin) {
        if (!sentinel) return;
        const obs = new IntersectionObserver(entries => {
            if (entries[0].isIntersecting) dotNetRef.invokeMethodAsync('TriggerLoad').catch(() => { });
        }, { root: root || null, threshold: 0, rootMargin: rootMargin || '160px' });
        obs.observe(sentinel);
        FlareDataGrid._infObs.keep(sentinel, () => obs.disconnect());
    },
    disposeInfinite(sentinel) {
        FlareDataGrid._infObs.drop(sentinel);
    },
    // Scroll-driven row window for the simple client-side virtual path. Unlike Blazor's Virtualize,
    // which only shifts its window after an IntersectionObserver callback round-trips through .NET,
    // this reports the visible row every frame so the window moves with the scroll delta and keeps
    // replenishing the overscan above and below.
    _virtualWindowRegistry: registry(),
    _virtualWindowStates: new Map(),
    initVirtualWindow(wrapperEl, dotNetRef, itemSize) {
        if (!wrapperEl || !dotNetRef) return;
        FlareDataGrid._virtualWindowRegistry.drop(wrapperEl);

        // Scroll anchoring would re-anchor on a shifted spacer row and feed the scroll listener back.
        const previousOverflowAnchor = wrapperEl.style.overflowAnchor;
        wrapperEl.style.overflowAnchor = 'none';

        const state = {
            itemSize: Number.isFinite(itemSize) && itemSize > 0 ? itemSize : 48,
            dotNetRef,
            raf: 0,
            disposed: false,
            inFlight: false,
            pending: false,
            pendingFirst: 0,
            pendingVisible: 0,
            pendingHeight: 0,
            lastFirst: -1,
            lastVisible: -1,
            lastHeight: 0,
            schedule: null,
        };

        const flush = () => {
            if (state.disposed || state.inFlight || !state.pending) return;
            const firstVisible = state.pendingFirst;
            const visibleCount = state.pendingVisible;
            const rowHeight = state.pendingHeight;
            state.pending = false;
            state.inFlight = true;
            let settled = false;
            const done = () => {
                if (settled) return;
                settled = true;
                state.inFlight = false;
                if (!state.disposed) flush();
            };
            try {
                const result = state.dotNetRef.invokeMethodAsync(
                    'OnVirtualWindowScroll', firstVisible, visibleCount, rowHeight);
                Promise.resolve(result).catch(() => { }).then(done);
            } catch (_) {
                done();
            }
        };

        const measure = () => {
            if (state.disposed || !wrapperEl.isConnected || wrapperEl.clientHeight <= 0) return;
            const body = wrapperEl.querySelector('table > tbody');
            if (!body) return;
            const before = body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]');
            const after = body.querySelector(':scope > tr[data-flare-virtual-spacer="after"]');
            if (!before || !after) return;

            const start = Number(before.dataset.flareWindowStart || '0');
            const total = Number(before.dataset.flareWindowTotal || '0');
            if (!Number.isFinite(start) || !Number.isFinite(total) || total <= 0) return;

            const rows = body.querySelectorAll(':scope > tr.flare-datagrid__row');
            let measured = 0;
            if (rows.length > 0) {
                let sum = 0;
                let counted = 0;
                for (let i = 0; i < rows.length; i++) {
                    const height = rows[i].getBoundingClientRect().height;
                    if (height > 0 && Number.isFinite(height)) {
                        sum += height;
                        counted++;
                    }
                }
                if (counted > 0) measured = sum / counted;
            }
            const rowHeight = measured > 0 && Number.isFinite(measured) ? measured : state.itemSize;
            if (!(rowHeight > 0) || !Number.isFinite(rowHeight)) return;

            const beforeHeight = parseFloat(before.style.height) || 0;
            const firstVisible = Math.min(
                Math.max(start + Math.max(0, Math.floor((wrapperEl.scrollTop - beforeHeight) / rowHeight)), 0),
                Math.max(0, total - 1));
            const visibleCount = Math.max(1, Math.ceil(wrapperEl.clientHeight / rowHeight) + 1);

            if (firstVisible === state.lastFirst && visibleCount === state.lastVisible
                && Math.abs(rowHeight - state.lastHeight) < 0.25) return;
            state.lastFirst = firstVisible;
            state.lastVisible = visibleCount;
            state.lastHeight = rowHeight;
            state.pendingFirst = firstVisible;
            state.pendingVisible = visibleCount;
            state.pendingHeight = rowHeight;
            state.pending = true;
            flush();
        };

        const schedule = () => {
            if (state.disposed || state.raf) return;
            state.raf = requestAnimationFrame(() => {
                state.raf = 0;
                measure();
            });
        };
        state.schedule = schedule;

        const disposers = [listen(wrapperEl, 'scroll', schedule, { passive: true })];
        let resizeObserver = null;
        if (typeof ResizeObserver === 'function') {
            resizeObserver = new ResizeObserver(schedule);
            resizeObserver.observe(wrapperEl);
        }
        let mutationObserver = null;
        if (typeof MutationObserver === 'function') {
            const table = wrapperEl.querySelector('table');
            mutationObserver = new MutationObserver(schedule);
            mutationObserver.observe(table || wrapperEl, {
                childList: true,
                subtree: true,
                attributes: true,
                attributeFilter: ['style', 'data-flare-window-start', 'data-flare-window-total'],
            });
        }

        FlareDataGrid._virtualWindowStates.set(wrapperEl, state);
        FlareDataGrid._virtualWindowRegistry.keep(wrapperEl, () => {
            state.disposed = true;
            if (state.raf) {
                cancelAnimationFrame(state.raf);
                state.raf = 0;
            }
            for (const dispose of disposers) dispose();
            resizeObserver?.disconnect();
            mutationObserver?.disconnect();
            wrapperEl.style.overflowAnchor = previousOverflowAnchor;
            FlareDataGrid._virtualWindowStates.delete(wrapperEl);
        });
        schedule();
    },
    updateVirtualWindowItemSize(wrapperEl, itemSize) {
        const state = FlareDataGrid._virtualWindowStates.get(wrapperEl);
        if (!state) return;
        if (Number.isFinite(itemSize) && itemSize > 0) state.itemSize = itemSize;
        state.schedule?.();
    },
    disposeVirtualWindow(wrapperEl) {
        FlareDataGrid._virtualWindowRegistry.drop(wrapperEl);
    }
};

export const FlareToc = (() => {
    const instances = registry();

    // Unicode-aware slug: keep letters/numbers (incl. cyrillic), collapse the rest to '-'.
    function slugify(text) {
        const s = (text || '')
            .toLowerCase()
            .trim()
            .replace(/[^\p{L}\p{N}\s-]/gu, '')
            .replace(/[\s-]+/g, '-')
            .replace(/^-+|-+$/g, '');
        return s || 'section';
    }

    // Visible text of a heading, excluding any FlareText "#" deep-link appended to it.
    function headingText(el) {
        const clone = el.cloneNode(true);
        clone.querySelectorAll('.flare-text__anchor').forEach(a => a.remove());
        return (clone.textContent || '').trim();
    }

    function collect(root, headingSelector) {
        const used = new Set();
        return Array.from(root.querySelectorAll(headingSelector)).map(el => {
            const text = headingText(el);
            // Add an anchor (id) when one is missing, de-duplicating against ids already in use.
            if (!el.id) {
                const base = slugify(text);
                let id = base, n = 2;
                while (used.has(id) || document.getElementById(id)) { id = `${base}-${n++}`; }
                el.id = id;
            }
            used.add(el.id);
            return { el, id: el.id, text, level: parseInt(el.tagName.substring(1), 10) || 2 };
        });
    }

    return {
        init(handle, dotNetRef, rootSelector, headingSelector, scrollRootSelector) {
            // init is also the re-scan entry point (RefreshAsync and a parameter change both call it), so
            // it must first drop whatever the previous scan registered: a re-registration replaces the
            // listeners, and a scan that now finds nothing has to leave the old ones behind.
            instances.drop(handle);

            // A root the caller named but that is not in the page yet is not the whole document: report an
            // empty table of contents rather than collecting every heading the app happens to render.
            let root = document.body;
            if (rootSelector) {
                root = document.querySelector(rootSelector);
                if (!root) {
                    dotNetRef.invokeMethodAsync('SetHeadings', []).catch(() => { });
                    return;
                }
            }
            const sel = headingSelector || 'h2, h3';
            const items = collect(root, sel);
            dotNetRef.invokeMethodAsync('SetHeadings', items.map(i => ({ id: i.id, text: i.text, level: i.level }))).catch(() => { });
            if (items.length === 0) return;

            // Scroll container: explicit selector wins, else auto-detect, else the page (window).
            const scroller = (scrollRootSelector && document.querySelector(scrollRootSelector)) || scrollParent(items[0].el);
            const target = scroller || window;

            let last = [], ticking = false;
            function update() {
                ticking = false;
                // Active = every heading currently within the scroll container's visible area, so all
                // anchors on screen right now are highlighted at once.
                const box = scroller ? scroller.getBoundingClientRect() : null;
                const top = box ? box.top : 0;
                const bottom = box ? box.bottom : window.innerHeight;
                const visible = items
                    .filter(i => { const r = i.el.getBoundingClientRect(); return r.bottom > top && r.top < bottom; })
                    .map(i => i.id);
                if (visible.length !== last.length || visible.some((v, k) => v !== last[k])) {
                    last = visible;
                    dotNetRef.invokeMethodAsync('SetActive', visible).catch(() => { });
                }
            }
            function onScroll() { if (!ticking) { ticking = true; requestAnimationFrame(update); } }

            instances.keep(handle, all(
                listen(target, 'scroll', onScroll, { passive: true }),
                listen(window, 'resize', onScroll, { passive: true }),
            ));
            update();
        },
        dispose(handle) {
            instances.drop(handle);
        }
    };
})();

export const FlareDownload = {
    download(filename, content, mimeType, withBom) {
        const parts = withBom ? ['﻿' + content] : [content];
        const blob = new Blob(parts, { type: (mimeType || 'application/octet-stream') + ';charset=utf-8;' });
        FlareDownload._save(blob, filename);
    },
    // Binary download from a base64 payload (e.g. .xlsx produced server/C#-side).
    downloadBase64(filename, base64, mimeType) {
        const bin = atob(base64);
        const bytes = new Uint8Array(bin.length);
        for (let i = 0; i < bin.length; i++) bytes[i] = bin.charCodeAt(i);
        FlareDownload._save(new Blob([bytes], { type: mimeType || 'application/octet-stream' }), filename);
    },
    _save(blob, filename) {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    }
};

// -- Element bounds (for fixed-position popups, e.g. FlareDateTimePicker) -----
// Lives in the component bundle so it works without any host glue (a host CSP
// that forbids inline scripts must not break positioning).
export const flareGetBounds = function (el) {
    if (!el) return { top: 0, bottom: 0, left: 0, width: 240, viewportHeight: 600, viewportWidth: 1200 };
    const r = el.getBoundingClientRect();
    return { top: r.top, bottom: r.bottom, left: r.left, width: r.width, viewportHeight: window.innerHeight, viewportWidth: window.innerWidth };
};
