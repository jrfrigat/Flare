// Flare canvas data grid renderer. The canvas paints the visible cells and header; the DOM keeps
// the native scrollbars, the filter fields or menu triggers, the typed editors and row actions of an
// edited cell or row, and a visually hidden cell mirror for aria-activedescendant. .NET owns the
// rows, sort and filter state and answers one window request at a time.

import {
    layoutColumns, parseLength, visibleColumns, visibleRows,
} from './canvas-datagrid-geometry.js';
import { readTheme } from './canvas-datagrid-theme.js';
import { draw } from './canvas-datagrid-draw.js';
import {
    bindInput, clampSelection, getSelectionRangeInState, selectAllInState, updateActiveAria,
} from './canvas-datagrid-input.js';
import { positionEditors, positionOverlays } from './canvas-datagrid-overlay.js';

const states = new Map();
const COLUMN_OVERSCAN = 2;
// Fixed width reserved after the last column while a row shows its edit action, like the DOM
// grid's edit-actions column. A fixed slot keeps the scroll range stable while the button settles.
const ROW_ACTIONS_WIDTH = 56;

function query(host, attr) {
    return host.querySelector('[' + attr + ']');
}

export function attach(host, dotNet, rowCount, iconUpPath, iconDownPath, rowOverscan, boolOnPath, boolOffPath) {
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
            menus: query(host, 'data-flare-cgd-menus'),
            editorHost: query(host, 'data-flare-cgd-editor'),
            active: query(host, 'data-flare-cgd-active'),
            probe: query(host, 'data-flare-cgd-probe'),
        },
        columns: [], widths: [], minWidths: [], overrides: new Map(),
        layout: { lefts: [], frozenWidth: 0, frozenCount: 0, trailingStart: 0, trailingCount: 0, trailingWidth: 0, totalWidth: 0, viewportWidth: 0 },
        rowCount: Math.max(0, rowCount || 0), revision: 0, rowOverscan: Math.max(0, rowOverscan || 0),
        rows: null, inFlight: false,
        scrollLeft: 0, scrollTop: 0,
        headerH: 0, filterH: 0, rowHeight: 0,
        cssW: 0, cssH: 0, dpr: 0,
        styles: null, filterDirty: true, cellEditMode: false, reorderable: false, menusH: -1, chWidth: 0,
        selectionMode: 0, selectedRows: new Set(), selectionWidth: 0,
        editCells: null, editRows: null,
        headerDrag: null,
        sort: [],
        selection: { active: false, anchorRow: 0, anchorCol: 0, focusRow: 0, focusCol: 0 },
        hover: { part: '', row: -1, col: -1, nearHandle: false }, hoverKey: '',
        resizing: null, pointer: null,
        textCache: new Map(),
        iconUpPath: makePath(iconUpPath), iconDownPath: makePath(iconDownPath),
        boolOnPath: makePath(boolOnPath), boolOffPath: makePath(boolOffPath),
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

    bindInput(st, schedule);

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
    for (const cleanup of st.cleanups) cleanup();
    st.cleanups.length = 0;
}

export function setColumns(host, keys, titles, widths, aligns, frozen, frozenRight, resizable, sortable, editable, selectable, filterMenu, booleanColumn) {
    const st = states.get(host);
    if (!st) return;
    st.columns = [];
    for (let i = 0; i < keys.length; i++) {
        const key = keys[i] || '';
        st.columns.push({
            key,
            title: titles[i] || '',
            subtitle: '',
            headerDisabled: false,
            width: widths[i] == null ? '' : widths[i],
            align: aligns[i] || 'start',
            frozen: !!frozen[i],
            frozenRight: !!frozenRight && !!frozenRight[i],
            resizable: !!resizable[i],
            sortable: !!sortable[i],
            editable: !!editable[i],
            selectable: selectable[i] !== false,
            exclude: selectable[i] === false,
            menuFilter: !!filterMenu && !!filterMenu[i],
            bool: !!booleanColumn && !!booleanColumn[i],
        });
    }
    // The pushed widths already carry the user's dragged widths (.NET stores them), so the local
    // override map restarts from the pushed layout on every column push; only the column being
    // dragged right now keeps its live preview width until its pointerup reports it.
    const activeKey = st.resizing ? st.resizing.key : null;
    for (const key of Array.from(st.overrides.keys())) if (key !== activeKey) st.overrides.delete(key);
    st.rows = null;
    clampSelection(st);
    updateActiveAria(st);
    st.filterDirty = true;
    scheduleDraw(st);
}

