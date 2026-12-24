using System.Globalization;
using Flare.Abstractions;
using Flare.Components;
using Flare.Abstractions.Tokens;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

public class FlareColorPickerTests : FlareTestContext
{
    [Fact]
    public void RendersRootAndTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, "#ff0000"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Root}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Trigger}"));
    }

    [Fact]
    public void Trigger_IsTheSharedFlareButton()
    {
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, "#ff0000"));
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");

        Assert.Equal("BUTTON", trigger.TagName);
        Assert.Contains(Css.Classes.Button.Root, trigger.ClassList);
        Assert.Contains(Css.Classes.Button.Outlined, trigger.ClassList);
        Assert.Equal("dialog", trigger.GetAttribute("aria-haspopup"));
        Assert.Equal("false", trigger.GetAttribute("aria-expanded"));
    }

    [Fact]
    public void Size_And_Variant_ReachTheTriggerButton()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Size, FlareSize.Sm)
            .Add(x => x.Variant, ButtonVariant.Text));
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");

        Assert.Contains(Css.Classes.Button.SizeSm, trigger.ClassList);
        Assert.Contains(Css.Classes.Button.Text, trigger.ClassList);
    }

    [Fact]
    public void Inline_RendersInlinePanel()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#00ff00")
            .Add(x => x.Inline, true));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Colorpicker.Root}"));
    }

    [Fact]
    public void Label_RendersAboveTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Label, "Brand color"));
        var label = cut.Find($"label.{Css.Classes.Colorpicker.Label}");
        Assert.Equal("Brand color", label.TextContent);
        // for/id wiring points the label at the trigger button
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");
        Assert.Equal(trigger.Id, label.GetAttribute("for"));
    }

    [Fact]
    public void HexValue_DefaultFormat_ShowsHexOnTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, "#1188ee"));
        Assert.Equal("#1188EE", cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Theory]
    [InlineData("#000000")]
    [InlineData("#808080")]
    [InlineData("#D4D4D4")]
    [InlineData("#FFFFFF")]
    public void AchromaticValue_PreservesLightnessOnTrigger(string value)
    {
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, value));
        Assert.Equal(value, cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Fact]
    public void RgbaValue_WithRgbFormat_RoundTripsOnTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "rgba(255, 0, 0, 0.5)")
            .Add(x => x.Format, ColorFormat.Rgb));
        Assert.Equal("rgba(255, 0, 0, 0.5)", cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Fact]
    public void RgbValue_ParsesAndShowsRgb()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "rgb(0, 128, 255)")
            .Add(x => x.Format, ColorFormat.Rgb));
        Assert.Equal("rgb(0, 128, 255)", cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Fact]
    public void RgbaValue_DefaultFormat_ShowsHex8OnTrigger()
    {
        // Parsed as a color, emitted as hex (the default format) -- alpha 0.5 -> 80.
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, "rgba(255, 0, 0, 0.5)"));
        Assert.Equal("#FF000080", cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Fact]
    public void HslValue_WithHslFormat_RoundTripsOnTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "hsl(210, 100%, 50%)")
            .Add(x => x.Format, ColorFormat.Hsl));
        Assert.Equal("hsl(210, 100%, 50%)", cut.Find($".{Css.Classes.Colorpicker.TriggerLabel}").TextContent);
    }

    [Fact]
    public void Default_KeepsTheInlineTrigger()
    {
        var cut = Render<FlareColorPicker>(p => p.Add(x => x.Value, "#ff0000"));
        var root = cut.Find($".{Css.Classes.Colorpicker.Root}");
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");

        Assert.DoesNotContain(Css.Classes.Colorpicker.Full, root.ClassList);
        Assert.DoesNotContain(Css.Classes.Colorpicker.Mono, root.ClassList);
        Assert.DoesNotContain(Css.Classes.Button.Full, trigger.ClassList);
    }

    [Fact]
    public void FullWidth_StretchesTheRootAndTheTriggerButton()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.FullWidth, true));
        var root = cut.Find($".{Css.Classes.Colorpicker.Root}");
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");

        Assert.Contains(Css.Classes.Colorpicker.Full, root.ClassList);
        Assert.Contains(Css.Classes.Button.Full, trigger.ClassList);
    }

    [Fact]
    public void Typo_OverridesTheTriggerValueTypography()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Typo, TypographyScale.BodySmall));
        var label = cut.Find($".{Css.Classes.Button.Label}");

        Assert.Contains(Css.Classes.Text.BodySmall, label.ClassList);
    }

    [Fact]
    public void Mono_AddsTheMonoClassToTheRoot()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Mono, true));

        Assert.Contains(Css.Classes.Colorpicker.Mono, cut.Find($".{Css.Classes.Colorpicker.Root}").ClassList);
    }

    [Fact]
    public void HideLabel_KeepsTheLabelForAssistiveTechnology()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Label, "Brand color")
            .Add(x => x.HideLabel, true));
        var label = cut.Find($"label.{Css.Classes.Colorpicker.Label}");
        var trigger = cut.Find($".{Css.Classes.Colorpicker.Trigger}");

        Assert.Contains(Css.Classes.Visually.Hidden, label.ClassList);
        Assert.Equal("Brand color", label.TextContent);
        Assert.Equal(trigger.Id, label.GetAttribute("for"));
    }

    [Fact]
    public void VisibleLabel_IsNotVisuallyHiddenByDefault()
    {
        var cut = Render<FlareColorPicker>(p => p
            .Add(x => x.Value, "#ff0000")
            .Add(x => x.Label, "Brand color"));
        var label = cut.Find($"label.{Css.Classes.Colorpicker.Label}");

        Assert.DoesNotContain(Css.Classes.Visually.Hidden, label.ClassList);
    }
}
