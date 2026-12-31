using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public class FlareTabsReorderTests : FlareTestContext
{
    private static void AddTabs(RenderTreeBuilder b, params string[] keys)
    {
        for (var i = 0; i < keys.Length; i++)
        {
            b.OpenComponent<FlareTab>(i * 3);
            b.AddAttribute(i * 3 + 1, nameof(FlareTab.Key), keys[i]);
            b.AddAttribute(i * 3 + 2, nameof(FlareTab.Label), keys[i].ToUpperInvariant());
            b.CloseComponent();
        }
    }

    private IRenderedComponent<FlareTabs> RenderTabs(IReadOnlyList<string>? order, Action<IReadOnlyList<string>>? changed = null,
        params string[] keys) => Render<FlareTabs>(p =>
    {
        p.Add(x => x.Reorderable, true);
        if (order is not null) p.Add(x => x.TabOrder, order);
        if (changed is not null) p.Add(x => x.TabOrderChanged, changed);
        p.AddChildContent(b => AddTabs(b, keys));
    });

    [Fact]
    public async Task OnTabReorder_MovesTheActiveTabAndReportsTheNewOrder()
    {
        IReadOnlyList<string>? order = null;
        var cut = RenderTabs(null, value => order = value, "a", "b", "c");

        await cut.InvokeAsync(() => cut.Instance.OnTabReorder("ArrowRight", false));

        Assert.Equal(new[] { "b", "a", "c" }, order);
        Assert.Equal(["B", "A", "C"], cut.FindAll($".{Css.Classes.Tabs.TabButton}").Select(tab => tab.TextContent.Trim()).ToArray());
        Assert.Equal("true", cut.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
    }

    [Fact]
    public async Task DragDrop_MovesTheDraggedTabToTheTargetPosition()
    {
        IReadOnlyList<string>? order = null;
        var cut = RenderTabs(null, value => order = value, "a", "b", "c");
        var context = cut.FindComponent<FlareDragContext<FlareTab>>();
        var target = cut.Find("[data-flare-drop]").GetAttribute("data-flare-drop")!;

        await cut.InvokeAsync(() => context.Instance.OnDropAsync("a", target, 2, "after", "c"));

        Assert.Equal(new[] { "b", "c", "a" }, order);
        Assert.Equal(["B", "C", "A"], cut.FindAll($".{Css.Classes.Tabs.TabButton}").Select(tab => tab.TextContent.Trim()).ToArray());
    }

    [Fact]
    public void ControlledTabOrder_AppliesToTheBar()
    {
        var cut = RenderTabs(["c", "a", "b"], null, "a", "b", "c");

        Assert.Equal(["C", "A", "B"], cut.FindAll($".{Css.Classes.Tabs.TabButton}").Select(tab => tab.TextContent.Trim()).ToArray());
    }

    [Fact]
    public void Reorderable_ExposesTheAccessibleAffordances()
    {
        var cut = RenderTabs(null, null, "a", "b");

        var tab = cut.Find("[role=tab]");
        Assert.Null(tab.GetAttribute("draggable"));
        Assert.True(tab.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
        Assert.DoesNotContain(Css.Classes.Drag.Handle, tab.ClassList);
        var grip = tab.QuerySelector($".{Css.Classes.Tabs.Grip}")!;
        Assert.NotNull(grip);
        Assert.True(grip.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
        Assert.True(grip.HasAttribute("data-flare-drag-touch-handle"));
        Assert.Equal("true", grip.GetAttribute("aria-hidden"));
        Assert.Equal("Alt+ArrowLeft Alt+ArrowRight", tab.GetAttribute("aria-keyshortcuts"));
        var bar = cut.Find("[role=tablist]");
        Assert.Equal("true", bar.GetAttribute("data-flare-tab-reorder"));
        Assert.Equal("between", bar.GetAttribute("data-flare-drop-placement"));
        var items = cut.FindAll("[data-flare-drag]");
        Assert.Equal(["a", "b"], items.Select(item => item.GetAttribute("data-flare-drag")));
    }

    [Fact]
    public void DisabledTabs_StayInTheOrderButCannotBeDragged()
    {
        var cut = Render<FlareTabs>(p =>
        {
            p.Add(x => x.Reorderable, true);
            p.AddChildContent(b =>
            {
                b.OpenComponent<FlareTab>(0);
                b.AddAttribute(1, nameof(FlareTab.Key), "a");
                b.AddAttribute(2, nameof(FlareTab.Label), "A");
                b.CloseComponent();
                b.OpenComponent<FlareTab>(3);
                b.AddAttribute(4, nameof(FlareTab.Key), "b");
                b.AddAttribute(5, nameof(FlareTab.Label), "B");
                b.AddAttribute(6, nameof(FlareTab.Disabled), true);
                b.CloseComponent();
            });
        });

        var items = cut.FindAll("[data-flare-drag]");
        Assert.Equal(2, items.Count);
        Assert.Equal("true", items[1].GetAttribute("data-flare-drag-disabled"));
        Assert.Null(cut.FindAll("[role=tab]")[1].GetAttribute($"data-{Css.Classes.Drag.Handle}"));
        Assert.NotNull(items[0].QuerySelector($".{Css.Classes.Tabs.Grip}"));
        Assert.Null(items[1].QuerySelector($".{Css.Classes.Tabs.Grip}"));
    }
}
