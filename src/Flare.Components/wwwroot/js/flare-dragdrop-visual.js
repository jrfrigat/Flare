// Drag preview, drop indicator and edge auto-scroll helpers for the drag-and-drop layer.

// The preview and the indicator join the top layer while the gesture runs: a modal dialog is in the
// top layer too, and a reorder inside it must still show what is being dragged. The attribute is added
// here rather than in CSS because an element carrying it is display:none until it is shown.
function raiseDragNode(node) {
    if (typeof node.showPopover !== 'function') return;
    node.setAttribute('popover', 'manual');
    try { node.showPopover(); } catch { }
}

export function makePreview(sourceEl) {
    const r = sourceEl.getBoundingClientRect();
    const cs = getComputedStyle(sourceEl);
    const node = sourceEl.cloneNode(true);
    node.removeAttribute('id');
    node.classList.add('flare-drag-preview');
    node.classList.remove('flare-draggable--dragging');
    node.style.width = r.width + 'px';
    node.style.height = r.height + 'px';
    // The top-layer popover defaults would replace the source's look; keep the computed box and colours.
    // The longhands survive a source whose sides differ, where the computed shorthands come back empty.
    node.style.borderTop = cs.borderTop;
    node.style.borderRight = cs.borderRight;
    node.style.borderBottom = cs.borderBottom;
    node.style.borderLeft = cs.borderLeft;
    node.style.paddingTop = cs.paddingTop;
    node.style.paddingRight = cs.paddingRight;
    node.style.paddingBottom = cs.paddingBottom;
    node.style.paddingLeft = cs.paddingLeft;
    node.style.backgroundColor = cs.backgroundColor;
    node.style.color = cs.color;
    document.body.appendChild(node);
    raiseDragNode(node);
    return { node, grabX: 0, grabY: 0, left: r.left, top: r.top };
}

export function makeIndicator() {
    const node = document.createElement('div');
    node.className = 'flare-drag-indicator';
    node.hidden = true;
    document.body.appendChild(node);
    raiseDragNode(node);
    return node;
}

export function placeIndicator(node, hit) {
    if (!hit || hit.edge === 'into' || !hit.overEl) { node.hidden = true; return; }
    const r = hit.hitEl.getBoundingClientRect();
    node.classList.toggle('flare-drag-indicator--horizontal', !hit.row);
    if (hit.row) {
        node.style.left = (hit.edge === 'before' ? r.left : r.right) + 'px';
        node.style.top = r.top + 'px';
        node.style.width = '';
        node.style.height = r.height + 'px';
    } else {
        node.style.left = r.left + 'px';
        node.style.top = (hit.edge === 'before' ? r.top : r.bottom) + 'px';
        node.style.width = r.width + 'px';
        node.style.height = '';
    }
    node.hidden = false;
}

// A board that scrolls sideways keeps columns off-screen, and `elementFromPoint` outside the viewport
// returns null - so without this a card cannot be moved to a column you cannot see, which on a phone is
// most of them. It runs on a FRAME loop rather than on pointermove: a pointer held still at the edge
// stops firing moves, and that is exactly when the scrolling has to keep going.
const SCROLL_EDGE = 56;   // px band at a container's edge where scrolling starts
const SCROLL_MAX = 20;    // px per frame at the very edge, tapering to 0 at the band's inner rim

function _scrollsOn(el, axis) {
    const s = getComputedStyle(el);
    const overflow = axis === 'x' ? s.overflowX : s.overflowY;
    if (overflow !== 'auto' && overflow !== 'scroll') return false;
    return axis === 'x' ? el.scrollWidth > el.clientWidth + 1 : el.scrollHeight > el.clientHeight + 1;
}

function _scroller(from, axis) {
    for (let n = from; n && n !== document.body; n = n.parentElement)
        if (_scrollsOn(n, axis)) return n;
    return null;
}

function _velocity(pos, min, max) {
    if (pos < min + SCROLL_EDGE) return -Math.ceil(SCROLL_MAX * Math.min(1, (min + SCROLL_EDGE - pos) / SCROLL_EDGE));
    if (pos > max - SCROLL_EDGE) return Math.ceil(SCROLL_MAX * Math.min(1, (pos - (max - SCROLL_EDGE)) / SCROLL_EDGE));
    return 0;
}

// Returns whether anything actually moved, which is the signal to re-run the hit test: the pointer has
// not moved, but what is under it has.
export function autoScroll(x, y) {
    const cx = Math.max(0, Math.min(x, innerWidth - 1));
    const cy = Math.max(0, Math.min(y, innerHeight - 1));
    const under = document.elementFromPoint(cx, cy);
    if (!under) return false;
    let moved = false;

    const sx = _scroller(under, 'x');
    if (sx) {
        const b = sx.getBoundingClientRect();
        const v = _velocity(cx, b.left, b.right);
        if (v) { const was = sx.scrollLeft; sx.scrollLeft += v; moved = moved || sx.scrollLeft !== was; }
    }

    const sy = _scroller(under, 'y');
    if (sy) {
        const b = sy.getBoundingClientRect();
        const v = _velocity(cy, b.top, b.bottom);
        if (v) { const was = sy.scrollTop; sy.scrollTop += v; moved = moved || sy.scrollTop !== was; }
    }
    else {
        // The page itself is the outermost container: a long list scrolls the document, not a box.
        const v = _velocity(cy, 0, innerHeight);
        if (v) { const was = scrollY; scrollBy(0, v); moved = moved || scrollY !== was; }
    }

    return moved;
}
