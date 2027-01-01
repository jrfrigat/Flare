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

// Code-behind for FlareSlider: parameters, pointer/keyboard handling and value binding.
/// <summary>Slider input supporting a single value, a range and stepped zones.</summary>
public partial class FlareSlider
{
    /// <summary>Current value of the slider. In range mode this is the lower bound.</summary>
    [Parameter] public double Value { get; set; }
    /// <summary>Callback invoked when <see cref="Value"/> changes.</summary>
    [Parameter] public EventCallback<double> ValueChanged { get; set; }
    /// <summary>Enables a two-handle range slider (<see cref="Value"/> = low, <see cref="ValueEnd"/> = high).</summary>
    [Parameter] public bool Range { get; set; }
    /// <summary>Upper bound of the selected range (range mode only).</summary>
    [Parameter] public double ValueEnd { get; set; } = 100;
    /// <summary>
    /// Declarative colored zones on the track: one or more <see cref="FlareZone"/> children, each a static
    /// <c>[Start,End]</c> range on the <see cref="Min"/>..<see cref="Max"/> scale in its own color. Zones are
    /// read-only scale annotations (safe/warning/danger ranges, a media buffer band, per-step coloring) drawn
    /// on top of the inactive track but under the active fill, so the accent fill always shows the current
    /// value on top.
    /// </summary>
    [Parameter] public RenderFragment? Zones { get; set; }
    /// <summary>Callback invoked when <see cref="ValueEnd"/> changes.</summary>
    [Parameter] public EventCallback<double> ValueEndChanged { get; set; }
    /// <summary>Minimum value of the slider range.</summary>
    [Parameter] public double Min { get; set; } = 0;
    /// <summary>Maximum value of the slider range.</summary>
    [Parameter] public double Max { get; set; } = 100;
    /// <summary>Increment step between slider positions. Defaults to 1; any positive decimal step is allowed.</summary>
    [Parameter] public double Step { get; set; } = 1;
    /// <summary>
    /// Anchor the fill starts from (single mode). The active track is drawn between <see cref="Init"/> and
    /// <see cref="Value"/>; defaults to <see cref="Min"/>. Set to a mid value (e.g. 0 for a
    /// Min=-100/Max=100 left/right balance slider) so the fill grows out from that point. Ignored in range mode.
    /// </summary>
    [Parameter] public double? Init { get; set; }
    /// <summary>Size variant (XSmall-XLarge). Controls track thickness and handle height. When the caller
    /// does not supply it, the nearest <see cref="FlareSizeScope"/> supplies the step; without one the
    /// slider keeps its Xs default.</summary>
    [Parameter] public FlareSize Size { get; set; } = FlareSize.Xs;

