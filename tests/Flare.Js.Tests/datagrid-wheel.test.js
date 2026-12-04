import { afterEach, expect, it, vi } from 'vitest';
import { FlareDataGrid } from '../../src/Flare.Components/wwwroot/js/flare-components.js';

let wrapper;
afterEach(() => { wrapper = null; document.body.replaceChildren(); vi.restoreAllMocks(); });

function setup({ left = 0, width = 400, client = 100, direction = 'ltr' } = {}) {
    wrapper = document.createElement('div');
    wrapper.style.direction = direction;
    document.body.append(wrapper);
    Object.defineProperties(wrapper, {
        scrollWidth: { value: width },
        clientWidth: { value: client },
        scrollLeft: { value: left, writable: true },
    });
    wrapper.scrollBy = vi.fn();
    FlareDataGrid.initHorizontalWheel(wrapper);
    return wrapper;
}

function wheel(options) {
    const event = new WheelEvent('wheel', { bubbles: true, cancelable: true, ...options });
    wrapper.dispatchEvent(event);
    return event.defaultPrevented;
}

it('scrolls the grid body horizontally while Alt is held', () => {
    setup();

    expect(wheel({ deltaY: 120, altKey: true })).toBe(true);
    expect(wrapper.scrollBy).toHaveBeenCalledWith({ left: 120, behavior: 'auto' });
});

it('accepts a horizontal delta once Alt names the gesture', () => {
    setup();

    expect(wheel({ deltaX: 120, altKey: true })).toBe(true);
    expect(wrapper.scrollBy).toHaveBeenCalledWith({ left: 120, behavior: 'auto' });
});

it.each([
    ['a plain wheel', { deltaY: 120 }],
    ['a horizontal wheel without Alt', { deltaX: 120 }],
    ['a zoom gesture', { deltaY: 120, altKey: true, ctrlKey: true }],
    ['a prepared event', { deltaY: 120, altKey: true, defaultPrevented: true }],
])('leaves %s to the browser', (_, options) => {
    const event = new WheelEvent('wheel', { bubbles: true, cancelable: true, ...options });
    if (options.defaultPrevented) event.preventDefault();
    setup();
    wrapper.dispatchEvent(event);

    expect(wrapper.scrollBy).not.toHaveBeenCalled();
});

it('leaves the wheel alone at either edge and without overflow', () => {
    setup({ left: 0 });
    expect(wheel({ deltaY: -120, altKey: true })).toBe(false);
    expect(wrapper.scrollBy).not.toHaveBeenCalled();

    setup({ left: 300 });
    expect(wheel({ deltaY: 120, altKey: true })).toBe(false);
    expect(wrapper.scrollBy).not.toHaveBeenCalled();

    setup({ width: 100, client: 100 });
    expect(wheel({ deltaY: 120, altKey: true })).toBe(false);
    expect(wrapper.scrollBy).not.toHaveBeenCalled();
});

it('scrolls toward the logical end in RTL', () => {
    setup({ direction: 'rtl', left: 0 });

    expect(wheel({ deltaY: 120, altKey: true })).toBe(true);
    expect(wrapper.scrollBy).toHaveBeenCalledWith({ left: -120, behavior: 'auto' });
});

it('attaches the gesture once per container', () => {
    setup();
    FlareDataGrid.initHorizontalWheel(wrapper);

    wheel({ deltaY: 120, altKey: true });

    expect(wrapper.scrollBy).toHaveBeenCalledTimes(1);
});
