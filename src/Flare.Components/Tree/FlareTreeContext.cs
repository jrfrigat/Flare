using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>
/// Group-wide tree state that <see cref="FlareTreeView"/> shares with every descendant
/// <see cref="FlareTreeItem"/> through a single cascading value: whether drag-and-drop is enabled, and
/// the registry an item puts itself in so a drop can name it. Per-item nesting depth stays a separate
/// <c>Level</c> cascade because it changes for each row, whereas everything here is constant for the
/// whole tree.
///
/// The drop callback and the announcement travel here for the keyboard gesture: unlike a pointer drop,
/// which the view resolves, a keyboard move starts on one item and has to reach its neighbours, so the
/// item asks this context for the sibling and raises the same callback the pointer path uses.
///
/// The registry is also the tree's keyboard model. Items register in markup order - a parent before its
/// children, siblings in the order they are written - so walking the registered roots and the children
/// of expanded items gives the visible row order without asking the DOM. The active item owns the
/// tree's single Tab stop, which is what makes the tree reachable before anything is selected.
/// </summary>
internal sealed class FlareTreeContext
{
    private readonly List<FlareTreeItem> _roots = [];
    private FlareTreeItem? _active;

    /// <summary>Whether the tree owns a drag context and reorders its items itself.</summary>
    public bool Draggable { get; set; }

    /// <summary>Whether the tree's items are drag sources in an enclosing context instead of the tree's own.</summary>
    public bool ExternalDrag { get; set; }

    /// <summary>The group of the enclosing context the items join, or null for the nearest enclosing context.</summary>
    public string? ExternalDragGroup { get; set; }

    /// <summary>Maps each item's drag id to the item it stands for.</summary>
    public required TreeDragRegistry DragRegistry { get; init; }

    /// <summary>The drop callback the pointer path raises; the keyboard path raises the same one.</summary>
    public EventCallback<TreeDropEventArgs> OnItemDrop { get; set; }

    /// <summary>Writes into the view's live region, so a keyboard move with no preview is spoken.</summary>
    public required Action<string, object[]> Announce { get; init; }

    /// <summary>Whether items offer the tree's own keyboard reorder gesture: the tree reorders itself
    /// and an owner listens for the move.</summary>
    public bool KeyboardReorder => Draggable && OnItemDrop.HasDelegate;

    /// <summary>The item that owns the tree's single Tab stop. The first registered item takes it until
    /// the user or the host moves it; a selected item wins the initial choice over an unselected one.</summary>
    public FlareTreeItem? Active
    {
        get => _active ?? _roots.FirstOrDefault();
        set => MoveActive(Active, value ?? _roots.FirstOrDefault());
    }

    /// <summary>Raised when the Tab stop moves, naming the old and the new owner. Only those two items
    /// re-render for a move: the rest of the tree keeps the same markup.</summary>
    public event Action<FlareTreeItem?, FlareTreeItem?>? ActiveChanged;

    private void MoveActive(FlareTreeItem? previous, FlareTreeItem? next)
    {
        if (ReferenceEquals(previous, next)) return;
        _active = next;
        ActiveChanged?.Invoke(previous, next);
    }

    /// <summary>Registers an item under its parent (or at the root), in markup order. The first selected
    /// item becomes the Tab stop so entering the tree lands on the current selection.</summary>
    public void Register(FlareTreeItem item, FlareTreeItem? parent)
    {
        var items = parent is null ? _roots : parent.Children;
        if (!items.Contains(item)) items.Add(item);
        var active = Active;
        if (active is null || (!active.Selected && item.Selected)) Active = item;
    }

    /// <summary>Removes an item that is no longer rendered. Losing the Tab stop hands it to the parent
    /// that remains on screen, or to the first root; losing any other item changes nothing.</summary>
    public void Unregister(FlareTreeItem item, FlareTreeItem? parent)
    {
        var items = parent is null ? _roots : parent.Children;
        var wasActive = ReferenceEquals(Active, item);
        items.Remove(item);
        if (!wasActive) return;
        // The setter would compare against the post-removal fallback; the item being removed is the
        // owner whose markup is going away, so name it as the previous owner explicitly. The next
        // owner is the parent if it stays on screen, otherwise the first remaining root.
        MoveActive(item, parent is not null && IsRegistered(parent) ? parent : _roots.FirstOrDefault());
    }

    private bool IsRegistered(FlareTreeItem item)
    {
        var siblings = item.Parent is null ? _roots : item.Parent.Children;
        return siblings.Contains(item);
    }

    /// <summary>Rows in visible order: every root, and the children of each expanded item below it.</summary>
    public List<FlareTreeItem> VisibleItems()
    {
        var result = new List<FlareTreeItem>();
        AddVisible(_roots, result);
        return result;
    }

    private static void AddVisible(List<FlareTreeItem> items, List<FlareTreeItem> result)
    {
        foreach (var item in items)
        {
            result.Add(item);
            if (item.IsExpanded) AddVisible(item.Children, result);
        }
    }
}