    /// <summary>Length of the slider along its axis, as a CSS length. A horizontal slider fills its
    /// container by default; set this when it should take a fixed width. A vertical slider's length is
    /// the theme's default until this is set.</summary>
    [Parameter] public string? Length { get; set; }
    /// <summary>Accent color of the active track and handle. Role (<c>FlareColor.Primary</c>) -> shared class; custom (<c>FlareColor.Custom("#...")</c>) -> inline token. Default uses the theme primary.</summary>
    [Parameter] public FlareColor Color { get; set; } = FlareColor.Default;
    /// <summary>Icon shown before the track - any provider (a bare string is a Material Symbols name).</summary>
    [Parameter] public FlareIcon? StartIcon { get; set; }
    /// <summary>Icon shown after the track - any provider (a bare string is a Material Symbols name).</summary>
    [Parameter] public FlareIcon? EndIcon { get; set; }
    /// <summary>Shows step (stop) indicators along the track at each <see cref="Step"/> position.</summary>
    [Parameter] public bool Stepper { get; set; }
    /// <summary>
    /// Labeled marks placed under the track at specific values (value -> label), e.g.
    /// <c>{ [0]="Low", [50]="Mid", [100]="High" }</c>. A mark is highlighted when it falls
    /// within the selected span. Values outside [<see cref="Min"/>, <see cref="Max"/>] are ignored.
    /// </summary>
    [Parameter] public IReadOnlyDictionary<double, string>? Marks { get; set; }
    /// <summary>Shows the floating value indicator above the handle(s) while interacting.</summary>
    [Parameter] public bool Indicator { get; set; }
    /// <summary>Renders the slider vertically (value increases upward). Its length comes from the theme's
    /// <c>--flare-slider-length</c>, which an inline value on the root overrides; the length covers the start
    /// and end icons too, so the track is shorter by the icons and their gaps, as a horizontal track is.</summary>
    [Parameter] public bool Vertical { get; set; }
    /// <summary>
    /// When true, hovering the slider and turning the mouse wheel adjusts <see cref="Value"/>: each
    /// notch moves by <see cref="Step"/> (scroll up increases, down decreases) and page scrolling is
    /// suppressed over the track. In range mode a plain wheel moves the low handle
    /// (<see cref="Value"/>) and <c>Ctrl</c>+wheel moves the high handle (<see cref="ValueEnd"/>);
    /// neither handle can cross the other. No effect when <see cref="Disabled"/>.
    /// </summary>
    [Parameter] public bool MouseWheel { get; set; }
    /// <summary>
    /// Hides the handle until the slider is hovered or focused, the way a media player's seek bar
    /// behaves. Only the handle's paint is hidden: the control keeps its full hit area, stays in the
    /// tab order and still reads its value, so nothing about reaching it changes.
    /// </summary>
    /// <remarks>
    /// Ignored where the pointer cannot hover - a touch user has no way to reveal the handle, so on a
    /// coarse pointer it stays visible. Combine with <c>Zones</c> for a buffered band and
    /// <see cref="MouseWheel"/> for wheel-to-seek to get a player scrubber out of the plain slider.
    /// </remarks>
    [Parameter] public bool HandleOnHover { get; set; }
    /// <summary>Label text displayed above the slider. Ignored when <see cref="LabelContent"/> is set.</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>
    /// Markup rendered as the label instead of <see cref="Label"/> - a unit, a link, an inline badge.
    /// Named rather than <c>ChildContent</c> because the label is one part of the slider among several,
    /// so content written between the tags would not say which part it meant.
    /// </summary>
    [Parameter] public RenderFragment? LabelContent { get; set; }
    /// <summary>Accessible label used when no visible <see cref="Label"/> is provided.</summary>
    [Parameter] public string? AriaLabel { get; set; }
    /// <summary>Accessible name of the lower range handle; defaults to the localized "minimum". Ignored in single mode.</summary>
    [Parameter] public string? RangeStartLabel { get; set; }
    /// <summary>Accessible name of the upper range handle; defaults to the localized "maximum". Ignored in single mode.</summary>
    [Parameter] public string? RangeEndLabel { get; set; }
    /// <summary>Helper text shown below the slider.</summary>
    [Parameter] public string? HelperText { get; set; }
    /// <summary>Overrides validation with a custom error message.</summary>
    [Parameter] public string? ErrorText { get; set; }
    /// <summary>Format string applied to the displayed value(s).</summary>
    [Parameter] public string? Format { get; set; }
    /// <summary>Shows the current value (or low-high range) next to the label when true.</summary>
    [Parameter] public bool ShowValue { get; set; } = true;
    /// <summary>Disables the slider when true.</summary>
    [Parameter] public bool Disabled { get; set; }
    /// <summary>Expression used to bind and validate the field.</summary>
    [Parameter] public Expression<Func<double>>? For { get; set; }

    [CascadingParameter] private EditContext? EditContext { get; set; }
    [CascadingParameter] private IFlareSizeContext? SizeContext { get; set; }

    private FlareSize EffectiveSize => ResolveSize(Size, SizeContext);

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Slider.Root;

    private string _disabledClass => Disabled ? Css.Classes.Slider.Disabled : string.Empty;
    private string _steppedClass => Stepper ? Css.Classes.Slider.Stepped : string.Empty;
    private string _indicatorClass => Indicator ? Css.Classes.Slider.WithIndicator : string.Empty;
    private string _verticalClass => Vertical ? Css.Classes.Slider.Vertical : string.Empty;
    private string _rangeClass => Range ? Css.Classes.Slider.Range : string.Empty;
    private string _marksClass => _markItems.Count > 0 ? Css.Classes.Slider.WithMarks : string.Empty;
    private string _handleOnHoverClass => HandleOnHover ? Css.Classes.Slider.HandleOnHover : string.Empty;

    // Accent color: role -> shared flare-color-* class (sets --fc-main); custom -> inline --fc-main.
    private string _colorClass => Color.CssClass ?? string.Empty;
    private string? _rootStyle
    {
        get
        {
            var color = Color.IsCustom ? $"{Css.Tokens.LocalColor.Main}:{Color.Value};" : null;
            var length = string.IsNullOrWhiteSpace(Length)
                ? null
                : $"{Css.Tokens.Slider.Length}:{Flare.Components.Security.CssValidator.StripDangerous(Length)};";
            return string.Concat(color, length, Style) is { Length: > 0 } combined ? combined : null;
        }
    }

