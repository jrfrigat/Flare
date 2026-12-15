using Flare.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

/// <summary>
/// The tree was the worst of the four drag surfaces: HTML5 drag-and-drop (so nothing at all on a touch
/// screen) PLUS an interop round trip on every <c>dragover</c> to ask which third of the row the cursor
/// was over - so continuous that it needed a "one measurement in flight at a time" coalescer to stay
/// usable. Those thirds are what <c>DropPlacement.Both</c> is, and the shared model resolves them in the
/// browser without asking anyone.
/// </summary>
public class TreeDragDropTests : FlareTestContext
{
    private IRenderedComponent<FlareTreeView> RenderDragTree(Action<TreeDropEventArgs> onDrop) =>
        Render<FlareTreeView>(p => p
            .Add(x => x.Draggable, true)
            .Add(x => x.OnItemDrop, EventCallback.Factory.Create(this, onDrop))
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Alpha").Add(i => i.ItemData, "alpha"))
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Beta").Add(i => i.ItemData, "beta")));

    private static string DragId(IRenderedComponent<FlareTreeView> cut, int index) =>
        cut.FindAll("li[data-flare-drag]")[index].GetAttribute("data-flare-drag")!;

    private static string RootZone(IRenderedComponent<FlareTreeView> cut) =>
        cut.Find("ul[data-flare-drop]").GetAttribute("data-flare-drop")!;

    [Fact]
    public void EveryItemIsDraggableAndTheTreeIsAZoneOfThirds()
    {
        var cut = RenderDragTree(_ => { });

        var root = cut.Find("ul[role=tree]");
        Assert.Equal("both", root.GetAttribute("data-flare-drop-placement"));
        Assert.Equal("flare-tree", root.GetAttribute("data-flare-drag-group"));

        var items = cut.FindAll("li[data-flare-drag]");
        Assert.Equal(2, items.Count);
        Assert.Contains(Css.Classes.Drag.Item, items[0].ClassName);
        Assert.Empty(cut.FindAll("[draggable]"));
    }

    [Fact]
    public void ATreeThatDoesNotDragSaysSoByOmission()
    {
        var cut = Render<FlareTreeView>(p => p
            .AddChildContent<FlareTreeItem>(ip => ip.Add(i => i.Label, "Alpha")));

        Assert.Null(cut.Find("ul[role=tree]").GetAttribute("data-flare-drop"));
        Assert.Empty(cut.FindAll("li[data-flare-drag]"));
    }

    // The thirds, which is the whole reason a tree needs Both: the same drop lands in three different
    // places depending on where in the row it was let go.
    [Theory]
    [InlineData("before", TreeDropPosition.Before)]
    [InlineData("into", TreeDropPosition.Inside)]
    [InlineData("after", TreeDropPosition.After)]
    public async Task TheThirdOfTheRowDecidesThePosition(string edge, TreeDropPosition expected)
    {
        TreeDropEventArgs? captured = null;
        var cut = RenderDragTree(a => captured = a);
        var drag = cut.FindComponent<FlareDragContext<object>>();

        await cut.InvokeAsync(() => drag.Instance.OnDropAsync(
            DragId(cut, 0), RootZone(cut), 0, edge, DragId(cut, 1)));

        Assert.NotNull(captured);
        Assert.Equal("alpha", captured!.SourceItem);
        Assert.Equal("beta", captured.TargetItem);
        Assert.Equal(expected, captured.Position);
    }

    // A drop on the empty part of a branch has no target item, and the tree's event has no way to
    // describe one - so nothing is raised, which is what the HTML5 handler did by only ever firing on
    // a row. It used to report the target as its own source when no drag was in flight; that could not
    // happen through this model, and it should never have been observable.
    [Fact]
    public async Task ADropWithNoItemUnderThePointerRaisesNothing()
    {
        TreeDropEventArgs? captured = null;
        var cut = RenderDragTree(a => captured = a);
        var drag = cut.FindComponent<FlareDragContext<object>>();

        await cut.InvokeAsync(() => drag.Instance.OnDropAsync(
            DragId(cut, 0), RootZone(cut), 2, "into", null));

        Assert.Null(captured);
    }

    [Fact]
    public async Task DragStartAndDragEndAreRaisedOnce()
    {
        object? started = null;
        var ended = 0;
        var cut = Render<FlareTreeView>(p => p
            .Add(x => x.Draggable, true)
            .Add(x => x.OnItemDragStart, EventCallback.Factory.Create<TreeDragEventArgs>(this, a => started = a.Item))
            .Add(x => x.OnItemDragEnd, EventCallback.Factory.Create(this, () => ended++))
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Alpha").Add(i => i.ItemData, "alpha")));

        var drag = cut.FindComponent<FlareDragContext<object>>();
        await cut.InvokeAsync(() => drag.Instance.OnDragStartAsync(DragId(cut, 0)));
        await cut.InvokeAsync(() => drag.Instance.OnDragEndAsync());

        Assert.Equal("alpha", started);
        Assert.Equal(1, ended);
    }

    // A node dropped inside its own subtree takes the subtree with it: the branch leaves the tree and
    // nothing in the UI puts it back. The zone id of a branch IS the drag id of the node that owns it,
    // so the refusal is a list of those ids - and it has to be a refusal rather than CanDrop, because
    // the tree declares its zones as markup and the context can only ask a predicate about the zones
    // registered with it as components.
    private IRenderedComponent<FlareTreeView> RenderNestedTree() =>
        Render<FlareTreeView>(p => p
            .Add(x => x.Draggable, true)
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Parent").Add(i => i.Expanded, true).Add(i => i.ItemData, "parent")
                .AddChildContent<FlareTreeItem>(cp => cp
                    .Add(c => c.Label, "Child").Add(c => c.Expanded, true).Add(c => c.ItemData, "child")
                    .AddChildContent<FlareTreeItem>(gp => gp
                        .Add(g => g.Label, "Grandchild").Add(g => g.ItemData, "grand"))))
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Uncle").Add(i => i.Expanded, true).Add(i => i.ItemData, "uncle")
                .AddChildContent<FlareTreeItem>(cp => cp
                    .Add(c => c.Label, "Cousin").Add(c => c.ItemData, "cousin"))));

