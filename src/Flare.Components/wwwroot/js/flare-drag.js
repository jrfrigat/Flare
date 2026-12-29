// Flare unified pointer-drag module.
//
// One gesture primitive (startDrag) plus the component behaviours that build on it: the resizable
// handle, the sibling splitter, and the colour-picker canvas. Before this module each of these
// re-implemented the same pointerdown -> track delta -> apply -> notify .NET skeleton (with subtly
// different mouse-vs-pointer and capture handling). Centralising it here means one touch-capable,
// pointer-captured implementation. The drag-and-drop TRANSFER layer that rides on startDrag lives in
// flare-dragdrop.js.

import { registry } from './flare-dom.js';
import { cssLengthResolver } from './flare-css-length.js';

// Attach a drag gesture to `handle`. On press it captures the pointer (so tracking continues even
// when the cursor leaves the element and works for mouse/pen/touch alike) and reports the delta from
// the press point. Returns an unsubscribe function.
//   opts: { onStart(e)?, onMove(dx, dy, e)?, onEnd(e)?, cursor?: string, button?: number,
//           filter?(e): boolean, threshold?: number, touchAction?: string | null,
//           trackWindow?: boolean, onCancel?(e) }
// `cursor` (when set) is applied to <body> for the duration; `button` (default 0) filters mouse button.
// `filter` decides whether a press starts a gesture at all - the drag-and-drop layer binds ONE gesture
// to a container and uses it to accept only presses that landed on a draggable descendant.
// `threshold` (px, default 0) delays the gesture until the pointer has actually travelled: below it the
// press is left alone, so a click on a draggable is still a click. A gesture with a threshold neither
// preventDefaults nor captures the press, for the same reason.
// `touchAction` is written to the handle so a drag does not also pan the page; pass null when the
// handle is a container whose scrolling must survive and the draggable children declare it themselves.
export function startDrag(handle, opts) {
    if (!handle) return () => { };
    const o = opts || {};
    const button = o.button ?? 0;
    const threshold = o.threshold ?? 0;
    const track = o.trackWindow ? window : handle;
    let armed = false, active = false, startX = 0, startY = 0, pid = null, prevCursor = '', prevSelect = '';
    let downEvent = null;

    // A drag handle should not also pan/scroll the page on touch.
    if (o.touchAction !== null) handle.style.touchAction = o.touchAction || 'none';

    // onStart is handed the PRESS, never the move that crossed the threshold. The move's `target` is
    // whatever the pointer has travelled onto (or the handle, once captured), not what was pressed, so a
    // thresholded gesture that read it in onStart would pick up the wrong element or none. The press's
    // clientX/clientY are the press point too, which is what a grab offset is measured from.
    function begin() {
        active = true;
        // A thresholded gesture captures only now. Captured on the press, the release is retargeted to
        // the handle and the browser sends the click to it as well, so the pressed element never gets
        // its click - the very thing the threshold exists to keep.
        if (threshold) { try { handle.setPointerCapture(pid); } catch (_) { } }
        if (o.cursor) { prevCursor = document.body.style.cursor; document.body.style.cursor = o.cursor; }
        prevSelect = document.body.style.userSelect; document.body.style.userSelect = 'none';
        o.onStart && o.onStart(downEvent);
    }
    function down(e) {
        if (e.pointerType === 'mouse' && e.button !== button) return;
        if (o.filter && !o.filter(e)) return;
        armed = true; startX = e.clientX; startY = e.clientY; pid = e.pointerId; downEvent = e;
        if (threshold) return;   // the press stays a press until the pointer travels
        try { handle.setPointerCapture(e.pointerId); } catch (_) { }
        begin();
        e.preventDefault();
    }
    function move(e) {
        if (!armed || e.pointerId !== pid) return;
        const dx = e.clientX - startX, dy = e.clientY - startY;
        if (!active) {
            // Uncaptured, a release outside the handle never reaches `end`; a pointer that moves with no
            // button held has already let go, and must not start a drag nobody is holding. (A touch in
            // contact always reports a button.)
            if (e.buttons === 0) { armed = false; downEvent = null; return; }
            if (Math.abs(dx) < threshold && Math.abs(dy) < threshold) return;
            begin();
        }
        o.onMove && o.onMove(dx, dy, e);
        e.preventDefault();
    }
    function end(e) {
        if (!armed || e.pointerId !== pid) return;
        armed = false;
        downEvent = null;
        try { handle.releasePointerCapture(pid); } catch (_) { }
        if (!active) return;     // never passed the threshold: nothing was started, nothing to end
        active = false;
        if (o.cursor) document.body.style.cursor = prevCursor;
        document.body.style.userSelect = prevSelect;
        o.onEnd && o.onEnd(e);
    }

    function cancel(e) {
        if (!o.onCancel) { end(e); return; }
        if (!armed || e.pointerId !== pid) return;
        armed = false;
        downEvent = null;
        try { handle.releasePointerCapture(pid); } catch (_) { }
        if (!active) return;
        active = false;
        if (o.cursor) document.body.style.cursor = prevCursor;
        document.body.style.userSelect = prevSelect;
        o.onCancel(e);
    }

    function lostCapture(e) {
        // A touch initially captures on the pressed child. Taking capture on the handle
        // makes that child lose it and bubble the event, while the handle still owns the drag.
        if (e.target === handle) cancel(e);
    }

    handle.addEventListener('pointerdown', down);
    track.addEventListener('pointermove', move);
    track.addEventListener('pointerup', end);
    track.addEventListener('pointercancel', cancel);
    if (o.onCancel) handle.addEventListener('lostpointercapture', lostCapture);
    return () => {
        handle.removeEventListener('pointerdown', down);
        track.removeEventListener('pointermove', move);
        track.removeEventListener('pointerup', end);
        track.removeEventListener('pointercancel', cancel);
        if (o.onCancel) {
            handle.removeEventListener('lostpointercapture', lostCapture);
            cancel({ pointerId: pid });
        }
    };
}

