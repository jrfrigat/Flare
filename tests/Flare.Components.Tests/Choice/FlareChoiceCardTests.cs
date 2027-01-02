using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

public class FlareChoiceCardTests : FlareTestContext
{
    /// <summary>A group with two cards, so a card renders with the context it never renders without.</summary>
    private sealed class ChoiceHost : ComponentBase
    {
        [Parameter] public string? Value { get; set; }
        [Parameter] public EventCallback<string?> ValueChanged { get; set; }
        [Parameter] public bool GroupDisabled { get; set; }
        [Parameter] public bool CardDisabled { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            b.OpenComponent<FlareChoiceGroup<string>>(0);
            b.AddAttribute(1, "Value", (object?)Value);
            b.AddAttribute(2, "ValueChanged", ValueChanged);
            b.AddAttribute(3, "Disabled", GroupDisabled);
            b.AddAttribute(4, "ChildContent", (RenderFragment)(c =>
            {
                c.OpenComponent<FlareChoiceCard<string>>(0);
                c.AddAttribute(1, "Value", "deny");
                c.AddAttribute(2, "Title", "Block the run");
                c.AddAttribute(3, "Hint", "The overlapping card waits");
                c.CloseComponent();

                c.OpenComponent<FlareChoiceCard<string>>(10);
                c.AddAttribute(11, "Value", "ask");
                c.AddAttribute(12, "Title", "Warn and ask");
                c.AddAttribute(13, "Disabled", CardDisabled);
                c.CloseComponent();
            }));
            b.CloseComponent();
        }
    }

    [Fact]
    public void ClassAndStyleStayOnTheRootWhileControlAttributesNameTheRadio()
    {
        var cut = Render<FlareChoiceCard<string>>(p => p
            .Add(x => x.Value, "allow")
            .Add(x => x.Title, "Allow")
            .Add(x => x.Class, "local-card")
            .Add(x => x.Style, "color:red")
            .AddUnmatched("id", "choice-allow")
            .AddUnmatched("data-testid", "choice")
            .AddUnmatched("aria-label", "Allow this run"));

        var root = cut.Find($".{Css.Classes.ChoiceCard.Root}");
        Assert.Contains("local-card", root.ClassName);
        Assert.Equal("color:red", root.GetAttribute("style"));

        var radio = cut.Find($"input.{Css.Classes.ChoiceCard.Input}");
        Assert.Equal("choice-allow", radio.GetAttribute("id"));
        Assert.Equal("choice", radio.GetAttribute("data-testid"));
        Assert.Equal("Allow this run", radio.GetAttribute("aria-label"));
        Assert.Equal("radio", radio.GetAttribute("type"));
    }

    [Fact]
    public void RendersTitleAndHint()
    {
        var cut = Render<ChoiceHost>();

        Assert.Contains("Block the run", cut.FindAll($".{Css.Classes.ChoiceCard.Title}")[0].TextContent);
        Assert.Contains("The overlapping card waits", cut.Find($".{Css.Classes.ChoiceCard.Hint}").TextContent);
    }

    [Fact]
    public void RendersNativeRadiosSharingTheGroupName()
    {
        var cut = Render<ChoiceHost>();

        var inputs = cut.FindAll("input[type=radio]");
        Assert.Equal(2, inputs.Count);

        var name = inputs[0].GetAttribute("name");
        Assert.False(string.IsNullOrEmpty(name));
        Assert.All(inputs, i => Assert.Equal(name, i.GetAttribute("name")));
    }

    [Fact]
    public void MarksTheCardWhoseValueMatchesTheGroupSelected()
    {
        var cut = Render<ChoiceHost>(p => p.Add(x => x.Value, "ask"));

        var inputs = cut.FindAll("input[type=radio]");
        Assert.False(inputs[0].HasAttribute("checked"));
        Assert.True(inputs[1].HasAttribute("checked"));

        var cards = cut.FindAll($".{Css.Classes.ChoiceCard.Root}");
        Assert.DoesNotContain(Css.Classes.ChoiceCard.Selected, cards[0].ClassName);
        Assert.Contains(Css.Classes.ChoiceCard.Selected, cards[1].ClassName);
    }

    [Fact]
    public void RendersNoCheckedInputWhenNothingIsSelected()
    {
        var cut = Render<ChoiceHost>();

        Assert.All(cut.FindAll("input[type=radio]"), i => Assert.False(i.HasAttribute("checked")));
    }

    [Fact]
    public void GroupDisabledDisablesEveryCard()
    {
        var cut = Render<ChoiceHost>(p => p.Add(x => x.GroupDisabled, true));

        Assert.All(cut.FindAll("input[type=radio]"), i => Assert.True(i.HasAttribute("disabled")));
        Assert.All(cut.FindAll($".{Css.Classes.ChoiceCard.Root}"),
            c => Assert.Contains(Css.Classes.ChoiceCard.Disabled, c.ClassName));
    }

