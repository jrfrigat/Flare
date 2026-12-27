// Positions the DOM layers the canvas cannot draw: the simple filter strip under the header, the
// menu filter triggers over the header cells, and the typed editors and row actions of an edited
// cell or row. Every position comes from the same column layout the canvas draws with.

import { columnX } from './canvas-datagrid-geometry.js';

// Cell editors sit in the DOM above the canvas, so the renderer must not paint the old content of
// the cells they cover. The mask is numeric and reused per frame: row * stride + col, allocated
// only while an editor is actually visible.
const EDIT_COL_STRIDE = 65536;

export function isCellEdited(st, row, col) {
    return !!st.editCells && st.editCells.has(row * EDIT_COL_STRIDE + col);
}

export function isRowEditing(st, row) {
    return !!st.editRows && st.editRows.has(row);
}

// Positions by left/top rather than transform: a transformed ancestor becomes the containing block
// of position:fixed children, which would trap the FlarePopup of a select, date or filter field
// inside the overlay cell instead of the viewport.
function setPosition(el, x, y) {
    if (el._cgx === x && el._cgy === y) return;
    el._cgx = x;
    el._cgy = y;
    el.style.left = x + 'px';
    el.style.top = y + 'px';
}

function setWidth(el, width) {
    if (el._cgw === width) return;
    el._cgw = width;
    el.style.width = Math.max(0, width) + 'px';
}

function setHeight(el, height) {
    if (el._cgh === height) return;
    el._cgh = height;
    el.style.height = Math.max(0, height) + 'px';
}

function setVisible(el, visible) {
    const flag = visible ? 1 : 0;
    if (el._cgv === flag) return;
    el._cgv = flag;
    el.style.visibility = visible ? 'visible' : 'hidden';
}

function setClipPath(el, clipPath) {
    const value = clipPath || '';
    if (el._cgclip === value) return;
    el._cgclip = value;
    el.style.clipPath = value;
}

function round2(value) {
    return Math.round(value * 100) / 100;
}

function applyFrozenStyle(el, frozen) {
    const flag = frozen ? 1 : 0;
    if (el._cgz === flag) return;
    el._cgz = flag;
    el.style.zIndex = frozen ? '2' : '';
}

function isPinned(st, index) {
    if (index < st.layout.frozenCount) return true;
    return st.layout.trailingCount > 0 && index >= st.layout.trailingStart;
}

// Horizontal band of the body not covered by either frozen block.
function scrollBand(st) {
    const frozenWidth = Math.min(st.layout.frozenWidth, st.cssW);
    const trailingCount = st.layout.trailingCount || 0;
    const trailingWidth = trailingCount > 0 ? st.layout.trailingWidth : 0;
    const trailingX = trailingCount > 0
        ? columnX(st.layout.trailingStart, st.scrollLeft, st.layout)
        : st.cssW;
    return {
        frozenWidth,
        trailingWidth,
        scrollRight: trailingCount > 0 ? Math.max(frozenWidth, Math.min(st.cssW, trailingX)) : st.cssW,
    };
}

export function positionOverlays(st) {
    positionFilterCells(st);
    positionMenuCells(st);
}

function positionFilterCells(st) {
    const strip = st.els.filters;
    if (!strip) return;
    const cells = strip.children;
    for (let i = 0; i < cells.length; i++) {
        const cell = cells[i];
        const index = Number(cell.getAttribute('data-flare-cgd-col'));
        if (!(index >= 0 && index < st.columns.length)) {
            setVisible(cell, false);
            continue;
        }
        const x = columnX(index, st.scrollLeft, st.layout);
        const width = st.widths[index];
        setWidth(cell, width);
        setPosition(cell, x, 0);
        setVisible(cell, x + width > 0 && x < st.cssW);
        const frozen = isPinned(st, index);
        applyFrozenStyle(cell, frozen);
        if (frozen && st.styles) {
            if (cell._cgbg !== st.styles.filterBg) {
                cell.style.backgroundColor = st.styles.filterBg;
                cell._cgbg = st.styles.filterBg;
            }
        }
    }
}

// A menu cell spans its column's header; the trigger sits at the header's trailing padding edge.
// Scrollable cells are hidden while their trigger lies under the frozen columns or outside the
// viewport, so a scrolling trigger never paints over a frozen header cell.
function positionMenuCells(st) {
    const strip = st.els.menus;
    if (!strip || !st.styles) return;
    const cells = strip.children;
    const triggerSize = st.styles.filterTriggerSize || 0;
    const padR = st.styles.headerPadR || 0;
    const { frozenWidth, scrollRight } = scrollBand(st);
    for (let i = 0; i < cells.length; i++) {
        const cell = cells[i];
        const index = Number(cell.getAttribute('data-flare-cgd-col'));
        if (!(index >= 0 && index < st.columns.length)) {
            setVisible(cell, false);
            continue;
        }
        if (cell._cgpr !== padR) {
            cell.style.paddingRight = padR + 'px';
            cell._cgpr = padR;
        }
        const x = columnX(index, st.scrollLeft, st.layout);
        const width = st.widths[index];
        setWidth(cell, width);
        setPosition(cell, x, 0);
        const frozen = isPinned(st, index);
        let visible;
        if (frozen) {
            visible = x + width > 0 && x < st.cssW;
        } else {
            const triggerLeft = x + width - padR - triggerSize;
            visible = triggerLeft >= frozenWidth && triggerLeft + triggerSize <= scrollRight && x + width > frozenWidth;
        }
        setVisible(cell, visible);
        applyFrozenStyle(cell, frozen);
    }
}

