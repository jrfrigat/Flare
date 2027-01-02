using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Flare.Components.Tests;

public class FlareChoiceGroupMultiTests : FlareTestContext
{
    private static void AddCard(RenderTreeBuilder builder, int seq, string value, string title, bool disabled = false)
    {
        builder.OpenComponent<FlareChoiceCard<string>>(seq);
        builder.AddAttribute(seq + 1, nameof(FlareChoiceCard<string>.Value), value);
        builder.AddAttribute(seq + 2, nameof(FlareChoiceCard<string>.Title), title);
        builder.AddAttribute(seq + 3, nameof(FlareChoiceCard<string>.Disabled), disabled);
        builder.CloseComponent();
    }

    private static RenderFragment Cards =>
        builder =>
        {
            AddCard(builder, 0, "a", "Alpha");
            AddCard(builder, 10, "b", "Beta");
            AddCard(builder, 20, "c", "Gamma");
        };

    private sealed class MultiHost : ComponentBase
    {
        [Parameter] public bool Disabled { get; set; }
        [Parameter] public bool CardBDisabled { get; set; }
        public List<IReadOnlyList<string?>> Changes { get; } = new();
        private IReadOnlyList<string?> _values = Array.Empty<string?>();

        protected override void BuildRenderTree(RenderTreeBuilder b)
        {
            b.OpenComponent<FlareChoiceGroup<string>>(0);
            b.AddAttribute(1, nameof(FlareChoiceGroup<string>.MultiSelect), true);
            b.AddAttribute(2, nameof(FlareChoiceGroup<string>.Disabled), Disabled);
            b.AddAttribute(3, nameof(FlareChoiceGroup<string>.Values), _values);
            b.AddAttribute(4, nameof(FlareChoiceGroup<string>.ValuesChanged),
                EventCallback.Factory.Create<IReadOnlyList<string?>>(this, OnChanged));
            b.AddAttribute(5, nameof(FlareChoiceGroup<string>.ChildContent), (RenderFragment)(c =>
            {
                AddCard(c, 0, "a", "Alpha");
                AddCard(c, 10, "b", "Beta", CardBDisabled);
                AddCard(c, 20, "c", "Gamma");
            }));
            b.CloseComponent();
        }

        private void OnChanged(IReadOnlyList<string?> values)
        {
            _values = values;
            Changes.Add(values);
        }
    }

    private static int[] CheckedIndexes<TComponent>(IRenderedComponent<TComponent> cut) where TComponent : IComponent
    {
        var inputs = cut.FindAll("input[type=checkbox]");
        var result = new List<int>();
        for (var i = 0; i < inputs.Count; i++)
            if (inputs[i].HasAttribute("checked")) result.Add(i);
        return result.ToArray();
    }

    private static int[] SelectedCardIndexes<TComponent>(IRenderedComponent<TComponent> cut) where TComponent : IComponent
    {
        var cards = cut.FindAll($".{Css.Classes.ChoiceCard.Root}");
        var result = new List<int>();
        for (var i = 0; i < cards.Count; i++)
            if (cards[i].ClassName?.Contains(Css.Classes.ChoiceCard.Selected, StringComparison.Ordinal) == true)
                result.Add(i);
        return result.ToArray();
    }

