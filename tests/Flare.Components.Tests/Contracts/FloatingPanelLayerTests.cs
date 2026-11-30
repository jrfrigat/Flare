using Flare.Components.Tests;
using Microsoft.AspNetCore.Components;

namespace Flare.Components.Tests;

/// <summary>
/// What a floating panel has to render for the placement engine to be able to do its half. The engine
/// itself needs a browser, so these assert the contract between the two: the anchor it is pointed at,
/// and the side the panel says it wants (which the engine rewrites with the side it actually used, and
/// which the arrow follows either way).
/// </summary>
public class FloatingPanelLayerTests : FlareTestContext
{
    private static RenderFragment Markup(string html) => b => b.AddMarkupContent(0, html);

    [Theory]
    [InlineData(Placement.Top, "top")]
    [InlineData(Placement.Bottom, "bottom")]
    [InlineData(Placement.Left, "left")]
    [InlineData(Placement.Right, "right")]
    public void Tooltip_BubbleNamesItsSide(Placement placement, string expected)
    {
        var cut = Render<FlareTooltip>(p => p
            .Add(t => t.Content, "hello")
            .Add(t => t.Placement, placement)
            .Add(t => t.ChildContent, Markup("<span>x</span>")));

        Assert.Equal(expected, cut.Find($".{Css.Classes.Tooltip.Content}").GetAttribute("data-flare-side"));
    }

    [Fact]
    public void Tooltip_ExplicitOffset_OverridesTheThemeTokenOnThatInstance()
    {
        var cut = Render<FlareTooltip>(p => p
            .Add(t => t.Content, "hello")
            .Add(t => t.Offset, 16)
            .Add(t => t.ChildContent, Markup("<span>x</span>")));

        // One source for the distance: the token both the resting CSS and the placement engine read.
        Assert.Contains($"{Css.Tokens.TooltipPopup.Offset}:16px", cut.Find($".{Css.Classes.Tooltip.Root}").GetAttribute("style"));
    }

    [Fact]
    public void Tooltip_WithoutOffset_LeavesTheThemeTokenAlone()
    {
        var cut = Render<FlareTooltip>(p => p
            .Add(t => t.Content, "hello")
            .Add(t => t.ChildContent, Markup("<span>x</span>")));

        Assert.DoesNotContain(Css.Tokens.TooltipPopup.Offset, cut.Find($".{Css.Classes.Tooltip.Root}").GetAttribute("style") ?? "");
    }

    [Fact]
    public void Popover_PaperNamesItsSide()
    {
        var cut = Render<FlarePopover>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.Placement, Placement.RightEnd)
            .Add(x => x.AnchorContent, Markup("<span>x</span>"))
            .Add(x => x.ChildContent, Markup("<span>body</span>")));

        Assert.Equal("right", cut.Find($".{Css.Classes.Popover.Paper}").GetAttribute("data-flare-side"));
    }

    [Fact]
    public void DataGridFilterMenu_EachTriggerAnchorsItsOwnPopup()
    {
        // Every column's filter widget is its own DataGridFilterMenu, so the popup holds that
        // widget's trigger reference. A single captured reference on the grid would hold the last
        // column's button rather than the one that was clicked; two distinct anchors prove the
        // widgets do not share one.
        var cut = Render<FlareDataGrid<Row>>(p => p
            .Add(g => g.Items, new[] { new Row("a", "b") })
            .Add(g => g.FilterMode, DataGridFilterMode.Menu)
            .Add(g => g.Columns, b =>
            {
                b.OpenComponent<FlareColumn<Row>>(0);
                b.AddComponentParameter(1, nameof(FlareColumn<Row>.Title), "First");
                b.AddComponentParameter(2, nameof(FlareColumn<Row>.Field), (Func<Row, object?>)(r => r.First));
                b.AddComponentParameter(3, nameof(FlareColumn<Row>.Filterable), true);
                b.CloseComponent();
                b.OpenComponent<FlareColumn<Row>>(4);
                b.AddComponentParameter(5, nameof(FlareColumn<Row>.Title), "Second");
                b.AddComponentParameter(6, nameof(FlareColumn<Row>.Field), (Func<Row, object?>)(r => r.Second));
                b.AddComponentParameter(7, nameof(FlareColumn<Row>.Filterable), true);
                b.CloseComponent();
            }));

        var triggers = cut.FindAll($".{Css.Classes.DataGrid.FilterTrigger}");
        Assert.Equal(2, triggers.Count);
        foreach (var trigger in triggers) trigger.Click();

        var anchors = cut.FindComponents<FlarePopup>()
            .Where(p => p.Instance.Class?.Contains(Css.Classes.DataGrid.FilterMenu) == true)
            .Select(p => p.Instance.Anchor.Id)
            .ToList();
        Assert.Equal(2, anchors.Count);
        Assert.All(anchors, id => Assert.False(string.IsNullOrEmpty(id)));
        Assert.Equal(anchors.Count, anchors.Distinct().Count());
    }

    private sealed record Row(string First, string Second);
}
