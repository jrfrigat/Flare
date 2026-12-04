using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

/// <summary>
/// FlareTreeView/FlareTreeItem as a WAI-ARIA tree: one row in the Tab order even without a selection,
/// arrows move between visible rows, Right/Left walk the hierarchy.
/// </summary>
public class FlareTreeViewKeyboardTests : FlareTestContext
{
    private static RenderFragment Item(string label, bool selected = false, bool expanded = false, params RenderFragment[] children) => builder =>
    {
        builder.OpenComponent<FlareTreeItem>(0);
        builder.AddAttribute(1, nameof(FlareTreeItem.Label), label);
        if (selected) builder.AddAttribute(2, nameof(FlareTreeItem.Selected), true);
        if (expanded) builder.AddAttribute(4, nameof(FlareTreeItem.Expanded), true);
        if (children.Length > 0)
        {
            builder.AddAttribute(3, nameof(FlareTreeItem.ChildContent), (RenderFragment)(content =>
            {
                var sequence = 0;
                foreach (var child in children) content.AddContent(sequence++, child);
            }));
        }
        builder.CloseComponent();
    };

    private IRenderedComponent<FlareTreeView> RenderKeyboardTree() => Render<FlareTreeView>(p => p
        .Add(x => x.AriaLabel, "Projects")
        .AddChildContent(builder =>
        {
            builder.AddContent(0, Item("A", children: [Item("A1"), Item("A2")]));
            builder.AddContent(1, Item("B"));
        }));

    private static string LabelOf(AngleSharp.Dom.IElement item) =>
        item.QuerySelector($".{Css.Classes.TreeView.Label}")?.TextContent.Trim() ?? item.TextContent;

    private static List<string> Rows(IRenderedComponent<FlareTreeView> cut) =>
        cut.FindAll("[role=treeitem]").Select(LabelOf).ToList();

    private static string TabStop(IRenderedComponent<FlareTreeView> cut)
    {
        var stops = cut.FindAll("[role=treeitem][tabindex='0']");
        Assert.Single(stops);
        return LabelOf(stops[0]);
    }

    private static void Press(IRenderedComponent<FlareTreeView> cut, string row, string key) =>
        cut.FindAll("[role=treeitem]").Single(r => LabelOf(r) == row)
            .KeyDown(new KeyboardEventArgs { Key = key });

    [Fact]
    public void WithoutSelection_TheFirstRowIsTheOnlyTabStop() =>
        Assert.Equal("A", TabStop(RenderKeyboardTree()));

    [Fact]
    public void SelectedRow_OwnsTheInitialTabStop()
    {
        var cut = Render<FlareTreeView>(p => p.AddChildContent(builder =>
        {
            builder.AddContent(0, Item("A"));
            builder.AddContent(1, Item("B", selected: true));
        }));

        Assert.Equal("B", TabStop(cut));
    }

    [Fact]
    public void ArrowsHomeAndEnd_MoveTheTabStopThroughVisibleRows()
    {
        var cut = RenderKeyboardTree();

        Press(cut, "A", "ArrowDown");
        Assert.Equal("B", TabStop(cut));
        Press(cut, "B", "ArrowUp");
        Assert.Equal("A", TabStop(cut));
        Press(cut, "A", "End");
        Assert.Equal("B", TabStop(cut));
        Press(cut, "B", "Home");
        Assert.Equal("A", TabStop(cut));
    }

    [Fact]
    public void RightAndLeft_WalkTheHierarchy()
    {
        var cut = RenderKeyboardTree();

        Press(cut, "A", "ArrowRight");
        cut.WaitForAssertion(() => Assert.Equal(["A", "A1", "A2", "B"], Rows(cut)));
        Assert.Equal("A", TabStop(cut));

        Press(cut, "A", "ArrowRight");
        Assert.Equal("A1", TabStop(cut));

        Press(cut, "A1", "ArrowDown");
        Assert.Equal("A2", TabStop(cut));

        Press(cut, "A1", "ArrowLeft");
        Assert.Equal("A", TabStop(cut));

        Press(cut, "A", "ArrowLeft");
        cut.WaitForAssertion(() => Assert.Equal(["A", "B"], Rows(cut)));
        Assert.Equal("A", TabStop(cut));
    }

    [Fact]
    public void ExpandingKeepsTheTabStopOnTheParentWhileChildrenArrive()
    {
        var cut = RenderKeyboardTree();

        Press(cut, "A", "ArrowRight");

        cut.WaitForAssertion(() => Assert.Equal(["A", "A1", "A2", "B"], Rows(cut)));
        Assert.Equal("A", TabStop(cut));
    }

    [Fact]
    public void ClickingARow_MakesItTheTabStop()
    {
        var cut = RenderKeyboardTree();

        cut.FindAll($".{Css.Classes.Tree.ItemRow}").Single(r => r.TextContent == "B").Click();

        Assert.Equal("B", TabStop(cut));
    }

    [Fact]
    public void CollapsingABranch_HandsTheTabStopToTheParent()
    {
        var cut = Render<FlareTreeView>(p => p.AddChildContent(
            Item("A", expanded: true, children: [Item("A1", selected: true)])));

        Assert.Equal("A1", TabStop(cut));

        cut.Find($".{Css.Classes.TreeView.Toggle}").Click();

        cut.WaitForAssertion(() => Assert.DoesNotContain("A1", Rows(cut)));
        Assert.Equal("A", TabStop(cut));
    }

    [Theory]
    [InlineData("Enter")]
    [InlineData(" ")]
    public void EnterAndSpace_TakeTheTabStop(string key)
    {
        var cut = RenderKeyboardTree();

        Press(cut, "B", key);

        Assert.Equal("B", TabStop(cut));
    }
}