export function setColumnHeaders(host, subtitles, headerDisabled) {
    const st = states.get(host);
    if (!st) return;
    for (let i = 0; i < st.columns.length; i++) {
        st.columns[i].subtitle = subtitles && subtitles[i] ? String(subtitles[i]) : '';
        st.columns[i].headerDisabled = !!(headerDisabled && headerDisabled[i]);
    }
    st.filterDirty = true;
    scheduleDraw(st);
}

export function setReorderable(host, reorderable) {
    const st = states.get(host);
    if (!st) return;
    st.reorderable = !!reorderable;
}

export function setSelection(host, selectionMode, selectedRows) {
    const st = states.get(host);
    if (!st) return;
    st.selectionMode = Math.max(0, selectionMode | 0);
    st.selectedRows = new Set(Array.isArray(selectedRows) ? selectedRows : []);
    scheduleDraw(st);
}

export function setSort(host, columns, descending) {
    const st = states.get(host);
    if (!st) return;
    st.sort = [];
    for (let i = 0; i < columns.length; i++) st.sort.push({ col: columns[i], desc: !!descending[i] });
    scheduleDraw(st);
}

export function setEditMode(host, cellEditMode) {
    const st = states.get(host);
    if (!st) return;
    st.cellEditMode = !!cellEditMode;
}

