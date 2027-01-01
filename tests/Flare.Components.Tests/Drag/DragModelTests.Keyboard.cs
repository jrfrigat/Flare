using Flare.Components.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

// Keyboard reorder tests for the drag model.
public sealed partial class DragModelTests : FlareTestContext
{
    // -- Keyboard reorder ----------------------------------------------------
    // None of the four drag surfaces had one, and a reorder only a pointer can perform is a control
    // half the readers cannot use. The browser is asked for the DOM order, because registration order
    // on this side is not render order once a list has been reordered.

    private const string Module = "./_content/Flare.Components/js/flare-dragdrop.js";

    private Bunit.BunitJSModuleInterop Board()
    {
        var module = JSInterop.SetupModule(Module);
        module.Setup<DragZoneOrder[]>("dragItemOrder", _ => true).SetResult(
        [
            new DragZoneOrder("todo", ["c1", "c2"]),
            new DragZoneOrder("done", []),
        ]);
        return module;
    }

    private static void Press(IRenderedComponent<FlareDragContext<Card>> cut, string id, string key) =>
        cut.Find($"[data-flare-drag='{id}']").KeyDown(new KeyboardEventArgs { Key = key });

    [Fact]
    public void EveryItemIsATabStopAndSaysWhatItIs()
    {
        var cut = RenderBoard();
        var item = cut.Find("[data-flare-drag='c1']");

        Assert.Equal("0", item.GetAttribute("tabindex"));
        Assert.Equal("false", item.GetAttribute("aria-grabbed"));
        Assert.False(string.IsNullOrWhiteSpace(item.GetAttribute("aria-roledescription")));
    }

    // The escape hatch for a list long enough that a tab stop per item is worse than no keyboard path.
    [Fact]
    public void KeyboardReorderCanBeTurnedOff()
    {
        var cut = Render<FlareDragContext<Card>>(p => p
            .Add(x => x.KeyboardReorder, false)
            .Add(x => x.ChildContent, Board(DropPlacement.Between)));

        Assert.Null(cut.Find("[data-flare-drag='c1']").GetAttribute("tabindex"));
    }

    [Fact]
    public void SpacePicksTheItemUp()
    {
        Board();
        var cut = RenderBoard();

        Press(cut, "c1", " ");

        var item = cut.Find("[data-flare-drag='c1']");
        Assert.Contains(Css.Classes.Drag.ItemPicked, item.ClassName);
        Assert.Equal("true", item.GetAttribute("aria-grabbed"));
    }

    // The arrows walk positions, and the position is announced because there is no preview to watch.
    [Fact]
    public void TheArrowsWalkThePositionsAndSayWhereTheyAre()
    {
        Board();
        var cut = RenderBoard();

        Press(cut, "c1", " ");
        Press(cut, "c1", "ArrowDown");

        // c1 out of the way leaves one other item in "todo", so "todo" holds two slots and "done" one.
        Assert.Contains("2", cut.Find("[role=status]").TextContent);
        Assert.Contains("3", cut.Find("[role=status]").TextContent);
    }

    [Fact]
    public async Task SpaceAgainDropsItWhereTheArrowsLeftIt()
    {
        Board();
        FlareDropEventArgs<Card>? drop = null;
        var cut = RenderBoard(onDrop: e => drop = e);

        Press(cut, "c1", " ");
        Press(cut, "c1", "ArrowDown");
        Press(cut, "c1", " ");
        await Task.Yield();

        // "todo" holds c2 once c1 is out of it, so it offers two positions: before c2 and after it.
        // One arrow from where c1 started is the second, which is past every item - hence no item to
        // land beside, and an index that is simply the length of what is left.
        Assert.NotNull(drop);
        Assert.Equal(_first, drop!.Payload);
        Assert.Equal("todo", drop.TargetId);
        Assert.Equal("todo", drop.SourceTargetId);
        Assert.Equal(1, drop.Index);
        Assert.False(drop.HasOverPayload);
        Assert.DoesNotContain(Css.Classes.Drag.ItemPicked, cut.Find("[data-flare-drag='c1']").ClassName);
    }

    // The last slot of the last zone is past every item, which is how an empty zone is reachable at all.
    [Fact]
    public async Task TheItemCanWalkIntoAnEmptyZone()
    {
        Board();
        FlareDropEventArgs<Card>? drop = null;
        var cut = RenderBoard(onDrop: e => drop = e);

        Press(cut, "c1", " ");
        for (var i = 0; i < 5; i++) Press(cut, "c1", "ArrowDown");
        Press(cut, "c1", " ");
        await Task.Yield();

        Assert.Equal("done", drop!.TargetId);
        Assert.Equal(0, drop.Index);
        Assert.False(drop.HasOverPayload);
    }

