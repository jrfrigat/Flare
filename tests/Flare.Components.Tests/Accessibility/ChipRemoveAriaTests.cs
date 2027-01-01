using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests.Accessibility;

/// <summary>TASK-1403: a chip remove button names the chip it removes.</summary>
public class ChipRemoveAriaTests : FlareTestContext
{
    private static string RemoveButtons => $".{Css.Classes.Multiselect.ChipRemove}";

    [Fact]
    public void MultiSelectChipRemove_NamesTheChip()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, new[] { "Berlin", "Boston" })
            .Add(x => x.Values, new[] { "Berlin", "Boston" })
            .Add(x => x.Chips, true));

        var buttons = cut.FindAll(RemoveButtons);
        Assert.Equal(2, buttons.Count);
        Assert.Equal("Remove Berlin", buttons[0].GetAttribute("aria-label"));
        Assert.Equal("Remove Boston", buttons[1].GetAttribute("aria-label"));
    }

    [Fact]
    public void TagFieldChipRemove_NamesTheTag()
    {
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.Values, new[] { "alpha", "beta" }));

        var buttons = cut.FindAll(RemoveButtons);
        Assert.Equal(2, buttons.Count);
        Assert.Equal("Remove alpha", buttons[0].GetAttribute("aria-label"));
        Assert.Equal("Remove beta", buttons[1].GetAttribute("aria-label"));
    }

    [Fact]
    public void ChipStrip_RemoveLabelFormat_ReplacesTheLabel()
    {
        var cut = Render<FlareChipStrip<string>>(p => p
            .Add(x => x.Items, new[] { "Alpha", "Beta" })
            .Add(x => x.RemoveLabel, "Delete {0}"));

        var buttons = cut.FindAll(RemoveButtons);
        Assert.Equal("Delete Alpha", buttons[0].GetAttribute("aria-label"));
        Assert.Equal("Delete Beta", buttons[1].GetAttribute("aria-label"));
    }

    [Fact]
    public void ChipStrip_RemoveLabelWithoutPlaceholder_IsUsedVerbatim()
    {
        var cut = Render<FlareChipStrip<string>>(p => p
            .Add(x => x.Items, new[] { "Alpha" })
            .Add(x => x.RemoveLabel, "Remove tag"));

        Assert.Equal("Remove tag", cut.Find(RemoveButtons).GetAttribute("aria-label"));
    }

    [Fact]
    public void ChipStrip_RemoveName_TracksChangedItemsAndFormat()
    {
        var cut = Render<FlareChipStrip<string>>(p => p
            .Add(x => x.Items, new[] { "Alpha" })
            .Add(x => x.RemoveLabel, "Drop {0}"));
        Assert.Equal("Drop Alpha", cut.Find(RemoveButtons).GetAttribute("aria-label"));

        cut.Render(p => p
            .Add(x => x.Items, new[] { "Beta" })
            .Add(x => x.RemoveLabel, "Drop {0}"));
        Assert.Equal("Drop Beta", cut.Find(RemoveButtons).GetAttribute("aria-label"));

        cut.Render(p => p
            .Add(x => x.Items, new[] { "Beta" })
            .Add(x => x.RemoveLabel, "Remove tag"));
        Assert.Equal("Remove tag", cut.Find(RemoveButtons).GetAttribute("aria-label"));
    }
}
