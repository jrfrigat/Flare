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

namespace Flare.Components;

// Code-behind for FlareColorPicker: parameters, canvas interaction and value binding.
/// <summary>Interactive color picker with a palette strip, canvas picker and hex input.</summary>
public partial class FlareColorPicker
{

    /// <summary>Selected color as a hex string (#RRGGBB or #RRGGBBAA).</summary>
    [Parameter] public string? Value { get; set; }
    /// <summary>Callback invoked when the selected color changes.</summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    /// <summary>When true the picker is always shown inline; otherwise a popover trigger is used.</summary>
    [Parameter] public bool Inline { get; set; }
    /// <summary>Preset color swatches shown at the bottom of the picker.</summary>
    [Parameter] public IEnumerable<string>? Presets { get; set; }
    /// <summary>Label text displayed above the trigger button (non-inline mode).</summary>
    [Parameter] public string? Label { get; set; }
    /// <summary>Disables the color picker when true.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Expression used to bind and validate the field.</summary>
    [Parameter] public Expression<Func<string?>>? For { get; set; }
    /// <summary>Shows an eyedropper button to sample a color from the screen (Chrome/Edge only).</summary>
    [Parameter] public bool ShowEyeDropper { get; set; }
    /// <summary>Output format for the color value emitted by <see cref="ValueChanged"/>. Defaults to <see cref="ColorFormat.Hex"/>.</summary>
    [Parameter] public ColorFormat Format { get; set; } = ColorFormat.Hex;
    /// <summary>Button variant of the trigger. The default <see cref="ButtonVariant.Outlined"/> keeps the
    /// control-like frame next to form fields; use <see cref="ButtonVariant.Text"/> for a quiet toolbar
    /// trigger or another variant to match the surrounding commands.</summary>
    [Parameter] public ButtonVariant Variant { get; set; } = ButtonVariant.Outlined;
    /// <summary>Size of the trigger button, on the shared Xs..Xl scale. When the caller does not supply
    /// it, the nearest <see cref="FlareSizeScope"/> supplies the step.</summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Md;
    /// <summary>When true the picker fills the width of its container and the trigger stretches, with
    /// its value aligned to the inline start like a field value. The default keeps the inline content width.</summary>
    [Parameter] public bool FullWidth { get; set; }
    /// <summary>Overrides the typography of the trigger value with a type-scale role. Left null, the
    /// trigger uses the label typography of its <see cref="Size"/>.</summary>
    [Parameter] public TypographyScale? Typo { get; set; }
    /// <summary>Renders the trigger value in the monospace font, for hex and channel values.</summary>
    [Parameter] public bool Mono { get; set; }
    /// <summary>Keeps the label in the accessibility tree but hides it visually; use when surrounding
    /// content such as a property row already names the field.</summary>
    [Parameter] public bool HideLabel { get; set; }

    [CascadingParameter] private EditContext? EditContext { get; set; }
    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private FlareSize EffectiveSize => ResolveSize(Size, SizeContext);

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Colorpicker.Root;

    // -- OWASP: hex-only validation guards CSS injection via style attributes ---------

    private bool _isCurrentHexSafe => _currentHexSafe;

    /// <summary>Returns <see cref="_currentHex"/> only when it is a valid hex color; otherwise empty string.</summary>
    private string _safeCurrentHex => _isCurrentHexSafe ? _currentHex : string.Empty;

    private string _safeSwatchStyle => _isCurrentHexSafe ? $"background:{_currentHex}" : string.Empty;

    private static string _safePresetStyle(string preset) =>
        HexColor.IsValid(preset) ? $"background:{preset}" : string.Empty;


    private string _disabledClass => Disabled ? Css.Classes.Colorpicker.Disabled : string.Empty;
    private string? _fullClass => FullWidth ? Css.Classes.Colorpicker.Full : null;
    private string? _monoClass => Mono ? Css.Classes.Colorpicker.Mono : null;
    private string _labelClass => HideLabel
        ? $"{Css.Classes.Colorpicker.Label} {Css.Classes.Visually.Hidden}"
        : Css.Classes.Colorpicker.Label;
    private FieldIdentifier _fieldId;
    private readonly string _triggerId = $"flare-colorpicker-{Guid.NewGuid():N}";

    // HSL + Alpha working state
    private double _hue = 0;           // 0-360
    private double _saturation = 100;  // 0-100
    private double _lightness = 50;    // 0-100
    private double _alpha = 1.0;       // 0-1

    // Text inputs
    private string _hexInput = "#ff0000";
    private string _rInput = "255";
    private string _gInput = "0";
    private string _bInput = "0";
    private string _hInput = "0";
    private string _sInput = "100";
    private string _lInput = "50";

