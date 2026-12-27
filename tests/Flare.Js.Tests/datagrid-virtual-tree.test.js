import { expect, it } from 'vitest';
import {
    appendRows, buildTree, ensureRowStorage, rowsBefore, treeAdd, treeSum,
} from '../../src/Flare.Components/wwwroot/js/flare-datagrid-virtual-tree.js';

function stateFor(total, fill = 0) {
    const state = {
        weights: null, measured: null, tree: null, capacity: 0, total,
    };
    ensureRowStorage(state, total);
    state.weights.fill(fill, 0, total);
    buildTree(state);
    return state;
}

function linearRow(weights, total, offset) {
    let acc = 0;
    for (let i = 0; i < total; i++) {
        if (acc + weights[i] > offset + 1e-9) return i;
        acc += weights[i];
    }
    return total;
}

it('prefix sums and row-at-offset agree with a linear scan over the weights', () => {
    const total = 37;
    const state = stateFor(total);
    for (let i = 0; i < total; i++) {
        const weight = 18 + ((i * 7) % 13) * 3.25;
        state.weights[i] = Math.fround(weight);
        treeAdd(state.tree, i, state.weights[i]);
    }
    let prefix = 0;
    expect(treeSum(state.tree, 0)).toBe(0);
    for (let count = 0; count < total; count++) {
        prefix += state.weights[count];
        expect(treeSum(state.tree, count + 1)).toBeCloseTo(prefix, 4);
        expect(rowsBefore(state.tree, total, prefix + 0.001)).toBe(count + 1);
    }
    for (const offset of [0, 1, 20, 200.5, prefix - 0.01, prefix]) {
        expect(rowsBefore(state.tree, total, offset)).toBe(linearRow(state.weights, total, offset));
    }
});

it('buildTree keeps parents past the active total correct for later appends', () => {
    const state = stateFor(10, 30);
    expect(state.capacity).toBeGreaterThan(10);
    state.weights[0] = 50;
    buildTree(state);
    expect(treeSum(state.tree, 10)).toBe(50 + 9 * 30);

    appendRows(state, 40, 25);
    state.total = 40;
    let sum = 0;
    for (let i = 0; i < 40; i++) {
        sum += state.weights[i];
        expect(treeSum(state.tree, i + 1)).toBeCloseTo(sum, 4);
    }
    for (const offset of [0, 49.9, 50, 50.1, 80, sum * 0.7, sum - 0.01]) {
        expect(rowsBefore(state.tree, 40, offset)).toBe(linearRow(state.weights, 40, offset));
    }
});

it('appendRows grows storage, keeps measured rows and only adds the new rows', () => {
    const state = stateFor(12, 20);
    state.weights[3] = 44;
    state.measured[3] = 1;
    buildTree(state);
    const oldCapacity = state.capacity;

    appendRows(state, 60, 25);
    state.total = 60;
    expect(state.capacity).toBeGreaterThan(oldCapacity);
    expect(state.weights[3]).toBe(44);
    expect(state.measured[3]).toBe(1);
    expect(state.measured[12]).toBe(0);
    expect(state.weights[12]).toBe(25);
    expect(treeSum(state.tree, 60)).toBeCloseTo(44 + 11 * 20 + 48 * 25, 4);

    appendRows(state, 70, 25);
    state.total = 70;
    expect(state.capacity).toBeGreaterThanOrEqual(70);
    expect(state.weights[3]).toBe(44);
    expect(treeSum(state.tree, 70)).toBeCloseTo(44 + 11 * 20 + 58 * 25, 4);
    expect(rowsBefore(state.tree, 70, 44 + 11 * 20 + 25 * 10 - 0.1)).toBe(21);
});

it('buildTree after a rescale zeroes the unused tail of the capacity', () => {
    const state = stateFor(60, 20);
    state.total = 20;
    for (let i = 0; i < 20; i++) state.weights[i] *= 1.5;
    buildTree(state);
    expect(treeSum(state.tree, 20)).toBeCloseTo(20 * 30, 4);

    appendRows(state, 25, 30);
    state.total = 25;
    expect(treeSum(state.tree, 25)).toBeCloseTo(25 * 30, 4);
    expect(rowsBefore(state.tree, 25, 30 * 12 + 0.01)).toBe(12);
});
