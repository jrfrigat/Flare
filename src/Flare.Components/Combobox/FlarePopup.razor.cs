using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>
/// The anchored dropdown panel for the select family (see the markup partial for the rationale). Owns the
/// fixed-position anchoring and the single unified dismissal handler through <see cref="IOverlayJsService"/>,
/// so no shell re-implements the open/position/dismiss lifecycle or a blur timer.
/// </summary>
public partial class FlarePopup
{
    [Inject] private IOverlayJsService Overlay { get; set; } = default!;
    [Inject] private IPanelResizeJsService PanelResize { get; set; } = default!;

    /// <inheritdoc />
    protected override string ComponentCssClass => string.Empty;

    /// <summary>Whether the panel is open (rendered + positioned).</summary>
    [Parameter] public bool Open { get; set; }

    /// <summary>The element the panel is positioned under (the trigger).</summary>
    [Parameter, EditorRequired] public ElementReference Anchor { get; set; }

    /// <summary>The widget root used for dismissal containment (interactions inside it do not dismiss).</summary>
    [Parameter, EditorRequired] public ElementReference DismissRoot { get; set; }

    /// <summary>Invoked when a pointer-down outside the widget or a focus-out escaping it should dismiss.</summary>
    [Parameter] public EventCallback OnDismiss { get; set; }

    /// <summary>
    /// Keeps the panel at least as wide as the anchor (default true). It still grows past that when
    /// an option needs the room, since a list that clipped its own values would hide the very thing
    /// being chosen; it never grows past the viewport.
    /// </summary>
    [Parameter] public bool MatchWidth { get; set; } = true;

    /// <summary>Lets the user resize the panel from a focusable bottom-right grip. The chosen size
    /// wins over the theme or <c>MaxHeight</c> cap for the time the panel stays open; the placement
    /// engine still keeps it inside the visible room.</summary>
    [Parameter] public bool Resizable { get; set; }

    // The panel CSS class is the inherited FlareComponentBase.Class.

    /// <summary>The panel content (typically a <c>FlareOptionList</c>).</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private ElementReference _panel;
    private ElementReference _resizerRef;
    private bool _resizeRegistered;
    private bool _requestedResizable;
    private readonly string _id = $"flare-popup-{Guid.NewGuid():N}";
    // Placement is the shared anchored layer's; this component adds only the dismissal around it.
    private readonly AnchoredLayer _layer = new();
    private DotNetObjectReference<FlarePopup>? _selfRef;
    private bool _registered;
    private bool _ready;
    private Task? _pendingSync;
    private bool _requestedOpen;
    private bool _requestedMatchWidth;
    private string? _requestedAnchorId;
    private string? _requestedStyle;
    private long _syncGeneration;
    private bool _disposed;

