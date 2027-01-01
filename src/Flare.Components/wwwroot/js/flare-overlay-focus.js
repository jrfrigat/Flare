// Dialog Esc handling, popup layers, focus traps, remembered focus and outside-click dismiss.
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

export const FOCUSABLE_SELECTORS =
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
