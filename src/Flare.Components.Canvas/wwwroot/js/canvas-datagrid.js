// Flare canvas data grid renderer. The canvas paints the visible cells and header; the DOM keeps
// the native scrollbars, the filter fields, the single overlay editor and a visually hidden cell
// mirror for aria-activedescendant. .NET owns the rows and answers one window request at a time.

import {
    columnAt, columnX, layoutColumns, normalizeRange, scrollToShow, visibleColumns, visibleRows,
} from './canvas-datagrid-geometry.js';
import { readTheme } from './canvas-datagrid-theme.js';
import { cellText, draw, selectionEnabled } from './canvas-datagrid-draw.js';

const states = new Map();
const COLUMN_OVERSCAN = 2;

function query(host, attr) {
    return host.querySelector('[' + attr + ']');
}

export function attach(host, dotNet, rowCount, iconUpPath, iconDownPath, rowOverscan) {
    if (!host || !dotNet || typeof document === 'undefined') return;
    dispose(host);

    const scroller = query(host, 'data-flare-cgd-scroller');
    const canvas = query(host, 'data-flare-cgd-canvas');
    if (!scroller || !canvas) return;
    const ctx = canvas.getContext('2d', { alpha: false });
    if (!ctx) return;

    const st = {
        host, dotNet, ctx, disposed: false, ready: false,
        els: {
            scroller,
            spacer: query(host, 'data-flare-cgd-spacer'),
            canvas,
            filters: query(host, 'data-flare-cgd-filters'),
            editorHost: query(host, 'data-flare-cgd-editor'),
            active: query(host, 'data-flare-cgd-active'),
            probe: query(host, 'data-flare-cgd-probe'),
        },
        columns: [], widths: [], minWidths: [], overrides: new Map(),
        layout: { lefts: [], frozenWidth: 0, frozenCount: 0, totalWidth: 0 },
        rowCount: Math.max(0, rowCount || 0), revision: 0, rowOverscan: Math.max(0, rowOverscan || 0),
        rows: null, inFlight: false,
        scrollLeft: 0, scrollTop: 0,
        headerH: 0, filterH: 0, rowHeight: 0,
        cssW: 0, cssH: 0, dpr: 0,
        styles: null, filterDirty: true,
        sort: [],
        selection: { active: false, anchorRow: 0, anchorCol: 0, focusRow: 0, focusCol: 0 },
        hover: { part: '', row: -1, col: -1, nearHandle: false }, hoverKey: '',
        resizing: null, pointer: null, editing: null,
        textCache: new Map(),
        iconUpPath: makePath(iconUpPath), iconDownPath: makePath(iconDownPath),
        raf: 0, themeRaf: 0, cleanups: [],
    };
    states.set(host, st);

    const listen = (target, type, handler, options) => {
        target.addEventListener(type, handler, options);
        st.cleanups.push(() => target.removeEventListener(type, handler, options));
    };
    const schedule = () => scheduleDraw(st);

    listen(scroller, 'scroll', () => {
        st.scrollLeft = scroller.scrollLeft;
        st.scrollTop = scroller.scrollTop;
        schedule();
    }, { passive: true });

    listen(scroller, 'pointerdown', (e) => onPointerDown(st, e));
    listen(scroller, 'pointermove', (e) => onPointerMove(st, e));
    listen(scroller, 'pointerup', (e) => onPointerUp(st, e));
    listen(scroller, 'pointercancel', (e) => onPointerCancel(st, e));
    listen(scroller, 'pointerleave', () => clearHover(st));
    listen(scroller, 'dblclick', (e) => onDoubleClick(st, e));
    listen(scroller, 'keydown', (e) => onKeyDown(st, e));

    if (typeof ResizeObserver === 'function') {
        const observer = new ResizeObserver(() => {
            if (st.els.filters) st.filterDirty = true;
            schedule();
        });
        observer.observe(scroller);
        if (st.els.filters) observer.observe(st.els.filters);
        st.cleanups.push(() => observer.disconnect());
    }

    if (typeof MutationObserver === 'function') {
        const observer = new MutationObserver(() => scheduleThemeRefresh(st));
        observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class', 'style', 'data-theme'] });
        if (document.body) observer.observe(document.body, { attributes: true, attributeFilter: ['class', 'style'] });
        if (document.head) observer.observe(document.head, { childList: true, subtree: true, characterData: true });
        st.cleanups.push(() => observer.disconnect());
    }

    if (document.fonts) {
        const onFonts = () => scheduleThemeRefresh(st);
        if (document.fonts.addEventListener) {
            document.fonts.addEventListener('loadingdone', onFonts);
            st.cleanups.push(() => document.fonts.removeEventListener('loadingdone', onFonts));
        }
        if (document.fonts.ready && typeof document.fonts.ready.then === 'function') {
            document.fonts.ready.then(onFonts, () => {});
        }
    }

    listen(window, 'resize', schedule);
    let dprMedia = null;
    const onDpr = () => {
        watchDpr();
        schedule();
    };
    const watchDpr = () => {
        if (dprMedia) dprMedia.removeEventListener('change', onDpr);
        dprMedia = window.matchMedia('(resolution: ' + (window.devicePixelRatio || 1) + 'dppx)');
        dprMedia.addEventListener('change', onDpr);
    };
    if (typeof window.matchMedia === 'function') {
        watchDpr();
        st.cleanups.push(() => { if (dprMedia) dprMedia.removeEventListener('change', onDpr); });
    }
}

