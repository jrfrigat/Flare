using System.Globalization;
using Flare.Components.LikeC4;
using Flare.Components.LikeC4.Services;
using Flare.Css;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>Renders a LikeC4 architecture model with a fixed layout, zoom, flows, legend and details.</summary>
public partial class FlareLikeC4
{
    private static readonly LikeC4Model EmptyModel = new();
    private readonly LikeC4LayoutEngine _layout = new();
    private readonly string _arrowMarkerPrefix = "flc4-arrow-" + Guid.NewGuid().ToString("N")[..8];
    private ElementReference _root;
    private ILikeC4JsView? _view;
    private DotNetObjectReference<FlareLikeC4>? _dotNetReference;
    private LikeC4StyleResolver _styles = new(EmptyModel);
    private LikeC4Model? _model;
    private LikeC4Scene _scene = LikeC4Scene.Empty(EmptyModel);
    private string? _lastSource;
    private LikeC4Model? _lastModelInput;
    private bool _sourceModelActive;
    private string? _parseError;
    private string? _viewId;
    private string? _lastViewId;
    private string? _flowId;
    private string? _lastFlowId;
    private string? _focusId;
    private string? _lastFocusIdInput;
    private readonly List<string> _focusHistory = [];
    private LikeC4View? _activeView;
    private LikeC4DynamicView? _activeFlow;
    private string? _layoutViewId;
    private string? _layoutFlowId;
    private string? _layoutFocusId;
    private int? _layoutMaxDepth;
    private LikeC4Selection _selection = LikeC4Selection.None;
    private LikeC4Selection? _lastSelectionInput;
    private LikeC4SceneEdge? _selectedEdge;
    private readonly HashSet<string> _relatedNodes = new(StringComparer.Ordinal);
    private bool _pendingFit = true;
    private bool _attachedAttempted;
    private bool _disposed;
    private double _zoom = 1d;
    private IReadOnlyList<LikeC4ZoomLevel> _levels = [];
    private IReadOnlyList<LikeC4ZoomLevel>? _levelsInput;
    private CultureInfo? _levelsCulture;
    private string _zoomThresholds = string.Empty;
    private int _levelIndex;
    private bool _legendVisible = true;
    private bool _lastShowLegend = true;
    private Dictionary<string, LikeC4SceneNode> _nodeById = new(StringComparer.Ordinal);
    private List<LikeC4SceneEdge> _edgeList = [];
    private List<string> _edgeTones = [];
    private List<LikeC4View> _viewList = [];
    private List<LikeC4DynamicView> _flowList = [];
    private readonly Dictionary<string, LikeC4Element> _elementById = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<LikeC4Relationship>> _outgoing = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<LikeC4Relationship>> _incoming = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<LikeC4DynamicView>> _flowsByElement = new(StringComparer.Ordinal);
    private readonly Dictionary<int, LikeC4SceneEdge> _edgeByStep = [];

    /// <summary>Gets or sets the LikeC4 DSL source text. Ignored when <see cref="Model"/> is supplied.</summary>
    [Parameter] public string? Source { get; set; }

    /// <summary>Gets or sets a prebuilt model. Takes precedence over <see cref="Source"/> when not null.</summary>
    [Parameter] public LikeC4Model? Model { get; set; }

    /// <summary>Gets or sets the identifier of the active static view.</summary>
    [Parameter] public string? ViewId { get; set; }

    /// <summary>Raised when the user selects another static view.</summary>
    [Parameter] public EventCallback<string?> ViewIdChanged { get; set; }

    /// <summary>Gets or sets the identifier of the active flow (dynamic view).</summary>
    [Parameter] public string? FlowId { get; set; }

    /// <summary>Raised when the user selects or clears a flow.</summary>
    [Parameter] public EventCallback<string?> FlowIdChanged { get; set; }

    /// <summary>Gets or sets the identifier of the focused element whose connections are shown.</summary>
    [Parameter] public string? FocusId { get; set; }

