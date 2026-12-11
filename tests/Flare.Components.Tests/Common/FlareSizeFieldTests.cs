using Flare.Abstractions;

namespace Flare.Components.Tests;

public class FlareSizeFieldTests : FlareTestContext
{
    [Fact]
    public void TextField_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareField<string>>(f => f.Add(x => x.Label, "Name")));

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void Select_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareSelect<string>>(f => f
                .Add(x => x.Items, new[] { "a", "b" })
                .Add(x => x.Label, "Choice")));

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void TextArea_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareTextArea>(f => f.Add(x => x.Label, "Notes")));

        Assert.Contains(Css.Classes.Input.SizeSm, cut.Find($".{Css.Classes.Input.Root}").ClassName);
    }

    [Fact]
    public void PasswordField_InheritsScopeAndKeepsItsRevealButtonCompact()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<FlarePasswordField>(f => f.Add(x => x.Label, "Password")));

        Assert.Contains(Css.Classes.Input.SizeLg, cut.Find($".{Css.Classes.Input.Root}").ClassName);
        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void PasswordField_KeepsItsRevealButtonCompactWithoutScope()
    {
        var cut = Render<FlarePasswordField>(p => p.Add(x => x.Label, "Password"));

        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Checkbox_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareCheckbox<bool>>(c => c.Add(x => x.Label, "Accept")));

        Assert.Contains(Css.Classes.Checkbox.SizeSm, cut.Find($"label.{Css.Classes.Checkbox.Root}").ClassName);
    }

    [Fact]
    public void Switch_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareSwitch>(c => c.Add(x => x.Label, "On")));

        Assert.Contains(Css.Classes.Switch.SizeSm, cut.Find($"label.{Css.Classes.Switch.Root}").ClassName);
    }

    [Fact]
    public void Slider_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareSlider>());

        Assert.Contains(Css.Classes.Slider.SizeSm, cut.Find($".{Css.Classes.Slider.Root}").ClassName);
    }

    [Fact]
    public void Slider_KeepsItsXsDefaultWithoutScope()
    {
        var cut = Render<FlareSlider>();

        Assert.Contains(Css.Classes.Slider.SizeXs, cut.Find($".{Css.Classes.Slider.Root}").ClassName);
    }

    [Fact]
    public void Rating_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareRating>());

        Assert.Contains(Css.Classes.Rating.SizeSm, cut.Find($".{Css.Classes.Rating.Root}").ClassName);
    }

    [Fact]
    public void ColorPicker_InheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareColorPicker>(c => c.Add(x => x.Label, "Color")));

        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void ColorPicker_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareColorPicker>(c => c
                .Add(x => x.Size, FlareSize.Lg)
                .Add(x => x.Label, "Color")));

        Assert.Contains(Css.Classes.Button.SizeLg,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void DateRangePicker_InheritsScopeInBothFields()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareDateRangePicker>());

        var roots = cut.FindAll($".{Css.Classes.Input.Root}");
        Assert.Equal(2, roots.Count);
        Assert.All(roots, root => Assert.Contains(Css.Classes.Input.SizeSm, root.ClassName));
    }

    [Fact]
    public void DateRangePicker_ExplicitSizeBeatsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlareDateRangePicker>(c => c.Add(x => x.Size, FlareSize.Lg)));

        var roots = cut.FindAll($".{Css.Classes.Input.Root}");
        Assert.All(roots, root => Assert.Contains(Css.Classes.Input.SizeLg, root.ClassName));
    }
}
