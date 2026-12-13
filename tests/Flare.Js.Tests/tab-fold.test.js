import { afterEach, expect, it, vi } from 'vitest';
import { applyTabsOverflow, registerTabsCollapse, removeTabsCollapse } from '../../src/Flare.Components/wwwroot/js/flare-ui.js';

class ResizeObserverStub {
    observe() { }
    disconnect() { }
}

const tick = () => new Promise(resolve => setTimeout(resolve, 0));

afterEach(() => {
    for (const root of document.querySelectorAll('.tabs-fold-test')) removeTabsCollapse(root);
    document.body.replaceChildren();
    vi.unstubAllGlobals();
});

function mount() {
    const root = document.createElement('div');
    root.className = 'flare-tabs tabs-fold-test';
    const bar = document.createElement('div');
    bar.className = 'flare-tabs__bar';
    Object.defineProperty(bar, 'clientWidth', { get: () => 250 });
    const items = ['One', 'Two', 'Three'].map(label => {
        const item = document.createElement('div');
        item.className = 'flare-tabs__item';
        item.textContent = label;
        Object.defineProperty(item, 'offsetWidth', { get: () => 100 });
        bar.append(item);
        return item;
    });
    root.append(bar);
    document.body.append(root);
    const callback = { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) };
    return { root, items, callback };
}

it('applies the fold once per frame and does not report an unchanged window', async () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    vi.stubGlobal('requestAnimationFrame', callback => setTimeout(() => callback(0), 0));
    vi.stubGlobal('cancelAnimationFrame', () => { });
    const { root, items, callback } = mount();

    registerTabsCollapse(root, callback);
    applyTabsOverflow(root, callback, 0);
    await tick();

    expect(callback.invokeMethodAsync).toHaveBeenCalledTimes(1);
    expect(callback.invokeMethodAsync).toHaveBeenLastCalledWith('OnTabsOverflowChanged', 0, 2);
    expect(items[2].hasAttribute('data-flare-tabs-hidden')).toBe(true);

    applyTabsOverflow(root, callback, 0);
    await tick();
    expect(callback.invokeMethodAsync).toHaveBeenCalledTimes(1);

    applyTabsOverflow(root, callback, 2);
    await tick();
    expect(callback.invokeMethodAsync).toHaveBeenCalledTimes(2);
});