function makePath(data) {
    if (typeof Path2D !== 'function' || !data) return null;
    try { return new Path2D(data); }
    catch (_) { return null; }
}

export function dispose(host) {
    const st = states.get(host);
    if (!st) return;
    st.disposed = true;
    states.delete(host);
    if (st.raf) cancelAnimationFrame(st.raf);
    if (st.themeRaf) cancelAnimationFrame(st.themeRaf);
    if (st.editing) st.editing.input.remove();
    for (const cleanup of st.cleanups) cleanup();
    st.cleanups.length = 0;
}

export function setColumns(host, keys, titles, widths, aligns, frozen, resizable, sortable, editable, selectable) {
    const st = states.get(host);
    if (!st) return;
    st.columns = [];
    const keep = new Set();
    for (let i = 0; i < keys.length; i++) {
        const key = keys[i] || '';
        keep.add(key);
        st.columns.push({
            key,
            title: titles[i] || '',
            width: widths[i] > 0 ? widths[i] : 0,
            align: aligns[i] || 'start',
            frozen: !!frozen[i],
            resizable: !!resizable[i],
            sortable: !!sortable[i],
            editable: !!editable[i],
            selectable: selectable[i] !== false,
        });
    }
    for (const key of Array.from(st.overrides.keys())) if (!keep.has(key)) st.overrides.delete(key);
    st.rows = null;
    if (st.editing) cancelEdit(st);
    clampSelection(st);
    st.filterDirty = true;
    scheduleDraw(st);
}

export function setSort(host, columns, descending) {
    const st = states.get(host);
    if (!st) return;
    st.sort = [];
    for (let i = 0; i < columns.length; i++) st.sort.push({ col: columns[i], desc: !!descending[i] });
    scheduleDraw(st);
}

export function setRows(host, rowCount, revision, resetScroll) {
    const st = states.get(host);
    if (!st) return;
    st.ready = true;
    st.rowCount = Math.max(0, Math.floor(rowCount) || 0);
    if (revision !== st.revision) {
        st.revision = revision;
        st.rows = null;
        if (st.editing) cancelEdit(st);
    }
    clampSelection(st);
    if (resetScroll) {
        st.els.scroller.scrollTop = 0;
        st.els.scroller.scrollLeft = 0;
        st.scrollTop = 0;
        st.scrollLeft = 0;
    }
    updateActiveAria(st);
    scheduleDraw(st);
}

export function refreshTheme(host) {
    const st = states.get(host);
    if (!st) return;
    refreshThemeState(st);
    scheduleDraw(st);
}

