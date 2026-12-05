// Flare overlay/popup behaviours: dialog Esc handling, focus trap, outside-click dismiss and
// fixed-position anchored panels. Extracted from the former flare-theme.js god-module so dialogs,
// drawers, selects and pickers import only what they use.
//
// The body scroll-lock moved to flare-scroll.js (Flare.Components.IScrollService): one counter has to
// own body.style.overflow, or two modules take turns restoring each other's saved value.

import { all, listen, registry } from './flare-dom.js';

// Every open dialog used to attach its own keydown, and every open popup its own capture-phase
// pointerdown, so one keystroke or one click walked N independent handlers that each did the same test.
// A bus keeps ONE listener alive while its registry is non-empty and hands the event to the entries, so
// the cost of a second open overlay is a map entry rather than a listener. Attaching and detaching are
// tied to the registry being non-empty, which also means a caller cannot leak a listener by forgetting
// to remove one - dropping the last entry takes it down.
function documentBus(type, options) {
    const entries = new Map();
    let attached = false;

    const dispatch = (e) => {
        // Snapshot: a handler is allowed to remove itself (a dismiss closes its own popup).
        for (const fn of [...entries.values()]) fn(e);
    };

    return {
        set(id, fn) {
            entries.set(id, fn);
            if (!attached) { document.addEventListener(type, dispatch, options); attached = true; }
        },
        delete(id) {
            if (!entries.delete(id)) return;
            if (entries.size === 0 && attached) { document.removeEventListener(type, dispatch, options); attached = false; }
        },
        get size() { return entries.size; },
    };
}

const _escHandlers = documentBus('keydown');

// Open dismissible popups, oldest first. Escape belongs to the newest one: a menu, select or picker above a
// dialog closes alone, and the dialog underneath never sees that key. The stack is explicit; the old rule
// inferred the owner from aria-expanded on the focused element, and a menu that moves focus into its panel -
// which is not inside the activator - fell through to the dialog.
const _popupLayers = [];
let _popupEscAttached = false;

const _popupEscape = (e) => {
    if (e.key !== 'Escape' || _popupLayers.length === 0) return;
    const top = _popupLayers[_popupLayers.length - 1];
    // The layer may remove itself before the dialog handlers on the same node run; the mark keeps this key
    // from reaching them. bUnit/Blazor still sees the event as handled by the popup.
    e.flarePopupHandled = true;
    top.dotNetRef.invokeMethodAsync(top.method).catch(() => { });
};

/** Registers an open popup as the topmost Escape layer. Registers replaced ids at the top. */
export function pushPopupLayer(id, dotNetRef, method) {
    removePopupLayer(id);
    const panel = [...document.querySelectorAll('[data-flare-popup-layer]')]
        .find(el => el.getAttribute('data-flare-popup-layer') === id);
    _popupLayers.push({ id, dotNetRef, method, panel });
    if (!_popupEscAttached) {
        document.addEventListener('keydown', _popupEscape);
        _popupEscAttached = true;
    }
}

/** Removes a popup layer; its id may already be gone. */
export function removePopupLayer(id) {
    const index = _popupLayers.findIndex(layer => layer.id === id);
    if (index < 0) return;
    _popupLayers.splice(index, 1);
    if (_popupLayers.length === 0 && _popupEscAttached) {
        document.removeEventListener('keydown', _popupEscape);
        _popupEscAttached = false;
    }
}

// The focused trigger of an open popup still reports aria-expanded="true" before the popup registers its
// layer, which crosses a Blazor round trip. The C# key handler closes the list in that window, so the
// dialog underneath must not read the same Escape as its own. Only a control that OWNS a popup counts:
// a disclosure - an accordion header, a tree item, a detail row - also carries aria-expanded, and Escape
// there closes the dialog.
const _focusedPopupOwner = (e) => {
    if (!(e.target instanceof Element)) return false;
    const owner = e.target.closest('[aria-expanded="true"]');
    if (!owner) return false;
    return owner.hasAttribute('aria-haspopup')
        || owner.getAttribute('role') === 'combobox'
        || owner.hasAttribute('aria-autocomplete');
};

