namespace Flare.Components.Tests;

public class FlareTextAreaTests : FlareTestContext
{
    [Fact]
    public void RendersRootDiv()
    {
        var cut = Render<FlareTextArea>();

        // TextArea now renders the shared flare-input chrome; only the control keeps a textarea class.
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Input.Root}"));
        Assert.NotEmpty(cut.FindAll($".{Css.Classes.Textarea.Control}"));
    }

    [Fact]
    public void RendersTextareaElement()
    {
        var cut = Render<FlareTextArea>();

        Assert.NotEmpty(cut.FindAll("textarea"));
    }

    [Fact]
    public void RendersLabel()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.Label, "Comments"));

        Assert.Contains("Comments", cut.Find($".{Css.Classes.Input.Label}").TextContent);
    }

    [Fact]
    public void RendersPlaceholder()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.Placeholder, "Enter text..."));

        Assert.Equal("Enter text...", cut.Find("textarea").GetAttribute("placeholder"));
    }

    [Fact]
    public void RendersDisabled()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.Disabled, true));

        Assert.True(cut.Find("textarea").HasAttribute("disabled"));
    }

    [Fact]
    public void RendersHelperText()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.HelperText, "Max 500 chars"));

        Assert.Contains("Max 500 chars", cut.Find($".{Css.Classes.Input.Helper}").TextContent);
    }

    [Fact]
    public void RendersErrorText()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.ErrorText, "Field is required"));

        Assert.Contains("Field is required", cut.Find($".{Css.Classes.Input.HelperError}").TextContent);
    }

    [Fact]
    public void RendersRows()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.Rows, 6));

        Assert.Equal("6", cut.Find("textarea").GetAttribute("rows"));
    }

    [Theory]
    [InlineData(TextAreaResize.None)]
    [InlineData(TextAreaResize.Vertical)]
    [InlineData(TextAreaResize.Horizontal)]
    [InlineData(TextAreaResize.Both)]
    public void AutoGrow_DropsTheInlineResize(TextAreaResize resize)
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.Resize, resize));

        var style = cut.Find("textarea").GetAttribute("style") ?? string.Empty;
        Assert.DoesNotContain("resize:", style);
        Assert.Contains(Css.Classes.Textarea.Autogrow, cut.Markup);
    }

    [Fact]
    public void Resize_IsWrittenInlineWhenAutoGrowIsOff()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.Resize, TextAreaResize.Both));

        Assert.Contains("resize:both", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void MaxHeight_IsWrittenInline()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.MaxHeight, "12rem"));

        Assert.Contains("max-height:12rem", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void MaxHeight_WinsOverMaxLines()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.MaxLines, 3)
            .Add(x => x.MaxHeight, "18rem"));

        var style = cut.Find("textarea").GetAttribute("style") ?? string.Empty;
        Assert.Contains("max-height:18rem", style);
        Assert.DoesNotContain("max-height:calc(3 * 1lh", style);
        Assert.Contains($"{Css.Tokens.LocalVars.TextAreaMaxLines}:3", style);
    }

    [Fact]
    public void MaxLines_StillWritesLineCapWhenMaxHeightIsUnset()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.MaxLines, 3));

        Assert.Contains("max-height:calc(3 * 1lh", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void WhitespaceMaxHeight_FallsBackToTheLineCap()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.MaxLines, 3)
            .Add(x => x.MaxHeight, "   "));

        Assert.Contains("max-height:calc(3 * 1lh", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void AutoGrowMaxLines_WritesTheLineHeightCap()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.MaxLines, 3));

        var style = cut.Find("textarea").GetAttribute("style") ?? string.Empty;
        Assert.Contains($"{Css.Tokens.LocalVars.TextAreaMaxLines}:3", style);
        Assert.Contains("max-height:calc(3 * 1lh", style);
    }

    [Fact]
    public void WithoutAutoGrow_NoLineHeightCapIsWritten()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.MaxLines, 3));

        Assert.DoesNotContain("max-height", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void TurningAutoGrowOff_RestoresTheResizeSetting()
    {
        var cut = Render<FlareTextArea>(p => p
            .Add(x => x.AutoGrow, true)
            .Add(x => x.Resize, TextAreaResize.Both));
        Assert.DoesNotContain("resize:", cut.Find("textarea").GetAttribute("style") ?? string.Empty);

        cut.Render(p => p
            .Add(x => x.AutoGrow, false)
            .Add(x => x.Resize, TextAreaResize.Both));

        Assert.Contains("resize:both", cut.Find("textarea").GetAttribute("style") ?? string.Empty);
    }
}
