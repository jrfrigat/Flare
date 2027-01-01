using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Components.Gantt;
using Flare.Components.Gantt.Services;

namespace Flare.Components;

// Code-behind for FlareGantt: parameters, time axis, shared state and timeline interaction.
public partial class FlareGantt
{
    private Microsoft.Extensions.Localization.IStringLocalizer<GanttStrings> GanttText => Localizer<GanttStrings>();
    /// <summary>Visible time.</summary>
    [Parameter, EditorRequired] public GanttSpan Range { get; set; }

    /// <summary>Step of one axis unit.</summary>
    [Parameter] public GanttScale Scale { get; set; } = GanttScale.Day;

    /// <summary>Width of one axis unit in pixels.</summary>
    [Parameter] public double UnitWidth { get; set; } = 40;

    /// <summary>Height of one lane in pixels; a row is as tall as its lanes.</summary>
    [Parameter] public double RowHeight { get; set; } = 36;

    /// <summary>Space above and below a bar inside its lane, in pixels.</summary>
    [Parameter] public double BarInset { get; set; } = 6;

    /// <summary>How far a connector steps out of a bar before turning, in pixels.</summary>
    [Parameter] public double LinkGap { get; set; } = 8;

    /// <summary>
    /// Stretches the axis to the visible width: <see cref="UnitWidth"/> becomes the narrowest a unit gets, and a short
    /// range no longer leaves an empty strip on the right.
    /// </summary>
    [Parameter] public bool FillWidth { get; set; }

    /// <summary>
    /// Renders only the rows near the visible part of each panel (plus a margin): a chart of hundreds of rows then
    /// costs as much as one screen of them. Needs the browser to report what is visible; until it does, the first
    /// screen is drawn.
    /// <para>
    /// The window is cut from the chart's own layout rather than by Blazor's <c>Virtualize</c>: rows have different
    /// heights (one lane per overlapping bar) and the connectors are drawn at the rows' exact positions, while
    /// <c>Virtualize</c> places rows by an estimated size. The browser reports the vertical and horizontal view in one
    /// call per scroll, so a scroll costs one round trip on Blazor Server.
    /// </para>
    /// </summary>
    [Parameter] public bool Virtual { get; set; }

    /// <summary>
    /// An axis without ends: when the visible part comes within a screen of an edge, the chart asks for a longer
    /// <see cref="Range"/> through <see cref="RangeChanged"/> (use <c>@bind-Range</c>) and keeps the same moment in view when
    /// it grows on the left. The unit is not stretched to fill the width - the axis grows instead.
    /// </summary>
    [Parameter] public bool Endless { get; set; }

    /// <summary>Raised with a longer range when an <see cref="Endless"/> axis needs more time; the consumer loads data for it and sets <see cref="Range"/>.</summary>
    [Parameter] public EventCallback<GanttSpan> RangeChanged { get; set; }

    /// <summary>Width of the row-header column as a CSS length.</summary>
    [Parameter] public string SideWidth { get; set; } = "16rem";

    /// <summary>Lets the user drag the right edge of the row-header column.</summary>
    [Parameter] public bool ResizableSide { get; set; }

    /// <summary>
    /// Width the row-header column returns to on reset (Home on the separator, or a double click on it); <see cref="SideWidth"/> when null.
    /// </summary>
    [Parameter] public string? DefaultSideWidth { get; set; }

    /// <summary>Raised with the new row-header width as a CSS length in pixels when the user has dragged the edge, used a key on it or a step.</summary>
    [Parameter] public EventCallback<string> SideWidthChanged { get; set; }

    /// <summary>Definite height of the chart's scroll area as a CSS length (for example "32rem" or "70vh"). When set
    /// the chart takes that height and scrolls within it; with <see cref="ResizablePanels"/> the panes split it.
    /// Null keeps the content height capped by the <c>--flare-gantt-max-height</c> token.</summary>
    [Parameter] public string? Height { get; set; }

    /// <summary>
    /// Lays the panels out as resizable panes sharing a definite height (give <see cref="Height"/>): each panel scrolls
    /// its rows vertically inside its own scroll area, horizontal scrolling and the time axis stay shared across all
    /// panels, and a separator between adjacent panels resizes their two neighbours by pointer or keyboard. The
    /// panes take the shares of <see cref="PanelSizes"/>, or equal shares when unset. Null/false keeps the panels
    /// stacked in one scroll area as before.
    /// </summary>
    [Parameter] public bool ResizablePanels { get; set; }

