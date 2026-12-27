// Paints the visible cells, header, selection and grid lines on the canvas from the theme snapshot
// that canvas-datagrid-theme.js read from the probe. Every color and length comes from that snapshot.

import { columnX, normalizeRange } from './canvas-datagrid-geometry.js';
import { fill, isOpaque, resolveColor } from './canvas-datagrid-color.js';
import { drawBoolCell, drawCheckbox, selectAllState } from './canvas-datagrid-icons.js';
import { isCellEdited, isRowEditing } from './canvas-datagrid-overlay.js';

function alignTextX(x, width, padL, padR, textWidth, align) {
    if (align === 'end') return x + width - padR - textWidth;
    if (align === 'center') return x + padL + (width - padL - padR - textWidth) / 2;
    return x + padL;
}

// Text shortened with an ellipsis to fit maxWidth, cached per font, width and text. The canvas
// measureText call is the expensive part of a frame, and a scroll redraws the same cells often.
export function fitText(st, ctx, text, maxWidth, fontCss) {
    if (maxWidth <= 0 || !text) return { text: '', width: 0 };
    ctx.font = fontCss;
    const key = fontCss + '\u0001' + maxWidth.toFixed(2) + '\u0001' + text;
    const cached = st.textCache.get(key);
    if (cached) return cached;
    let result;
    const full = ctx.measureText(text).width;
    if (full <= maxWidth) {
        result = { text, width: full };
    } else {
        const ellipsis = '\u2026';
        const ellipsisWidth = ctx.measureText(ellipsis).width;
        let low = 0;
        let high = text.length;
        let best = '';
        let bestWidth = 0;
        if (ellipsisWidth <= maxWidth) {
            while (low <= high) {
                const mid = (low + high) >> 1;
                const candidate = text.slice(0, mid) + ellipsis;
                const width = ctx.measureText(candidate).width;
                if (width <= maxWidth) {
                    best = candidate;
                    bestWidth = width;
                    low = mid + 1;
                } else {
                    high = mid - 1;
                }
            }
        }
        result = { text: best, width: bestWidth };
    }
    if (st.textCache.size > 6000) st.textCache.clear();
    st.textCache.set(key, result);
    return result;
}

export function cellText(st, row, col) {
    const data = st.rows;
    if (!data || data.revision !== st.revision) return '';
    if (row < data.r0 || row >= data.r1 || col < data.c0 || col >= data.c1) return '';
    const text = data.cells[(row - data.r0) * (data.c1 - data.c0) + (col - data.c0)];
    return typeof text === 'string' ? text : '';
}

function inRange(st, range, row, col) {
    return range !== null && row >= range.firstRow && row <= range.lastRow
        && col >= range.firstCol && col <= range.lastCol;
}

function sortDirectionOf(st, col) {
    for (let i = 0; i < st.sort.length; i++) {
        if (st.sort[i].col === col) return st.sort[i].desc ? -1 : 1;
    }
    return 0;
}

export function cellState(st, row, col) {
    const data = st.rows;
    if (!data || !data.states || data.revision !== st.revision) return 0;
    if (row < data.r0 || row >= data.r1 || col < data.c0 || col >= data.c1) return 0;
    const value = data.states[(row - data.r0) * (data.c1 - data.c0) + (col - data.c0)];
    return typeof value === 'number' ? value : 0;
}

function drawCellText(st, ctx, row, col, x, y, state) {
    const styles = st.styles;
    const width = st.widths[col];
    const height = st.rowHeight;
    const text = cellText(st, row, col);
    if (!text) return;
    const padL = styles.cellPadL;
    const padR = styles.cellPadR;
    const maxWidth = Math.max(0, width - padL - padR);
    if (maxWidth <= 0) return;
    const fitted = fitText(st, ctx, text, maxWidth, styles.cellFont.css);
    if (!fitted.text) return;
    const color = state === 2 ? (styles.disabledCellColor || styles.mutedCellColor || styles.textColor)
        : state === 1 ? (styles.mutedCellColor || styles.textColor)
        : styles.textColor;
    ctx.fillStyle = resolveColor(color);
    ctx.textBaseline = 'middle';
    ctx.fillText(fitted.text, alignTextX(x, width, padL, padR, fitted.width, st.columns[col].align), y + height / 2);
}

