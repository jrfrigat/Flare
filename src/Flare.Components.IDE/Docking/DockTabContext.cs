namespace Flare.Components.IDE;

/// <summary>Describes the tab whose context menu is open and exposes the workspace actions for it.</summary>
public sealed class DockTabContext
{
    private readonly FlareDockWorkspace _workspace;

    internal DockTabContext(FlareDockWorkspace workspace, DockItem item, DockGroup group, bool canClose, bool canSplit)
    {
        _workspace = workspace;
        Item = item;
        Group = group;
        CanClose = canClose;
        CanSplit = canSplit;
    }

    /// <summary>Gets the catalog key of the tab.</summary>
    public string Key => Item.Key;

    /// <summary>Gets the tab presentation entry.</summary>
    public DockItem Item { get; }

    /// <summary>The group the tab belongs to when the menu opened.</summary>
    public DockGroup Group { get; }

    /// <summary>Gets whether the workspace currently offers closing this tab.</summary>
    public bool CanClose { get; }

    /// <summary>Gets whether the workspace currently offers splitting this tab into a new group.</summary>
    public bool CanSplit { get; }

    /// <summary>Closes the tab. Does nothing when <see cref="CanClose"/> is false.</summary>
    public Task CloseAsync() => CanClose ? _workspace.CloseContextTabAsync(this) : Task.CompletedTask;

    /// <summary>Moves the tab into a new group beside its current group. Does nothing when
    /// <see cref="CanSplit"/> is false.</summary>
    /// <param name="axis">The axis of the new split; horizontal places the groups side by side.</param>
    public Task SplitAsync(DockAxis axis) => CanSplit ? _workspace.SplitContextTabAsync(this, axis) : Task.CompletedTask;
}
