using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// The reusable scroll-driven virtualizer renders only the visible window plus overscan between two
/// spacer elements, measures item heights in the browser and follows the geometry JS reports.
/// </summary>
public sealed class FlareVirtualizerTests : FlareTestContext
{
    private static readonly IReadOnlyList<string> Items =
        Enumerable.Range(0, 100).Select(i => $"item-{i}").ToArray();

    private static readonly RenderFragment<string> Template = item => builder => builder.AddContent(0, item);

    private IRenderedComponent<FlareVirtualizer<string>> RenderList(
        IReadOnlyList<string> items, float itemSize = 50f, int overscan = 3)
        => Render<FlareVirtualizer<string>>(p => Configure(p, items, itemSize, overscan));

    private static void Configure(
        ComponentParameterCollectionBuilder<FlareVirtualizer<string>> p,
        IReadOnlyList<string> items, float itemSize, int overscan)
        => p.Add(x => x.Items, items)
            .Add(x => x.ItemTemplate, Template)
            .Add(x => x.ItemSize, itemSize)
            .Add(x => x.OverscanCount, overscan);

    private static string WindowAttribute(IRenderedComponent<FlareVirtualizer<string>> cut, string name)
        => cut.Find("[data-flare-virtual-spacer='before']").GetAttribute(name)!;

    private static string SpacerStyle(IRenderedComponent<FlareVirtualizer<string>> cut, string side)
        => cut.Find($"[data-flare-virtual-spacer='{side}']").GetAttribute("style")!;

    private static int ItemCount(IRenderedComponent<FlareVirtualizer<string>> cut)
        => cut.FindAll("[data-flare-virtual-item]").Count;

    [Fact]
    public void FirstRender_EstimatesVisibleItemsFromViewport_AndRendersOneSidedOverscan()
    {
        // 800px viewport estimate / 50px item = 16 visible items, plus 4 overscan below.
        var cut = RenderList(Items, itemSize: 50f, overscan: 4);

        Assert.Equal(20, ItemCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal("100", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal("4", WindowAttribute(cut, "data-flare-window-overscan"));
        Assert.Equal("1", WindowAttribute(cut, "data-flare-window-revision"));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:4000px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.Contains("item-0", cut.FindAll("[data-flare-virtual-item]")[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("item-19", cut.FindAll("[data-flare-virtual-item]")[^1].TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public void FirstRender_WithoutItems_RendersOnlyEmptySpacers()
    {
        var cut = RenderList(Array.Empty<string>());

        Assert.Equal(0, ItemCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Contains("height:0px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:0px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GeometryCallback_RendersTheExactRangeAndSpacerHeights()
    {
        var cut = RenderList(Items, itemSize: 50f, overscan: 4);

        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(30, 52, 1234.5, 28900.25, 50d));

        var items = cut.FindAll("[data-flare-virtual-item]");
        Assert.Equal(22, items.Count);
        Assert.Equal("30", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal("100", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Contains("height:1234.5px", SpacerStyle(cut, "before"), StringComparison.Ordinal);
        Assert.Contains("height:28900.25px", SpacerStyle(cut, "after"), StringComparison.Ordinal);
        Assert.Contains("item-30", items[0].TextContent, StringComparison.Ordinal);
        Assert.Contains("item-51", items[^1].TextContent, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GeometryCallback_MatchingTheRenderedWindow_DoesNotRerender()
    {
        var cut = RenderList(Items, itemSize: 50f, overscan: 0);
        // Initial window: 16 visible items, no overscan.
        Assert.Equal(16, ItemCount(cut));

        // Same window as the last render: ApplyGeometry detects the match and skips a second render.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(0, 16, 0d, 84 * 50d, 50d));
        Assert.Equal(16, ItemCount(cut));
        Assert.Equal("0", WindowAttribute(cut, "data-flare-window-start"));

        // A different range renders it verbatim.
        await cut.InvokeAsync(() => cut.Instance.OnVirtualWindowGeometry(20, 40, 1000d, 3000d, 50d));
        Assert.Equal("20", WindowAttribute(cut, "data-flare-window-start"));
        Assert.Equal(20, ItemCount(cut));
    }

    [Fact]
    public void AppendOnlyReplacement_KeepsTheRevision_AndNewListBumpsIt()
    {
        var cut = RenderList(Items);
        var revision = WindowAttribute(cut, "data-flare-window-revision");

        var appended = Items.Concat(new[] { "item-100", "item-101" }).ToArray();
        cut.Render(p => Configure(p, appended, 50f, 3));
        Assert.Equal("102", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal(revision, WindowAttribute(cut, "data-flare-window-revision"));

        var replaced = appended.Select(s => "new-" + s).ToArray();
        cut.Render(p => Configure(p, replaced, 50f, 3));
        Assert.Equal("102", WindowAttribute(cut, "data-flare-window-total"));
        Assert.Equal((int.Parse(revision, System.Globalization.CultureInfo.InvariantCulture) + 1).ToString(
            System.Globalization.CultureInfo.InvariantCulture), WindowAttribute(cut, "data-flare-window-revision"));
    }

    [Fact]
    public void ItemSizeChange_RendersAWindowFromTheNewEstimate()
    {
        var cut = RenderList(Items, itemSize: 100f, overscan: 0);
        // 800 / 100 = 8 visible items.
        Assert.Equal(8, ItemCount(cut));

        cut.Render(p => Configure(p, Items, 50f, 0));
        // 800 / 50 = 16 visible items.
        Assert.Equal(16, ItemCount(cut));
    }

    [Fact]
    public async Task DisposingTheVirtualizer_DoesNotThrow()
    {
        var cut = RenderList(Items);
        await cut.Instance.DisposeAsync();
    }
}
