import { afterEach, expect, it, vi } from 'vitest';
import { registerTabsFit, removeTabsFit } from '../../src/Flare.Components/wwwroot/js/flare-ui.js';

let root;
let resize;
afterEach(() => {
    if (root) removeTabsFit(root);
    document.body.replaceChildren();
    vi.unstubAllGlobals();
    resize = undefined;
});

function setup() {
    root = document.createElement('div');
    root.className = 'flare-tabs flare-tabs--fit';
    const bar = document.createElement('div');
    bar.className = 'flare-tabs__bar';
    bar.setAttribute('role', 'tablist');
    root.append(bar);
    for (const [label, icon] of [['First', true], ['Second', false]]) {
        const item = document.createElement('div');
        item.className = 'flare-tabs__item';
        const tab = document.createElement('button');
        tab.setAttribute('role', 'tab');
        tab.setAttribute('aria-label', label);
        // Pin the font size the thresholds are expressed in, so jsdom's default font cannot move them.
        tab.style.fontSize = '12px';
        if (icon) tab.setAttribute('data-flare-tab-icon', 'true');
        item.append(tab);
        bar.append(item);
    }
    document.body.append(root);
    Object.defineProperty(bar, 'clientWidth', { value: 200, writable: true });
    vi.stubGlobal('ResizeObserver', class {
        constructor(callback) { resize = callback; }
        observe() {}
        disconnect() {}
    });
    registerTabsFit(root);
    return bar;
}

const compact = () => Array.from(root.querySelectorAll('[role="tab"]'))
    .map(tab => tab.hasAttribute('data-flare-tab-compact'));

it('compacts only a tab with an icon once its share is too narrow for text', () => {
    const bar = setup();
    expect(compact()).toEqual([false, false]);

    bar.clientWidth = 100;
    resize([]);

    expect(compact()).toEqual([true, false]);
});

it('restores the label when the room comes back', () => {
    const bar = setup();
    bar.clientWidth = 100;
    resize([]);
    expect(compact()).toEqual([true, false]);

    bar.clientWidth = 200;
    resize([]);

    expect(compact()).toEqual([false, false]);
});

it('removes the compact state when the measurer is removed', () => {
    const bar = setup();
    bar.clientWidth = 100;
    resize([]);
    expect(compact()).toEqual([true, false]);

    removeTabsFit(root);
    root = undefined;

    expect(document.querySelectorAll('[data-flare-tab-compact]')).toHaveLength(0);
});
