using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Theming;
using Flare.Components.Resources;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Icons;
using System.Globalization;

namespace Flare.Components;

// Code-behind for FlareNumericField: parsing, step/clamp logic, keyboard handling and value binding.
/// <summary>Numeric input field with stepping, clamping and formatting.</summary>
public partial class FlareNumericField<TValue>
{
    /// <summary>Current numeric value of the field.</summary>
    [Parameter] public TValue? Value { get; set; }
    /// <summary>Callback invoked when the numeric value changes.</summary>
    [Parameter] public EventCallback<TValue?> ValueChanged { get; set; }
    /// <summary>Minimum allowed value.</summary>
    [Parameter] public double? Min { get; set; }
    /// <summary>Maximum allowed value.</summary>
    [Parameter] public double? Max { get; set; }
    /// <summary>Increment step used by the number input.</summary>
    [Parameter] public double? Step { get; set; }
    /// <summary>
    /// Display format applied while the field is not focused: standard .NET numeric format
    /// (e.g. "N0" group separators, "C2" currency, "P0" percent). Setting this switches the
    /// control to a text field that shows the formatted value when blurred and a plain editable
    /// number while focused (focus-swap), so separators/currency symbols do not block typing.
    /// </summary>
    [Parameter] public string? Format { get; set; }
    /// <summary>Culture used to render and parse <see cref="Format"/>. Defaults to the current UI culture.</summary>
    [Parameter] public CultureInfo? Culture { get; set; }
    /// <summary>Non-editable text rendered before the input (e.g. currency symbol).</summary>
    [Parameter] public string? Prefix { get; set; }
    /// <summary>Non-editable text rendered after the input (e.g. unit label).</summary>
    [Parameter] public string? Suffix { get; set; }
    /// <summary>Shows up/down stepper buttons that increment/decrement by <see cref="Step"/> (default 1).</summary>
    [Parameter] public bool ShowStepper { get; set; }
    /// <summary>When true, the value updates on every keystroke (oninput) rather than only on change/blur.</summary>
    [Parameter] public bool Immediate { get; set; }
    /// <summary>Debounce in milliseconds for <see cref="Immediate"/> updates. 0 = no debounce.</summary>
    [Parameter] public int DebounceInterval { get; set; }
    /// <summary>Expression used to bind and validate the field.</summary>
    [Parameter] public Expression<Func<TValue>>? For { get; set; }
    /// <summary>Shows a clear (x) button inside the field when it has a value.</summary>
    [Parameter] public bool Clearable { get; set; }
    /// <summary>Selects the whole value when the field gains focus (so the next keystroke replaces it).</summary>
    [Parameter] public bool SelectAllOnFocus { get; set; }
    /// <summary>Invoked when the input gains focus.</summary>
    [Parameter] public EventCallback<FocusEventArgs> OnFocus { get; set; }
    /// <summary>Invoked when the input loses focus.</summary>
    [Parameter] public EventCallback<FocusEventArgs> OnBlur { get; set; }
    /// <summary>Invoked on keydown in the input, after the built-in ArrowUp/ArrowDown stepping (e.g. to submit the form on Enter).</summary>
    [Parameter] public EventCallback<KeyboardEventArgs> OnKeyDown { get; set; }
    /// <summary>Invoked on keyup in the input.</summary>
    [Parameter] public EventCallback<KeyboardEventArgs> OnKeyUp { get; set; }
    /// <summary>Invoked when the clear (x) button is clicked, after the value has been reset.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClearButtonClick { get; set; }

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Input.Root;

    // The input's DOM id as the label must reference it. InputAttributes is splatted onto the control
    // last, so a consumer-supplied id wins there; the label's for has to resolve to the same value.
    /// <inheritdoc />
    protected override string EffectiveControlId => FieldInputAttributes.Id(InputAttributes, ControlId);

    private ElementReference _inputEl;
    private bool _hasValue => Value is not null;

    /// <inheritdoc />
    protected override ValueTask FocusCoreAsync() => _inputEl.FocusAsync();
    /// <summary>Selects (highlights) all the text in the field.</summary>
    public ValueTask SelectAsync() => ElementJs.SelectAsync(_inputEl);
    /// <summary>Removes keyboard focus from the field.</summary>
    public ValueTask BlurAsync() => ElementJs.BlurAsync(_inputEl);
    /// <summary>Increases the value by <see cref="Step"/> (default 1), clamped to <see cref="Min"/>/<see cref="Max"/>.</summary>
    public Task Increment() => StepBy(Step ?? 1);
    /// <summary>Decreases the value by <see cref="Step"/> (default 1), clamped to <see cref="Min"/>/<see cref="Max"/>.</summary>
    public Task Decrement() => StepBy(-(Step ?? 1));

    private int _debounceGeneration;

