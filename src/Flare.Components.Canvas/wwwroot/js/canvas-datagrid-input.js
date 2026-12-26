// Pointer, keyboard and edit interaction for the canvas data grid. The scroller receives selection,
// sorting, resizing, navigation and the edit gestures; the editor layer supplies the typed editors
// and intercepts Enter/Tab/Escape while a single cell is edited. .NET owns the edit state and returns
// a status array describing where focus goes next.

import { columnAt, columnX, normalizeRange, scrollToShow } from './canvas-datagrid-geometry.js';
import { selectionEnabled } from './canvas-datagrid-draw.js';
import { focusEditorWhenReady } from './canvas-datagrid-overlay.js';

const inOverlay = (node) => {
    if (!(node instanceof Element)) return false;
    if (node.closest('[data-flare-top-layer], [data-flare-popup-layer]')) return true;
    if (node.closest('[role="dialog"], [role="listbox"], [role="menu"], [role="tree"]')) return true;
    try { return !!node.closest(':popover-open'); } catch (_) { return false; }
};

const hasOpenOverlay = () => {
    const candidates = document.querySelectorAll(
        '[data-flare-popup-layer], [data-flare-top-layer], [role="dialog"], [role="listbox"], [role="menu"]');
    for (let i = 0; i < candidates.length; i++) {
        if (candidates[i].getClientRects().length > 0) return true;
    }
    try { return !!document.querySelector(':popover-open'); } catch (_) { return false; }
};

function invoke(st, name, ...args) {
    try {
        return st.dotNet.invokeMethodAsync(name, ...args).catch(() => undefined);
    } catch (_) {
        return Promise.resolve(undefined);
    }
}

export function bindInput(st, schedule) {
    const listen = (target, type, handler, options) => {
        target.addEventListener(type, handler, options);
        st.cleanups.push(() => target.removeEventListener(type, handler, options));
    };
    const scroller = st.els.scroller;
    listen(scroller, 'pointerdown', (e) => onPointerDown(st, e, schedule));
    listen(scroller, 'pointermove', (e) => onPointerMove(st, e, schedule));
    listen(scroller, 'pointerup', (e) => onPointerUp(st, e, schedule));
    listen(scroller, 'pointercancel', (e) => onPointerCancel(st, e, schedule));
    listen(scroller, 'pointerleave', () => clearHover(st, schedule));
    listen(scroller, 'dblclick', (e) => onDoubleClick(st, e, schedule));
    listen(scroller, 'keydown', (e) => onKeyDown(st, e, schedule));

    const editorHost = st.els.editorHost;
    if (editorHost) {
        listen(editorHost, 'keydown', (e) => onEditorKeyDown(st, e, schedule), true);
        listen(editorHost, 'focusout', (e) => onEditorFocusOut(st, e, schedule));
    }
}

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

function clearHover(st, schedule) {
    if (st.hoverKey === '' && !st.pointer) return;
    st.hoverKey = '';
    st.hover = { part: '', row: -1, col: -1, nearHandle: false };
    st.els.scroller.style.cursor = '';
    schedule();
}

function updateHover(st, e, schedule) {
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
    schedule();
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
    el.setAttribute('aria-colindex', String(selection.focusCol + 1));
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

function setSelectionCell(st, row, col) {
    const selection = st.selection;
    selection.active = true;
    selection.anchorRow = selection.focusRow = Math.max(0, Math.min(st.rowCount - 1, row));
    selection.anchorCol = selection.focusCol = Math.max(0, Math.min(st.columns.length - 1, col));
    updateActiveAria(st);
}

function onPointerDown(st, e, schedule) {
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
            schedule();
            return;
        }
        st.pointer = { kind: 'header', col: cell.col, pointerId: e.pointerId };
        return;
    }
    if (cell.part !== 'body') return;
    st.pointer = { kind: 'body', row: cell.row, col: cell.col, startX: e.clientX, startY: e.clientY, moved: false, pointerId: e.pointerId };
    try { st.els.scroller.setPointerCapture(e.pointerId); } catch (_) { /* pointer capture is optional */ }
    const selection = st.selection;
    if (selectionEnabled(st)) {
        if (selectable(st, cell.col)) {
            const wasActive = selection.active;
            selection.active = true;
            if (e.shiftKey && wasActive) {
                selection.focusRow = cell.row;
                selection.focusCol = cell.col;
            } else {
                selection.anchorRow = selection.focusRow = cell.row;
                selection.anchorCol = selection.focusCol = cell.col;
            }
            updateActiveAria(st);
        }
    } else {
        selection.active = true;
        selection.anchorRow = selection.focusRow = cell.row;
        selection.anchorCol = selection.focusCol = cell.col;
        updateActiveAria(st);
    }
    schedule();
    e.preventDefault();
}

