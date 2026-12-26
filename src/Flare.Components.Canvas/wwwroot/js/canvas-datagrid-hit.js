// Pointer hit testing, hover state, selection clamping and the active-cell aria mirror of the
// canvas data grid. Shared by the pointer/keyboard module and the renderer.

import { columnAt, columnX, normalizeRange } from './canvas-datagrid-geometry.js';
import { selectionEnabled } from './canvas-datagrid-draw.js';

export function pointToCell(st, clientX, clientY) {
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
    const selectionWidth = st.selectionWidth || 0;
    if (x < selectionWidth) {
        if (y < st.headerH) return { part: 'select-header', x, y };
        if (y < bodyTop) return { part: 'select-filter', x, y };
        if (st.rowHeight <= 0) return null;
        const row = Math.floor((scrollTop + (y - bodyTop)) / st.rowHeight);
        if (row < 0 || row >= st.rowCount) return null;
        return { part: 'select-body', row, x, y };
    }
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

export function nearResizeHandle(st, cell) {
    if (!cell || cell.part !== 'header' || !st.styles) return false;
    const column = st.columns[cell.col];
    if (!column || !column.resizable) return false;
    const handle = st.styles.resizeSize;
    if (!(handle > 0)) return false;
    const right = columnX(cell.col, st.scrollLeft, st.layout) + st.widths[cell.col];
    return cell.x >= right - handle && cell.x <= right;
}

export function clearHover(st, schedule) {
    if (st.hoverKey === '' && !st.pointer) return;
    st.hoverKey = '';
    st.hover = { part: '', row: -1, col: -1, nearHandle: false };
    st.els.scroller.style.cursor = '';
    schedule();
}

export function updateHover(st, e, schedule) {
    const cell = pointToCell(st, e.clientX, e.clientY);
    const near = nearResizeHandle(st, cell);
    const part = cell ? cell.part : '';
    const col = cell && cell.part === 'header' ? cell.col : -1;
    const row = cell && (cell.part === 'body' || cell.part === 'select-body') ? cell.row : -1;
    const key = part + '|' + row + '|' + col + '|' + (near ? 1 : 0);
    if (key === st.hoverKey) return;
    st.hoverKey = key;
    st.hover = { part, row, col, nearHandle: near };
    const column = col >= 0 ? st.columns[col] : null;
    const selectPart = part === 'select-header' || part === 'select-body';
    st.els.scroller.style.cursor = near ? 'col-resize'
        : (selectPart || (part === 'header' && column && column.sortable) ? 'pointer' : '');
    schedule();
}

export function selectable(st, col) {
    const column = st.columns[col];
    return !!column && column.selectable;
}

export function firstSelectableColumn(st, from, dir) {
    for (let c = from; c >= 0 && c < st.columns.length; c += dir) {
        if (selectable(st, c)) return c;
    }
    return -1;
}

export function clampSelection(st) {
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

export function updateActiveAria(st) {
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
    el.setAttribute('aria-colindex', String(selection.focusCol + 1 + (st.selectionMode === 2 ? 1 : 0)));
    el.textContent = cellText(st, selection.focusRow, selection.focusCol);
    if (el.id) scroller.setAttribute('aria-activedescendant', el.id);
}

function cellText(st, row, col) {
    const data = st.rows;
    if (!data || data.revision !== st.revision) return '';
    if (row < data.r0 || row >= data.r1 || col < data.c0 || col >= data.c1) return '';
    const text = data.cells[(row - data.r0) * (data.c1 - data.c0) + (col - data.c0)];
    return typeof text === 'string' ? text : '';
}

export function selectAllInState(st) {
    if (!selectionEnabled(st) || st.rowCount <= 0 || st.columns.length === 0) return false;
    const firstCol = firstSelectableColumn(st, 0, 1);
    const lastCol = firstSelectableColumn(st, st.columns.length - 1, -1);
    if (firstCol < 0 || lastCol < 0) return false;
    const selection = st.selection;
    selection.active = true;
    selection.anchorRow = 0;
    selection.anchorCol = firstCol;
    selection.focusRow = st.rowCount - 1;
    selection.focusCol = lastCol;
    updateActiveAria(st);
    return true;
}

export function getSelectionRangeInState(st) {
    if (!selectionEnabled(st) || !st.selection.active || st.rowCount <= 0 || st.columns.length === 0) return null;
    const selection = st.selection;
    const range = normalizeRange(selection.anchorRow, selection.anchorCol, selection.focusRow, selection.focusCol);
    return [range.firstRow, range.firstCol, range.lastRow, range.lastCol];
}
