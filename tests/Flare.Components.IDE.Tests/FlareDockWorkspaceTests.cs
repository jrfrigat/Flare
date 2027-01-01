using Microsoft.AspNetCore.Components.Web;
using System.Reflection;
using Flare.Components;
using Flare.Components.IDE;
using Flare.Css;
using Flare.Icons;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public sealed partial class FlareDockWorkspaceTests : FlareTestContext
{
    private static readonly DockItem[] Catalog = [new("a", "A", true), new("b", "B"), new("c", "C")];

    [Fact]
    public void SplittingAndCollapsingPreservesTheSameActivePane()
    {
        var original = new DockSplit("split", DockAxis.Vertical,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        DockLayoutChange? change = null;
        var cut = RenderWorkspace(original, requested => change = requested);
        var before = cut.FindComponents<Probe>().Single(x => x.Instance.ItemKey == "a").Instance;

        FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!.Click();
        cut.FindAll(".flare-dock__actions button").Single(x => x.TextContent.Trim() == "Split beside A").Click();
        Assert.Equal(DockAction.Split, change!.Action);
        Assert.Same(original, change.Previous);
        var proposed = Assert.IsType<DockSplit>(change.Proposed);
        var nested = Assert.IsType<DockSplit>(proposed.First);
        Assert.Equal(DockAxis.Horizontal, nested.Axis);
        Assert.Same(original.Second, proposed.Second);
        Assert.Single(cut.FindAll("[role=separator]"));

        cut.Render(p => p.Add(x => x.Layout, proposed));
        Assert.Equal(2, cut.FindAll("[role=separator]").Count);
        Assert.Same(before, cut.FindComponents<Probe>().Single(x => x.Instance.ItemKey == "a").Instance);

        FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!.Click();
        cut.FindAll(".flare-dock__actions button").Single(x => x.TextContent.Trim() == "Move to C").Click();
        Assert.Equal(DockAction.Move, change.Action);
        cut.Render(p => p.Add(x => x.Layout, change.Proposed));
        Assert.Single(cut.FindAll("[role=separator]"));
        Assert.Same(before, cut.FindComponents<Probe>().Single(x => x.Instance.ItemKey == "a").Instance);
    }

    [Fact]
    public void RetainsOnlyVisitedItemsAndDisposesAfterAcceptedClose()
    {
        var group = new DockGroup("first", ["a", "b"], "a");
        DockLayoutChange? change = null;
        var cut = RenderWorkspace(group, requested => change = requested);
        var before = cut.FindComponents<Probe>().Single().Instance;
        cut.Find("button[role=tab][aria-label=B]").Click();
        cut.Render(p => p.Add(x => x.Layout, change!.Proposed));
        Assert.Equal(2, cut.FindComponents<Probe>().Count);
        Assert.Single(cut.FindAll("[role=tabpanel][hidden]"));
        Assert.False(before.Disposed);

        cut.Find("button[role=tab][aria-label=A]").Click();
        var selectA = change!.Proposed;
        cut.Render(p => p.Add(x => x.Layout, selectA));
        cut.Find("button[aria-label='Close A']").Click();
        Assert.False(before.Disposed);
        cut.Render(p => p.Add(x => x.Layout, change.Proposed));
        Assert.True(before.Disposed);
        Assert.Equal("B", cut.Find("button[aria-selected=true]").GetAttribute("aria-label"));
    }

    [Fact]
    public void SplittersLeaveDirectionToTheSharedSplitter()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var cut = RenderWorkspace(layout, _ => { });

        var splitter = Assert.Single(cut.FindComponents<FlareSplitter>());
        Assert.False(splitter.Instance.Reverse);
    }

    [Fact]
    public void AnOpenStartOverlayRendersAHandleOverThePane()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var cut = RenderWorkspace(layout, _ => { },
            startPanel: new DockSidePanel("split", DockSidePanelMode.Overlay));

        var splitter = Assert.Single(cut.FindAll(".flare-dock__splitter"));
        Assert.Contains("flare-dock__overlay", splitter.ClassList);
        var handle = Assert.Single(cut.FindComponents<FlareSplitter>()).Instance;
        Assert.False(handle.Reverse);
        Assert.Contains("--flare-dock-preview-", handle.ValueVariable);
    }

    [Fact]
    public void AClosedSidePanelRendersNoHandle()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var cut = RenderWorkspace(layout, _ => { },
            startPanel: new DockSidePanel("split", DockSidePanelMode.Collapsed));

        Assert.Empty(cut.FindAll(".flare-dock__splitter"));
    }

    [Fact]
    public void TrailingOverlaysReverseTheHandleDirection()
    {
        var horizontal = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var side = RenderWorkspace(horizontal, _ => { },
            endPanel: new DockSidePanel("split", DockSidePanelMode.Overlay));
        Assert.True(Assert.Single(side.FindComponents<FlareSplitter>()).Instance.Reverse);

        var vertical = new DockSplit("split", DockAxis.Vertical,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var bottom = RenderWorkspace(vertical, _ => { },
            bottomPanel: new DockSidePanel("split", DockSidePanelMode.Overlay));
        Assert.True(Assert.Single(bottom.FindComponents<FlareSplitter>()).Instance.Reverse);
    }

    [Fact]
    public void TabsExposeAPointerDragHandle()
    {
        var group = new DockGroup("first", ["a", "b"], "a");
        var cut = RenderWorkspace(group, _ => { });

        var tabs = cut.FindAll("button[role=tab]");
        Assert.Equal(2, tabs.Count);
        Assert.All(tabs, tab =>
        {
            Assert.True(tab.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
            Assert.NotNull(tab.QuerySelector($".{Css.Classes.Drag.Handle}"));
        });
    }

    [Fact]
    public void RejectsDuplicateOrMissingKeysAndKeepsTheAcceptedLayout()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { });
        var before = cut.FindComponents<Probe>().Single().Instance;
        cut.Render(p => p.Add(x => x.Layout,
            new DockSplit("split", DockAxis.Horizontal,
                new DockGroup("first", ["a"], "a"), new DockGroup("last", ["a"], "a"))));
        Assert.Single(cut.FindAll("[role=tab]"));
        Assert.Contains("invalid", cut.Find("[role=status]").TextContent, StringComparison.OrdinalIgnoreCase);
        cut.Render(p => p.Add(x => x.Layout, new DockGroup("first", ["missing"])));
        Assert.Same(before, cut.FindComponents<Probe>().Single().Instance);
    }

    [Fact]
    public async Task DropsATabBeforeATabInAnotherGroup()
    {
        DockLayoutChange? change = null;
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = RenderWorkspace(layout, requested => change = requested);
        var context = cut.FindComponent<FlareDragContext<string>>();

        var source = cut.FindAll("[data-flare-drag]")
            .Single(x => x.QuerySelector("button[aria-label=A]") is not null)
            .GetAttribute("data-flare-drag");
        var header = FindHeader(cut, "C");
        var row = header.QuerySelector("[data-flare-drop]")!.GetAttribute("data-flare-drop");
        var over = header.QuerySelectorAll("[data-flare-drag]")
            .Single(x => x.QuerySelector("button[aria-label=C]") is not null)
            .GetAttribute("data-flare-drag");

        await cut.InvokeAsync(() => context.Instance.OnDragStartAsync(source!));
        await cut.InvokeAsync(() => context.Instance.OnDropAsync(source!, row!, 0, "before", over));

        Assert.Equal(DockAction.Move, change!.Action);
        var proposed = Assert.IsType<DockSplit>(change.Proposed);
        Assert.Equal(new[] { "a", "c" }, Assert.IsType<DockGroup>(proposed.Second).Items.ToArray());
    }

    [Fact]
    public async Task DropsATabOntoTheStartZoneOfAnotherGroup()
    {
        DockLayoutChange? change = null;
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = RenderWorkspace(layout, requested => change = requested);
        var context = cut.FindComponent<FlareDragContext<string>>();

        var source = cut.FindAll("[data-flare-drag]")
            .Single(x => x.QuerySelector("button[aria-label=A]") is not null)
            .GetAttribute("data-flare-drag");
        var header = FindHeader(cut, "C");
        const string marker = "-group-";
        var headerId = header.Id!;
        var suffix = headerId[(headerId.IndexOf(marker, StringComparison.Ordinal) + marker.Length)..];
        var zone = cut.FindAll("[data-flare-drop]")
            .Single(x => x.GetAttribute("data-flare-drop")!.EndsWith($"-{suffix}-start", StringComparison.Ordinal))
            .GetAttribute("data-flare-drop");

        await cut.InvokeAsync(() => context.Instance.OnDragStartAsync(source!));
        await cut.InvokeAsync(() => context.Instance.OnDropAsync(source!, zone!, -1, "into", null));

        Assert.Equal(DockAction.Split, change!.Action);
        var proposed = Assert.IsType<DockSplit>(change.Proposed);
        var target = Assert.IsType<DockSplit>(proposed.Second);
        Assert.Equal(new[] { "a" }, Assert.IsType<DockGroup>(target.First).Items.ToArray());
        Assert.Equal(new[] { "c" }, Assert.IsType<DockGroup>(target.Second).Items.ToArray());
    }

    [Fact]
    public async Task DeleteClosesTheFocusedTab()
    {
        DockLayoutChange? change = null;
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"), requested => change = requested);

        await cut.Find("button[role=tab][aria-label=B]")
            .TriggerEventAsync("onkeydown", new KeyboardEventArgs { Key = "Delete" });

        Assert.Equal(DockAction.Close, change!.Action);
        Assert.Equal("b", change.ItemKey);
        Assert.Equal(new[] { "a" }, Assert.IsType<DockGroup>(change.Proposed).Items.ToArray());
    }

    [Fact]
    public async Task MiddleMouseUpClosesAClosableTabAndCallsCanRequestOnce()
    {
        DockLayoutChange? change = null;
        var checks = 0;
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"),
            requested => change = requested,
            (action, key, _) =>
            {
                if (action == DockAction.Close && key == "b") checks++;
                return true;
            });
        checks = 0;

        await cut.Find("button[role=tab][aria-label=B]")
            .TriggerEventAsync("onmouseup", new MouseEventArgs { Button = 1 });

        Assert.Equal(DockAction.Close, change!.Action);
        Assert.Equal("b", change.ItemKey);
        Assert.Equal(1, checks);
    }

    [Fact]
    public async Task MiddleMouseUpLeavesANonClosableTabOpen()
    {
        DockLayoutChange? change = null;
        var items = new DockItem[] { new("a", "A"), new("b", "B", CanClose: false) };
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"),
            requested => change = requested, items: items);

        await cut.Find("button[role=tab][aria-label=B]")
            .TriggerEventAsync("onmouseup", new MouseEventArgs { Button = 1 });

        Assert.Null(change);
    }

    [Fact]
    public async Task ArrowKeysMoveFocusBetweenTabs()
    {
        var module = JSInterop.SetupModule("./_content/Flare.Components.IDE/js/flare-dock.js");
        module.SetupVoid("register");
        module.SetupVoid("focusTab");
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b", "c"], "a"), _ => { });
        var tabA = cut.Find("button[role=tab][aria-label=A]");
        var tabB = cut.Find("button[role=tab][aria-label=B]");

        await tabA.TriggerEventAsync("onkeydown", new KeyboardEventArgs { Key = "ArrowRight" });

        cut.WaitForAssertion(() => Assert.Contains(module.Invocations,
            invocation => invocation.Identifier == "focusTab" && (string?)invocation.Arguments[1] == tabB.Id));
    }

    [Fact]
    public void HeaderKeepsTheThemesHeightAndThePaneReadsTheMeasuredValue()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { });

        var header = cut.Find(".flare-dock__header");
        Assert.NotNull(header.GetAttribute("data-flare-dock-header"));
        Assert.Contains("block-size:auto", header.GetAttribute("style"));

        var pane = cut.Find(".flare-dock__pane");
        Assert.Contains("-header", pane.GetAttribute("style"));
        Assert.DoesNotContain("flare-dock-header-height", cut.Markup);
    }
}
