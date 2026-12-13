using Flare.Components.Combobox;

namespace Flare.Components.Tests;

/// <summary>
/// The select family receives the same source and selection from its shell on every parent render.
/// Equal inputs keep the engine's projections and must not raise a render; only a real change does.
/// </summary>
public sealed class ComboboxEngineInputTests
{
    private static readonly List<string> Fruits = ["Apple", "Apricot", "Banana", "Cherry"];

    private static ComboboxState<string> State()
    {
        var policy = ComboboxPolicy<string>.ForSingleSelect() with { Label = s => s };
        var state = new ComboboxState<string>(policy);
        state.SetSource(Fruits);
        return state;
    }

    [Fact]
    public void SetSource_WithTheSameList_KeepsTheProjection()
    {
        var state = State();
        var filtered = state.Collection.Filtered;

        state.SetSource(Fruits);

        Assert.Same(filtered, state.Collection.Filtered);
    }

    [Fact]
    public void SetSelection_WithAnEqualSelection_KeepsTheOrder()
    {
        var state = State();
        state.SetSelection(["Apple"]);
        var order = state.Selection.Selected;

        state.SetSelection(["Apple"]);

        Assert.Same(order, state.Selection.Selected);
    }

    [Fact]
    public void HighlightAt_TheSameIndex_DoesNotRaise()
    {
        var state = State();
        var raised = 0;
        state.Changed += () => raised++;
        state.Open();
        raised = 0;

        state.HighlightAt(state.HighlightedIndex);
        Assert.Equal(0, raised);

        state.HighlightAt(1);
        Assert.Equal(1, raised);
    }
}
