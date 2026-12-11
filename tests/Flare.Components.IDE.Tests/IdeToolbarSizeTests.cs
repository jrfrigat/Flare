using Flare.Components.IDE;

namespace Flare.Components.Tests;

public class IdeToolbarSizeTests : FlareTestContext
{
    public IdeToolbarSizeTests() => Services.AddFlareIde();

    [Fact]
    public void Toolbar_SizeCascadesToCommands()
    {
        var cut = Render<FlareToolbar>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlareButton>(b => b.AddChildContent("Run")));

        Assert.Contains(Css.Classes.Button.SizeSm,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void Toolbar_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Lg)
            .AddChildContent<FlareToolbar>(toolbar => toolbar
                .AddChildContent<FlareButton>(b => b.AddChildContent("Run"))));

        Assert.Contains(Css.Classes.Button.SizeLg,
            cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }
}
