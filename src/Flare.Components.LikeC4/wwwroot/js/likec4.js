const viewers = new WeakMap();

const wheelStep = 100;
const zoomStep = 1.15;
const minZoom = 0.05;
const maxZoom = 3;
const fitMargin = 16;

function readThresholds(root) {
    return (root.dataset.flc4ZoomThresholds || "")
        .split(",")
        .map(part => Number.parseFloat(part))
        .filter(value => Number.isFinite(value) && value >= 0);
}

// The viewport stays mounted for the lifetime of the viewer; the scene is re-rendered with the model,
// so it is looked up on demand instead of being cached at attach time.
function findScene(view) {
    return view.root.querySelector("[data-flc4-scene]");
}

function scenePoint(view, clientX, clientY) {
    const scene = findScene(view);
    if (!scene || !(view.zoom > 0)) {
        return null;
    }

    const rect = scene.getBoundingClientRect();
    if (!(rect.width > 0) || !(rect.height > 0)) {
        return null;
    }

    return [(clientX - rect.left) / view.zoom, (clientY - rect.top) / view.zoom];
}

export function attach(root, dotNetReference) {
    detachRoot(root);
    const viewport = root.querySelector("[data-flc4-viewport]");
    if (!viewport) {
        return null;
    }

    const controller = new AbortController();
    const options = { signal: controller.signal };
    const view = {
        root,
        viewport,
        controller,
        dotNetReference,
        thresholds: readThresholds(root),
        zoom: 1,
        left: viewport.scrollLeft,
        top: viewport.scrollTop,
        writing: false,
        wheelDelta: 0,
        pointers: new Map(),
        pinch: null,
        drag: null,
        press: null
    };
    viewers.set(root, view);
    viewport.dataset.flc4Ready = "";
    writeZoom(view, 1);

    viewport.addEventListener("scroll", () => {
        if (view.writing) {
            return;
        }

        view.left = viewport.scrollLeft;
        view.top = viewport.scrollTop;
    }, options);

    viewport.addEventListener("pointerdown", event => {
        if (event.pointerType !== "mouse" || event.button === 0) {
            view.press = scenePoint(view, event.clientX, event.clientY);
        }

        if (!event.isPrimary && view.pointers.size >= 2) {
            return;
        }

        view.pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
        if (view.pointers.size === 2) {
            startPinch(view);
            return;
        }

        if (event.button !== 0 || event.target.closest("button, a, input, select, [role='button'], [data-flc4-edge]")) {
            return;
        }

        view.drag = {
            id: event.pointerId,
            x: event.clientX,
            y: event.clientY,
            left: view.left,
            top: view.top
        };
        try {
            viewport.setPointerCapture(event.pointerId);
        } catch {
        }
        viewport.dataset.flc4Panning = "";
    }, options);

    viewport.addEventListener("pointermove", event => {
        if (view.pointers.has(event.pointerId)) {
            view.pointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
        }

        if (view.pinch && view.pointers.size >= 2) {
            updatePinch(view);
            return;
        }

        const drag = view.drag;
        if (drag && drag.id === event.pointerId) {
            writeScroll(view,
                drag.left + drag.x - event.clientX,
                drag.top + drag.y - event.clientY);
        }
    }, options);

    const endPointer = event => {
        view.pointers.delete(event.pointerId);
        if (view.pointers.size < 2) {
            view.pinch = null;
        }

        if (view.drag?.id === event.pointerId) {
            view.drag = null;
            delete viewport.dataset.flc4Panning;
        }
    };
    viewport.addEventListener("pointerup", endPointer, options);
    viewport.addEventListener("pointercancel", endPointer, options);
    viewport.addEventListener("lostpointercapture", endPointer, options);

    viewport.addEventListener("wheel", event => {
        event.preventDefault();
        const unit = event.deltaMode === 1 ? 16 : event.deltaMode === 2 ? 100 : 1;
        const delta = -event.deltaY * unit;
        if (view.wheelDelta !== 0 && Math.sign(delta) !== Math.sign(view.wheelDelta)) {
            view.wheelDelta = 0;
        }

        view.wheelDelta += delta;
        const rawSteps = Math.trunc(view.wheelDelta / wheelStep);
        if (rawSteps === 0) {
            return;
        }

        view.wheelDelta -= rawSteps * wheelStep;
        const steps = Math.sign(rawSteps) * Math.min(3, Math.abs(rawSteps));
        const bounds = viewport.getBoundingClientRect();
        setZoom(view, view.zoom * zoomStep ** steps,
            event.clientX - bounds.left, event.clientY - bounds.top);
    }, { ...options, passive: false });

    return {
        fit: () => fitRoot(root),
        stepZoom: direction => stepZoomRoot(root, direction),
        reveal: elementId => revealInRoot(root, elementId),
        focus: elementId => focusInRoot(root, elementId),
        setBand: targetZoom => setBandInRoot(root, targetZoom),
        dragDelta: (clientX, clientY) => dragDeltaInRoot(root, clientX, clientY),
        dispose: () => detachRoot(root)
    };
}