    [Fact]
    public void EscapeLetsItGoWithoutMovingAnything()
    {
        Board();
        var dropped = false;
        var cut = RenderBoard(onDrop: _ => dropped = true);

        Press(cut, "c1", " ");
        Press(cut, "c1", "ArrowDown");
        Press(cut, "c1", "Escape");

        Assert.False(dropped);
        Assert.DoesNotContain(Css.Classes.Drag.ItemPicked, cut.Find("[data-flare-drag='c1']").ClassName);
    }

    // A zone that refuses the payload is not a place the arrows can walk to either - the keyboard path
    // asks the same question the pointer path asks.
    [Fact]
    public async Task ARefusedZoneIsNotReachableByKeyboard()
    {
        Board();
        FlareDropEventArgs<Card>? drop = null;
        var cut = RenderBoard(onDrop: e => drop = e, canDrop: (_, target) => target != "done");

        Press(cut, "c1", " ");
        for (var i = 0; i < 5; i++) Press(cut, "c1", "ArrowDown");
        Press(cut, "c1", " ");
        await Task.Yield();

        Assert.Equal("todo", drop!.TargetId);
    }

    // A handle is only a marker: which press starts a drag is decided in the browser, which reads it.
    [Fact]
    public void AHandleMarksItselfForTheGesture()
    {
        var cut = Render<FlareDraggable>(p => p
            .Add(x => x.Id, "c1")
            .AddChildContent<FlareDragHandle>());

        var handle = cut.Find($"[data-flare-drag='c1'] .{Css.Classes.Drag.Handle}");
        Assert.True(handle.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
        Assert.Equal("true", handle.GetAttribute("aria-hidden"));
    }

    // -- Nested contexts ------------------------------------------------------
    // A context owns the items and zones of its group, and a group that names an enclosing context
    // reaches past a closer context of another group. Both the DOM attribute the browser reads and
    // the C# registry have to agree on that owner.

    private static RenderFragment InnerBoard(RenderFragment content) => b =>
    {
        b.OpenComponent<FlareDragContext<Card>>(0);
        b.AddAttribute(1, nameof(FlareDragContext<Card>.Group), "inner");
        b.AddAttribute(2, nameof(FlareDragContext<Card>.ChildContent), content);
        b.CloseComponent();
    };

    [Fact]
    public async Task ANestedContextClaimsItemsAndZonesThatNameItsGroup()
    {
        FlareDropEventArgs<Card>? outerDrop = null;
        var innerDropped = false;
        var cut = Render<FlareDragContext<Card>>(p => p
            .Add(x => x.Group, "outer")
            .Add(x => x.OnDrop, e => outerDrop = e)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDragContext<Card>>(0);
                b.AddAttribute(1, nameof(FlareDragContext<Card>.Group), "inner");
                b.AddAttribute(2, nameof(FlareDragContext<Card>.OnDrop),
                    EventCallback.Factory.Create<FlareDropEventArgs<Card>>(this, _ => innerDropped = true));
                b.AddAttribute(3, nameof(FlareDragContext<Card>.ChildContent), (RenderFragment)(inner =>
                {
                    inner.OpenComponent<FlareDropZone>(0);
                    inner.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
                    inner.AddAttribute(2, nameof(FlareDropZone.Group), "outer");
                    inner.AddAttribute(3, nameof(FlareDropZone.ChildContent), (RenderFragment)(zone =>
                    {
                        zone.OpenComponent<FlareDraggable>(0);
                        zone.AddAttribute(1, nameof(FlareDraggable.Id), "c1");
                        zone.AddAttribute(2, nameof(FlareDraggable.Group), "outer");
                        zone.AddAttribute(3, nameof(FlareDraggable.Payload), _first);
                        zone.CloseComponent();
                    }));
                    inner.CloseComponent();
                }));
                b.CloseComponent();
            }));

        Assert.Equal("outer", cut.Find("[data-flare-drag='c1']").GetAttribute("data-flare-drag-group"));
        Assert.Equal("outer", cut.Find("[data-flare-drop='canvas']").GetAttribute("data-flare-drag-group"));

        Assert.Null(await cut.Instance.OnDragStartAsync("c1"));
        await cut.InvokeAsync(() => cut.Instance.OnDropAsync("c1", "canvas", 0, "before", null));
        Assert.NotNull(outerDrop);
        Assert.Equal(_first, outerDrop!.Payload);
        Assert.Equal("canvas", outerDrop.SourceTargetId);