function onPointerMove(st, e, schedule) {
    if (st.resizing) {
        const dx = e.clientX - st.resizing.startX;
        const width = Math.max(st.resizing.minWidth, st.resizing.startWidth + dx);
        if (width !== st.widths[st.resizing.col]) {
            st.overrides.set(st.resizing.key, width);
            schedule();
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
                schedule();
                updateActiveAria(st);
            }
        }
        return;
    }
    updateHover(st, e, schedule);
}

function onPointerUp(st, e, schedule) {
    if (st.resizing) {
        const resizing = st.resizing;
        st.resizing = null;
        try { st.els.scroller.releasePointerCapture(resizing.pointerId); } catch (_) { /* capture may be gone */ }
        schedule();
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
            invoke(st, 'OnCanvasSort', pointer.col, e.shiftKey);
        }
    } else if (pointer.kind === 'body' && cell && cell.part === 'body' && !pointer.moved) {
        invoke(st, 'OnCanvasRowClick', cell.row);
    }
}

function onPointerCancel(st, e, schedule) {
    if (st.resizing) st.resizing = null;
    if (st.pointer) {
        try { st.els.scroller.releasePointerCapture(st.pointer.pointerId); } catch (_) { /* capture may be gone */ }
        st.pointer = null;
    }
    clearHover(st, schedule);
    schedule();
}

function onDoubleClick(st, e, schedule) {
    const cell = pointToCell(st, e.clientX, e.clientY);
    if (!cell || cell.part !== 'body') return;
    const column = st.columns[cell.col];
    if (!column || !column.editable) return;
    e.preventDefault();
    beginEdit(st, cell.row, cell.col, null, schedule);
}

