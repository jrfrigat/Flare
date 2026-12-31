// Scroll-driven virtual window shared by Flare components. It follows the scroll position every
// frame and measures item heights per item: a Fenwick tree over item weights (measured height or the
// estimate for items not seen yet) gives prefix offsets and item-at-offset, and .NET renders exactly
// the reported range and spacer heights. The top visible item stays anchored through geometry
// updates so the picture does not jump.
//
// DOM contract (no table or component classes):
// - the anchor passed to init is either the scroll container, or the before-spacer element (then the
//   scroll container is its nearest ancestor with overflow-y auto/scroll, else its parent);
// - inside the scroll container the before/after spacer elements carry
//   data-flare-virtual-spacer="before|after"; the items are the element siblings strictly between the
//   two spacers, so headers, footers and sentinels outside that range are ignored;
// - the before spacer also carries data-flare-window-start/total/overscan/revision;
// - an optional [data-flare-virtual-header] element inside the scroll container marks the bottom edge
//   of a sticky header (the visible area starts below it);
// - getComputedStyle(contentRoot).rowGap is added to each item height, so flex and grid containers
//   with a gap keep their item pitch; block containers report no gap.
import { listen, registry } from './flare-dom.js';
import {
    appendRows, buildTree, ensureRowStorage, rowsBefore, treeAdd, treeSum,
} from './flare-virtual-tree.js';

const states = new Map();
const teardowns = registry();

// Uniform-height rows use a compact adaptive margin. The measured latency converts to rows, but the
// latency term is capped: an extreme CPU stall must not make one recentre render most of the list.
// The cap is at least the visible count and the requested overscan, and at least 48 rows so a normal
// fling under moderate load keeps its cushion between renders.
export function adaptiveUniformWindow(velocity, latencyMs, rowPitch, visibleCount, overscan) {
    const pitch = rowPitch > 0 ? rowPitch : 32;
    const latency = latencyMs > 0 ? latencyMs : 60;
    const latencyRows = Math.max(0, Math.ceil(velocity * latency / pitch));
    const rowCap = Math.max(1, visibleCount, overscan, 48);
    const cappedLatencyRows = Math.min(latencyRows, rowCap);
    const guard = Math.max(5, Math.min(Math.max(visibleCount, 24), cappedLatencyRows + 3));
    const margin = Math.max(overscan, guard + Math.max(7, cappedLatencyRows + 1));
    return { guard, margin, cappedLatencyRows };
}

function findScrollContainer(startEl) {
    for (let el = startEl; el; el = el.parentElement) {
        const overflow = getComputedStyle(el).overflowY;
        if (overflow === 'auto' || overflow === 'scroll') return el;
    }
    return startEl;
}

function resolveParts(anchorEl, anchorIsSpacer) {
    if (!anchorEl) return null;
    let beforeEl;
    let wrapperEl;
    if (anchorIsSpacer) {
        beforeEl = anchorEl;
        const parent = beforeEl.parentElement;
        if (!parent) return null;
        wrapperEl = findScrollContainer(parent);
    } else {
        wrapperEl = anchorEl;
        beforeEl = wrapperEl.querySelector('[data-flare-virtual-spacer="before"]');
    }
    if (!beforeEl) return null;
    const contentEl = beforeEl.parentElement;
    if (!contentEl) return null;
    const rows = [];
    let afterEl = null;
    for (let node = beforeEl.nextElementSibling; node; node = node.nextElementSibling) {
        if (node.getAttribute('data-flare-virtual-spacer') === 'after') {
            afterEl = node;
            break;
        }
        rows.push(node);
    }
    if (!afterEl) return null;
    return { wrapperEl, contentEl, beforeEl, afterEl, rows };
}

function rowGapOf(contentEl) {
    const gap = getComputedStyle(contentEl).rowGap;
    const value = parseFloat(gap);
    return Number.isFinite(value) && value > 0 ? value : 0;
}