    [Fact]
    public async Task ANodeRefusesEveryBranchInsideItself()
    {
        var cut = RenderNestedTree();
        var drag = cut.FindComponent<FlareDragContext<object>>();

        DragTargetRuling? ruling = null;
        await cut.InvokeAsync(async () => ruling = await drag.Instance.OnDragStartAsync(DragId(cut, 0)));

        Assert.NotNull(ruling?.Deny);
        Assert.False(ruling!.Permits(DragId(cut, 0)),
            "Its own branch would make the node its own child.");
        Assert.False(ruling.Permits(DragId(cut, 1)),
            "A branch deeper inside is the same move one level down.");
    }

    [Fact]
    public async Task ANodeStillReachesEverythingOutsideItself()
    {
        var cut = RenderNestedTree();
        var drag = cut.FindComponent<FlareDragContext<object>>();

        DragTargetRuling? ruling = null;
        await cut.InvokeAsync(async () => ruling = await drag.Instance.OnDragStartAsync(DragId(cut, 0)));

        Assert.True(ruling!.Permits(RootZone(cut)), "The tree root is where a node goes to leave its parent.");
        Assert.True(ruling.Permits(DragId(cut, 3)), "An unrelated branch is a legitimate destination.");
    }

    // A leaf owns no branch, so naming it would only pad a list that crosses to the browser on every
    // drag - and a subtree is mostly leaves.
    [Fact]
    public async Task TheRefusalNamesBranchesAndNotLeaves()
    {
        var cut = RenderNestedTree();
        var drag = cut.FindComponent<FlareDragContext<object>>();

        DragTargetRuling? ruling = null;
        await cut.InvokeAsync(async () => ruling = await drag.Instance.OnDragStartAsync(DragId(cut, 0)));

        Assert.Equal(new[] { DragId(cut, 0), DragId(cut, 1) }, ruling!.Deny);
    }

