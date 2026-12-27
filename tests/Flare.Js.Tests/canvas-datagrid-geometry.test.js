import { describe, expect, it } from 'vitest';
import {
    columnAt, columnX, layoutColumns, normalizeRange, parseLength, scrollToShow, visibleColumns, visibleRows,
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

    it('parses CSS length specs into a value and a known unit', () => {
        expect(parseLength('180px')).toEqual({ value: 180, unit: 'px' });
        expect(parseLength('180')).toEqual({ value: 180, unit: 'px' });
        expect(parseLength(' 12.5REM ')).toEqual({ value: 12.5, unit: 'rem' });
        expect(parseLength('2em')).toEqual({ value: 2, unit: 'em' });
        expect(parseLength('8ch')).toEqual({ value: 8, unit: 'ch' });
        expect(parseLength('20%')).toEqual({ value: 20, unit: '%' });
        expect(parseLength('50vw')).toEqual({ value: 50, unit: 'vw' });
        expect(parseLength('25vh')).toEqual({ value: 25, unit: 'vh' });
        expect(parseLength(120)).toEqual({ value: 120, unit: 'px' });
        expect(parseLength('')).toBeNull();
        expect(parseLength('auto')).toBeNull();
        expect(parseLength('10pt')).toBeNull();
        expect(parseLength(null)).toBeNull();
        expect(parseLength(Number.NaN)).toBeNull();
    });

    it('pins trailing frozen columns to the viewport edge', () => {
        const rightLayout = layoutColumns([100, 100], [false, false], [false, true]);
        expect(rightLayout.frozenWidth).toBe(0);
        expect(rightLayout.trailingStart).toBe(1);
        expect(rightLayout.trailingCount).toBe(1);
        expect(rightLayout.trailingWidth).toBe(100);
        rightLayout.viewportWidth = 150;

        expect(columnX(0, 0, rightLayout)).toBe(0);
        expect(columnX(1, 0, rightLayout)).toBe(50);
        expect(columnX(0, 50, rightLayout)).toBe(-50);
        expect(columnX(1, 50, rightLayout)).toBe(50);
        expect(columnAt(20, 0, rightLayout, [100, 100])).toBe(0);
        expect(columnAt(60, 0, rightLayout, [100, 100])).toBe(1);
        expect(columnAt(20, 50, rightLayout, [100, 100])).toBe(0);
        expect(columnAt(60, 50, rightLayout, [100, 100])).toBe(1);
        expect(visibleColumns(0, 150, rightLayout, [100, 100])).toEqual({ first: 0, last: 1 });

        // When the content fits, a trailing frozen column stays in its natural slot after the
        // scrolling columns instead of pinning to the viewport edge.
        const naturalLayout = layoutColumns([100, 100], [false, false], [false, true]);
        naturalLayout.viewportWidth = 250;
        expect(columnX(1, 0, naturalLayout)).toBe(100);
        expect(columnAt(150, 0, naturalLayout, [100, 100])).toBe(1);
        expect(columnAt(220, 0, naturalLayout, [100, 100])).toBe(-1);
    });

    it('scrolls a column clear of both frozen blocks', () => {
        const widthsAll = [50, 100, 100, 100, 50];
        const layoutBoth = layoutColumns(widthsAll, [true, false, false, false, false], [false, false, false, false, true]);
        layoutBoth.viewportWidth = 250;
        const state = {
            rowHeight: 20, headerH: 40, filterH: 0, cssW: 250, cssH: 240, scrollTop: 0, scrollLeft: 0,
            rowCount: 10, layout: layoutBoth, widths: widthsAll,
        };
        // Column 1 sits just after the leading frozen column, already inside the band.
        expect(scrollToShow(state, 0, 1).left).toBe(0);
        // Columns 2 and 3 end under the trailing frozen column: scroll each right edge to the band.
        expect(scrollToShow(state, 0, 2).left).toBe(50);
        expect(scrollToShow(state, 0, 3).left).toBe(150);
        expect(scrollToShow({ ...state, scrollLeft: 150 }, 0, 2)).toEqual({ top: 0, left: 100 });
        // Frozen columns never scroll.
        expect(scrollToShow({ ...state, scrollLeft: 40 }, 0, 0).left).toBe(40);
        expect(scrollToShow({ ...state, scrollLeft: 40 }, 0, 4).left).toBe(40);
    });
});
