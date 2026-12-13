namespace Flare.Components.Tests;

/// <summary>
/// The splitter sits in every dock and the overlay around every dialog, so their inline styles are
/// rebuilt often. With no customization there is nothing to join, and that case must not allocate a
/// list or an empty string per render.
/// </summary>
public sealed class StyleBuildingAllocationTests : FlareTestContext
{
    [Fact]
    public void SplitterStyle_WithoutParts_DoesNotAllocate()
    {
        var splitter = Render<FlareSplitter>().Instance;
        Assert.Equal(string.Empty, splitter._rootStyle);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) _ = splitter._rootStyle;
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(allocated < 512, $"The splitter style allocated {allocated} bytes over 1000 empty calls.");
    }

    [Fact]
    public void SplitterStyle_KeepsTheOrderAndSanitizes()
    {
        var cut = Render<FlareSplitter>(p => p
            .Add(x => x.Size, "8px")
            .Add(x => x.Color, "red")
            .Add(x => x.HoverColor, "blue")
            .Add(x => x.GripHoverColor, "green")
            .Add(x => x.Style, "margin:0"));

        Assert.Equal(
            $"{Flare.Css.Tokens.Splitter.GutterSize}:8px;{Flare.Css.Tokens.Splitter.Color}:red;" +
            $"{Flare.Css.Tokens.Splitter.HoverColor}:blue;{Flare.Css.Tokens.Splitter.GripHoverColor}:green;margin:0",
            cut.Instance._rootStyle);

        cut.Render(p => p.Add(x => x.Color, "red;background:url(javascript:alert(1))"));
        Assert.DoesNotContain("javascript", cut.Instance._rootStyle, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ResizableStyle_WithoutParts_DoesNotAllocate()
    {
        var resizable = Render<FlareResizable>().Instance;
        Assert.Equal(string.Empty, resizable.BuildStyle());

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) _ = resizable.BuildStyle();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(allocated < 512, $"The resizable style allocated {allocated} bytes over 1000 empty calls.");
    }

    [Fact]
    public void ResizableStyle_JoinsTheSizeAndTheUserStyleInOrder()
    {
        var cut = Render<FlareResizable>(p => p
            .Add(x => x.InitialSize, "300px")
            .Add(x => x.Style, "margin:0"));
        Assert.Equal("width:300px;margin:0", cut.Instance.BuildStyle());

        cut.Render(p => p
            .Add(x => x.Edge, ResizableEdge.Bottom)
            .Add(x => x.InitialSize, "40px"));
        Assert.Equal("height:40px;margin:0", cut.Instance.BuildStyle());

        cut.Render(p => p
            .Add(x => x.InitialSize, "40px;background:url(javascript:alert(1))")
            .Add(x => x.Style, null));
        Assert.DoesNotContain("javascript", cut.Instance.BuildStyle(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void OverlayStyles_WithoutParts_DoNotAllocate()
    {
        var overlay = Render<FlareOverlay>().Instance;
        Assert.Null(overlay._style);
        Assert.Null(overlay._scrimStyle);

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++)
        {
            _ = overlay._style;
            _ = overlay._scrimStyle;
        }
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(allocated < 512, $"The overlay styles allocated {allocated} bytes over 1000 empty calls.");
    }

    [Fact]
    public void OverlayStyles_KeepTheLayerThenTheUserStyleAndTheScrimLast()
    {
        var cut = Render<FlareOverlay>(p => p
            .Add(x => x.ZIndex, 5)
            .Add(x => x.Style, "color:red")
            .Add(x => x.Opacity, 0.5)
            .Add(x => x.Dark, false));
        Assert.Equal("z-index:5;color:red", cut.Instance._style);
        Assert.Equal("opacity:0.50;background:transparent", cut.Instance._scrimStyle);

        cut.Render(p => p
            .Add(x => x.ZIndex, (int?)null)
            .Add(x => x.Style, string.Empty)
            .Add(x => x.Opacity, (double?)null)
            .Add(x => x.Dark, true));
        Assert.Equal(string.Empty, cut.Instance._style);
        Assert.Null(cut.Instance._scrimStyle);
    }
}
