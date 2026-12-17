import { afterEach, expect, it, vi } from 'vitest';
import { FlareClipboardFallback } from '../../src/Flare.Components/wwwroot/js/flare-components.js';

afterEach(() => vi.unstubAllGlobals());

class ClipboardItemStub {
    constructor(parts) {
        this.parts = parts;
    }
}

it('writes one item with HTML and plain-text representations', async () => {
    const write = vi.fn().mockResolvedValue();
    vi.stubGlobal('navigator', { clipboard: { write } });
    vi.stubGlobal('ClipboardItem', ClipboardItemStub);

    expect(await FlareClipboardFallback.tryCopyHtml('a\tb', '<table></table>')).toBe(true);
    expect(write).toHaveBeenCalledTimes(1);
    const [items] = write.mock.calls[0];
    const [{ parts }] = items;
    expect(items).toHaveLength(1);
    expect(Object.keys(parts)).toEqual(['text/plain', 'text/html']);
    expect(parts['text/plain']).toMatchObject({ type: 'text/plain', size: 3 });
    expect(parts['text/html']).toMatchObject({ type: 'text/html', size: 15 });
});

it('reports unsupported and denied writes for the plain-text fallback', async () => {
    const write = vi.fn().mockRejectedValue(new Error('denied'));
    vi.stubGlobal('navigator', { clipboard: { write } });
    vi.stubGlobal('ClipboardItem', undefined);
    expect(await FlareClipboardFallback.tryCopyHtml('a', '<table></table>')).toBe(false);
    expect(write).not.toHaveBeenCalled();

    vi.stubGlobal('ClipboardItem', ClipboardItemStub);
    expect(await FlareClipboardFallback.tryCopyHtml('a', '<table></table>')).toBe(false);
    expect(write).toHaveBeenCalledTimes(1);
});
