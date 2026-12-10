namespace Flare.Components.Tests;

public class DropdownMaxHeightTests : FlareTestContext
{
    private static readonly string[] _items = ["One", "Two"];

    [Fact]
    public void Select_MaxHeight_WritesTokenToPopup()
    {
        var cut = Render<FlareSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.MaxHeight, "30rem"));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        var popup = cut.Find($".{Css.Classes.Select.Dropdown}");
        Assert.Contains($"{Css.Tokens.InputField.DropdownMaxHeight}:30rem", popup.GetAttribute("style"));
    }

    [Fact]
    public void Select_MaxHeight_None_AddsUncappedClass()
    {
        var cut = Render<FlareSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.MaxHeight, "none"));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        var listbox = cut.Find($".{Css.Classes.Listbox.Root}");
        Assert.Contains(Css.Classes.Listbox.Uncapped, listbox.ClassList);
        Assert.Null(cut.Find($".{Css.Classes.Select.Dropdown}").GetAttribute("style"));
    }

    [Fact]
    public void Select_Default_DoesNotWriteStyleOrClass()
    {
        var cut = Render<FlareSelect<string>>(p => p.Add(x => x.Items, _items));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        Assert.Null(cut.Find($".{Css.Classes.Select.Dropdown}").GetAttribute("style"));
        Assert.DoesNotContain(Css.Classes.Listbox.Uncapped, cut.Find($".{Css.Classes.Listbox.Root}").ClassList);
    }

    [Fact]
    public void Select_WhitespaceMaxHeight_FallsBackToTheme()
    {
        var cut = Render<FlareSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.MaxHeight, "   "));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        Assert.Null(cut.Find($".{Css.Classes.Select.Dropdown}").GetAttribute("style"));
    }

    [Fact]
    public void MultiSelect_MaxHeight_WritesTokenToPopup()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.MaxHeight, "24rem"));

        cut.Find($".{Css.Classes.Multiselect.Control}").Click();

        var popup = cut.Find($".{Css.Classes.Multiselect.Dropdown}");
        Assert.Contains($"{Css.Tokens.InputField.DropdownMaxHeight}:24rem", popup.GetAttribute("style"));
    }

    [Fact]
    public void Combobox_MaxHeight_WritesTokenToPopup()
    {
        var cut = Render<FlareCombobox<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.MaxHeight, "20rem"));

        cut.Find($"input.{Css.Classes.Input.Control}").Input("o");

        var popup = cut.Find($".{Css.Classes.Select.Dropdown}");
        Assert.Contains($"{Css.Tokens.InputField.DropdownMaxHeight}:20rem", popup.GetAttribute("style"));
    }

    [Fact]
    public void TagField_MaxHeight_WritesTokenToPopup()
    {
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.Suggestions, _items)
            .Add(x => x.MaxHeight, "18rem"));

        cut.Find($"input.{Css.Classes.TagInput.Input}").Input("o");

        var popup = cut.Find($".{Css.Classes.Select.Dropdown}");
        Assert.Contains($"{Css.Tokens.InputField.DropdownMaxHeight}:18rem", popup.GetAttribute("style"));
    }
}