    private string _sizeClass => EffectiveSize switch
    {
        FlareSize.Sm  => Css.Classes.Slider.SizeSm,
        FlareSize.Md => Css.Classes.Slider.SizeMd,
        FlareSize.Lg  => Css.Classes.Slider.SizeLg,
        FlareSize.Xl => Css.Classes.Slider.SizeXl,
        _                 => Css.Classes.Slider.SizeXs,
    };

    private FieldIdentifier _fieldId;
    private EditContext? _subscribedContext;
    private readonly string _controlId = $"flare-slider-{Guid.NewGuid():N}";
    private string _labelId => $"{_controlId}-label";
    private string _helperId => $"{_controlId}-help";
    private string _errorId => $"{_controlId}-err";
    private string _lowEndpointId => $"{_controlId}-low";
    private string _highEndpointId => $"{_controlId}-high";
    private bool _hasVisibleLabel => LabelContent is not null || !string.IsNullOrEmpty(Label);
    private string? _describedBy =>
        !string.IsNullOrEmpty(_displayedError) ? _errorId :
        !string.IsNullOrEmpty(HelperText) ? _helperId : null;
    private string? _invalidAttr => string.IsNullOrEmpty(_displayedError) ? null : "true";
    private string _lowLabelledBy => _hasVisibleLabel ? $"{_labelId} {_lowEndpointId}" : _lowEndpointId;
    private string _highLabelledBy => _hasVisibleLabel ? $"{_labelId} {_highEndpointId}" : _highEndpointId;
    private string _lowEndpointWord => RangeStartLabel ?? CoreText["Slider_Minimum"];
    private string _highEndpointWord => RangeEndLabel ?? CoreText["Slider_Maximum"];
    private string _lowEndpointText => _hasVisibleLabel ? _lowEndpointWord : $"{AriaLabel} {_lowEndpointWord}".Trim();
    private string _highEndpointText => _hasVisibleLabel ? _highEndpointWord : $"{AriaLabel} {_highEndpointWord}".Trim();

    // OWASP: silently clamp when Min > Max to prevent invalid range
    private double _safeMin => Math.Min(Min, Max);
    private double _safeMax => Math.Max(Min, Max);
    private double _safeStep => Step > 0 ? Step : 1;

    private double _pctOf(double val) => _safeMax > _safeMin
        ? Math.Clamp((val - _safeMin) / (_safeMax - _safeMin) * 100, 0, 100)
        : 0;

    // Range invariant: the low handle never exceeds the high handle. Even if a consumer
    // passes Value > ValueEnd, rendering uses the ordered pair so the UI never inverts.
    private double _effLow => Range ? Math.Min(Value, ValueEnd) : Value;
    private double _effHigh => Range ? Math.Max(Value, ValueEnd) : Value;

    // In range mode --_pct = low handle, --_pct-end = high handle; single mode uses --_pct = value.
    private double _lowPct => _pctOf(_effLow);
    private double _highPct => _pctOf(_effHigh);
    private double _initValue => Math.Clamp(Init ?? _safeMin, _safeMin, _safeMax);
    private double _initPercent => _pctOf(_initValue);

    // Shared registration; the collection pokes StateHasChanged when zones change.
    private readonly ZoneCollection _zones;

    /// <summary>Creates the slider and its zone collection.</summary>
    public FlareSlider() => _zones = new ZoneCollection(StateHasChanged);

    // Renderable band per zone: percent-positioned via --_z0/--_z1 CSS vars (the CSS maps them to
    // left/right horizontally or bottom/top vertically). Empty/invalid zones are dropped. A slider is a
    // scale host, so zones are read as an absolute [Start, End] range (a missing bound clamps to Min).
    // A zone is a band on the SAME rail as the active/inactive segments, so it is cut by the same notches
    // and shaped by the same tokens: a zone under the handle shows the notch gap instead of painting
    // through it, an edge on the track's outer end keeps the full track radius, and any interior edge takes
    // the gap radius + notch inset. A zone that spans a notch therefore renders as several spans.
    private IEnumerable<(string CssClass, string Style)> _zoneBands
    {
        get
        {
            foreach (var z in _zones.Typed<FlareZone>(nameof(FlareSlider), "<FlareZone Start=\"..\" End=\"..\" /> children"))
            {
                var lo = _pctOf(Math.Min(z.Start ?? _safeMin, z.End ?? _safeMin));
                var hi = _pctOf(Math.Max(z.Start ?? _safeMin, z.End ?? _safeMin));
                if (hi - lo <= 0.001) continue;

                var cls = string.IsNullOrEmpty(z.Color.CssClass)
                    ? Css.Classes.Slider.Zone
                    : $"{Css.Classes.Slider.Zone} {z.Color.CssClass}";
                var colorStyle = z.Color.StyleMain();
                foreach (var piece in _bandPieces(lo, hi, _notches))
                    yield return (cls, piece + colorStyle);
            }
        }
    }