const _resizeHandles = registry();

function reflectResizeRange(handle, horizontal, value, range, valueText) {
    handle.setAttribute('aria-orientation', horizontal ? 'vertical' : 'horizontal');
    handle.setAttribute('aria-valuemin', String(Math.round(range.min)));
    if (Number.isFinite(range.max)) handle.setAttribute('aria-valuemax', String(Math.round(range.max)));
    else handle.removeAttribute('aria-valuemax');
    handle.setAttribute('aria-valuenow', String(Math.round(value)));
    handle.setAttribute('aria-valuetext', valueText ? valueText(value) : Math.round(value) + 'px');
}

// One length dragged by a focusable handle: FlareResizable's own edge and FlareSplitter's value mode
// differ in what the length means and where it is stored, but the gesture, the keys, the clamping and
// the aria range are the same. The spec supplies the length; this owns the rest.
function oneLengthResize(handle, spec) {
    let start = 0, last = null;
    const clamp = (value, range) => {
        const clamped = Math.max(range.min, Math.min(value, range.max));
        return spec.round ? spec.round(clamped) : clamped;
    };
    const reflect = (value, range) => reflectResizeRange(handle, spec.horiz(), value, range, spec.valueText);
    const write = value => {
        const range = spec.range();
        const clamped = clamp(value, range);
        spec.write(clamped);
        reflect(clamped, range);
        return clamped;
    };
    const commit = value => {
        const clamped = write(value);
        spec.notify(clamped);
        return clamped;
    };
    const keyboard = e => {
        if (e.target !== handle) return;
        spec.prepare?.();
        const horiz = spec.horiz();
        const sign = spec.sign();
        if (e.key === 'Home') commit(spec.home());
        else if (e.key === 'End') commit(spec.end());
        else if (e.key === (horiz ? 'ArrowRight' : 'ArrowDown')) commit(spec.read() + sign * spec.step(e.shiftKey));
        else if (e.key === (horiz ? 'ArrowLeft' : 'ArrowUp')) commit(spec.read() - sign * spec.step(e.shiftKey));
        else return;
        e.preventDefault();
    };
    const dblclick = spec.reset ? () => { spec.prepare?.(); commit(spec.reset()); } : null;
    handle.addEventListener('keydown', keyboard);
    if (dblclick) handle.addEventListener('dblclick', dblclick);
    reflect(spec.read(), spec.range());
    const off = startDrag(handle, {
        onStart() {
            spec.prepare?.();
            start = spec.read();
            last = null;
            spec.onDragStart?.(start);
        },
        onMove(dx, dy) {
            spec.prepareMove?.();
            const horiz = spec.horiz();
            last = write(start + spec.sign() * (horiz ? dx : dy));
        },
        onEnd() {
            spec.onDragEnd?.(last, start);
            if (spec.notifyDragEnd !== 'changed' || (last !== null && last !== start)) spec.notify(last ?? spec.read());
        },
    });
    return () => {
        off();
        handle.removeEventListener('keydown', keyboard);
        if (dblclick) handle.removeEventListener('dblclick', dblclick);
    };
}

