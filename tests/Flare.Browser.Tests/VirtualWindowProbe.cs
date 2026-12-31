using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>Drives fast in-page scrolling and records what the virtual window did on every frame.</summary>
internal static class VirtualWindowProbe
{
    internal sealed record FlingResult(
        int Frames,
        int Uncovered,
        int WindowShifts,
        double MinScrollHeight,
        double MaxScrollHeight,
        int MaxRows,
        string[] Notes);

    private const string Script = """
        async (args) => {
            const [selector, wrapperClass, rowClass, frames, delta] = args;
            const wrapper = document.querySelector(selector + ' .' + wrapperClass);
            if (!wrapper) return null;
            const head = wrapper.querySelector('thead');
            const measure = () => {
                const body = wrapper.querySelector('table > tbody');
                const before = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]') : null;
                const rows = body ? [...body.querySelectorAll(':scope > tr.' + rowClass)] : [];
                const start = Number(before ? before.dataset.flareWindowStart : '-1');
                if (rows.length === 0) {
                    return { covers: false, start, scrollHeight: wrapper.scrollHeight, rowCount: 0 };
                }
                const rect = wrapper.getBoundingClientRect();
                const topBound = Math.max(rect.top, head ? head.getBoundingClientRect().bottom : rect.top);
                const first = rows[0].getBoundingClientRect();
                const last = rows[rows.length - 1].getBoundingClientRect();
                return {
                    covers: first.top <= topBound + 1 && last.bottom >= rect.bottom - 1,
                    start,
                    scrollHeight: wrapper.scrollHeight,
                    rowCount: rows.length,
                    gapTop: Math.round((first.top - topBound) * 10) / 10,
                    gapBottom: Math.round((rect.bottom - last.bottom) * 10) / 10,
                };
            };
            let uncovered = 0, shifts = 0, minSh = Infinity, maxSh = 0, maxRows = 0;
            let lastStart = measure().start;
            let lastSh = null;
            const notes = [];
            for (let i = 0; i < frames; i++) {
                wrapper.scrollTop += delta;
                await new Promise(resolve => requestAnimationFrame(resolve));
                const m = measure();
                if (!m.covers) uncovered++;
                if (!m.covers && notes.length < 12) {
                    notes.push(`uncovered frame ${i}: scrollTop=${wrapper.scrollTop}, start=${m.start}, rows=${m.rowCount}, gapTop=${m.gapTop}, gapBottom=${m.gapBottom}`);
                }
                if (m.rowCount > maxRows) maxRows = m.rowCount;
                if (m.start !== lastStart) { shifts++; lastStart = m.start; }
                if (lastSh !== null && Math.abs(m.scrollHeight - lastSh) > 0.5 && notes.length < 12) {
                    const body = wrapper.querySelector('table > tbody');
                    const before = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="before"]') : null;
                    const after = body ? body.querySelector(':scope > tr[data-flare-virtual-spacer="after"]') : null;
                    notes.push(`frame ${i}: sh ${lastSh}->${m.scrollHeight}, scrollTop=${wrapper.scrollTop}, start=${m.start}, before=${before ? before.getAttribute('style') : ''}, after=${after ? after.getAttribute('style') : ''}, rows=${body ? body.querySelectorAll(':scope > tr.' + rowClass).length : 0}`);
                }
                lastSh = m.scrollHeight;
                minSh = Math.min(minSh, m.scrollHeight);
                maxSh = Math.max(maxSh, m.scrollHeight);
            }
            return { frames, uncovered, shifts, minScrollHeight: minSh, maxScrollHeight: maxSh, maxRows, notes };
        }
        """;

    public static async Task<FlingResult> FlingAsync(
        IPage page,
        string selector,
        string wrapperClass,
        string rowClass,
        int frames,
        int delta)
    {
        var raw = await page.EvaluateAsync<System.Text.Json.JsonElement>(Script,
            new object[] { selector, wrapperClass, rowClass, frames, delta });
        return new FlingResult(
            raw.GetProperty("frames").GetInt32(),
            raw.GetProperty("uncovered").GetInt32(),
            raw.GetProperty("shifts").GetInt32(),
            raw.GetProperty("minScrollHeight").GetDouble(),
            raw.GetProperty("maxScrollHeight").GetDouble(),
            raw.GetProperty("maxRows").GetInt32(),
            raw.GetProperty("notes").EnumerateArray().Select(x => x.GetString() ?? "").ToArray());
    }
}
