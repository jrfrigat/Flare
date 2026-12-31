// Masked pickers read the caret after a server round trip to decide where the mask left it. By then
// an older render may have rewritten the control or the user may have typed again, so the live
// selection no longer describes the input event being handled. Record each input event's text and
// selection synchronously, at the event itself, for flareField.selection to use when it still matches.
if (!globalThis.__flareInputSelections) {
    globalThis.__flareInputSelections = true;
    const selections = new WeakMap();
    document.addEventListener('input', e => {
        const el = e.target;
        if (!el || typeof el.selectionStart !== 'number') return;
        selections.set(el, { value: el.value, start: el.selectionStart, end: el.selectionEnd });
    }, true);
    globalThis.__flareLastInputSelection = el => selections.get(el) || null;
}