        var inner = cut.FindComponent<FlareDragContext<Card>>();
        var ruling = await cut.InvokeAsync(() => inner.Instance.OnDragStartAsync("c1"));
        Assert.Empty(ruling!.Allow!);
        await cut.InvokeAsync(() => inner.Instance.OnDropAsync("c1", "canvas", 0, "before", null));
        Assert.False(innerDropped);
    }

    [Fact]
    public async Task ANestedContextWithTheSameGroupShadowsTheOuterOne()
    {
        var outerDropped = false;
        FlareDropEventArgs<Card>? innerDrop = null;
        var content = (RenderFragment)(inner =>
        {
            inner.OpenComponent<FlareDropZone>(0);
            inner.AddAttribute(1, nameof(FlareDropZone.Target), "canvas");
            inner.AddAttribute(2, nameof(FlareDropZone.ChildContent), (RenderFragment)(zone =>
            {
                zone.OpenComponent<FlareDraggable>(0);
                zone.AddAttribute(1, nameof(FlareDraggable.Id), "c1");
                zone.AddAttribute(2, nameof(FlareDraggable.Payload), _first);
                zone.CloseComponent();
            }));
            inner.CloseComponent();
        });
        var cut = Render<FlareDragContext<Card>>(p => p
            .Add(x => x.Group, "group")
            .Add(x => x.OnDrop, _ => outerDropped = true)
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareDragContext<Card>>(0);
                b.AddAttribute(1, nameof(FlareDragContext<Card>.Group), "group");
                b.AddAttribute(2, nameof(FlareDragContext<Card>.OnDrop),
                    EventCallback.Factory.Create<FlareDropEventArgs<Card>>(this, e => innerDrop = e));
                b.AddAttribute(3, nameof(FlareDragContext<Card>.ChildContent), content);
                b.CloseComponent();
            }));

        Assert.Equal(2, cut.FindAll($".{Css.Classes.Drag.Context}").Count);
        var outerRuling = await cut.InvokeAsync(() => cut.Instance.OnDragStartAsync("c1"));
        Assert.Empty(outerRuling!.Allow!);

        var inner = cut.FindComponent<FlareDragContext<Card>>();
        Assert.Null(await cut.InvokeAsync(() => inner.Instance.OnDragStartAsync("c1")));
        await cut.InvokeAsync(() => inner.Instance.OnDropAsync("c1", "canvas", 0, "before", null));
        Assert.NotNull(innerDrop);
        Assert.False(outerDropped);
    }

    [Fact]
    public async Task AnUnmatchedGroupStaysWithTheNearestContext()
    {
        var cut = Render<FlareDragContext<Card>>(p => p
            .Add(x => x.Group, "outer")
            .Add(x => x.ChildContent, InnerBoard(b =>
            {
                b.OpenComponent<FlareDraggable>(0);
                b.AddAttribute(1, nameof(FlareDraggable.Id), "c1");
                b.AddAttribute(2, nameof(FlareDraggable.Group), "missing");
                b.AddAttribute(3, nameof(FlareDraggable.Payload), _first);
                b.CloseComponent();
            })));

        var inner = cut.FindComponent<FlareDragContext<Card>>();
        Assert.Null(await cut.InvokeAsync(() => inner.Instance.OnDragStartAsync("c1")));
        var outerRuling = await cut.InvokeAsync(() => cut.Instance.OnDragStartAsync("c1"));
        Assert.Empty(outerRuling!.Allow!);
    }

    [Fact]
    public async Task ChangingTheContextGroupUpdatesTheDomAndOwnership()
    {
        var item = (RenderFragment)(b =>
        {
            b.OpenComponent<FlareDraggable>(0);
            b.AddAttribute(1, nameof(FlareDraggable.Id), "c1");
            b.AddAttribute(2, nameof(FlareDraggable.Group), "first");
            b.AddAttribute(3, nameof(FlareDraggable.Payload), _first);
            b.CloseComponent();
        });
        var content = (RenderFragment)(b =>
        {
            b.OpenComponent<FlareDragContext<Card>>(0);
            b.AddAttribute(1, nameof(FlareDragContext<Card>.Group), "inner");
            b.AddAttribute(2, nameof(FlareDragContext<Card>.ChildContent), item);
            b.CloseComponent();
        });
        var cut = Render<FlareDragContext<Card>>(p => p
            .Add(x => x.Group, "first")
            .Add(x => x.ChildContent, content));

        Assert.Equal("first", cut.Instance.Group);
        Assert.Null(await cut.Instance.OnDragStartAsync("c1"));
        var inner = cut.FindComponent<FlareDragContext<Card>>();
        Assert.Empty((await cut.InvokeAsync(() => inner.Instance.OnDragStartAsync("c1")))!.Allow!);

        cut.Render(p => p.Add(x => x.Group, "second").Add(x => x.ChildContent, content));

        Assert.Equal("second", cut.Find($".{Css.Classes.Drag.Context}").GetAttribute("data-flare-drag-context-group"));
        Assert.Empty((await cut.Instance.OnDragStartAsync("c1"))!.Allow!);
        Assert.Null(await cut.InvokeAsync(() => inner.Instance.OnDragStartAsync("c1")));
    }
}