function drawCell(st, ctx, row, col, x, y, range) {
    const styles = st.styles;
    const width = st.widths[col];
    const height = st.rowHeight;
    const column = st.columns[col];
    const state = cellState(st, row, col);
    const rowEditing = isRowEditing(st, row);
    const edited = isCellEdited(st, row, col);
    if (state === 2 && styles.disabledCellBg) fill(ctx, styles.disabledCellBg, x, y, width, height);
    // A DOM editor covers the cell while it is open: keep the cell's background layers, skip the
    // old text and bool icon so nothing shows through a transparent or translucent editor. A row in
    // inline/batch edit paints its own editing background over the range wash, like the DOM grid.
    if (!rowEditing && inRange(st, range, row, col) && !column.exclude) fill(ctx, styles.rangeBg, x, y, width, height);
    if (!edited) {
        let boolDrawn = false;
        if (column.bool) {
            const text = cellText(st, row, col);
            if (text === 'true' || text === 'false') {
                boolDrawn = drawBoolCell(st, ctx, x, y, width, height, column, text === 'true');
            }
        }
        if (!boolDrawn) drawCellText(st, ctx, row, col, x, y, state);
    }
    if (styles.cellBorder.width > 0) {
        fill(ctx, styles.cellBorder.color, x, y + height - styles.cellBorder.width, width, styles.cellBorder.width);
    }
    if (styles.bordered && col < st.columns.length - 1 && styles.dividerWidth > 0) {
        fill(ctx, styles.dividerColor, x + width - styles.dividerWidth, y, styles.dividerWidth, height);
    }
}

function isSelectedRow(st, row) {
    return st.selectedRows.has(row);
}

function drawStateLayers(st, ctx, row, y, fromX, toX) {
    const styles = st.styles;
    const selected = isSelectedRow(st, row);
    if (selected) fill(ctx, styles.selectedRowBg, fromX, y, toX - fromX, st.rowHeight);
    if (styles.hoverable && st.hover.row === row) {
        const layer = selected ? styles.selectedHoverLayer : styles.hoverLayer;
        if (isOpaque(layer)) fill(ctx, layer, fromX, y, toX - fromX, st.rowHeight);
    }
}

function drawRowBackground(st, ctx, row, y, fromX, toX) {
    const styles = st.styles;
    if (styles.striped && (row & 1) === 1 && isOpaque(styles.stripeBg)) {
        fill(ctx, styles.stripeBg, fromX, y, toX - fromX, st.rowHeight);
    }
    drawStateLayers(st, ctx, row, y, fromX, toX);
    if (isRowEditing(st, row) && styles.editingRowBg) {
        fill(ctx, styles.editingRowBg, fromX, y, toX - fromX, st.rowHeight);
    }
}

function drawSelectColumnBody(st, ctx, firstRow, lastRow, bodyTop) {
    const width = st.selectionWidth || 0;
    if (!(width > 0)) return;
    const styles = st.styles;
    for (let r = firstRow; r <= lastRow; r++) {
        const y = bodyTop + r * st.rowHeight - st.scrollTop;
        drawRowBackground(st, ctx, r, y, 0, width);
        if (styles.cellBorder.width > 0) {
            fill(ctx, styles.cellBorder.color, 0, y + st.rowHeight - styles.cellBorder.width, width, styles.cellBorder.width);
        }
        if (styles.bordered && styles.dividerWidth > 0) {
            fill(ctx, styles.dividerColor, width - styles.dividerWidth, y, styles.dividerWidth, st.rowHeight);
        }
        drawCheckbox(st, ctx, 0, y, width, st.rowHeight, isSelectedRow(st, r) ? 1 : 0);
    }
}

function drawFrozenColumns(st, ctx, firstRow, lastRow, bodyTop, bodyHeight, fromCol, toCol, clipX, clipWidth, trailing, range) {
    if (clipWidth <= 0 || fromCol >= toCol) return;
    const { layout, widths, rowHeight, scrollTop, scrollLeft } = st;
    const styles = st.styles;
    ctx.save();
    ctx.beginPath();
    ctx.rect(clipX, bodyTop, clipWidth, bodyHeight);
    ctx.clip();
    for (let r = firstRow; r <= lastRow; r++) {
        const y = bodyTop + r * rowHeight - scrollTop;
        const selected = isSelectedRow(st, r);
        const hovered = styles.hoverable && st.hover.row === r;
        const hoverLayer = selected ? styles.selectedHoverLayer : styles.hoverLayer;
        const rowEditing = isRowEditing(st, r);
        for (let c = fromCol; c < toCol; c++) {
            const x = trailing ? columnX(c, scrollLeft, layout) : layout.lefts[c];
            const width = widths[c];
            if (x >= clipX + clipWidth || x + width <= clipX) continue;
            if (rowEditing) {
                // The DOM editing-row cell background replaces the frozen cell's own paint, so the
                // row layers (stripe, selection, hover) and the editing tint compose as elsewhere.
                drawRowBackground(st, ctx, r, y, x, x + width);
            } else {
                fill(ctx, styles.frozenBg, x, y, width, rowHeight);
                if (selected) fill(ctx, styles.selectedRowBg, x, y, width, rowHeight);
                if (hovered && isOpaque(hoverLayer)) fill(ctx, hoverLayer, x, y, width, rowHeight);
            }
        }
        for (let c = fromCol; c < toCol; c++) {
            const x = trailing ? columnX(c, scrollLeft, layout) : layout.lefts[c];
            if (x >= clipX + clipWidth || x + widths[c] <= clipX) continue;
            drawCell(st, ctx, r, c, x, y, range);
        }
    }
    ctx.restore();
}

