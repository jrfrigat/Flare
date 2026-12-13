import { afterEach, expect, it, vi } from 'vitest';
import { register, unregister } from '../../src/Flare.Components.IDE/wwwroot/js/flare-dock.js';

class ResizeObserverStub {
    constructor(callback) { this.callback = callback; }
    observe() { }
    unobserve() { }
    disconnect() { }
}

const tick = () => new Promise(resolve => setTimeout(resolve, 0));

afterEach(() => {
    for (const canvas of document.querySelectorAll('.dock-header-style-test')) unregister(canvas);
    document.body.replaceChildren();
    vi.unstubAllGlobals();
});

it('does not measure headers when only the splitter preview changes', async () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = document.createElement('div');
    canvas.className = 'dock-header-style-test';
    const header = document.createElement('div');
    header.dataset.flareDockHeader = 'one';
    let measured = 0;
    header.getBoundingClientRect = () => { measured++; return { width: 0, height: 40 }; };
    canvas.append(header);
    document.body.append(canvas);

    register(canvas, { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) });
    // Let the observer settle after the measurement sync wrote the header variable.
    await tick();
    const afterRegister = measured;
    expect(afterRegister).toBeGreaterThan(0);

    canvas.style.setProperty('--flare-dock-preview-one', '120px');
    await tick();
    expect(measured).toBe(afterRegister);

    canvas.style.setProperty('--flare-dock-unrelated', '1px');
    await tick();
    expect(measured).toBeGreaterThan(afterRegister);
});
