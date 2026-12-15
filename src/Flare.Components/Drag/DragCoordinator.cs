using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components;

/// <summary>
/// One drag context's place in the enclosing-context chain. A component resolves the context that
/// owns its group by walking from the nearest enclosing context outward.
/// </summary>
internal sealed class DragContextScope
{
    public DragContextScope(DragCoordinator coordinator, DragContextScope? parent)
    {
        Coordinator = coordinator;
        Parent = parent;
    }

    public DragCoordinator Coordinator { get; }

    /// <summary>The context this one sits inside; updated when the surrounding render tree changes.</summary>
    public DragContextScope? Parent { get; set; }

    /// <summary>
    /// Returns the nearest coordinator in this chain whose group matches <paramref name="group"/>.
    /// A null group means the nearest context; when no enclosing context declares the group, the
    /// nearest context keeps the item, which is how an explicit group override inside one context
    /// has always behaved.
    /// </summary>
    public DragCoordinator Resolve(string? group)
    {
        if (group is null) return Coordinator;

        for (var scope = this; scope is not null; scope = scope.Parent)
            if (string.Equals(scope.Coordinator.Group, group, StringComparison.Ordinal))
                return scope.Coordinator;

        return Coordinator;
    }
}

/// <summary>
/// The registry behind one <see cref="FlareDragContext{TPayload}"/>, reached through its
/// <see cref="DragContextScope"/>. Non-generic on purpose: it is what lets <see cref="FlareDraggable"/>
/// and <see cref="FlareDropZone"/> stay non-generic in markup, so a zone that carries no payload of its
/// own never has to spell out a type argument it cannot infer. The payload type is enforced where it is
/// declared and where it is consumed - on the context and on its <c>OnDrop</c>.
///
/// It holds no in-flight drag state. While the pointer is moving, the browser owns the gesture (see
/// <c>flare-dragdrop.js</c>); this side is asked two questions per drag, at the start and at the drop.
/// </summary>
internal sealed class DragCoordinator
{
    private readonly Dictionary<string, FlareDraggable> _items = new(StringComparer.Ordinal);
    private Dictionary<string, object?>? _sources;
    private readonly Dictionary<string, FlareDropZone> _zones = new(StringComparer.Ordinal);

    /// <summary>The context's group, inherited by any draggable or zone that does not name its own.</summary>
    public string Group { get; set; } = "";

    /// <summary>Whether items are focusable and reorderable from the keyboard.</summary>
    public bool Keyboard { get; set; }

    /// <summary>The context's key handler. An item forwards its own keydown here rather than deciding
    /// anything: the move is between items, and only the context can see all of them.</summary>
    public Func<DragSource, KeyboardEventArgs, Task>? ItemKey { get; set; }

    /// <summary>Answers whether a source is the one the keyboard gesture currently holds.</summary>
    public Func<DragSource, bool>? IsKeyboardPicked { get; set; }

    /// <summary>Registered zones, for the "which targets accept this item" answer.</summary>
    public IEnumerable<FlareDropZone> Zones => _zones.Values;

    public void RegisterItem(FlareDraggable item) => _items[item.ItemId] = item;

    // External sources (a tree's own rows when it joins an enclosing context) have no FlareDraggable
    // component to look up, so they hand their payload over under their drag id instead. The map stays
    // absent until one registers: a context that never receives external sources pays nothing for them.
    public void RegisterSource(string id, object? payload) =>
        (_sources ??= new(StringComparer.Ordinal))[id] = payload;

    public void UnregisterSource(string id)
    {
        if (_sources is null || !_sources.Remove(id)) return;
        if (_sources.Count == 0) _sources = null;
    }

    public bool TrySource(string? id, out object? payload)
    {
        payload = null;
        return id is not null && _sources is not null && _sources.TryGetValue(id, out payload);
    }

    // The key is passed in rather than read back off the component: an item whose Id parameter changed
    // has to be removed under the id it was REGISTERED with, not the one it now reports.
    // The reference check guards the other order of events - when a list is re-keyed the replacement
    // registers before the old component is disposed, and an unguarded remove would delete it.
    public void UnregisterItem(FlareDraggable item, string key)
    {
        if (_items.TryGetValue(key, out var current) && ReferenceEquals(current, item))
            _items.Remove(key);
    }

    public void RegisterZone(FlareDropZone zone) => _zones[zone.Target] = zone;

    public void UnregisterZone(FlareDropZone zone, string key)
    {
        if (_zones.TryGetValue(key, out var current) && ReferenceEquals(current, zone))
            _zones.Remove(key);
    }

    public FlareDraggable? Item(string? id) =>
        id is not null && _items.TryGetValue(id, out var item) ? item : null;

    public FlareDropZone? Zone(string? target) =>
        target is not null && _zones.TryGetValue(target, out var zone) ? zone : null;
}