export function registerResizeHandle(container, handle, edge, minSize, maxSize, dotNetRef) {
    if (!handle || !container) return;
    const horiz = edge === 'right' || edge === 'left';
    const dim = horiz ? 'width' : 'height';
    const size = () => {
        const rect = container.getBoundingClientRect();
        return horiz ? rect.width : rect.height;
    };
    const lengths = cssLengthResolver(container, horiz);
    const lengthPx = lengths.resolve;
    const range = () => {
        const grip = handle.getBoundingClientRect();
        const footprint = horiz ? grip.width : grip.height;
        const parent = container.parentElement?.getBoundingClientRect();
        const available = parent ? (horiz ? parent.width : parent.height) : size();
        const min = Math.max(0, footprint, lengthPx(minSize, 0));
        const configuredMax = lengthPx(maxSize, NaN);
        // An inverted range is raised to its minimum rather than left as min > max; without a limit the
        // current size and the parent's room are the ceiling the handle may reach.
        const max = Number.isFinite(configuredMax)
            ? Math.max(min, configuredMax)
            : Math.max(min, size(), available);
        return { min, max: Math.max(min, max) };
    };
    const notify = () => {
        if (dotNetRef) dotNetRef.invokeMethodAsync('OnResizedCallback', container.style[dim]).catch(() => { });
    };
    _resizeHandles.keep(handle, oneLengthResize(handle, {
        horiz: () => horiz,
        read: size,
        write: value => { container.style[dim] = value + 'px'; },
        range,
        step: () => Math.max(1, lengthPx(handle.dataset.flareResizeStepSize, 16)),
        sign: () => (edge === 'left' || edge === 'top' ? -1 : 1),
        home: () => range().min,
        end: () => range().max,
        prepare: () => lengths.refresh(),
        notify,
    }));
}

export function removeResizeHandle(handle) {
    _resizeHandles.drop(handle);
}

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

const _splitters = registry();

function _flareParsePx(v) {
    if (!v) return 0;
    const n = parseFloat(String(v));
    return isNaN(n) ? 0 : n;
}

// The orientation travels on the element as well as into the registration, so a parameter change
// reaches an open page without a second registration and cannot leave a stale closure behind.
const _flareSplitterAxis = (gutter, orientation) => gutter.dataset.flareSplitterOrientation || orientation;

// Resolve the resize axis: explicit 'horizontal'/'vertical', or 'auto' from the parent flex direction.
function _flareSplitterHoriz(gutter, orientation) {
    orientation = _flareSplitterAxis(gutter, orientation);
    if (orientation === 'horizontal') return true;
    if (orientation === 'vertical') return false;
    const dir = gutter.parentElement ? getComputedStyle(gutter.parentElement).flexDirection : 'row';
    return dir !== 'column' && dir !== 'column-reverse';
}