export function invalidate(host) {
    const st = states.get(host);
    if (!st) return;
    st.rows = null;
    scheduleDraw(st);
}

function refreshThemeState(st) {
    const styles = readTheme(st.els.probe);
    if (!styles) return;
    st.styles = styles;
    st.textCache.clear();
    st.filterDirty = true;
}

function scheduleThemeRefresh(st) {
    if (st.disposed || st.themeRaf) return;
    st.themeRaf = requestAnimationFrame(() => {
        st.themeRaf = 0;
        refreshThemeState(st);
        scheduleDraw(st);
    });
}

function scheduleDraw(st) {
    if (st.disposed || st.raf) return;
    st.raf = requestAnimationFrame(() => {
        st.raf = 0;
        drawFrame(st);
    });
}

function syncCanvasSize(st) {
    const dpr = Math.min(window.devicePixelRatio || 1, 3);
    const cssW = st.els.scroller.clientWidth;
    const cssH = st.els.scroller.clientHeight;
    if (st.cssW === cssW && st.cssH === cssH && st.dpr === dpr) return;
    st.cssW = cssW;
    st.cssH = cssH;
    st.dpr = dpr;
    st.els.canvas.width = Math.max(1, Math.round(cssW * dpr));
    st.els.canvas.height = Math.max(1, Math.round(cssH * dpr));
    st.els.canvas.style.width = cssW + 'px';
    st.els.canvas.style.height = cssH + 'px';
}

function computeWidths(st) {
    const styles = st.styles;
    const widths = new Array(st.columns.length);
    const minWidths = new Array(st.columns.length);
    const pad = styles.headerPadL + styles.headerPadR;
    const iconReserve = styles.headerGap + styles.sortSize;
    for (let i = 0; i < st.columns.length; i++) {
        const col = st.columns[i];
        const minWidth = pad + (col.sortable ? iconReserve : 0);
        minWidths[i] = minWidth;
        const override = st.overrides.get(col.key);
        let width = override > 0 ? override : col.width;
        if (!(width > 0)) {
            st.ctx.font = styles.headerFont.css;
            const textWidth = st.ctx.measureText(col.title || '').width;
            width = Math.max(minWidth, pad + textWidth + (col.sortable ? iconReserve : 0));
        }
        widths[i] = width;
    }
    st.widths = widths;
    st.minWidths = minWidths;
}

function ensureLayout(st) {
    const styles = st.styles;
    if (!styles) return;
    st.headerH = styles.headerHeight > 0 ? styles.headerHeight : st.headerH;
    st.rowHeight = styles.rowHeight > 0 ? styles.rowHeight : st.rowHeight;
    computeWidths(st);
    st.layout = layoutColumns(st.widths, st.columns.map((c) => c.frozen));
    if (st.filterDirty) {
        st.filterDirty = false;
        let filterH = 0;
        const cells = st.els.filters ? st.els.filters.children : null;
        if (cells && cells.length > 0) {
            applyFilterPositions(st);
            for (let i = 0; i < cells.length; i++) {
                const height = cells[i].offsetHeight || 0;
                if (height > filterH) filterH = height;
            }
        }
        st.filterH = filterH;
        if (st.els.filters) {
            st.els.filters.style.top = st.headerH + 'px';
            st.els.filters.style.height = filterH + 'px';
        }
    } else if (st.els.filters) {
        applyFilterPositions(st);
    }
    if (st.els.spacer) {
        st.els.spacer.style.width = Math.max(0, st.layout.totalWidth) + 'px';
        st.els.spacer.style.height = Math.max(0, st.headerH + st.filterH + st.rowCount * st.rowHeight) + 'px';
    }
    st.scrollLeft = st.els.scroller.scrollLeft;
    st.scrollTop = st.els.scroller.scrollTop;
}

