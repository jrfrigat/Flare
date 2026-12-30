import { afterEach, expect, it, vi } from 'vitest';
import { attach } from '../../src/Flare.Components.Gantt/wwwroot/js/gantt.js';

class ResizeObserverStub {
    observe() { }
    disconnect() { }
}

const views = [];

afterEach(() => {
    views.splice(0).forEach(view => view.dispose());
    document.body.replaceChildren();
    vi.useRealTimers();
    vi.unstubAllGlobals();
});

function scroller(element, initialMax) {
    let left = 0;
    let max = initialMax;
    Object.defineProperty(element, 'scrollLeft', {
        get: () => left,
        set: value => { left = Math.max(0, Math.min(max, value)); },
        configurable: true,
    });
    return { setMax: value => { max = value; } };
}

function chart({ split = true, panes = 2, max = 400 } = {}) {
    vi.stubGlobal('ResizeObserver', ResizeObserverStub);
    const root = document.createElement('div');
    root.className = 'flare-gantt' + (split ? ' flare-gantt--panels' : '');
    const pane = '<section class="flare-gantt__panel"><div class="flare-gantt__panel-scroll"></div></section>';
    root.innerHTML = `
        <div class="flare-gantt__scroll">
            <div class="flare-gantt__corner"></div>
            <div class="flare-gantt__header"></div>
            <div class="flare-gantt__panels">${pane.repeat(panes)}</div>
        </div>`;
    document.body.append(root);

    const scroll = root.querySelector('.flare-gantt__scroll');
    const header = root.querySelector('.flare-gantt__header');
    const panelScrolls = [...root.querySelectorAll('.flare-gantt__panel-scroll')];
    const scrollRange = scroller(scroll, max);
    const headerRange = scroller(header, max);
    const panelRanges = panelScrolls.map(panel => scroller(panel, max));
    const dotnet = { invokeMethodAsync: vi.fn().mockResolvedValue(undefined) };
    const view = attach(root, dotnet, false, false);
    views.push(view);
    return { root, scroll, header, panelScrolls, scrollRange, headerRange, panelRanges, view, dotnet };
}

const positions = ({ scroll, header, panelScrolls }) =>
    [scroll.scrollLeft, header.scrollLeft, ...panelScrolls.map(panel => panel.scrollLeft)];

it('scrollTo moves the header and every pane to the target', () => {
    const c = chart();

    c.view.scrollTo(120);
    expect(positions(c)).toEqual([0, 120, 120, 120]);

    c.view.scrollTo(200);
    expect(positions(c)).toEqual([0, 200, 200, 200]);
});

it('shares the clamped position when scrollTo aims past the end', () => {
    const c = chart({ max: 260 });

    c.view.scrollTo(9999);
    expect(positions(c)).toEqual([0, 260, 260, 260]);
});

it('retries scrollTo once the axis has grown and shares the retry target', () => {
    vi.useFakeTimers();
    const c = chart({ max: 100 });

    c.view.scrollTo(300);
    expect(positions(c)).toEqual([0, 100, 100, 100]);

    c.scrollRange.setMax(400);
    c.headerRange.setMax(400);
    c.panelRanges.forEach(range => range.setMax(400));
    vi.advanceTimersByTime(300);
    expect(positions(c)).toEqual([0, 300, 300, 300]);
});

it('shift moves the header and every pane with the active pane', () => {
    const c = chart();

    c.view.shift(40);
    expect(positions(c)).toEqual([0, 40, 40, 40]);

    c.view.shift(-15);
    expect(positions(c)).toEqual([0, 25, 25, 25]);
});

it('keeps the single-pane scroll on the outer scroller', () => {
    const c = chart({ split: false });

    c.view.scrollTo(120);
    expect(c.scroll.scrollLeft).toBe(120);
    expect(c.header.scrollLeft).toBe(0);
    expect(c.panelScrolls.every(panel => panel.scrollLeft === 0)).toBe(true);

    c.view.shift(30);
    expect(c.scroll.scrollLeft).toBe(150);
    expect(c.panelScrolls.every(panel => panel.scrollLeft === 0)).toBe(true);
});

it('still mirrors a horizontal scroll from the second pane', () => {
    const c = chart();

    c.panelScrolls[1].scrollLeft = 80;
    c.panelScrolls[1].dispatchEvent(new Event('scroll'));
    expect(positions(c)).toEqual([0, 80, 80, 80]);
});
