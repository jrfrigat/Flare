using Flare.Abstractions;

namespace Flare.Components.Tests;

public class FlareSizeButtonFamilyTests : FlareTestContext
{
    [Fact]
    public void IconButton_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareIconButton>(b => b
                .Add(x => x.Icon, FlareIcons.Add)
                .Add(x => x.AriaLabel, "Add")));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void IconButton_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareIconButton>(b => b
                .Add(x => x.Size, FlareSize.Lg)
                .Add(x => x.Icon, FlareIcons.Add)
                .Add(x => x.AriaLabel, "Add")));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void MenuButton_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareMenuButton>(b => b.AddChildContent("Menu")));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void SplitButton_PassesOneSizeToBothHalves()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareSplitButton>(b => b.AddChildContent("Run")));

        Assert.Contains(Css.Classes.SplitButton.SizeSm, cut.Find($".{Css.Classes.SplitButton.Root}").ClassName);
        var buttons = cut.FindAll($"button.{Css.Classes.Button.Root}");
        Assert.Equal(2, buttons.Count);
        Assert.All(buttons, button => Assert.Contains(Css.Classes.Button.SizeSm, button.ClassName));
    }

    [Fact]
    public void SplitButton_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareSplitButton>(b => b
                .Add(x => x.Size, FlareSize.Lg)
                .AddChildContent("Run")));

        Assert.Contains(Css.Classes.SplitButton.SizeLg, cut.Find($".{Css.Classes.SplitButton.Root}").ClassName);
        Assert.All(cut.FindAll($"button.{Css.Classes.Button.Root}"),
            button => Assert.Contains(Css.Classes.Button.SizeLg, button.ClassName));
    }

    [Fact]
    public void Clipboard_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareClipboard>(b => b.Add(x => x.Text, "secret")));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Clipboard_KeepsItsSmallDefaultWithoutScope()
    {
        var cut = Render<FlareClipboard>(p => p.Add(x => x.Text, "secret"));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void FileUploadButton_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareFileUploadButton>());

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find("label").ClassName);
    }

    [Fact]
    public void FileUploadButton_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareFileUploadButton>(b => b.Add(x => x.Size, FlareSize.Lg)));

        Assert.Contains(Css.Classes.Button.SizeLg, cut.Find("label").ClassName);
    }

    [Fact]
    public void PlainIconButton_KeepsMediumWithoutScope()
    {
        var cut = Render<FlareIconButton>(p => p
            .Add(x => x.Icon, FlareIcons.Add)
            .Add(x => x.AriaLabel, "Add"));

        Assert.Contains(Css.Classes.Button.SizeMd, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }
}