function applyFilterPositions(st) {
    const cells = st.els.filters ? st.els.filters.children : null;
    if (!cells) return;
    for (let i = 0; i < cells.length; i++) {
        const cell = cells[i];
        const index = Number(cell.getAttribute('data-flare-cgd-col'));
        if (!(index >= 0 && index < st.columns.length)) {
            if (cell._cgv !== 0) { cell.style.visibility = 'hidden'; cell._cgv = 0; }
            continue;
        }
        const x = columnX(index, st.scrollLeft, st.layout);
        const width = st.widths[index];
        if (cell._cgw !== width) { cell.style.width = Math.max(0, width) + 'px'; cell._cgw = width; }
        if (cell._cgx !== x) { cell.style.transform = 'translate3d(' + x + 'px, 0, 0)'; cell._cgx = x; }
        const visible = x + width > 0 && x < st.cssW ? 1 : 0;
        if (cell._cgv !== visible) { cell.style.visibility = visible ? 'visible' : 'hidden'; cell._cgv = visible; }
        const frozen = index < st.layout.frozenCount ? 1 : 0;
        if (cell._cgz !== frozen) {
            cell.style.zIndex = frozen ? '2' : '';
            cell.style.backgroundColor = frozen && st.styles ? st.styles.filterBg : '';
            cell._cgz = frozen;
        }
    }
}

function drawFrame(st) {
    if (st.disposed || !st.ready) return;
    if (!st.styles) refreshThemeState(st);
    if (!st.styles) return;
    ensureLayout(st);
    syncCanvasSize(st);
    if (st.els.filters) applyFilterPositions(st);
    requestWindowIfNeeded(st);
    draw(st);
    positionEditor(st);
}

function visibleRanges(st) {
    const bodyHeight = Math.max(0, st.cssH - st.headerH - st.filterH);
    return {
        rows: visibleRows(st.scrollTop, bodyHeight, st.rowHeight, st.rowCount),
        cols: visibleColumns(st.scrollLeft, st.cssW, st.layout, st.widths),
    };
}

function requestWindowIfNeeded(st) {
    if (st.rowCount <= 0 || st.columns.length === 0 || st.rowHeight <= 0) return;
    const ranges = visibleRanges(st);
    if (ranges.rows.last < ranges.rows.first || ranges.cols.last < ranges.cols.first) return;
    const r0 = Math.max(0, ranges.rows.first - st.rowOverscan);
    const r1 = Math.min(st.rowCount, ranges.rows.last + 1 + st.rowOverscan);
    const c0 = Math.max(0, ranges.cols.first - COLUMN_OVERSCAN);
    const c1 = Math.min(st.columns.length, ranges.cols.last + 1 + COLUMN_OVERSCAN);
    if (r0 >= r1 || c0 >= c1) return;
    const data = st.rows;
    if (data && data.revision === st.revision && data.r0 <= r0 && data.r1 >= r1 && data.c0 <= c0 && data.c1 >= c1) return;
    if (st.inFlight) return;
    st.inFlight = true;
    const revision = st.revision;
    const request = { r0, r1, c0, c1 };
    st.dotNet.invokeMethodAsync('RequestCanvasWindow', r0, r1 - r0, c0, c1 - c0)
        .then((cells) => {
            st.inFlight = false;
            if (st.disposed) return;
            if (revision === st.revision && Array.isArray(cells)) {
                st.rows = { r0, r1, c0, c1, cells, revision };
                updateActiveAria(st);
            }
            scheduleDraw(st);
        }, () => { st.inFlight = false; });
}

function pointToCell(st, clientX, clientY) {
    const scroller = st.els.scroller;
    // Read the live scroll offsets: a scroll set programmatically can reach the pointer handler
    // before the async scroll event updates the cached copy.
    const scrollLeft = scroller.scrollLeft;
    const scrollTop = scroller.scrollTop;
    const rect = scroller.getBoundingClientRect();
    const x = clientX - rect.left;
    const y = clientY - rect.top;
    if (x < 0 || y < 0 || x >= st.cssW || y >= st.cssH) return null;
    const bodyTop = st.headerH + st.filterH;
    if (y < st.headerH) {
        const col = columnAt(x, scrollLeft, st.layout, st.widths);
        return col < 0 ? null : { part: 'header', col, x, y };
    }
    if (y < bodyTop) return { part: 'filter', x, y };
    if (st.rowHeight <= 0) return null;
    const row = Math.floor((scrollTop + (y - bodyTop)) / st.rowHeight);
    if (row < 0 || row >= st.rowCount) return null;
    const col = columnAt(x, scrollLeft, st.layout, st.widths);
    return col < 0 ? null : { part: 'body', row, col, x, y };
}

