// Colour-picker canvas and eye-dropper behaviour built on the shared startDrag primitive.
import { startDrag } from './flare-drag-primitives.js';

export const flareColorPicker = (() => {
    const _state = new Map(); // canvas el -> { dotNetRef, hue, sat, l, _cleanup }

    function _drawCanvas(canvas, hue) {
        const ctx = canvas.getContext('2d');
        const w = canvas.width, h = canvas.height;
        const hueColor = `hsl(${hue},100%,50%)`;
        const gradH = ctx.createLinearGradient(0, 0, w, 0);
        gradH.addColorStop(0, '#fff');
        gradH.addColorStop(1, hueColor);
        ctx.fillStyle = gradH;
        ctx.fillRect(0, 0, w, h);
        const gradV = ctx.createLinearGradient(0, 0, 0, h);
        gradV.addColorStop(0, 'rgba(0,0,0,0)');
        gradV.addColorStop(1, '#000');
        ctx.fillStyle = gradV;
        ctx.fillRect(0, 0, w, h);
    }

    function _drawCrosshair(canvas, sat, l) {
        const ctx = canvas.getContext('2d');
        const w = canvas.width, h = canvas.height;
        const x = (sat / 100) * w;
        const y = (1 - l / 100) * h;
        ctx.save();
        ctx.beginPath();
        ctx.arc(x, y, 6, 0, Math.PI * 2);
        ctx.strokeStyle = '#fff';
        ctx.lineWidth = 2;
        ctx.stroke();
        ctx.beginPath();
        ctx.arc(x, y, 6, 0, Math.PI * 2);
        ctx.strokeStyle = 'rgba(0,0,0,0.4)';
        ctx.lineWidth = 1;
        ctx.stroke();
        ctx.restore();
    }

    function _render(canvas) {
        const s = _state.get(canvas);
        if (!s) return;
        _drawCanvas(canvas, s.hue);
        _drawCrosshair(canvas, s.sat, s.l);
    }

    // Pointer events carry clientX/clientY directly (mouse, pen and touch), so no touch branching.
    function _pickFromEvent(canvas, e) {
        const rect = canvas.getBoundingClientRect();
        const x = Math.max(0, Math.min(e.clientX - rect.left, rect.width));
        const y = Math.max(0, Math.min(e.clientY - rect.top, rect.height));
        return { sat: (x / rect.width) * 100, l: (1 - y / rect.height) * 100 };
    }

    return {
        init(canvas, dotNetRef, hue, sat, l) {
            if (!canvas) return;
            const existing = _state.get(canvas);
            if (existing) {
                existing.dotNetRef = dotNetRef;
                existing.hue = hue;
                existing.sat = sat;
                existing.l = l;
                _render(canvas);
                return;
            }

            const state = { dotNetRef, hue, sat, l };
            _state.set(canvas, state);

            function pick(e) {
                const { sat: ns, l: nl } = _pickFromEvent(canvas, e);
                state.sat = ns; state.l = nl;
                _render(canvas);
                dotNetRef.invokeMethodAsync('OnCanvasPick', ns, nl).catch(() => { });
            }

            state._cleanup = startDrag(canvas, { onStart: pick, onMove: (dx, dy, e) => pick(e) });
            _render(canvas);
        },

        setHue(canvas, hue) {
            const s = _state.get(canvas);
            if (!s) return;
            s.hue = hue;
            _render(canvas);
        },

        setSatL(canvas, sat, l) {
            const s = _state.get(canvas);
            if (!s) return;
            s.sat = sat; s.l = l;
            _render(canvas);
        },

        destroy(canvas) {
            const s = _state.get(canvas);
            if (s) { s._cleanup?.(); _state.delete(canvas); }
        }
    };
})();
