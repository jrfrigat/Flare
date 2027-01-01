using Microsoft.AspNetCore.Components.Web;
using System.Reflection;
using Flare.Components;
using Flare.Components.IDE;
using Flare.Css;
using Flare.Icons;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

// Tab reorder, actions menu and zone layout tests for the dock workspace.
public sealed partial class FlareDockWorkspaceTests : FlareTestContext
{
    [Fact]
    public void MovesATabBeforeASpecificTabInAnotherGroup()
    {
        DockLayoutChange? change = null;
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = RenderWorkspace(layout, requested => change = requested);

        FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!.Click();
        cut.FindAll(".flare-dock__actions button").Single(x => x.TextContent.Trim() == "Move before C").Click();

        Assert.Equal(DockAction.Move, change!.Action);
        Assert.Equal("last", change.TargetKey);
        var proposed = Assert.IsType<DockSplit>(change.Proposed);
        var last = Assert.IsType<DockGroup>(proposed.Second);
        Assert.Equal(new[] { "a", "c" }, last.Items.ToArray());
        Assert.Equal("a", last.ActiveKey);
    }

    [Fact]
    public void TheActionsMenuIsLinkedToItsButtonAndClosesOnEscape()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"), _ => { });
        var toggle = FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!;
        toggle.Click();

        var menu = cut.Find("[data-flare-dock-actions]");
        Assert.Equal(toggle.GetAttribute("aria-controls"), menu.Id);