// +1 when the previous sibling sits on the visually leading side of the gutter, so a positive arrow
// or drag grows it; -1 in RTL or a reversed flex direction, where that sibling is on the trailing
// side and the same pointer motion has to shrink it.
function _flareVisualSign(gutter, horiz) {
    const parent = gutter.parentElement;
    if (!parent) return 1;
    const style = getComputedStyle(parent);
    if (horiz) return (style.flexDirection === 'row-reverse') !== (style.direction === 'rtl') ? -1 : 1;
    return style.flexDirection === 'column-reverse' ? -1 : 1;
}

// Keeps the class/aria axis in step with the layout before the user interacts: a parent that becomes
// column (a class change, a media query, a resize) or flips its writing direction has to move the
// grip and the arrow meaning with it.
function _flareWatchAxis(gutter, orientation, teardown) {
    const reflect = () => _flareSplitterReflect(gutter, _flareSplitterHoriz(gutter, orientation));
    const observers = [];
    const watch = (el, filter) => {
        if (!el || typeof MutationObserver === 'undefined') return;
        const observer = new MutationObserver(reflect);
        observer.observe(el, { attributes: true, attributeFilter: filter });
        observers.push(observer);
    };
    watch(gutter, ['data-flare-splitter-orientation']);
    watch(gutter.parentElement, ['style', 'class', 'dir']);
    watch(document.documentElement, ['style', 'class', 'dir']);
    window.addEventListener('resize', reflect, { passive: true });
    return () => {
        for (const observer of observers) observer.disconnect();
        window.removeEventListener('resize', reflect);
        teardown();
    };
}

// Reflect the resolved axis on the element so the CSS handle (size/cursor) and aria are correct.
function _flareSplitterReflect(gutter, horiz) {
    gutter.classList.toggle('flare-splitter--vertical', !horiz);
    gutter.classList.toggle('flare-splitter--horizontal', horiz);
    gutter.setAttribute('aria-orientation', horiz ? 'vertical' : 'horizontal');
}

// Optional bounds of the next sibling travel on the handle as data attributes, read when used, so a
// parameter change reaches an open page without a second registration. Undefined means "use MinSize".
function _flareNextLimit(gutter, name) {
    const raw = gutter.dataset[name];
    return raw ? _flareParsePx(raw) : undefined;
}

// The range the previous sibling may take: its own bounds mirrored around the combined size by the next
// sibling's bounds. Without next bounds the two stay symmetrical; inconsistent limits fall back to the
// symmetrical rule so the handle remains usable.
function _flareSplitterRange(gutter, value, total, minPx, maxPx, nextMinPx, nextMaxPx) {
    const previousMin = Math.max(0, minPx || 0);
    const nextMin = nextMinPx === undefined ? previousMin : Math.max(0, nextMinPx);
    const previousMax = maxPx || total;
    const nextMax = nextMaxPx === undefined ? Infinity : Math.max(0, nextMaxPx);
    let min = Math.max(previousMin, total - nextMax);
    let max = Math.min(previousMax, total - nextMin);
    if (min > max) {
        min = Math.min(previousMin, total / 2);
        max = Math.max(min, Math.min(previousMax, total - min));
    }
    min = Math.max(0, Math.min(min, total));
    max = Math.max(min, Math.min(max, total));
    gutter.setAttribute('aria-valuemin', String(Math.round(min)));
    gutter.setAttribute('aria-valuemax', String(Math.round(max)));
    gutter.setAttribute('aria-valuenow', String(Math.round(value)));
    gutter.setAttribute('aria-valuetext', Math.round(value) + 'px');
    return { min, max };
}
function _flareApplySiblingSize(gutter, prev, next, horiz, newPrev, total, minPx, maxPx, nextMinPx, nextMaxPx, dotNetRef) {
    const { min, max } = _flareSplitterRange(gutter, newPrev, total, minPx, maxPx, nextMinPx, nextMaxPx);
    const p = Math.max(min, Math.min(newPrev, max));
    const n = total - p;
    const dim = horiz ? 'width' : 'height';
    prev.style.flex = '0 0 ' + p + 'px';
    prev.style[dim] = p + 'px';
    next.style.flex = '0 0 ' + n + 'px';
    next.style[dim] = n + 'px';
    _flareSplitterRange(gutter, p, total, minPx, maxPx, nextMinPx, nextMaxPx);
    if (dotNetRef) dotNetRef.invokeMethodAsync('OnSplitChanged', Math.round(p) + 'px').catch(() => { });
}

