// Fixed-position anchored panels, placement and the top-layer registry.
import { all, listen, registry } from './flare-dom.js';

// A CSS length resolved to pixels, so a theme's token keeps deciding the distance from the trigger
// rather than a number baked into this file. px, rem and em cover every unit the tokens use.
export function cssLengthPx(el, name, fallback) {
    const raw = getComputedStyle(el).getPropertyValue(name).trim();
    const n = parseFloat(raw);
    if (!Number.isFinite(n)) return fallback;
    if (raw.endsWith('rem')) return n * parseFloat(getComputedStyle(document.documentElement).fontSize);
    if (raw.endsWith('em')) return n * parseFloat(getComputedStyle(el).fontSize);
    return n;
}

// A floating panel has to be readable wherever its component was placed - in a Card, in a scrolling
// grid, in a dialog. `position: fixed` is only half of that: it escapes an ancestor's `overflow`, and
// it still loses to a later stacking context. The top layer is the other half - it paints above every
// stacking context on the page and is clipped by nothing - and the `popover` attribute is how a plain
// element is put in it.
//
// The attribute is added HERE and not in the markup on purpose. An element carrying `popover` is
// `display: none` until something shows it, so a page whose JS never ran would render no panel at all;
// adding it from the code that immediately shows it means a failed interop degrades to the plain fixed
// panel, which is what the select family shipped before this. `manual` rather than `auto`: light
// dismiss and the Escape handling stay with the component, which already owns both.
function promote(panel) {
    if (typeof panel.showPopover !== 'function') return;
    const open = panel.matches(':popover-open');
    if (!panel.hasAttribute('popover')) panel.setAttribute('popover', 'manual');
    // Showing an already-shown popover throws, and a re-position on an open panel hits that every time.
    if (!open) {
        try { panel.showPopover(); } catch { return; }
        // A toast outranks a modal without being opened by it: one raised before the dialog opened has
        // to stay readable above it. Re-showing an open popover moves it to the top of the top layer; a
        // re-position of an already-open panel must not bounce it.
        if (panel.dataset.flareTopLayer === 'modal') raiseOpenToasts();
    }
}

function raiseOpenToasts() {
    for (const toast of document.querySelectorAll('[data-flare-top-layer="toast"]')) {
        if (!toast.matches(':popover-open')) continue;
        try { toast.hidePopover(); toast.showPopover(); } catch { }
    }
}

function demote(panel) {
    if (!panel || !panel.hasAttribute('popover')) return;
    // A panel removed from the DOM leaves the top layer on its own; one still connected has to be told.
    try { if (panel.isConnected && panel.matches(':popover-open')) panel.hidePopover(); } catch { }
    panel.removeAttribute('popover');
}

// Positions a popup panel as position:fixed against its anchor so it escapes any ancestor clipping
// context -- a Card's overflow:hidden, a grid's scroll container, a dialog -- and promotes it to the
// top layer so nothing paints over it. Re-positions on scroll (capture phase, so nested scrollers
// count) and resize until removeAnchoredPanel(id) is called.
//
// options:
//   placement   'bottom-start' (default) | 'bottom' | 'bottom-end' | the same for top/left/right.
//               The side flips when the panel does not fit and the opposite side has more room;
//               the alignment does not flip, it is clamped to the viewport like everything else.
//               Start/end follow the writing direction on the inline edges (top/bottom), and name the
//               block edges (top/bottom) on the left/right sides, where RTL never moves them.
//   gap         distance from the anchor in px (default 4).
//   gapToken    name of a CSS custom property, read from the panel, holding the distance; wins over
//               gap when it resolves to a length, so the theme decides it.
//   matchWidth  keep the panel at least as wide as the anchor.
//   anchorPoint {xPct, yPct} - anchor to a POINT inside the anchor element rather than to its box,
//               given as a percentage of that box. This is how a chart tooltip anchors to a data
//               point: the percentage is what the component already knows, and re-measuring the
//               element on scroll keeps the point correct without the caller re-sending it.
//   anchorRect  {x, y, width, height} in viewport coordinates - an anchor with no element at all
//               (a context menu pinned to the pointer). Static by nature, so it does not follow
//               scrolling; nothing that uses it did before either.
//   topLayer    false to keep the panel out of the top layer (default true).
//
// Height: a panel taller than the room on the side it lands on is capped to that room and scrolls inside
// (inline max-height + overflow-y), so no panel covers its anchor or leaves the screen - whether or not
// its own stylesheet limits its height. The room is also published as --flare-anchored-room, so a list
// nested inside the panel can shrink itself instead of the panel growing a second scrollbar. A panel
// whose size changes while open (a tab switch, a month with one more week) is placed again.
const _anchoredPanels = registry();
// id -> the element currently held in the top layer. Separate from the listener registry because the
// two have different lifetimes: a panel that follows a moving anchor (a chart tooltip tracking the
// pointer) re-registers its listeners on every move, and hiding and re-showing the popover each time
// would restart its animation and flicker. The top layer is released when the panel CHANGES or when
// the caller removes it, not on every re-position.
const _topLayer = new Map();

