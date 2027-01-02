using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The two-way state contract every component with a bindable state parameter follows:
///
/// - UNCONTROLLED (no <c>XChanged</c> delegate): the component's own state survives a parent re-render.
///   Only a real change of the parameter overrides it.
/// - CONTROLLED (the caller listens): the parameter is authoritative - a parent that receives the change
///   and declines to move the parameter puts the component back.
///
/// The regression these lock down: the "did the parameter change" mirror being written from the event
/// handler with the LOCAL value, which makes the mirror disagree with the parameter, so the next parent
/// re-render for any unrelated reason is misread as an external change and reverts the component.
/// </summary>
public class ControlledStateContractTests : FlareTestContext
{
    // A parent that re-renders for a reason of its own, without touching the child's parameter.
    private sealed class UnrelatedRerenderHost : ComponentBase
    {
        [Parameter] public RenderFragment? ChildContent { get; set; }
        [Parameter] public int Tick { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "data-tick", Tick.ToString());
            builder.AddContent(2, ChildContent);
            builder.CloseElement();
        }
    }

    // ---- FlareCollapse -------------------------------------------------------------------------

    [Fact]
    public void Collapse_Uncontrolled_KeepsOpenStateAcrossAnUnrelatedParentRerender()
    {
        var cut = Render<UnrelatedRerenderHost>(ps => ps
            .Add(p => p.Tick, 0)
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareCollapse>(0);
                b.AddAttribute(1, "Header", "Details");
                b.AddAttribute(2, "ChildContent", (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>")));
                b.CloseComponent();
            })));

        cut.Find("button").Click();
        Assert.Contains(Css.Classes.Collapse.Expanded, cut.Markup);

        // Something else on the page changes; the collapse must not care.
        cut.Render(ps => ps.Add(p => p.Tick, 1));
        Assert.Contains(Css.Classes.Collapse.Expanded, cut.Markup);
    }

    [Fact]
    public void Collapse_Controlled_FollowsTheParameterWhenTheParentDeclinesTheChange()
    {
        var raised = 0;
        var cut = Render<FlareCollapse>(ps => ps
            .Add(p => p.Header, "Details")
            .Add(p => p.Expanded, false)
            // A parent that listens and deliberately keeps Expanded false (e.g. a guard that vetoes).
            .Add(p => p.ExpandedChanged, EventCallback.Factory.Create<bool>(this, _ => raised++))
            .Add(p => p.ChildContent, (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>"))));

        cut.Find("button").Click();
        Assert.Equal(1, raised);

        // The parent re-renders without moving Expanded: the region goes back to what the parent says.
        cut.Render(ps => ps.Add(p => p.Expanded, false));
        Assert.DoesNotContain(Css.Classes.Collapse.Expanded, cut.Markup);
    }

    [Fact]
    public void Collapse_Controlled_AdoptsAnExternalChange()
    {
        var cut = Render<FlareCollapse>(ps => ps
            .Add(p => p.Header, "Details")
            .Add(p => p.Expanded, false)
            .Add(p => p.ExpandedChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(p => p.ChildContent, (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>"))));

        cut.Render(ps => ps.Add(p => p.Expanded, true));
        Assert.Contains(Css.Classes.Collapse.Expanded, cut.Markup);
    }

    [Fact]
    public void Collapse_Uncontrolled_StillAdoptsARealParameterChange()
    {
        var cut = Render<FlareCollapse>(ps => ps
            .Add(p => p.Header, "Details")
            .Add(p => p.Expanded, false)
            .Add(p => p.ChildContent, (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>"))));

        cut.Render(ps => ps.Add(p => p.Expanded, true));
        Assert.Contains(Css.Classes.Collapse.Expanded, cut.Markup);
    }

    // ---- FlareToggleButton ---------------------------------------------------------------------

    [Fact]
    public void ToggleButton_Uncontrolled_KeepsPressedStateAcrossAnUnrelatedParentRerender()
    {
        var cut = Render<UnrelatedRerenderHost>(ps => ps
            .Add(p => p.Tick, 0)
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareToggleButton>(0);
                b.AddAttribute(1, "ChildContent", (RenderFragment)(c => c.AddContent(0, "Bold")));
                b.CloseComponent();
            })));

        var button = cut.Find("button");
        button.Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));

        cut.Render(ps => ps.Add(p => p.Tick, 1));
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
    }

    // ---- FlareAccordionPanel -------------------------------------------------------------------

    // The panel used to copy Expanded once and ignore the parameter forever after, so a controlled parent
    // could not drive it at all. It now runs the same mirror as FlareCollapse above.
    [Fact]
    public void AccordionPanel_Controlled_FollowsAnExternalExpandedChange()
    {
        var cut = Render<FlareAccordionPanel>(ps => ps
            .Add(p => p.Header, "Details")
            .Add(p => p.Expanded, false)
            .Add(p => p.ExpandedChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(p => p.ChildContent, (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>"))));

        Assert.Equal("false", cut.Find("button").GetAttribute("aria-expanded"));

        cut.Render(ps => ps.Add(p => p.Expanded, true));
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-expanded"));
    }

    // The half the old one-shot sync was protecting, and the reason the fix is a mirror rather than a
    // plain assignment: reading the parameter on every set must NOT undo a local toggle when the parent
    // re-renders for its own reasons - which, inside an accordion, it does whenever a sibling moves.
    [Fact]
    public void AccordionPanel_Uncontrolled_KeepsOpenStateAcrossAnUnrelatedParentRerender()
    {
        var cut = Render<UnrelatedRerenderHost>(ps => ps
            .Add(p => p.Tick, 0)
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareAccordionPanel>(0);
                b.AddAttribute(1, "Header", "Details");
                b.AddAttribute(2, "ChildContent", (RenderFragment)(c => c.AddMarkupContent(0, "<p>body</p>")));
                b.CloseComponent();
            })));

        cut.Find("button").Click();
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-expanded"));

        cut.Render(ps => ps.Add(p => p.Tick, 1));
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-expanded"));
    }

    // ---- FlareChoiceGroup ----------------------------------------------------------------------

    private static RenderFragment TwoChoiceCards =>
        c =>
        {
            c.OpenComponent<FlareChoiceCard<string>>(0);
            c.AddAttribute(1, "Value", "a");
            c.CloseComponent();
            c.OpenComponent<FlareChoiceCard<string>>(10);
            c.AddAttribute(11, "Value", "b");
            c.CloseComponent();
        };

    [Fact]
    public void ChoiceGroup_Uncontrolled_KeepsSelectionAcrossAnUnrelatedParentRerender()
    {
        var cut = Render<UnrelatedRerenderHost>(ps => ps
            .Add(p => p.Tick, 0)
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareChoiceGroup<string>>(0);
                b.AddAttribute(1, "ChildContent", TwoChoiceCards);
                b.CloseComponent();
            })));

        cut.FindAll("input[type=radio]")[1].Change();
        Assert.Contains(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[1].ClassName);

        cut.Render(ps => ps.Add(p => p.Tick, 1));
        Assert.Contains(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[1].ClassName);
        Assert.DoesNotContain(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[0].ClassName);
    }

    [Fact]
    public void ChoiceGroup_MultiUncontrolled_KeepsSelectionAcrossAnUnrelatedParentRerender()
    {
        var cut = Render<UnrelatedRerenderHost>(ps => ps
            .Add(p => p.Tick, 0)
            .Add(p => p.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareChoiceGroup<string>>(0);
                b.AddAttribute(1, "MultiSelect", true);
                b.AddAttribute(2, "ChildContent", TwoChoiceCards);
                b.CloseComponent();
            })));

        cut.FindAll("input[type=checkbox]")[0].Change();
        cut.FindAll("input[type=checkbox]")[1].Change();

        cut.Render(ps => ps.Add(p => p.Tick, 1));
        Assert.All(cut.FindAll("input[type=checkbox]"), i => Assert.True(i.HasAttribute("checked")));
    }

    [Fact]
    public void ChoiceGroup_MultiControlled_FollowsTheValuesParameterWhenTheParentDeclinesTheChange()
    {
        var cut = Render<FlareChoiceGroup<string>>(ps => ps
            .Add(p => p.MultiSelect, true)
            .Add(p => p.Values, new[] { "a" })
            .Add(p => p.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string?>>(this, _ => { }))
            .Add(p => p.ChildContent, TwoChoiceCards));

        cut.FindAll("input[type=checkbox]")[1].Change();

        cut.Render(ps => ps.Add(p => p.Values, new[] { "a" }));
        Assert.True(cut.FindAll("input[type=checkbox]")[0].HasAttribute("checked"));
        Assert.False(cut.FindAll("input[type=checkbox]")[1].HasAttribute("checked"));
    }

    // Controlled single-select: the answer lives in the Value parameter, so a parent that listens
    // always wins. This pins the half that matters - the cards follow the parameter on every render,
    // including after the parent moves it itself.
    [Fact]
    public void ChoiceGroup_SelectionFollowsTheValueParameter()
    {
        var cut = Render<FlareChoiceGroup<string>>(ps => ps
            .Add(p => p.Value, "b")
            .Add(p => p.ChildContent, (RenderFragment)(c =>
            {
                c.OpenComponent<FlareChoiceCard<string>>(0);
                c.AddAttribute(1, "Value", "a");
                c.CloseComponent();
                c.OpenComponent<FlareChoiceCard<string>>(10);
                c.AddAttribute(11, "Value", "b");
                c.CloseComponent();
            })));

        Assert.DoesNotContain(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[0].ClassName);
        Assert.Contains(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[1].ClassName);

        cut.Render(ps => ps.Add(p => p.Value, "a"));

        Assert.Contains(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[0].ClassName);
        Assert.DoesNotContain(Css.Classes.ChoiceCard.Selected, cut.FindAll($".{Css.Classes.ChoiceCard.Root}")[1].ClassName);
    }
}
