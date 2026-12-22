using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// A bar-only tab set renders the same tab contract without panels: FlareTab children are
/// descriptors, no tabpanel reaches the DOM, and the selection is still reported to the host.
/// </summary>
public class FlareTabsBarOnlyTests : FlareTestContext
{
    private static RenderFragment Tabs() => b =>
    {
        b.OpenComponent<FlareTab>(0);
        b.AddAttribute(1, "Label", "First");
        b.AddAttribute(2, "Key", "first");
        b.CloseComponent();
        b.OpenComponent<FlareTab>(3);
        b.AddAttribute(4, "Label", "Second");
        b.AddAttribute(5, "Key", "second");
        b.CloseComponent();
    };

    [Fact]
    public void BarOnly_RendersTheBarWithoutPanels()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.BarOnly, true)
            .Add(x => x.ChildContent, Tabs()));

        Assert.Equal(2, cut.FindAll("[role=tab]").Count);
        Assert.Empty(cut.FindAll("[role=tabpanel]"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Tabs.Panels}"));
        Assert.Contains(Css.Classes.Tabs.BarOnly, cut.Find($".{Css.Classes.Tabs.Root}").ClassList);
    }

    [Fact]
    public void BarOnly_TabsHaveNoAriaControlsWhenNoPanelExists()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.BarOnly, true)
            .Add(x => x.ChildContent, Tabs()));

        Assert.All(cut.FindAll("[role=tab]"), tab => Assert.Null(tab.GetAttribute("aria-controls")));
    }

    [Fact]
    public async Task BarOnly_ClickingATabReportsTheSelection()
    {
        var active = -1;
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.BarOnly, true)
            .Add(x => x.ActiveIndexChanged, index => active = index)
            .Add(x => x.ChildContent, Tabs()));

        await cut.FindAll("[role=tab]")[1].ClickAsync(new());

        Assert.Equal(1, active);
        Assert.Equal(["false", "true"],
            cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-selected")!).ToArray());
    }

    [Fact]
    public async Task BarOnly_NegativeActiveIndexStartsWithoutSelection()
    {
        var active = 0;
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.BarOnly, true)
            .Add(x => x.ActiveIndex, -1)
            .Add(x => x.ActiveIndexChanged, index => active = index)
            .Add(x => x.ChildContent, Tabs()));

        Assert.Equal(["false", "false"],
            cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-selected")!).ToArray());

        await cut.FindAll("[role=tab]")[1].ClickAsync(new());

        Assert.Equal(1, active);
        Assert.Equal(["false", "true"],
            cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-selected")!).ToArray());
    }

    [Fact]
    public async Task BarOnly_KeyboardNavigationMovesTheSelection()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.BarOnly, true)
            .Add(x => x.ChildContent, Tabs()));

        await cut.InvokeAsync(() => cut.Instance.OnTabNavigation("ArrowRight", rtl: false));

        Assert.Equal(["false", "true"],
            cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-selected")!).ToArray());
    }
}
