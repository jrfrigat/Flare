namespace Flare.Components;

/// <summary>
/// A component that takes part in a drag context's keyboard gesture without being a
/// <see cref="FlareDraggable"/>: an externally draggable tree item renders its own <c>li</c> and
/// registers its payload with the enclosing context, but needs the same slot walk and drop reporting.
/// A struct so forwarding a key allocates nothing.
/// </summary>
internal readonly struct DragSource
{
    private readonly FlareDraggable? _draggable;
    private readonly FlareTreeItem? _treeItem;

    public DragSource(FlareDraggable draggable)
    {
        _draggable = draggable;
        _treeItem = null;
    }

    public DragSource(FlareTreeItem treeItem)
    {
        _draggable = null;
        _treeItem = treeItem;
    }

    /// <summary>Whether this source is a tree item, whose plain keys already belong to the tree.</summary>
    public bool IsTreeItem => _treeItem is not null;

    public string Id => _draggable is not null ? _draggable.ItemId : _treeItem!.DragId;

    public string Group => _draggable is not null ? _draggable.GroupName : _treeItem!.ExternalDragGroupName;

    public bool Disabled => _draggable?.Disabled == true;

    public void SetPicked(bool picked)
    {
        if (_draggable is not null) _draggable.SetPicked(picked);
        else _treeItem!.SetExternalPicked(picked);
    }

    public bool SameAs(DragSource other) =>
        ReferenceEquals(_draggable, other._draggable) && ReferenceEquals(_treeItem, other._treeItem);
}