// One length instead of a split between two neighbours (FlareSplitter.Value): the size lives in a CSS custom
// property on an ancestor, which every element that depends on it reads. The pointer moves it in the browser;
// .NET hears the new size once, when the drag, the key or a double click is over.
function registerValueSplitter(gutter, orientation, dotNetRef) {
    let horiz = _flareSplitterHoriz(gutter, orientation);
    _flareSplitterReflect(gutter, horiz);
    // Re-read on every use: Orientation, the parent flex direction and RTL can all change after mount.
    const axis = () => (horiz = _flareSplitterHoriz(gutter, orientation));
    const d = gutter.dataset;
    const scope = () => (d.flareSplitterScope && gutter.closest(d.flareSplitterScope)) || gutter.parentElement;
    const min = () => _flareParsePx(d.flareSplitterMin);
    const max = () => d.flareSplitterMax?.endsWith('%')
        ? (scope()?.getBoundingClientRect()[horiz ? 'width' : 'height'] || 0) * parseFloat(d.flareSplitterMax) / 100
        : _flareParsePx(d.flareSplitterMax) || Infinity;
    const pane = d.flareSplitterVariable === '--_flare-splitpane-preview' ? scope() : null;
    const current = () => {
        const target = d.flareSplitterTarget && scope()?.querySelector(d.flareSplitterTarget);
        const length = target ? target.getBoundingClientRect()[horiz ? 'width' : 'height'] : undefined;
        if (pane && length !== undefined) return length;
        return length || Number(d.flareSplitterValue) || 0;
    };
    let paneBounds, previewRevision = 0;
    const prepare = () => {
        axis();
        if (!pane) return;
        // Read the same CSS limits used for the resting fraction, including relative lengths.
        // Resolve the two extremes at gesture start, then reuse the result during the drag.
        const preview = d.flareSplitterVariable;
        const previous = pane.style.getPropertyValue(preview);
        pane.style.setProperty(preview, '0px');
        const lower = current();
        pane.style.setProperty(preview, '100%');
        paneBounds = { min: lower, max: current() };
        if (previous) pane.style.setProperty(preview, previous);
        else pane.style.removeProperty(preview);
    };
    prepare();
    const range = () => paneBounds ?? { min: min(), max: max() };
    const home = () => d.flareSplitterDefault ? Number(d.flareSplitterDefault) : range().min;
    const valueText = value => value + ' px';
    const reflectPane = () => reflectResizeRange(gutter, horiz, current(), range(), valueText);
    const off = oneLengthResize(gutter, {
        horiz: () => horiz,
        read: current,
        write: value => {
            // ValueVariable is optional: without it the size still changes and is reported, the consumer
            // just applies it itself instead of reading a live CSS variable.
            if (d.flareSplitterVariable) scope()?.style.setProperty(d.flareSplitterVariable, value + 'px');
            if (pane) previewRevision++;
            d.flareSplitterValue = String(value);
        },
        range,
        round: Math.round,
        step: large => Math.max(1, Number(large ? d.flareSplitterLargeStep || d.flareSplitterKeyboardStep : d.flareSplitterKeyboardStep) || 16),
        sign: () => _flareVisualSign(gutter, horiz) * (d.flareSplitterReverse === 'true' ? -1 : 1),
        home,
        end: () => {
            const upper = range().max;
            return Number.isFinite(upper) ? upper : current();
        },
        reset: home,
        prepare,
        prepareMove: axis,
        valueText,
        notify: value => {
            if (!pane) {
                dotNetRef?.invokeMethodAsync('OnSplitChanged', value + 'px').catch(() => { });
                return;
            }
            const revision = previewRevision;
            const report = dotNetRef?.invokeMethodAsync('OnSplitChanged', value + 'px');
            const settle = () => {
                if (revision !== previewRevision) return;
                pane.style.removeProperty(d.flareSplitterVariable);
                reflectPane();
            };
            if (report) report.then(settle, settle);
            else settle();
        },
        notifyDragEnd: 'changed',
        onDragStart: () => { document.body.style.cursor = horiz ? 'col-resize' : 'row-resize'; },
        onDragEnd: () => { document.body.style.cursor = ''; },
    });
    // Themes can apply their gutter token after registration. Re-read the initial limits once its
    // geometry arrives, and again when the pane is resized from outside the handle.
    let observer;
    if (pane && typeof ResizeObserver !== 'undefined') {
        observer = new ResizeObserver(() => {
            if (pane.style.getPropertyValue(d.flareSplitterVariable)) return;
            prepare();
            reflectPane();
        });
        observer.observe(pane);
        observer.observe(gutter);
        if (gutter.previousElementSibling) observer.observe(gutter.previousElementSibling);
    }
    _splitters.keep(gutter, _flareWatchAxis(gutter, orientation, () => {
        observer?.disconnect();
        off();
    }));
}

