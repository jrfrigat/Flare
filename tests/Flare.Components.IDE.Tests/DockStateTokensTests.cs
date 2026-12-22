using Flare.Components.IDE;
using Flare.Theming;
using Microsoft.AspNetCore.Components;
using IdeNames = Flare.Css.Tokens.Ide.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// TASK-1344: the dock states FlareDockWorkspace marks itself (focused or overlay caption, overlay
/// pane) and the per-group tab icon size are theme hooks, not hardcoded looks.
/// </summary>
public sealed class DockStateTokensTests : FlareTestContext
{
    private const string CaptionBg = "--flare-dock-caption-bg";
    private const string CaptionColor = "--flare-dock-caption-color";
    private const string CaptionActiveBg = "--flare-dock-caption-active-bg";
    private const string CaptionActiveColor = "--flare-dock-caption-active-color";
    private const string OverlayBg = "--flare-dock-overlay-bg";
    private const string OverlayShadow = "--flare-dock-overlay-shadow";

    private static readonly DockItem[] Catalog = [new("a", "A"), new("b", "B")];

    [Fact]
    public void DockTokens_DefaultsPreserveTheNeutralLook()
    {
        var flat = new DockTokens().FlattenTokens();

        Assert.Equal($"var({IdeNames.SurfaceVariant}, {Var(Flare.Css.Tokens.Color.SurfaceVariant)})", flat[CaptionBg]);
        Assert.Equal($"var({IdeNames.OnSurfaceVariant}, {Var(Flare.Css.Tokens.Color.OnSurfaceVariant)})", flat[CaptionColor]);
        Assert.Equal(Var(CaptionBg), flat[CaptionActiveBg]);
        Assert.Equal(Var(CaptionColor), flat[CaptionActiveColor]);
        Assert.Equal($"var({IdeNames.Surface}, {Var(Flare.Css.Tokens.Color.Surface)})", flat[OverlayBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Elevation.Level2), flat[OverlayShadow]);
    }

    [Fact]
    public void DockTokens_CustomStateColorsOverrideTheirRoles()
    {
        var flat = new DockTokens
        {
            CaptionBg = Var(Flare.Css.Tokens.Color.SurfaceContainer),
            CaptionActiveBg = Var(Flare.Css.Tokens.Color.Primary),
            CaptionActiveColor = Var(Flare.Css.Tokens.Color.OnPrimary),
            OverlayBg = Var(Flare.Css.Tokens.Color.TertiaryContainer),
            OverlayShadow = Var(Flare.Css.Tokens.Elevation.Level3),
        }.FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainer), flat[CaptionBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), flat[CaptionActiveBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnPrimary), flat[CaptionActiveColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.TertiaryContainer), flat[OverlayBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Elevation.Level3), flat[OverlayShadow]);
    }

    [Fact]
    public void Stylesheet_ReadsTheCaptionStateTokens()
    {
        var css = ReadCss();

        var caption = RuleBlock(css, ".flare-dock__caption {", CaptionBg);
        Assert.Contains(
            $"background: var({CaptionBg}, var({IdeNames.SurfaceVariant}, var({Flare.Css.Tokens.Color.SurfaceVariant})));",
            caption);
        Assert.Contains(
            $"color: var({CaptionColor}, var({IdeNames.OnSurfaceVariant}, var({Flare.Css.Tokens.Color.OnSurfaceVariant})));",
            caption);

        var active = RuleBlock(css, ".flare-dock__caption:is([data-flare-dock-focused], .flare-dock__overlay)", CaptionActiveBg);
        Assert.Contains(
            $"background: var({CaptionActiveBg}, var({CaptionBg}, var({IdeNames.SurfaceVariant}, var({Flare.Css.Tokens.Color.SurfaceVariant}))));",
            active);
        Assert.Contains(
            $"color: var({CaptionActiveColor}, var({CaptionColor}, var({IdeNames.OnSurfaceVariant}, var({Flare.Css.Tokens.Color.OnSurfaceVariant}))));",
            active);
    }

    [Fact]
    public void Stylesheet_ReadsTheOverlayPaneTokens()
    {
        var css = ReadCss();

        var overlay = RuleBlock(css, ".flare-dock__pane.flare-dock__overlay {", OverlayBg);
        Assert.Contains(
            $"background: var({OverlayBg}, var({IdeNames.Surface}, var({Flare.Css.Tokens.Color.Surface})));",
            overlay);
        Assert.Contains(
            $"box-shadow: var({OverlayShadow}, var({Flare.Css.Tokens.Elevation.Level2}));",
            overlay);
    }

    [Fact]
    public void Stylesheet_HeaderKeepsTheNeutralSurface()
    {
        var css = ReadCss();

        var header = RuleBlock(css, ".flare-dock__header {", IdeNames.SurfaceVariant);
        Assert.Contains($"background: var({IdeNames.SurfaceVariant}, var({Flare.Css.Tokens.Color.SurfaceVariant}));", header);
        Assert.DoesNotContain(CaptionBg, header);
    }

    [Fact]
    public void GroupTabsIconSize_AppliesToItsGroupOnly()
    {
        var layout = new DockSplit("split", DockAxis.Horizontal,
            new DockGroup("first", ["a"], "a"), new DockGroup("last", ["b"], "b"));
        var cut = Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, Catalog)
            .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => b => b.AddContent(0, item.Key)))
            .Add(x => x.GroupTabs, (Func<DockGroup, DockGroupTabs>)(group =>
                group.Key == "first" ? new DockGroupTabs { IconSize = "1rem" } : new DockGroupTabs())));

        var first = cut.FindAll(".flare-dock__header").Single(x => x.QuerySelector("[role=tablist][aria-label=A]") is not null);
        var last = cut.FindAll(".flare-dock__header").Single(x => x.QuerySelector("[role=tablist][aria-label=B]") is not null);

        Assert.Contains($"{Flare.Css.Tokens.Tabs.IconSize}:1rem;", first.GetAttribute("style"));
        Assert.DoesNotContain(Flare.Css.Tokens.Tabs.IconSize, last.GetAttribute("style") ?? string.Empty);
    }

    [Fact]
    public void GroupTabsIconSize_CannotEscapeItsDeclaration()
    {
        var layout = new DockGroup("first", ["a"], "a");
        var cut = Render<FlareDockWorkspace>(p => p
            .Add(x => x.Layout, layout)
            .Add(x => x.Items, Catalog)
            .Add(x => x.ContentTemplate, (RenderFragment<DockItem>)(item => b => b.AddContent(0, item.Key)))
            .Add(x => x.GroupTabs, (Func<DockGroup, DockGroupTabs>)(_ =>
                new DockGroupTabs { IconSize = "1rem; background: red} body{color:blue" })));

        var style = cut.Find(".flare-dock__header").GetAttribute("style") ?? string.Empty;

        Assert.DoesNotContain("; background", style);
        Assert.DoesNotContain("}", style);
        Assert.Contains($"{Flare.Css.Tokens.Tabs.IconSize}:1rem background: red bodycolor:blue;", style);
    }

    private static string RuleBlock(string css, string selector, string mustContain)
    {
        var search = 0;
        while ((search = css.IndexOf(selector, search, StringComparison.Ordinal)) >= 0)
        {
            var open = css.IndexOf('{', search);
            var close = css.IndexOf('}', open);
            if (open >= 0 && close > open)
            {
                var block = css[open..close];
                if (block.Contains(mustContain, StringComparison.Ordinal)) return block;
                search = close;
            }
            else
            {
                break;
            }
        }

        Assert.Fail($"No rule block matching '{selector}' contains '{mustContain}'.");
        return string.Empty;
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
