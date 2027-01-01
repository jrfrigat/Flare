// Flare unified pointer-drag module.
//
// One gesture primitive (startDrag) plus the component behaviours that build on it: the resizable
// handle, the sibling splitter, and the colour-picker canvas. Before this module each of these
// re-implemented the same pointerdown -> track delta -> apply -> notify .NET skeleton (with subtly
// different mouse-vs-pointer and capture handling). Centralising it here means one touch-capable,
// pointer-captured implementation. The drag-and-drop TRANSFER layer that rides on startDrag lives in
// flare-dragdrop.js.

import { registry } from './flare-dom.js';
import { startDrag, reflectResizeRange, oneLengthResize } from './flare-drag-primitives.js';

export { startDrag, registerResizeHandle, removeResizeHandle } from './flare-drag-primitives.js';
export { registerDialogDrag, removeDialogDrag, registerPanelResize, removePanelResize, registerDialogResize, removeDialogResize } from './flare-drag-dialogs.js';
export { flareColorPicker } from './flare-drag-colorpicker.js';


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