function nearResizeHandle(st, cell) {
    if (!cell || cell.part !== 'header' || !st.styles) return false;
    const column = st.columns[cell.col];
    if (!column || !column.resizable) return false;
    const handle = st.styles.resizeSize;
    if (!(handle > 0)) return false;
    const right = columnX(cell.col, st.scrollLeft, st.layout) + st.widths[cell.col];
    return cell.x >= right - handle && cell.x <= right;
}

function clearHover(st) {
    if (st.hoverKey === '' && !st.pointer) return;
    st.hoverKey = '';
    st.hover = { part: '', row: -1, col: -1, nearHandle: false };
    st.els.scroller.style.cursor = '';
    scheduleDraw(st);
}

function updateHover(st, e) {
    const cell = pointToCell(st, e.clientX, e.clientY);
    const near = nearResizeHandle(st, cell);
    const part = cell ? cell.part : '';
    const col = cell && cell.part === 'header' ? cell.col : -1;
    const row = cell && cell.part === 'body' ? cell.row : -1;
    const key = part + '|' + row + '|' + col + '|' + (near ? 1 : 0);
    if (key === st.hoverKey) return;
    st.hoverKey = key;
    st.hover = { part, row, col, nearHandle: near };
    const column = col >= 0 ? st.columns[col] : null;
    st.els.scroller.style.cursor = near ? 'col-resize' : (part === 'header' && column && column.sortable ? 'pointer' : '');
    scheduleDraw(st);
}

function selectable(st, col) {
    const column = st.columns[col];
    return !!column && column.selectable;
}

function firstSelectableColumn(st, from, dir) {
    for (let c = from; c >= 0 && c < st.columns.length; c += dir) {
        if (selectable(st, c)) return c;
    }
    return -1;
}

function clampSelection(st) {
    const selection = st.selection;
    if (st.rowCount <= 0 || st.columns.length === 0) {
        selection.active = false;
        return;
    }
    selection.anchorRow = Math.max(0, Math.min(st.rowCount - 1, selection.anchorRow));
    selection.focusRow = Math.max(0, Math.min(st.rowCount - 1, selection.focusRow));
    selection.anchorCol = Math.max(0, Math.min(st.columns.length - 1, selection.anchorCol));
    selection.focusCol = Math.max(0, Math.min(st.columns.length - 1, selection.focusCol));
}

function updateActiveAria(st) {
    const el = st.els.active;
    const scroller = st.els.scroller;
    if (!el) return;
    const selection = st.selection;
    if (!selection.active || st.rowCount <= 0 || st.columns.length === 0) {
        scroller.removeAttribute('aria-activedescendant');
        el.textContent = '';
        el.removeAttribute('aria-rowindex');
        el.removeAttribute('aria-colindex');
        return;
    }
    el.setAttribute('aria-rowindex', String(selection.focusRow + 2));
    el.setAttribute('aria-colindex', String(selection.focusCol + 1));
    el.textContent = cellText(st, selection.focusRow, selection.focusCol);
    if (el.id) scroller.setAttribute('aria-activedescendant', el.id);
}

