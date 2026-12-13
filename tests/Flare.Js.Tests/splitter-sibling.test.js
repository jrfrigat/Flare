import { afterEach, expect, it, vi } from 'vitest';
import { registerSiblingSplitter, removeSiblingSplitter } from '../../src/Flare.Components/wwwroot/js/flare-drag.js';

const handles = [];
afterEach(() => {
    handles.splice(0).forEach(removeSiblingSplitter);
    document.body.replaceChildren();
});

function control() {
    const root = document.createElement('div');
    root.innerHTML = '<div id="prev"></div><div tabindex="0"></div><div id="next"></div>';
    const prev = root.firstElementChild;
    const gutter = root.children[1];
    const next = root.lastElementChild;
    Object.assign(gutter.dataset, {
        flareSplitterKeyboardStep: '8', flareSplitterMin: '100px', flareSplitterMax: '400px',
    });
    prev.getBoundingClientRect = () => ({ width: parseFloat(prev.style.width) || 200, height: 100 });
    next.getBoundingClientRect = () => ({ width: parseFloat(next.style.width) || 300, height: 100 });
    document.body.append(root);
    const callback = { invokeMethodAsync: vi.fn().mockResolvedValue() };
    registerSiblingSplitter(gutter, 'horizontal', '100px', '400px', callback);
    handles.push(gutter);
    return { prev, gutter, next, callback };
}

it('resizes the neighbours live and reports the final size once at drag end', () => {
    const { prev, gutter, callback } = control();
    const pointer = (type, clientX, buttons = 1) => new PointerEvent(type, {
        bubbles: true, pointerType: 'mouse', pointerId: 1, clientX, clientY: 10, buttons,
    });

    gutter.dispatchEvent(pointer('pointerdown', 100));
    gutter.dispatchEvent(pointer('pointermove', 120));
    gutter.dispatchEvent(pointer('pointermove', 140));

    expect(prev.style.width).toBe('240px');
    expect(callback.invokeMethodAsync).not.toHaveBeenCalled();

    gutter.dispatchEvent(pointer('pointerup', 140, 0));

    expect(callback.invokeMethodAsync).toHaveBeenCalledExactlyOnceWith('OnSplitChanged', '240px');
});