    [Fact]
    public void MultiSelectRendersAGroupOfNativeCheckboxesWithoutAName()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, Cards));

        var root = cut.Find($".{Css.Classes.ChoiceGroup.Root}");
        Assert.Equal("group", root.GetAttribute("role"));

        var inputs = cut.FindAll("input[type=checkbox]");
        Assert.Equal(3, inputs.Count);
        Assert.Empty(cut.FindAll("input[type=radio]"));
        Assert.All(inputs, i => Assert.Null(i.GetAttribute("name")));
    }

    [Fact]
    public void MultiSelectUncontrolledTogglesCardsAndKeepsTheSelectionAcrossARerender()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, Cards));

        cut.FindAll("input[type=checkbox]")[0].Change();
        Assert.Equal([0], CheckedIndexes(cut));

        cut.FindAll("input[type=checkbox]")[1].Change();
        Assert.Equal([0, 1], CheckedIndexes(cut));
        Assert.Equal([0, 1], SelectedCardIndexes(cut));

        cut.FindAll("input[type=checkbox]")[0].Change();
        Assert.Equal([1], CheckedIndexes(cut));
        Assert.Equal([1], SelectedCardIndexes(cut));

        cut.Render(ps => ps.Add(x => x.Label, "Renamed"));
        Assert.Equal([1], CheckedIndexes(cut));
        Assert.Equal([1], SelectedCardIndexes(cut));
    }

    [Fact]
    public void MultiSelectControlledRaisesValuesChangedInPickOrder()
    {
        var cut = Render<MultiHost>();

        cut.FindAll("input[type=checkbox]")[0].Change();
        cut.FindAll("input[type=checkbox]")[1].Change();
        cut.FindAll("input[type=checkbox]")[0].Change();

        Assert.Equal(3, cut.Instance.Changes.Count);
        Assert.Equal(["a"], cut.Instance.Changes[0]);
        Assert.Equal(["a", "b"], cut.Instance.Changes[1]);
        Assert.Equal(["b"], cut.Instance.Changes[2]);
        Assert.Equal([1], CheckedIndexes(cut));
        Assert.Equal([1], SelectedCardIndexes(cut));
    }

    [Fact]
    public void MultiSelectExternalValuesMoveTheSelection()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.Values, new[] { "a" })
            .Add(x => x.ChildContent, Cards));

        Assert.Equal([0], CheckedIndexes(cut));
        Assert.Equal([0], SelectedCardIndexes(cut));

        cut.Render(ps => ps.Add(x => x.Values, new[] { "b", "c" }));

        Assert.Equal([1, 2], CheckedIndexes(cut));
        Assert.Equal([1, 2], SelectedCardIndexes(cut));
    }

    [Fact]
    public void MultiSelectDeduplicatesIncomingValues()
    {
        var changes = new List<IReadOnlyList<string?>>();
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.Values, new[] { "a", "a" })
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string?>>(this, changes.Add))
            .Add(x => x.ChildContent, Cards));

        cut.FindAll("input[type=checkbox]")[1].Change();

        Assert.Single(changes);
        Assert.Equal(["a", "b"], changes[0]);
    }

    [Fact]
    public void MultiSelectDisabledGroupBlocksEveryCardAndToggle()
    {
        var cut = Render<MultiHost>(p => p.Add(x => x.Disabled, true));

        Assert.All(cut.FindAll("input[type=checkbox]"), i => Assert.True(i.HasAttribute("disabled")));
        Assert.All(cut.FindAll($".{Css.Classes.ChoiceCard.Root}"),
            c => Assert.Contains(Css.Classes.ChoiceCard.Disabled, c.ClassName));

        cut.FindAll("input[type=checkbox]")[0].Change();

        Assert.Empty(cut.Instance.Changes);
        Assert.Empty(CheckedIndexes(cut));
    }

    [Fact]
    public void MultiSelectDisabledCardBlocksOnlyThatCard()
    {
        var cut = Render<MultiHost>(p => p.Add(x => x.CardBDisabled, true));

        var inputs = cut.FindAll("input[type=checkbox]");
        Assert.False(inputs[0].HasAttribute("disabled"));
        Assert.True(inputs[1].HasAttribute("disabled"));
        Assert.False(inputs[2].HasAttribute("disabled"));

        inputs[1].Change();
        Assert.Empty(cut.Instance.Changes);

        cut.FindAll("input[type=checkbox]")[0].Change();
        Assert.Equal(["a"], cut.Instance.Changes[^1]);
    }

    [Fact]
    public void MultiSelectWorksWithZeroAndValueTypes()
    {
        var changes = new List<IReadOnlyList<int>>();
        var cut = Render<FlareChoiceGroup<int>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<int>>(this, changes.Add))
            .Add(x => x.ChildContent, (RenderFragment)(b =>
            {
                b.OpenComponent<FlareChoiceCard<int>>(0);
                b.AddAttribute(1, nameof(FlareChoiceCard<int>.Value), 0);
                b.AddAttribute(2, nameof(FlareChoiceCard<int>.Title), "Zero");
                b.CloseComponent();
                b.OpenComponent<FlareChoiceCard<int>>(20);
                b.AddAttribute(21, nameof(FlareChoiceCard<int>.Value), 1);
                b.AddAttribute(22, nameof(FlareChoiceCard<int>.Title), "One");
                b.CloseComponent();
            })));

        cut.FindAll("input[type=checkbox]")[0].Change();
        cut.FindAll("input[type=checkbox]")[1].Change();

        Assert.Equal(2, changes.Count);
        Assert.Equal([0], changes[0]);
        Assert.Equal([0, 1], changes[1]);
        Assert.All(cut.FindAll("input[type=checkbox]"), i => Assert.True(i.HasAttribute("checked")));
    }

    [Fact]
    public void SingleSelectRepeatedChangeOnTheSelectedCardDoesNotRaiseTheCallback()
    {
        var raised = new List<string?>();
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.Value, "a")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, raised.Add))
            .Add(x => x.ChildContent, Cards));

        cut.FindAll("input[type=radio]")[0].Change();

        Assert.Empty(raised);
        Assert.Equal([0], SelectedCardIndexes(cut));
    }

    [Fact]
    public void SingleSelectUncontrolledKeepsTheSelectionAcrossARerender()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.ChildContent, Cards));

        cut.FindAll("input[type=radio]")[1].Change();
        Assert.Equal([1], SelectedCardIndexes(cut));

        cut.Render(ps => ps.Add(x => x.Label, "Renamed"));
        Assert.Equal([1], SelectedCardIndexes(cut));
    }

    [Fact]
    public void SingleSelectControlledPutBackByTheParentDecliningTheChange()
    {
        var raised = new List<string?>();
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.Value, "a")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, raised.Add))
            .Add(x => x.ChildContent, Cards));

        cut.FindAll("input[type=radio]")[1].Change();
        Assert.Equal(["b"], raised);

        cut.Render(ps => ps.Add(x => x.Value, "a"));
        Assert.Equal([0], SelectedCardIndexes(cut));
        Assert.True(cut.FindAll("input[type=radio]")[0].HasAttribute("checked"));
        Assert.False(cut.FindAll("input[type=radio]")[1].HasAttribute("checked"));
    }

    [Fact]
    public void RichLabelContentReplacesTheLabelAndStillNamesTheGroup()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.Label, "Plain label")
            .Add(x => x.LabelContent, (RenderFragment)(b => b.AddContent(0, "Rich label")))
            .Add(x => x.ChildContent, Cards));

        var label = cut.Find($".{Css.Classes.ChoiceGroup.Label}");
        Assert.Contains("Rich label", label.TextContent);
        Assert.DoesNotContain("Plain label", label.TextContent);
        Assert.Equal(label.Id, cut.Find($".{Css.Classes.ChoiceGroup.Root}").GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void AnUnlabelledMultiSelectGroupOmitsLabelledBy()
    {
        var cut = Render<FlareChoiceGroup<string>>(p => p
            .Add(x => x.MultiSelect, true)
            .Add(x => x.ChildContent, Cards));

        Assert.Null(cut.Find($".{Css.Classes.ChoiceGroup.Root}").GetAttribute("aria-labelledby"));
    }
}