const SIDES = ['bottom', 'top', 'left', 'right'];
const ROOM_VAR = '--flare-anchored-room';
const WIDTH_VAR = '--flare-anchored-width';
// A panel that has to scroll inside itself can name the element that does the scrolling. The cap then
// goes there instead of on the panel, which lets the panel paint the arrow OUTSIDE its border box.
const SCROLL_TARGET = ':scope > [data-flare-panel-scroll]';
// Where the anchor's centre lands inside the panel, for an arrow that has to point at the trigger even
// after the panel was shifted away from its preferred alignment.
const ARROW_VAR = '--_flare-anchor-offset';

// Undoes the height cap a placement put on the panel; only the engine's own inline values are touched.
function uncap(panel) {
    if (!('flareCapped' in panel.dataset)) return;
    delete panel.dataset.flareCapped;
    const scroller = panel.querySelector(SCROLL_TARGET);
    if (scroller) { scroller.style.maxHeight = ''; scroller.style.overflowY = ''; }
    panel.style.maxHeight = '';
    panel.style.overflowY = '';
    panel.style.removeProperty(ROOM_VAR);
    panel.style.removeProperty(ARROW_VAR);
}

// Re-places a panel whose own size changed after it was placed. The first report, which only states the
// size the panel already had, and any report of an unchanged size are ignored, so capping inside place()
// cannot feed back into itself.
function observeSize(panel, place, width, height) {
    if (typeof ResizeObserver !== 'function') return () => { };
    let w = width, h = height;
    const ro = new ResizeObserver(() => {
        const nw = panel.offsetWidth, nh = panel.offsetHeight;
        if (nw === w && nh === h) return;
        place();
        w = panel.offsetWidth; h = panel.offsetHeight;
    });
    ro.observe(panel);
    return () => ro.disconnect();
}

