// Pure geometry for the canvas grid: column layout, visible ranges, hit testing and selection
// normalization. No DOM access, so the vitest suite drives these directly.

// Parses a CSS length spec into a number and a lower-case unit: "180px", "180" (pixels), "10rem",
// "2em", "8ch", "20%" or viewport units. Returns null for an empty or unrecognized value.
const LENGTH_UNITS = new Set(['px', 'rem', 'em', 'ch', '%', 'vw', 'vh']);

export function parseLength(spec) {
    if (typeof spec === 'number') return Number.isFinite(spec) ? { value: spec, unit: 'px' } : null;
    if (typeof spec !== 'string') return null;
    const match = /^(-?(?:\d+\.?\d*|\.\d+))\s*([a-z%]*)$/i.exec(spec.trim());
    if (!match) return null;
    const value = parseFloat(match[1]);
    if (!Number.isFinite(value)) return null;
    const unit = match[2].toLowerCase() || 'px';
    return LENGTH_UNITS.has(unit) ? { value, unit } : null;
}

// Lays the columns out in display order: leading frozen columns, scrolling columns, trailing
// right-frozen columns. lefts are content coordinates; leading frozen columns' screen x is lefts[i],
// scrolling columns' screen x is lefts[i] - scrollLeft, and right-frozen columns pin to the
// viewport's trailing edge (layout.viewportWidth).
export function layoutColumns(widths, frozen, frozenRight) {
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
    let trailingStart = count;
    let trailingCount = 0;
    let trailingWidth = 0;
    if (frozenRight) {
        for (let i = count - 1; i >= 0 && frozenRight[i]; i--) {
            trailingStart = i;
            trailingCount++;
            trailingWidth += widths[i];
        }
    }
    return { lefts, frozenWidth, frozenCount, trailingStart, trailingCount, trailingWidth, totalWidth: x, viewportWidth: 0 };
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
        const x = columnX(i, scrollLeft, layout);
        if (x + widths[i] > 0 && x < viewportWidth) {
            if (first < 0) first = i;
            last = i;
        }
    }
    return first < 0 ? { first: 0, last: -1 } : { first, last };
}

function isTrailing(layout, index) {
    return layout.trailingCount > 0 && index >= layout.trailingStart;
}

// Column whose box contains viewport x, or -1. Frozen columns (both edges) win over the scrolling
// ones behind them.
export function columnAt(x, scrollLeft, layout, widths) {
    if (x < 0) return -1;
    for (let i = 0; i < layout.frozenCount; i++) {
        if (x >= layout.lefts[i] && x < layout.lefts[i] + widths[i]) return i;
    }
    if (layout.trailingCount > 0) {
        for (let i = layout.trailingStart; i < widths.length; i++) {
            const sx = columnX(i, scrollLeft, layout);
            if (x >= sx && x < sx + widths[i]) return i;
        }
    }
    const trailingStart = layout.trailingCount > 0 ? layout.trailingStart : widths.length;
    for (let i = layout.frozenCount; i < trailingStart; i++) {
        const sx = layout.lefts[i] - scrollLeft;
        if (x >= sx && x < sx + widths[i]) return i;
    }
    return -1;
}

// Screen x of a column's leading edge. A trailing frozen column stays at its natural slot while
// the content fits the viewport and sticks to the viewport's trailing edge once it would overflow.
export function columnX(index, scrollLeft, layout) {
    if (index < layout.frozenCount) return layout.lefts[index];
    if (isTrailing(layout, index)) {
        const natural = layout.lefts[index] - scrollLeft;
        const viewport = layout.viewportWidth || 0;
        if (!(viewport > 0)) return natural;
        const pinned = viewport - (layout.totalWidth - layout.lefts[index]);
        return Math.min(natural, pinned);
    }
    return layout.lefts[index] - scrollLeft;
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
    const trailingStart = layout.trailingCount > 0 ? layout.trailingStart : widths.length;
    if (col >= layout.frozenCount && col < trailingStart) {
        const trailingWidth = layout.trailingWidth || 0;
        const viewWidth = Math.max(0, cssW - layout.frozenWidth - trailingWidth);
        const x = layout.lefts[col];
        const leftEdge = scrollLeft + layout.frozenWidth;
        const rightEdge = leftEdge + viewWidth;
        if (x < leftEdge) left = x - layout.frozenWidth;
        else if (x + widths[col] > rightEdge) left = x + widths[col] - layout.frozenWidth - viewWidth;
        const maxLeft = Math.max(0, layout.totalWidth - cssW);
        left = Math.max(0, Math.min(maxLeft, left));
    }
    return { top, left };
}
