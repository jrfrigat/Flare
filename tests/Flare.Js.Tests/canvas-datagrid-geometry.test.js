import { describe, expect, it } from 'vitest';
import {
    columnAt, columnX, layoutColumns, normalizeRange, scrollToShow, visibleColumns, visibleRows,
} from '../../src/Flare.Components.Canvas/wwwroot/js/canvas-datagrid-geometry.js';

describe('canvas datagrid geometry', () => {
    const widths = [100, 80, 50];
    const frozen = [true, false, false];
    const layout = layoutColumns(widths, frozen);

    it('lays frozen columns out first and keeps the prefix width', () => {
        expect(layout.lefts).toEqual([0, 100, 180]);
        expect(layout.frozenWidth).toBe(100);
        expect(layout.frozenCount).toBe(1);
        expect(layout.totalWidth).toBe(230);
    });

    it('computes the inclusive visible row range for the body viewport', () => {
        expect(visibleRows(0, 100, 25, 10)).toEqual({ first: 0, last: 3 });
        expect(visibleRows(25, 100, 25, 10)).toEqual({ first: 1, last: 4 });
        expect(visibleRows(225, 100, 25, 10)).toEqual({ first: 9, last: 9 });
        expect(visibleRows(0, 100, 25, 0)).toEqual({ first: 0, last: -1 });
        expect(visibleRows(0, 0, 25, 10)).toEqual({ first: 0, last: -1 });
    });

    it('computes the inclusive visible column range at both scroll edges', () => {
        expect(visibleColumns(0, 400, layout, widths)).toEqual({ first: 0, last: 2 });
        expect(visibleColumns(0, 150, layout, widths)).toEqual({ first: 0, last: 1 });
        expect(visibleColumns(100, 150, layout, widths)).toEqual({ first: 0, last: 2 });
        expect(visibleColumns(0, 0, layout, widths)).toEqual({ first: 0, last: -1 });
    });

    it('maps a pointer x to a column and lets frozen columns win over scrolling ones', () => {
        expect(columnAt(50, 0, layout, widths)).toBe(0);
        expect(columnAt(120, 0, layout, widths)).toBe(1);
        expect(columnAt(10, 100, layout, widths)).toBe(0);
        expect(columnAt(110, 100, layout, widths)).toBe(2);
        expect(columnAt(-5, 0, layout, widths)).toBe(-1);
        expect(columnAt(999, 0, layout, widths)).toBe(-1);
    });

    it('keeps frozen columns at their layout x and shifts the rest by scrollLeft', () => {
        expect(columnX(0, 100, layout)).toBe(0);
        expect(columnX(1, 100, layout)).toBe(0);
        expect(columnX(2, 100, layout)).toBe(80);
    });

    it('normalizes a selection rectangle in every drag direction', () => {
        expect(normalizeRange(5, 3, 2, 1)).toEqual({ firstRow: 2, lastRow: 5, firstCol: 1, lastCol: 3 });
        expect(normalizeRange(2, 1, 5, 3)).toEqual({ firstRow: 2, lastRow: 5, firstCol: 1, lastCol: 3 });
    });

    it('scrolls a cell fully into the body viewport', () => {
        const state = {
            rowHeight: 20, headerH: 40, filterH: 0, cssW: 300, cssH: 240, scrollTop: 0, scrollLeft: 0,
            rowCount: 100, layout: { lefts: [0, 100, 200, 300], frozenWidth: 0, frozenCount: 0, totalWidth: 400 },
            widths: [100, 100, 100, 100],
        };
        expect(scrollToShow(state, 20, 0)).toEqual({ top: 220, left: 0 });
        expect(scrollToShow(state, 0, 3)).toEqual({ top: 0, left: 100 });
        expect(scrollToShow({ ...state, scrollTop: 220 }, 0, 0)).toEqual({ top: 0, left: 0 });
        expect(scrollToShow({ ...state, scrollLeft: 100 }, 0, 0)).toEqual({ top: 0, left: 0 });
    });
});
