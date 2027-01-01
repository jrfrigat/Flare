// Flare overlay/popup behaviours: dialog Esc handling, focus trap, outside-click dismiss and
// fixed-position anchored panels. Extracted from the former flare-theme.js god-module so dialogs,
// drawers, selects and pickers import only what they use.
//
// The body scroll-lock moved to flare-scroll.js (Flare.Components.IScrollService): one counter has to
// own body.style.overflow, or two modules take turns restoring each other's saved value.

export {
    pushPopupLayer, removePopupLayer, registerDialogEscHandler, removeDialogEscHandler, trapFocus, releaseFocusTrap, focusFirstInDialog, focusFirstIfUnclaimed, restoreFocusOutside, rememberFocus, restoreRememberedFocus, forgetRememberedFocus, registerDismiss, removeDismiss,
} from './flare-overlay-focus.js';
export {
    positionAnchoredPanel, positionAnchoredPanelById, removeAnchoredPanel, raiseToTopLayer, dropFromTopLayer,
} from './flare-overlay-anchor.js';
export {
    releaseTooltipPlacement, initFloatingTooltips, syncTooltipDescription, scrollOptionIntoView,
} from './flare-overlay-tooltip.js';
