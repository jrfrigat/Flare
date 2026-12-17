import { afterEach, expect, it, vi } from 'vitest';
import { FlareDataGrid } from '../../src/Flare.Components/wwwroot/js/flare-components.js';

afterEach(() => document.body.replaceChildren());

function setup(mode = 'cells', hasRange = true) {
    const table = document.createElement('table');
    table.dataset.flareGridShortcuts = mode;
    table.toggleAttribute('data-flare-grid-range', hasRange);
    const cell = table.insertRow().insertCell();
    cell.setAttribute('role', 'gridcell');
    const input = cell.appendChild(document.createElement('input'));
    document.body.appendChild(table);
    const invokeMethodAsync = vi.fn().mockResolvedValue();
    FlareDataGrid.initShortcuts(table, { invokeMethodAsync });
    FlareDataGrid.initShortcuts(table, { invokeMethodAsync });
    return { table, cell, input, invokeMethodAsync };
}

function press(target, options) {
    const event = new KeyboardEvent('keydown', { bubbles: true, cancelable: true, ctrlKey: true, ...options });
    target.dispatchEvent(event);
    return event.defaultPrevented;
}

it.each([
    ['KeyA', 'a', false],
    ['KeyA', '\u0444', false],
    ['KeyC', '\u0441', false],
    ['KeyC', '\u0421', true],
    ['KeyV', '\u043c', false],
])('claims the physical shortcut %s (%s, shift=%s)', (code, key, shiftKey) => {
    const { cell, invokeMethodAsync } = setup();
    expect(press(cell, { code, key, shiftKey })).toBe(true);
    expect(invokeMethodAsync).toHaveBeenCalledExactlyOnceWith('OnGridShortcut', code, shiftKey);
});

it('leaves editor, browser, and cut shortcuts alone', () => {
    const { cell, input, invokeMethodAsync } = setup();
    for (const code of ['KeyA', 'KeyC', 'KeyV', 'KeyX']) {
        expect(press(input, { code })).toBe(false);
    }
    expect(press(cell, { code: 'KeyX' })).toBe(false);
    expect(press(cell, { code: 'KeyV', altKey: true })).toBe(false);
    expect(press(cell, { code: 'KeyA', isComposing: true })).toBe(false);
    expect(press(document.body, { code: 'KeyA' })).toBe(false);
    expect(invokeMethodAsync).not.toHaveBeenCalled();
});

it('only claims the shortcuts supported by the current grid state', () => {
    const { table, cell, invokeMethodAsync } = setup('rows', false);
    expect(press(cell, { code: 'KeyC' })).toBe(false);
    expect(press(cell, { code: 'KeyA' })).toBe(true);
    table.dataset.flareGridShortcuts = 'range';
    expect(press(cell, { code: 'KeyA' })).toBe(false);
    expect(press(cell, { code: 'KeyV' })).toBe(false);
    expect(invokeMethodAsync).toHaveBeenCalledTimes(1);
});
