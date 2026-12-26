// Fenwick tree and row storage for FlareDataGrid's measured virtual window. Each row holds a weight:
// its measured height, or the current estimate while the row has not been seen yet. The tree turns
// those weights into prefix offsets and row-at-offset in O(log n); storage grows geometrically and a
// streamed append adds only the new rows, so a long result does not rebuild the whole tree per batch.

export const treeAdd = (tree, index, delta) => {
    for (let i = index + 1; i < tree.length; i += i & -i) tree[i] += delta;
};

export const treeSum = (tree, count) => {
    let sum = 0;
    for (let i = count; i > 0; i -= i & -i) sum += tree[i];
    return sum;
};

// Largest row count whose prefix sum is at most offset; that index is the row at offset.
export const rowsBefore = (tree, count, offset) => {
    let pos = 0;
    let acc = 0;
    let bit = 1;
    while ((bit << 1) <= count) bit <<= 1;
    for (; bit > 0; bit >>= 1) {
        const next = pos + bit;
        if (next <= count && acc + tree[next] <= offset) {
            acc += tree[next];
            pos = next;
        }
    }
    return pos;
};

// Builds the whole tree over the capacity, leaving rows past state.total at zero weight. Parents
// beyond state.total still receive the sums of active rows, so an append inside or beyond the
// current capacity only has to add the new rows on top of an unchanged prefix.
export function buildTree(state) {
    const tree = state.tree;
    const weights = state.weights;
    const capacity = state.capacity;
    const total = Math.min(state.total, capacity);
    tree.fill(0);
    for (let i = 1; i <= total; i++) tree[i] = weights[i - 1];
    for (let i = 1; i <= capacity; i++) {
        const parent = i + (i & -i);
        if (parent <= capacity) tree[parent] += tree[i];
    }
}

// Ensures the row arrays cover total rows; true when the capacity grew and the caller has to rebuild.
export function ensureRowStorage(state, total) {
    if (state.weights && state.capacity >= total) return false;
    let capacity = Math.max(16, state.capacity || 0);
    while (capacity < total) capacity = Math.ceil(capacity * 1.5);
    const weights = new Float32Array(capacity);
    const measured = new Uint8Array(capacity);
    const tree = new Float64Array(capacity + 1);
    if (state.weights && state.total > 0) {
        const used = Math.min(state.total, capacity);
        weights.set(state.weights.subarray(0, used));
        measured.set(state.measured.subarray(0, used));
    }
    state.weights = weights;
    state.measured = measured;
    state.tree = tree;
    state.capacity = capacity;
    return true;
}

// Appends rows from state.total up to total with the current estimate. Existing weights, measured
// flags and prefix sums stay in place; a capacity growth rebuilds the tree once and then adds only
// the appended rows.
export function appendRows(state, total, estimate) {
    if (ensureRowStorage(state, total)) buildTree(state);
    for (let i = state.total; i < total; i++) {
        state.weights[i] = estimate;
        treeAdd(state.tree, i, estimate);
    }
}