export function positionAnchoredPanel(id, anchor, panel, options) {
    _anchoredPanels.drop(id);
    const held = _topLayer.get(id);
    if (held && held !== panel) { _topLayer.delete(id); demote(held); }
    if (!panel) return;
    // .NET sends the options as a JSON string; an object is accepted too.
    const opts = typeof options === 'string' ? JSON.parse(options) : (options || {});
    const fixedRect = opts.anchorRect;
    if (!anchor && !fixedRect) return;
    // Apply resting-state changes together before reading computed styles or geometry.
    panel.style.position = 'fixed';
    panel.style.margin = '0';
    panel.dataset.flarePlaced = '';
    if (opts.topLayer !== false) { promote(panel); _topLayer.set(id, panel); }
    // A gap token lets the theme decide the distance; the number is the fallback when it is unset.
    const gap = opts.gapToken ? cssLengthPx(panel, opts.gapToken, opts.gap ?? 4) : (opts.gap ?? 4);
    const margin = 4; // keep this far from the viewport edge
    const point = opts.anchorPoint;
    const offset = opts.anchorOffset;
    const parts = String(opts.placement || 'bottom-start').split('-');
    const wantSide = SIDES.includes(parts[0]) ? parts[0] : 'bottom';
    // Start/End name the INLINE edges when the side is top or bottom, so RTL swaps the physical edge
    // there. On a left/right side the alignment is the block axis (top/bottom), which writing direction
    // never moves. Left/Right themselves stay physical: a caller asking for the left side wants the left
    // side in both writing directions.
    const logical = parts[1] === 'start' || parts[1] === 'end' ? parts[1] : (parts.length > 1 ? 'start' : 'center');
    const inlineAxis = wantSide === 'top' || wantSide === 'bottom';
    const rtl = getComputedStyle(panel).direction === 'rtl';
    const align = inlineAxis && rtl && logical === 'start' ? 'end'
        : inlineAxis && rtl && logical === 'end' ? 'start'
            : logical;

    const anchorBox = () => {
        if (fixedRect) {
            const w = fixedRect.width ?? 0, h = fixedRect.height ?? 0;
            return { left: fixedRect.x, top: fixedRect.y, right: fixedRect.x + w, bottom: fixedRect.y + h, width: w, height: h };
        }
        const r = anchor.getBoundingClientRect();
        if (!point && !offset) return r;
        // Collapse the anchor to the requested point inside it - the panel then treats that point as a
        // zero-size anchor, so every placement and flip rule below applies to it unchanged. Percentages
        // suit a caller that thinks in the element's own coordinate space (a chart's viewBox); pixels
        // suit one that has already measured (a code editor's caret).
        const x = offset ? r.left + (offset.x ?? 0) : r.left + r.width * ((point.xPct ?? 0) / 100);
        const y = offset ? r.top + (offset.y ?? 0) : r.top + r.height * ((point.yPct ?? 0) / 100);
        return { left: x, top: y, right: x, bottom: y, width: 0, height: 0 };
    };

    let measuredWidth, measuredHeight;
    const place = () => {
        // Kept across the uncap below: an engine that resets the scroll of a box that briefly stops
        // overflowing would otherwise throw a scrolled panel back to its top on every page scroll.
        const scrolled = panel.scrollTop;
        uncap(panel);
        const a = anchorBox();
        // The band the reader can actually SEE, not the window. An on-screen keyboard shrinks the
        // visual viewport and fires no window resize, so a panel opened from the field the user just
        // tapped - which is every select and every picker - was placed against a viewport half of
        // which the keyboard was covering, and landed underneath it. Pinch-zoom shifts the same band.
        // Coordinates stay in the layout viewport, which is what position:fixed and
        // getBoundingClientRect both speak, so the offsets are what convert between the two.
        const vv = window.visualViewport;
        const vTop = vv ? vv.offsetTop : 0, vLeft = vv ? vv.offsetLeft : 0;
        const vh = vv ? vv.height : window.innerHeight, vw = vv ? vv.width : window.innerWidth;
        const vBottom = vTop + vh, vRight = vLeft + vw;
        panel.style.setProperty(WIDTH_VAR, `${Math.max(0, vw - 2 * margin)}px`);
        // A panel the user resized keeps that width: rewriting it to the anchor's on every scroll or
        // window resize would undo the gesture from the next placement on.
        if (opts.matchWidth && !('flareUserSized' in panel.dataset)) {
            // At least as wide as the field, and wider when an option needs it. Pinning the panel to
            // the field's width made the list clip the very values it exists to show - a name only
            // slightly longer than its box became unreadable at the point of choosing it. Capped so
            // a long option widens the list without pushing it off the screen.
            panel.style.minWidth = `${a.width}px`;
            panel.style.width = 'max-content';
            panel.style.maxWidth = `${vw - 2 * margin}px`;
        }
        let p = panel.getBoundingClientRect();
        const room = { top: a.top - vTop, bottom: vBottom - a.bottom, left: a.left - vLeft, right: vRight - a.right };
        const opposite = { top: 'bottom', bottom: 'top', left: 'right', right: 'left' };
        const need = (s) => (s === 'top' || s === 'bottom' ? p.height : p.width) + gap;
        // Flip only when the preferred side is short AND the opposite one is roomier: a panel taller
        // than the viewport fits nowhere, and flipping it would just move the clipped half.
        const side = room[wantSide] >= need(wantSide) || room[wantSide] >= room[opposite[wantSide]]
            ? wantSide
            : opposite[wantSide];

        // The room the panel actually gets on that side. A panel that does not fit is capped to it and
        // scrolls inside; nested lists read the same number from the custom property and shrink first.
        const vertical = side === 'top' || side === 'bottom';
        // An off-screen anchor can offer more room than the visible viewport itself.
        const avail = Math.floor(Math.min(vh - 2 * margin, vertical ? room[side] - gap - margin : vh - 2 * margin));
        if (p.height > avail && avail > 0) {
            panel.dataset.flareCapped = '';
            panel.style.setProperty(ROOM_VAR, `${avail}px`);
            if (panel.getBoundingClientRect().height > avail) {
                const target = panel.querySelector(SCROLL_TARGET) || panel;
                target.style.maxHeight = `${avail}px`;
                target.style.overflowY = 'auto';
            }
            p = panel.getBoundingClientRect();
            if (scrolled) panel.scrollTop = scrolled;
        }

        let top, left;
        if (side === 'bottom' || side === 'top') {
            top = side === 'bottom' ? a.bottom + gap : a.top - p.height - gap;
            left = align === 'end' ? a.right - p.width
                : align === 'center' ? a.left + a.width / 2 - p.width / 2
                    : a.left;
        } else {
            left = side === 'right' ? a.right + gap : a.left - p.width - gap;
            top = align === 'end' ? a.bottom - p.height
                : align === 'center' ? a.top + a.height / 2 - p.height / 2
                    : a.top;
        }
        // Reuse the clean layout for the observer before coordinate writes invalidate it.
        measuredWidth = panel.offsetWidth;
        measuredHeight = panel.offsetHeight;
        panel.style.top = `${Math.max(vTop + margin, Math.min(top, vBottom - p.height - margin))}px`;
        panel.style.left = `${Math.max(vLeft + margin, Math.min(left, vRight - p.width - margin))}px`;
        // The arrow sits on the side facing the anchor; its offset is the anchor's centre measured from
        // the panel's start/end, clamped so the tip stays on the panel after a shift.
        const arrowSpan = 12;
        const finalTop = parseFloat(panel.style.top) || 0;
        const finalLeft = parseFloat(panel.style.left) || 0;
        const arrowX = Math.max(arrowSpan, Math.min((a.left + a.right) / 2 - finalLeft, p.width - arrowSpan));
        const arrowY = Math.max(arrowSpan, Math.min((a.top + a.bottom) / 2 - finalTop, p.height - arrowSpan));
        panel.style.setProperty(ARROW_VAR, `${vertical ? arrowX : arrowY}px`);
        // `flarePlaced` already switched resting CSS off before measurement: fallback edges and
        // centring transforms must not affect the box being measured. `flareSide` is where it landed,
        // which is what an arrow points away from; the placement parameter is only a preference.
        panel.dataset.flareSide = side;
    };

    place();

    _anchoredPanels.keep(id, all(
        () => uncap(panel),
        () => panel.style.removeProperty(WIDTH_VAR),
        observeSize(panel, place, measuredWidth, measuredHeight),
        // Capture phase so nested scrollers count - except the panel's own scrolling, which moves nothing
        // the placement depends on.
        listen(window, 'scroll', (e) => { if (!(e.target instanceof Node && panel.contains(e.target))) place(); },
            { passive: true, capture: true }),
        listen(window, 'resize', place, { passive: true }),
        // The keyboard opening and closing reaches the page only here; listen() ignores a null target,
        // so a browser without visualViewport keeps the two above and nothing else changes.
        listen(window.visualViewport, 'resize', place, { passive: true }),
        listen(window.visualViewport, 'scroll', place, { passive: true }),
    ));
}

// The anchor named by its DOM id, for a panel whose anchor is one of many rendered in a loop: a single
// captured element reference there holds whichever one rendered last, which is not the one that opened.
export function positionAnchoredPanelById(id, anchorElementId, panel, options) {
    positionAnchoredPanel(id, document.getElementById(anchorElementId), panel, options);
}

export function removeAnchoredPanel(id) {
    _anchoredPanels.drop(id);
    const held = _topLayer.get(id);
    if (held) { _topLayer.delete(id); demote(held); }
}

// The top layer on its own, for a panel that computes its own coordinates.
export function raiseToTopLayer(panel) {
    if (panel) promote(panel);
}

export function dropFromTopLayer(panel) {
    demote(panel);
}
