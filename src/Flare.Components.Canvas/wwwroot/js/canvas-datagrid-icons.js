// Canvas-drawn icons whose colors and metrics come from the theme probe: boolean check-box icons
// and the selection checkboxes (unchecked, checked, indeterminate) replicating FlareCheckbox.

import { resolveColor } from './canvas-datagrid-color.js';

function roundedRect(ctx, x, y, w, h, r) {
    const rr = Math.max(0, Math.min(r, w / 2, h / 2));
    ctx.beginPath();
    ctx.moveTo(x + rr, y);
    ctx.arcTo(x + w, y, x + w, y + h, rr);
    ctx.arcTo(x + w, y + h, x, y + h, rr);
    ctx.arcTo(x, y + h, x, y, rr);
    ctx.arcTo(x, y, x + w, y, rr);
    ctx.closePath();
}

// Bool cells draw the same check-box icons the DOM grid renders: a filled box in the primary
// color for true, an outlined box in the outline color for false.
export function drawBoolCell(st, ctx, x, y, width, height, column, on) {
    const styles = st.styles;
    const size = styles.boolIconSize;
    const path = on ? st.boolOnPath : st.boolOffPath;
    if (!path || !(size > 0)) return false;
    const padL = styles.cellPadL;
    const padR = styles.cellPadR;
    const content = width - padL - padR;
    let iconX;
    if (column.align === 'end') iconX = x + width - padR - size;
    else if (column.align === 'center') iconX = x + padL + (content - size) / 2;
    else iconX = x + padL;
    const iconY = y + (height - size) / 2;
    ctx.save();
    ctx.translate(iconX, iconY);
    // The built-in icons are authored on a 24x24 grid.
    ctx.scale(size / 24, size / 24);
    ctx.fillStyle = resolveColor(on ? styles.boolOnColor : styles.boolOffColor);
    ctx.fill(path);
    ctx.restore();
    return true;
}

// Draws a selection checkbox centered in the given cell rectangle: 0 = unchecked, 1 = checked,
// 2 = indeterminate. The box size, radius, border, fill colors and check mark color all come from
// the probe's real FlareCheckbox instances, so the theme styles the canvas control too.
export function drawCheckbox(st, ctx, x, y, width, height, state) {
    const cb = st.styles.checkbox;
    if (!cb || !(cb.size > 0)) return;
    const size = cb.size;
    const bx = x + (width - size) / 2;
    const by = y + (height - size) / 2;
    const radius = Math.max(0, Math.min(cb.radius || 0, size / 2));
    ctx.save();
    roundedRect(ctx, bx, by, size, size, radius);
    if (state === 0) {
        if (cb.borderWidth > 0 && cb.borderColor) {
            ctx.lineWidth = cb.borderWidth;
            ctx.strokeStyle = resolveColor(cb.borderColor);
            ctx.stroke();
        }
    } else {
        if (cb.checkedBg) {
            ctx.fillStyle = resolveColor(cb.checkedBg);
            ctx.fill();
        }
        if (cb.checkedBorder && cb.borderWidth > 0) {
            ctx.lineWidth = cb.borderWidth;
            ctx.strokeStyle = resolveColor(cb.checkedBorder);
            ctx.stroke();
        }
        if (cb.markColor) {
            if (state === 2) {
                const dashW = size * 0.5;
                const dashH = Math.max(2, size * 0.11);
                ctx.fillStyle = resolveColor(cb.markColor);
                ctx.fillRect(bx + (size - dashW) / 2, by + (size - dashH) / 2, dashW, dashH);
            } else {
                ctx.strokeStyle = resolveColor(cb.markColor);
                ctx.lineWidth = Math.max(1.5, size * 0.11);
                ctx.lineJoin = 'miter';
                ctx.lineCap = 'butt';
                ctx.beginPath();
                ctx.moveTo(bx + size * 0.24, by + size * 0.52);
                ctx.lineTo(bx + size * 0.42, by + size * 0.70);
                ctx.lineTo(bx + size * 0.76, by + size * 0.32);
                ctx.stroke();
            }
        }
    }
    ctx.restore();
}

// Tri-state select-all checkbox: 0 = none, 1 = all, 2 = some of the displayed rows are selected.
export function selectAllState(st) {
    const total = st.rowCount;
    if (total <= 0) return 0;
    let selected = 0;
    for (const row of st.selectedRows) {
        if (row >= 0 && row < total) selected++;
    }
    if (selected === 0) return 0;
    return selected === total ? 1 : 2;
}
