namespace Flare.Components.Tests;

public class DropdownResizableTests : FlareTestContext
{
    private static readonly string[] _items = ["One", "Two"];

    [Fact]
    public void Select_Resizable_RendersFocusableGrip()
    {
        var cut = Render<FlareSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.Resizable, true));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        var grip = cut.Find($".{Css.Classes.Listbox.Resizer}");
        Assert.Equal("separator", grip.GetAttribute("role"));
        Assert.Equal("0", grip.GetAttribute("tabindex"));
        Assert.False(string.IsNullOrEmpty(grip.GetAttribute("aria-label")));
    }

    [Fact]
    public void Select_Default_DoesNotRenderGrip()
    {
        var cut = Render<FlareSelect<string>>(p => p.Add(x => x.Items, _items));

        cut.Find($".{Css.Classes.Select.Control}").Click();

        Assert.Empty(cut.FindAll($".{Css.Classes.Listbox.Resizer}"));
    }

    [Fact]
    public void MultiSelect_Resizable_RendersGrip()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.Resizable, true));

        cut.Find($".{Css.Classes.Multiselect.Control}").Click();

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Listbox.Resizer}"));
    }

    [Fact]
    public void Combobox_Resizable_RendersGrip()
    {
        var cut = Render<FlareCombobox<string>>(p => p
            .Add(x => x.Items, _items)
            .Add(x => x.Resizable, true));

        cut.Find($"input.{Css.Classes.Input.Control}").Input("o");

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Listbox.Resizer}"));
    }

    [Fact]
    public void TagField_Resizable_RendersGrip()
    {
        var cut = Render<FlareTagField<string>>(p => p
            .Add(x => x.Suggestions, _items)
            .Add(x => x.Resizable, true));

        cut.Find($"input.{Css.Classes.TagInput.Input}").Input("o");

        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Listbox.Resizer}"));
    }
}
