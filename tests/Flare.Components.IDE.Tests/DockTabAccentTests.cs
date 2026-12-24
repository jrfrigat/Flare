using Flare.Components;
using Flare.Components.IDE;
using Flare.Css.Tokens;
using Flare.Theming;
using Microsoft.AspNetCore.Components;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// TASK-1347: a dock item's AccentColor draws a stripe along the outer edge of its active tab,
/// inside the tab wrapper and independent of the label templates; its thickness is a dock token.
/// </summary>
public sealed class DockTabAccentTests : FlareTestContext
{
    private const string Accent = "flare-dock__tab-accent";

    private static RenderFragment<DockItem> Content => item => builder =>
    {
        builder.AddContent(0, item.Key);
    };

    private IRenderedComponent<FlareDockWorkspace> RenderDock(
        DockNode layout,
        IReadOnlyList<DockItem> items,
        Func<DockGroup, DockGroupTabs>? groupTabs = null,
        RenderFragment<DockItem>? labelTemplate = null) =>
        Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, items)
            .Add(x => x.ContentTemplate, Content)
            .Add(x => x.GroupTabs, groupTabs)
            .Add(x => x.TabLabelTemplate, labelTemplate));

    [Fact]
    public void Accent_DrawsOnlyOnTheActiveTabInsideTheWrapper()
    {
        var items = new[]
        {
            new DockItem("a", "A") { AccentColor = FlareColor.Custom("#FF8800") },
            new DockItem("b", "B") { AccentColor = FlareColor.Primary },
        };
        var cut = RenderDock(new DockGroup("g", ["a", "b"], "a"), items);
        var wrappers = cut.FindAll(".flare-dock__tab-wrap");

        var active = Assert.Single(wrappers, wrapper =>
            wrapper.QuerySelector(".flare-dock__tab")?.GetAttribute("aria-selected") == "true");
        var inactive = Assert.Single(wrappers, wrapper => wrapper != active);
        var accent = Assert.Single(active.QuerySelectorAll($".{Accent}"));

        Assert.Empty(inactive.QuerySelectorAll($".{Accent}"));
        Assert.Empty(active.QuerySelectorAll($".flare-dock__label .{Accent}"));
        Assert.Equal("true", accent.GetAttribute("aria-hidden"));
        Assert.Contains($"{LocalColor.Main}:#FF8800", accent.GetAttribute("style"));
        Assert.Equal(active, accent.ParentElement);
    }

    [Fact]
    public void Accent_AppliesARoleColorThroughTheSharedRoleClass()
    {
        var items = new[] { new DockItem("a", "A") { AccentColor = FlareColor.Primary } };
        var cut = RenderDock(new DockGroup("g", ["a"], "a"), items);
        var accent = Assert.Single(cut.FindAll($".{Accent}"));

        Assert.Contains(FlareColor.Primary.CssClass!, accent.ClassList);
        Assert.True(string.IsNullOrEmpty(accent.GetAttribute("style")));
    }

    [Fact]
    public void Accent_IsAbsentWhenTheItemHasNoColor()
    {
        var items = new[] { new DockItem("a", "A"), new DockItem("b", "B") };
        var cut = RenderDock(new DockGroup("g", ["a", "b"], "a"), items);

        Assert.Empty(cut.FindAll($".{Accent}"));
    }

    [Fact]
    public void Accent_DoesNotDependOnTheLabelTemplate()
    {
        var items = new[] { new DockItem("a", "A") { AccentColor = FlareColor.Primary } };
        RenderFragment<DockItem> label = item => builder =>
        {
            builder.OpenElement(0, "em");
            builder.AddContent(1, item.Title);
            builder.CloseElement();
        };
        var cut = RenderDock(new DockGroup("g", ["a"], "a"), items, labelTemplate: label);
        var wrapper = cut.Find(".flare-dock__tab-wrap");

        Assert.NotNull(wrapper.QuerySelector(".flare-dock__label em"));
        var accent = Assert.Single(wrapper.QuerySelectorAll($".{Accent}"));
        Assert.Equal(wrapper, accent.ParentElement);
    }

    [Fact]
    public void Accent_FollowsAVerticalTabStrip()
    {
        var layout = new DockGroup("g", ["a", "b"], "a");
        var items = new[]
        {
            new DockItem("a", "A") { AccentColor = FlareColor.Primary },
            new DockItem("b", "B") { AccentColor = FlareColor.Primary },
        };
        var cut = RenderDock(layout, items, _ => new DockGroupTabs { Placement = TabsPlacement.Left });
        var header = cut.Find(".flare-dock__header");

        Assert.Equal("left", header.GetAttribute("data-flare-dock-tab-placement"));
        Assert.Single(cut.FindAll($".{Accent}"));
    }

    [Fact]
    public void DockTokens_TabAccentSizeDefaultsToTheTabIndicatorThickness()
    {
        var flat = new DockTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Tabs.IndicatorThickness), flat["--flare-dock-tab-accent-size"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S1),
            new DockTokens { TabAccentSize = Var(Flare.Css.Tokens.Spacing.S1) }.FlattenTokens()["--flare-dock-tab-accent-size"]);
    }

    [Fact]
    public void Stylesheet_PlacesTheAccentAtTheOuterEdgeForEveryPlacement()
    {
        var css = ReadCss();
        var accent = RuleBlock(css, $".{Accent} {{");
        Assert.Contains("position: absolute;", accent);
        Assert.Contains("pointer-events: none;", accent);
        Assert.Contains($"background: var({LocalColor.Main});", accent);

        var size = $"var(--flare-dock-tab-accent-size, var({Flare.Css.Tokens.Tabs.IndicatorThickness}))";
        var top = RuleBlock(css, $".flare-dock__header[data-flare-dock-tab-placement=\"top\"] .{Accent} {{");
        Assert.Contains("inset-block-start: 0;", top);
        Assert.Contains("inset-inline: 0;", top);
        Assert.Contains($"block-size: {size};", top);

        var bottom = RuleBlock(css, $".flare-dock__header[data-flare-dock-tab-placement=\"bottom\"] .{Accent} {{");
        Assert.Contains("inset-block-end: 0;", bottom);
        Assert.Contains("inset-inline: 0;", bottom);
        Assert.Contains($"block-size: {size};", bottom);

        var left = RuleBlock(css, $".flare-dock__header[data-flare-dock-tab-placement=\"left\"] .{Accent} {{");
        Assert.Contains("inset-block: 0;", left);
        Assert.Contains("left: 0;", left);
        Assert.DoesNotContain("inset-inline", left);
        Assert.Contains($"inline-size: {size};", left);

        var right = RuleBlock(css, $".flare-dock__header[data-flare-dock-tab-placement=\"right\"] .{Accent} {{");
        Assert.Contains("inset-block: 0;", right);
        Assert.Contains("right: 0;", right);
        Assert.DoesNotContain("inset-inline", right);
        Assert.Contains($"inline-size: {size};", right);
    }

    private static string RuleBlock(string css, string selector)
    {
        var start = css.IndexOf(selector, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The rule {selector} is missing.");
        var open = css.IndexOf('{', start);
        var close = css.IndexOf('}', open);
        Assert.True(open >= 0 && close > open, $"The rule {selector} is malformed.");
        return css[open..close];
    }

    private static string ReadCss() =>
        File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "Flare.Components.IDE", "wwwroot", "css", "flare-ide.css"));

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components.IDE")))
                return dir.FullName;

        throw new DirectoryNotFoundException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