// The editors and row actions live in the editor layer; each child names its displayed row and,
// for a cell editor, its column. Actions stick to the trailing viewport edge on the row's line.
// A cell editor is never hidden with visibility: hiding a focused control blurs it, and the
// browser's focusout commits the edit when the row scrolls out of view. It stays positioned at
// its cell and is clipped with clip-path to the body viewport and the visible scroll band instead,
// so it keeps focus and reappears intact when scrolled back. Visible cell editors and the rows in
// inline/batch edit are collected into the renderer's mask so draw() leaves their cells blank while
// the DOM editor covers them.
export function positionEditors(st) {
    const layer = st.els.editorHost;
    if (st.editCells) st.editCells.clear();
    if (st.editRows) st.editRows.clear();
    if (!layer || !st.layout || !st.widths) return;
    const bodyTop = st.headerH + st.filterH;
    const { frozenWidth, scrollRight } = scrollBand(st);
    for (let i = 0; i < layer.children.length; i++) {
        const el = layer.children[i];
        const rowAttr = el.getAttribute('data-flare-cgd-edit-row');
        const row = rowAttr == null ? -1 : Number(rowAttr);
        if (!(row >= 0 && row < st.rowCount) || st.rowHeight <= 0) {
            setVisible(el, false);
            continue;
        }
        const y = bodyTop + row * st.rowHeight - st.scrollTop;
        const rowVisible = y + st.rowHeight > bodyTop && y < st.cssH;
        if (rowVisible && el.hasAttribute('data-flare-cgd-row-editing')) {
            (st.editRows || (st.editRows = new Set())).add(row);
        }
        if (el.hasAttribute('data-flare-cgd-edit-actions')) {
            if (!rowVisible) {
                setVisible(el, false);
                continue;
            }
            // Row actions sit after the last column, like the DOM grid's edit-actions column; the
            // spacer widens while an action exists so the scroller can reach it.
            const width = el.offsetWidth || 0;
            const x = st.layout.totalWidth + 4 - st.scrollLeft;
            setPosition(el, x, y);
            setHeight(el, st.rowHeight);
            setVisible(el, x < st.cssW && x + width > 0);
            continue;
        }
        const colAttr = el.getAttribute('data-flare-cgd-edit-col');
        const col = colAttr == null ? -1 : Number(colAttr);
        if (!(col >= 0 && col < st.columns.length)) {
            setVisible(el, false);
            continue;
        }
        const frozen = isPinned(st, col);
        const x = columnX(col, st.scrollLeft, st.layout);
        const width = st.widths[col];
        const bandLeft = frozen ? 0 : frozenWidth;
        const bandRight = frozen ? st.cssW : scrollRight;
        const visible = rowVisible && x + width > bandLeft && x < bandRight;
        if (st.styles) {
            const padL = st.styles.cellPadL;
            const padR = st.styles.cellPadR;
            if (el._cgpl !== padL || el._cgpr !== padR) {
                el.style.paddingLeft = padL + 'px';
                el.style.paddingRight = padR + 'px';
                el._cgpl = padL;
                el._cgpr = padR;
            }
        }
        setPosition(el, x, y);
        setWidth(el, width);
        setHeight(el, st.rowHeight);
        applyFrozenStyle(el, frozen);
        let clip = '';
        if (!visible) {
            clip = 'inset(0px 100% 0px 0px)';
        } else {
            const clipTop = Math.max(0, bodyTop - y);
            const clipRight = Math.max(0, x + width - bandRight);
            const clipBottom = Math.max(0, y + st.rowHeight - st.cssH);
            const clipLeft = Math.max(0, bandLeft - x);
            if (clipTop > 0 || clipRight > 0 || clipBottom > 0 || clipLeft > 0) {
                clip = 'inset(' + round2(clipTop) + 'px ' + round2(clipRight) + 'px '
                    + round2(clipBottom) + 'px ' + round2(clipLeft) + 'px)';
            }
        }
        setClipPath(el, clip);
        setVisible(el, true);
        if (visible) (st.editCells || (st.editCells = new Set())).add(row * EDIT_COL_STRIDE + col);
    }
}

// Focuses the first control of an overlay editor once Blazor has rendered it; a deferred edit
// (Enter/Tab after a commit) polls a few frames until the new cell element exists.
export function focusEditorWhenReady(st, row, col, selectAll) {
    if (st.disposed) return;
    let attempts = 0;
    const tryFocus = () => {
        if (st.disposed || !st.els.editorHost) return;
        const cell = st.els.editorHost.querySelector(
            '[data-flare-cgd-editor-cell][data-flare-cgd-edit-row="' + row + '"][data-flare-cgd-edit-col="' + col + '"]');
        if (cell) {
            focusControl(cell, selectAll);
            return;
        }
        if (++attempts < 60) requestAnimationFrame(tryFocus);
    };
    requestAnimationFrame(tryFocus);
}

function focusControl(cell, selectAll) {
    const target = cell.querySelector(
        'input:not([type="hidden"]):not([disabled]), textarea:not([disabled]), select:not([disabled]), ' +
        'button:not([disabled]), [role="combobox"]:not([aria-disabled="true"]), [tabindex]:not([tabindex="-1"])');
    if (!target || typeof target.focus !== 'function') return;
    try {
        target.focus({ preventScroll: true });
        if (selectAll && target instanceof HTMLInputElement && target.select
            && (target.type === 'text' || target.type === 'number' || target.type === 'search' || target.type === '')) {
            target.select();
        }
    } catch (_) { /* focus can be refused while the editor is being replaced */ }
}
