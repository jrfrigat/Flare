// Delegated mouse range selection for FlareDataGrid with CellSelection enabled. One listener set on
// the table resolves cells from data-flare-row and the td[role="gridcell"] order, previews the range
// with its own classes while dragging, and reports the final range to .NET once on mouseup or when
// the pointer leaves the table. Per-cell Blazor mouse handlers and a full grid render per entered
// cell are gone; the server applies the selection once and renders the real range classes.
import { listen, registry } from './flare-dom.js';

const RANGE = 'flare-datagrid__cell--preview-range';
const ACTIVE = 'flare-datagrid__cell--preview-active';
const SELECT_MODE = 'flare-datagrid--cell-select';
const teardowns = registry();

export const FlareDataGridCellSelection = {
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
        const previewCells = [];
        let previewActive = null;

        const cellOf = target => {
            if (!target || !target.closest) return null;
            const cell = target.closest('td[role="gridcell"]');
            if (!cell || !table.contains(cell) || cell.hasAttribute('data-flare-no-select')) return null;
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
            dragging = false;
            clearPreview();
            if (!commit || !table.classList.contains(SELECT_MODE)) return;
            try {
                dotNetRef.invokeMethodAsync('OnCellRangeSelected', sr, sc, fr, fc, useShift).catch(() => { });
            } catch (_) { }
        };

        const onMouseDown = e => {
            if (e.button !== 0 || !table.classList.contains(SELECT_MODE)) return;
            const hit = cellOf(e.target);
            if (!hit) return;
            if (dragging) finish(true);
            startRow = hit.row;
            startCol = hit.col;
            focusRow = hit.row;
            focusCol = hit.col;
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
            if (!dragging) return;
            const hit = cellOf(e.target);
            if (!hit || (hit.row === focusRow && hit.col === focusCol)) return;
            focusRow = hit.row;
            focusCol = hit.col;
            paintPreview();
        };

        const onMouseUp = e => {
            if (!dragging || (e && e.type === 'mouseup' && e.button !== 0)) return;
            finish(true);
        };

        const onMouseLeave = () => finish(true);

        const disposers = [
            listen(table, 'mousedown', onMouseDown),
            listen(table, 'mouseover', onMouseOver),
            listen(table, 'mouseleave', onMouseLeave),
            listen(window, 'mouseup', onMouseUp),
        ];
        teardowns.keep(table, () => {
            finish(false);
            for (const dispose of disposers) dispose();
        });
    },
    dispose(table) {
        teardowns.drop(table);
    },
};
