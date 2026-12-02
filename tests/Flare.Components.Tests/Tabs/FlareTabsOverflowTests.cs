using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// One overflow parameter selects the bar's behavior: scrolling, folding into the menu, or fitting
/// the tabs to the width. Each mode has one visible contract in the markup.
/// </summary>
public class FlareTabsOverflowTests : FlareTestContext
{
    private static RenderFragment Tabs() => b =>
    {
        b.OpenComponent<FlareTab>(0);
        b.AddAttribute(1, "Label", "First");
        b.AddAttribute(2, "LeadingIcon", (RenderFragment)(icon => icon.AddMarkupContent(3, "<span></span>")));
        b.CloseComponent();
        b.OpenComponent<FlareTab>(4);
        b.AddAttribute(5, "Label", "Second");
        b.CloseComponent();
    };

    [Fact]
    public void Default_IsTheScrollingBarWithoutAnOverflowMenu()
    {
        var cut = Render<FlareTabs>(p => p.Add(x => x.ChildContent, Tabs()));

        var root = cut.Find($".{Css.Classes.Tabs.Root}");
        Assert.DoesNotContain(Css.Classes.Tabs.OverflowFold, root.ClassList);
        Assert.DoesNotContain(Css.Classes.Tabs.Fit, root.ClassList);
        Assert.Empty(cut.FindAll($".{Css.Classes.Tabs.More}"));
    }

    [Fact]
    public void Fold_RendersTheOverflowMenu()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.Overflow, TabsOverflow.Fold)
            .Add(x => x.ChildContent, Tabs()));

        Assert.Contains(Css.Classes.Tabs.OverflowFold, cut.Find($".{Css.Classes.Tabs.Root}").ClassList);
        Assert.Single(cut.FindAll($".{Css.Classes.Tabs.More}"));
    }

    [Fact]
    public void Fit_AddsTheFitClassAndHasNoOverflowMenu()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.Overflow, TabsOverflow.Fit)
            .Add(x => x.ChildContent, Tabs()));

        var root = cut.Find($".{Css.Classes.Tabs.Root}");
        Assert.Contains(Css.Classes.Tabs.Fit, root.ClassList);
        Assert.DoesNotContain(Css.Classes.Tabs.OverflowFold, root.ClassList);
        Assert.Empty(cut.FindAll($".{Css.Classes.Tabs.More}"));
    }

    [Fact]
    public void Fit_MarksTabsWithAnIconSoTheMeasurerCanCompactThem()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.Overflow, TabsOverflow.Fit)
            .Add(x => x.ChildContent, Tabs()));

        var tabs = cut.FindAll("[role=tab]");
        Assert.Equal("true", tabs[0].GetAttribute("data-flare-tab-icon"));
        Assert.Null(tabs[1].GetAttribute("data-flare-tab-icon"));
    }

    [Fact]
    public void SwitchingFromFoldToFitRemovesTheOverflowMenu()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.Overflow, TabsOverflow.Fold)
            .Add(x => x.ChildContent, Tabs()));
        Assert.Single(cut.FindAll($".{Css.Classes.Tabs.More}"));

        cut.Render(p => p.Add(x => x.Overflow, TabsOverflow.Fit));

        Assert.Empty(cut.FindAll($".{Css.Classes.Tabs.More}"));
        Assert.Contains(Css.Classes.Tabs.Fit, cut.Find($".{Css.Classes.Tabs.Root}").ClassList);
    }
}
