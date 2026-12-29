import { afterEach, expect, it } from 'vitest';
import { hasOpenOverlay, inOverlay } from '../../src/Flare.Components/wwwroot/js/flare-dom.js';

afterEach(() => document.body.replaceChildren());

function add(html, width, height, style = '') {
    document.body.insertAdjacentHTML('beforeend', html);
    const el = document.body.lastElementChild;
    if (style) el.style.cssText = style;
    el.getBoundingClientRect = () => ({ x: 0, y: 0, left: 0, top: 0, right: width, bottom: height, width, height });
    return el;
}

it('does not treat an empty snackbar host as an open overlay', () => {
    add('<div data-flare-top-layer="toast"></div>', 0, 0);
    expect(hasOpenOverlay()).toBe(false);
});

it('does not treat a visible snackbar stack as a keyboard-owning overlay', () => {
    const host = add('<div data-flare-top-layer="toast"><div role="status">Saved</div></div>', 240, 48);
    expect(hasOpenOverlay()).toBe(false);
    // Focus moving into a toast action still counts as inside an overlay.
    expect(inOverlay(host.firstElementChild)).toBe(true);
});

it('ignores overlays without a rendered rectangle', () => {
    add('<div role="menu"></div>', 0, 0);
    add('<div role="listbox"></div>', 0, 0);
    add('<div role="dialog"></div>', 0, 0);
    add('<div data-flare-popup-layer="p1"></div>', 0, 0);
    add('<div data-flare-top-layer="modal"></div>', 0, 0);
    expect(hasOpenOverlay()).toBe(false);
});

it('counts visible menus, dialogs, popup layers and modal layers as open overlays', () => {
    const menu = add('<div role="menu"></div>', 120, 40);
    expect(hasOpenOverlay()).toBe(true);
    menu.remove();

    add('<div role="dialog"></div>', 320, 180);
    expect(hasOpenOverlay()).toBe(true);
    document.body.replaceChildren();

    add('<div role="listbox"></div>', 180, 60);
    expect(hasOpenOverlay()).toBe(true);
    document.body.replaceChildren();

    add('<div data-flare-popup-layer="p1"></div>', 180, 60);
    expect(hasOpenOverlay()).toBe(true);
    document.body.replaceChildren();

    add('<div data-flare-top-layer="modal"></div>', 400, 400);
    expect(hasOpenOverlay()).toBe(true);
});

it('ignores an overlay hidden with visibility:hidden', () => {
    add('<div role="menu"></div>', 120, 40, 'visibility: hidden');
    expect(hasOpenOverlay()).toBe(false);
});

it('keeps inOverlay for nodes inside menus, trees and popovers', () => {
    const menu = add('<div role="menu"><button id="item">Item</button></div>', 120, 40);
    const tree = add('<div role="tree"><span id="node">Node</span></div>', 120, 40);
    const plain = add('<div><span id="plain">Plain</span></div>', 120, 40);
    expect(inOverlay(menu.querySelector('#item'))).toBe(true);
    expect(inOverlay(tree.querySelector('#node'))).toBe(true);
    expect(inOverlay(plain.querySelector('#plain'))).toBe(false);
    expect(inOverlay(null)).toBe(false);
});
