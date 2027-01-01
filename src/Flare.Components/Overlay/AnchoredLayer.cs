using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>
/// The open/close half of an anchored floating panel, for a component that owns its own markup.
///
/// Every popup in the library has the same lifecycle - position and raise it into the top layer when it
/// opens, release it when it closes or the component goes away - and the same three interop exceptions
/// to swallow. Written once here, a component adds a field and one call in
/// <c>OnAfterRenderAsync</c> instead of fifteen lines that have to agree with fourteen other copies.
///
/// It is the only caller of the placement interop in the library: dismissal (FlarePopup, the colour picker),
/// modal focus (the date and time pickers' popup) and a moving tooltip (the chart) are added around it, so
/// every panel gets the same side choice, viewport clamp and height cap.
///
/// It deliberately does NOT own the elements. An <see cref="ElementReference"/> captured by a parent and
/// passed down as a parameter is a render behind, so the panel has to be declared by the component that
/// shows it; only the lifecycle is shared.
/// </summary>
internal sealed class AnchoredLayer
{
    private readonly string _id = $"flare-layer-{Guid.NewGuid():N}";
    private bool _placed;
    // The inputs that decide where the panel lands, stored field by field rather than as a signature
    // string: a parameter change while open has to reach the browser, while an unchanged render must
    // cost neither a string allocation nor a round trip.
    private string? _panelId;
    private string? _anchorKey;
    private bool _anchorById;
    private AnchoredPanelOptions? _options;

    /// <summary>Whether the panel is currently positioned and held in the top layer.</summary>
    public bool Placed => _placed;

    /// <summary>
    /// Brings the layer in line with <paramref name="open"/>: positions and raises the panel on the
    /// render that opened it, releases it on the one that closed it, and does nothing in between.
    /// </summary>
    /// <param name="overlay">The overlay interop service.</param>
    /// <param name="open">Whether the panel is showing.</param>
    /// <param name="anchor">The element the panel is placed against.</param>
    /// <param name="panel">The panel element.</param>
    /// <param name="options">Placement options; the defaults place the panel below the anchor.</param>
    public ValueTask SyncAsync(IOverlayJsService overlay, bool open,
        ElementReference anchor, ElementReference panel, AnchoredPanelOptions? options = null)
        => SyncCoreAsync(overlay, open, byId: false, panel, anchor, anchorElementId: null, options);

    /// <summary>
    /// Same, with the anchor named by its DOM id - for a panel whose anchor is one of many rendered in
    /// a loop, where a captured reference holds whichever one rendered last.
    /// </summary>
    /// <param name="overlay">The overlay interop service.</param>
    /// <param name="open">Whether the panel is showing.</param>
    /// <param name="anchorElementId">The <c>id</c> attribute of the anchor element.</param>
    /// <param name="panel">The panel element.</param>
    /// <param name="options">Placement options; the defaults place the panel below the anchor.</param>
    public ValueTask SyncByIdAsync(IOverlayJsService overlay, bool open,
        string anchorElementId, ElementReference panel, AnchoredPanelOptions? options = null)
        => SyncCoreAsync(overlay, open, byId: true, panel, default, anchorElementId, options);

    /// <summary>
    /// Places the panel again even though it is already placed, for a panel that follows something that
    /// moves - a completion list on a caret. Only call it when the anchor has actually moved: the
    /// browser side re-places without leaving the top layer, but it is still a round trip.
    /// </summary>
    /// <param name="overlay">The overlay interop service.</param>
    /// <param name="anchor">The element the panel is placed against.</param>
    /// <param name="panel">The panel element.</param>
    /// <param name="options">Placement options.</param>
    public async ValueTask ForceAsync(IOverlayJsService overlay,
        ElementReference anchor, ElementReference panel, AnchoredPanelOptions? options = null)
    {
        try
        {
            await overlay.PositionAnchoredPanelAsync(_id, anchor, panel, options);
            Store(panel, byId: false, anchor.Id, options);
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private async ValueTask SyncCoreAsync(IOverlayJsService overlay, bool open, bool byId,
        ElementReference panel, ElementReference anchor, string? anchorElementId, AnchoredPanelOptions? options)
    {
        if (!open && !_placed) return;
        // Re-place an open panel whose inputs changed; the engine replaces its listeners and keeps the
        // same top-layer element, so this is a re-measure rather than a close and a reopen.
        if (open && Matches(panel, byId, anchor, anchorElementId, options)) return;
        try
        {
            if (open)
            {
                if (byId) await overlay.PositionAnchoredPanelByIdAsync(_id, anchorElementId!, panel, options);
                else await overlay.PositionAnchoredPanelAsync(_id, anchor, panel, options);
                Store(panel, byId, byId ? anchorElementId : anchor.Id, options);
            }
            else
            {
                await overlay.RemoveAnchoredPanelAsync(_id);
                _placed = false;
                _panelId = null;
                _anchorKey = null;
                _options = null;
            }
        }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }

    private void Store(ElementReference panel, bool byId, string? anchorKey, AnchoredPanelOptions? options)
    {
        _placed = true;
        _panelId = panel.Id;
        _anchorById = byId;
        _anchorKey = anchorKey;
        _options = options;
    }

    private bool Matches(ElementReference panel, bool byId, ElementReference anchor,
        string? anchorElementId, AnchoredPanelOptions? options)
    {
        if (!_placed || _anchorById != byId || _panelId != panel.Id) return false;
        var key = byId ? anchorElementId : anchor.Id;
        if (_anchorKey != key) return false;
        return OptionsEqual(_options, options);
    }

    private static bool OptionsEqual(AnchoredPanelOptions? a, AnchoredPanelOptions? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        if (a.Placement != b.Placement || a.Gap != b.Gap || a.GapToken != b.GapToken
            || a.MatchWidth != b.MatchWidth || a.TopLayer != b.TopLayer) return false;
        if (a.AnchorPoint is { } ap && b.AnchorPoint is { } bp)
        {
            if (ap.XPct != bp.XPct || ap.YPct != bp.YPct) return false;
        }
        else if (a.AnchorPoint is not null || b.AnchorPoint is not null) return false;
        if (a.AnchorOffset is { } ao && b.AnchorOffset is { } bo)
        {
            if (ao.X != bo.X || ao.Y != bo.Y) return false;
        }
        else if (a.AnchorOffset is not null || b.AnchorOffset is not null) return false;
        if (a.AnchorRect is { } ar && b.AnchorRect is { } br)
        {
            if (ar.X != br.X || ar.Y != br.Y || ar.Width != br.Width || ar.Height != br.Height) return false;
        }
        else if (a.AnchorRect is not null || b.AnchorRect is not null) return false;
        return true;
    }

    /// <summary>
    /// Releases the panel without waiting for a render, for a component being disposed. A panel whose
    /// element has already left the DOM leaves the top layer with it, so this only has to detach the
    /// listeners the placement kept alive.
    /// </summary>
    /// <param name="overlay">The overlay interop service.</param>
    public async ValueTask ReleaseAsync(IOverlayJsService overlay)
    {
        if (!_placed) return;
        _placed = false;
        _panelId = null;
        _anchorKey = null;
        _options = null;
        try { await overlay.RemoveAnchoredPanelAsync(_id); }
        catch (InvalidOperationException) { }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
    }
}
