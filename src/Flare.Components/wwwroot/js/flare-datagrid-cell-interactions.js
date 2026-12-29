// Delegated cell interactions for FlareDataGrid: range selection, cell activation (click) and cell
// editor focus/blur hooks. One listener set on the table resolves cells from data-flare-row and the
// td[role="gridcell"] order, previews the selection locally while dragging, and reports the final
// selection, clicks and editor blur to .NET once instead of wiring Blazor handlers on every cell.
import { listen, registry } from './flare-dom.js';

const RANGE = 'flare-datagrid__cell--preview-range';
const ACTIVE = 'flare-datagrid__cell--preview-active';
const SELECT_MODE = 'flare-datagrid--cell-select';
const teardowns = registry();

const inOverlay = node => {
    if (!(node instanceof Element)) return false;
    if (node.closest('[data-flare-top-layer], [data-flare-popup-layer]')) return true;
    if (node.closest('[role="dialog"], [role="listbox"], [role="menu"], [role="tree"]')) return true;
    try { return !!node.closest(':popover-open'); } catch (_) { return false; }
};

const hasOpenOverlay = () => {
    const isVisible = el => {
        const rect = el.getBoundingClientRect();
        return rect.width > 0 && rect.height > 0;
    };
    const candidates = document.querySelectorAll(
        '[data-flare-popup-layer], [data-flare-top-layer], [role="dialog"], [role="listbox"], [role="menu"]');
    for (const el of candidates) {
        if (isVisible(el)) return true;
    }
    try {
        const popovers = document.querySelectorAll(':popover-open');
        for (const el of popovers) {
            if (isVisible(el)) return true;
        }
        return false;
    } catch (_) {
        return false;
    }
};

