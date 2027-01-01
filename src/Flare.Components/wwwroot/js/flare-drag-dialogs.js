// Dialog drag and dialog/popover resize gestures built on the shared startDrag primitive.
import { registry } from './flare-dom.js';
import { startDrag } from './flare-drag-primitives.js';

// Both reuse the shared startDrag gesture so there is no bespoke pointer plumbing here. Drag applies a
// CSS translate (preserving the centering transform's starting offset); resize grows width/height from
// the bottom-right gripper down to the given minimums.
const _dialogDrags = registry();

const DIALOG_MARGIN = 8;

function dialogViewport() {
    const vv = window.visualViewport;
    return vv
        ? { left: vv.offsetLeft, top: vv.offsetTop, width: vv.width, height: vv.height }
        : { left: 0, top: 0, width: window.innerWidth, height: window.innerHeight };
}

// Keeps the whole panel on screen. The title, the close button and the actions are its first and last
// rows; dragging or resizing the panel past an edge put them out of reach with no way to scroll back.
function clampDialogOffset(rect, x, y) {
    const v = dialogViewport();
    const minX = v.left + DIALOG_MARGIN - rect.left;
    const maxX = v.left + v.width - DIALOG_MARGIN - rect.left - rect.width;
    const minY = v.top + DIALOG_MARGIN - rect.top;
    const maxY = v.top + v.height - DIALOG_MARGIN - rect.top - rect.height;
    return {
        x: maxX >= minX ? Math.max(minX, Math.min(x, maxX)) : minX,
        y: maxY >= minY ? Math.max(minY, Math.min(y, maxY)) : minY,
    };
}

function dialogPlacement(panel) {
    const m = new DOMMatrixReadOnly(getComputedStyle(panel).transform);
    const r = panel.getBoundingClientRect();
    return {
        x: m.m41, y: m.m42,
        rect: { left: r.left - m.m41, top: r.top - m.m42, width: r.width, height: r.height },
    };
}

export function registerDialogDrag(handle, panel) {
    if (!handle || !panel) return;
    let start = null;
    const moveTo = (placement, x, y) => {
        const c = clampDialogOffset(placement.rect, x, y);
        panel.style.transform = `translate(${c.x}px, ${c.y}px)`;
    };
    const off = startDrag(handle, {
        cursor: 'move',
        // A control the host placed in the header (DialogOptions.HeaderContent) keeps its own
        // pointerdown: the press must focus and activate it, not start a move.
        filter: e => e.target === handle || !(e.target instanceof Element) ||
            !e.target.closest('button, a[href], input, select, textarea, label, summary, [role="button"], [contenteditable="true"]'),
        onStart() { start = dialogPlacement(panel); },
        onMove(dx, dy) { if (start) moveTo(start, start.x + dx, start.y + dy); },
    });
    // Keyboard alternative for the same gesture: the header is focusable when Draggable.
    const keyboard = e => {
        if (e.target !== handle) return;
        const step = e.shiftKey ? 1 : 16;
        const dx = e.key === 'ArrowLeft' ? -step : e.key === 'ArrowRight' ? step : 0;
        const dy = e.key === 'ArrowUp' ? -step : e.key === 'ArrowDown' ? step : 0;
        if (!dx && !dy) return;
        const current = dialogPlacement(panel);
        moveTo(current, current.x + dx, current.y + dy);
        e.preventDefault();
    };
    handle.addEventListener('keydown', keyboard);
    _dialogDrags.keep(handle, () => {
        off();
        handle.removeEventListener('keydown', keyboard);
    });
}

export function removeDialogDrag(handle) {
    _dialogDrags.drop(handle);
}

const _panelResizes = registry();

// One bottom-right resize gesture for any panel: inline width/height, viewport clamping, keyboard
// arrows, and a `data-flare-user-sized` mark the placement engine reads so it does not rewrite the
// width back to the anchor's. `respectCaps` separates the two callers: a dialog lifts its size-preset
// max caps (the visible area becomes the limit), while a popover keeps its configured MaxWidth /
// MaxHeight and clamps to them.
export function registerPanelResize(handle, panel, minWidth, minHeight, respectCaps) {
    if (!handle || !panel) return;
    const minW = parseFloat(minWidth) || 0;
    const minH = parseFloat(minHeight) || 0;
    const caps = () => {
        if (!respectCaps) return { width: Infinity, height: Infinity };
        const s = getComputedStyle(panel);
        const w = parseFloat(s.maxWidth), h = parseFloat(s.maxHeight);
        return {
            width: Number.isFinite(w) ? w : Infinity,
            height: Number.isFinite(h) ? h : Infinity,
        };
    };
    let start = null;
    const resizeTo = (sw, sh, dx, dy) => {
        const v = dialogViewport();
        const r = panel.getBoundingClientRect();
        const c = caps();
        const maxW = Math.max(minW, Math.min(v.left + v.width - DIALOG_MARGIN - r.left, c.width));
        const maxH = Math.max(minH, Math.min(v.top + v.height - DIALOG_MARGIN - r.top, c.height));
        panel.style.width = Math.max(minW, Math.min(sw + dx, maxW)) + 'px';
        panel.style.height = Math.max(minH, Math.min(sh + dy, maxH)) + 'px';
        panel.dataset.flareUserSized = '';
    };
    const liftCaps = () => {
        if (respectCaps) return;
        // The size preset caps max-width/height; lift them so the dragged size takes effect. The new
        // caps are the visible area, applied in resizeTo, so the panel cannot leave the screen.
        panel.style.maxWidth = 'none';
        panel.style.maxHeight = 'none';
    };
    const off = startDrag(handle, {
        cursor: 'nwse-resize',
        onStart() {
            const r = panel.getBoundingClientRect();
            start = { w: r.width, h: r.height };
            if (!respectCaps) {
                // A dialog is width:100% capped by its size preset. Pin the rendered box before lifting
                // the caps; otherwise pointerdown alone lets width:100% expand to the whole viewport.
                panel.style.width = r.width + 'px';
                panel.style.height = r.height + 'px';
            }
            liftCaps();
        },
        onMove(dx, dy) { if (start) resizeTo(start.w, start.h, dx, dy); },
    });
    const keyboard = e => {
        if (e.target !== handle) return;
        const step = e.shiftKey ? 1 : 16;
        const dx = e.key === 'ArrowRight' ? step : e.key === 'ArrowLeft' ? -step : 0;
        const dy = e.key === 'ArrowDown' ? step : e.key === 'ArrowUp' ? -step : 0;
        if (!dx && !dy) return;
        const r = panel.getBoundingClientRect();
        liftCaps();
        resizeTo(r.width, r.height, dx, dy);
        e.preventDefault();
    };
    handle.addEventListener('keydown', keyboard);
    _panelResizes.keep(handle, () => {
        off();
        handle.removeEventListener('keydown', keyboard);
    });
}

export function removePanelResize(handle) {
    _panelResizes.drop(handle);
}

export function registerDialogResize(handle, panel, minWidth, minHeight) {
    registerPanelResize(handle, panel, minWidth, minHeight, false);
}

export function removeDialogResize(handle) {
    _panelResizes.drop(handle);
}
