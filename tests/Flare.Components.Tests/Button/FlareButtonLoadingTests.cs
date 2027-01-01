using Flare.Components.Tests;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareButtonLoadingTests : FlareTestContext
{
    [Fact]
    public void Loading_False_RendersChildContent()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, false)
            .AddChildContent("Click Me"));

        Assert.Contains("Click Me", cut.Find($".{Css.Classes.Button.Label}").TextContent);
    }

    [Fact]
    public void Loading_True_RendersSpinner()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true));

        Assert.NotEmpty(cut.FindAll($"span.{Css.Classes.Button.Spinner}"));
    }

    [Fact]
    public void Loading_True_AddsLoadingClass()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true));

        Assert.Contains(Css.Classes.Button.Loading, cut.Find("button").ClassName ?? "");
    }

    [Fact]
    public void Loading_True_DisablesButton()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Loading_True_SetsAriaBusy()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true));

        Assert.Equal("true", cut.Find("button").GetAttribute("aria-busy"));
    }

    [Fact]
    public void Loading_True_WithLoadingText_ShowsLoadingTextInLabel()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingText, "Saving..."));

        Assert.Contains("Saving...", cut.Find($".{Css.Classes.Button.Label}").TextContent);
    }

    [Fact]
    public void Loading_False_DoesNotShowSpinner()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, false));

        Assert.Empty(cut.FindAll($"span.{Css.Classes.Button.Spinner}"));
    }

    [Fact]
    public void DefaultState_RendersNormally()
    {
        var cut = Render<FlareButton>(p => p
            .AddChildContent("Submit"));

        Assert.NotEmpty(cut.FindAll($"button.{Css.Classes.Button.Root}"));
        Assert.False(cut.Find("button").HasAttribute("disabled"));
    }

    private static RenderFragment LeadingIcon => b => b.AddMarkupContent(0, "<i class=\"lead\"></i>");

    [Fact]
    public void LoadingToggle_SwapsSpinnerAndLeadingIconWithoutSharingNodes()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.LeadingIcon, LeadingIcon)
            .AddChildContent("Save")
            .Add(x => x.AriaLabel, "Save"));

        Assert.Single(cut.FindAll($".{Css.Classes.Button.IconLeading}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Button.Spinner}"));

        cut.Render(p => p
            .Add(x => x.LeadingIcon, LeadingIcon)
            .AddChildContent("Save")
            .Add(x => x.AriaLabel, "Save")
            .Add(x => x.Loading, true));

        Assert.Single(cut.FindAll($".{Css.Classes.Button.Spinner}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Button.IconLeading}"));
        Assert.Equal("Save", cut.Find($".{Css.Classes.Button.Label}").TextContent);

        cut.Render(p => p
            .Add(x => x.LeadingIcon, LeadingIcon)
            .AddChildContent("Save")
            .Add(x => x.AriaLabel, "Save")
            .Add(x => x.Loading, false));

        Assert.Single(cut.FindAll($".{Css.Classes.Button.IconLeading}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Button.Spinner}"));
        Assert.Equal("Save", cut.Find($".{Css.Classes.Button.Label}").TextContent);
    }

    [Fact]
    public void LoadingToggle_SwitchesBetweenLoadingTextAndChildContent()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingText, "Saving...")
            .AddChildContent("Save"));

        Assert.Equal("Saving...", cut.Find($".{Css.Classes.Button.Label}").TextContent);

        cut.Render(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingText, (string?)null)
            .AddChildContent("Save"));

        Assert.Equal("Save", cut.Find($".{Css.Classes.Button.Label}").TextContent);
    }

    [Fact]
    public void IconOnly_WithLoadingText_StaysSquareAndShowsOnlyTheSpinner()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.LeadingIcon, LeadingIcon)
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingText, "Saving...")
            .Add(x => x.AriaLabel, "Save"));

        var button = cut.Find("button");
        Assert.Contains(Css.Classes.Button.IconOnly, button.ClassList);
        Assert.DoesNotContain(Css.Classes.Button.Labelled, button.ClassList);
        Assert.Single(cut.FindAll($".{Css.Classes.Button.Spinner}"));
        Assert.Empty(cut.FindAll($".{Css.Classes.Button.Label}"));
        Assert.DoesNotContain("Saving...", cut.Markup);
    }

    [Fact]
    public void LabelledButton_WithLoadingText_StaysLabelled()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.LeadingIcon, LeadingIcon)
            .AddChildContent("Save")
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingText, "Saving..."));

        var button = cut.Find("button");
        Assert.DoesNotContain(Css.Classes.Button.IconOnly, button.ClassList);
        Assert.Contains(Css.Classes.Button.Labelled, button.ClassList);
        Assert.Equal("Saving...", cut.Find($".{Css.Classes.Button.Label}").TextContent);
    }
}