    [Fact]
    public async Task AnExternalDragGroupLeavesOwnershipToTheEnclosingContext()
    {
        FlareDropEventArgs<string>? dropped = null;
        var innerDropped = false;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.Group, "external")
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDragContext<string>>(0);
                b.AddAttribute(1, nameof(FlareDragContext<string>.Group), "inner");
                b.AddAttribute(2, nameof(FlareDragContext<string>.OnDrop), EventCallback.Factory.Create<FlareDropEventArgs<string>>(this, _ => innerDropped = true));
                b.AddAttribute(3, nameof(FlareDragContext<string>.ChildContent), (RenderFragment)(inner =>
                {
                    inner.OpenComponent<FlareTreeView>(0);
                    inner.AddAttribute(1, nameof(FlareTreeView.ExternalDragGroup), "external");
                    inner.AddAttribute(2, nameof(FlareTreeView.ChildContent), (RenderFragment)(tree =>
                    {
                        tree.OpenComponent<FlareTreeItem>(0);
                        tree.AddAttribute(1, nameof(FlareTreeItem.Label), "Orders");
                        tree.AddAttribute(2, nameof(FlareTreeItem.ItemData), "orders");
                        tree.CloseComponent();
                        tree.OpenComponent<FlareTreeItem>(10);
                        tree.AddAttribute(11, nameof(FlareTreeItem.Label), "Folder");
                        tree.CloseComponent();
                    }));
                    inner.CloseComponent();
                }));
                b.CloseComponent();
            }));

        Assert.Empty(cut.FindAll("ul[data-flare-drop]"));
        var items = cut.FindAll("li[data-flare-drag]");
        Assert.Single(items);
        Assert.Equal("external", items[0].GetAttribute("data-flare-drag-group"));
        Assert.Contains(Css.Classes.Drag.Item, items[0].ClassName);

        var dragId = items[0].GetAttribute("data-flare-drag")!;
        var outer = cut.Instance;
        var innerContext = cut.FindComponent<FlareDragContext<string>>();

        Assert.Null(await cut.InvokeAsync(() => outer.OnDragStartAsync(dragId)));
        await cut.InvokeAsync(() => outer.OnDropAsync(dragId, "canvas", -1, "into", null, 12, 34));
        Assert.NotNull(dropped);
        Assert.Equal("orders", dropped!.Payload);
        Assert.Equal(12d, dropped.ClientX);
        Assert.Equal(34d, dropped.ClientY);

        await cut.InvokeAsync(() => innerContext.Instance.OnDropAsync(dragId, "canvas", -1, "into", null));
        Assert.False(innerDropped);
    }

    // A branch is its own zone, so a node dropped between two children lands among THEM rather than
    // among their parent's siblings. Nothing said that before: the tree had one flat set of rows.
    [Fact]
    public void AnExpandedBranchIsItsOwnDropZone()
    {
        var cut = Render<FlareTreeView>(p => p
            .Add(x => x.Draggable, true)
            .AddChildContent<FlareTreeItem>(ip => ip
                .Add(i => i.Label, "Parent")
                .Add(i => i.Expanded, true)
                .Add(i => i.ItemData, "parent")
                .AddChildContent<FlareTreeItem>(cp => cp
                    .Add(c => c.Label, "Child").Add(c => c.ItemData, "child"))));

        var zones = cut.FindAll("ul[data-flare-drop]");
        Assert.Equal(2, zones.Count);
        Assert.Equal(
            cut.FindAll("li[data-flare-drag]")[0].GetAttribute("data-flare-drag"),
            zones[1].GetAttribute("data-flare-drop"));
    }

    // -- External sources -----------------------------------------------------
    private const string Module = "./_content/Flare.Components/js/flare-dragdrop.js";

    private static RenderFragment OneItem(string label, object? data) => b =>
    {
        b.OpenComponent<FlareTreeItem>(0);
        b.AddAttribute(1, nameof(FlareTreeItem.Label), label);
        b.AddAttribute(2, nameof(FlareTreeItem.ItemData), data);
        b.CloseComponent();
    };

    [Fact]
    public async Task ExternalDragUsesTheNearestEnclosingContextWhenNoGroupIsNamed()
    {
        FlareDropEventArgs<string>? dropped = null;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDropZone>(0);
                b.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                b.CloseComponent();
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.ExternalDrag), true);
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var item = cut.Find("li[data-flare-drag]");
        Assert.Equal("", item.GetAttribute("data-flare-drag-group"));
        var dragId = item.GetAttribute("data-flare-drag")!;

        Assert.Null(await cut.InvokeAsync(() => cut.Instance.OnDragStartAsync(dragId)));
        await cut.InvokeAsync(() => cut.Instance.OnDropAsync(dragId, "canvas", -1, "into", null, 5, 6));
        Assert.NotNull(dropped);
        Assert.Equal("orders", dropped!.Payload);
        Assert.Equal(5d, dropped.ClientX);
        Assert.Equal(6d, dropped.ClientY);
    }

    [Fact]
    public void ExternalDragWithoutAnEnclosingContextRendersNoDragSource()
    {
        var cut = Render<FlareTreeView>(p => p
            .Add(x => x.ExternalDrag, true)
            .Add(x => x.ChildContent, OneItem("Orders", "orders")));

        Assert.Empty(cut.FindAll("li[data-flare-drag]"));
        Assert.Empty(cut.FindAll("ul[data-flare-drop]"));
        Assert.DoesNotContain(cut.FindAll("li"), li => li.ClassList.Contains(Css.Classes.Drag.Item));
    }

    [Fact]
    public async Task AnEmptyExternalDragGroupNamesTheDefaultGroup()
    {
        FlareDropEventArgs<string>? dropped = null;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDropZone>(0);
                b.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                b.CloseComponent();
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.ExternalDragGroup), "");
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var item = cut.Find("li[data-flare-drag]");
        Assert.Equal("", item.GetAttribute("data-flare-drag-group"));
        var dragId = item.GetAttribute("data-flare-drag")!;

        Assert.Null(await cut.InvokeAsync(() => cut.Instance.OnDragStartAsync(dragId)));
        await cut.InvokeAsync(() => cut.Instance.OnDropAsync(dragId, "canvas", -1, "into", null));
        Assert.Equal("orders", dropped!.Payload);
    }

    [Fact]
    public async Task TogglingExternalDragGroupMovesTheItemsBetweenContexts()
    {
        FlareDropEventArgs<string>? dropped = null;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.Group, "external")
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDropZone>(0);
                b.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                b.CloseComponent();
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.Draggable), true);
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var tree = cut.FindComponent<FlareTreeView>();
        var ownId = cut.Find("li[data-flare-drag]").GetAttribute("data-flare-drag")!;
        Assert.Equal("flare-tree", cut.Find("li[data-flare-drag]").GetAttribute("data-flare-drag-group"));
        Assert.NotEmpty(cut.FindAll("ul[data-flare-drop]"));

        tree.Render(p => p.Add(x => x.ExternalDragGroup, "external"));

        var item = cut.Find("li[data-flare-drag]");
        Assert.Equal("external", item.GetAttribute("data-flare-drag-group"));
        Assert.Empty(cut.FindAll("ul[data-flare-drop]"));
        var externalId = item.GetAttribute("data-flare-drag")!;
        Assert.Empty((await cut.Instance.OnDragStartAsync(ownId))!.Allow!);
        Assert.Null(await cut.Instance.OnDragStartAsync(externalId));

        await cut.InvokeAsync(() => cut.Instance.OnDropAsync(externalId, "canvas", -1, "into", null));
        Assert.Equal("orders", dropped!.Payload);

        tree.Render(p => p.Add(x => x.ExternalDragGroup, (string?)null));

        Assert.Equal("flare-tree", cut.Find("li[data-flare-drag]").GetAttribute("data-flare-drag-group"));
        Assert.NotEmpty(cut.FindAll("ul[data-flare-drop]"));
        Assert.Empty((await cut.Instance.OnDragStartAsync(externalId))!.Allow!);
    }

    [Fact]
    public async Task ChangingItemDataUpdatesAndThenRemovesTheExternalSource()
    {
        FlareDropEventArgs<string>? dropped = null;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.Group, "external")
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDropZone>(0);
                b.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                b.CloseComponent();
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.ExternalDragGroup), "external");
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var dragId = cut.Find("li[data-flare-drag]").GetAttribute("data-flare-drag")!;
        var item = cut.FindComponent<FlareTreeItem>();
        item.Render(p => p.Add(x => x.ItemData, "invoices"));

        await cut.InvokeAsync(() => cut.Instance.OnDropAsync(dragId, "canvas", -1, "into", null));
        Assert.Equal("invoices", dropped!.Payload);

        item.Render(p => p.Add(x => x.ItemData, (object?)null));
        Assert.Empty(cut.FindAll("li[data-flare-drag]"));
        Assert.Empty((await cut.Instance.OnDragStartAsync(dragId))!.Allow!);
    }

    [Fact]
    public async Task KeyboardDragPicksATreeSourceUpAndDropsItIntoTheEnclosingContext()
    {
        var module = JSInterop.SetupModule(Module);
        module.Setup<DragZoneOrder[]>("dragItemOrder", _ => true).SetResult(
            [new DragZoneOrder("canvas", [])]);
        FlareDropEventArgs<string>? dropped = null;
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.Group, "external")
            .Add(x => x.OnDrop, e => dropped = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDropZone>(0);
                b.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                b.CloseComponent();
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.ExternalDragGroup), "external");
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var item = cut.Find("li[data-flare-drag]");
        Assert.Equal("Alt+ArrowUp Alt+ArrowDown", item.GetAttribute("aria-keyshortcuts"));
        item.KeyDown(new KeyboardEventArgs { Key = "ArrowDown", AltKey = true });

        Assert.Contains(Css.Classes.Drag.ItemPicked, cut.Find("li[data-flare-drag]").ClassName);
        Assert.Contains("Picked up.", cut.FindAll("[role=status]").Last().TextContent);

        cut.Find("li[data-flare-drag]").KeyDown(new KeyboardEventArgs { Key = " " });
        await Task.Yield();

        Assert.NotNull(dropped);
        Assert.Equal("orders", dropped!.Payload);
        Assert.Equal("canvas", dropped.TargetId);
        Assert.Equal(DropEdge.Into, dropped.Edge);
        Assert.Null(dropped.ClientX);
        Assert.Null(dropped.ClientY);
    }

    [Fact]
    public void KeyboardDragIsOffWhenTheEnclosingContextDisablesIt()
    {
        var module = JSInterop.SetupModule(Module);
        module.Setup<DragZoneOrder[]>("dragItemOrder", _ => true).SetResult([]);
        var cut = Render<FlareDragContext<string>>(p => p
            .Add(x => x.Group, "external")
            .Add(x => x.KeyboardReorder, false)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareTreeView>(10);
                b.AddAttribute(11, nameof(FlareTreeView.ExternalDragGroup), "external");
                b.AddAttribute(12, nameof(FlareTreeView.ChildContent), OneItem("Orders", "orders"));
                b.CloseComponent();
            }));

        var item = cut.Find("li[data-flare-drag]");
        Assert.Null(item.GetAttribute("aria-keyshortcuts"));
        item.KeyDown(new KeyboardEventArgs { Key = "ArrowDown", AltKey = true });
        Assert.DoesNotContain(Css.Classes.Drag.ItemPicked, cut.Find("li[data-flare-drag]").ClassName);
    }
}