        menu.KeyDown(Key.Escape);
        Assert.Empty(cut.FindAll("[data-flare-dock-actions]"));
    }

    [Fact]
    public void EscapeReturnsFocusToTheActionsButton()
    {
        var module = JSInterop.SetupModule("./_content/Flare.Components.IDE/js/flare-dock.js");
        module.SetupVoid("register");
        module.SetupVoid("focusElement");
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"), _ => { });
        var toggle = FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!;
        var toggleId = toggle.Id;
        toggle.Click();

        cut.Find("[data-flare-dock-actions]").KeyDown(Key.Escape);

        cut.WaitForAssertion(() => Assert.Contains(module.Invocations,
            invocation => invocation.Identifier == "focusElement" && (string?)invocation.Arguments[1] == toggleId));
    }

    [Fact]
    public void RendersOnlyTheRequestedBodyZones()
    {
        var group = new DockGroup("first", ["a"], "a");

        var configured = RenderWorkspace(group, _ => { }, dropZones: DockDropZones.Start | DockDropZones.End);
        Assert.Equal(new[] { "end", "start" },
            configured.FindAll("[data-flare-dock-zone]")
                .Select(zone => zone.GetAttribute("data-flare-dock-zone")!)
                .OrderBy(zone => zone, StringComparer.Ordinal));

        var none = RenderWorkspace(group, _ => { }, dropZones: DockDropZones.None);
        Assert.Empty(none.FindAll("[data-flare-dock-zone]"));

        var all = RenderWorkspace(group, _ => { });
        Assert.Equal(5, all.FindAll("[data-flare-dock-zone]").Count);
    }

    [Fact]
    public void TheActionsMenuFollowsTheEnabledZones()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = RenderWorkspace(layout, _ => { },
            dropZones: DockDropZones.Start | DockDropZones.End);

        FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!.Click();
        var items = cut.FindAll(".flare-dock__actions button").Select(button => button.TextContent.Trim()).ToArray();

        Assert.Contains("Split before C", items);
        Assert.Contains("Split beside C", items);
        Assert.DoesNotContain("Split above C", items);
        Assert.DoesNotContain("Split below C", items);
        Assert.DoesNotContain("Move to C", items);
        Assert.Contains("Move before C", items);
        Assert.Contains("Move after C", items);
    }

    [Fact]
    public void TheCenterZoneControlsMoveToButNotRowMoves()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = RenderWorkspace(layout, _ => { }, dropZones: DockDropZones.Into);

        FindHeader(cut, "A").QuerySelector("button[aria-expanded]")!.Click();
        var items = cut.FindAll(".flare-dock__actions button").Select(button => button.TextContent.Trim()).ToArray();

        Assert.Contains("Move to C", items);
        Assert.Contains("Move before C", items);
        Assert.Contains("Move after C", items);
        Assert.DoesNotContain(items, item => item.StartsWith("Split ", StringComparison.Ordinal));
    }

    [Fact]
    public void NoneKeepsTheTabRowAndNoBodyZones()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"), _ => { },
            dropZones: DockDropZones.None);

        Assert.Single(cut.FindAll("[data-flare-dock-tabs]"));
        Assert.Empty(cut.FindAll("[data-flare-dock-zone]"));
        Assert.NotEmpty(cut.FindAll("[data-flare-drop]"));
    }

    [Fact]
    public void RejectsANodeTypeDerivedOutsideTheLayoutModel()
    {
        var cut = RenderWorkspace(new CustomNode(new DockGroup("first", ["a"], "a")), _ => { });

        Assert.Contains("invalid", cut.Find("[role=status]").TextContent, StringComparison.OrdinalIgnoreCase);
    }

    private sealed record CustomNode : DockNode
    {
        public CustomNode(DockNode original) : base(original) { }
    }

    [Fact]
    public void RemovingAnItemThatIsNotInTheGroupKeepsIt()
    {
        var remove = typeof(FlareDockWorkspace).Assembly
            .GetType("Flare.Components.IDE.DockLayoutOperations")!
            .GetMethod("Remove", BindingFlags.NonPublic | BindingFlags.Static)!;
        var group = new DockGroup("g", ["a"]);

        Assert.Same(group, remove.Invoke(null, [group, "missing"]));
    }

    [Fact]
    public void NamesAGroupByItsFirstTabAndNotByTheSelection()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"]), _ => { });
        Assert.Equal("A", cut.Find("[role=tablist]").GetAttribute("aria-label"));

        cut.Render(p => p.Add(x => x.Layout, new DockGroup("first", ["a", "b"], "b")));
        Assert.Equal("A", cut.Find("[role=tablist]").GetAttribute("aria-label"));
    }

    [Fact]
    public void OmitsTheResizeHandleWhenResizeCannotBeRequested()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));

        var denied = RenderWorkspace(layout, _ => { }, (action, _, _) => action != DockAction.Resize);
        Assert.Empty(denied.FindAll("[role=separator]"));

        var readOnly = RenderWorkspace(layout, null);
        Assert.Empty(readOnly.FindAll("[role=separator]"));
    }

    [Fact]
    public void TabMetadata_RendersIconAndBadgesInsideTheButton()
    {
        var items = new DockItem[]
        {
            new("a", "A", Icon: FlareIcons.Folder, Badge: "3"),
            new("b", "B", BadgeDot: true)
        };
        var cut = RenderWorkspace(new DockGroup("first", ["a", "b"], "a"), _ => { }, items: items);

        var tabA = cut.Find("button[role=tab][aria-label=A]");
        Assert.NotEmpty(tabA.QuerySelectorAll($".{Css.Classes.Icon.Root}"));
        Assert.Contains("3", tabA.TextContent);
        Assert.NotEmpty(tabA.QuerySelectorAll($".{Css.Classes.Tabs.Badge}"));

        var tabB = cut.Find("button[role=tab][aria-label=B]");
        Assert.NotEmpty(tabB.QuerySelectorAll($".{Css.Classes.Tabs.BadgeDot}"));
    }

    [Fact]
    public void TabActions_RenderBesideTheTabButtonAsRealControls()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { },
            tabActions: item => builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "id", "action-" + item.Key);
                builder.CloseElement();
            });

        var action = cut.Find("#action-a");
        Assert.Equal("button", action.TagName.ToLowerInvariant());
        Assert.Null(action.Closest("button[role=tab]"));
        Assert.False(action.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
        Assert.Null(action.Closest($"[data-{Css.Classes.Drag.Handle}]"));
        Assert.Contains("flare-dock__tab-actions", action.ParentElement!.ClassName ?? "");
    }

    [Fact]
    public void TabMarkers_RenderInsideTheTabButton()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { },
            tabMarkers: item => builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "id", "marker-" + item.Key);
                builder.CloseElement();
            });

        var marker = cut.Find("#marker-a");
        Assert.NotNull(marker.Closest("button[role=tab]"));
    }

    [Fact]
    public void ShowDropGuideFalse_KeepsTheZonesAndSuppressesTheBaseGuide()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { }, showDropGuide: false);

        Assert.Contains("flare-dock--no-guide", cut.Find(".flare-dock").ClassName);
        Assert.NotEmpty(cut.FindAll(".flare-dock__target"));
    }

    [Fact]
    public void HiddenLeftTabStrip_KeepsTheGroupBodyAtTheGroupOrigin()
    {
        var cut = RenderWorkspace(new DockGroup("first", ["a"], "a"), _ => { },
            groupTabs: _ => new DockGroupTabs(TabsPlacement.Left),
            showTabStrip: _ => false);

        var style = cut.Find(".flare-dock__targets").GetAttribute("style") ?? string.Empty;

        var start = style.Split(';').Single(part => part.StartsWith("inset-inline-start:", StringComparison.Ordinal));
        Assert.DoesNotContain("+", start);
        Assert.DoesNotContain("header", start);
    }

    private IRenderedComponent<FlareDockWorkspace> RenderWorkspace(DockNode layout, Action<DockLayoutChange>? onChange,
        Func<DockAction, string?, string, bool>? canRequest = null,
        DockDropZones dropZones = DockDropZones.All,
        IReadOnlyList<DockItem>? items = null,
        RenderFragment<DockItem>? tabTemplate = null,
        RenderFragment<DockItem>? tabActions = null,
        RenderFragment<DockItem>? tabMarkers = null,
        bool showDropGuide = true,
        Func<DockGroup, DockGroupTabs>? groupTabs = null,
        Func<DockGroup, bool>? showTabStrip = null,
        DockSidePanel? startPanel = null,
        DockSidePanel? endPanel = null,
        DockSidePanel? bottomPanel = null) =>
        Render<FlareDockWorkspace>(p =>
        {
            p.Add(x => x.Layout, layout)
                .Add(x => x.Items, items ?? Catalog)
                .Add(x => x.DropZones, dropZones)
                .Add(x => x.ShowDropGuide, showDropGuide)
                .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => builder =>
                {
                    builder.OpenComponent<Probe>(0);
                    builder.AddAttribute(1, nameof(Probe.ItemKey), item.Key);
                    builder.CloseComponent();
                }));
            if (tabTemplate is not null) p.Add(x => x.TabTemplate, tabTemplate);
            if (tabActions is not null) p.Add(x => x.TabActionsTemplate, tabActions);
            if (tabMarkers is not null) p.Add(x => x.TabMarkerTemplate, tabMarkers);
            if (onChange is not null)
                p.Add(x => x.OnChangeRequested, EventCallback.Factory.Create(this, onChange));
            if (canRequest is not null)
                p.Add(x => x.CanRequest, canRequest);
            if (groupTabs is not null)
                p.Add(x => x.GroupTabs, groupTabs);
            if (showTabStrip is not null)
                p.Add(x => x.ShowTabStripForGroup, showTabStrip);
            if (startPanel is not null) p.Add(x => x.StartPanel, startPanel);
            if (endPanel is not null) p.Add(x => x.EndPanel, endPanel);
            if (bottomPanel is not null) p.Add(x => x.BottomPanel, bottomPanel);
        });

    private static AngleSharp.Dom.IElement FindHeader(IRenderedComponent<FlareDockWorkspace> cut, string label) =>
        cut.FindAll(".flare-dock__header").Single(x => x.QuerySelector($"[role=tablist][aria-label={label}]") is not null);

    public sealed class Probe : ComponentBase, IDisposable
    {
        [Parameter] public string ItemKey { get; set; } = "";
        public bool Disposed { get; private set; }
        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, ItemKey);
        public void Dispose() => Disposed = true;
    }
}