function drawBody(st, ctx) {
    const styles = st.styles;
    const { layout, widths, columns, rowCount, rowHeight, headerH, filterH, cssW, cssH, scrollTop, scrollLeft } = st;
    const bodyTop = headerH + filterH;
    const bodyHeight = cssH - bodyTop;
    if (bodyHeight <= 0 || rowCount <= 0 || rowHeight <= 0) return;
    const firstRow = Math.max(0, Math.floor(scrollTop / rowHeight));
    const lastRow = Math.min(rowCount - 1, Math.floor((scrollTop + bodyHeight - 0.001) / rowHeight));
    const frozenWidth = Math.min(layout.frozenWidth, cssW);
    const trailingStart = layout.trailingCount > 0 ? layout.trailingStart : columns.length;
    const trailingWidth = layout.trailingCount > 0 ? layout.trailingWidth : 0;
    const trailingX = layout.trailingCount > 0 ? columnX(trailingStart, scrollLeft, layout) : cssW;
    const scrollRight = layout.trailingCount > 0 ? Math.max(frozenWidth, Math.min(cssW, trailingX)) : cssW;
    const frozenCount = layout.frozenCount;
    const selectionActive = st.selection.active && selectionEnabled(st);
    const range = selectionActive
        ? normalizeRange(st.selection.anchorRow, st.selection.anchorCol, st.selection.focusRow, st.selection.focusCol)
        : null;

    // Scrolling columns: clipped between the leading and trailing frozen blocks.
    ctx.save();
    ctx.beginPath();
    ctx.rect(frozenWidth, bodyTop, Math.max(0, scrollRight - frozenWidth), bodyHeight);
    ctx.clip();
    for (let r = firstRow; r <= lastRow; r++) {
        const y = bodyTop + r * rowHeight - scrollTop;
        drawRowBackground(st, ctx, r, y, frozenWidth, scrollRight);
        for (let c = frozenCount; c < trailingStart; c++) {
            const x = layout.lefts[c] - scrollLeft;
            if (x >= scrollRight || x + widths[c] <= frozenWidth) continue;
            drawCell(st, ctx, r, c, x, y, range);
        }
    }
    ctx.restore();

    // Trailing right-frozen columns, then leading frozen columns, then the selection column: each
    // paints its opaque cell background above the scrolling cells behind it.
    drawFrozenColumns(st, ctx, firstRow, lastRow, bodyTop, bodyHeight, trailingStart, columns.length, trailingX, trailingWidth, true, range);
    drawFrozenColumns(st, ctx, firstRow, lastRow, bodyTop, bodyHeight, 0, frozenCount, 0, frozenWidth, false, range);
    drawSelectColumnBody(st, ctx, firstRow, lastRow, bodyTop);

    if (selectionActive) drawActiveOutline(st, ctx, bodyTop, bodyHeight);
}

function drawActiveOutline(st, ctx, bodyTop, bodyHeight) {
    const outline = st.styles.activeOutline;
    if (!outline || outline.width <= 0 || outline.style === 'none') return;
    const row = st.selection.focusRow;
    const col = st.selection.focusCol;
    if (col < 0 || col >= st.columns.length) return;
    const x = columnX(col, st.scrollLeft, st.layout);
    const y = bodyTop + row * st.rowHeight - st.scrollTop;
    const width = st.widths[col];
    const height = st.rowHeight;
    const inset = Math.max(0, -outline.offset);
    ctx.save();
    ctx.beginPath();
    ctx.rect(0, bodyTop, st.cssW, bodyHeight);
    ctx.clip();
    ctx.strokeStyle = resolveColor(outline.color);
    ctx.lineWidth = outline.width;
    ctx.strokeRect(x + inset, y + inset, Math.max(0, width - 2 * inset), Math.max(0, height - 2 * inset));
    ctx.restore();
}