export const FlareVirtualWindow = {
    init(anchorEl, dotNetRef, itemSize) {
        if (!anchorEl || !dotNetRef) return;
        teardowns.drop(anchorEl);

        const anchorIsSpacer = anchorEl.getAttribute
            && anchorEl.getAttribute('data-flare-virtual-spacer') === 'before';
        const initial = resolveParts(anchorEl, anchorIsSpacer);
        const wrapperEl = initial ? initial.wrapperEl : anchorEl;

        // Scroll anchoring would re-anchor on a shifted spacer element and feed the scroll listener back.
        const previousOverflowAnchor = wrapperEl.style.overflowAnchor;
        wrapperEl.style.overflowAnchor = 'none';

        const state = {
            anchorEl, anchorIsSpacer, dotNetRef, raf: 0, disposed: false, inFlight: false,
            sent: null, sentAt: 0, pending: null, pendingAnchor: null, total: -1, revision: null,
            width: -1, locked: false, estimate: 0, weights: null, measured: null, tree: null,
            capacity: 0, forceSend: false, rowHeights: null, anchor: null, schedule: null,
            // Scroll speed (px/ms) and render latency (ms) drive the adaptive guard and window margin.
            // variableLatencyMs keeps a slower-decaying peak for variable-height rows, whose wide
            // guard band is what absorbs a latency spike while a fling is already moving.
            velocity: 0, lastScrollTop: 0, lastScrollAt: 0, latencyMs: 0, variableLatencyMs: 0, flushAt: 0, uniform: true,
        };

        // Read the spacer height from the authored style attribute: CSSOM rounds large pixel values
        // to six significant digits, which would not match what was sent to .NET.
        const readSpacerHeight = (el) => {
            const attr = el.getAttribute('style') || '';
            const match = /height:\s*(-?[0-9.]+)px/.exec(attr);
            if (match) return parseFloat(match[1]);
            return parseFloat(el.style.height) || 0;
        };

        const dropScale = () => {
            state.locked = false;
        };

        const captureAnchor = (rows, domStart, container) => {
            if (!rows || rows.length === 0) return null;
            const wrapperRect = container.getBoundingClientRect();
            const head = container.querySelector('[data-flare-virtual-header]');
            const topBound = head ? Math.max(wrapperRect.top, head.getBoundingClientRect().bottom) : wrapperRect.top;
            let pick = -1;
            for (let i = 0; i < rows.length; i++) {
                const rect = rows[i].getBoundingClientRect();
                if (rect.height > 0 && rect.bottom > topBound + 0.5) {
                    pick = i;
                    break;
                }
            }
            if (pick < 0) pick = rows.length - 1;
            const rect = rows[pick].getBoundingClientRect();
            if (!(rect.height > 0)) return null;
            return {
                index: domStart + pick,
                contentTop: rect.top - wrapperRect.top + container.scrollTop,
            };
        };

        // Time from a geometry request to its applied DOM is what the guard has to cover: while a
        // render is in flight the scroll keeps moving, so newer frames must already sit in the window.
        const recordLatency = (now) => {
            if (!state.flushAt) return;
            const raw = Math.max(8, Math.min(500, now - state.flushAt));
            const sample = Math.min(250, raw);
            // Start from a conservative round-trip: the first measured request can be cheaper than a
            // full window swap, and the guard for that first swap must already cover the real one.
            state.latencyMs = state.latencyMs > 0
                ? state.latencyMs + (sample - state.latencyMs) * 0.3
                : Math.max(60, sample);
            state.variableLatencyMs = state.variableLatencyMs > 0
                ? Math.max(raw, state.variableLatencyMs * 0.9)
                : raw;
            state.flushAt = 0;
        };

        const flush = () => {
            if (state.disposed || state.inFlight || !state.pending) return;
            const geometry = state.pending;
            state.pending = null;
            state.forceSend = false;
            state.inFlight = true;
            state.sent = geometry;
            state.sentAt = Date.now();
            state.flushAt = performance.now();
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
            const parts = resolveParts(state.anchorEl, state.anchorIsSpacer);
            if (!parts) return;
            const { wrapperEl: container, beforeEl, afterEl, rows } = parts;
            const domStart = Number(beforeEl.dataset.flareWindowStart || '0');
            const sent = state.sent;
            if (sent.start !== domStart || sent.end !== domStart + rows.length
                || Math.abs(sent.before - readSpacerHeight(beforeEl)) > 0.05
                || Math.abs(sent.after - readSpacerHeight(afterEl)) > 0.05)
                return;
            recordLatency(performance.now());
            const anchor = state.pendingAnchor;
            state.pendingAnchor = null;
            const pos = anchor.index - domStart;
            if (pos < 0 || pos >= rows.length) return;
            const wrapperRect = container.getBoundingClientRect();
            const rowRect = rows[pos].getBoundingClientRect();
            if (rowRect.height > 0) {
                const contentTop = rowRect.top - wrapperRect.top + container.scrollTop;
                const delta = contentTop - anchor.contentTop;
                if (Math.abs(delta) > 0.05) container.scrollTop += delta;
            }
        };

        const measure = () => {
            if (state.disposed) return;
            const parts = resolveParts(state.anchorEl, state.anchorIsSpacer);
            if (!parts) return;
            const { wrapperEl: container, contentEl, beforeEl, afterEl, rows } = parts;
            if (!container.isConnected || container.clientHeight <= 0) return;

            const now = performance.now();
            const topNow = container.scrollTop;
            if (state.lastScrollAt === 0) {
                state.lastScrollTop = topNow;
                state.lastScrollAt = now;
            } else {
                const elapsed = now - state.lastScrollAt;
                const moved = topNow - state.lastScrollTop;
                if (Math.abs(moved) > 0.5) {
                    if (Math.abs(moved) > 2000) {
                        // A jump (scrollbar drag, programmatic ScrollTo) is not sustained speed:
                        // recentre compactly at the new position instead of a fling-sized cushion.
                        state.velocity = 0;
                    } else {
                        const sampleMs = elapsed > 100 ? 16.7 : Math.max(8, elapsed);
                        const instant = Math.abs(moved) / sampleMs;
                        state.velocity = state.velocity > 0
                            ? state.velocity + (instant - state.velocity) * 0.35
                            : instant;
                    }
                    state.lastScrollTop = topNow;
                    state.lastScrollAt = now;
                } else if (elapsed > 120) {
                    state.velocity = 0;
                    state.lastScrollTop = topNow;
                    state.lastScrollAt = now;
                }
            }

            const domStart = Number(beforeEl.dataset.flareWindowStart || '0');
            const total = Number(beforeEl.dataset.flareWindowTotal || '0');
            if (!Number.isFinite(domStart) || !Number.isFinite(total) || total < 0) return;
            const overscan = Math.max(0, Number(beforeEl.dataset.flareWindowOverscan || '0') || 0);
            const revision = beforeEl.dataset.flareWindowRevision || '';
            const domEnd = domStart + rows.length;
            const domBefore = readSpacerHeight(beforeEl);
            const domAfter = readSpacerHeight(afterEl);

            const revisionChanged = revision !== state.revision;
            const totalChanged = total !== state.total;
            const canExtend = !revisionChanged && totalChanged && state.locked
                && state.weights !== null && state.total > 0 && total > state.total;
            const resetScale = revisionChanged || (totalChanged && !canExtend);
            let recenter = false;
            if (canExtend) {
                // The same items stayed at the same positions and new items were appended: keep the
                // measured heights and the window, and extend the tree with the current estimate.
                // .NET already grows the trailing spacer by the same estimate.
                appendRows(state, total, state.estimate);
                state.total = total;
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
                state.forceSend = false;
                if (total <= 0) {
                    state.weights = null;
                    state.measured = null;
                    state.tree = null;
                    state.capacity = 0;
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
                recordLatency(performance.now());
            }

            // The top visible item keeps its content offset through the render that applies it.
            if (state.pendingAnchor) {
                const anchor = state.pendingAnchor;
                state.pendingAnchor = null;
                const pos = anchor.index - domStart;
                if (pos >= 0 && pos < rows.length) {
                    const wrapperRect = container.getBoundingClientRect();
                    const rowRect = rows[pos].getBoundingClientRect();
                    if (rowRect.height > 0) {
                        const contentTop = rowRect.top - wrapperRect.top + container.scrollTop;
                        const delta = contentTop - anchor.contentTop;
                        if (Math.abs(delta) > 0.05) container.scrollTop += delta;
                    }
                }
            }

            // Width changes reflow wrapped text in every item, so the measured heights are stale and
            // the item that was at the top before the reflow has to stay anchored in place.
            let reflowAnchor = null;
            const width = contentEl.getBoundingClientRect().width;
            if (!resetScale && state.width >= 0 && Math.abs(width - state.width) > 0.5) {
                state.width = width;
                state.sent = null;
                state.pending = null;
                reflowAnchor = state.anchor;
                dropScale();
                recenter = true;
            } else {
                state.width = width;
            }

            const gap = rowGapOf(contentEl);
            const rowCount = rows.length;
            if (!state.rowHeights || state.rowHeights.length < rowCount) {
                state.rowHeights = new Float32Array(rowCount);
            }
            const heights = state.rowHeights;
            let minHeight = Infinity;
            let maxHeight = 0;
            for (let i = 0; i < rowCount; i++) {
                const height = rows[i].getBoundingClientRect().height;
                const measuredHeight = height > 0.5 && Number.isFinite(height) ? height + gap : 0;
                heights[i] = measuredHeight;
                if (measuredHeight > 0) {
                    if (measuredHeight < minHeight) minHeight = measuredHeight;
                    if (measuredHeight > maxHeight) maxHeight = measuredHeight;
                }
            }
            if (maxHeight > 0) state.uniform = maxHeight - minHeight <= 0.75;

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
                    // Items share one height up to layout noise; the median keeps it out of the estimate.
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
                ensureRowStorage(state, total);
                state.weights.fill(0);
                state.weights.fill(estimate, 0, total);
                state.measured.fill(0);
                buildTree(state);
                state.locked = true;
                // Report the first geometry even when it matches the server-rendered window, so .NET
                // knows the measured total and range before the first scroll or append.
                state.forceSend = true;
            }

            const weights = state.weights;
            const measured = state.measured;
            const tree = state.tree;

            // A layout-wide height change (late web font, theme switch, density step) alters the
            // measured items; rescaling the whole tree by the median ratio keeps the scroll extent
            // consistent instead of drifting through stale estimates for unseen items.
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
            let rescaleAnchor = reflowAnchor;
            if (changedInView >= 3 && changedInView * 2 >= measuredInView) {
                ratios.sort((a, b) => a - b);
                const ratio = ratios[ratios.length >> 1];
                if (Number.isFinite(ratio) && ratio > 0.01 && ratio < 100) {
                    // The DOM already reflowed; anchor on the last stable top item, not the item
                    // now at the viewport top.
                    rescaleAnchor = state.anchor;
                    for (let i = 0; i < total; i++) weights[i] *= ratio;
                    state.estimate = Math.fround(state.estimate * ratio);
                    buildTree(state);
                }
            }

            for (let i = 0; i < rowCount; i++) {
                const index = domStart + i;
                if (index < 0 || index >= total) continue;
                const height = heights[i];
                if (!(height > 0)) continue;
                const stored = Math.fround(height);
                const previous = weights[index];
                if (measured[index] === 1) {
                    if (Math.abs(previous - stored) < 0.1) continue;
                } else if (Math.abs(previous - stored) < 0.05) {
                    measured[index] = 1;
                    continue;
                }
                weights[index] = stored;
                measured[index] = 1;
                treeAdd(tree, index, stored - previous);
            }

            const wrapperRect = container.getBoundingClientRect();
            const scrollTop = container.scrollTop;
            const firstRowRect = rows[0].getBoundingClientRect();
            // Content offset where item 0 starts: the first rendered item sits at prefix(domStart),
            // below the header and pinned top items.
            const bodyOffset = firstRowRect.top - wrapperRect.top + scrollTop - treeSum(tree, domStart);
            const totalHeight = treeSum(tree, total);
            const yTop = scrollTop - bodyOffset;
            const firstVisible = yTop > 0
                ? Math.min(rowsBefore(tree, total, yTop), total - 1)
                : 0;
            const yBottom = scrollTop + container.clientHeight - bodyOffset;
            const lastVisible = yBottom <= 0
                ? firstVisible
                : Math.min(rowsBefore(tree, total, yBottom - 0.001), total - 1);
            const endVisible = Math.min(total, Math.max(firstVisible + 1, lastVisible + 1));

            // Adaptive hysteresis: the guard is the scroll that can happen while one render is in
            // flight (speed x measured latency, in rows) plus three rows for frame jitter, floored at
            // five rows and capped so an extreme latency cannot render half the table. Uniform rows
            // use the compact margin with a capped latency term (adaptiveUniformWindow), so a stall
            // keeps the window bounded while fast flinging still gets its cushion between renders.
            // Variable-height rows keep the guard band of a screenful plus overscan: their measured
            // heights round the scroll extent differently and the wide band keeps those shifts stable.
            const visibleCount = Math.max(1, endVisible - firstVisible);
            const visibleFirst = rescaleAnchor
                ? Math.min(Math.max(rescaleAnchor.index, 0), total - 1)
                : firstVisible;
            const visibleEnd = rescaleAnchor
                ? Math.min(total, visibleFirst + visibleCount)
                : endVisible;
            const rowPitch = state.estimate > 0 ? state.estimate : 32;
            let guard;
            let margin;
            if (state.uniform) {
                const uniformWindow = adaptiveUniformWindow(state.velocity, state.latencyMs, rowPitch, visibleCount, overscan);
                guard = uniformWindow.guard;
                margin = uniformWindow.margin;
            } else {
                // Variable-height rows need a wide band: their measured heights also move the extent,
                // so a fast fling under server load must pre-render enough rows for the latency peak.
                const variableLatency = state.variableLatencyMs > 0 ? state.variableLatencyMs : 60;
                const variableRows = state.velocity * variableLatency / rowPitch;
                const variableCap = Math.max(visibleCount, overscan, 64);
                const variableGuard = Math.max(5, Math.min(variableCap, Math.ceil(variableRows) + 3));
                guard = Math.max(visibleCount, overscan, variableGuard);
                margin = Math.max(overscan, guard + Math.min(overscan, visibleCount));
            }
            const windowValid = !recenter
                && rows.length > 0
                && domEnd > domStart
                && (domStart <= 0 || visibleFirst - domStart >= guard)
                && (domEnd >= total || domEnd - visibleEnd >= guard)
                // A held window must also stay lean: once the margin shrinks, an old larger window
                // is re-centred instead of lingering until the next scroll reaches its edge.
                && domEnd - domStart <= visibleCount + 2 * margin + 4;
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

            const differs = state.forceSend || start !== domStart || end !== domEnd
                || Math.abs(before - domBefore) > 0.05 || Math.abs(after - domAfter) > 0.05;
            if (!differs) {
                state.pending = null;
                return;
            }
            state.pending = { start, end, before, after, estimate: state.estimate };
            if (!state.inFlight) {
                state.pending.anchor = rescaleAnchor || captureAnchor(rows, domStart, container);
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
            // A web font that lands after the first measurement changes wrapped item heights; the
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
            const contentEl = initial ? initial.contentEl : null;
            if (contentEl && contentEl !== wrapperEl) resizeObserver.observe(contentEl);
        }
        let mutationObserver = null;
        if (typeof MutationObserver === 'function') {
            mutationObserver = new MutationObserver(() => {
                applyAnchorIfApplied();
                schedule();
            });
            mutationObserver.observe(wrapperEl, {
                childList: true,
                subtree: true,
                attributes: true,
                attributeFilter: ['style', 'data-flare-window-start', 'data-flare-window-total',
                    'data-flare-window-overscan', 'data-flare-window-revision'],
            });
        }

        states.set(anchorEl, state);
        teardowns.keep(anchorEl, () => {
            state.disposed = true;
            if (state.raf) {
                cancelAnimationFrame(state.raf);
                state.raf = 0;
            }
            for (const dispose of disposers) dispose();
            resizeObserver?.disconnect();
            mutationObserver?.disconnect();
            wrapperEl.style.overflowAnchor = previousOverflowAnchor;
            states.delete(anchorEl);
        });
        schedule();
    },
    updateItemSize(anchorEl) {
        const state = states.get(anchorEl);
        if (!state) return;
        // A changed style step or density reflows the rendered items; the measure reads their heights.
        state.schedule?.();
    },
    dispose(anchorEl) {
        teardowns.drop(anchorEl);
    },
};