    private string _activeTab = "hex"; // hex | rgb | hsl
    private static readonly string[] FormatTabs = ["hex", "rgb", "hsl"];
    private readonly ElementReference[] _formatTabRefs = new ElementReference[3];
    private string FormatTabId(string tab) => $"{_triggerId}-tab-{tab}";
    private string FormatPanelId => $"{_triggerId}-format-panel";
    private bool _open;

    // Canvas element reference
    private ElementReference _canvas;
    private ElementReference _canvasContainer;
    private bool _canvasInitialized;
    private DotNetObjectReference<FlareColorPicker>? _selfRef;
    // All JS interop for this component is via injected services: popup behaviours (IOverlayJsService),
    // the saturation/lightness canvas (IColorCanvasJsService) and the eye-dropper (IUiJsService).

    // Current hex (and its validity) cached from the HSL+alpha state -- recomputed only when that
    // state changes (in SyncInputsFromHsl), not on every property access, so a render no longer runs
    // the HSL->RGB conversion several times over.
    private string _currentHex = "#ff0000";
    private bool _currentHexSafe = true;
    // The value emitted / shown on the trigger, rendered in the chosen Format (hex by default,
    // or rgb()/rgba()/hsl()). The swatch always uses the hex form, which is valid CSS either way.
    private string _currentFormatted = "#ff0000";


