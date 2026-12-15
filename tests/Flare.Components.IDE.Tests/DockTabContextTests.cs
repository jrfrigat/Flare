using Flare.Components;
using Flare.Components.IDE;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

public sealed class DockTabContextTests : FlareTestContext
{
    private static readonly DockItem[] Catalog = [new("a", "A"), new("b", "B"), new("c", "C")];

    [Fact]
    public void GroupEntriesExposeTheGroupKeyForFocusedStyling()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a", "b"], "a"), new DockGroup("last", ["c"], "c"));
        var cut = Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, Catalog)
            .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => b => b.AddContent(0, item.Key)))
            .Add(x => x.GroupCaptionTemplate, (Func<DockGroup, RenderFragment?>)(group => b => b.AddContent(0, group.Key))));

        var headers = cut.FindAll(".flare-dock__header");
        Assert.Equal(2, headers.Count);
        Assert.Equal(new[] { "first", "last" },
            headers.Select(header => header.GetAttribute("data-flare-dock-group")).ToArray());

        var panes = cut.FindAll(".flare-dock__pane");
        Assert.Equal(3, panes.Count);
        Assert.All(panes, pane => Assert.NotNull(pane.GetAttribute("data-flare-dock-group")));

        var captions = cut.FindAll(".flare-dock__caption");
        Assert.Equal(2, captions.Count);
        Assert.Equal(new[] { "first", "last" },
            captions.Select(caption => caption.GetAttribute("data-flare-dock-group")).ToArray());
    }

    [Fact]
    public async Task TabContextMenuTemplate_RendersTheInvokedTabAndItsActions()
    {
        DockLayoutChange? change = null;
        DockTabContext? context = null;
        var layout = new DockGroup("first", ["a", "b"], "a");
        var cut = Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, Catalog)
            .Add(x => x.UseTabContextMenu, true)
            .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => b => b.AddContent(0, item.Key)))
            .Add(x => x.TabContextMenuTemplate, (RenderFragment<DockTabContext>)(ctx => b =>
            {
                context = ctx;
                b.OpenElement(0, "div");
                b.AddAttribute(1, "id", "ctx-actions");
                b.AddAttribute(2, "data-key", ctx.Key);
                b.OpenElement(3, "button");
                b.AddAttribute(4, "id", "ctx-split");
                b.AddAttribute(5, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, _ => ctx.SplitAsync(DockAxis.Vertical)));
                b.CloseElement();
                b.OpenElement(6, "button");
                b.AddAttribute(7, "id", "ctx-close");
                b.AddAttribute(8, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, _ => ctx.CloseAsync()));
                b.CloseElement();
                b.CloseElement();
            }))
            .Add(x => x.OnChangeRequested, EventCallback.Factory.Create<DockLayoutChange>(this, c => change = c)));

        var tabB = cut.Find("button[role=tab][aria-label=B]");
        await cut.InvokeAsync(() => tabB.TriggerEventAsync("oncontextmenu", new MouseEventArgs { ClientX = 10, ClientY = 20 }));

        cut.WaitForAssertion(() => Assert.NotNull(context));
        var seen = context!;
        Assert.Equal("b", seen.Key);
        Assert.Same(Catalog[1], seen.Item);
        Assert.Equal("first", seen.Group.Key);
        Assert.True(seen.CanClose);
        Assert.True(seen.CanSplit);
        Assert.Equal("b", cut.Find("#ctx-actions").GetAttribute("data-key"));

        await cut.InvokeAsync(() => cut.Find("#ctx-split").Click());
        cut.WaitForAssertion(() => Assert.Equal(DockAction.Split, change?.Action));
        Assert.Equal("b", change!.ItemKey);
        Assert.Equal("first", change.TargetKey);
        Assert.Equal(DockAxis.Vertical, Assert.IsType<DockSplit>(change.Proposed).Axis);

        await cut.InvokeAsync(() => cut.Find("#ctx-close").Click());
        cut.WaitForAssertion(() => Assert.Equal(DockAction.Close, change?.Action));
        Assert.Equal("b", change!.ItemKey);
    }

    [Fact]
    public async Task TabContextMenuTemplate_DisablesActionsTheWorkspaceRefuses()
    {
        DockLayoutChange? change = null;
        DockTabContext? context = null;
        var layout = new DockGroup("solo", ["a"], "a");
        var cut = Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, Catalog)
            .Add(x => x.UseTabContextMenu, true)
            .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => b => b.AddContent(0, item.Key)))
            .Add(x => x.CanRequest, (Func<DockAction, string?, string, bool>)((action, _, _) => action != DockAction.Close))
            .Add(x => x.TabContextMenuTemplate, (RenderFragment<DockTabContext>)(ctx =>
            {
                context = ctx;
                return b => b.AddContent(0, ctx.Key);
            }))
            .Add(x => x.OnChangeRequested, EventCallback.Factory.Create<DockLayoutChange>(this, c => change = c)));

        var tabA = cut.Find("button[role=tab][aria-label=A]");
        await cut.InvokeAsync(() => tabA.TriggerEventAsync("oncontextmenu", new MouseEventArgs { ClientX = 10, ClientY = 20 }));

        cut.WaitForAssertion(() => Assert.NotNull(context));
        var seen = context!;
        Assert.False(seen.CanClose);
        Assert.False(seen.CanSplit);

        await cut.InvokeAsync(seen.CloseAsync);
        await cut.InvokeAsync(() => seen.SplitAsync(DockAxis.Horizontal));

        Assert.Null(change);
    }
}
