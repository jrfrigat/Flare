// Geometry and anchor helpers for the scroll-driven virtual window.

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

export function resolveParts(anchorEl, anchorIsSpacer) {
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

export function rowGapOf(contentEl) {
    const gap = getComputedStyle(contentEl).rowGap;
    const value = parseFloat(gap);
    return Number.isFinite(value) && value > 0 ? value : 0;
}


// Read the spacer height from the authored style attribute: CSSOM rounds large pixel values
// to six significant digits, which would not match what was sent to .NET.
export function readSpacerHeight(el) {
    const attr = el.getAttribute('style') || '';
    const match = /height:\s*(-?[0-9.]+)px/.exec(attr);
    if (match) return parseFloat(match[1]);
    return parseFloat(el.style.height) || 0;
}

export function captureAnchor(rows, domStart, container) {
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
}

// Time from a geometry request to its applied DOM is what the guard has to cover: while a
// render is in flight the scroll keeps moving, so newer frames must already sit in the window.
export function recordLatency(state, now) {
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
}

// Restores the anchor as soon as the DOM mutation lands, before the frame is painted.
export function applyAnchorIfApplied(state) {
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
    recordLatency(state, performance.now());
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
}
