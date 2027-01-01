using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Flare.Abstractions;

namespace Flare.Components;

// Code-behind for FlareColorPicker: the trigger button and the draft/commit lifecycle of its popover.
/// <summary>Button-triggered color picker: a button showing the current swatch and value opens the
/// <see cref="FlareColorPickerPanel"/> in a popover. Changes are a draft until Apply; Cancel, Escape
/// and an outside click close without changing <see cref="Value"/> or raising <see cref="ValueChanged"/>.
/// For a full always-visible picker render <see cref="FlareColorPickerPanel"/> directly.</summary>
public partial class FlareColorPicker
{
    /// <summary>Committed color as a CSS color expression (#hex, rgb()/rgba() or hsl()/hsla()).</summary>
    [Parameter] public string? Value { get; set; }

    /// <summary>Callback invoked when the selected color is committed (Apply).</summary>
    [Parameter] public EventCallback<string> ValueChanged { get; set; }

    /// <summary>Preset color swatches shown at the bottom of the picker panel.</summary>
    [Parameter] public IEnumerable<string>? Presets { get; set; }

    /// <summary>Label text displayed above the trigger button.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Disables the color picker when true.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Expression used to bind and validate the field in an <c>EditForm</c>.</summary>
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

    private string _disabledClass => Disabled ? Css.Classes.Colorpicker.Disabled : string.Empty;
    private string? _fullClass => FullWidth ? Css.Classes.Colorpicker.Full : null;
    private string? _monoClass => Mono ? Css.Classes.Colorpicker.Mono : null;
    private string _labelClass => HideLabel
        ? $"{Css.Classes.Colorpicker.Label} {Css.Classes.Visually.Hidden}"
        : Css.Classes.Colorpicker.Label;
    private readonly string _triggerId = $"flare-colorpicker-{Guid.NewGuid():N}";
    private FieldIdentifier _fieldId;

    // Committed value (what the trigger shows when closed) and the popover draft. The draft is reset
    // from the committed value on open and on every cancel/dismiss, so closing without Apply never
    // changes Value or raises ValueChanged.
    private string _appliedValue = ColorPickerFormat.DefaultHex;
    private string _draftValue = ColorPickerFormat.DefaultHex;
    private string? _lastParamValue;
    private string? _lastShownValue;
    private ColorFormat _shownFormat;
    private string _shownFormatted = "#FF0000";
    private string _shownSwatchStyle = "background:#ff0000";

    private bool _open;
    private bool _renderedOpen;
    private string? _closedSig;

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (EditContext is not null)
            EditContext.OnValidationStateChanged += OnValidationChanged;
        UpdateDisplay();
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext is not null && For is not null)
            _fieldId = FieldIdentifier.Create(For);

        var incoming = string.IsNullOrWhiteSpace(Value) ? ColorPickerFormat.DefaultHex : Value!;
        if (incoming != _lastParamValue)
        {
            _lastParamValue = incoming;
            _appliedValue = incoming;
            _draftValue = incoming;
        }
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        var shown = _open ? _draftValue : _appliedValue;
        if (string.Equals(shown, _lastShownValue, StringComparison.Ordinal) && _shownFormat == Format)
            return;
        _lastShownValue = shown;
        _shownFormat = Format;
        _shownFormatted = ColorPickerFormat.FormatValue(shown, Format);
        _shownSwatchStyle = ColorPickerFormat.SwatchStyle(shown);
    }

    /// <inheritdoc />
    protected override void OnAfterRender(bool firstRender) => _renderedOpen = _open;

    /// <inheritdoc />
    protected override bool ShouldRender()
    {
        // Always render across an open<->closed transition so the panel is added or removed;
        // otherwise a closed trigger whose visible state did not change can skip a parent re-render.
        if (_open != _renderedOpen) return true;
        if (_open || AdditionalAttributes is not null) return true;
        var sig = $"{_shownFormatted}|{_shownSwatchStyle}|{Disabled}|{Label}|{Style}|{Class}|{Variant}|{EffectiveSize}|{FullWidth}|{Mono}|{HideLabel}|{Typo}";
        if (sig == _closedSig) return false;
        _closedSig = sig;
        return true;
    }

    private Task TogglePanel() => _open ? CancelPicker() : OpenPicker();

    private Task OpenPicker()
    {
        _draftValue = _appliedValue;
        _open = true;
        UpdateDisplay();
        return Task.CompletedTask;
    }

    // The popover owns opening, closing, the backdrop and Escape; this is where its decision lands.
    // Dismissal (Escape, outside click, toggle) discards the draft without publishing anything.
    private Task HandleOpenChanged(bool open)
    {
        if (open)
        {
            _draftValue = _appliedValue;
            _open = true;
        }
        else
        {
            _draftValue = _appliedValue;
            _open = false;
        }
        UpdateDisplay();
        return Task.CompletedTask;
    }

    private Task OnDraftChanged(string value)
    {
        _draftValue = value;
        UpdateDisplay();
        return Task.CompletedTask;
    }

    private async Task ApplyPicker()
    {
        _appliedValue = _draftValue;
        _open = false;
        UpdateDisplay();
        await ValueChanged.InvokeAsync(_appliedValue);
        if (EditContext is not null && For is not null)
            EditContext.NotifyFieldChanged(_fieldId);
    }

    private Task CancelPicker()
    {
        _draftValue = _appliedValue;
        _open = false;
        UpdateDisplay();
        return Task.CompletedTask;
    }

    private void OnValidationChanged(object? sender, ValidationStateChangedEventArgs e)
        => InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (EditContext is not null)
            EditContext.OnValidationStateChanged -= OnValidationChanged;
        await base.DisposeAsync();
    }
}
