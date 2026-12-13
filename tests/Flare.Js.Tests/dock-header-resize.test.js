import { afterEach, expect, it, vi } from 'vitest';
import { register, unregister } from '../../src/Flare.Components.IDE/wwwroot/js/flare-dock.js';

class ResizeObserverStub {
    static instances = [];

    constructor(callback) {
        this.callback = callback;
        this.targets = new Set();
        this.observeCalls = [];
        this.unobserveCalls = [];
        ResizeObserverStub.instances.push(this);
    }
    observe(target) {
        this.targets.add(target);
        this.observeCalls.push(target);
    }
    unobserve(target) {
        this.targets.delete(target);
        this.unobserveCalls.push(target);
    }
    disconnect() {
        this.targets.clear();
    }
}

afterEach(() => {
    for (const canvas of document.querySelectorAll('.dock-header-test')) unregister(canvas);
    document.body.replaceChildren();
    ResizeObserverStub.instances = [];
    vi.unstubAllGlobals();
});

function mount() {
    const canvas = document.createElement('div');
    canvas.className = 'dock-header-test';
    document.body.append(canvas);
    return canvas;
}

function header(id, height = 46) {
    const element = document.createElement('div');
    element.dataset.flareDockHeader = id;
    element.getBoundingClientRect = () => ({ width: 0, height });
    return element;
}

// The first observer follows the canvas; the second follows the measured headers.
function registerDock(canvas) {
    register(canvas, { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) });
    return ResizeObserverStub.instances[1];
}

it('observes a header once and does not re-observe it from its own callback', () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = mount();
    const first = header('one');
    canvas.append(first);
    const headerResize = registerDock(canvas);

    expect(headerResize.observeCalls.filter(target => target === first)).toHaveLength(1);

    // Re-observing here scheduled a fresh initial notification and looped the observer forever.
    headerResize.callback();
    headerResize.callback();

    expect(headerResize.observeCalls.filter(target => target === first)).toHaveLength(1);
    expect(canvas.style.getPropertyValue('--flare-dock-one-header')).toBe('46px');
});

it('observes an added header once and releases a removed one', () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = mount();
    const first = header('one');
    canvas.append(first);
    const headerResize = registerDock(canvas);
    const second = header('two', 32);

    canvas.append(second);
    headerResize.callback();
    expect(headerResize.observeCalls.filter(target => target === second)).toHaveLength(1);

    first.remove();
    headerResize.callback();
    expect(headerResize.unobserveCalls).toContain(first);
    expect(headerResize.targets.has(first)).toBe(false);
    expect(headerResize.targets.has(second)).toBe(true);
});

it('moves the observation to a header element Blazor replaced', () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = mount();
    const first = header('one');
    canvas.append(first);
    const headerResize = registerDock(canvas);
    const replacement = header('one', 52);

    first.replaceWith(replacement);
    headerResize.callback();

    expect(headerResize.unobserveCalls).toContain(first);
    expect(headerResize.observeCalls).toContain(replacement);
    expect(canvas.style.getPropertyValue('--flare-dock-one-header')).toBe('52px');
});