function onPointerDown(st, e) {
    if (e.button !== 0) return;
    st.els.scroller.focus({ preventScroll: true });
    const cell = pointToCell(st, e.clientX, e.clientY);
    if (!cell) return;
    if (cell.part === 'header') {
        if (nearResizeHandle(st, cell)) {
            e.preventDefault();
            st.resizing = {
                col: cell.col,
                startX: e.clientX,
                startWidth: st.widths[cell.col],
                minWidth: st.minWidths[cell.col] || 0,
                key: st.columns[cell.col].key,
                pointerId: e.pointerId,
            };
            try { st.els.scroller.setPointerCapture(e.pointerId); } catch (_) { /* pointer capture is optional */ }
            scheduleDraw(st);
            return;
        }
        st.pointer = { kind: 'header', col: cell.col, pointerId: e.pointerId };
        return;
    }
    if (cell.part !== 'body') return;
    st.pointer = { kind: 'body', row: cell.row, col: cell.col, startX: e.clientX, startY: e.clientY, moved: false, pointerId: e.pointerId };
    try { st.els.scroller.setPointerCapture(e.pointerId); } catch (_) { /* pointer capture is optional */ }
    if (selectionEnabled(st) && selectable(st, cell.col)) {
        const selection = st.selection;
        const wasActive = selection.active;
        selection.active = true;
        if (e.shiftKey && wasActive) {
            selection.focusRow = cell.row;
            selection.focusCol = cell.col;
        } else {
            selection.anchorRow = selection.focusRow = cell.row;
            selection.anchorCol = selection.focusCol = cell.col;
        }
        scheduleDraw(st);
        updateActiveAria(st);
    }
    e.preventDefault();
}

function onPointerMove(st, e) {
    if (st.resizing) {
        const dx = e.clientX - st.resizing.startX;
        const width = Math.max(st.resizing.minWidth, st.resizing.startWidth + dx);
        if (width !== st.widths[st.resizing.col]) {
            st.overrides.set(st.resizing.key, width);
            scheduleDraw(st);
        }
        return;
    }
    if (st.pointer && st.pointer.kind === 'body' && (e.buttons & 1) !== 0) {
        const cell = pointToCell(st, e.clientX, e.clientY);
        if (!st.pointer.moved && (Math.abs(e.clientX - st.pointer.startX) > 3 || Math.abs(e.clientY - st.pointer.startY) > 3)) {
            st.pointer.moved = true;
        }
        if (cell && cell.part === 'body' && selectionEnabled(st) && st.selection.active) {
            const selection = st.selection;
            const row = Math.max(0, Math.min(st.rowCount - 1, cell.row));
            const col = selectable(st, cell.col) ? cell.col : selection.focusCol;
            if (selection.focusRow !== row || selection.focusCol !== col) {
                selection.focusRow = row;
                selection.focusCol = col;
                scheduleDraw(st);
                updateActiveAria(st);
            }
        }
        return;
    }
    updateHover(st, e);
}

function onPointerUp(st, e) {
    if (st.resizing) {
        const resizing = st.resizing;
        st.resizing = null;
        try { st.els.scroller.releasePointerCapture(resizing.pointerId); } catch (_) { /* capture may be gone */ }
        scheduleDraw(st);
        return;
    }
    const pointer = st.pointer;
    st.pointer = null;
    if (!pointer) return;
    try { st.els.scroller.releasePointerCapture(pointer.pointerId); } catch (_) { /* capture may be gone */ }
    const cell = pointToCell(st, e.clientX, e.clientY);
    if (pointer.kind === 'header' && cell && cell.part === 'header' && cell.col === pointer.col) {
        if (st.columns[pointer.col].sortable) {
            e.preventDefault();
            st.dotNet.invokeMethodAsync('OnCanvasSort', pointer.col, e.shiftKey).catch(() => {});
        }
    } else if (pointer.kind === 'body' && cell && cell.part === 'body' && !pointer.moved) {
        st.dotNet.invokeMethodAsync('OnCanvasRowClick', cell.row).catch(() => {});
    }
}

function onPointerCancel(st, e) {
    if (st.resizing) st.resizing = null;
    if (st.pointer) {
        try { st.els.scroller.releasePointerCapture(st.pointer.pointerId); } catch (_) { /* capture may be gone */ }
        st.pointer = null;
    }
    clearHover(st);
    scheduleDraw(st);
}

function onDoubleClick(st, e) {
    const cell = pointToCell(st, e.clientX, e.clientY);
    if (!cell || cell.part !== 'body') return;
    const column = st.columns[cell.col];
    if (!column || !column.editable) return;
    e.preventDefault();
    beginEdit(st, cell.row, cell.col);
}