function drawHeaderCell(st, ctx, col, x) {
    const styles = st.styles;
    const column = st.columns[col];
    const width = st.widths[col];
    const height = st.headerH;
    const hovered = st.hover.part === 'header' && st.hover.col === col && column.sortable;
    ctx.save();
    ctx.beginPath();
    ctx.rect(x, 0, width, height);
    ctx.clip();
    if (hovered && isOpaque(styles.headerHoverBg)) fill(ctx, styles.headerHoverBg, x, 0, width, height);
    if (column.headerDisabled && styles.headerDisabledOpacity < 1) ctx.globalAlpha = styles.headerDisabledOpacity;

    const direction = sortDirectionOf(st, col);
    const iconSize = styles.sortSize;
    const reserve = direction !== 0 ? styles.headerGap + iconSize : 0;
    const menuReserve = column.menuFilter && styles.filterTriggerSize > 0
        ? styles.filterTriggerSize + (column.sortable ? styles.headerGap : 0)
        : 0;
    const padL = styles.headerPadL;
    const padR = styles.headerPadR;
    const maxWidth = Math.max(0, width - padL - padR - reserve - menuReserve);
    let title = column.title || '';
    const transform = styles.headerFont.transform;
    if (transform === 'uppercase') title = title.toUpperCase();
    else if (transform === 'lowercase') title = title.toLowerCase();
    const titleColor = resolveColor(hovered ? styles.headerHoverColor : styles.headerColor);
    const twoLine = !!column.subtitle && styles.subtitleHeight > 0
        && styles.subtitleFont && styles.subtitleFont.css && styles.headerTitleLineHeight > 0;
    if (twoLine) {
        const titleLine = styles.headerTitleLineHeight;
        const subtitleLine = styles.subtitleHeight;
        const top = Math.max(0, (height - titleLine - subtitleLine) / 2);
        const titleY = top + titleLine / 2;
        const subtitleY = top + titleLine + subtitleLine / 2;
        if (title && maxWidth > 0) {
            ctx.font = styles.headerFont.css;
            ctx.fillStyle = titleColor;
            ctx.textBaseline = 'middle';
            const fitted = fitText(st, ctx, title, maxWidth, styles.headerFont.css);
            if (fitted.text) {
                ctx.fillText(fitted.text, alignTextX(x, width, padL, padR + reserve + menuReserve, fitted.width, column.align), titleY);
            }
        }
        if (maxWidth > 0) {
            const subtitle = column.subtitle;
            ctx.font = styles.subtitleFont.css;
            ctx.fillStyle = resolveColor(styles.subtitleColor || styles.headerColor);
            ctx.textBaseline = 'middle';
            const fittedSub = fitText(st, ctx, subtitle, maxWidth, styles.subtitleFont.css);
            if (fittedSub.text) {
                ctx.fillText(fittedSub.text, alignTextX(x, width, padL, padR + reserve + menuReserve, fittedSub.width, column.align), subtitleY);
            }
        }
    } else if (title && maxWidth > 0) {
        ctx.font = styles.headerFont.css;
        ctx.fillStyle = titleColor;
        ctx.textBaseline = 'middle';
        const fitted = fitText(st, ctx, title, maxWidth, styles.headerFont.css);
        if (fitted.text) {
            ctx.fillText(fitted.text, alignTextX(x, width, padL, padR + reserve + menuReserve, fitted.width, column.align), height / 2);
        }
    }
    if (direction !== 0 && iconSize > 0) {
        const path = direction > 0 ? st.iconUpPath : st.iconDownPath;
        if (path) {
            const iconX = x + width - padR - menuReserve - iconSize;
            const iconY = (height - iconSize) / 2;
            ctx.save();
            ctx.translate(iconX, iconY);
            // The built-in sort arrows are authored on a 24x24 grid.
            ctx.scale(iconSize / 24, iconSize / 24);
            ctx.fillStyle = resolveColor(styles.sortColor);
            ctx.fill(path);
            ctx.restore();
        }
    }
    ctx.restore();
}

function drawHeaderDropLine(st, ctx) {
    const drag = st.headerDrag;
    if (!drag || !drag.active || st.columns.length === 0) return;
    const styles = st.styles;
    const before = Math.max(0, Math.min(st.columns.length, drag.before));
    if (before === drag.from || before === drag.from + 1) return;
    const lineWidth = Math.max(1, styles.resizeLineWidth || 1);
    let x;
    if (before < st.columns.length) x = columnX(before, st.scrollLeft, st.layout);
    else {
        const last = st.columns.length - 1;
        x = columnX(last, st.scrollLeft, st.layout) + st.widths[last];
    }
    fill(ctx, styles.resizeActiveColor || styles.resizeColor, x - lineWidth / 2, 0, lineWidth, st.headerH);
}