export function setRows(host, rowCount, revision, resetScroll) {
    const st = states.get(host);
    if (!st) return;
    st.ready = true;
    st.rowCount = Math.max(0, Math.floor(rowCount) || 0);
    if (revision !== st.revision) {
        st.revision = revision;
        st.rows = null;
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

export function selectAllCells(host) {
    const st = states.get(host);
    if (!st) return false;
    if (!selectAllInState(st)) return false;
    scheduleDraw(st);
    return true;
}

export function getSelectionRange(host) {
    const st = states.get(host);
    return st ? getSelectionRangeInState(st) : null;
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
    st.chWidth = 0;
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

// Resolves a column's CSS length spec to pixels. Units the renderer can resolve from the theme are
// px (or bare numbers), rem, em (against the header font), ch, percent of the grid width and the
// viewport units; anything else falls back to automatic title sizing.
function resolveColumnWidth(st, spec) {
    const parsed = parseLength(spec);
    if (!parsed || !(parsed.value > 0)) return 0;
    const styles = st.styles;
    switch (parsed.unit) {
        case 'px': return parsed.value;
        case 'rem': return parsed.value * (styles.rootFontSize || 16);
        case 'em': return parsed.value * (styles.headerFontSize || 12);
        case 'ch': {
            if (!(st.chWidth > 0)) {
                st.ctx.font = styles.headerFont.css;
                st.chWidth = st.ctx.measureText('0').width || 8;
            }
            return parsed.value * st.chWidth;
        }
        case '%': return st.cssW > 0 ? st.cssW * parsed.value / 100 : 0;
        case 'vw': return (typeof window !== 'undefined' ? window.innerWidth : 0) * parsed.value / 100;
        case 'vh': return (typeof window !== 'undefined' ? window.innerHeight : 0) * parsed.value / 100;
        default: return 0;
    }
}

function computeWidths(st) {
    const styles = st.styles;
    const widths = new Array(st.columns.length);
    const minWidths = new Array(st.columns.length);
    const pad = styles.headerPadL + styles.headerPadR;
    const iconReserve = styles.headerGap + styles.sortSize;
    for (let i = 0; i < st.columns.length; i++) {
        const col = st.columns[i];
        const filterReserve = col.menuFilter
            ? (styles.filterTriggerSize || 0) + (col.sortable ? styles.headerGap : 0)
            : 0;
        const sortReserve = col.sortable ? iconReserve : 0;
        const minWidth = pad + sortReserve + filterReserve;
        minWidths[i] = minWidth;
        const override = st.overrides.get(col.key);
        let width = override > 0 ? override : resolveColumnWidth(st, col.width);
        if (!(width > 0)) {
            st.ctx.font = styles.headerFont.css;
            let textWidth = st.ctx.measureText(col.title || '').width;
            if (col.subtitle) {
                const subFont = styles.subtitleFont && styles.subtitleFont.css ? styles.subtitleFont.css : styles.headerFont.css;
                st.ctx.font = subFont;
                const subtitleWidth = st.ctx.measureText(col.subtitle).width;
                if (subtitleWidth > textWidth) textWidth = subtitleWidth;
            }
            width = Math.max(minWidth, pad + textWidth + sortReserve + filterReserve);
        }
        widths[i] = width;
    }
    st.widths = widths;
    st.minWidths = minWidths;
}

function ensureLayout(st) {
    const styles = st.styles;
    if (!styles) return;
    let hasSubtitle = false;
    for (let i = 0; i < st.columns.length; i++) {
        if (st.columns[i].subtitle) { hasSubtitle = true; break; }
    }
    const headerHeight = hasSubtitle && styles.headerTwoLineHeight > 0
        ? styles.headerTwoLineHeight
        : styles.headerHeight;
    st.headerH = headerHeight > 0 ? headerHeight : st.headerH;
    st.rowHeight = styles.rowHeight > 0 ? styles.rowHeight : st.rowHeight;
    computeWidths(st);
    st.selectionWidth = st.selectionMode === 2 && styles.selectWidth > 0 ? styles.selectWidth : 0;
    st.layout = layoutColumns(st.widths, st.columns.map((c) => c.frozen), st.columns.map((c) => c.frozenRight));
    if (st.selectionWidth > 0) {
        st.layout.lefts = st.layout.lefts.map((x) => x + st.selectionWidth);
        st.layout.frozenWidth += st.selectionWidth;
        st.layout.totalWidth += st.selectionWidth;
    }
    st.layout.selectionWidth = st.selectionWidth;
    st.layout.viewportWidth = st.cssW;
    if (st.els.menus) {
        const headerH = Math.round(st.headerH);
        if (st.menusH !== headerH) {
            st.els.menus.style.height = headerH + 'px';
            st.menusH = headerH;
        }
    }
    if (st.filterDirty) {
        st.filterDirty = false;
        let filterH = 0;
        const strip = st.els.filters;
        const cells = strip ? strip.children : null;
        if (cells && cells.length > 0) {
            positionOverlays(st);
            for (let i = 0; i < cells.length; i++) {
                const height = cells[i].offsetHeight || 0;
                if (height > filterH) filterH = height;
            }
        }
        st.filterH = filterH;
        if (strip) {
            strip.style.top = st.headerH + 'px';
            strip.style.height = filterH + 'px';
        }
    }
    let hasActions = false;
    const editorLayer = st.els.editorHost;
    if (editorLayer) {
        for (let i = 0; i < editorLayer.children.length; i++) {
            if (editorLayer.children[i].hasAttribute('data-flare-cgd-edit-actions')) {
                hasActions = true;
                break;
            }
        }
    }
    if (st.els.spacer) {
        st.els.spacer.style.width = Math.max(0, st.layout.totalWidth + (hasActions ? ROW_ACTIONS_WIDTH + 8 : 0)) + 'px';
        st.els.spacer.style.height = Math.max(0, st.headerH + st.filterH + st.rowCount * st.rowHeight) + 'px';
    }
    st.scrollLeft = st.els.scroller.scrollLeft;
    st.scrollTop = st.els.scroller.scrollTop;
}

function drawFrame(st) {
    if (st.disposed || !st.ready) return;
    if (!st.styles) refreshThemeState(st);
    if (!st.styles) return;
    syncCanvasSize(st);
    ensureLayout(st);
    positionOverlays(st);
    // Position and measure the editors before painting: draw() masks the cells they cover, so the
    // mask must match this frame's visibility.
    positionEditors(st);
    requestWindowIfNeeded(st);
    draw(st);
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
    // The window arrives as one payload of display texts and semantic cell states; an array of two
    // arrays also works, so either JSON property casing is accepted.
    st.dotNet.invokeMethodAsync('RequestCanvasWindowData', r0, r1 - r0, c0, c1 - c0)
        .then((data) => {
            st.inFlight = false;
            if (st.disposed) return;
            const cells = Array.isArray(data) ? data[0] : (data && (data.texts ?? data.Texts));
            const states = Array.isArray(data) ? data[1] : (data && (data.states ?? data.States));
            if (revision === st.revision && Array.isArray(cells)) {
                st.rows = { r0, r1, c0, c1, cells, states: Array.isArray(states) ? states : null, revision };
                updateActiveAria(st);
            }
            scheduleDraw(st);
        }, () => { st.inFlight = false; });
}