export function detachRoot(root) {
    const view = viewers.get(root);
    if (!view) {
        return;
    }

    view.controller.abort();
    viewers.delete(root);
}

export function fitRoot(root) {
    const view = viewers.get(root);
    const scene = view && findScene(view);
    if (!view || !scene || !scene.offsetWidth || !scene.offsetHeight) {
        return;
    }

    const fitZoom = Math.min(
        1,
        Math.max(minZoom, (view.viewport.clientWidth - fitMargin) / scene.offsetWidth),
        Math.max(minZoom, (view.viewport.clientHeight - fitMargin) / scene.offsetHeight));
    setZoom(view, fitZoom, 0, 0, false);
    const left = Math.max(0, (scene.offsetWidth * view.zoom - view.viewport.clientWidth) / 2);
    const top = Math.max(0, (scene.offsetHeight * view.zoom - view.viewport.clientHeight) / 2);
    writeScroll(view, left, top);
    notifyZoom(view);
}

export function stepZoomRoot(root, direction) {
    const view = viewers.get(root);
    if (!view) {
        return;
    }

    setZoom(view, view.zoom * 1.25 ** direction,
        view.viewport.clientWidth / 2, view.viewport.clientHeight / 2);
}

export function setBandInRoot(root, targetZoom) {
    const view = viewers.get(root);
    const scene = view && findScene(view);
    if (!view || !scene) {
        return;
    }

    const centerX = view.viewport.clientWidth / 2;
    const centerY = view.viewport.clientHeight / 2;
    if (!(targetZoom > 0)) {
        const fit = Math.min(
            (view.viewport.clientWidth - fitMargin) / Math.max(1, scene.offsetWidth),
            (view.viewport.clientHeight - fitMargin) / Math.max(1, scene.offsetHeight));
        const cap = view.thresholds.length > 1 && view.thresholds[1] > 0
            ? view.thresholds[1] * 0.85
            : 0.45;
        setZoom(view, Math.max(minZoom, Math.min(1, cap, fit)), centerX, centerY);
        return;
    }

    setZoom(view, targetZoom, centerX, centerY);
}

function dragDeltaInRoot(root, clientX, clientY) {
    const view = viewers.get(root);
    if (!view || !view.press) {
        return null;
    }

    const end = scenePoint(view, clientX, clientY);
    if (!end) {
        return null;
    }

    const start = view.press;
    view.press = null;
    return [end[0] - start[0], end[1] - start[1]];
}

export function focusInRoot(root, elementId) {
    const view = viewers.get(root);
    if (!view || !elementId) {
        return;
    }

    const node = findNode(view, elementId);
    if (!node) {
        return;
    }

    const target = Math.min(1.6, Math.max(view.zoom, 1.1));
    setZoom(view, target, view.viewport.clientWidth / 2, view.viewport.clientHeight / 2, false);
    const centerX = (node.offsetLeft + node.offsetWidth / 2) * view.zoom;
    const centerY = (node.offsetTop + node.offsetHeight / 2) * view.zoom;
    writeScroll(view,
        centerX - view.viewport.clientWidth / 2,
        centerY - view.viewport.clientHeight / 2);
    notifyZoom(view);
}