    private void CancelPendingDebounce()
    {
        _debounceGeneration++;
        _debounceCts.Cancel();
    }

    private async Task HandleClear(MouseEventArgs e)
    {
        CancelPendingDebounce();
        await ValueChanged.InvokeAsync(default);
        if (_useTextMode) _text = string.Empty;
        NotifyFieldChanged();
        await OnClearButtonClick.InvokeAsync(e);
    }

    // The control/helper/error ids, the computed aria-describedby and the displayed error text are all
    // provided by FlareFieldBase (ControlId/HelperId/ErrorId/SupportDescribedBy/DisplayedErrorText).
    // EditContext subscription, the bound FieldIdentifier and the validation lookup are provided by
    // FlareFieldBase; here we only feed it the For accessor and surface the resolved error.
    private bool _typoStyleBuilt;
    private TypographyScale? _typoStyleTypo;
    private string? _typoStyleCache;
    private string? _typoStyle
    {
        get
        {
            if (_typoStyleBuilt && Nullable.Equals(_typoStyleTypo, Typo)) return _typoStyleCache;
            _typoStyleBuilt = true;
            _typoStyleTypo = Typo;
            _typoStyleCache = Typo is { } t ? FlareTypography.FontStyle(t) : null;
            return _typoStyleCache;
        }
    }
    private string? _minStrCache;
    private string? _maxStrCache;
    private string? _stepStrCache;
    private EventCallback<MouseEventArgs>? _stepUpEvent;
    private EventCallback<MouseEventArgs>? _stepDownEvent;
    private EventCallback<MouseEventArgs> _stepUpEventCache => _stepUpEvent ??= EventCallback.Factory.Create<MouseEventArgs>(this, HandleStepUp);
    private EventCallback<MouseEventArgs> _stepDownEventCache => _stepDownEvent ??= EventCallback.Factory.Create<MouseEventArgs>(this, HandleStepDown);

