using Flare.Abstractions;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareListSizeTests : FlareTestContext
{
    [Theory]
    [InlineData(FlareSize.Xs, Css.Classes.List.SizeXs)]
    [InlineData(FlareSize.Sm, Css.Classes.List.SizeSm)]
    [InlineData(FlareSize.Md, Css.Classes.List.SizeMd)]
    [InlineData(FlareSize.Lg, Css.Classes.List.SizeLg)]
    [InlineData(FlareSize.Xl, Css.Classes.List.SizeXl)]
    public void List_SizeSelectsItsSizeClass(FlareSize size, string expectedClass)
    {
        var cut = Render<FlareList<object>>(p => p.Add(x => x.Size, size));

        Assert.Contains(expectedClass, cut.Find($"ul.{Css.Classes.List.Root}").ClassName);
    }

    [Fact]
    public void List_WithoutSizeNamesTheDefaultStep()
    {
        var cut = Render<FlareList<object>>();

        var className = cut.Find($"ul.{Css.Classes.List.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.List.SizeMd, className);
        Assert.DoesNotContain(Css.Classes.List.SizeXs, className);
        Assert.DoesNotContain(Css.Classes.List.SizeSm, className);
        Assert.DoesNotContain(Css.Classes.List.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.List.SizeXl, className);
    }

    [Fact]
    public void List_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareList<object>>());

        Assert.Contains(Css.Classes.List.SizeXs, cut.Find($"ul.{Css.Classes.List.Root}").ClassName);
    }

    [Fact]
    public void List_ExplicitSizeWinsOverScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareList<object>>(list => list.Add(x => x.Size, FlareSize.Lg)));

        var className = cut.Find($"ul.{Css.Classes.List.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.List.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.List.SizeXs, className);
    }

    [Fact]
    public void List_VirtualRootAlsoCarriesSizeClass()
    {
        var cut = Render<FlareList<int>>(p => p
            .Add(x => x.Virtual, true)
            .Add(x => x.Items, [1, 2, 3])
            .Add(x => x.Size, FlareSize.Sm));

        Assert.Contains(Css.Classes.List.SizeSm, cut.Find($"div.{Css.Classes.List.Root}").ClassName);
    }

    [Fact]
    public void List_DenseAndSizeAreIndependent()
    {
        var cut = Render<FlareList<object>>(p => p
            .Add(x => x.Dense, true)
            .Add(x => x.Size, FlareSize.Sm));

        var className = cut.Find($"ul.{Css.Classes.List.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.List.Dense, className);
        Assert.Contains(Css.Classes.List.SizeSm, className);
    }

    [Fact]
    public void List_SizeCascadesToControlsInsideItems()
    {
        var cut = Render<FlareList<object>>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareListItem>(item => item
                .Add(x => x.Primary, "Row")
                .Add(x => x.ChildContent, (RenderFragment)(b =>
                {
                    b.OpenComponent<FlareButton>(0);
                    b.AddAttribute(1, nameof(FlareButton.ChildContent), (RenderFragment)(c => c.AddContent(0, "Action")));
                    b.CloseComponent();
                }))));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }
}