function onKeyDown(st, e) {
    if (st.editing) return;
    const ctrl = e.ctrlKey || e.metaKey;
    const selection = st.selection;
    if (ctrl && (e.key === 'c' || e.key === 'C')) {
        if (!selectionEnabled(st) || !selection.active || st.rowCount <= 0 || st.columns.length === 0) return;
        e.preventDefault();
        const range = normalizeRange(selection.anchorRow, selection.anchorCol, selection.focusRow, selection.focusCol);
        st.dotNet.invokeMethodAsync('OnCanvasCopy', range.firstRow, range.firstCol, range.lastRow, range.lastCol, e.shiftKey).catch(() => {});
        return;
    }
    if (ctrl && (e.key === 'a' || e.key === 'A')) {
        if (!selectionEnabled(st) || st.rowCount <= 0) return;
        const firstCol = firstSelectableColumn(st, 0, 1);
        const lastCol = firstSelectableColumn(st, st.columns.length - 1, -1);
        if (firstCol < 0 || lastCol < 0) return;
        e.preventDefault();
        selection.active = true;
        selection.anchorRow = 0;
        selection.anchorCol = firstCol;
        selection.focusRow = st.rowCount - 1;
        selection.focusCol = lastCol;
        scheduleDraw(st);
        updateActiveAria(st);
        return;
    }
    if ((e.key === 'F2' || e.key === 'Enter') && selection.active) {
        e.preventDefault();
        beginEdit(st, selection.focusRow, selection.focusCol);
        return;
    }
    let dRow = 0;
    let dCol = 0;
    let page = false;
    switch (e.key) {
        case 'ArrowUp': dRow = -1; break;
        case 'ArrowDown': dRow = 1; break;
        case 'ArrowLeft': dCol = -1; break;
        case 'ArrowRight': dCol = 1; break;
        case 'PageUp': dRow = -1; page = true; break;
        case 'PageDown': dRow = 1; page = true; break;
        case 'Home': dCol = -1; if (ctrl) dRow = -1; break;
        case 'End': dCol = 1; if (ctrl) dRow = 1; break;
        default: return;
    }
    if (st.rowCount <= 0 || st.columns.length === 0) return;
    e.preventDefault();
    if (!selection.active) {
        const col = firstSelectableColumn(st, 0, 1);
        if (col < 0) return;
        selection.active = true;
        selection.anchorRow = selection.focusRow = 0;
        selection.anchorCol = selection.focusCol = col;
    }
    let row = selection.focusRow;
    let col = selection.focusCol;
    if (dRow !== 0) {
        if (e.key === 'Home' || e.key === 'End') {
            row = dRow > 0 ? st.rowCount - 1 : 0;
        } else {
            const step = page
                ? Math.max(1, Math.floor(Math.max(0, st.cssH - st.headerH - st.filterH) / Math.max(1, st.rowHeight)) - 1)
                : 1;
            row = Math.max(0, Math.min(st.rowCount - 1, row + dRow * step));
        }
    }
    if (dCol !== 0) {
        if (e.key === 'Home' || e.key === 'End') {
            const edge = firstSelectableColumn(st, dCol > 0 ? st.columns.length - 1 : 0, dCol > 0 ? -1 : 1);
            if (edge >= 0) col = edge;
        } else {
            const next = firstSelectableColumn(st, col + dCol, dCol > 0 ? 1 : -1);
            if (next >= 0) col = next;
        }
    }
    selection.focusRow = row;
    selection.focusCol = col;
    if (!e.shiftKey) {
        selection.anchorRow = row;
        selection.anchorCol = col;
    }
    const target = scrollToShow(st, row, col);
    if (target.top !== st.els.scroller.scrollTop) st.els.scroller.scrollTop = target.top;
    if (target.left !== st.els.scroller.scrollLeft) st.els.scroller.scrollLeft = target.left;
    scheduleDraw(st);
    updateActiveAria(st);
}

