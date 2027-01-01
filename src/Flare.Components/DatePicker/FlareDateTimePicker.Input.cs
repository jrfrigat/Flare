using System.Globalization;
using System.Linq.Expressions;
using Flare.Components.Resources;
using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components;

// Focus, input, validation and commit handlers for FlareDateTimePicker.
public partial class FlareDateTimePicker
{
    private bool _inlineLoaded;
    private DateTimeOffset? _inlineSynced;

    private void HandleFocus()
    {
        _focused = true;
        // Edit in numeric form; a custom parser edits the text as it is shown.
        if (Value.HasValue && _digitEditing) _text = CalendarMath.FormatSafe(Value.Value, _editPattern, _culture);
    }

    private async Task HandleInput(ChangeEventArgs e)
    {
        if (Disabled || ReadOnly || !AllowInput) return;
        var raw = e.Value?.ToString() ?? string.Empty;
        var generation = ++_editGeneration;
        // A custom parser or a calendar written in letters reads free text: no mask, and the text is judged on
        // change (blur or Enter).
        if (!_digitEditing) { _text = raw; return; }
        var caretDigits = await MaskedCaret.DigitsBeforeAsync(ElementJs, _inputEl, raw);
        if (generation != _editGeneration || Disabled || ReadOnly || !AllowInput) return;
        _text = MaskDateTime(raw);
        if (caretDigits >= 0)
        {
            _pendingCaret = MaskedInput.CaretAfterDigit(_text, caretDigits);
            _pendingCaretRaw = raw;
        }
        if (_text.Length == _editLength && TryParse(_text, out var dt) && IsAllowed(dt))
            await CommitValue(dt);
    }

    private async Task HandleTextChange(ChangeEventArgs e)
    {
        if (Disabled || ReadOnly || !AllowInput) return;
        _editGeneration++;
        var raw = e.Value?.ToString()?.Trim() ?? string.Empty;
        _text = raw;
        if (string.IsNullOrEmpty(raw)) { await CommitValue(null); return; }
        if (TryParse(raw, out var dt) && IsAllowed(dt))
            await CommitValue(dt);
    }

    private void HandleBlur()
    {
        _focused = false;
        _editGeneration++;
        _text = FormattedValue;
    }

    private bool InRange(DateTimeOffset dt) =>
        (!Min.HasValue || dt >= Min.Value) && (!Max.HasValue || dt <= Max.Value);

    // A value may be committed - typed or confirmed - only inside [Min; Max] and on a day IsDateDisabled allows.
    private bool IsAllowed(DateTimeOffset dt) =>
        InRange(dt) && !(IsDateDisabled?.Invoke(DateOnly.FromDateTime(dt.DateTime)) ?? false);

    // A day is unselectable only when every moment of it lies outside [Min; Max]; a boundary day stays
    // selectable so the time part can decide. The day is taken in the offset the picked value will
    // have, not in the bound's own one, and compared in UTC ticks so the 0001/9999 edges cannot throw.
    private bool IsDayDisabled(DateOnly d)
    {
        if (IsDateDisabled?.Invoke(d) ?? false) return true;
        if (!Min.HasValue && !Max.HasValue) return false;
        var startUtc = d.DayNumber * TimeSpan.TicksPerDay - OffsetFor(d.ToDateTime(TimeOnly.MinValue)).Ticks;
        var endUtc = startUtc + TimeSpan.TicksPerDay - 1;
        return (Min.HasValue && endUtc < Min.Value.UtcTicks) || (Max.HasValue && startUtc > Max.Value.UtcTicks);
    }

    private async Task CommitValue(DateTimeOffset? dt)
    {
        if (Disabled || ReadOnly) return;
        if (dt.HasValue)
        {
            _selectedDate = DateOnly.FromDateTime(dt.Value.DateTime);
            _hour = dt.Value.Hour;
            _minute = dt.Value.Minute;
            _second = dt.Value.Second;
            _viewDate = _selectedDate.Value;
            // The roving cursor outranks the selection in FocusedCursor. A day clicked earlier in this
            // session stayed there after a typed value was committed, so the next ArrowDown from the
            // field focused the old day; the accepted value is the cursor now.
            _focusedDate = _selectedDate;
        }
        else
        {
            _selectedDate = null;
            _focusedDate = null;
        }
        _syncedValue = dt;
        _inlineSynced = dt;
        await ValueChanged.InvokeAsync(dt);
        NotifyFieldChanged();
    }
}
