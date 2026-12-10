using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class MenuWrapperMaxHeightTests : FlareTestContext
{
    [Fact]
    public void SplitButton_MaxHeight_ReachesMenuPanel()
    {
        var cut = Render<FlareSplitButton>(p => p
            .Add(x => x.MaxHeight, "12rem")
            .Add(x => x.ChildContent, b => b.AddMarkupContent(0, "Save"))
            .Add(x => x.MenuItems, b =>
            {
                b.OpenComponent<FlareMenuItem>(0);
                b.AddAttribute(1, "ChildContent", (RenderFragment)(c => c.AddMarkupContent(2, "Save as...")));
                b.CloseComponent();
            }));

        cut.Find($".{Css.Classes.Menu.Activator}").Click();

        var panel = cut.Find($".{Css.Classes.Menu.Panel}");
        Assert.Contains("max-height:12rem", panel.GetAttribute("style"));
        Assert.Contains(Css.Classes.Menu.PanelScroll, panel.ClassList);
    }

    [Fact]
    public void SubMenu_MaxHeight_ReachesPanel()
    {
        var cut = Render<FlareSubMenu>(p => p
            .Add(x => x.Label, "More")
            .Add(x => x.MaxHeight, "8rem")
            .Add(x => x.ChildContent, b =>
            {
                b.OpenComponent<FlareMenuItem>(0);
                b.AddAttribute(1, "ChildContent", (RenderFragment)(c => c.AddMarkupContent(2, "Nested")));
                b.CloseComponent();
            }));

        cut.Find("[role=menuitem]").Click();

        var panel = cut.Find($".{Css.Classes.Menu.SubmenuPanel}");
        Assert.Contains("max-height:8rem", panel.GetAttribute("style"));
        Assert.Contains("overflow-y:auto", panel.GetAttribute("style"));
    }

    [Fact]
    public void FloatingActionMenu_MaxHeight_ReachesList()
    {
        var cut = Render<FlareFloatingActionMenu>(p => p
            .Add(x => x.MaxHeight, "6rem")
            .Add(x => x.ChildContent, b => b.AddMarkupContent(0, "Actions")));

        var list = cut.Find($".{Css.Classes.FabMenu.List}");
        Assert.Contains("max-height:6rem", list.GetAttribute("style"));
        Assert.Contains("overflow-y:auto", list.GetAttribute("style"));
    }

    [Fact]
    public void FloatingActionMenu_Default_LeavesStyleAlone()
    {
        var cut = Render<FlareFloatingActionMenu>(p => p.Add(x => x.Style, "opacity:0.5"));

        var list = cut.Find($".{Css.Classes.FabMenu.List}");
        Assert.Equal("opacity:0.5", list.GetAttribute("style"));
    }
}
