using AngleSharp.Dom;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

/// <summary>
/// FlareMenuButton is the menu's button half: the popup ARIA sits on the focusable button, the chevron
/// is drawn and turned, and the open state comes from the menu rather than a copy kept here. These
/// tests pin that contract; the menu's own behavior stays covered by the FlareMenu tests.
/// </summary>
public sealed class FlareMenuButtonTests : FlareTestContext
{
    private RenderFragment OneItem(Action? clicked = null) => b =>
    {
        b.OpenComponent<FlareMenuItem>(0);
        b.AddAttribute(1, nameof(FlareMenuItem.ChildContent), (RenderFragment)(c => c.AddContent(0, "Save")));
        if (clicked is not null)
            b.AddAttribute(2, nameof(FlareMenuItem.OnClick), EventCallback.Factory.Create(this, clicked));
        b.CloseComponent();
    };

    private static IElement Trigger(IRenderedComponent<FlareMenuButton> cut) =>
        cut.Find($"button.{Css.Classes.MenuButton.Button}");

    private IRenderedComponent<FlareMenuButton> RenderButton(
        RenderFragment? label = null,
        RenderFragment? items = null,
        string? ariaLabel = null) =>
        Render<FlareMenuButton>(p =>
        {
            if (label is not null) p.Add(x => x.ChildContent, label);
            if (items is not null) p.Add(x => x.MenuItems, items);
            if (ariaLabel is not null) p.Add(x => x.AriaLabel, ariaLabel);
        });

    [Fact]
    public void LabelledButton_RendersTheLabelAndTheChevronOnAButton()
    {
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"));

        var button = Trigger(cut);
        Assert.Equal("button", button.TagName.ToLowerInvariant());
        Assert.Contains("Actions", button.TextContent);
        Assert.Contains(Css.Classes.MenuButton.Button, button.ClassName);
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.MenuButton.Caret}"));
        Assert.Null(button.GetAttribute("aria-label"));
    }

    // The wrapper around the activator has no role; only the button is reachable, so only the button
    // may claim the popup.
    [Fact]
    public void ThePopupAriaSitsOnTheButton()
    {
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"));

        var button = Trigger(cut);
        Assert.Equal("menu", button.GetAttribute("aria-haspopup"));
        Assert.Equal("false", button.GetAttribute("aria-expanded"));
        Assert.False(string.IsNullOrEmpty(button.GetAttribute("aria-controls")));
    }

    [Fact]
    public async Task OpeningFlipsExpandedAndTheOpenClass()
    {
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"), items: OneItem());

        await cut.InvokeAsync(() => Trigger(cut).Click(new MouseEventArgs { Detail = 1 }));

        Assert.Equal("true", Trigger(cut).GetAttribute("aria-expanded"));
        Assert.Contains(Css.Classes.MenuButton.Open, Trigger(cut).ClassName);
        Assert.NotEmpty(cut.FindAll("[role=menu]"));
    }

    [Fact]
    public async Task AriaLabelNamesTheButtonAndThePanel()
    {
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"), items: OneItem(), ariaLabel: "File actions");

        await cut.InvokeAsync(() => Trigger(cut).Click(new MouseEventArgs { Detail = 1 }));

        Assert.Equal("File actions", Trigger(cut).GetAttribute("aria-label"));
        Assert.Equal("File actions", cut.Find("[role=menu]").GetAttribute("aria-label"));
    }

    // A chevron-only button has no visible text to name it, so it takes the localized fallback and the
    // icon-only treatment of FlareButton.
    [Fact]
    public void IconOnlyButton_FallsBackToTheMoreActionsName()
    {
        var cut = RenderButton(items: OneItem());

        var button = Trigger(cut);
        Assert.Contains(Css.Classes.Button.IconOnly, button.ClassName);
        Assert.Equal("More actions", button.GetAttribute("aria-label"));
    }

    [Fact]
    public void AnUnmatchedAriaLabel_LandsOnTheButtonNotTheRoot()
    {
        var cut = Render<FlareMenuButton>(p => p
            .AddUnmatched("aria-label", "Icon action")
            .Add(x => x.MenuItems, OneItem()));

        Assert.Equal("Icon action", Trigger(cut).GetAttribute("aria-label"));
        Assert.Null(cut.Find($".{Css.Classes.MenuButton.Root}").GetAttribute("aria-label"));
    }

    [Fact]
    public void AnExplicitAriaLabelWinsOverAnUnmatchedOne()
    {
        var cut = Render<FlareMenuButton>(p => p
            .Add(x => x.AriaLabel, "Explicit")
            .AddUnmatched("aria-label", "Unmatched"));

        Assert.Equal("Explicit", Trigger(cut).GetAttribute("aria-label"));
    }

    [Fact]
    public async Task MenuItemRunsItsActionAndClosesTheMenu()
    {
        var clicked = false;
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"), items: OneItem(() => clicked = true));

        await cut.InvokeAsync(() => Trigger(cut).Click(new MouseEventArgs { Detail = 1 }));
        await cut.InvokeAsync(() => cut.Find("[role=menuitem]").Click());

        Assert.True(clicked);
        Assert.Empty(cut.FindAll("[role=menu]"));
    }

    [Fact]
    public async Task OpenAndCloseAreProgrammatic()
    {
        var cut = RenderButton(label: b => b.AddMarkupContent(0, "Actions"), items: OneItem());

        await cut.InvokeAsync(() => cut.Instance.OpenAsync());
        Assert.Contains(Css.Classes.MenuButton.Open, Trigger(cut).ClassName);

        await cut.InvokeAsync(() => cut.Instance.CloseAsync());
        Assert.DoesNotContain(Css.Classes.MenuButton.Open, Trigger(cut).ClassName);
    }

    // ButtonContent is the escape hatch: it replaces the label and the chevron, while the component
    // still owns the menu and the ARIA.
    [Fact]
    public void ButtonContentReplacesTheLabelAndTheChevron()
    {
        var cut = Render<FlareMenuButton>(p => p
            .Add(x => x.ButtonContent, b => b.AddMarkupContent(0, "<span class=\"custom\">Custom</span>")));

        Assert.NotEmpty(cut.FindAll(".custom"));
        Assert.Empty(cut.FindAll($".{Css.Classes.MenuButton.Caret}"));
        Assert.Equal("menu", Trigger(cut).GetAttribute("aria-haspopup"));
    }
}