    [Fact]
    public void CardDisabledDisablesOnlyThatCard()
    {
        var cut = Render<ChoiceHost>(p => p.Add(x => x.CardDisabled, true));

        var inputs = cut.FindAll("input[type=radio]");
        Assert.False(inputs[0].HasAttribute("disabled"));
        Assert.True(inputs[1].HasAttribute("disabled"));
    }

    [Fact]
    public void ChoosingACardRaisesTheGroupsValueChanged()
    {
        var raised = new List<string?>();
        var cut = Render<ChoiceHost>(p => p
            .Add(x => x.Value, "deny")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, v => raised.Add(v))));

        cut.FindAll("input[type=radio]")[1].Change();

        Assert.Equal(new string?[] { "ask" }, raised);
    }

    [Fact]
    public void TitleAndHintContentSlotsReplaceTheStringParameters()
    {
        var cut = Render<FlareChoiceCard<string>>(p => p
            .Add(x => x.Title, "Plain title")
            .Add(x => x.Hint, "Plain hint")
            .Add(x => x.TitleContent, (RenderFragment)(b => b.AddContent(0, "Rich title")))
            .Add(x => x.HintContent, (RenderFragment)(b => b.AddContent(0, "Rich hint"))));

        var title = cut.Find($".{Css.Classes.ChoiceCard.Title}");
        Assert.Contains("Rich title", title.TextContent);
        Assert.DoesNotContain("Plain title", title.TextContent);
        var hint = cut.Find($".{Css.Classes.ChoiceCard.Hint}");
        Assert.Contains("Rich hint", hint.TextContent);
        Assert.DoesNotContain("Plain hint", hint.TextContent);
    }

    [Fact]
    public void ChildContentIsRenderedInTheCardBody()
    {
        var cut = Render<FlareChoiceCard<string>>(p => p
            .Add(x => x.Title, "Title")
            .Add(x => x.ChildContent, (RenderFragment)(b => b.AddContent(0, "Extra line"))));

        Assert.Contains("Extra line", cut.Find($".{Css.Classes.ChoiceCard.Body}").TextContent);
    }

    [Fact]
    public void MultiSelectCardRendersACheckboxWithoutAName()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareChoiceCard<string>>(0);
                b.AddAttribute(1, nameof(FlareChoiceCard<string>.Value), "a");
                b.CloseComponent();
            })));

        var input = cut.Find("input");
        Assert.Equal("checkbox", input.GetAttribute("type"));
        Assert.Null(input.GetAttribute("name"));
    }

    private sealed class ContextCard : ComponentBase
    {
        [CascadingParameter] public FlareChoiceGroupContext? Group { get; set; }
        [Parameter] public string? Value { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            b.OpenElement(0, "button");
            b.AddAttribute(1, "type", "button");
            b.AddAttribute(2, "class", "context-card");
            b.AddAttribute(3, "data-value", Value);
            b.AddAttribute(4, "data-selected", Group?.IsSelected(Value) == true ? "true" : "false");
            b.AddAttribute(5, "data-disabled", Group?.Disabled == true ? "true" : "false");
            b.AddAttribute(6, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, HandleClick));
            b.AddContent(7, Value);
            b.CloseElement();
        }

        private async Task HandleClick()
        {
            if (Group is not null)
                await Group.Toggle(Value);
        }
    }

    private static RenderFragment CustomCards =>
        b =>
        {
            b.OpenComponent<ContextCard>(0);
            b.AddAttribute(1, nameof(ContextCard.Value), "a");
            b.CloseComponent();
            b.OpenComponent<ContextCard>(10);
            b.AddAttribute(11, nameof(ContextCard.Value), "b");
            b.CloseComponent();
        };

    [Fact]
    public void ACustomCardCanReadThePublicContextAndToggleTheGroup()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, CustomCards));

        cut.FindAll("button.context-card")[0].Click();
        Assert.Equal("true", cut.FindAll("button.context-card")[0].GetAttribute("data-selected"));
        Assert.Equal("false", cut.FindAll("button.context-card")[1].GetAttribute("data-selected"));

        cut.FindAll("button.context-card")[1].Click();
        Assert.Equal("true", cut.FindAll("button.context-card")[1].GetAttribute("data-selected"));

        cut.FindAll("button.context-card")[0].Click();
        Assert.Equal("false", cut.FindAll("button.context-card")[0].GetAttribute("data-selected"));
        Assert.Equal("true", cut.FindAll("button.context-card")[1].GetAttribute("data-selected"));
    }

    [Fact]
    public void ACustomCardSeesTheDisabledGroupAndItsToggleIsIgnored()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, CustomCards));

        var card = cut.FindAll("button.context-card")[0];
        Assert.Equal("true", card.GetAttribute("data-disabled"));

        card.Click();
        Assert.Equal("false", cut.FindAll("button.context-card")[0].GetAttribute("data-selected"));
    }
}
