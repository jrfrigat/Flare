using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Components.Resources;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Icons;

namespace Flare.Components;

// Code-behind for FlareColorPickerPanel: parameters, canvas interaction and value binding.
/// <summary>Complete color-editing surface: canvas, hue/alpha sliders, format tabs, hex/RGB/HSL
/// inputs, presets and optional eyedropper. Render it inline for a full picker;
/// <see cref="FlareColorPicker"/> embeds the same panel in a popover with a draft value.</summary>
public partial class FlareColorPickerPanel
{
    /// <summary>Selected color as a CSS color expression (#hex, rgb()/rgba() or hsl()/hsla()).</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Callback invoked when the selected color changes.</summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>Preset color swatches shown at the bottom of the panel.</summary>
    [Parameter] public IEnumerable<string>? Presets { get; set; }

    /// <summary>Disables the panel when true.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Expression used to bind and validate the field in an <c>EditForm</c>.</summary>
    [Parameter] public Expression<Func<string?>>? For { get; set; }

    /// <summary>Shows an eyedropper button to sample a color from the screen (Chrome/Edge only).</summary>
    [Parameter] public bool ShowEyeDropper { get; set; }

    /// <summary>Output format for the color value emitted by <see cref="ValueChanged"/>. Defaults to <see cref="ColorFormat.Hex"/>.</summary>
    [Parameter] public ColorFormat Format { get; set; } = ColorFormat.Hex;

    /// <summary>Size of the eyedropper button, on the shared Xs..Xl scale. When the caller does not
    /// supply it, the nearest <see cref="FlareSizeScope"/> supplies the step.</summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Md;

    /// <summary>Optional footer rendered inside the panel below its controls, e.g. action buttons.</summary>
    [Parameter] public RenderFragment? FooterContent { get; set; }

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
    private FieldIdentifier _fieldId;
    private readonly string _componentId = $"flare-colorpanel-{Guid.NewGuid():N}";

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
    private string FormatTabId(string tab) => $"{_componentId}-tab-{tab}";
    private string FormatPanelId => $"{_componentId}-format-panel";

    // Canvas element reference
    private ElementReference _canvas;
    private ElementReference _canvasContainer;
    private bool _canvasInitialized;
    private DotNetObjectReference<FlareColorPickerPanel>? _selfRef;

    // Current hex (and its validity) cached from the HSL+alpha state -- recomputed only when that
    // state changes (in SyncInputsFromHsl), not on every property access.
    private string _currentHex = "#ff0000";
    private bool _currentHexSafe = true;
    private string _currentFormatted = "#ff0000";

    private string? _lastParsedValue;
    private string? _lastParamValue;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (EditContext is not null)
            EditContext.OnValidationStateChanged += OnValidationChanged;
        _lastParsedValue = Value ?? ColorPickerFormat.DefaultHex;
        _lastParamValue = _lastParsedValue;
        ParseColorToState(_lastParsedValue);
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext is not null && For is not null)
            _fieldId = FieldIdentifier.Create(For);

        // Parse the incoming Value only when the string itself changed. Two mirrors: _lastParamValue
        // tracks the parameter, _lastParsedValue tracks what the state already shows (NotifyChange
        // writes it, so an emitted value does not round-trip through the parser).
        var incoming = Value ?? ColorPickerFormat.DefaultHex;
        var parameterChanged = incoming != _lastParamValue;
        _lastParamValue = incoming;
        if ((ValueChanged.HasDelegate || parameterChanged) && incoming != _lastParsedValue)
        {
            _lastParsedValue = incoming;
            if (!string.IsNullOrWhiteSpace(incoming))
                ParseColorToState(incoming);
        }
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_canvasInitialized)
            await InitCanvasAsync();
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
        if (double.TryParse(e.Value?.ToString(), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var v))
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
        if (ColorPickerFormat.TryParseColor(s, out var r, out var g, out var b, out var a))
        {
            ColorPickerFormat.RgbToHsl(r, g, b, out var h, out var sat, out var l);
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
            ColorPickerFormat.RgbToHsl(r, g, b, out var h, out var sat, out var l);
            _hue = h; _saturation = sat; _lightness = l;
            SyncInputsFromHsl();
            await RefreshCanvas();
            await NotifyChange();
        }
    }

    private async Task HandleHslInput()
    {
        if (double.TryParse(_hInput, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var h)
            && double.TryParse(_sInput, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var s)
            && double.TryParse(_lInput, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var l))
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

    private void ParseColorToState(string value)
    {
        if (ColorPickerFormat.TryParseColor(value, out var r, out var g, out var b, out var a))
        {
            ColorPickerFormat.RgbToHsl(r, g, b, out _hue, out _saturation, out _lightness);
            _alpha = a;
            SyncInputsFromHsl();
        }
    }

    private void SyncInputsFromHsl()
    {
        var hex = ColorPickerFormat.AlphaToHex(_hue, _saturation, _lightness, _alpha);
        _hexInput = hex;
        _currentHex = hex;
        _currentHexSafe = HexColor.IsValid(hex);
        _currentFormatted = ColorPickerFormat.FormatColor(_hue, _saturation, _lightness, _alpha, Format);
        ColorPickerFormat.HslToRgb(_hue, _saturation, _lightness, out var r, out var g, out var b);
        _rInput = r.ToString();
        _gInput = g.ToString();
        _bInput = b.ToString();
        _hInput = ((int)Math.Round(_hue)).ToString();
        _sInput = ((int)Math.Round(_saturation)).ToString();
        _lInput = ((int)Math.Round(_lightness)).ToString();
    }

    private string HslSolid() => ColorPickerFormat.AlphaToHex(_hue, _saturation, _lightness, 1.0);
}