function drawResizeLine(st, ctx, col, color) {
    const styles = st.styles;
    if (styles.resizeLineWidth <= 0) return;
    const x = columnX(col, st.scrollLeft, st.layout) + st.widths[col] - styles.resizeLineWidth;
    fill(ctx, color, x, 0, styles.resizeLineWidth, st.headerH);
}

function drawHeader(st, ctx) {
    const styles = st.styles;
    const { layout, widths, columns, headerH, cssW, scrollLeft } = st;
    if (headerH <= 0) return;
    fill(ctx, styles.headerBg, 0, 0, cssW, headerH);
    const frozenWidth = Math.min(layout.frozenWidth, cssW);
    const trailingStart = layout.trailingCount > 0 ? layout.trailingStart : columns.length;
    const trailingX = layout.trailingCount > 0 ? columnX(trailingStart, scrollLeft, layout) : cssW;
    const scrollRight = layout.trailingCount > 0 ? Math.max(frozenWidth, Math.min(cssW, trailingX)) : cssW;

    ctx.save();
    ctx.beginPath();
    ctx.rect(frozenWidth, 0, Math.max(0, scrollRight - frozenWidth), headerH);
    ctx.clip();
    for (let c = layout.frozenCount; c < trailingStart; c++) {
        const x = layout.lefts[c] - scrollLeft;
        if (x >= scrollRight || x + widths[c] <= frozenWidth) continue;
        drawHeaderCell(st, ctx, c, x);
    }
    ctx.restore();

    if (layout.trailingCount > 0 && layout.trailingWidth > 0) {
        ctx.save();
        ctx.beginPath();
        ctx.rect(trailingX, 0, layout.trailingWidth, headerH);
        ctx.clip();
        for (let c = trailingStart; c < columns.length; c++) {
            drawHeaderCell(st, ctx, c, columnX(c, scrollLeft, layout));
        }
        ctx.restore();
    }

    if (layout.frozenCount > 0 && frozenWidth > 0) {
        ctx.save();
        ctx.beginPath();
        ctx.rect(0, 0, frozenWidth, headerH);
        ctx.clip();
        for (let c = 0; c < layout.frozenCount; c++) {
            const x = layout.lefts[c];
            if (x >= cssW) break;
            drawHeaderCell(st, ctx, c, x);
        }
        ctx.restore();
    }

    if (st.selectionWidth > 0) {
        drawCheckbox(st, ctx, 0, 0, st.selectionWidth, headerH, selectAllState(st));
        if (styles.bordered && styles.dividerWidth > 0) {
            fill(ctx, styles.dividerColor, st.selectionWidth - styles.dividerWidth, 0, styles.dividerWidth, headerH);
        }
    }

    if (styles.headerBorder.width > 0) {
        fill(ctx, styles.headerBorder.color, 0, headerH - styles.headerBorder.width, cssW, styles.headerBorder.width);
    }
    if (st.resizing) {
        drawResizeLine(st, ctx, st.resizing.col, styles.resizeActiveColor);
    } else if (st.hover.part === 'header' && st.hover.nearHandle && st.columns[st.hover.col] && st.columns[st.hover.col].resizable) {
        drawResizeLine(st, ctx, st.hover.col, styles.resizeColor);
    }
    drawHeaderDropLine(st, ctx);
}

// The CellSelection parameter arrives through the aria-multiselectable attribute the component puts
// on the scroller, so the renderer does not keep a second copy of it.
export function selectionEnabled(st) {
    return st.els.scroller.getAttribute('aria-multiselectable') !== 'false';
}

export function draw(st) {
    const styles = st.styles;
    const ctx = st.ctx;
    if (!styles || !ctx || st.cssW <= 0 || st.cssH <= 0) return;
    const dpr = st.dpr || 1;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, st.cssW, st.cssH);
    ctx.direction = 'ltr';
    ctx.textAlign = 'left';
    fill(ctx, styles.tableBg, 0, 0, st.cssW, st.cssH);
    drawBody(st, ctx);
    drawHeader(st, ctx);
    if (st.selectionWidth > 0 && st.filterH > 0) {
        fill(ctx, styles.filterBg, 0, st.headerH, st.selectionWidth, st.filterH);
        if (styles.filterBorder.width > 0) {
            fill(ctx, styles.filterBorder.color, 0, st.headerH + st.filterH - styles.filterBorder.width,
                st.selectionWidth, styles.filterBorder.width);
        }
    }
}