    private const string TrackRadius = "var(--_trk-radius)";
    private const string GapRadius = "var(--_gap-radius)";

    private string _pctText(double d) => d.ToString("F2", CultureInfo.InvariantCulture) + "%";

    // Reused per parameter set: the rail is cut around the handles and the Init anchor, so the list holds
    // at most two entries and never needs a fresh allocation while dragging.
    private readonly List<double> _notches = new(2);
    private readonly List<(double Pct, string Label, bool Active)> _markItems = [];

    private void UpdateGeometryCache()
    {
        _notches.Clear();
        if (Range)
        {
            _notches.Add(_lowPct);
            if (Math.Abs(_highPct - _lowPct) > 0.001) _notches.Add(_highPct);
        }
        else
        {
            _notches.Add(_lowPct);
            if (_initPercent > 0.001 && _initPercent < 99.999 && Math.Abs(_initPercent - _lowPct) > 0.001)
                _notches.Add(_initPercent);
        }
        if (_notches.Count > 1) _notches.Sort();

        _markItems.Clear();
        if (Marks is not { Count: > 0 }) return;
        var lo = Range ? _effLow : Math.Min(_initValue, Value);
        var hi = Range ? _effHigh : Math.Max(_initValue, Value);
        foreach (var kv in Marks)
        {
            if (kv.Key < _safeMin - 1e-9 || kv.Key > _safeMax + 1e-9) continue;
            var active = kv.Key >= lo - 1e-9 && kv.Key <= hi + 1e-9;
            _markItems.Add((_pctOf(kv.Key), kv.Value, active));
        }
    }

    // Splits the band [lo,hi] at every notch that falls strictly inside it, emitting one style per piece.
    // An edge on the track's outer end (0%/100%) is flush and keeps the full track radius; every other edge
    // is inset by the notch gap and takes the small gap radius. Shared by the rail segments and the zones so
    // both are cut at the same places, by the same theme tokens.
    private IEnumerable<string> _bandPieces(double lo, double hi, List<double> notches)
    {
        var startPct = lo;
        var startOuter = lo <= 0.001;

        foreach (var c in notches)
        {
            if (c <= startPct + 0.001 || c >= hi - 0.001) continue;
            yield return _band(
                startOuter ? "0" : $"calc({_pctText(startPct)} + var(--_gap))",
                $"calc(100% - {_pctText(c)} + var(--_gap))",
                startOuter ? TrackRadius : GapRadius,
                GapRadius);
            startPct = c;
            startOuter = false;
        }

        var endOuter = hi >= 99.999;
        yield return _band(
            startOuter ? "0" : $"calc({_pctText(startPct)} + var(--_gap))",
            endOuter ? "0" : $"calc(100% - {_pctText(hi)} + var(--_gap))",
            startOuter ? TrackRadius : GapRadius,
            endOuter ? TrackRadius : GapRadius);
    }

    // One painted band on the rail. The track runs start -> end: horizontal along the inline axis,
    // vertical along the block axis, bottom -> top. Shared by the active/inactive segments and the
    // colored zones so every band on the rail is shaped by the same theme tokens.
    // Logical throughout, corners included: under RTL a horizontal track fills from the right, and a
    // physical `left` with a physical corner order would leave the fill and its rounding at opposite
    // ends of the rail.
    private string _band(string start, string end, string rStart, string rEnd) => Vertical
        ? $"inset-block-end:{start};inset-block-start:{end};" + _radii(rEnd, rEnd, rStart, rStart)
        : $"inset-inline-start:{start};inset-inline-end:{end};" + _radii(rStart, rEnd, rEnd, rStart);

