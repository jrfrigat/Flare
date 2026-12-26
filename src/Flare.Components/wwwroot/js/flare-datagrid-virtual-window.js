// Scroll-driven row window for FlareDataGrid's simple client-side virtual path. It follows the
// scroll position every frame and measures row heights per row: a Fenwick tree over row weights
// (measured height or the estimate for rows not seen yet) gives prefix offsets and row-at-offset,
// and .NET renders exactly the reported range and spacer heights. The top visible row stays
// anchored through geometry updates so the picture does not jump.
import { listen, registry } from './flare-dom.js';

const states = new Map();
const teardowns = registry();

export const FlareDataGridVirtualWindow = {
    init(wrapperEl, dotNetRef, itemSize) {
        if (!wrapperEl || !dotNetRef) return;
        teardowns.drop(wrapperEl);

        // Scroll anchoring would re-anchor on a shifted spacer row and feed the scroll listener back.
        const previousOverflowAnchor = wrapperEl.style.overflowAnchor;
        wrapperEl.style.overflowAnchor = 'none';

        const state = {
            itemSize: Number.isFinite(itemSize) && itemSize > 0 ? itemSize : 48,
            dotNetRef, raf: 0, disposed: false, inFlight: false, sent: null, sentAt: 0,
            pending: null, pendingAnchor: null, total: -1, revision: null, width: -1,
            locked: false, estimate: 0, weights: null, measured: null, tree: null,
            rowHeights: null, anchor: null, schedule: null,
        };

        // Read the spacer height from the authored style attribute: CSSOM rounds large pixel values
        // to six significant digits, which would not match what was sent to .NET.
        const readSpacerHeight = (el) => {
            const attr = el.getAttribute('style') || '';
            const match = /height:\s*(-?[0-9.]+)px/.exec(attr);
            if (match) return parseFloat(match[1]);
            return parseFloat(el.style.height) || 0;
        };

        const treeAdd = (tree, index, delta) => {
            for (let i = index + 1; i < tree.length; i += i & -i) tree[i] += delta;
        };
        const treeSum = (tree, count) => {
            let sum = 0;
            for (let i = count; i > 0; i -= i & -i) sum += tree[i];
            return sum;
        };
        // Largest row count whose prefix sum is at most offset; that index is the row at offset.
        const rowsBefore = (tree, n, offset) => {
            let pos = 0;
            let acc = 0;
            let bit = 1;
            while ((bit << 1) <= n) bit <<= 1;
            for (; bit > 0; bit >>= 1) {
                const next = pos + bit;
                if (next <= n && acc + tree[next] <= offset) {
                    acc += tree[next];
                    pos = next;
                }
            }
            return pos;
        };
        const dropScale = () => {
            state.locked = false;
        };
        // Rebuilds the Fenwick tree from the weight array in O(n) after a bulk change.
        const buildTree = () => {
            const tree = state.tree;
            const weights = state.weights;
            tree.fill(0);
            for (let i = 1; i <= state.total; i++) {
                tree[i] += weights[i - 1];
                const parent = i + (i & -i);
                if (parent <= state.total) tree[parent] += tree[i];
            }
        };

        const captureAnchor = (rows, domStart) => {
            if (!rows || rows.length === 0) return null;
            const wrapperRect = wrapperEl.getBoundingClientRect();
            const viewportTop = wrapperRect.top;
            let pick = -1;
            for (let i = 0; i < rows.length; i++) {
                const rect = rows[i].getBoundingClientRect();
                if (rect.height > 0 && rect.bottom > viewportTop + 0.5) {
                    pick = i;
                    break;
                }
            }
            if (pick < 0) pick = rows.length - 1;
            const rect = rows[pick].getBoundingClientRect();
            if (!(rect.height > 0)) return null;
            return {
                index: domStart + pick,
                contentTop: rect.top - wrapperRect.top + wrapperEl.scrollTop,
            };
        };

        const flush = () => {
            if (state.disposed || state.inFlight || !state.pending) return;
            const geometry = state.pending;
            state.pending = null;
            state.inFlight = true;
            state.sent = geometry;
            state.sentAt = Date.now();
            state.pendingAnchor = geometry.anchor || null;
            let settled = false;
            const done = () => {
                if (settled) return;
                settled = true;
                state.inFlight = false;
                if (!state.disposed) state.schedule();
            };
            try {
                const result = state.dotNetRef.invokeMethodAsync(
                    'OnVirtualWindowGeometry', geometry.start, geometry.end, geometry.before, geometry.after, geometry.estimate);
                Promise.resolve(result).catch(() => { }).then(done);
            } catch (_) {
                done();
            }
        };

        // Restores the anchor as soon as the DOM mutation lands, before the frame is painted.
        const applyAnchorIfApplied = () => {
            if (state.disposed || !state.pendingAnchor || !state.sent) return;
            const body = wrapperEl.querySelector('table > tbody');
            if (!body) return;
            const beforeEl = body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]');
            const afterEl = body.querySelector(':scope > tr[data-flare-virtual-spacer="after"]');
            if (!beforeEl || !afterEl) return;
            const domStart = Number(beforeEl.dataset.flareWindowStart || '0');
            const rows = body.querySelectorAll(':scope > tr.flare-datagrid__row');
            const sent = state.sent;
            if (sent.start !== domStart || sent.end !== domStart + rows.length
                || Math.abs(sent.before - readSpacerHeight(beforeEl)) > 0.05
                || Math.abs(sent.after - readSpacerHeight(afterEl)) > 0.05)
                return;
            const anchor = state.pendingAnchor;
            state.pendingAnchor = null;
            const pos = anchor.index - domStart;
            if (pos < 0 || pos >= rows.length) return;
            const wrapperRect = wrapperEl.getBoundingClientRect();
            const rowRect = rows[pos].getBoundingClientRect();
            if (rowRect.height > 0) {
                const contentTop = rowRect.top - wrapperRect.top + wrapperEl.scrollTop;
                const delta = contentTop - anchor.contentTop;
                if (Math.abs(delta) > 0.05) wrapperEl.scrollTop += delta;
            }
        };

        const measure = () => {
            if (state.disposed || !wrapperEl.isConnected || wrapperEl.clientHeight <= 0) return;
            const body = wrapperEl.querySelector('table > tbody');
            if (!body) return;
            const beforeEl = body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]');
            const afterEl = body.querySelector(':scope > tr[data-flare-virtual-spacer="after"]');
            if (!beforeEl || !afterEl) return;

            const domStart = Number(beforeEl.dataset.flareWindowStart || '0');
            const total = Number(beforeEl.dataset.flareWindowTotal || '0');
            if (!Number.isFinite(domStart) || !Number.isFinite(total) || total < 0) return;
            const overscan = Math.max(0, Number(beforeEl.dataset.flareWindowOverscan || '0') || 0);
            const revision = beforeEl.dataset.flareWindowRevision || '';
            const rows = body.querySelectorAll(':scope > tr.flare-datagrid__row');
            const domEnd = domStart + rows.length;
            const domBefore = readSpacerHeight(beforeEl);
            const domAfter = readSpacerHeight(afterEl);

            const revisionChanged = revision !== state.revision;
            const totalChanged = total !== state.total;
            const canExtend = !revisionChanged && totalChanged && state.locked
                && state.weights !== null && state.weights.length === state.total && total > state.total;
            const resetScale = revisionChanged || (totalChanged && !canExtend);
            let recenter = false;
            if (canExtend) {
                // The same rows stayed at the same positions and new rows were appended: keep the
                // measured heights and the window, and extend the tree with the current estimate.
                // .NET already grows the trailing spacer by the same estimate.
                const oldTotal = state.total;
                const weights = new Float32Array(total);
                weights.set(state.weights);
                weights.fill(state.estimate, oldTotal, total);
                const measured = new Uint8Array(total);
                measured.set(state.measured);
                state.weights = weights;
                state.measured = measured;
                state.total = total;
                state.tree = new Float64Array(total + 1);
                buildTree();
                state.sent = null;
                state.pending = null;
                state.pendingAnchor = null;
            } else if (resetScale) {
                state.total = total;
                state.sent = null;
                state.pending = null;
                state.pendingAnchor = null;
                dropScale();
                recenter = true;
            }
            state.revision = revision;
            if (total <= 0 || rows.length === 0) {
                state.locked = false;
                if (total <= 0) {
                    state.weights = null;
                    state.measured = null;
                    state.tree = null;
                    state.estimate = 0;
                }
                return;
            }

            // A geometry pushed to .NET is not in the DOM until the render lands; the mutation
            // observer calls us again.
            if (state.sent) {
                const applied = state.sent.start === domStart && state.sent.end === domEnd
                    && Math.abs(state.sent.before - domBefore) <= 0.05
                    && Math.abs(state.sent.after - domAfter) <= 0.05;
                if (!applied) {
                    if (!state.inFlight && Date.now() - state.sentAt > 1000) state.sent = null;
                    else return;
                }
            }

            // The top visible row keeps its content offset through the render that applies it.
            if (state.pendingAnchor) {
                const anchor = state.pendingAnchor;
                state.pendingAnchor = null;
                const pos = anchor.index - domStart;
                if (pos >= 0 && pos < rows.length) {
                    const wrapperRect = wrapperEl.getBoundingClientRect();
                    const rowRect = rows[pos].getBoundingClientRect();
                    if (rowRect.height > 0) {
                        const contentTop = rowRect.top - wrapperRect.top + wrapperEl.scrollTop;
                        const delta = contentTop - anchor.contentTop;
                        if (Math.abs(delta) > 0.05) wrapperEl.scrollTop += delta;
                    }
                }
            }

            // Width changes reflow wrapped text in every row, so the measured heights are stale.
            const tableEl = wrapperEl.querySelector('table');
            const width = tableEl ? tableEl.getBoundingClientRect().width : wrapperEl.clientWidth;
            if (!resetScale && state.width >= 0 && Math.abs(width - state.width) > 0.5) {
                state.width = width;
                state.sent = null;
                state.pending = null;
                dropScale();
                recenter = true;
            } else {
                state.width = width;
            }

            const rowCount = rows.length;
            if (!state.rowHeights || state.rowHeights.length < rowCount) {
                state.rowHeights = new Float32Array(rowCount);
            }
            const heights = state.rowHeights;
            for (let i = 0; i < rowCount; i++) {
                const height = rows[i].getBoundingClientRect().height;
                heights[i] = height > 0.5 && Number.isFinite(height) ? height : 0;
            }

            if (!state.locked) {
                let sum = 0;
                let counted = 0;
                let min = Infinity;
                let max = 0;
                for (let i = 0; i < rowCount; i++) {
                    const height = heights[i];
                    if (height > 0) {
                        sum += height;
                        counted++;
                        if (height < min) min = height;
                        if (height > max) max = height;
                    }
                }
                if (counted === 0) return;
                let estimate;
                if (max - min <= 0.75) {
                    // Rows share one height up to layout noise; the median keeps it out of the estimate.
                    const uniform = new Float32Array(counted);
                    let p = 0;
                    for (let i = 0; i < rowCount; i++) if (heights[i] > 0) uniform[p++] = heights[i];
                    uniform.sort();
                    estimate = uniform[counted >> 1];
                } else {
                    estimate = sum / counted;
                }
                // Rounding the estimate to Float32 keeps the tree and the weights in exact agreement.
                estimate = Math.fround(estimate);
                state.estimate = estimate;
                if (!state.weights || state.weights.length !== total) {
                    state.weights = new Float32Array(total);
                    state.measured = new Uint8Array(total);
                    state.tree = new Float64Array(total + 1);
                }
                state.weights.fill(estimate);
                state.measured.fill(0);
                for (let i = 1; i <= total; i++) state.tree[i] = estimate * (i & -i);
                state.locked = true;
            }

            const weights = state.weights;
            const measured = state.measured;
            const tree = state.tree;

            // A layout-wide height change (late web font, theme switch, density step) alters the
            // measured rows; rescaling the whole tree by the median ratio keeps the scroll extent
            // consistent instead of drifting through stale estimates for unseen rows.
            let measuredInView = 0;
            let changedInView = 0;
            let ratios = null;
            for (let i = 0; i < rowCount; i++) {
                const index = domStart + i;
                if (index < 0 || index >= total) continue;
                const height = heights[i];
                if (!(height > 0) || measured[index] !== 1) continue;
                measuredInView++;
                const previous = weights[index];
                if (Math.abs(previous - height) > 0.1) {
                    changedInView++;
                    if (!ratios) ratios = [];
                    ratios.push(height / previous);
                }
            }
            let rescaleAnchor = null;
            if (changedInView >= 3 && changedInView * 2 >= measuredInView) {
                ratios.sort((a, b) => a - b);
                const ratio = ratios[ratios.length >> 1];
                if (Number.isFinite(ratio) && ratio > 0.01 && ratio < 100) {
                    // The DOM already reflowed; anchor on the last stable top row, not the row
                    // now at the viewport top.
                    rescaleAnchor = state.anchor;
                    for (let i = 0; i < total; i++) weights[i] *= ratio;
                    state.estimate = Math.fround(state.estimate * ratio);
                    buildTree();
                }
            }

            for (let i = 0; i < rowCount; i++) {
                const index = domStart + i;
                if (index < 0 || index >= total) continue;
                const height = heights[i];
                if (!(height > 0)) continue;
                const previous = weights[index];
                if (measured[index] === 1) {
                    if (Math.abs(previous - height) < 0.1) continue;
                } else if (Math.abs(previous - height) < 0.05) {
                    measured[index] = 1;
                    continue;
                }
                weights[index] = height;
                measured[index] = 1;
                treeAdd(tree, index, height - previous);
            }

            const wrapperRect = wrapperEl.getBoundingClientRect();
            const scrollTop = wrapperEl.scrollTop;
            const firstRowRect = rows[0].getBoundingClientRect();
            // Content offset where row 0 starts: the first rendered row sits at prefix(domStart),
            // below the header and pinned top rows.
            const bodyOffset = firstRowRect.top - wrapperRect.top + scrollTop - treeSum(tree, domStart);
            const totalHeight = treeSum(tree, total);
            const yTop = scrollTop - bodyOffset;
            const firstVisible = yTop > 0
                ? Math.min(rowsBefore(tree, total, yTop), total - 1)
                : 0;
            const yBottom = scrollTop + wrapperEl.clientHeight - bodyOffset;
            const lastVisible = yBottom <= 0
                ? firstVisible
                : Math.min(rowsBefore(tree, total, yBottom - 0.001), total - 1);
            const endVisible = Math.min(total, Math.max(firstVisible + 1, lastVisible + 1));

            // Hysteresis: hold the rendered window while the visible rows stay a screenful away
            // from both edges, then recentre with a full overscan (or a screenful plus one overscan
            // block, whichever is larger) on each side. Capping the guard at a screenful keeps the
            // coverage cushion that a fast fling needs without doubling the window for a large
            // OverscanCount: OverscanCount=50 used to margin 100 rows per side (219 rendered rows).
            const visibleCount = Math.max(1, endVisible - firstVisible);
            const visibleFirst = rescaleAnchor
                ? Math.min(Math.max(rescaleAnchor.index, 0), total - 1)
                : firstVisible;
            const visibleEnd = rescaleAnchor
                ? Math.min(total, visibleFirst + visibleCount)
                : endVisible;
            const guard = visibleCount;
            const margin = Math.max(overscan, guard + Math.min(overscan, visibleCount));
            const windowValid = !recenter
                && rows.length > 0
                && domEnd > domStart
                && (domStart <= 0 || visibleFirst - domStart >= guard)
                && (domEnd >= total || domEnd - visibleEnd >= guard);
            const start = windowValid
                ? domStart
                : Math.max(0, Math.min(total - 1, visibleFirst - margin));
            const end = windowValid
                ? domEnd
                : Math.max(start + 1, Math.min(total, visibleEnd + margin));
            const before = treeSum(tree, start);
            const after = Math.max(0, totalHeight - treeSum(tree, end));

            if (!rescaleAnchor) {
                state.anchor = {
                    index: firstVisible,
                    contentTop: bodyOffset + treeSum(tree, firstVisible),
                };
            }

            const differs = start !== domStart || end !== domEnd
                || Math.abs(before - domBefore) > 0.05 || Math.abs(after - domAfter) > 0.05;
            if (!differs) {
                state.pending = null;
                return;
            }
            state.pending = { start, end, before, after, estimate: state.estimate };
            if (!state.inFlight) {
                state.pending.anchor = rescaleAnchor || captureAnchor(rows, domStart);
                flush();
            }
        };

        const schedule = () => {
            if (state.disposed || state.raf) return;
            state.raf = requestAnimationFrame(() => {
                state.raf = 0;
                measure();
            });
        };
        state.schedule = schedule;

        const disposers = [listen(wrapperEl, 'scroll', schedule, { passive: true })];
        if (typeof document !== 'undefined' && document.fonts) {
            // A web font that lands after the first measurement changes wrapped row heights; the
            // follow-up measurement rescales the tree instead of keeping the old estimate.
            if (document.fonts.addEventListener) {
                const onFonts = () => schedule();
                document.fonts.addEventListener('loadingdone', onFonts);
                disposers.push(() => document.fonts.removeEventListener('loadingdone', onFonts));
            }
            if (document.fonts.ready && typeof document.fonts.ready.then === 'function') {
                document.fonts.ready.then(schedule, () => { });
            }
        }
        let resizeObserver = null;
        if (typeof ResizeObserver === 'function') {
            resizeObserver = new ResizeObserver(schedule);
            resizeObserver.observe(wrapperEl);
            const tableEl = wrapperEl.querySelector('table');
            if (tableEl && tableEl !== wrapperEl) resizeObserver.observe(tableEl);
        }
        let mutationObserver = null;
        if (typeof MutationObserver === 'function') {
            const table = wrapperEl.querySelector('table');
            mutationObserver = new MutationObserver(() => {
                applyAnchorIfApplied();
                schedule();
            });
            mutationObserver.observe(table || wrapperEl, {
                childList: true,
                subtree: true,
                attributes: true,
                attributeFilter: ['style', 'data-flare-window-start', 'data-flare-window-total',
                    'data-flare-window-overscan', 'data-flare-window-revision'],
            });
        }

        states.set(wrapperEl, state);
        teardowns.keep(wrapperEl, () => {
            state.disposed = true;
            if (state.raf) {
                cancelAnimationFrame(state.raf);
                state.raf = 0;
            }
            for (const dispose of disposers) dispose();
            resizeObserver?.disconnect();
            mutationObserver?.disconnect();
            wrapperEl.style.overflowAnchor = previousOverflowAnchor;
            states.delete(wrapperEl);
        });
        schedule();
    },
    updateItemSize(wrapperEl, itemSize) {
        const state = states.get(wrapperEl);
        if (!state) return;
        // The initial height hint only matters before the first measurement; a changed style step or
        // density reflows the rendered rows, and the scheduled measure reads their new heights.
        if (Number.isFinite(itemSize) && itemSize > 0) state.itemSize = itemSize;
        state.schedule?.();
    },
    dispose(wrapperEl) {
        teardowns.drop(wrapperEl);
    },
};