export function revealInRoot(root, elementId) {
    const view = viewers.get(root);
    if (!view || !elementId) {
        return;
    }

    const node = findNode(view, elementId);
    if (!node) {
        return;
    }

    const width = Math.max(1, node.offsetWidth) * view.zoom;
    const height = Math.max(1, node.offsetHeight) * view.zoom;
    const nodeLeft = node.offsetLeft * view.zoom;
    const nodeTop = node.offsetTop * view.zoom;
    const margin = 32;
    const visibleLeft = view.viewport.scrollLeft + margin;
    const visibleTop = view.viewport.scrollTop + margin;
    const visibleRight = view.viewport.scrollLeft + view.viewport.clientWidth - margin;
    const visibleBottom = view.viewport.scrollTop + view.viewport.clientHeight - margin;
    let left = view.viewport.scrollLeft;
    let top = view.viewport.scrollTop;
    if (nodeLeft < visibleLeft || nodeLeft + width > visibleRight) {
        left = nodeLeft + width / 2 - view.viewport.clientWidth / 2;
    }

    if (nodeTop < visibleTop || nodeTop + height > visibleBottom) {
        top = nodeTop + height / 2 - view.viewport.clientHeight / 2;
    }

    if (left !== view.viewport.scrollLeft || top !== view.viewport.scrollTop) {
        writeScroll(view, left, top);
    }
}

function findNode(view, elementId) {
    const scene = findScene(view);
    if (!scene) {
        return null;
    }

    const nodes = scene.querySelectorAll("[data-flc4-node]");
    for (const node of nodes) {
        if (node.dataset.flc4Node === elementId) {
            return node;
        }
    }

    return null;
}

function startPinch(view) {
    const points = Array.from(view.pointers.values());
    if (points.length < 2) {
        return;
    }

    view.drag = null;
    delete view.viewport.dataset.flc4Panning;
    const bounds = view.viewport.getBoundingClientRect();
    view.pinch = {
        distance: distance(points[0], points[1]),
        centerX: (points[0].x + points[1].x) / 2 - bounds.left,
        centerY: (points[0].y + points[1].y) / 2 - bounds.top
    };
}

function updatePinch(view) {
    const points = Array.from(view.pointers.values());
    if (points.length < 2 || !view.pinch) {
        return;
    }

    const nextDistance = distance(points[0], points[1]);
    if (nextDistance <= 0 || view.pinch.distance <= 0) {
        return;
    }

    const bounds = view.viewport.getBoundingClientRect();
    const centerX = (points[0].x + points[1].x) / 2 - bounds.left;
    const centerY = (points[0].y + points[1].y) / 2 - bounds.top;
    const ratio = nextDistance / view.pinch.distance;
    setZoom(view, view.zoom * ratio, centerX, centerY);
    view.pinch.distance = nextDistance;
    view.pinch.centerX = centerX;
    view.pinch.centerY = centerY;
}

function distance(a, b) {
    return Math.hypot(a.x - b.x, a.y - b.y);
}

function writeScroll(view, left, top) {
    const scene = findScene(view);
    if (!scene) {
        return;
    }

    const { viewport } = view;
    const maxLeft = Math.max(0, scene.offsetWidth * view.zoom - viewport.clientWidth);
    const maxTop = Math.max(0, scene.offsetHeight * view.zoom - viewport.clientHeight);
    view.left = Math.min(maxLeft, Math.max(0, left));
    view.top = Math.min(maxTop, Math.max(0, top));
    view.writing = true;
    viewport.scrollLeft = view.left;
    viewport.scrollTop = view.top;
    requestAnimationFrame(() => { view.writing = false; });
}

function setZoom(view, value, x, y, notify = true) {
    const next = Math.min(maxZoom, Math.max(minZoom, value));
    if (Math.abs(next - view.zoom) < 0.0001) {
        return;
    }

    const ratio = next / view.zoom;
    const left = (view.left + x) * ratio - x;
    const top = (view.top + y) * ratio - y;
    view.zoom = next;
    writeZoom(view, next);
    writeScroll(view, left, top);
    if (notify) {
        notifyZoom(view);
    }
}

function writeZoom(view, value) {
    view.zoom = value;
    view.root.style.setProperty("--_likec4-zoom", value);
}

function notifyZoom(view) {
    view.dotNetReference?.invokeMethodAsync("OnZoomChanged", view.zoom).catch(() => {});
}
