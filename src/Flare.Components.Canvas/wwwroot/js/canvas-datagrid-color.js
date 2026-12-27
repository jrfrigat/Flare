// Canvas color helpers shared by the drawing and icon modules: computed CSS colors are resolved to
// rgba() by painting one pixel on an offscreen canvas and reading it back, so oklch(), color-mix()
// and color(srgb ...) values the theme emits all work on the 2D context.

let colorCanvas = null;
let colorCtx = null;
const colorCache = new Map();

// Turns any computed CSS color (rgb, oklch, color-mix output, color(srgb ...)) into an rgba()
// string the 2D context accepts, by painting one pixel and reading it back.
export function resolveColor(css) {
    if (!css) return 'rgba(0, 0, 0, 0)';
    const cached = colorCache.get(css);
    if (cached) return cached;
    if (typeof document === 'undefined') return css;
    if (!colorCtx) {
        colorCanvas = document.createElement('canvas');
        colorCanvas.width = 1;
        colorCanvas.height = 1;
        colorCtx = colorCanvas.getContext('2d', { willReadFrequently: true });
    }
    colorCtx.clearRect(0, 0, 1, 1);
    colorCtx.fillStyle = 'rgba(0, 0, 0, 0)';
    colorCtx.fillStyle = css;
    colorCtx.fillRect(0, 0, 1, 1);
    const data = colorCtx.getImageData(0, 0, 1, 1).data;
    const rgba = 'rgba(' + data[0] + ', ' + data[1] + ', ' + data[2] + ', ' + (data[3] / 255) + ')';
    if (colorCache.size > 4096) colorCache.clear();
    colorCache.set(css, rgba);
    return rgba;
}

export function isOpaque(css) {
    const resolved = resolveColor(css);
    const match = /rgba\([^)]*,\s*([0-9.]+)\)$/.exec(resolved);
    return match ? parseFloat(match[1]) > 0 : resolved !== 'rgba(0, 0, 0, 0)';
}

export function fill(ctx, css, x, y, w, h) {
    if (w <= 0 || h <= 0) return;
    ctx.fillStyle = resolveColor(css);
    ctx.fillRect(x, y, w, h);
}