export const FlareDataGridCellInteractions = {
    init(table, dotNetRef) {
        if (!table || !dotNetRef) return;
        teardowns.drop(table);

        let dragging = false;
        let shift = false;
        let startRow = -1;
        let startCol = -1;
        let anchorRow = -1;
        let anchorCol = -1;
        let focusRow = -1;
        let focusCol = -1;
        let pressRow = -1;
        let pressCol = -1;
        let dragMoved = false;
        let suppressClickUntil = 0;
        let activeEditor = null;
        const previewCells = [];
        let previewActive = null;

        const invoke = (name, ...args) => {
            try {
                dotNetRef.invokeMethodAsync(name, ...args).catch(() => { });
            } catch (_) { }
        };

        const cellOf = (target, selectableOnly) => {
            if (!target || !target.closest) return null;
            const cell = target.closest('td[role="gridcell"]');
            if (!cell || !table.contains(cell)) return null;
            if (selectableOnly && cell.hasAttribute('data-flare-no-select')) return null;
            const row = cell.closest('tr[data-flare-row]');
            if (!row) return null;
            const rowIndex = Number(row.dataset.flareRow);
            if (!Number.isFinite(rowIndex)) return null;
            let colIndex = 0;
            const children = row.children;
            for (let i = 0; i < children.length; i++) {
                const td = children[i];
                if (td.getAttribute('role') !== 'gridcell') continue;
                if (td === cell) return { row: rowIndex, col: colIndex };
                colIndex++;
            }
            return null;
        };

        const clearPreview = () => {
            for (let i = 0; i < previewCells.length; i++) previewCells[i].classList.remove(RANGE);
            previewCells.length = 0;
            if (previewActive) previewActive.classList.remove(ACTIVE);
            previewActive = null;
        };

        const paintPreview = () => {
            clearPreview();
            if (!dragging || anchorRow < 0 || focusRow < 0) return;
            const r0 = Math.min(anchorRow, focusRow);
            const r1 = Math.max(anchorRow, focusRow);
            const c0 = Math.min(anchorCol, focusCol);
            const c1 = Math.max(anchorCol, focusCol);
            const rows = table.querySelectorAll('tr[data-flare-row]');
            for (let i = 0; i < rows.length; i++) {
                const row = rows[i];
                const rowIndex = Number(row.dataset.flareRow);
                if (!Number.isFinite(rowIndex) || rowIndex < r0 || rowIndex > r1) continue;
                let colIndex = 0;
                const children = row.children;
                for (let j = 0; j < children.length; j++) {
                    const cell = children[j];
                    if (cell.getAttribute('role') !== 'gridcell') continue;
                    if (colIndex > c1) break;
                    if (colIndex >= c0 && !cell.hasAttribute('data-flare-no-select')) {
                        cell.classList.add(RANGE);
                        previewCells.push(cell);
                        if (rowIndex === focusRow && colIndex === focusCol) {
                            cell.classList.add(ACTIVE);
                            previewActive = cell;
                        }
                    }
                    colIndex++;
                }
            }
        };

        const finish = commit => {
            if (!dragging) return;
            const sr = startRow;
            const sc = startCol;
            const fr = focusRow;
            const fc = focusCol;
            const useShift = shift;
            const moved = sr !== fr || sc !== fc;
            dragging = false;
            clearPreview();
            if (moved) suppressClickUntil = performance.now() + 200;
            if (!commit || !table.classList.contains(SELECT_MODE)) return;
            invoke('OnCellRangeSelected', sr, sc, fr, fc, useShift);
        };

        const onMouseDown = e => {
            if (e.button !== 0) return;
            const hit = cellOf(e.target, false);
            if (!hit) return;
            pressRow = hit.row;
            pressCol = hit.col;
            dragMoved = false;
            if (!table.classList.contains(SELECT_MODE)) return;
            const cell = cellOf(e.target, true);
            if (!cell) return;
            if (dragging) finish(true);
            startRow = cell.row;
            startCol = cell.col;
            focusRow = cell.row;
            focusCol = cell.col;
            shift = e.shiftKey;
            const allSelected = table.dataset.flareCellAll === '1';
            const savedRow = table.dataset.flareCellAnchorRow;
            const savedCol = table.dataset.flareCellAnchorCol;
            if (allSelected || !shift || savedRow === undefined || savedCol === undefined || Number(savedRow) < 0) {
                anchorRow = startRow;
                anchorCol = startCol;
            } else {
                anchorRow = Number(savedRow);
                anchorCol = Number(savedCol);
            }
            dragging = true;
            paintPreview();
        };

        const onMouseOver = e => {
            if (dragging) {
                const cell = cellOf(e.target, true);
                if (!cell || (cell.row === focusRow && cell.col === focusCol)) return;
                focusRow = cell.row;
                focusCol = cell.col;
                paintPreview();
                return;
            }
            if (pressRow >= 0) {
                const hit = cellOf(e.target, false);
                if (hit && (hit.row !== pressRow || hit.col !== pressCol)) dragMoved = true;
            }
        };

        const onMouseUp = e => {
            if (e && e.type === 'mouseup' && e.button !== 0) return;
            if (dragging) finish(true);
            if (dragMoved) suppressClickUntil = performance.now() + 200;
            pressRow = -1;
            pressCol = -1;
            dragMoved = false;
        };

        const onMouseLeave = () => {
            if (dragging) finish(true);
            pressRow = -1;
            pressCol = -1;
        };

        const onClick = e => {
            if (performance.now() <= suppressClickUntil) return;
            const target = e.target;
            if (target && target.closest && target.closest('.flare-datagrid__edit-input')) return;
            const cell = cellOf(target, false);
            if (!cell) return;
            invoke('OnCellActivated', cell.row, cell.col, e.detail > 0 ? e.detail : 1,
                !!e.shiftKey, !!e.ctrlKey, !!e.altKey, !!e.metaKey);
        };

        const onFocusIn = e => {
            const target = e.target;
            const editor = target && target.closest ? target.closest('.flare-datagrid__edit-input') : null;
            if (!editor || !table.contains(editor)) return;
            const cell = cellOf(editor, false);
            if (cell) activeEditor = { editor, row: cell.row, col: cell.col };
        };

        const onFocusOut = e => {
            const from = e.target;
            const editor = from && from.closest ? from.closest('.flare-datagrid__edit-input') : null;
            if (!editor || !table.contains(editor)) return;
            const to = e.relatedTarget;
            if (to && to.nodeType === 1) {
                if (editor.contains(to) || inOverlay(to)) return;
            }
            const cell = activeEditor && activeEditor.editor === editor ? activeEditor : cellOf(editor, false);
            if (!cell) return;
            invoke('OnCellEditBlur', cell.row, cell.col);
        };

        // Capture the editor keys before the browser moves focus (Tab) or a nested control sees them.
        // An open picker/select popup keeps its own Enter/Escape handling.
        const onKeyDown = e => {
            if (e.isComposing || e.ctrlKey || e.altKey || e.metaKey) return;
            const target = e.target;
            if (!target || !target.closest || !target.closest('.flare-datagrid__edit-input')) return;
            if (e.key !== 'Escape' && e.key !== 'Enter' && e.key !== 'Tab') return;
            if (hasOpenOverlay()) return;
            e.preventDefault();
            e.stopPropagation();
            invoke('OnCellEditorKey', e.key, !!e.shiftKey);
        };

        const disposers = [
            listen(table, 'mousedown', onMouseDown),
            listen(table, 'mouseover', onMouseOver),
            listen(table, 'mouseleave', onMouseLeave),
            listen(table, 'click', onClick),
            listen(table, 'focusin', onFocusIn),
            listen(table, 'focusout', onFocusOut),
            listen(table, 'keydown', onKeyDown, true),
            listen(window, 'mouseup', onMouseUp),
        ];
        teardowns.keep(table, () => {
            finish(false);
            for (const dispose of disposers) dispose();
        });
    },
    focusEditor(table) {
        if (!table) return;
        const wrapper = table.querySelector('.flare-datagrid__edit-input');
        if (!wrapper) return;
        const target = wrapper.querySelector(
            'input:not([type="hidden"]):not([disabled]), textarea:not([disabled]), select:not([disabled]), button:not([disabled]), [tabindex]:not([tabindex="-1"])');
        if (!target || typeof target.focus !== 'function') return;
        try {
            target.focus();
            if (target instanceof HTMLInputElement && target.select
                && (target.type === 'text' || target.type === 'number' || target.type === 'search' || target.type === '')) {
                target.select();
            }
        } catch (_) { }
    },
    dispose(table) {
        teardowns.drop(table);
    },
};