    // Corners named by flow, not by screen side: start-start is the block-start/inline-start corner.
    private static string _radii(string ss, string se, string ee, string es) =>
        $"border-start-start-radius:{ss};border-start-end-radius:{se};" +
        $"border-end-end-radius:{ee};border-end-start-radius:{es};";

    // Filled span [lo,hi]: range -> [low,high]; single -> [Init,Value].
    private double _spanLoPct => Range ? _lowPct : Math.Min(_lowPct, _initPercent);
    private double _spanHiPct => Range ? _highPct : Math.Max(_lowPct, _initPercent);

    // The whole track, cut by the notches. A segment is "active" when its midpoint is within the filled
    // span. Uses the same splitter as the zones, so the rail and its zones are always cut alike.
    private IEnumerable<(bool Active, string Style)> _segments
    {
        get
        {
            var lo = _spanLoPct;
            var hi = _spanHiPct;

            bool IsActive(double a, double b)
            {
                var mid = (a + b) / 2;
                return hi - lo > 0.001 && mid > lo - 0.001 && mid < hi + 0.001;
            }

            var start = 0.0;
            var startOuter = true;
            foreach (var c in _notches)
            {
                if (c <= start + 0.001 || c >= 99.999) continue;
                var style = _band(
                    startOuter ? "0" : $"calc({_pctText(start)} + var(--_gap))",
                    $"calc(100% - {_pctText(c)} + var(--_gap))",
                    startOuter ? TrackRadius : GapRadius,
                    GapRadius);
                yield return (IsActive(start, c), style);
                start = c;
                startOuter = false;
            }

            var endStyle = _band(
                startOuter ? "0" : $"calc({_pctText(start)} + var(--_gap))",
                "0",
                startOuter ? TrackRadius : GapRadius,
                TrackRadius);
            yield return (IsActive(start, 100.0), endStyle);
        }
    }

    private string _lowText => _effLow.ToString(Format ?? "G", FormattingCulture);
    private string _highText => _effHigh.ToString(Format ?? "G", FormattingCulture);
    private string _displayText => Range ? $"{_lowText} - {_highText}" : _lowText;
    private string _valueAttr => _effLow.ToString(CultureInfo.InvariantCulture);
    private string _valueEndAttr => _effHigh.ToString(CultureInfo.InvariantCulture);
    private string _minText => _safeMin.ToString(CultureInfo.InvariantCulture);
    private string _maxText => _safeMax.ToString(CultureInfo.InvariantCulture);
    private string _stepText => _safeStep.ToString(CultureInfo.InvariantCulture);

    // Stop indicators: one per step. Capped to avoid DOM blow-up on tiny steps / huge ranges.
    private const int MaxStops = 50;
    private IEnumerable<(double Pct, bool Active)> _stops
    {
        get
        {
            var range = _safeMax - _safeMin;
            if (!Stepper || range <= 0 || _safeStep <= 0) yield break;
            var count = (int)Math.Round(range / _safeStep);
            if (count < 1 || count > MaxStops) yield break;
            var lo = Range ? _effLow : Math.Min(_initValue, Value);
            var hi = Range ? _effHigh : Math.Max(_initValue, Value);
            for (var i = 0; i <= count; i++)
            {
                var val = _safeMin + i * _safeStep;
                var pct = (val - _safeMin) / range * 100;
                yield return (pct, val >= lo - 1e-9 && val <= hi + 1e-9);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (EditContext is not null && For is not null)
            _fieldId = FieldIdentifier.Create(For);
        SyncValidationContext();
        UpdateGeometryCache();
    }

    // Follows a replacement cascaded EditContext; see FlareCheckbox for the same contract.
    private void SyncValidationContext()
    {
        if (ReferenceEquals(_subscribedContext, EditContext)) return;
        if (_subscribedContext is not null)
            _subscribedContext.OnValidationStateChanged -= OnValidationChanged;
        _subscribedContext = EditContext;
        if (_subscribedContext is not null)
            _subscribedContext.OnValidationStateChanged += OnValidationChanged;
    }

    private void OnValidationChanged(object? sender, ValidationStateChangedEventArgs e)
        => InvokeAsync(StateHasChanged);

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_subscribedContext is not null)
            _subscribedContext.OnValidationStateChanged -= OnValidationChanged;
        await base.DisposeAsync();
    }

    private string? _validationError
    {
        get
        {
            if (EditContext is null || For is null) return null;
            foreach (var message in EditContext.GetValidationMessages(_fieldId))
                return message;
            return null;
        }
    }

    private string? _displayedError => ErrorText ?? _validationError;

}
