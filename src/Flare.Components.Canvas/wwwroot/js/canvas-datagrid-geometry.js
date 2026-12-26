// Pure geometry for the canvas grid: column layout, visible ranges, hit testing and selection
// normalization. No DOM access, so the vitest suite drives these directly.

// Lays the columns out in display order. Frozen columns form the leading block; their screen x is
// independent of the horizontal scroll, while a scrolling column's screen x is lefts[i] - scrollLeft.
export function layoutColumns(widths, frozen) {
    const count = widths.length;
    const lefts = new Array(count);
    let x = 0;
    let frozenWidth = 0;
    let frozenCount = 0;
    for (let i = 0; i < count; i++) {
        lefts[i] = x;
        x += widths[i];
        if (frozen[i]) {
            frozenWidth = x;
            frozenCount = i + 1;
        }
    }
    return { lefts, frozenWidth, frozenCount, totalWidth: x };
}

// Inclusive visible row range for a body viewport of bodyHeight pixels starting at scrollTop.
export function visibleRows(scrollTop, bodyHeight, rowHeight, rowCount) {
    if (rowCount <= 0 || rowHeight <= 0 || bodyHeight <= 0) return { first: 0, last: -1 };
    const top = Math.max(0, scrollTop);
    const first = Math.min(rowCount - 1, Math.floor(top / rowHeight));
    const last = Math.min(rowCount - 1, Math.floor((top + bodyHeight - 0.001) / rowHeight));
    return { first, last: Math.max(first, last) };
}

// Inclusive range of columns whose screen box intersects the viewport [0, viewportWidth].
export function visibleColumns(scrollLeft, viewportWidth, layout, widths) {
    const count = widths.length;
    if (count === 0 || viewportWidth <= 0) return { first: 0, last: -1 };
    let first = -1;
    let last = -1;
    for (let i = 0; i < count; i++) {
        const x = i < layout.frozenCount ? layout.lefts[i] : layout.lefts[i] - scrollLeft;
        if (x + widths[i] > 0 && x < viewportWidth) {
            if (first < 0) first = i;
            last = i;
        }
    }
    return first < 0 ? { first: 0, last: -1 } : { first, last };
}

// Column whose box contains viewport x, or -1. Frozen columns win over the scrolling ones behind them.
export function columnAt(x, scrollLeft, layout, widths) {
    if (x < 0) return -1;
    for (let i = 0; i < layout.frozenCount; i++) {
        if (x >= layout.lefts[i] && x < layout.lefts[i] + widths[i]) return i;
    }
    for (let i = layout.frozenCount; i < widths.length; i++) {
        const sx = layout.lefts[i] - scrollLeft;
        if (x >= sx && x < sx + widths[i]) return i;
    }
    return -1;
}

// Screen x of a column's leading edge.
export function columnX(index, scrollLeft, layout) {
    return index < layout.frozenCount ? layout.lefts[index] : layout.lefts[index] - scrollLeft;
}

// Normalizes a selection defined by an anchor and a focus cell into a rectangle.
export function normalizeRange(anchorRow, anchorCol, focusRow, focusCol) {
    return {
        firstRow: Math.min(anchorRow, focusRow),
        lastRow: Math.max(anchorRow, focusRow),
        firstCol: Math.min(anchorCol, focusCol),
        lastCol: Math.max(anchorCol, focusCol),
    };
}

// The scroll offsets that bring a cell fully inside the body viewport.
export function scrollToShow(state, row, col) {
    const { rowHeight, headerH, filterH, cssW, cssH, scrollTop, scrollLeft, rowCount, layout, widths } = state;
    const bodyHeight = Math.max(0, cssH - headerH - filterH);
    let top = scrollTop;
    const rowTop = row * rowHeight;
    if (rowTop < top) top = rowTop;
    else if (rowTop + rowHeight > top + bodyHeight) top = rowTop + rowHeight - bodyHeight;
    const maxTop = Math.max(0, headerH + filterH + rowCount * rowHeight - cssH);
    top = Math.max(0, Math.min(maxTop, top));

    let left = scrollLeft;
    if (col >= layout.frozenCount) {
        const viewWidth = Math.max(0, cssW - layout.frozenWidth);
        const x = layout.lefts[col];
        if (x < left) left = x;
        else if (x + widths[col] > left + viewWidth) left = x + widths[col] - viewWidth;
        const maxLeft = Math.max(0, layout.totalWidth - cssW);
        left = Math.max(0, Math.min(maxLeft, left));
    }
    return { top, left };
}
