// Floating tooltip placement, descriptions and option scroll helper.
import { FOCUSABLE_SELECTORS } from './flare-overlay-focus.js';
import { positionAnchoredPanel, removeAnchoredPanel, cssLengthPx } from './flare-overlay-anchor.js';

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
