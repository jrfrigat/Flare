using Flare.Abstractions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public class FlareTreeViewSizeTests : FlareTestContext
{
    private static RenderFragment ButtonFragment() => builder =>
    {
        builder.OpenComponent<FlareButton>(0);
        builder.AddAttribute(1, nameof(FlareButton.ChildContent), (RenderFragment)(b => b.AddContent(0, "Action")));
        builder.CloseComponent();
    };

    private static RenderFragment TreeFragment(RenderFragment? trailing = null) => builder =>
    {
        builder.OpenComponent<FlareTreeView>(0);
        if (trailing is not null)
        {
            builder.AddAttribute(1, nameof(FlareTreeView.ChildContent), (RenderFragment)(tree =>
            {
                tree.OpenComponent<FlareTreeItem>(0);
                tree.AddAttribute(1, nameof(FlareTreeItem.Label), "Row");
                tree.AddAttribute(2, nameof(FlareTreeItem.TrailingContent), trailing);
                tree.CloseComponent();
            }));
        }
        builder.CloseComponent();
    };

    [Theory]
    [InlineData(FlareSize.Xs, Css.Classes.TreeView.SizeXs)]
    [InlineData(FlareSize.Sm, Css.Classes.TreeView.SizeSm)]
    [InlineData(FlareSize.Md, Css.Classes.TreeView.SizeMd)]
    [InlineData(FlareSize.Lg, Css.Classes.TreeView.SizeLg)]
    [InlineData(FlareSize.Xl, Css.Classes.TreeView.SizeXl)]
    public void Tree_SizeSelectsItsSizeClass(FlareSize size, string expectedClass)
    {
        var cut = Render<FlareTreeView>(p => p.Add(x => x.Size, size));

        var root = cut.Find($".{Css.Classes.TreeView.Root}");
        Assert.Contains(expectedClass, root.ClassName);
    }

    [Fact]
    public void Tree_WithoutSizeNamesTheDefaultStep()
    {
        var cut = Render<FlareTreeView>();

        var className = cut.Find($".{Css.Classes.TreeView.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.TreeView.SizeMd, className);
        Assert.DoesNotContain(Css.Classes.TreeView.SizeXs, className);
        Assert.DoesNotContain(Css.Classes.TreeView.SizeSm, className);
        Assert.DoesNotContain(Css.Classes.TreeView.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.TreeView.SizeXl, className);
    }

    [Fact]
    public void Tree_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent(TreeFragment()));

        Assert.Contains(Css.Classes.TreeView.SizeXs, cut.Find($".{Css.Classes.TreeView.Root}").ClassName);
    }

    [Fact]
    public void Tree_ExplicitSizeWinsOverScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<FlareTreeView>(0);
                builder.AddAttribute(1, nameof(FlareTreeView.Size), FlareSize.Lg);
                builder.CloseComponent();
            }));

        var className = cut.Find($".{Css.Classes.TreeView.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.TreeView.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.TreeView.SizeXs, className);
    }

    [Fact]
    public void Tree_SizeCascadesToControlsInsideRows()
    {
        var cut = Render<FlareTreeView>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .Add(x => x.ChildContent, (RenderFragment)(tree =>
            {
                tree.OpenComponent<FlareTreeItem>(0);
                tree.AddAttribute(1, nameof(FlareTreeItem.Label), "Row");
                tree.AddAttribute(2, nameof(FlareTreeItem.TrailingContent), ButtonFragment());
                tree.CloseComponent();
            })));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }
}
