namespace Flare.Components.Tests;

public class FlareDataTreeExtendedTests : FlareTestContext
{
    [Fact]
    public void RendersRootFlareVtreeElement()
    {
        var items = Array.Empty<string>();
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s)));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VTree}"));
    }

    [Fact]
    public void HasChildren_Param_Exists_RendersWithoutError()
    {
        var items = new[] { "Root" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s))
            .Add(x => x.HasChildren, (Func<string, bool>)(_ => false)));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VTree}"));
    }

    [Fact]
    public void ChildrenProvider_Param_Exists_RendersWithoutError()
    {
        var items = new[] { "Root" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s))
            .Add(x => x.ChildrenProvider,
                (Func<string, Task<IEnumerable<string>>>)(_ =>
                    Task.FromResult(Enumerable.Empty<string>()))));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VTree}"));
    }

    [Fact]
    public void EmptyItems_RendersWithoutError()
    {
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, Array.Empty<string>())
            .Add(x => x.KeySelector, (Func<string, object>)(s => s)));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VTree}"));
    }

    [Fact]
    public void HasChildren_False_NodeRendersLeafSpacer()
    {
        // When HasChildren returns false the expand button is not rendered,
        // instead the leaf spacer span is rendered.
        var items = new[] { "Leaf" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s))
            .Add(x => x.HasChildren, (Func<string, bool>)(_ => false)));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VLeafSpacer}"));
    }

    [Fact]
    public void Items_WithContent_RendersNodes()
    {
        var items = new[] { "Folder A", "Folder B" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s))
            .Add(x => x.HasChildren, (Func<string, bool>)(_ => false)));

        Assert.Equal(2, cut.FindAll($".{Css.Classes.TreeView.VNode}").Count);
    }

    [Fact]
    public void ComponentIsGeneric_AcceptsIntType()
    {
        var items = new[] { 1, 2, 3 };
        var cut = Render<FlareDataTree<int>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<int, object>)(i => i)));

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.TreeView.VTree}"));
    }

    [Fact]
    public void AutoVirtualMode_RendersTheScrollWindow()
    {
        var items = new[] { "Root", "Leaf" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s)));

        Assert.NotEmpty(cut.FindAll("[data-flare-virtual-spacer='before']"));
        Assert.Equal(2, cut.FindAll("[data-flare-virtual-item]").Count);
        Assert.Equal(2, cut.FindAll("[role='treeitem']").Count);
    }

    [Fact]
    public void VirtualizeVirtualMode_KeepsTheFixedItemVirtualizer()
    {
        var items = new[] { "Root", "Leaf" };
        var cut = Render<FlareDataTree<string>>(p => p
            .Add(x => x.Items, items)
            .Add(x => x.KeySelector, (Func<string, object>)(s => s))
            .Add(x => x.VirtualMode, VirtualizationMode.Virtualize));

        Assert.Empty(cut.FindAll("[data-flare-virtual-spacer='before']"));
        Assert.Equal(2, cut.FindAll("[role='treeitem']").Count);
        Assert.NotEmpty(cut.FindComponents<Microsoft.AspNetCore.Components.Web.Virtualization.Virtualize<VirtualTreeNode<string>>>());
    }
}