function beginEdit(st, row, col) {
    if (st.editing || row < 0 || row >= st.rowCount) return;
    const column = st.columns[col];
    if (!column || !column.editable) return;
    st.dotNet.invokeMethodAsync('BeginCanvasEdit', row, col).then((text) => {
        if (st.disposed || st.editing || typeof text !== 'string') return;
        const input = document.createElement('input');
        input.type = 'text';
        input.className = 'flare-canvas-grid__editor';
        input.spellcheck = false;
        input.value = text;
        input.setAttribute('aria-label', column.title || column.key || '');
        const edit = { row, col, input, done: false };
        st.editing = edit;
        input.addEventListener('keydown', (ev) => {
            if (ev.key === 'Enter') {
                ev.preventDefault();
                ev.stopPropagation();
                commitEdit(st, input.value, 0);
            } else if (ev.key === 'Escape') {
                ev.preventDefault();
                ev.stopPropagation();
                cancelEdit(st);
            } else if (ev.key === 'Tab') {
                ev.preventDefault();
                ev.stopPropagation();
                commitEdit(st, input.value, ev.shiftKey ? -1 : 1);
            }
        });
        input.addEventListener('blur', () => {
            if (st.editing === edit && !edit.done) commitEdit(st, input.value, 0);
        });
        st.els.editorHost.appendChild(input);
        positionEditor(st);
        input.focus({ preventScroll: true });
        input.select();
    }).catch(() => {});
}

function commitEdit(st, value, moveDir) {
    const edit = st.editing;
    if (!edit || edit.done) return;
    edit.done = true;
    st.editing = null;
    edit.input.remove();
    st.dotNet.invokeMethodAsync('CommitCanvasEdit', edit.row, edit.col, value).then((text) => {
        if (st.disposed || typeof text !== 'string') return;
        const data = st.rows;
        if (data && data.revision === st.revision && edit.row >= data.r0 && edit.row < data.r1
            && edit.col >= data.c0 && edit.col < data.c1) {
            data.cells[(edit.row - data.r0) * (data.c1 - data.c0) + (edit.col - data.c0)] = text;
        }
        updateActiveAria(st);
        scheduleDraw(st);
    }).catch(() => {});
    st.els.scroller.focus({ preventScroll: true });
    if (moveDir !== 0 && st.selection.active) {
        const col = firstSelectableColumn(st, edit.col + moveDir, moveDir);
        if (col >= 0) {
            const selection = st.selection;
            selection.focusRow = edit.row;
            selection.focusCol = col;
            selection.anchorRow = selection.focusRow;
            selection.anchorCol = selection.focusCol;
            const target = scrollToShow(st, selection.focusRow, selection.focusCol);
            st.els.scroller.scrollTop = target.top;
            st.els.scroller.scrollLeft = target.left;
            updateActiveAria(st);
            scheduleDraw(st);
        }
    }
}

function cancelEdit(st) {
    const edit = st.editing;
    if (!edit) return;
    edit.done = true;
    st.editing = null;
    edit.input.remove();
    st.els.scroller.focus({ preventScroll: true });
    scheduleDraw(st);
}

function positionEditor(st) {
    const edit = st.editing;
    if (!edit || !st.styles) return;
    const col = edit.col;
    if (col < 0 || col >= st.columns.length) return;
    const styles = st.styles;
    const input = edit.input;
    const x = columnX(col, st.scrollLeft, st.layout);
    const y = st.headerH + st.filterH + edit.row * st.rowHeight - st.scrollTop;
    input.style.left = x + 'px';
    input.style.top = y + 'px';
    input.style.width = st.widths[col] + 'px';
    input.style.height = st.rowHeight + 'px';
    input.style.font = styles.cellFont.css;
    input.style.paddingLeft = styles.cellPadL + 'px';
    input.style.paddingRight = styles.cellPadR + 'px';
    input.style.paddingTop = '0';
    input.style.paddingBottom = '0';
    input.style.boxSizing = 'border-box';
    input.style.textAlign = st.columns[col].align === 'end' ? 'right' : (st.columns[col].align === 'center' ? 'center' : 'left');
}
