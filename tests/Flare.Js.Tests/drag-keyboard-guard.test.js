import { afterEach, expect, it, vi } from 'vitest';
import { registerDragContext, removeDragContext } from '../../src/Flare.Components/wwwroot/js/flare-dragdrop.js';

afterEach(() => {
    for (const root of document.querySelectorAll('.flare-drag-context')) removeDragContext(root);
    document.body.replaceChildren();
});

function context({ keyboard = true } = {}) {
    const root = document.createElement('div');
    root.className = 'flare-drag-context';
    if (keyboard) root.dataset.flareDragKeyboard = 'true';
    root.innerHTML = '<div tabindex="0" data-flare-drag="item"><button type="button">Action</button></div>';
    document.body.append(root);
    registerDragContext(root, { invokeMethodAsync: vi.fn().mockResolvedValue(null) });
    return {
        item: root.querySelector('[data-flare-drag]'),
        button: root.querySelector('button'),
    };
}

const space = target => {
    const event = new KeyboardEvent('keydown', { key: ' ', bubbles: true, cancelable: true });
    target.dispatchEvent(event);
    return event;
};

it('keeps Space on a control inside a draggable item for the control', () => {
    const { item, button } = context();
    expect(space(button).defaultPrevented).toBe(false);
    expect(space(item).defaultPrevented).toBe(true);
});

it('leaves Space alone in a context that did not opt into keyboard reordering', () => {
    const { item, button } = context({ keyboard: false });
    expect(space(item).defaultPrevented).toBe(false);
    expect(space(button).defaultPrevented).toBe(false);
});
