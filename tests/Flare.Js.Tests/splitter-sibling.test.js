import { afterEach, expect, it, vi } from 'vitest';
import { nudgeSiblingSplitter, registerSiblingSplitter, removeSiblingSplitter } from '../../src/Flare.Components/wwwroot/js/flare-drag.js';

const handles = [];
afterEach(() => {
    handles.splice(0).forEach(removeSiblingSplitter);
    document.body.replaceChildren();
});

function control(options = {}) {
    const root = document.createElement('div');
    root.innerHTML = '<div id="prev"></div><div tabindex="0"></div><div id="next"></div>';
    const prev = root.firstElementChild;
    const gutter = root.children[1];
    const next = root.lastElementChild;
    const prevStart = options.prev ?? 200;
    const nextStart = options.next ?? 300;
    Object.assign(gutter.dataset, {
        flareSplitterKeyboardStep: '8', flareSplitterMin: options.min ?? '100px', flareSplitterMax: options.max ?? '400px',
    });
    if (options.nextMin !== undefined) gutter.dataset.flareSplitterNextMin = options.nextMin;
    if (options.nextMax !== undefined) gutter.dataset.flareSplitterNextMax = options.nextMax;
    prev.getBoundingClientRect = () => ({ width: parseFloat(prev.style.width) || prevStart, height: 100 });
    next.getBoundingClientRect = () => ({ width: parseFloat(next.style.width) || nextStart, height: 100 });
    document.body.append(root);
    const callback = { invokeMethodAsync: vi.fn().mockResolvedValue() };
    registerSiblingSplitter(gutter, 'horizontal', options.min ?? '100px', options.max ?? '400px', callback);
    handles.push(gutter);
    return { prev, gutter, next, callback };
}

function pointer(type, clientX, buttons = 1) {
    return new PointerEvent(type, { bubbles: true, pointerType: 'mouse', pointerId: 1, clientX, clientY: 10, buttons });
}

it('resizes the neighbours live and reports the final size once at drag end', () => {
    const { prev, gutter, callback } = control();

    gutter.dispatchEvent(pointer('pointerdown', 100));
    gutter.dispatchEvent(pointer('pointermove', 120));
    gutter.dispatchEvent(pointer('pointermove', 140));

    expect(prev.style.width).toBe('240px');
    expect(callback.invokeMethodAsync).not.toHaveBeenCalled();

    gutter.dispatchEvent(pointer('pointerup', 140, 0));

    expect(callback.invokeMethodAsync).toHaveBeenCalledExactlyOnceWith('OnSplitChanged', '240px');
});

it('keeps asymmetric bounds of both neighbours while dragging', () => {
    // prev 200 + next 300 = 500; prev must stay in [100, 400], next in [150, 250]:
    // prev may take 250..350.
    const { prev, gutter, next, callback } = control({ nextMin: '150px', nextMax: '250px' });
    expect(gutter.getAttribute('aria-valuemin')).toBe('250');
    expect(gutter.getAttribute('aria-valuemax')).toBe('350');

    gutter.dispatchEvent(pointer('pointerdown', 100));
    gutter.dispatchEvent(pointer('pointermove', 300));
    expect(prev.style.width).toBe('350px');
    expect(next.style.width).toBe('150px');

    gutter.dispatchEvent(pointer('pointermove', -400));
    expect(prev.style.width).toBe('250px');
    expect(next.style.width).toBe('250px');

    gutter.dispatchEvent(pointer('pointerup', -400, 0));
    expect(callback.invokeMethodAsync).toHaveBeenCalledExactlyOnceWith('OnSplitChanged', '250px');
});

it('caps the previous neighbour by the next maximum and the next by the previous minimum', () => {
    // prev min 100, next max 180, total 500: prev cannot go below 320.
    const { gutter } = control({ nextMax: '180px' });
    expect(gutter.getAttribute('aria-valuemin')).toBe('320');
    expect(gutter.getAttribute('aria-valuemax')).toBe('400');
    document.body.replaceChildren();

    // The next neighbour keeps MinSize when NextMinSize is absent: prev may take 150..400.
    const second = control({ next: 180, prev: 320, min: '150px', max: '400px' });
    expect(second.gutter.getAttribute('aria-valuemin')).toBe('150');
    expect(second.gutter.getAttribute('aria-valuemax')).toBe('350');
});

it('uses the previous minimum in symmetric mode and falls back when the bounds cannot meet', () => {
    const symmetric = control();
    expect(symmetric.gutter.getAttribute('aria-valuemin')).toBe('100');
    expect(symmetric.gutter.getAttribute('aria-valuemax')).toBe('400');
    document.body.replaceChildren();

    // prev min 300 and next min 300 exceed the combined 500: both settle on the midpoint.
    const conflict = control({ min: '300px', nextMin: '300px' });
    expect(conflict.gutter.getAttribute('aria-valuemin')).toBe('250');
    expect(conflict.gutter.getAttribute('aria-valuemax')).toBe('250');
});

it('steps inside the asymmetric range from the keyboard and keeps the attributes on nudge', () => {
    const { prev, gutter, callback } = control({ prev: 300, next: 200, nextMin: '150px', nextMax: '250px' });
    gutter.focus();
    gutter.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowRight', bubbles: true }));
    expect(prev.style.width).toBe('308px');
    expect(callback.invokeMethodAsync).toHaveBeenLastCalledWith('OnSplitChanged', '308px');

    gutter.dispatchEvent(new KeyboardEvent('keydown', { key: 'End', bubbles: true }));
    expect(prev.style.width).toBe('350px');

    gutter.dispatchEvent(new KeyboardEvent('keydown', { key: 'Home', bubbles: true }));
    expect(prev.style.width).toBe('250px');

    callback.invokeMethodAsync.mockClear();
    nudgeSiblingSplitter(gutter, 'horizontal', 200, 'x', '100px', '400px', callback);
    expect(prev.style.width).toBe('350px');
    expect(callback.invokeMethodAsync).toHaveBeenLastCalledWith('OnSplitChanged', '350px');
});