    /// <summary>The panel element, for callers that need to measure or focus it.</summary>
    public ElementReference Panel => _panel;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        if (!Open || !_requestedOpen) _ready = false;
    }

    /// <inheritdoc />
    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed) return Task.CompletedTask;
        var open = Open;
        var matchWidth = MatchWidth;
        var anchorId = Anchor.Id;
        var style = Style;
        // Placement inputs are not part of the open/close state: MatchWidth, the anchor or the resize
        // switch can change while the panel stays open, and the panel has to follow without a reopen.
        var optionsChanged = matchWidth != _requestedMatchWidth || anchorId != _requestedAnchorId
            || Resizable != _requestedResizable;
        // A caller style (a user-resized panel, a value-driven width) is written as the style
        // ATTRIBUTE by Blazor, which replaces every inline property the placement engine wrote.
        // Re-place after such a render; without it the panel drops from fixed back to its resting
        // absolute position - inside the header it was meant to escape.
        var styleChanged = !string.Equals(style, _requestedStyle, StringComparison.Ordinal);
        if (_pendingSync is not { IsCompleted: false } && open == _requestedOpen && open == _registered
            && !optionsChanged && !styleChanged)
            return Task.CompletedTask;
        if (open != _requestedOpen) _syncGeneration++;
        _requestedOpen = open;
        _requestedMatchWidth = matchWidth;
        _requestedAnchorId = anchorId;
        _requestedResizable = Resizable;
        _requestedStyle = style;
        var generation = _syncGeneration;
        // Focus and parameter changes can render again while placement or dismissal is awaiting JS.
        // Queue the complete lifecycle, keeping the element belonging to each opening.
        return _pendingSync = _pendingSync is { IsCompleted: false } pending
            ? SyncAfterAsync(pending, generation, open, Anchor, _panel, DismissRoot, MatchWidth, styleChanged)
            : SyncCoreAsync(generation, open, Anchor, _panel, DismissRoot, MatchWidth, styleChanged);
    }

    private async Task SyncAfterAsync(Task pending, long generation, bool open, ElementReference anchor,
        ElementReference panel, ElementReference dismissRoot, bool matchWidth, bool styleChanged)
    {
        await pending;
        await SyncCoreAsync(generation, open, anchor, panel, dismissRoot, matchWidth, styleChanged);
    }

    private async Task SyncCoreAsync(long generation, bool open, ElementReference anchor,
        ElementReference panel, ElementReference dismissRoot, bool matchWidth, bool styleChanged)
    {
        // A queued close must release the old element even when a newer opening is already requested.
        if (_disposed || (open && generation != _syncGeneration)) return;
        // The layer itself re-places when its options changed, so it decides whether this is a no-op.
        var wasPlaced = _layer.Placed;
        await _layer.SyncAsync(Overlay, open, anchor, panel, new AnchoredPanelOptions { MatchWidth = matchWidth });
        if (open && styleChanged && wasPlaced)
            await _layer.ForceAsync(Overlay, anchor, panel, new AnchoredPanelOptions { MatchWidth = matchWidth });
        // The grip exists only while the panel is placed; registering it before placement would hand
        // the gesture an element the engine has not positioned yet.
        await SyncResizeAsync();
        if (_disposed || (open && generation != _syncGeneration) || open == _registered) return;
        try
        {
            if (open)
            {
                _selfRef ??= DotNetObjectReference.Create(this);
                await Overlay.RegisterDismissAsync(_id, dismissRoot, _selfRef, nameof(DismissFromJs));
                // The open popup owns Escape while it is registered, so a dialog around it stays open.
                await Overlay.PushPopupLayerAsync(_id, _selfRef, nameof(DismissFromJs));
                _registered = true;
                if (!_disposed && generation == _syncGeneration && Open)
                {
                    _ready = true;
                    StateHasChanged();
                }
            }
            else
            {
                await Overlay.RemovePopupLayerAsync(_id);
                await Overlay.RemoveDismissAsync(_id);
                _registered = false;
            }
        }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    /// <summary>Scrolls the option element with <paramref name="optionId"/> into view within the panel.</summary>
    /// <param name="optionId">The option element id to reveal.</param>
    public async ValueTask ScrollOptionIntoViewAsync(string optionId)
    {
        try { await Overlay.ScrollIntoViewAsync(optionId); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    /// <summary>Invoked from JS when a pointer-down outside the widget or a focus-out escaping it occurs.</summary>
    [JSInvokable]
    public Task DismissFromJs() => OnDismiss.InvokeAsync();

    // Reconciles the shared resize gesture with the current parameters: the grip exists only while the
    // panel is open, placed and Resizable, and a parameter change while it stays open must follow.
    private async Task SyncResizeAsync()
    {
        if (_disposed) return;
        if (!Open || !Resizable || !_layer.Placed)
        {
            if (!_resizeRegistered) return;
            _resizeRegistered = false;
            try { await PanelResize.RemoveAsync(_resizerRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            return;
        }

        if (_resizeRegistered) return;
        try
        {
            await PanelResize.RegisterAsync(_resizerRef, _panel);
            _resizeRegistered = true;
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        if (_pendingSync is { IsCompleted: false } pending) await pending;
        if (_resizeRegistered)
        {
            _resizeRegistered = false;
            try { await PanelResize.RemoveAsync(_resizerRef); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        if (_registered)
        {
            try { await Overlay.RemovePopupLayerAsync(_id); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            try { await Overlay.RemoveDismissAsync(_id); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        await _layer.ReleaseAsync(Overlay);
        _selfRef?.Dispose();
        await base.DisposeAsync();
    }
}