    private string? _lastParsedValue;
    private string? _lastParamValue;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext is not null && For is not null)
            _fieldId = FieldIdentifier.Create(For);

        // Parse the incoming Value (hex, rgb()/rgba() or hsl()/hsla()) only when the string itself
        // changed -- comparing the raw value, not its canonical form, so an rgba() input does not
        // re-parse on every render just because we emit it with normalized spacing.
        //
        // Two mirrors: _lastParamValue tracks the PARAMETER (assigned here only), _lastParsedValue
        // tracks what the state already shows (NotifyChange writes it, so an emitted value does not
        // round-trip through the parser). Uncontrolled keeps the local pick until Value itself changes.
        var incoming = Value ?? "#ff0000";
        var parameterChanged = incoming != _lastParamValue;
        _lastParamValue = incoming;
        if ((ValueChanged.HasDelegate || parameterChanged) && incoming != _lastParsedValue)
        {
            _lastParsedValue = incoming;
            if (!string.IsNullOrWhiteSpace(incoming))
                ParseColorToState(incoming);
        }
    }

    private string? _closedSig;
    private bool _renderedOpen;

    /// <inheritdoc />
    protected override bool ShouldRender()
    {
        // Always render across an open<->closed transition so the panel/backdrop are added or
        // removed; otherwise a close (e.g. backdrop click) with an unchanged color would be skipped
        // by the closed-signature shortcut below and leave the panel stuck open.
        if (_open != _renderedOpen) return true;

        // An open or inline picker is actively interactive -- always render. A closed trigger only
        // reflects its color/label/disabled/style, so when a parent with many pickers re-renders,
        // skip the ones whose visible state did not actually change. Bail out (render) when the
        // caller passes pass-through attributes, since those can change outside this signature.
        if (_open || Inline || AdditionalAttributes is not null) return true;
        var sig = $"{_currentFormatted}|{Disabled}|{Label}|{Style}|{Class}|{Variant}|{EffectiveSize}|{FullWidth}|{Mono}|{HideLabel}|{Typo}";
        if (sig == _closedSig) return false;
        _closedSig = sig;
        return true;
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        _renderedOpen = _open;
        if (firstRender && Inline)
            await InitCanvasAsync();
        else if (_open && !_canvasInitialized)
            await InitCanvasAsync();
    }

    // The popover owns opening, closing, the backdrop and Escape; this is where its decision lands.
    private Task HandleOpenChanged(bool open)
    {
        _open = open;
        if (!open)
            _canvasInitialized = false;
        return Task.CompletedTask;
    }

    private async Task InitCanvasAsync()
    {
        _selfRef ??= DotNetObjectReference.Create(this);
        try
        {
            await Canvas.InitAsync(_canvas, _selfRef, _hue, _saturation, _lightness);
            _canvasInitialized = true;
        }
        catch { /* JS not ready yet */ }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        try
        {
            if (_canvasInitialized)
                await Canvas.DestroyAsync(_canvas);
        }
        catch { }
        _selfRef?.Dispose();
        if (EditContext is not null)
            EditContext.OnValidationStateChanged -= OnValidationChanged;
        await base.DisposeAsync();
    }


    /// <summary>Updates saturation and lightness from the canvas pointer position and raises the value change.</summary>
    [JSInvokable]
    public async Task OnCanvasPick(double saturation, double lightness)
    {
        _saturation = Math.Clamp(saturation, 0, 100);
        _lightness = Math.Clamp(lightness, 0, 100);
        SyncInputsFromHsl();
        await NotifyChange();
    }


    private Task TogglePanel()
    {
        _open = !_open;
        if (_open)
        {
            _canvasInitialized = false;
        }
        return Task.CompletedTask;
    }

    // The format switch is an APG tab list: arrows, Home and End move the selection and the focus.
    private async Task HandleFormatTabKeyDown(KeyboardEventArgs e)
    {
        var index = Array.IndexOf(FormatTabs, _activeTab);
        var target = e.Key switch
        {
            "ArrowRight" or "ArrowDown" => (index + 1) % FormatTabs.Length,
            "ArrowLeft" or "ArrowUp" => (index - 1 + FormatTabs.Length) % FormatTabs.Length,
            "Home" => 0,
            "End" => FormatTabs.Length - 1,
            _ => -1,
        };
        if (target < 0) return;
        _activeTab = FormatTabs[target];
        await _formatTabRefs[target].FocusAsync(preventScroll: true);
    }


    private async Task HandleHueInput(ChangeEventArgs e)
    {
        if (double.TryParse(e.Value?.ToString(), out var v))
        {
            _hue = Math.Clamp(v, 0, 360);
            SyncInputsFromHsl();
            await RefreshCanvas();
            await NotifyChange();
        }
    }

    private async Task HandleAlphaInput(ChangeEventArgs e)
    {
        if (double.TryParse(e.Value?.ToString(),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v))
        {
            _alpha = Math.Clamp(v, 0, 1);
            SyncInputsFromHsl();
            await NotifyChange();
        }
    }

    private async Task HandleHexInput(ChangeEventArgs e)
    {
        var s = (e.Value?.ToString() ?? "").Trim();
        // Accept bare hex (add the #), a full #hex, or a CSS rgb()/rgba()/hsl()/hsla() string.
        if (s.Length > 0 && s[0] != '#'
            && !s.StartsWith("rgb", StringComparison.OrdinalIgnoreCase)
            && !s.StartsWith("hsl", StringComparison.OrdinalIgnoreCase))
            s = "#" + s;
        _hexInput = s;
        if (TryParseColor(s, out var r, out var g, out var b, out var a))
        {
            RgbToHsl(r, g, b, out var h, out var sat, out var l);
            _hue = h; _saturation = sat; _lightness = l; _alpha = a;
            SyncInputsFromHsl();
            await RefreshCanvas();
            await NotifyChange();
        }
    }

    private async Task HandleRgbInput()
    {
        if (int.TryParse(_rInput, out var r) && int.TryParse(_gInput, out var g) && int.TryParse(_bInput, out var b))
        {
            r = Math.Clamp(r, 0, 255); g = Math.Clamp(g, 0, 255); b = Math.Clamp(b, 0, 255);
            RgbToHsl(r, g, b, out var h, out var sat, out var l);
            _hue = h; _saturation = sat; _lightness = l;
            SyncInputsFromHsl();
            await RefreshCanvas();
            await NotifyChange();
        }
    }

    private async Task HandleHslInput()
    {
        if (double.TryParse(_hInput, out var h) && double.TryParse(_sInput, out var s) && double.TryParse(_lInput, out var l))
        {
            _hue = Math.Clamp(h, 0, 360);
            _saturation = Math.Clamp(s, 0, 100);
            _lightness = Math.Clamp(l, 0, 100);
            SyncInputsFromHsl();
            await RefreshCanvas();
            await NotifyChange();
        }
    }

    private async Task SelectPreset(string color)
    {
        ParseColorToState(color);
        SyncInputsFromHsl();
        await RefreshCanvas();
        await NotifyChange();
    }

    private async Task OpenEyeDropperAsync()
    {
        try
        {
            var hex = await Ui.OpenEyeDropperAsync();
            if (!string.IsNullOrEmpty(hex))
            {
                ParseColorToState(hex);
                SyncInputsFromHsl();
                await RefreshCanvas();
                await NotifyChange();
            }
        }
        catch { /* EyeDropper cancelled or not supported */ }
    }


    private async Task RefreshCanvas()
    {
        if (_canvasInitialized)
        {
            try { await Canvas.SetHueAsync(_canvas, _hue); }
            catch { }
        }
    }

    private async Task NotifyChange()
    {
        var value = _currentFormatted;
        // Treat our own emitted value as already-parsed so the echo back through Value does not
        // re-parse (and possibly round-trip-shift) the state we just produced.
        _lastParsedValue = value;
        await ValueChanged.InvokeAsync(value);
        if (EditContext is not null && For is not null)
            EditContext.NotifyFieldChanged(_fieldId);
        StateHasChanged();
    }

    private void OnValidationChanged(object? sender, ValidationStateChangedEventArgs e)
        => InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (EditContext is not null)
            EditContext.OnValidationStateChanged += OnValidationChanged;
        _lastParsedValue = Value ?? "#ff0000";
        _lastParamValue = _lastParsedValue;
        ParseColorToState(_lastParsedValue);
    }



    private string HslSolid()
    {
        HslToRgb(_hue, _saturation, _lightness, out var r, out var g, out var b);
        return $"#{r:X2}{g:X2}{b:X2}";
    }
}
