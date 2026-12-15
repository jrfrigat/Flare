import { afterEach, expect, it, vi } from 'vitest';
import { registerDragContext, removeDragContext } from '../../src/Flare.Components/wwwroot/js/flare-dragdrop.js';

const drag = vi.hoisted(() => ({ hooks: new Map() }));
vi.mock('../../src/Flare.Components/wwwroot/js/flare-drag.js', () => ({
    startDrag: (root, hooks) => {
        drag.hooks.set(root, hooks);
        return () => drag.hooks.delete(root);
    }
}));

afterEach(() => {
    for (const root of document.querySelectorAll('.flare-drag-context')) removeDragContext(root);
    document.body.replaceChildren();
    vi.unstubAllGlobals();
    delete document.elementFromPoint;
    drag.hooks.clear();
});

function nestedContexts() {
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'objects';
    const inner = document.createElement('div');
    inner.className = 'flare-drag-context';
    inner.dataset.flareDragContextGroup = '';
    inner.innerHTML = '<div data-flare-drag="object" data-flare-drag-group="objects">Order</div>';
    const zone = document.createElement('div');
    zone.dataset.flareDrop = 'canvas';
    zone.dataset.flareDragGroup = 'objects';
    inner.append(zone);
    outer.append(inner);
    document.body.append(outer);
    return { outer, inner, zone };
}

it('gives an item and a zone of a group to the enclosing context that declares it', () => {
    const { outer, inner, zone } = nestedContexts();
    const outerCallback = { invokeMethodAsync: vi.fn().mockResolvedValue(null) };
    const innerCallback = { invokeMethodAsync: vi.fn().mockResolvedValue(null) };
    registerDragContext(outer, outerCallback);
    registerDragContext(inner, innerCallback);

    const source = inner.querySelector('[data-flare-drag]');
    expect(drag.hooks.get(outer).filter({ target: source })).toBe(true);
    expect(drag.hooks.get(inner).filter({ target: source })).toBe(false);

    vi.stubGlobal('requestAnimationFrame', vi.fn(() => 1));
    vi.stubGlobal('cancelAnimationFrame', vi.fn());
    document.elementFromPoint = () => zone;

    drag.hooks.get(outer).onStart({ target: source, clientX: 1, clientY: 1 });
    expect(zone.classList.contains('flare-drop-zone--candidate')).toBe(true);
    drag.hooks.get(outer).onMove(5, 5, { clientX: 80, clientY: 120 });
    expect(zone.classList.contains('flare-drop-zone--over')).toBe(true);
    drag.hooks.get(outer).onEnd({ clientX: 90, clientY: 130 });

    expect(innerCallback.invokeMethodAsync).not.toHaveBeenCalled();
    expect(outerCallback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'object', 'canvas', -1, 'into', null, 90, 130]);
});

it('falls back to the last moved pointer when the end event carries no coordinates', () => {
    const { outer, zone } = nestedContexts();
    const outerCallback = { invokeMethodAsync: vi.fn().mockResolvedValue(null) };
    registerDragContext(outer, outerCallback);
    registerDragContext(outer.firstElementChild, { invokeMethodAsync: vi.fn().mockResolvedValue(null) });

    const source = outer.querySelector('[data-flare-drag]');
    vi.stubGlobal('requestAnimationFrame', vi.fn(() => 1));
    vi.stubGlobal('cancelAnimationFrame', vi.fn());
    document.elementFromPoint = () => zone;

    drag.hooks.get(outer).onStart({ target: source, clientX: 1, clientY: 1 });
    drag.hooks.get(outer).onMove(5, 5, { clientX: 80, clientY: 120 });
    drag.hooks.get(outer).onEnd();

    expect(outerCallback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'object', 'canvas', -1, 'into', null, 80, 120]);
});

it('keeps a group with the nearest context when two nested contexts share it', () => {
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'shared';
    const inner = document.createElement('div');
    inner.className = 'flare-drag-context';
    inner.dataset.flareDragContextGroup = 'shared';
    inner.innerHTML = '<div data-flare-drag="item" data-flare-drag-group="shared">Item</div>';
    outer.append(inner);
    document.body.append(outer);
    const outerCallback = { invokeMethodAsync: vi.fn().mockResolvedValue(null) };
    const innerCallback = { invokeMethodAsync: vi.fn().mockResolvedValue(null) };
    registerDragContext(outer, outerCallback);
    registerDragContext(inner, innerCallback);

    const source = inner.querySelector('[data-flare-drag]');
    expect(drag.hooks.get(outer).filter({ target: source })).toBe(false);
    expect(drag.hooks.get(inner).filter({ target: source })).toBe(true);
});

it('leaves a group without an enclosing match with the nearest context', () => {
    const nearest = document.createElement('div');
    nearest.className = 'flare-drag-context';
    nearest.dataset.flareDragContextGroup = '';
    nearest.innerHTML = '<div data-flare-drag="note" data-flare-drag-group="notes">Note</div>';
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'objects';
    outer.append(nearest);
    document.body.append(outer);
    registerDragContext(outer, { invokeMethodAsync: vi.fn().mockResolvedValue(null) });
    registerDragContext(nearest, { invokeMethodAsync: vi.fn().mockResolvedValue(null) });

    const source = nearest.querySelector('[data-flare-drag]');
    expect(drag.hooks.get(outer).filter({ target: source })).toBe(false);
    expect(drag.hooks.get(nearest).filter({ target: source })).toBe(true);
});