export function registerSiblingSplitter(gutter, orientation, minSize, maxSize, dotNetRef) {
    if (!gutter) return;
    if (gutter.dataset.flareSplitterValue !== undefined) { registerValueSplitter(gutter, orientation, dotNetRef); return; }
    // The limits are read when they are used, so new MinSize/MaxSize parameters apply without re-registering.
    const limit = (name, fallback) => gutter.dataset[name] ?? fallback;
    // Reflect the (possibly auto-detected) axis on the element so the handle renders correctly.
    _flareSplitterReflect(gutter, _flareSplitterHoriz(gutter, orientation));

    let horiz = true, prev = null, next = null, prevSize = 0, total = 0, startSize = 0;
    const measure = () => {
        prev = gutter.previousElementSibling; next = gutter.nextElementSibling;
        if (!prev || !next) return false;
        horiz = _flareSplitterHoriz(gutter, orientation);
        _flareSplitterReflect(gutter, horiz);
        prevSize = horiz ? prev.getBoundingClientRect().width : prev.getBoundingClientRect().height;
        total = prevSize + (horiz ? next.getBoundingClientRect().width : next.getBoundingClientRect().height);
        return true;
    };
    const limits = () => ({
        minPx: _flareParsePx(limit('flareSplitterMin', minSize)),
        maxPx: _flareParsePx(limit('flareSplitterMax', maxSize)),
        nextMinPx: _flareNextLimit(gutter, 'flareSplitterNextMin'),
        nextMaxPx: _flareNextLimit(gutter, 'flareSplitterNextMax'),
    });
    const apply = value => {
        const l = limits();
        _flareApplySiblingSize(gutter, prev, next, horiz, value, total, l.minPx, l.maxPx, l.nextMinPx, l.nextMaxPx, dotNetRef);
    };
    const step = () => Math.max(1, Number(gutter.dataset.flareSplitterKeyboardStep) || 16);
    const keyboard = e => {
        if (e.target !== gutter || !measure()) return;
        const sign = _flareVisualSign(gutter, horiz);
        if (e.key === 'Home') apply(0);
        else if (e.key === 'End') apply(total);
        else if (e.key === (horiz ? 'ArrowRight' : 'ArrowDown')) apply(prevSize + sign * step());
        else if (e.key === (horiz ? 'ArrowLeft' : 'ArrowUp')) apply(prevSize - sign * step());
        else return;
        e.preventDefault();
    };
    gutter.addEventListener('keydown', keyboard);
    const reflectRange = () => {
        // Not while a gesture owns the sizes: measure() writes the shared prevSize/total the drag reads.
        if (document.body.style.cursor || !measure()) return;
        const l = limits();
        _flareSplitterRange(gutter, prevSize, total, l.minPx, l.maxPx, l.nextMinPx, l.nextMaxPx);
    };
    if (measure()) {
        const l = limits();
        _flareSplitterRange(gutter, prevSize, total, l.minPx, l.maxPx, l.nextMinPx, l.nextMaxPx);
    }
    // A theme arriving, a parent reflowing or a pane being added changes the neighbours without a gesture:
    // keep the accessible range describing the layout that is actually there.
    let rangeObserver;
    if (typeof ResizeObserver !== 'undefined') {
        rangeObserver = new ResizeObserver(reflectRange);
        if (gutter.previousElementSibling) rangeObserver.observe(gutter.previousElementSibling);
        if (gutter.nextElementSibling) rangeObserver.observe(gutter.nextElementSibling);
    }
    const off = startDrag(gutter, {
        onStart() {
            prev = gutter.previousElementSibling;
            next = gutter.nextElementSibling;
            if (!prev || !next) return;
            horiz = _flareSplitterHoriz(gutter, orientation); // re-resolve in case the layout changed
            prevSize = horiz ? prev.getBoundingClientRect().width : prev.getBoundingClientRect().height;
            startSize = prevSize;
            const nextSize = horiz ? next.getBoundingClientRect().width : next.getBoundingClientRect().height;
            total = prevSize + nextSize;
            document.body.style.cursor = horiz ? 'col-resize' : 'row-resize';
        },
        onMove(dx, dy) {
            if (!prev || !next) return;
            const along = horiz ? dx : dy;
            // The browser resizes the neighbours live; .NET needs one value when the drag ends, not a
            // round trip for every pointer event.
            const l = limits();
            _flareApplySiblingSize(gutter, prev, next, horiz, prevSize + _flareVisualSign(gutter, horiz) * along, total,
                l.minPx, l.maxPx, l.nextMinPx, l.nextMaxPx, null);
        },
        onEnd() {
            document.body.style.cursor = '';
            if (!prev || !next) return;
            const size = horiz ? prev.getBoundingClientRect().width : prev.getBoundingClientRect().height;
            if (Math.round(size) === Math.round(startSize)) return;
            dotNetRef?.invokeMethodAsync('OnSplitChanged', Math.round(size) + 'px').catch(() => { });
        },
    });
    _splitters.keep(gutter, _flareWatchAxis(gutter, orientation, () => {
        rangeObserver?.disconnect();
        off(); gutter.removeEventListener('keydown', keyboard);
    }));
}

