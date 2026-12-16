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
    delete document.elementsFromPoint;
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

function nestedZoneBoard(placement, innerInItem = false) {
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'objects';
    const source = document.createElement('div');
    source.dataset.flareDrag = 'source';
    source.dataset.flareDragGroup = 'objects';
    source.textContent = 'Source';
    const zone = document.createElement('div');
    zone.dataset.flareDrop = 'canvas';
    zone.dataset.flareDragGroup = 'objects';
    zone.dataset.flareDropPlacement = placement;
    const outerItem = document.createElement('div');
    outerItem.dataset.flareDrag = 'outer-item';
    outerItem.dataset.flareDragGroup = 'objects';
    outerItem.textContent = 'Outer';
    const innerContext = document.createElement('div');
    innerContext.className = 'flare-drag-context';
    innerContext.dataset.flareDragContextGroup = 'diagram';
    const innerZone = document.createElement('div');
    innerZone.dataset.flareDrop = 'diagram';
    innerZone.dataset.flareDragGroup = 'diagram';
    const innerItem = document.createElement('div');
    innerItem.dataset.flareDrag = 'inner-item';
    innerItem.dataset.flareDragGroup = 'diagram';
    innerItem.textContent = 'Inner';
    innerZone.append(innerItem);
    innerContext.append(innerZone);
    if (innerInItem) {
        outerItem.append(innerContext);
        zone.append(outerItem);
    } else {
        zone.append(outerItem, innerContext);
    }
    outer.append(source, zone);
    document.body.append(outer);
    return { outer, source, zone, outerItem, innerZone, innerItem };
}

function startNestedZoneDrag(context, elementFromPoint, ruling = null, source = context.source) {
    vi.stubGlobal('requestAnimationFrame', vi.fn(() => 1));
    vi.stubGlobal('cancelAnimationFrame', vi.fn());
    document.elementFromPoint = elementFromPoint;
    const callback = {
        invokeMethodAsync: vi.fn(name => Promise.resolve(name === 'OnDragStartAsync' ? ruling : null))
    };
    registerDragContext(context.outer, callback);
    drag.hooks.get(context.outer).onStart({ target: source, clientX: 1, clientY: 1 });
    drag.hooks.get(context.outer).onMove(5, 5, { clientX: 80, clientY: 120 });
    return callback;
}

function deniedZoneBoard() {
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'objects';
    const source = document.createElement('div');
    source.dataset.flareDrag = 'source';
    source.dataset.flareDragGroup = 'objects';
    const zone = document.createElement('div');
    zone.dataset.flareDrop = 'canvas';
    zone.dataset.flareDragGroup = 'objects';
    const innerZone = document.createElement('div');
    innerZone.dataset.flareDrop = 'inner';
    innerZone.dataset.flareDragGroup = 'objects';
    const innerItem = document.createElement('div');
    innerItem.dataset.flareDrag = 'inner-item';
    innerItem.dataset.flareDragGroup = 'objects';
    innerZone.append(innerItem);
    zone.append(innerZone);
    outer.append(source, zone);
    document.body.append(outer);
    return { outer, source, zone, innerZone, innerItem };
}

it('does not fall through a zone refused by the drag-start ruling', async () => {
    const context = deniedZoneBoard();
    const callback = startNestedZoneDrag(context, () => context.innerItem, { deny: ['inner'] });
    await Promise.resolve();
    document.elementsFromPoint = () => [context.innerItem, context.innerZone, context.zone];

    drag.hooks.get(context.outer).onMove(5, 5, { clientX: 80, clientY: 120 });
    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(false);
    expect(context.innerZone.classList.contains('flare-drop-zone--over')).toBe(false);

    document.elementFromPoint = () => context.zone;
    drag.hooks.get(context.outer).onMove(5, 5, { clientX: 80, clientY: 120 });
    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(true);

    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', -1, 'into', null, 80, 120]);
});

it('reaches the outer drop zone over a nested zone of another group', () => {
    const context = nestedZoneBoard('into');
    const callback = startNestedZoneDrag(context, () => context.innerZone);

    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(true);
    expect(context.innerZone.classList.contains('flare-drop-zone--over')).toBe(false);

    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', -1, 'into', null, 80, 120]);
});

it('treats an item inside a nested zone of another group as outer zone background', () => {
    const context = nestedZoneBoard('into');
    const callback = startNestedZoneDrag(context, () => context.innerItem);

    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(true);
    expect(context.innerItem.classList.contains('flare-draggable--drop-into')).toBe(false);

    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', -1, 'into', null, 80, 120]);
});