// What owned this key has to be read BEFORE any listener can act on it. Blazor WebAssembly runs the
// component's own keydown handler inside the same dispatch, so a select closes itself - clearing
// aria-expanded and removing its layer - before this module's document listeners run, and the dialog
// would then read a page with no popup and close as well. The window's capture phase is the first stop
// of the event, ahead of every listener registered by Blazor or by this module. Server rendering has a
// round trip after the dispatch and sees the same state either way.
const _markEscapeOwner = (e) => {
    if (e.key !== 'Escape') return;
    // Server rendering can remove the panel before its interop cleanup reaches the browser. A layer
    // tied to that panel must release the next key immediately; a connected panel still owns Escape
    // if the application declined its dismissal.
    for (let i = _popupLayers.length - 1; i >= 0; i--) {
        const layer = _popupLayers[i];
        if (layer.panel && !layer.panel.isConnected) removePopupLayer(layer.id);
    }
    e.flarePopupOwned = _popupLayers.length > 0 || _focusedPopupOwner(e);
};
window.addEventListener('keydown', _markEscapeOwner, true);

export function registerDialogEscHandler(id, dotNetRef) {
    _escHandlers.set(id, (e) => {
        if (e.key === 'Escape' && !e.flarePopupHandled
            && !(e.flarePopupOwned ?? (_popupLayers.length > 0 || _focusedPopupOwner(e)))
            && (!_focusOrder.length || _focusOrder.at(-1) === id)) {
            e.preventDefault();
            dotNetRef.invokeMethodAsync('CloseFromEsc').catch(() => { });
        }
    });
}

export function removeDialogEscHandler(id) {
    _escHandlers.delete(id);
}

const FOCUSABLE_SELECTORS =
    ':is(a[href], button, input, select, textarea, [tabindex])' +
    ':not([disabled]):not([tabindex="-1"])';

const visibleFocusTarget = el => !el.closest('[hidden], [inert]') && el.getClientRects().length > 0;

const _focusTraps = registry();
const _focusOrder = [];

// The last few elements that received focus. A field inside a dialog can take autofocus before the trap is
// set up, and the trap still has to return focus to the element that opened the dialog, not to that field.
// The module is imported as the app starts, so the history covers the first dialog too.
// It starts with whatever already had focus when the module loaded.
const _focusHistory = document.activeElement && document.activeElement !== document.body ? [document.activeElement] : [];
document.addEventListener('focusin', (e) => {
    const target = e.target;
    if (!(target instanceof Element)) return;
    const index = _focusHistory.indexOf(target);
    if (index >= 0) _focusHistory.splice(index, 1);
    _focusHistory.push(target);
    if (_focusHistory.length > 8) _focusHistory.shift();
}, true);

function focusOutside(dialogEl) {
    const active = document.activeElement;
    if (active && active !== document.body && !dialogEl.contains(active)) return active;
    return _focusHistory.findLast(el => el.isConnected && !dialogEl.contains(el)) ?? active;
}