export function nudgeSiblingSplitter(gutter, orientation, deltaPx, keyAxis, minSize, maxSize, dotNetRef) {
    if (!gutter) return;
    const horiz = _flareSplitterHoriz(gutter, orientation);
    // Ignore arrow keys perpendicular to the resize axis.
    if ((horiz && keyAxis !== 'x') || (!horiz && keyAxis !== 'y')) return;
    const prev = gutter.previousElementSibling;
    const next = gutter.nextElementSibling;
    if (!prev || !next) return;
    const prevSize = horiz ? prev.getBoundingClientRect().width : prev.getBoundingClientRect().height;
    const nextSize = horiz ? next.getBoundingClientRect().width : next.getBoundingClientRect().height;
    const total = prevSize + nextSize;
    _flareApplySiblingSize(gutter, prev, next, horiz, prevSize + deltaPx, total,
        _flareParsePx(minSize), _flareParsePx(maxSize),
        _flareNextLimit(gutter, 'flareSplitterNextMin'), _flareNextLimit(gutter, 'flareSplitterNextMax'), dotNetRef);
}

export function removeSiblingSplitter(gutter) {
    _splitters.drop(gutter);
}

// Share of the available axis length taken by the first pane. The two pane boxes exclude the gutter.
export function measureSplitFraction(scope, target, axis) {
    if (!scope || !target) return -1;
    const dim = axis === 'vertical' ? 'height' : 'width';
    const size = target.getBoundingClientRect()[dim];
    const other = scope.querySelector(':scope > [data-flare-splitpane-second]');
    const total = other ? size + other.getBoundingClientRect()[dim] : scope.getBoundingClientRect()[dim];
    return total > 0 ? Math.min(1, Math.max(0, size / total)) : -1;
}

