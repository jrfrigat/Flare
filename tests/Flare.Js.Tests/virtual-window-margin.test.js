import { expect, it } from 'vitest';
import { adaptiveUniformWindow } from '../../src/Flare.Components/wwwroot/js/flare-virtual-window.js';

it('keeps the compact pre-cap formula for ordinary scroll speed and latency', () => {
    const normal = adaptiveUniformWindow(1, 80, 32, 15, 0);

    expect(normal.cappedLatencyRows).toBe(3);
    expect(normal.guard).toBe(6);
    expect(normal.margin).toBe(13);
});

it('uses the 60ms latency fallback when no render has been measured yet', () => {
    const fallback = adaptiveUniformWindow(2, 0, 32, 12, 0);

    expect(fallback.cappedLatencyRows).toBe(4);
    expect(fallback.guard).toBe(7);
    expect(fallback.margin).toBe(14);
});

it('caps the latency rows so a CPU stall cannot turn one recentre into most of the list', () => {
    const stalled = adaptiveUniformWindow(60, 250, 32, 15, 0);

    expect(stalled.cappedLatencyRows).toBe(48);
    expect(stalled.guard).toBe(24);
    expect(stalled.margin).toBe(73);
    const maxWindow = 15 + 2 * stalled.margin + 4;
    expect(maxWindow).toBe(165);
    expect(maxWindow).toBeLessThan(500 / 2);
});

it('honours the requested overscan when it is larger than the latency cap', () => {
    const wide = adaptiveUniformWindow(60, 250, 32, 20, 50);

    expect(wide.cappedLatencyRows).toBe(50);
    expect(wide.guard).toBe(24);
    expect(wide.margin).toBe(75);
    expect(wide.margin).toBeGreaterThanOrEqual(50);
});

it('keeps the cap at least the visible count when the viewport is taller than the cap', () => {
    const tall = adaptiveUniformWindow(60, 250, 32, 60, 0);

    expect(tall.cappedLatencyRows).toBe(60);
    expect(tall.guard).toBe(60);
    expect(tall.margin).toBe(121);
});