// `background` registers the trap UNDER the traps already open instead of on top of them. A drawer that
// turns into a modal because the viewport narrowed is underneath a dialog opened after it - in the layer
// ladder (modal above drawer) and therefore in the keyboard stack too: it must not take focus or Escape
// from that dialog. Once the dialog closes the drawer becomes the topmost trap and its focusin handler
// takes over.
export function trapFocus(id, dialogEl, background = false) {
    releaseFocusTrap(id);

    const focusable = () => Array.from(dialogEl.querySelectorAll(FOCUSABLE_SELECTORS))
        .filter(visibleFocusTarget);

    const previouslyFocused = focusOutside(dialogEl);
    const ancestors = [];
    for (let el = previouslyFocused?.parentElement; el; el = el.parentElement) ancestors.push(el);
    const isActive = () => _focusOrder.at(-1) === id;

    const handler = (e) => {
        if (e.key !== 'Tab' || !isActive()) return;
        const els = focusable();
        if (els.length === 0) { e.preventDefault(); focusFirstInDialog(dialogEl); return; }
        const first = els[0];
        const last = els[els.length - 1];
        if (e.shiftKey) {
            if (document.activeElement === first || !dialogEl.contains(document.activeElement)) { e.preventDefault(); last.focus(); }
        } else {
            if (document.activeElement === last || !dialogEl.contains(document.activeElement)) { e.preventDefault(); first.focus(); }
        }
    };

    const off = all(
        listen(document, 'keydown', handler, true),
        listen(document, 'focusin', () => {
            if (isActive() && !dialogEl.contains(document.activeElement)) focusFirstInDialog(dialogEl);
        }),
    );
    const stacked = background && _focusOrder.length > 0;
    if (stacked) _focusOrder.unshift(id);
    else _focusOrder.push(id);
    _focusTraps.keep(id, () => {
        const wasActive = isActive();
        _focusOrder.splice(_focusOrder.indexOf(id), 1);
        off();
        // Removing an underlying dialog must not take focus from the one above it.
        if (!wasActive) return;
        if (previouslyFocused?.isConnected && !previouslyFocused.matches(':disabled') && visibleFocusTarget(previouslyFocused)) {
            previouslyFocused.focus({ preventScroll: true });
            if (document.activeElement === previouslyFocused) return;
        }
        const fallback = ancestors.find(el => el.isConnected && visibleFocusTarget(el)) || document.body;
        const tabIndex = fallback.getAttribute('tabindex');
        fallback.setAttribute('tabindex', '-1');
        fallback.focus({ preventScroll: true });
        // Restoring the attribute while the element holds focus makes it unfocusable, and the browser then
        // moves focus to the body; restore it once focus leaves instead.
        const restore = () => {
            if (tabIndex === null) fallback.removeAttribute('tabindex');
            else fallback.setAttribute('tabindex', tabIndex);
        };
        if (document.activeElement === fallback) fallback.addEventListener('blur', restore, { once: true });
        else restore();
    });

    // The modal above owns the focus until it closes; taking it now would move the user out from under it.
    if (stacked) return;

    // A roving grid or composite widget owns its starting cursor. Do not focus navigation first.
    const initial = dialogEl.querySelector('[data-flare-initial-focus="true"]:not([disabled])');
    if (initial && visibleFocusTarget(initial)) initial.focus({ preventScroll: true });
    else focusFirstInDialog(dialogEl);
}

export function releaseFocusTrap(id) {
    _focusTraps.drop(id);
}

export function focusFirstInDialog(dialogEl) {
    const focusable = Array.from(dialogEl?.querySelectorAll(FOCUSABLE_SELECTORS) || []).find(visibleFocusTarget);
    (focusable || dialogEl)?.focus({ preventScroll: true });
}

// A menu hands focus back to its activator when its panel closes, but an item's action may have put
// the focus somewhere that matters - a dialog, a field, another view - and the panel that held it is
// already gone by then. The document body means nobody claimed it (Escape, an outside click, a plain
// command), so only that case gets the activator; a focus that moved elsewhere is left alone.
export function focusFirstIfUnclaimed(container) {
    const active = document.activeElement;
    if (active && active !== document.body && !container?.contains(active)) return;
    focusFirstInDialog(container);
}

// Sends focus out of a subtree that is becoming inert. The last element focused outside it is where the
// user came from (a toggle, usually); without one the active element is simply blurred rather than left
// inside a subtree that can no longer take focus.
export function restoreFocusOutside(element) {
    const target = focusOutside(element);
    if (target && target !== document.body && target.isConnected
        && !target.matches(':disabled') && visibleFocusTarget(target)) {
        target.focus({ preventScroll: true });
        if (document.activeElement === target) return;
    }
    const active = document.activeElement;
    if (active && element.contains(active)) active.blur();
}

// A surface opened by code - a context menu pinned to the pointer - has no activator to hand the focus
// back to when it closes. The element that held focus just before the surface took it is remembered
// under the surface's id and returned when it closes, provided it is still in the document. The focus
// history above belongs to the traps, is capped and is not a contract a menu may rely on, so this keeps
// its own entry.
const _rememberedFocus = new Map();