    /// <summary>Height shares of the panels in <see cref="ResizablePanels"/> mode, keyed by each panel's
    /// <c>PanelKey</c>, as fractions of the panes' height (for example 0.5 and 0.5, or 0.6 and 0.4). Panels without
    /// an entry share what is left equally. Supports two-way binding; while <see cref="PanelSizesChanged"/> is bound
    /// the caller owns the value, otherwise a resize updates the chart's own shares until this parameter changes.</summary>
    [Parameter] public IReadOnlyDictionary<string, double>? PanelSizes { get; set; }

    /// <summary>Raised after a drag or keyboard resize with the new height shares as a snapshot keyed like
    /// <see cref="PanelSizes"/>.</summary>
    [Parameter] public EventCallback<IReadOnlyDictionary<string, double>?> PanelSizesChanged { get; set; }

    /// <summary>Narrowest the row-header column may get, in pixels.</summary>
    private const double MinSidePixels = 120;

    /// <summary>Widest fallback while the browser has not reported a viewport yet.</summary>
    private const double DefaultMaxSidePixels = 1200;

    /// <summary>Largest share of the chart the row-header column may take.</summary>
    private const double SideShareOfChart = 0.7;

    /// <summary>Culture for axis captions and the first day of week; the current culture when null.</summary>
    [Parameter] public CultureInfo? Culture { get; set; }

    /// <summary>Days to shade as non-working. Used on hour and day scales.</summary>
    [Parameter] public Func<DateOnly, bool>? NonWorking { get; set; }

    /// <summary>Markers drawn across every panel, such as "today".</summary>
    [Parameter] public IEnumerable<GanttMarker>? Markers { get; set; }

    /// <summary>Regions drawn across every panel, such as a sprint window.</summary>
    [Parameter] public IEnumerable<GanttRegion>? Regions { get; set; }

    /// <summary>Key of the selected item; every panel highlights items with this key.</summary>
    [Parameter] public string? SelectedKey { get; set; }

    /// <summary>Raised when the selection changes.</summary>
    [Parameter] public EventCallback<string?> SelectedKeyChanged { get; set; }

    /// <summary>Read-only overview without the row-header column, for dashboards and cards.</summary>
    [Parameter] public bool Compact { get; set; }

    /// <summary>Content of the top-left corner above the row headers.</summary>
    [Parameter] public RenderFragment? Corner { get; set; }

    /// <summary>The panels.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Accessible name of the whole timeline.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Gantt.Root;

    private readonly List<IGanttPanel> _panels = [];
    private IReadOnlyList<GanttTick> _ticks = [];
    private IReadOnlyList<GanttTick> _major = [];
    private HashSet<DateOnly> _nonWorkingDays = [];
    private string? _selected;
    private string? _selectedParameter;
    private ElementReference _root;
    private GanttScaleRegion? _scaleRegion;
    private IGanttView? _browser;
    // True while AttachAsync is in flight: _browser is still null then, and a render arriving during the
    // module import must not start a second attach - two startDrag listeners duplicate every gesture.
    private bool _attaching;
    // The flags the attached script was given; a change means the script has to be attached again.
    private bool? _jsVirtualize;
    private bool? _jsEndless;
    private DotNetObjectReference<FlareGantt>? _self;
    private DateTime? _pendingScroll;
    private string? _pendingFocus;
    private double _available;
    private string? _side;
    private string? _sideParameter;
    private string? _sideDefault;
    private readonly Dictionary<string, (double From, double To)> _visible = [];
    /// <summary>Number of panels the browser has reported a visible window for. Internal diagnostic for tests.</summary>
    internal int VisibleWindows => _visible.Count;
    private (double Left, double Width)? _view;
    private (double From, double To)? _drawn;
    // Width of the chart reported by the browser: the cap of the row-header column. Zero until it has been measured.
    private double _box;
    private GanttSpan? _requested;
    private GanttSpan? _lastRange;
    private bool _axisBuilt;
    private GanttScale _lastScale;
    private CultureInfo? _axisCulture;
    private Func<DateOnly, bool>? _lastNonWorking;
    private bool? _virtualizeSeen;
    private double _pendingShift;
    private string? _heightParameter;
    private string? _scrollStyle;

