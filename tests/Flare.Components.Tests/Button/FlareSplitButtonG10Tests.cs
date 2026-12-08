using Flare.Components.Tests;

namespace Flare.Components.Tests;

public class FlareSplitButtonG10Tests : FlareTestContext
{
    [Fact]
    public void AriaLabel_NamesThePrimaryActionAndMenuAriaLabelNamesTheTrigger()
    {
        var cut = Render<FlareSplitButton>(p => p
            .Add(x => x.AriaLabel, "Export")
            .Add(x => x.MenuAriaLabel, "Export options")
            .AddChildContent("Go"));

        Assert.Equal("Export", cut.Find($"button.{Css.Classes.SplitButton.Main}").GetAttribute("aria-label"));
        Assert.Equal("Export options", cut.Find($"button.{Css.Classes.SplitButton.Trigger}").GetAttribute("aria-label"));
    }

    [Fact]
    public void AnUnmatchedAriaLabel_LandsOnThePrimaryActionNotTheWrapper()
    {
        var cut = Render<FlareSplitButton>(p => p
            .AddUnmatched("aria-label", "Icon action")
            .AddUnmatched("data-testid", "split")
            .AddChildContent("<span aria-hidden=\"true\">*</span>"));

        Assert.Equal("Icon action", cut.Find($"button.{Css.Classes.SplitButton.Main}").GetAttribute("aria-label"));
        var root = cut.Find($".{Css.Classes.SplitButton.Root}");
        Assert.Null(root.GetAttribute("aria-label"));
        Assert.Equal("split", root.GetAttribute("data-testid"));
    }

    [Fact]
    public void AriaLabelledBy_ReachesThePrimaryAction()
    {
        var cut = Render<FlareSplitButton>(p => p
            .Add(x => x.AriaLabelledBy, "export-heading")
            .AddChildContent("Go"));

        Assert.Equal("export-heading", cut.Find($"button.{Css.Classes.SplitButton.Main}").GetAttribute("aria-labelledby"));
        Assert.Null(cut.Find($".{Css.Classes.SplitButton.Root}").GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void AnExplicitAriaLabel_WinsOverAnUnmatchedOne()
    {
        var cut = Render<FlareSplitButton>(p => p
            .Add(x => x.AriaLabel, "Explicit")
            .AddUnmatched("aria-label", "Unmatched")
            .AddChildContent("Go"));

        Assert.Equal("Explicit", cut.Find($"button.{Css.Classes.SplitButton.Main}").GetAttribute("aria-label"));
        Assert.Null(cut.Find($".{Css.Classes.SplitButton.Root}").GetAttribute("aria-label"));
    }

    [Fact]
    public void FullWidth_AddsFullClass()
    {
        var cut = Render<FlareSplitButton>(p => p.Add(x => x.FullWidth, true).AddChildContent("Save"));
        Assert.Contains(Css.Classes.SplitButton.Full, cut.Find($".{Css.Classes.SplitButton.Root}").ClassName);
    }

    [Fact]
    public void Href_RendersPrimaryAsLink()
    {
        var cut = Render<FlareSplitButton>(p => p.Add(x => x.Href, "/go").AddChildContent("Go"));
        var main = cut.Find($"a.{Css.Classes.SplitButton.Main}");
        Assert.Equal("/go", main.GetAttribute("href"));
    }

    [Fact]
    public void Href_BlankTarget_DefaultsRelNoopener()
    {
        var cut = Render<FlareSplitButton>(p => p
            .Add(x => x.Href, "https://example.com").Add(x => x.Target, "_blank").AddChildContent("Go"));
        Assert.Equal("noopener noreferrer", cut.Find($"a.{Css.Classes.SplitButton.Main}").GetAttribute("rel"));
    }

    [Fact]
    public void Loading_ShowsSpinnerOnPrimary()
    {
        var cut = Render<FlareSplitButton>(p => p.Add(x => x.Loading, true).AddChildContent("Save"));
        Assert.Contains(Css.Classes.Button.Spinner, cut.Markup);
    }

    // The open state lives on the trigger, which is the button the menu talks to; the split root no
    // longer mirrors it.
    [Fact]
    public async Task OpenAndClose_FlipsTheTriggersOpenClass()
    {
        var cut = Render<FlareSplitButton>(p => p.AddChildContent("Save"));

        await cut.InvokeAsync(() => cut.Instance.Open());
        Assert.Contains(Css.Classes.MenuButton.Open,
            cut.Find($"button.{Css.Classes.SplitButton.Trigger}").ClassName);

        await cut.InvokeAsync(() => cut.Instance.Close());
        Assert.DoesNotContain(Css.Classes.MenuButton.Open,
            cut.Find($"button.{Css.Classes.SplitButton.Trigger}").ClassName);
    }
}