export const flareColorPicker = (() => {
    const _state = new Map(); // canvas el -> { dotNetRef, hue, sat, l, _cleanup }

    function _drawCanvas(canvas, hue) {
        const ctx = canvas.getContext('2d');
        const w = canvas.width, h = canvas.height;
        const hueColor = `hsl(${hue},100%,50%)`;
        const gradH = ctx.createLinearGradient(0, 0, w, 0);
        gradH.addColorStop(0, '#fff');
        gradH.addColorStop(1, hueColor);
        ctx.fillStyle = gradH;
        ctx.fillRect(0, 0, w, h);
        const gradV = ctx.createLinearGradient(0, 0, 0, h);
        gradV.addColorStop(0, 'rgba(0,0,0,0)');
        gradV.addColorStop(1, '#000');
        ctx.fillStyle = gradV;
        ctx.fillRect(0, 0, w, h);
    }

    function _drawCrosshair(canvas, sat, l) {
        const ctx = canvas.getContext('2d');
        const w = canvas.width, h = canvas.height;
        const x = (sat / 100) * w;
        const y = (1 - l / 100) * h;
        ctx.save();
        ctx.beginPath();
        ctx.arc(x, y, 6, 0, Math.PI * 2);
        ctx.strokeStyle = '#fff';
        ctx.lineWidth = 2;
        ctx.stroke();
        ctx.beginPath();
        ctx.arc(x, y, 6, 0, Math.PI * 2);
        ctx.strokeStyle = 'rgba(0,0,0,0.4)';
        ctx.lineWidth = 1;
        ctx.stroke();
        ctx.restore();
    }

    function _render(canvas) {
        const s = _state.get(canvas);
        if (!s) return;
        _drawCanvas(canvas, s.hue);
        _drawCrosshair(canvas, s.sat, s.l);
    }

    // Pointer events carry clientX/clientY directly (mouse, pen and touch), so no touch branching.
    function _pickFromEvent(canvas, e) {
        const rect = canvas.getBoundingClientRect();
        const x = Math.max(0, Math.min(e.clientX - rect.left, rect.width));
        const y = Math.max(0, Math.min(e.clientY - rect.top, rect.height));
        return { sat: (x / rect.width) * 100, l: (1 - y / rect.height) * 100 };
    }

    return {
        init(canvas, dotNetRef, hue, sat, l) {
            if (!canvas) return;
            const existing = _state.get(canvas);
            if (existing) {
                existing.dotNetRef = dotNetRef;
                existing.hue = hue;
                existing.sat = sat;
                existing.l = l;
                _render(canvas);
                return;
            }

            const state = { dotNetRef, hue, sat, l };
            _state.set(canvas, state);

            function pick(e) {
                const { sat: ns, l: nl } = _pickFromEvent(canvas, e);
                state.sat = ns; state.l = nl;
                _render(canvas);
                dotNetRef.invokeMethodAsync('OnCanvasPick', ns, nl).catch(() => { });
            }

            state._cleanup = startDrag(canvas, { onStart: pick, onMove: (dx, dy, e) => pick(e) });
            _render(canvas);
        },

        setHue(canvas, hue) {
            const s = _state.get(canvas);
            if (!s) return;
            s.hue = hue;
            _render(canvas);
        },

        setSatL(canvas, sat, l) {
            const s = _state.get(canvas);
            if (!s) return;
            s.sat = sat; s.l = l;
            _render(canvas);
        },

        destroy(canvas) {
            const s = _state.get(canvas);
            if (s) { s._cleanup?.(); _state.delete(canvas); }
        }
    };
})();