    /// <summary>The axis built from <see cref="Range"/>, <see cref="Scale"/> and <see cref="Culture"/>.</summary>
    public GanttAxis Axis { get; private set; } = new(new GanttSpan(DateTime.Today, DateTime.Today.AddDays(1)), GanttScale.Day);

    /// <summary>Width of one axis unit as drawn: <see cref="UnitWidth"/>, or wider when <see cref="FillWidth"/> stretches the axis.</summary>
    public double EffectiveUnitWidth => FillWidth && !Endless && _available > 0 && Axis.Units > 0
        ? Math.Max(UnitWidth, Math.Floor(_available / Axis.Units * 100) / 100)
        : UnitWidth;

    /// <summary>Width of the time area in pixels.</summary>
    public double Width => Axis.Units * EffectiveUnitWidth;

    /// <summary>The selected item key.</summary>
    public string? Selected => _selected;

    /// <summary>Non-working stretches of the range, merged; empty unless the scale is hours or days.</summary>
    public IReadOnlyList<GanttSpan> NonWorkingSpans { get; private set; } = [];

    // The visible sets are filtered once per drawn window and data change, not once per render: the
    // axis can hold hundreds of ticks while a drag re-renders the chart many times. They are read
    // through the properties below, because the scale region and the panels re-render on their own
    // when the scroll moves the drawn window, without the chart rendering again.
    private (double From, double To)? _visibleKey;
    private double _visibleUnitWidth = double.NaN;
    private bool _visibleVirtualize;
    private IReadOnlyList<GanttTick>? _visibleTicksSource;
    private IReadOnlyList<GanttTick>? _visibleMajorSource;
    private IReadOnlyList<GanttSpan>? _visibleNonWorkingSource;
    private IEnumerable<GanttRegion>? _visibleRegionsSource;
    private IEnumerable<GanttMarker>? _visibleMarkersSource;
    private IReadOnlyList<GanttTick> _visibleTicks = [];
    private IReadOnlyList<GanttTick> _visibleMajor = [];
    private IReadOnlyList<GanttSpan> _visibleNonWorking = [];
    private List<GanttAxisCaption> _visibleCaptions = [];

    /// <summary>Header cells within the drawn window, shared with the panels' grid lines.</summary>
    internal IReadOnlyList<GanttTick> VisibleTicks
    {
        get { EnsureVisible(); return _visibleTicks; }
    }

    private IReadOnlyList<GanttTick> VisibleMajor
    {
        get { EnsureVisible(); return _visibleMajor; }
    }

    private List<GanttAxisCaption> VisibleCaptions
    {
        get { EnsureVisible(); return _visibleCaptions; }
    }

    /// <summary>Non-working spans within the drawn window. Internal so the panel reuses the root's cache.</summary>
    internal IReadOnlyList<GanttSpan> VisibleNonWorkingSpans
    {
        get { EnsureVisible(); return _visibleNonWorking; }
    }

