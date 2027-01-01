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

export { reflectResizeRange, oneLengthResize };