    /// <summary>Raised when the focused element changes.</summary>
    [Parameter] public EventCallback<string?> FocusIdChanged { get; set; }

    /// <summary>Gets or sets the current selection.</summary>
    [Parameter] public LikeC4Selection? Selection { get; set; }

    /// <summary>Raised when the user selects an element, a relationship or a flow step.</summary>
    [Parameter] public EventCallback<LikeC4Selection> SelectionChanged { get; set; }

    /// <summary>Gets or sets whether the built-in legend is available.</summary>
    [Parameter] public bool ShowLegend { get; set; } = true;

    /// <summary>Gets or sets whether the built-in details panel is rendered.</summary>
    [Parameter] public bool ShowDetails { get; set; } = true;

    /// <summary>Gets or sets whether the built-in toolbar is rendered.</summary>
    [Parameter] public bool ShowToolbar { get; set; } = true;

    /// <summary>Gets or sets the accessible name of the map viewport.</summary>
    [Parameter] public string? AriaLabel { get; set; }

    /// <summary>Gets or sets the text shown when the model has no elements.</summary>
    [Parameter] public string? EmptyText { get; set; }

    /// <summary>Gets or sets the zoom levels (detail bands) of the viewer in ascending zoom order.</summary>
    /// <remarks>When omitted or empty the viewer uses four default levels: overview, containers, components and details.</remarks>
    [Parameter] public IReadOnlyList<LikeC4ZoomLevel>? ZoomLevels { get; set; }

    /// <summary>Raised when the zoom factor changes.</summary>
    [Parameter] public EventCallback<double> ZoomChanged { get; set; }

    [Inject]
    private ILikeC4JsService JsService { get; set; } = default!;

    private IStringLocalizer<LikeC4Strings> Text => Localizer<LikeC4Strings>();

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.LikeC4.Root;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (ShowLegend != _lastShowLegend)
        {
            _lastShowLegend = ShowLegend;
            _legendVisible = ShowLegend;
        }

        EnsureLevels();
        _levelIndex = LikeC4ZoomScale.ResolveIndex(_levels, _zoom);
        if (ViewIdChanged.HasDelegate)
        {
            _viewId = ViewId;
        }
        else if (!string.Equals(ViewId, _lastViewId, StringComparison.Ordinal))
        {
            _viewId = ViewId;
        }

        _lastViewId = ViewId;
        if (FlowIdChanged.HasDelegate)
        {
            _flowId = FlowId;
        }
        else if (!string.Equals(FlowId, _lastFlowId, StringComparison.Ordinal))
        {
            _flowId = FlowId;
        }

        _lastFlowId = FlowId;
        if (FocusIdChanged.HasDelegate)
        {
            _focusId = NormalizeFocusId(FocusId);
        }
        else if (!string.Equals(FocusId, _lastFocusIdInput, StringComparison.Ordinal))
        {
            _focusId = NormalizeFocusId(FocusId);
            _focusHistory.Clear();
        }

        _lastFocusIdInput = FocusId;
        if (SelectionChanged.HasDelegate)
        {
            _selection = Selection ?? LikeC4Selection.None;
        }
        else if (!Equals(Selection, _lastSelectionInput))
        {
            _selection = Selection ?? LikeC4Selection.None;
        }