    /// <summary>Number of visible-set rebuilds. Internal diagnostic for performance tests.</summary>
    internal int VisibleRebuilds { get; private set; }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // The script captures the flags in its listeners, so turning Virtualize or Endless on after mounting has to
        // reattach it. Compact has no scroll region to watch; a chart that leaves Compact attaches on that render.
        if (!Compact && !_attaching && (_browser is null || _jsVirtualize != Virtual || _jsEndless != Endless))
        {
            _attaching = true;
            try
            {
                if (_browser is not null) await _browser.DisposeAsync();
                _browser = null;
                _self ??= DotNetObjectReference.Create(this);
                _jsVirtualize = Virtual;
                _jsEndless = Endless;
                _browser = await GanttJs.AttachAsync(_root, _self, Virtual, Endless);
            }
            finally
            {
                _attaching = false;
            }
        }
        // An endless axis may have grown while the module was still attaching: what waited is applied once it is here.
        await ApplyPending();
        // Panels register and leave during a child render; the chart lays their shares out on the next render,
        // when every panel of the batch is known.
        if (_panelsDirty)
        {
            _panelsDirty = false;
            StateHasChanged();
        }
    }

    // A scroll asked for (when its moment is on the axis) or the shift left by growth on the left; one of them.
    private async Task ApplyPending()
    {
        if (_browser is null) return;
        if (_pendingScroll is { } moment && moment >= Range.Start && moment < Range.End)
        {
            _pendingScroll = null;
            _pendingShift = 0;
            _requested = null;
            await _browser.ScrollToAsync(X(moment));
        }
        else if (_pendingShift != 0)
        {
            var shift = _pendingShift;
            _pendingShift = 0;
            _requested = null;
            await _browser.ShiftAsync(shift);
        }
        if (_pendingFocus is { } key)
        {
            _pendingFocus = null;
            await _browser.FocusItemAsync(key);
        }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_browser is not null) await _browser.DisposeAsync();
        _self?.Dispose();
        await base.DisposeAsync();
    }

    /// <summary>True when <paramref name="day"/> is shaded as non-working.</summary>
    public bool IsNonWorking(DateOnly day) => _nonWorkingDays.Contains(day);

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        // The width a reset returns to follows the parameters: a changed default or width reaches Home and
        // double click, instead of the value the chart happened to mount with.
        _sideDefault = DefaultSideWidth ?? SideWidth;
        // A drawn window belongs to a virtualized session: turning Virtualize off returns to the whole
        // axis, and turning it on again waits for the freshly attached script to report the view.
        if (_virtualizeSeen != Virtual)
        {
            _virtualizeSeen = Virtual;
            _drawn = null;
        }
        var culture = Culture ?? FormattingCulture;
        // A parent re-render sets the same parameters again; rebuilding the axis and its ticks then would
        // invalidate the visible sets for data that did not change.
        var axisChanged = !_axisBuilt || _lastRange != Range || _lastScale != Scale || !ReferenceEquals(culture, _axisCulture);
        if (axisChanged)
        {
            var before = Axis;
            Axis = new GanttAxis(Range, Scale, culture);
            if (_lastRange is { } last && last != Range)
            {
                // The axis grew on the left: everything moved right by the added width; the scroll follows after rendering.
                if (Range.Start < last.Start && before.Scale == Scale)
                {
                    var shift = Axis.Offset(last.Start) * EffectiveUnitWidth;
                    _pendingShift += shift;
                    if (_drawn is { } drawn) _drawn = (drawn.From + shift, drawn.To + shift);
                    if (_view is { } view) _view = (view.Left + shift, view.Width);
                }
                else _requested = null;
            }
            _ticks = Axis.Ticks();
            _major = Axis.MajorTicks();
            _axisBuilt = true;
            _lastScale = Scale;
            _axisCulture = culture;
        }
        _lastRange = Range;
        // The parameter wins only when it changes, so an uncontrolled chart keeps the selection made inside it.
        if (SelectedKey != _selectedParameter) _selected = _selectedParameter = SelectedKey;
        // The same for the column width: a dragged width stays until the parameter itself changes.
        if (SideWidth != _sideParameter) _side = _sideParameter = SideWidth;
        if (axisChanged || !ReferenceEquals(NonWorking, _lastNonWorking))
        {
            _lastNonWorking = NonWorking;
            _nonWorkingDays = [];
            var spans = new List<GanttSpan>();
            if (NonWorking is not null && Scale is GanttScale.Hour or GanttScale.Day && Range.End > Range.Start)
            {
                for (var day = DateOnly.FromDateTime(Range.Start); day.ToDateTime(TimeOnly.MinValue) < Range.End; day = day.AddDays(1))
                {
                    if (!NonWorking(day)) continue;
                    _nonWorkingDays.Add(day);
                    var span = GanttSpan.Day(day);
                    if (spans.Count > 0 && spans[^1].End == span.Start) spans[^1] = spans[^1] with { End = span.End };
                    else spans.Add(span);
                }
            }
            NonWorkingSpans = spans;
        }
        if (_heightParameter != Height)
        {
            _heightParameter = Height;
            var clean = GanttFormat.SafeLength(Height);
            _scrollStyle = clean is null ? null : $"height:{clean}";
        }
        if (_lastResizablePanels != ResizablePanels)
        {
            _lastResizablePanels = ResizablePanels;
            _panelsDirty = true;
        }
        ApplyPanelSizes();
    }

    /// <summary>Selects <paramref name="key"/> (or clears with null) and refreshes every panel.</summary>
    public async Task Select(string? key)
    {
        if (_selected == key) return;
        _selected = key;
        await SelectedKeyChanged.InvokeAsync(key);
        // The selection paints a class on the bar at render time; it changes nothing in the row layout.
        foreach (var panel in _panels.ToArray()) panel.RefreshView();
    }

    /// <summary>A bar the user moved or resized with the pointer, reported by the browser once the gesture ends.</summary>
    /// <param name="panel">Id of the panel the bar belongs to.</param>
    /// <param name="key">Key of the item.</param>
    /// <param name="action">What the gesture did: Move, ResizeStart or ResizeEnd.</param>
    /// <param name="units">Whole axis units the start, the end or both moved by.</param>
    /// <param name="rowKey">Row the pointer was over at the end of a move, or null.</param>
    [JSInvokable]
    public Task BarDragged(string panel, string key, string action, int units, string? rowKey) =>
        Enum.TryParse<GanttEditAction>(action, out var edit) && _panels.FirstOrDefault(p => p.Id == panel) is { } owner
            ? owner.DraggedAsync(key, edit, units, rowKey)
            : Task.CompletedTask;

    /// <summary>A link the user drew with the pointer from one bar to another, reported by the browser.</summary>
    /// <param name="panel">Id of the panel the bars belong to.</param>
    /// <param name="fromKey">Key of the predecessor.</param>
    /// <param name="toKey">Key of the successor.</param>
    [JSInvokable]
    public Task LinkDragged(string panel, string fromKey, string toKey) =>
        _panels.FirstOrDefault(p => p.Id == panel) is { } owner ? owner.LinkedAsync(fromKey, toKey) : Task.CompletedTask;

    /// <summary>Moves the keyboard focus to the bar of <paramref name="key"/>, if it is drawn.</summary>
    // A request made before the module is attached waits for it, so a bar moved from the keyboard keeps the focus.
    internal ValueTask FocusItemAsync(string key)
    {
        if (_browser is not null) return _browser.FocusItemAsync(key);
        _pendingFocus = key;
        return ValueTask.CompletedTask;
    }


    /// <summary>Rebuilds the row layout of every panel and re-renders them. Call it after mutating the
    /// data handed to the panels in place (an item's fields, a list element, child rows) or when a
    /// projection callback now returns another result for the same data; a new collection instance or
    /// a changed parameter rebuilds the panel on its own.</summary>
    public void Refresh()
    {
        foreach (var panel in _panels.ToArray()) panel.Refresh();
    }

    private string RootClass => (Compact, ResizablePanels) switch
    {
        (true, true) => BuildCssClass(Css.Classes.Gantt.Compact, Css.Classes.Gantt.PanelsMode),
        (true, false) => BuildCssClass(Css.Classes.Gantt.Compact),
        (false, true) => BuildCssClass(Css.Classes.Gantt.PanelsMode),
        _ => BuildCssClass()
    };

    private string RootStyle => $"--_gantt-side:{(Compact ? "0px" : SideLength)};{Style}";

    private string? ScrollStyle => _scrollStyle;

    /// <summary>Widest the row-header column may get, so the axis stays on screen beside it; endless until the
    /// browser reports the chart box, where nothing is capped.</summary>
    private double SideCap => _box <= 0 ? double.PositiveInfinity : Math.Max(MinSidePixels, _box * SideShareOfChart);

    /// <summary>Row-header width that takes effect: the requested length until the chart is narrower than it,
    /// and the cap after that.</summary>
    private double SideEffectivePixels => Math.Min(SidePixels, SideCap);

    /// <summary>
    /// Width of the row-header column as it goes into the style. A length that fits the chart is passed through
    /// untouched (so nothing changes on a wide screen); a wider one is capped with <c>min()</c>, which every
    /// consumer of <c>--_gantt-side</c> sees at once - the column and the offset of the axis alike.
    /// </summary>
    private string SideLength
    {
        get
        {
            var side = _side ?? SideWidth;
            return ParseLength(side) is { } pixels && pixels <= SideCap ? side : $"min({side}, {Math.Round(SideCap)}px)";
        }
    }

    private string TickClass(GanttTick tick) =>
        Scale is GanttScale.Day && _nonWorkingDays.Contains(DateOnly.FromDateTime(tick.Span.Start))
            ? $"{Css.Classes.Gantt.Tick} {Css.Classes.Gantt.TickNonWorking}"
            : Css.Classes.Gantt.Tick;
}