export function rememberFocus(id) {
    const active = document.activeElement;
    if (active && active !== document.body) _rememberedFocus.set(id, active);
    else _rememberedFocus.delete(id);
}

// `ifUnclaimed` is the guarded restore an item's action needs: a dialog or a field that took the focus
// after the action ran keeps it, and only the body - nobody claimed it - gets the remembered element.
export function restoreRememberedFocus(id, ifUnclaimed = false) {
    const target = _rememberedFocus.get(id);
    _rememberedFocus.delete(id);
    if (!target || !target.isConnected) return;
    if (ifUnclaimed) {
        const active = document.activeElement;
        if (active && active !== document.body) return;
    }
    target.focus({ preventScroll: true });
}

export function forgetRememberedFocus(id) {
    _rememberedFocus.delete(id);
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

// -- Tooltips: two delegated listeners for the whole page --
// A tooltip is revealed by CSS (:hover / :focus-within), which is why it costs nothing until somebody
// uses it - and also why it cannot leave the box it was declared in. Placing it needs script, but not a
// registration per instance: one delegated listener finds the bubble from the event's target, so a page
// with two hundred tooltips pays for two listeners and one interop call in total.
//
// There is no matching leave handler on purpose. The panel keeps its coordinates while it fades out -
// releasing it there would drop it back to its resting position mid-fade, in full view - and the next
// hover simply places it again.
let _tooltipsReady = false;
// Placements made by the delegated hover/focus path, keyed by bubble id. The component owns the bubble,
// so its Dispose releases the entry by the same id, and a leave releases it once the fade is over. The
// entry is otherwise never removed, and the anchored-panel registry would keep a detached trigger and
// its document listeners alive for the rest of the session.
const _tooltipPlacements = new Map();

function releaseTooltipPlacementLater(root) {
    if (!(root instanceof Element)) return;
    for (const [id, entry] of _tooltipPlacements) {
        if (entry.root !== root) continue;
        const bubble = document.getElementById(id);
        if (!bubble) { _tooltipPlacements.delete(id); continue; }
        // A click- or Open-revealed bubble has no leave state: its placement belongs to the component.
        if (root.classList.contains('flare-tooltip--open')
            || bubble.classList.contains('flare-tooltip__content--visible')) return;
        if (entry.timer) clearTimeout(entry.timer);
        const fade = Math.max(200, ...getComputedStyle(bubble).transitionDuration
            .split(',')
            .map(part => {
                const value = parseFloat(part);
                return part.trim().endsWith('ms') ? value : value * 1000;
            }));
        entry.timer = setTimeout(() => {
            _tooltipPlacements.delete(id);
            removeAnchoredPanel(id);
        }, fade + 50);
    }
}

/** Releases the placement a hover/focus tooltip registered, for the component's Dispose. */
export function releaseTooltipPlacement(bubble) {
    if (!bubble?.id) return;
    const entry = _tooltipPlacements.get(bubble.id);
    if (entry?.timer) clearTimeout(entry.timer);
    _tooltipPlacements.delete(bubble.id);
    removeAnchoredPanel(bubble.id);
}

const TOOLTIP_SIDES = [
    ['flare-tooltip--bottom', 'bottom'],
    ['flare-tooltip--left', 'left'],
    ['flare-tooltip--right', 'right'],
];

// A CSS length resolved to pixels, so a theme's token keeps deciding the distance from the trigger
// rather than a number baked into this file. px, rem and em cover every unit the tokens use.
function cssLengthPx(el, name, fallback) {
    const raw = getComputedStyle(el).getPropertyValue(name).trim();
    const n = parseFloat(raw);
    if (!Number.isFinite(n)) return fallback;
    if (raw.endsWith('rem')) return n * parseFloat(getComputedStyle(document.documentElement).fontSize);
    if (raw.endsWith('em')) return n * parseFloat(getComputedStyle(el).fontSize);
    return n;
}

function placeTooltip(e) {
    const target = e.target;
    if (!(target instanceof Element)) return;
    const root = target.closest('.flare-tooltip');
    if (!root || root.classList.contains('flare-tooltip--disabled')) return;
    const bubble = root.querySelector(':scope > .flare-tooltip__content');
    if (!bubble?.id) return;
    const placed = _tooltipPlacements.get(bubble.id);
    if (placed?.timer) clearTimeout(placed.timer);
    _tooltipPlacements.set(bubble.id, { root, timer: null });
    let side = 'top';
    for (const [cls, name] of TOOLTIP_SIDES) { if (root.classList.contains(cls)) { side = name; break; } }
    // The side class places the bubble at rest; the full placement - side plus start/end alignment -
    // rides on a data attribute so the engine aligns it the way the caller asked.
    const placement = root.dataset.flarePlacement || side;

    // A bubble at rest is `content-visibility: hidden`, so it measures as if it had no contents: 24px
    // wide instead of 181 on the Gallery's own tooltip. Placed from that measurement, a centred bubble
    // lands half its width out and a side-placed one lands on top of the trigger it was meant to sit
    // beside. Both lines below are needed and were measured: clearing the containment alone changes
    // nothing, because the stylesheet TRANSITIONS `content-visibility` (with `allow-discrete`, so it can
    // fade rather than vanish), and a transitioned property does not take its new value until the
    // transition starts a frame or two later. Dropping it from the transition list makes the change
    // discrete and immediate.
    //
    // Both stay set for the life of the bubble, which is correct: the containment exists to stop a
    // HIDDEN bubble giving its scroll container overflow (see HiddenOverlayFootprintTests), and the next
    // line takes this one out of flow and into the top layer, where it contributes to no container at
    // all. The fade still runs - opacity and visibility keep their transitions.
    bubble.style.transitionProperty = 'opacity, visibility';
    bubble.style.contentVisibility = 'visible';
    positionAnchoredPanel(bubble.id, root, bubble, {
        placement,
        gap: cssLengthPx(bubble, '--flare-tooltip-offset', 8),
    });
}

export function initFloatingTooltips() {
    if (_tooltipsReady) return;
    _tooltipsReady = true;
    // Capture phase: pointerover does not bubble out of a shadow root or a disabled control, and the
    // trigger may be either.
    document.addEventListener('pointerover', placeTooltip, true);
    document.addEventListener('focusin', placeTooltip, true);
    // The matching leave path. It only releases the registry entry AFTER the fade, so the bubble fades
    // out where it was placed instead of dropping back to its resting corner mid-fade.
    document.addEventListener('pointerout', (e) => {
        const target = e.target;
        if (!(target instanceof Element)) return;
        const root = target.closest('.flare-tooltip');
        if (!root) return;
        const to = e.relatedTarget;
        if (to instanceof Node && root.contains(to)) return;
        releaseTooltipPlacementLater(root);
    }, true);
    document.addEventListener('focusout', (e) => {
        const target = e.target;
        if (!(target instanceof Element)) return;
        const root = target.closest('.flare-tooltip');
        if (!root) return;
        const to = e.relatedTarget;
        if (to instanceof Node && root.contains(to)) return;
        releaseTooltipPlacementLater(root);
    }, true);
}

// aria-describedby is not inherited, so an id on the .flare-tooltip wrapper never reaches the button
// or link the user actually focuses. Link it to the first focusable element of the trigger instead -
// skipping the bubble, whose rich actions are not the trigger - and keep the ids that element already
// carries. A root with no focusable element is left alone: the component keeps the wrapper relation as
// a fallback. Passing enabled=false removes only this tooltip's id.
const _tooltipDescriptions = new WeakMap();
// A re-render can replace the trigger element (a button becomes a link, a trigger appears after an
// empty first render), and Blazor does not tell the component that the DOM it rendered has changed
// underneath its content. Watching the root here keeps the relation correct without an interop call
// per render. Weak keys: a root removed from the page takes its observer with it.
const _tooltipObservers = new WeakMap();

function tooltipTrigger(root) {
    return Array.from(root.querySelectorAll(FOCUSABLE_SELECTORS))
        .find(el => !el.closest('.flare-tooltip__content')) || null;
}

function removeTooltipDescription(entry) {
    const ids = (entry.target.getAttribute('aria-describedby') || '')
        .split(/\s+/).filter(id => id && id !== entry.tooltipId);
    if (ids.length) entry.target.setAttribute('aria-describedby', ids.join(' '));
    else entry.target.removeAttribute('aria-describedby');
}

function describeTooltip(root, tooltipId) {
    const previous = _tooltipDescriptions.get(root);
    if (previous) {
        removeTooltipDescription(previous);
        _tooltipDescriptions.delete(root);
    }
    const target = tooltipTrigger(root);
    if (!target) return;
    const ids = (target.getAttribute('aria-describedby') || '')
        .split(/\s+/).filter(id => id && id !== tooltipId);
    ids.push(tooltipId);
    target.setAttribute('aria-describedby', ids.join(' '));
    _tooltipDescriptions.set(root, { target, tooltipId });
}

export function syncTooltipDescription(root, tooltipId, enabled) {
    if (!root || !tooltipId) return;

    const observer = _tooltipObservers.get(root);
    if (observer) {
        observer.disconnect();
        _tooltipObservers.delete(root);
    }

    if (!enabled) {
        const previous = _tooltipDescriptions.get(root);
        if (previous) {
            removeTooltipDescription(previous);
            _tooltipDescriptions.delete(root);
        }
        return;
    }

    describeTooltip(root, tooltipId);

    if (typeof MutationObserver === 'undefined') return;
    let queued = false;
    const watch = new MutationObserver(() => {
        if (queued) return;
        queued = true;
        queueMicrotask(() => {
            queued = false;
            describeTooltip(root, tooltipId);
        });
    });
    // aria-describedby itself is not watched: writing it from describeTooltip would re-enter the observer.
    watch.observe(root, {
        childList: true,
        subtree: true,
        attributes: true,
        attributeFilter: ['disabled', 'tabindex', 'href'],
    });
    _tooltipObservers.set(root, watch);
}

// -- Scroll the keyboard-highlighted option into view within its listbox scroll container. --
export function scrollOptionIntoView(optionId, block) {
    const el = document.getElementById(optionId);
    if (el) el.scrollIntoView({ block: block || 'nearest', inline: 'nearest' });
}

// One handler pair per open popup: a capture-phase pointerdown outside the widget, plus a focusout that
// escapes the widget (Tab away). Replaces the per-component blur timer + separate outside-click, so there
// is no SignalR blur race and no two mechanisms fighting.
//
// A `registerOutsideClick` pair used to sit above this one with the identical pointerdown handler and no
// focusout, leaving its one caller (the colour picker) open when focus tabbed out of it. There is one
// mechanism now.
// The pointerdown listener is on document rather than on a backdrop element, so the page keeps scrolling
// normally while the popup is open -- a fixed full-screen backdrop would trap the wheel.
// The pointerdown half goes on the shared bus; the focusout half stays on the widget's own element,
// because it has to be scoped to that subtree to mean anything.
const _dismissPointer = documentBus('pointerdown', true);
const _dismissFocus = registry();

export function registerDismiss(id, element, dotNetRef, method) {
    removeDismiss(id);
    _dismissPointer.set(id, (e) => {
        if (element && !element.contains(e.target)) dotNetRef.invokeMethodAsync(method).catch(() => { });
    });

    if (!element) return;
    const onFocusOut = (e) => {
        const to = e.relatedTarget;
        // Dismiss only when focus actually leaves the widget (ignore moves between its own children).
        if (to && !element.contains(to)) dotNetRef.invokeMethodAsync(method).catch(() => { });
    };
    _dismissFocus.keep(id, listen(element, 'focusout', onFocusOut));
}

export function removeDismiss(id) {
    _dismissPointer.delete(id);
    _dismissFocus.drop(id);
}
