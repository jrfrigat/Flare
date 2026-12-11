using Flare.Abstractions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public class FlareSizeContainerTests : FlareTestContext
{
    [Fact]
    public void Form_SizeCascadesToFields()
    {
        var cut = Render<FlareForm>(p => p
            .Add(x => x.Model, new FormModel())
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareField<string>>(f => f.Add(x => x.Label, "Name")));

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void Form_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareForm>(form => form
                .Add(x => x.Model, new FormModel())
                .AddChildContent<FlareField<string>>(f => f.Add(x => x.Label, "Name"))));

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void Table_SizeAddsClassAndCascadesToCells()
    {
        var cut = RenderTable(FlareSize.Sm);

        Assert.Contains(Css.Classes.Table.SizeSm, cut.Find("table").ClassName);
        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Table_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent(builder =>
            {
                builder.OpenComponent<FlareTable<object>>(0);
                builder.AddAttribute(1, nameof(FlareTable<object>.ChildContent),
                    (RenderFragment)(cells => BuildCells(cells)));
                builder.CloseComponent();
            }));

        Assert.Contains(Css.Classes.Table.SizeXs, cut.Find("table").ClassName);
        Assert.Contains(Css.Classes.Button.SizeXs, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Table_MediumKeepsTheDefaultMarkup()
    {
        var cut = RenderTable(FlareSize.Md);

        var className = cut.Find("table").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.Table.SizeMd, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeXs, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeSm, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.Table.SizeXl, className);
    }

    [Fact]
    public void Table_DenseStillApplies()
    {
        var cut = Render<FlareTable<object>>(p => p
            .Add(x => x.Dense, true)
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent(builder => BuildCells(builder)));

        Assert.Contains(Css.Classes.Table.Dense, cut.Find("table").ClassName);
    }

    private IRenderedComponent<FlareTable<object>> RenderTable(FlareSize? size) =>
        Render<FlareTable<object>>(p => p
            .Add(x => x.Size, size)
            .AddChildContent(builder => BuildCells(builder)));

    private static void BuildCells(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "tbody");
        builder.OpenElement(1, "tr");
        builder.OpenElement(2, "td");
        builder.OpenComponent<FlareButton>(3);
        builder.AddAttribute(4, nameof(FlareButton.ChildContent), (RenderFragment)(content => content.AddContent(0, "A")));
        builder.CloseComponent();
        builder.CloseElement();
        builder.CloseElement();
        builder.CloseElement();
    }

    private sealed class FormModel
    {
        public string? Name { get; set; }
    }
}
