using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// ActiveKey selects a tab by its stable key and reports the key of a selection the user makes,
/// independently of the index binding.
/// </summary>
public class FlareTabsActiveKeyTests : FlareTestContext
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
        b.OpenComponent<FlareTab>(6);
        b.AddAttribute(7, "Label", "Third");
        b.AddAttribute(8, "Key", "third");
        b.CloseComponent();
    };

    private static string[] Selected(IRenderedComponent<FlareTabs> cut) =>
        cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-selected")!).ToArray();

    [Fact]
    public void ActiveKey_SelectsTheMatchingTab()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.ActiveKey, "second")
            .Add(x => x.ChildContent, Tabs()));

        Assert.Equal(["false", "true", "false"], Selected(cut));
    }

    [Fact]
    public void ActiveKey_ChangeMovesTheSelection()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.ActiveKey, "first")
            .Add(x => x.ChildContent, Tabs()));
        Assert.Equal(["true", "false", "false"], Selected(cut));

        cut.Render(p => p.Add(x => x.ActiveKey, "third"));

        Assert.Equal(["false", "false", "true"], Selected(cut));
    }

    [Fact]
    public void ActiveKey_UnknownKeyKeepsTheCurrentSelection()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.ActiveKey, "second")
            .Add(x => x.ChildContent, Tabs()));

        cut.Render(p => p.Add(x => x.ActiveKey, "missing"));

        Assert.Equal(["false", "true", "false"], Selected(cut));
    }

    [Fact]
    public async Task ActiveKey_ClickingATabReportsItsKeyAndIndex()
    {
        string? reportedKey = null;
        var reportedIndex = -1;
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.ActiveKey, "first")
            .Add(x => x.ActiveKeyChanged, key => reportedKey = key)
            .Add(x => x.ActiveIndexChanged, index => reportedIndex = index)
            .Add(x => x.ChildContent, Tabs()));

        await cut.FindAll("[role=tab]")[2].ClickAsync(new());

        Assert.Equal("third", reportedKey);
        Assert.Equal(2, reportedIndex);
        Assert.Equal(["false", "false", "true"], Selected(cut));
    }

    [Fact]
    public void ActiveKey_FollowsATabThroughControlledReordering()
    {
        var cut = Render<FlareTabs>(p => p
            .Add(x => x.ActiveKey, "second")
            .Add(x => x.TabOrder, new[] { "third", "second", "first" })
            .Add(x => x.ChildContent, Tabs()));

        Assert.Equal(["false", "true", "false"], Selected(cut));
        Assert.Equal(["Third", "Second", "First"],
            cut.FindAll("[role=tab]").Select(tab => tab.GetAttribute("aria-label")!).ToArray());
    }
}
