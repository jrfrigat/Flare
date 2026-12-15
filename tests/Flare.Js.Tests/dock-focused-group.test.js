import { afterEach, expect, it, vi } from 'vitest';
import { register, unregister } from '../../src/Flare.Components.IDE/wwwroot/js/flare-dock.js';

class ResizeObserverStub {
    observe() { }
    disconnect() { }
}

afterEach(() => {
    for (const canvas of document.querySelectorAll('.dock-focused-group-test')) unregister(canvas);
    document.body.replaceChildren();
    vi.unstubAllGlobals();
});

function setup() {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = document.createElement('div');
    canvas.className = 'dock-focused-group-test';
    canvas.innerHTML = `
        <header data-flare-dock-group="a"><button id="tab-a">A</button></header>
        <section data-flare-dock-group="a" tabindex="0" id="pane-a"></section>
        <div data-flare-dock-group="a" id="caption-a"></div>
        <header data-flare-dock-group="b"><button id="tab-b">B</button></header>
        <section data-flare-dock-group="b" tabindex="0"><button id="inner-b"></button></section>`;
    const outside = document.createElement('button');
    outside.id = 'outside';
    document.body.append(canvas, outside);
    register(canvas, { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) });
    return canvas;
}

function focusedGroups(canvas) {
    return [...canvas.querySelectorAll('[data-flare-dock-focused]')]
        .map(element => element.dataset.flareDockGroup);
}

it('marks the group that holds focus on all of its entries and clears it on focusout', () => {
    const canvas = setup();

    canvas.querySelector('#tab-a').focus();
    expect(focusedGroups(canvas)).toEqual(['a', 'a', 'a']);

    canvas.querySelector('#tab-b').focus();
    expect(focusedGroups(canvas)).toEqual(['b', 'b']);

    document.querySelector('#outside').focus();
    expect(focusedGroups(canvas)).toEqual([]);
});

it('marks the group of an element that already had focus when the workspace registers', () => {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const canvas = document.createElement('div');
    canvas.className = 'dock-focused-group-test';
    canvas.innerHTML = '<header data-flare-dock-group="a"><button id="tab-a"></button></header>'
        + '<header data-flare-dock-group="b"><button id="tab-b"></button></header>';
    document.body.append(canvas);
    canvas.querySelector('#tab-b').focus();

    register(canvas, { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) });

    expect(focusedGroups(canvas)).toEqual(['b']);
});

it('removes the marks and stops tracking focus on unregister', () => {
    const canvas = setup();
    const tabA = canvas.querySelector('#tab-a');
    tabA.focus();
    expect(focusedGroups(canvas)).toEqual(['a', 'a', 'a']);

    unregister(canvas);
    expect(focusedGroups(canvas)).toEqual([]);

    canvas.querySelector('#tab-b').focus();
    expect(focusedGroups(canvas)).toEqual([]);
});
