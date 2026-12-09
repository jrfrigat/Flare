using Flare.Components.Tests;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

public class FlareButtonFamilyAuditTests : FlareTestContext
{
    // ---- FlareIconButton ----

    [Fact]
    public void IconButton_EdgeStart_AddsEdgeClassToInnerButton()
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.Add).Add(x => x.Edge, ButtonEdge.Start).Add(x => x.AriaLabel, "add"));

        Assert.Contains(Css.Classes.Button.EdgeStart, cut.Find("button").ClassName);
    }

    [Theory]
    [InlineData(IconButtonWidth.Narrow, Css.Classes.Button.IconOnlyNarrow)]
    [InlineData(IconButtonWidth.Wide, Css.Classes.Button.IconOnlyWide)]
    public void IconButton_Width_AddsTheWidthClass(IconButtonWidth width, string expected)
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.Add).Add(x => x.Width, width).Add(x => x.AriaLabel, "add"));

        Assert.Contains(expected, cut.Find("button").ClassName);
    }

    [Fact]
    public void IconButton_Selected_AddsTheSelectedClassAndKeepsAriaPressed()
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.Add).Add(x => x.Selected, true)
            .Add(x => x.AriaPressed, true).Add(x => x.AriaLabel, "add"));

        var button = cut.Find("button");
        Assert.Contains(Css.Classes.Button.Selected, button.ClassName);
        Assert.Equal("true", button.GetAttribute("aria-pressed"));
    }

    [Fact]
    public void IconButton_DefaultWidth_AddsNoWidthClass()
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.Add).Add(x => x.AriaLabel, "add"));

        var cls = cut.Find("button").ClassName ?? string.Empty;
        Assert.DoesNotContain(Css.Classes.Button.IconOnlyNarrow, cls);
        Assert.DoesNotContain(Css.Classes.Button.IconOnlyWide, cls);
    }

    [Fact]
    public void IconButton_BlankTargetLink_DefaultsRelNoopener()
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.OpenInNew).Add(x => x.Href, "https://example.com")
            .Add(x => x.Target, "_blank").Add(x => x.AriaLabel, "open"));

        Assert.Equal("noopener noreferrer", cut.Find("a").GetAttribute("rel"));
    }

    [Fact]
    public async Task IconButton_FocusAsync_DoesNotThrow()
    {
        var cut = Render<FlareIconButton>(p => p.Add(x => x.Icon, FlareIcons.Add).Add(x => x.AriaLabel, "add"));
        await cut.Instance.FocusAsync();
    }

    // ---- FlareToggleButton ----

    [Fact]
    public void ToggleButton_EdgeEnd_AddsEdgeClass()
    {
        var cut = Render<FlareToggleButton>(p => p.Add(x => x.Edge, ButtonEdge.End).AddChildContent("B"));
        Assert.Contains(Css.Classes.Button.EdgeEnd, cut.Find("button").ClassName);
    }

    [Fact]
    public async Task ToggleButton_Toggle_FlipsPressed()
    {
        var cut = Render<FlareToggleButton>(p => p.AddChildContent("B"));

        await cut.InvokeAsync(() => cut.Instance.Toggle());
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));

        await cut.InvokeAsync(() => cut.Instance.Toggle());
        Assert.Equal("false", cut.Find("button").GetAttribute("aria-pressed"));
    }

    [Fact]
    public async Task ToggleButton_SetToggledAsync_SetsPressed()
    {
        var cut = Render<FlareToggleButton>(p => p.AddChildContent("B"));

        await cut.InvokeAsync(() => cut.Instance.SetToggledAsync(true));
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
    }

    // ---- FlareToggleGroup ----

    [Fact]
    public void ToggleGroup_Mandatory_KeepsSelectionOnReclick()
    {
        string? val = "a";
        var cut = Render<FlareToggleGroup<string>>(p => p
            .Add(x => x.Value, val)
            .Add(x => x.Mandatory, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, v => val = v))
            .AddChildContent<FlareToggleButton>(cp => cp.Add(b => b.Value, "a").AddChildContent("A")));

        cut.Find("button").Click();

        Assert.Equal("a", val); // clicking the active item does not deselect it
    }

    [Fact]
    public void ToggleGroup_SingleSelect_DeselectsOnReclick()
    {
        string? val = "a";
        var cut = Render<FlareToggleGroup<string>>(p => p
            .Add(x => x.Value, val)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, v => val = v))
            .AddChildContent<FlareToggleButton>(cp => cp.Add(b => b.Value, "a").AddChildContent("A")));

        cut.Find("button").Click();

        Assert.Null(val); // default single-select is deselectable
    }

    [Fact]
    public void ToggleGroup_CheckMark_RendersCheckOnSelected()
    {
        var cut = Render<FlareToggleGroup<string>>(p => p
            .Add(x => x.Value, "a")
            .Add(x => x.CheckMark, true)
            .AddChildContent<FlareToggleButton>(cp => cp.Add(b => b.Value, "a").AddChildContent("A")));

        // The check rides in the button's leading-icon slot, in front of whatever state icon is there.
        Assert.Contains(FlareIcons.Check.Data, cut.Markup);
    }

    // ---- FlareSplitButton ----

    [Fact]
    public async Task SplitButton_FocusAsync_DoesNotThrow()
    {
        var cut = Render<FlareSplitButton>(p => p.AddChildContent("Save"));
        await cut.InvokeAsync(() => cut.Instance.FocusAsync());
    }

    // ---- FlareFloatingActionButton ----

    [Fact]
    public void Fab_OnClick_ReceivesMouseEvent()
    {
        var clicked = false;
        var cut = Render<FlareFloatingActionButton>(p => p
            .Add(x => x.AriaLabel, "add")
            .Add(x => x.Position, FabPosition.Static)
            .Add(x => x.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, () => clicked = true)));

        cut.Find("button").Click();

        Assert.True(clicked);
    }

    [Fact]
    public async Task Fab_FocusAsync_DoesNotThrow()
    {
        var cut = Render<FlareFloatingActionButton>(p => p
            .Add(x => x.AriaLabel, "add").Add(x => x.Position, FabPosition.Static));
        await cut.InvokeAsync(() => cut.Instance.FocusAsync());
    }
}