function onKeyDown(st, e, schedule) {
    const ctrl = e.ctrlKey || e.metaKey;
    const selection = st.selection;
    if (e.key === 'Escape' && !ctrl) {
        if (!selection.active || !selectionEnabled(st)) return;
        e.preventDefault();
        selection.active = false;
        selection.anchorRow = selection.anchorCol = selection.focusRow = selection.focusCol = 0;
        updateActiveAria(st);
        schedule();
        return;
    }
    if (ctrl && (e.key === 'c' || e.key === 'C')) {
        if (!selectionEnabled(st) || !selection.active || st.rowCount <= 0 || st.columns.length === 0) return;
        e.preventDefault();
        const range = normalizeRange(selection.anchorRow, selection.anchorCol, selection.focusRow, selection.focusCol);
        invoke(st, 'OnCanvasCopy', range.firstRow, range.firstCol, range.lastRow, range.lastCol, e.shiftKey);
        return;
    }
    if (ctrl && (e.key === 'v' || e.key === 'V') && !e.shiftKey) {
        if (!selectionEnabled(st) || !selection.active || st.rowCount <= 0 || st.columns.length === 0) return;
        e.preventDefault();
        const range = normalizeRange(selection.anchorRow, selection.anchorCol, selection.focusRow, selection.focusCol);
        invoke(st, 'OnCanvasPaste', range.firstRow, range.firstCol);
        return;
    }
    if (ctrl && (e.key === 'a' || e.key === 'A')) {
        if (!selectAllInState(st)) return;
        e.preventDefault();
        schedule();
        return;
    }
    if ((e.key === 'F2' || e.key === 'Enter') && selection.active) {
        e.preventDefault();
        beginEdit(st, selection.focusRow, selection.focusCol, null, schedule);
        return;
    }
    if (selection.active && st.cellEditMode && !ctrl && !e.altKey && e.key.length === 1) {
        const column = st.columns[selection.focusCol];
        if (column && column.editable) {
            e.preventDefault();
            beginEdit(st, selection.focusRow, selection.focusCol, e.key, schedule);
            return;
        }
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
    schedule();
    updateActiveAria(st);
}

function beginEdit(st, row, col, initialText, schedule) {
    if (row < 0 || row >= st.rowCount) return;
    const column = st.columns[col];
    if (!column || !column.editable) return;
    const initial = typeof initialText === 'string' ? initialText : null;
    invoke(st, 'BeginCanvasEdit', row, col, initial).then((ok) => {
        if (st.disposed || !ok) return;
        setSelectionCell(st, row, col);
        schedule();
        focusEditorWhenReady(st, row, col, initial === null);
    });
}

function handleEditResult(st, result, row, col, schedule, fromBlur) {
    if (!Array.isArray(result) || result.length < 3) return;
    const status = result[0];
    const targetRow = result[1];
    const targetCol = result[2];
    if (status === 3) return;
    if (status === 0) {
        focusEditorWhenReady(st, row, col, false);
        return;
    }
    // A blur commit follows a click on something else: that target owns focus and the selection, so
    // only the closed editor is left to clear.
    if (fromBlur && status === 2) {
        schedule();
        return;
    }
    const nextRow = targetRow >= 0 ? targetRow : row;
    const nextCol = targetCol >= 0 ? targetCol : col;
    setSelectionCell(st, nextRow, nextCol);
    const target = scrollToShow(st, nextRow, nextCol);
    if (target.top !== st.els.scroller.scrollTop) st.els.scroller.scrollTop = target.top;
    if (target.left !== st.els.scroller.scrollLeft) st.els.scroller.scrollLeft = target.left;
    st.els.scroller.focus({ preventScroll: true });
    if (status === 1) focusEditorWhenReady(st, nextRow, nextCol, true);
    schedule();
}

function onEditorKeyDown(st, e, schedule) {
    if (!st.cellEditMode) return;
    if (e.isComposing || e.ctrlKey || e.altKey || e.metaKey) return;
    const target = e.target;
    const cell = target && target.closest ? target.closest('[data-flare-cgd-editor-cell]') : null;
    if (!cell || !st.els.editorHost.contains(cell)) return;
    if (e.key !== 'Escape' && e.key !== 'Enter' && e.key !== 'Tab') return;
    if (hasOpenOverlay()) return;
    e.preventDefault();
    e.stopPropagation();
    const row = Number(cell.getAttribute('data-flare-cgd-edit-row'));
    const col = Number(cell.getAttribute('data-flare-cgd-edit-col'));
    cell._cgHandled = true;
    invoke(st, 'OnCanvasEditorKey', e.key, !!e.shiftKey).then((result) => {
        if (st.disposed) return;
        if (cell._cgHandled) delete cell._cgHandled;
        handleEditResult(st, result, row, col, schedule, false);
    });
}

function onEditorFocusOut(st, e, schedule) {
    if (!st.cellEditMode) return;
    const cell = e.target && e.target.closest ? e.target.closest('[data-flare-cgd-editor-cell]') : null;
    if (!cell || cell._cgHandled || !st.els.editorHost.contains(cell)) return;
    const to = e.relatedTarget;
    if (to && to.nodeType === 1) {
        if (cell.contains(to) || st.els.editorHost.contains(to) || inOverlay(to)) return;
    }
    const row = Number(cell.getAttribute('data-flare-cgd-edit-row'));
    const col = Number(cell.getAttribute('data-flare-cgd-edit-col'));
    cell._cgHandled = true;
    invoke(st, 'OnCanvasEditorBlur', row, col).then((result) => {
        if (st.disposed) return;
        if (cell._cgHandled) delete cell._cgHandled;
        handleEditResult(st, result, row, col, schedule, true);
    });
}
