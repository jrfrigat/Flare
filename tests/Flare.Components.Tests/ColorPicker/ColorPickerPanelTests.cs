using Flare.Abstractions;
using Flare.Components;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class ColorPickerPanelTests : FlareTestContext
{
    [Fact]
    public void Panel_RendersTheFullSurface()
    {
        var cut = Render<FlareColorPickerPanel>(p => p.Add(x => x.Value, "#00ff00"));

        Assert.Contains(Css.Classes.Colorpicker.Inline, cut.Find($".{Css.Classes.Colorpicker.Root}").ClassList);
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Panel}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Canvas}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Input}"));
    }

    [Fact]
    public void Panel_EmitsChangesInTheRequestedFormat()
    {
        string? changed = null;
        var cut = Render<FlareColorPickerPanel>(p => p
            .Add(x => x.Value, "#000000")
            .Add(x => x.Format, ColorFormat.Rgb)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string>(this, v => changed = v)));

        cut.Find($".{Css.Classes.Colorpicker.Input}").Change("1188ee");

        Assert.Equal("rgb(17, 136, 238)", changed);
    }

    [Fact]
    public void Panel_RendersFooterContent()
    {
        var cut = Render<FlareColorPickerPanel>(p => p
            .Add(x => x.Value, "#000000")
            .Add(x => x.FooterContent, (RenderFragment)(b => b.AddMarkupContent(0, "<button id='panel-footer'>OK</button>"))));

        var footer = cut.Find("#panel-footer");
        Assert.Contains(Css.Classes.Colorpicker.Panel, footer.ParentElement!.ClassName ?? string.Empty);
    }
}
