using Flare.Components.Tests;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareButtonAuditFollowupTests : FlareTestContext
{
    [Fact]
    public void LinkWithBlankTarget_DefaultsRelToNoopener()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Href, "https://example.com")
            .Add(x => x.Target, "_blank")
            .AddChildContent("Open"));

        Assert.Equal("noopener noreferrer", cut.Find("a").GetAttribute("rel"));
    }

    [Fact]
    public void LinkWithBlankTarget_ExplicitRel_Wins()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Href, "https://example.com")
            .Add(x => x.Target, "_blank")
            .Add(x => x.Rel, "author")
            .AddChildContent("Open"));

        Assert.Equal("author", cut.Find("a").GetAttribute("rel"));
    }

    [Fact]
    public void LinkWithoutBlankTarget_HasNoRel()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Href, "/local")
            .Add(x => x.Target, "_self")
            .AddChildContent("Go"));

        Assert.False(cut.Find("a").HasAttribute("rel"));
    }

    [Fact]
    public void LoadingTemplate_ReplacesDefaultSpinner()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.LoadingTemplate, b => b.AddMarkupContent(0, "<span class=\"my-loader\">wait</span>"))
            .AddChildContent("Save"));

        Assert.Contains("my-loader", cut.Markup);
        Assert.DoesNotContain(Css.Classes.Button.Spinner, cut.Markup);
    }

    [Fact]
    public void LoadingWithoutTemplate_ShowsDefaultSpinner()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true)
            .AddChildContent("Save"));

        Assert.Contains(Css.Classes.Button.Spinner, cut.Markup);
    }

    [Fact]
    public async Task FocusAsync_DoesNotThrow()
    {
        var cut = Render<FlareButton>(p => p.AddChildContent("Focus me"));

        // Loose JSInterop: the element focus round-trip completes without a configured handler.
        await cut.Instance.FocusAsync();
    }

    [Fact]
    public void AdditionalAttributes_CannotOverrideOwnedButtonAttributes()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.AdditionalAttributes, new Dictionary<string, object>
            {
                ["class"] = "splat-class",
                ["style"] = "margin:10px",
                ["disabled"] = "false",
                ["type"] = "submit",
                ["role"] = "link",
                ["aria-disabled"] = "false",
                ["aria-busy"] = "false",
                ["tabindex"] = "0",
                ["data-testid"] = "btn",
                ["aria-label"] = "Splat label",
            })
            .AddChildContent("Save"));

        var button = cut.Find("button");
        Assert.Contains(Css.Classes.Button.Root, button.ClassList);
        Assert.Contains(Css.Classes.Button.Loading, button.ClassList);
        Assert.DoesNotContain("splat-class", button.ClassList);
        Assert.Null(button.GetAttribute("style"));
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Null(button.GetAttribute("role"));
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.Null(button.GetAttribute("tabindex"));
        Assert.Equal("btn", button.GetAttribute("data-testid"));
        Assert.Equal("Splat label", button.GetAttribute("aria-label"));
    }

    [Fact]
    public void AdditionalAttributes_CannotOverrideOwnedLinkAttributes()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Href, "/go")
            .Add(x => x.Target, "_blank")
            .Add(x => x.Rel, "author")
            .Add(x => x.Disabled, true)
            .Add(x => x.AdditionalAttributes, new Dictionary<string, object>
            {
                ["class"] = "splat-class",
                ["style"] = "margin:10px",
                ["href"] = "/evil",
                ["target"] = "_self",
                ["rel"] = "noopener",
                ["role"] = "menuitem",
                ["disabled"] = "false",
                ["aria-disabled"] = "false",
                ["tabindex"] = "0",
                ["data-testid"] = "link",
            })
            .AddChildContent("Go"));

        var link = cut.Find("a");
        Assert.Contains(Css.Classes.Button.Root, link.ClassList);
        Assert.DoesNotContain("splat-class", link.ClassList);
        Assert.Null(link.GetAttribute("style"));
        Assert.Null(link.GetAttribute("href"));
        Assert.Equal("_blank", link.GetAttribute("target"));
        Assert.Equal("author", link.GetAttribute("rel"));
        Assert.Equal("button", link.GetAttribute("role"));
        Assert.Equal("true", link.GetAttribute("aria-disabled"));
        Assert.Equal("-1", link.GetAttribute("tabindex"));
        Assert.Equal("link", link.GetAttribute("data-testid"));
    }

    [Fact]
    public void ParameterClassStyleAndDisabled_StillCombineOnTheButton()
    {
        var cut = Render<FlareButton>(p => p
            .Add(x => x.Class, "my-btn")
            .Add(x => x.Style, "margin-top:1rem")
            .Add(x => x.Disabled, true)
            .AddChildContent("Go"));

        var button = cut.Find("button");
        Assert.Contains(Css.Classes.Button.Root, button.ClassList);
        Assert.Contains("my-btn", button.ClassList);
        Assert.Equal("margin-top:1rem", button.GetAttribute("style"));
        Assert.True(button.HasAttribute("disabled"));
    }
}
