using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Flare.Components.Tests;

/// <summary>
/// FlareTagField creates values from free-typed text; FlareMultiSelect selects from a fixed list and
/// never turns typed search text into a value. Both share the chip strip and listbox primitives.
/// </summary>
public class TagFieldVsMultiSelectContractTests : FlareTestContext
{
    [Fact]
    public void TagField_CreatesAValueFromTypedTextWithoutSuggestions()
    {
        IReadOnlyList<string> tags = [];
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(this, v => tags = v)));

        var input = cut.Find($"input.{Css.Classes.TagInput.Input}");
        Assert.Null(input.GetAttribute("role"));
        input.Input("free-form");
        input.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal(["free-form"], tags);
        Assert.Single(cut.FindAll($".{Css.Classes.Multiselect.Chip}"));
    }

    [Fact]
    public void MultiSelect_TypedSearchText_DoesNotBecomeAValue()
    {
        List<IReadOnlyList<string>> captured = [];
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, new[] { "Apple", "Banana" })
            .Add(x => x.Searchable, true)
            .Add(x => x.ValuesChanged, EventCallback.Factory.Create<IReadOnlyList<string>>(this, v => captured.Add(v))));

        var search = cut.Find($"input.{Css.Classes.Select.Search}");
        search.Input("kiwi");
        search.KeyDown(new KeyboardEventArgs { Key = "Enter" });

        Assert.Empty(captured);
        Assert.Empty(cut.FindAll($".{Css.Classes.Multiselect.Chip}"));
    }

    [Fact]
    public void Both_UseTheSharedChipStripAndListboxOptionPrimitives()
    {
        var tag = Render<FlareTagField<string>>(p => p
            .Add(x => x.Values, (IReadOnlyList<string>)["tag"])
            .Add(x => x.Suggestions, new[] { "tag", "suggested" }));
        var multi = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, new[] { "Berlin", "Boston" })
            .Add(x => x.Values, (IReadOnlyList<string>)["Berlin"])
            .Add(x => x.Chips, true));

        Assert.NotEmpty(tag.FindAll($".{Css.Classes.Multiselect.Chip}"));
        Assert.NotEmpty(multi.FindAll($".{Css.Classes.Multiselect.Chip}"));

        tag.Find($"input.{Css.Classes.TagInput.Input}").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        multi.Find($".{Css.Classes.Multiselect.Control}").Click();

        Assert.NotEmpty(tag.FindAll($".{Css.Classes.Listbox.Option}"));
        Assert.NotEmpty(multi.FindAll($".{Css.Classes.Listbox.Option}"));
    }
}
