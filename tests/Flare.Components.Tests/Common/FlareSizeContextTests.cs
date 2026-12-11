using Flare.Abstractions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public class FlareSizeContextTests : FlareTestContext
{
    [Fact]
    public void Scope_SizeCascadesToButton()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareButton>(b => b.AddChildContent("A")));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void ExplicitSize_BeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareButton>(b => b
                .Add(x => x.Size, FlareSize.Lg)
                .AddChildContent("A")));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void GroupSize_BeatsExplicitSegmentSize()
    {
        var cut = Render<FlareButtonGroup>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<FlareButton>(b => b
                .Add(x => x.Size, FlareSize.Xl)
                .AddChildContent("A")));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void GroupWithoutSize_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareButtonGroup>(g => g
                .AddChildContent<FlareButton>(b => b.AddChildContent("A"))));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void NestedScopes_NearestWins()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareSizeScope>(inner => inner
                .Add(x => x.Size, FlareSize.Lg)
                .AddChildContent<FlareButton>(b => b.AddChildContent("A"))));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void NullScope_PassesOuterScopeThrough()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareSizeScope>(inner => inner
                .Add(x => x.Size, (FlareSize?)null)
                .AddChildContent<FlareButton>(b => b.AddChildContent("A"))));

        Assert.Contains(Css.Classes.Button.SizeXs, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void ToggleGroup_SizeBeatsExplicitButton()
    {
        var cut = Render<FlareToggleGroup<string>>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<FlareToggleButton>(b => b
                .Add(x => x.Size, FlareSize.Xl)
                .Add(x => x.Value, (object?)"a")
                .AddChildContent("A")));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void ToggleGroupWithoutSize_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareToggleGroup<string>>(g => g
                .AddChildContent<FlareToggleButton>(b => b
                    .Add(x => x.Value, (object?)"a")
                    .AddChildContent("A"))));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void RadioGroup_InheritsScopeWhenSizeNotSupplied()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareRadioGroup<string>>(g => g
                .AddChildContent<FlareRadio<string>>(r => r
                    .Add(x => x.Value, "a")
                    .Add(x => x.Label, "A"))));

        Assert.Contains(Css.Classes.Radio.SizeSm, cut.Find($"label.{Css.Classes.Radio.Root}").ClassName);
    }

    [Fact]
    public void RadioGroup_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareRadioGroup<string>>(g => g
                .Add(x => x.Size, FlareSize.Lg)
                .AddChildContent<FlareRadio<string>>(r => r
                    .Add(x => x.Value, "a")
                    .Add(x => x.Label, "A"))));

        Assert.Contains(Css.Classes.Radio.SizeLg, cut.Find($"label.{Css.Classes.Radio.Root}").ClassName);
    }

    [Fact]
    public void Scope_ReusesContextWhenSizeAndOuterUnchanged()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<SizeContextProbe>());

        var first = cut.FindComponent<SizeContextProbe>().Instance.Context;
        cut.Render(p => p.Add(x => x.Size, FlareSize.Sm));
        var second = cut.FindComponent<SizeContextProbe>().Instance.Context;

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    [Fact]
    public void ButtonGroup_ReusesContextWhenSettingsUnchanged()
    {
        var cut = Render<FlareButtonGroup>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<SizeContextProbe>());

        var first = cut.FindComponent<SizeContextProbe>().Instance.Context;
        cut.Render(p => p.Add(x => x.Size, FlareSize.Lg));
        var second = cut.FindComponent<SizeContextProbe>().Instance.Context;

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    [Fact]
    public void ToggleGroup_ReusesContextWhenSettingsUnchanged()
    {
        var cut = Render<FlareToggleGroup<string>>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<SizeContextProbe>());

        var first = cut.FindComponent<SizeContextProbe>().Instance.Context;
        cut.Render(p => p.Add(x => x.Size, FlareSize.Lg));
        var second = cut.FindComponent<SizeContextProbe>().Instance.Context;

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    [Fact]
    public void RadioGroup_ReusesContextWhenSettingsUnchanged()
    {
        var cut = Render<FlareRadioGroup<string>>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<SizeContextProbe>());

        var first = cut.FindComponent<SizeContextProbe>().Instance.Context;
        cut.Render(p => p.Add(x => x.Size, FlareSize.Lg));
        var second = cut.FindComponent<SizeContextProbe>().Instance.Context;

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    private sealed class SizeContextProbe : ComponentBase
    {
        [CascadingParameter] public IFlareSizeContext? Context { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder) { }
    }
}