    private Task HandleStepUp(MouseEventArgs _) => StepBy(Step ?? 1);
    private Task HandleStepDown(MouseEventArgs _) => StepBy(-(Step ?? 1));

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        UpdateFieldIdentifier(For);
        _minStrCache = Min?.ToString(CultureInfo.InvariantCulture);
        _maxStrCache = Max?.ToString(CultureInfo.InvariantCulture);
        _stepStrCache = Step?.ToString(CultureInfo.InvariantCulture);
        // A pending debounced commit belongs to the value the field was editing. Once the external
        // value changes, or the field becomes non-editable, that commit would resurrect stale text.
        var valueChanged = !_hasLastValue || !EqualityComparer<TValue?>.Default.Equals(_lastValue, Value);
        _hasLastValue = true;
        _lastValue = Value;
        if (valueChanged || Disabled || ReadOnly) CancelPendingDebounce();
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _debounceCts.Dispose();
        await base.DisposeAsync();
    }

    // Format set -> focus-swap text mode (separators/currency/percent cannot live in type=number).
    private bool _useTextMode => !string.IsNullOrEmpty(Format);

    // The on-screen keyboard, chosen from the TYPE the field is bound to rather than from the input's
    // html type. `type="number"` raises a numeric keypad on its own, but not the same one everywhere -
    // on Android it is `inputmode` that decides whether the decimal separator is on it at all, and a
    // decimal field that cannot type a separator is unusable in every locale that has one. An integral
    // field gets `numeric` for the same reason in reverse: a separator it cannot accept is a key that
    // only produces an error.
    private string _inputMode => NumericFieldConversion<TValue>.IsIntegral ? "numeric" : "decimal";
    private bool _focused;
    private string _text = string.Empty;
    private TValue? _lastValue;
    private bool _hasLastValue;
    private CultureInfo _fmtCulture => Culture ?? FormattingCulture;

    // What the input element shows. Number mode: raw invariant value. Text mode: the live edit
    // buffer while focused, the formatted value when blurred.
    private string? _inputDisplay => _useTextMode
        ? (_focused ? _text : _formattedDisplay)
        : _rawInvariantDisplay;

    private bool _rawDisplayBuilt;
    private TValue? _rawDisplayValue;
    private string? _rawDisplayText;
    private string? _rawInvariantDisplay
    {
        get
        {
            if (_rawDisplayBuilt && EqualityComparer<TValue?>.Default.Equals(_rawDisplayValue, Value))
                return _rawDisplayText;
            _rawDisplayBuilt = true;
            _rawDisplayValue = Value;
            _rawDisplayText = Value is null ? null : Convert.ToString(Value, CultureInfo.InvariantCulture);
            return _rawDisplayText;
        }
    }

    private bool _formattedBuilt;
    private TValue? _formattedValue;
    private string? _formattedFormat;
    private CultureInfo? _formattedCulture;
    private string? _formattedCache;
    // Blurred display: Value rendered with Format in the chosen culture.
    private string? _formattedDisplay
    {
        get
        {
            var culture = _fmtCulture;
            if (_formattedBuilt && EqualityComparer<TValue?>.Default.Equals(_formattedValue, Value)
                && string.Equals(_formattedFormat, Format, StringComparison.Ordinal)
                && Equals(_formattedCulture, culture))
                return _formattedCache;
            _formattedBuilt = true;
            _formattedValue = Value;
            _formattedFormat = Format;
            _formattedCulture = culture;
            if (Value is null) return _formattedCache = null;
            try { return _formattedCache = ((IFormattable)Value).ToString(Format, culture); }
            catch { return _formattedCache = Convert.ToString(Value, culture); }
        }
    }

    // Focused (editable) display: plain number in the culture, no group separators/symbols.
    private string _rawEditable => Value is null ? string.Empty : (Convert.ToString(Value, _fmtCulture) ?? string.Empty);

    private string? _minStr => _minStrCache;
    private string? _maxStr => _maxStrCache;
    private string? _stepStr => _stepStrCache;

    private async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (!ReadOnly && !Disabled && _useTextMode)
        {
            if (e.Key == "ArrowUp") await StepBy(Step ?? 1);
            else if (e.Key == "ArrowDown") await StepBy(-(Step ?? 1));
        }
        await OnKeyDown.InvokeAsync(e);
    }

    private async Task StepBy(double delta)
    {
        if (ReadOnly || Disabled) return;
        CancelPendingDebounce();

        // decimal and the integral types must not go through double: a long above 2^53 or a decimal
        // with more than ~15 significant digits is changed by the conversion, not by the step.
        if (NumericFieldConversion<TValue>.IsDecimalBacked)
        {
            decimal current = 0m;
            if (Value is not null)
            {
                try { current = Convert.ToDecimal(Value, CultureInfo.InvariantCulture); }
                catch { }
            }

            decimal next;
            try { next = current + (decimal)delta; }
            catch { return; }

            if (Min.HasValue) { try { next = Math.Max(next, (decimal)Min.Value); } catch { } }
            if (Max.HasValue) { try { next = Math.Min(next, (decimal)Max.Value); } catch { } }
            if (!NumericFieldConversion<TValue>.TryConvertDecimal(next, out var convertedValue)) return;

            // Keep the editable buffer in sync so a focused text-mode field reflects the step.
            if (_useTextMode && _focused)
                _text = convertedValue is IFormattable formattable
                    ? formattable.ToString(null, _fmtCulture)
                    : next.ToString(_fmtCulture);

            await ValueChanged.InvokeAsync(convertedValue);
            NotifyFieldChanged();
            return;
        }

        double currentDouble = 0;
        if (Value is not null)
        {
            try { currentDouble = Convert.ToDouble(Value, CultureInfo.InvariantCulture); }
            catch { }
        }

        double nextDouble = currentDouble + delta;
        if (Min.HasValue && nextDouble < Min.Value) nextDouble = Min.Value;
        if (Max.HasValue && nextDouble > Max.Value) nextDouble = Max.Value;

        var converted = NumericFieldConversion<TValue>.ConvertFloating(nextDouble);

        if (_useTextMode && _focused)
            _text = nextDouble.ToString(_fmtCulture);

        await ValueChanged.InvokeAsync(converted);

        NotifyFieldChanged();
    }

    private readonly CancelScope _debounceCts = new();
    private readonly Dictionary<string, object> _eventAttributes = new(6);
    private Dictionary<string, object>? _combinedAttributes;
    private object? _changeEvent;
    private object? _inputEvent;
    private object? _focusEvent;
    private object? _blurEvent;
    private object? _keyDownEvent;

    // Listeners that have nothing to do are omitted from the render tree, so a plain number field does
    // not round-trip on every keystroke, focus or blur. The internal callbacks are cached because the
    // framework otherwise recreates their delegates on every render.
    private IReadOnlyDictionary<string, object> AttributesForRender
    {
        get
        {
            _changeEvent ??= EventCallback.Factory.Create<ChangeEventArgs>(this, HandleChange);
            _eventAttributes["onchange"] = _changeEvent;
            if (Immediate || _useTextMode)
            {
                _inputEvent ??= EventCallback.Factory.Create<ChangeEventArgs>(this, HandleInput);
                _eventAttributes["oninput"] = _inputEvent;
            }
            else
            {
                _eventAttributes.Remove("oninput");
            }
            if (_useTextMode || SelectAllOnFocus || OnFocus.HasDelegate)
            {
                _focusEvent ??= EventCallback.Factory.Create<FocusEventArgs>(this, HandleFocus);
                _eventAttributes["onfocus"] = _focusEvent;
            }
            else
            {
                _eventAttributes.Remove("onfocus");
            }
            if (_useTextMode || OnBlur.HasDelegate)
            {
                _blurEvent ??= EventCallback.Factory.Create<FocusEventArgs>(this, HandleBlur);
                _eventAttributes["onblur"] = _blurEvent;
            }
            else
            {
                _eventAttributes.Remove("onblur");
            }
            if (_useTextMode || OnKeyDown.HasDelegate)
            {
                _keyDownEvent ??= EventCallback.Factory.Create<KeyboardEventArgs>(this, HandleKeyDown);
                _eventAttributes["onkeydown"] = _keyDownEvent;
            }
            else
            {
                _eventAttributes.Remove("onkeydown");
            }
            SetEvent("onkeyup", OnKeyUp);
            if (InputAttributes is not { Count: > 0 } extra) return _eventAttributes;
            var combined = _combinedAttributes ??= new Dictionary<string, object>(_eventAttributes.Count + extra.Count);
            combined.Clear();
            foreach (var entry in _eventAttributes) combined[entry.Key] = entry.Value;
            foreach (var entry in extra) combined[entry.Key] = entry.Value;
            return combined;
        }
    }

    private void SetEvent<T>(string name, EventCallback<T> callback)
    {
        if (callback.HasDelegate) _eventAttributes[name] = callback;
        else _eventAttributes.Remove(name);
    }

    private async Task HandleFocus(FocusEventArgs e)
    {
        if (_useTextMode)
        {
            _focused = true;
            _text = _rawEditable; // swap to the plain editable form
        }
        if (SelectAllOnFocus)
        {
            try { await ElementJs.SelectAsync(_inputEl); } catch { /* best-effort */ }
        }
        await OnFocus.InvokeAsync(e);
    }

    private async Task HandleBlur(FocusEventArgs e)
    {
        if (_useTextMode)
        {
            _focused = false;
            await InvokeAsync(StateHasChanged); // re-render the formatted display
        }
        await OnBlur.InvokeAsync(e);
    }

    // change fires on blur/commit -> always clamp to Min/Max.
    private Task HandleChange(ChangeEventArgs e)
    {
        var raw = e.Value?.ToString();
        if (_useTextMode) _text = raw ?? string.Empty;
        // Commit the clamped value now; a debounced unclamped commit from the last keystroke must not
        // land afterwards and put the out-of-range value back.
        CancelPendingDebounce();
        return Commit(raw, clamp: true);
    }

    private async Task HandleInput(ChangeEventArgs e)
    {
        var raw = e.Value?.ToString();
        if (_useTextMode) _text = raw ?? string.Empty;
        if (!Immediate) return;
        // While typing, do not clamp (lets the user pass through intermediate values like "-").
        if (DebounceInterval <= 0) { await Commit(raw, clamp: false); return; }
        var generation = _debounceGeneration;
        var token = _debounceCts.Next();
        try
        {
            await Task.Delay(DebounceInterval, token);
            await InvokeAsync(async () =>
            {
                if (generation != _debounceGeneration) return;
                await Commit(raw, clamp: false);
            });
        }
        catch (TaskCanceledException) { }
    }

    // Parse + (optionally) clamp + convert to TValue + emit. In text mode the raw string may
    // carry culture separators/currency/percent symbols; parse tolerantly. decimal and the integral
    // types are parsed and clamped in decimal so their precision is not narrowed by double.
    private async Task Commit(string? raw, bool clamp)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            await ValueChanged.InvokeAsync(default);
            NotifyFieldChanged();
            return;
        }

        var culture = _useTextMode ? _fmtCulture : CultureInfo.InvariantCulture;
        var percentFormat = _useTextMode && NumericFieldConversion<TValue>.IsPercentFormat(Format!);
        if (NumericFieldConversion<TValue>.IsDecimalBacked)
        {
            if (!NumericFieldConversion<TValue>.TryParseDecimalNumber(raw, culture, percentFormat, out var dec)) return;
            if (clamp)
            {
                if (Min.HasValue) { try { dec = Math.Max(dec, (decimal)Min.Value); } catch { } }
                if (Max.HasValue) { try { dec = Math.Min(dec, (decimal)Max.Value); } catch { } }
            }
            if (!NumericFieldConversion<TValue>.TryConvertDecimal(dec, out var convertedDecimal)) return;

            await ValueChanged.InvokeAsync(convertedDecimal);
            NotifyFieldChanged();
            return;
        }

        if (!NumericFieldConversion<TValue>.TryParseNumber(raw, culture, percentFormat, out var d)) return;
        if (clamp)
        {
            if (Min.HasValue && d < Min.Value) d = Min.Value;
            if (Max.HasValue && d > Max.Value) d = Max.Value;
        }
        var converted = NumericFieldConversion<TValue>.ConvertFloating(d, !_useTextMode && !clamp ? raw : null);

        await ValueChanged.InvokeAsync(converted);

        NotifyFieldChanged();
    }
}
