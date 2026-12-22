using Flare.Components.IDE;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// <see cref="FlareToolbar.ShowReorderHandles"/> hides the per-group <c>MoreVert</c> drag/move handle
/// while the groups and their content stay, and no element is rendered in its place.
/// </summary>
public class IdeToolbarHandleTests : FlareTestContext
{
    public IdeToolbarHandleTests() => Services.AddFlareIde();

    private static RenderFragment Content(string text) => builder => builder.AddContent(0, text);

    private IRenderedComponent<FlareToolbar> RenderToolbar(bool reorderable, bool showHandles = true,
        IReadOnlyList<string>? order = null, Action<IReadOnlyList<string>>? changed = null) =>
        Render<FlareToolbar>(p => p
            .Add(x => x.Groups,
            [
                new("a", "A", Content("Command A")),
                new("b", "B", Content("Command B")),
            ])
            .Add(x => x.Reorderable, reorderable)
            .Add(x => x.ShowReorderHandles, showHandles)
            .Add(x => x.GroupOrder, order)
            .Add(x => x.GroupOrderChanged, changed is null
                ? default(EventCallback<IReadOnlyList<string>>)
                : EventCallback.Factory.Create<IReadOnlyList<string>>(this, changed)));

    [Fact]
    public void Toolbar_ShowsTheHandlesForReorderableGroupsByDefault()
    {
        var cut = RenderToolbar(reorderable: true);

        var handles = cut.FindAll($".{Css.Classes.Ide.Toolbar.Handle}");
        Assert.Equal(2, handles.Count);
        Assert.All(handles, handle =>
        {
            Assert.Null(handle.GetAttribute("draggable"));
            Assert.True(handle.HasAttribute($"data-{Css.Classes.Drag.Handle}"));
        });
        Assert.Equal(2, cut.FindAll("[data-flare-drag]").Count);
        Assert.Equal("between", cut.Find("[data-flare-drop]").GetAttribute("data-flare-drop-placement"));
    }

    [Fact]
    public void Toolbar_HidesTheHandlesWithoutLosingGroupsOrContent()
    {
        var cut = RenderToolbar(reorderable: true, showHandles: false);

        Assert.Empty(cut.FindAll($".{Css.Classes.Ide.Toolbar.Handle}"));
        var groups = cut.FindAll("[role=group]");
        Assert.Equal(["A", "B"], groups.Select(group => group.GetAttribute("aria-label")));
        Assert.Equal(["Command A", "Command B"], groups.Select(group => group.TextContent.Trim()));
    }

    [Fact]
    public void Toolbar_HiddenHandlesKeepTheControlledOrder()
    {
        var cut = RenderToolbar(reorderable: true, showHandles: false, order: ["b", "a"]);

        Assert.Equal(["B", "A"],
            cut.FindAll("[role=group]").Select(group => group.GetAttribute("aria-label")));
        Assert.Empty(cut.FindAll($".{Css.Classes.Ide.Toolbar.Handle}"));
    }

    [Fact]
    public void Toolbar_NonReorderableGroupsRenderNoHandleRegardlessOfTheSwitch()
    {
        var cut = RenderToolbar(reorderable: false);

        Assert.Empty(cut.FindAll($".{Css.Classes.Ide.Toolbar.Handle}"));
    }

    [Fact]
    public async Task Toolbar_DropThroughFlareContextReportsTheNewOrder()
    {
        IReadOnlyList<string>? changed = null;
        var cut = RenderToolbar(reorderable: true, changed: order => changed = order);
        var context = cut.FindComponent<FlareDragContext<IdeToolbarGroup>>();
        var target = cut.Find("[data-flare-drop]").GetAttribute("data-flare-drop")!;

        await cut.InvokeAsync(() => context.Instance.OnDropAsync("a", target, 1, "after", "b"));

        Assert.Equal(["b", "a"], changed);
    }
}