        _lastSelectionInput = Selection;
        ApplyModelInput();
        EnsureLayout();
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed || _scene.Nodes.Count == 0)
        {
            return;
        }

        if (_view is null && !_attachedAttempted)
        {
            _attachedAttempted = true;
            _dotNetReference ??= DotNetObjectReference.Create(this);
            _view = await JsService.AttachAsync(_root, _dotNetReference);
        }

        if (_view is null)
        {
            return;
        }

        if (_pendingFit)
        {
            _pendingFit = false;
            await _view.FitAsync();
        }
    }

    /// <summary>Fits the whole scene into the viewport.</summary>
    /// <returns>A task that completes when the viewport is fitted.</returns>
    public async ValueTask FitAsync()
    {
        if (_view is not null)
        {
            await _view.FitAsync();
        }
        else
        {
            _pendingFit = true;
        }
    }

    /// <summary>Centers and zooms onto an element.</summary>
    /// <param name="elementId">The element identifier.</param>
    /// <returns>A task that completes when the viewport moved.</returns>
    public async ValueTask FocusAsync(string elementId)
    {
        if (!string.IsNullOrWhiteSpace(elementId) && _view is not null)
        {
            await _view.FocusAsync(elementId);
        }
    }

    /// <summary>Switches the active static view.</summary>
    /// <param name="viewId">The view identifier, or <see langword="null"/> for all elements.</param>
    /// <returns>A task that completes when the view is applied.</returns>
    public async ValueTask SetViewAsync(string? viewId) => await ChangeViewAsync(viewId);

    /// <summary>Switches the active flow (dynamic view).</summary>
    /// <param name="flowId">The flow identifier, or <see langword="null"/> for no flow.</param>
    /// <returns>A task that completes when the flow is applied.</returns>
    public async ValueTask SetFlowAsync(string? flowId) => await ChangeFlowAsync(flowId);

    /// <summary>Shows only the connections of an element; <see langword="null"/> leaves the connections projection.</summary>
    /// <param name="elementId">The element identifier, or <see langword="null"/> to show all.</param>
    /// <returns>A task that completes when the focus projection is applied.</returns>
    public async ValueTask SetFocusAsync(string? elementId) =>
        await ChangeFocusAsync(NormalizeFocusId(elementId), remember: true, clearHistory: false);

    /// <summary>Returns to the previously focused element.</summary>
    /// <returns>A task that completes when the previous focus is applied.</returns>
    public async ValueTask FocusBackAsync()
    {
        if (_focusHistory.Count == 0)
        {
            return;
        }

        var previous = _focusHistory[^1];
        _focusHistory.RemoveAt(_focusHistory.Count - 1);
        await ChangeFocusAsync(previous, remember: false, clearHistory: false);
    }

    /// <summary>Leaves the connections projection and shows the active view again.</summary>
    /// <returns>A task that completes when the focus is cleared.</returns>
    public async ValueTask ClearFocusAsync()
    {
        _focusHistory.Clear();
        if (_focusId is null)
        {
            StateHasChanged();
            return;
        }

        await ChangeFocusAsync(null, remember: false, clearHistory: true);
    }

    /// <summary>Changes the current selection.</summary>
    /// <param name="selection">The new selection.</param>
    /// <returns>A task that completes when the selection is applied.</returns>
    public async ValueTask SelectAsync(LikeC4Selection selection)
    {
        _selection = selection ?? LikeC4Selection.None;
        UpdateSelectionCaches();
        if (SelectionChanged.HasDelegate)
        {
            await SelectionChanged.InvokeAsync(_selection);
        }

        StateHasChanged();
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_view is not null)
        {
            await _view.DisposeAsync();
            _view = null;
        }

        _dotNetReference?.Dispose();
        _dotNetReference = null;
        await base.DisposeAsync();
    }

    /// <summary>Receives the zoom factor from the browser module.</summary>
    /// <param name="zoom">The zoom factor.</param>
    /// <returns>A task that completes when the state is updated.</returns>
    [JSInvokable]
    public Task OnZoomChanged(double zoom) => InvokeAsync(async () =>
    {
        if (_disposed)
        {
            return;
        }

        _zoom = zoom;
        _levelIndex = LikeC4ZoomScale.ResolveIndex(_levels, zoom);
        EnsureLayout();
        if (ZoomChanged.HasDelegate)
        {
            await ZoomChanged.InvokeAsync(zoom);
        }

        StateHasChanged();
    });
}
