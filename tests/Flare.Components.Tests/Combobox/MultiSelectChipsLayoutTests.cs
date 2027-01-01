namespace Flare.Components.Tests;

public class MultiSelectChipsLayoutTests : FlareTestContext
{
    private static readonly string[] _languages = ["C#", "C++", "Go", "Java", "JavaScript", "TypeScript"];

    [Fact]
    public void ChipsMode_AllowsTheWellToGrowForWrappedChips()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, _languages)
            .Add(x => x.Chips, true)
            .Add(x => x.Values, new[] { "C#", "Go", "Java", "JavaScript" }));

        var control = cut.Find($".{Css.Classes.Multiselect.Control}");
        Assert.Contains(Css.Classes.Input.Field, control.ClassList);
        Assert.Contains(Css.Classes.Input.FieldGrow, control.ClassList);
    }

    [Fact]
    public void ChipsMode_WithNoSelection_StillAllowsGrowth()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, _languages)
            .Add(x => x.Chips, true));

        Assert.Contains(Css.Classes.Input.FieldGrow, cut.Find($".{Css.Classes.Multiselect.Control}").ClassList);
    }

    [Fact]
    public void WithoutChips_TheWellKeepsTheFixedGridHeight()
    {
        var cut = Render<FlareMultiSelect<string>>(p => p
            .Add(x => x.Items, _languages)
            .Add(x => x.Values, new[] { "C#", "Go" }));

        var control = cut.Find($".{Css.Classes.Multiselect.Control}");
        Assert.Contains(Css.Classes.Input.Field, control.ClassList);
        Assert.DoesNotContain(Css.Classes.Input.FieldGrow, control.ClassList);
    }
}
