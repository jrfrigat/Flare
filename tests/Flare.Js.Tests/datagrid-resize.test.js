import { afterEach, expect, it, vi } from 'vitest';
import { FlareDataGrid } from '../../src/Flare.Components/wwwroot/js/flare-components.js';

afterEach(() => document.body.replaceChildren());

function setup() {
    const table = document.createElement('table');
    table.className = 'flare-datagrid__table flare-datagrid__table--widths-exact';
    const th = document.createElement('th');
    const handle = document.createElement('span');
    handle.className = 'flare-datagrid__resize-handle';
    handle.tabIndex = 0;
    th.append(handle);
    const row = document.createElement('tr');
    row.append(th);
    table.append(row);
    document.body.append(table);
    // jsdom has no layout: the width the component reads is the one its own style carries.
    Object.defineProperty(th, 'offsetWidth', { get: () => parseFloat(th.style.width) || 100 });
    Object.defineProperty(table, 'offsetWidth', { get: () => 300 });
    return { th, table, handle };
}

function press(handle, key, shiftKey = false) {
    const event = new KeyboardEvent('keydown', { key, shiftKey, bubbles: true, cancelable: true });
    handle.dispatchEvent(event);
    return event;
}

it('resizes a column with the arrow keys and exposes its range', () => {
    const { th, table, handle } = setup();
    FlareDataGrid.initResize(th);

    expect(handle.getAttribute('aria-valuemin')).toBe('40');
    expect(handle.getAttribute('aria-valuenow')).toBe('100');
    expect(handle.getAttribute('aria-valuemax')).toBe('300');
    expect(handle.getAttribute('aria-valuetext')).toBe('100px');

    let bubbled = false;
    const observe = () => { bubbled = true; };
    document.addEventListener('keydown', observe);
    const event = press(handle, 'ArrowRight');
    document.removeEventListener('keydown', observe);

    expect(event.defaultPrevented).toBe(true);
    expect(bubbled).toBe(false);
    expect(th.style.width).toBe('108px');
    expect(table.style.width).toBe('308px');
    expect(handle.getAttribute('aria-valuenow')).toBe('108');
    expect(handle.getAttribute('aria-valuetext')).toBe('108px');
});

it('uses a one-pixel step with Shift and never goes below the minimum', () => {
    const { th, handle } = setup();
    FlareDataGrid.initResize(th);

    press(handle, 'ArrowLeft', true);
    expect(th.style.width).toBe('99px');

    th.style.width = '40px';
    press(handle, 'ArrowLeft');
    expect(th.style.width).toBe('40px');
    expect(handle.getAttribute('aria-valuenow')).toBe('40');
});

it('attaches the keyboard and pointer behaviour once per handle', () => {
    const { th, handle } = setup();
    FlareDataGrid.initResize(th);
    FlareDataGrid.initResize(th);

    press(handle, 'ArrowRight');

    expect(th.style.width).toBe('108px');
});

it('reports the column key the header cell carries at the time of the resize', () => {
    const { th, handle } = setup();
    th.dataset.flareColumnKey = 'City';
    const dotNetRef = { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) };
    FlareDataGrid.initResize(th, dotNetRef);
    // Blazor reused the header cell for another column; the attribute follows the column.
    th.dataset.flareColumnKey = 'Score';

    press(handle, 'ArrowRight');

    expect(dotNetRef.invokeMethodAsync).toHaveBeenCalledWith('OnColumnResized', 'Score', 108);
});

it('resets the saved width on a double-click of the handle', () => {
    const { th, handle } = setup();
    th.dataset.flareColumnKey = 'Score';
    const dotNetRef = { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) };
    FlareDataGrid.initResize(th, dotNetRef);

    handle.dispatchEvent(new MouseEvent('dblclick', { bubbles: true, cancelable: true }));

    expect(dotNetRef.invokeMethodAsync).toHaveBeenCalledWith('ResetColumnWidth', 'Score');
});