it('keeps the ordered outer zone position for an item inside a nested foreign zone', () => {
    const context = nestedZoneBoard('between');
    const callback = startNestedZoneDrag(context, () => context.innerItem);

    expect(context.outerItem.classList.contains('flare-draggable--drop-into')).toBe(false);
    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', 1, 'into', null, 80, 120]);
});

it('keeps the enclosing outer item as target when a foreign zone is nested inside it', () => {
    const context = nestedZoneBoard('between', true);
    const callback = startNestedZoneDrag(context, () => context.innerItem);

    expect(context.outerItem.classList.contains('flare-draggable--drop-into')).toBe(true);
    expect(context.innerItem.classList.contains('flare-draggable--drop-into')).toBe(false);

    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', -1, 'into', 'outer-item', 80, 120]);
});

it('keeps a nested foreign zone inside the dragged item as a no-op', () => {
    const context = nestedZoneBoard('into', true);
    const callback = startNestedZoneDrag(context, () => context.innerItem, null, context.outerItem);

    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(false);
    expect(context.outerItem.classList.contains('flare-draggable--drop-into')).toBe(false);

    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync')).toBeUndefined();
});

it('reaches the drop zone under a transparent auto-hide dismissal backdrop', () => {
    const context = nestedZoneBoard('into');
    const blocker = document.createElement('button');
    blocker.className = 'flare-dock__overlay-dismiss';
    blocker.dataset.flareDragThrough = '';
    context.outer.append(blocker);
    document.elementFromPoint = () => blocker;
    document.elementsFromPoint = () => [blocker, context.zone];

    const callback = startNestedZoneDrag(context, () => blocker);

    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(true);
    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'canvas', -1, 'into', null, 80, 120]);
});

it('blocks a marked drag-through backdrop when elementsFromPoint is unavailable', () => {
    const context = nestedZoneBoard('into');
    const blocker = document.createElement('button');
    blocker.dataset.flareDragThrough = '';
    context.outer.append(blocker);
    document.elementFromPoint = () => blocker;

    const callback = startNestedZoneDrag(context, () => blocker);

    expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(false);
    drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync')).toBeUndefined();
});

const opaqueOverlays = [
    ['a modal backdrop', () => { const el = document.createElement('div'); el.dataset.flareBackdrop = ''; return el; }],
    ['a dialog', () => { const el = document.createElement('div'); el.setAttribute('role', 'dialog'); return el; }],
    ['a native dialog', () => document.createElement('dialog')],
    ['an open popover', () => { const el = document.createElement('div'); el.setAttribute('popover', 'manual'); return el; }],
    ['an arbitrary overlay', () => document.createElement('div')],
];

for (const [label, makeBlocker] of opaqueOverlays) {
    it(`does not drop through ${label}`, () => {
        const context = nestedZoneBoard('into');
        const blocker = makeBlocker();
        context.outer.append(blocker);
        document.elementFromPoint = () => blocker;
        document.elementsFromPoint = () => [blocker, context.zone];

        const callback = startNestedZoneDrag(context, () => blocker);

        expect(context.zone.classList.contains('flare-drop-zone--over')).toBe(false);
        drag.hooks.get(context.outer).onEnd({ clientX: 80, clientY: 120 });
        expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync')).toBeUndefined();
    });
}

it('keeps a nested zone of the same group as the nearest target', () => {
    const outer = document.createElement('div');
    outer.className = 'flare-drag-context';
    outer.dataset.flareDragContextGroup = 'objects';
    const source = document.createElement('div');
    source.dataset.flareDrag = 'source';
    source.dataset.flareDragGroup = 'objects';
    const canvas = document.createElement('div');
    canvas.dataset.flareDrop = 'canvas';
    canvas.dataset.flareDragGroup = 'objects';
    const inner = document.createElement('div');
    inner.dataset.flareDrop = 'diagram';
    inner.dataset.flareDragGroup = 'objects';
    canvas.append(inner);
    outer.append(source, canvas);
    document.body.append(outer);

    const callback = startNestedZoneDrag({ outer, source }, () => inner);

    expect(inner.classList.contains('flare-drop-zone--over')).toBe(true);
    expect(canvas.classList.contains('flare-drop-zone--over')).toBe(false);
    drag.hooks.get(outer).onEnd({ clientX: 80, clientY: 120 });
    expect(callback.invokeMethodAsync.mock.calls.find(([name]) => name === 'OnDropAsync'))
        .toEqual(['OnDropAsync', 'source', 'diagram', -1, 'into', null, 80, 120]);
});
