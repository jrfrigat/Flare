using Flare.Abstractions;
using Flare.Components;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class ColorPickerDraftTests : FlareTestContext
{
    private readonly List<string> _committed = [];

    private IRenderedComponent<FlareColorPicker> RenderPicker(string value = "#112233")
        => Render<FlareColorPicker>(p => p
            .Add(x => x.Value, value)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, _committed.Add)));

    private static string TriggerLabel(IRenderedComponent<FlareColorPicker> cut)
        => cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent;

    private static IReadOnlyList<AngleSharp.Dom.IElement> ActionButtons(IRenderedComponent<FlareColorPicker> cut)
        => cut.FindAll($".{Css.Classes.Colorpicker.Actions} button");

    [Fact]
    public void Draft_SurvivesUntilApply_AndCancelDiscardsIt()
    {
        var cut = RenderPicker();

        cut.Find($".{Css.Classes.Colorpicker.Trigger}").Click();
        cut.Find($".{Css.Classes.Colorpicker.Input}").Change("#ff0000");

        Assert.Empty(_committed);
        Assert.Equal("#FF0000", TriggerLabel(cut));

        ActionButtons(cut)[0].Click();

        Assert.Empty(_committed);
        Assert.Empty(cut.FindAll($".{Css.Classes.Colorpicker.Input}"));
        Assert.Equal("#112233", TriggerLabel(cut));
    }

    [Fact]
    public void Apply_CommitsTheDraftAndClosesThePopover()
    {
        var cut = RenderPicker();

        cut.Find($".{Css.Classes.Colorpicker.Trigger}").Click();
        cut.Find($".{Css.Classes.Colorpicker.Input}").Change("#ff0000");
        ActionButtons(cut)[1].Click();

        Assert.Equal(["#FF0000"], _committed);
        Assert.Empty(cut.FindAll($".{Css.Classes.Colorpicker.Input}"));
        Assert.Equal("#FF0000", TriggerLabel(cut));
    }

    [Fact]
    public void Reopening_StartsFromTheCommittedValue()
    {
        var cut = RenderPicker();

        cut.Find($".{Css.Classes.Colorpicker.Trigger}").Click();
        cut.Find($".{Css.Classes.Colorpicker.Input}").Change("#ff0000");
        ActionButtons(cut)[0].Click();
        cut.Find($".{Css.Classes.Colorpicker.Trigger}").Click();

        Assert.Equal("#112233", cut.Find($".{Css.Classes.Colorpicker.Input}").GetAttribute("value"));
    }
}
