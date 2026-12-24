using Flare.Components.IDE;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// TASK-1345: the settings document exposes its navigation surface as theme tokens and gives the page
/// content a fill column, so full-height pages do not need consumer CSS.
/// </summary>
public sealed class SettingsTokensTests : FlareTestContext
{
    private const string NavigationBg = "--flare-settings-navigation-bg";
    private const string NavigationColor = "--flare-settings-navigation-color";
    private const string NavigationBorder = "--flare-settings-navigation-border";

    [Fact]
    public void SettingsTokens_DefaultsPreserveTheNeutralLook()
    {
        var flat = new SettingsTokens().FlattenTokens();

        Assert.Equal("transparent", flat[NavigationBg]);
        Assert.Equal("inherit", flat[NavigationColor]);
        Assert.Equal("none", flat[NavigationBorder]);
    }

    [Fact]
    public void SettingsTokens_CustomValuesOverrideTheirRoles()
    {
        var border = $"{Var(Flare.Css.Tokens.Border.Width)} {Var(Flare.Css.Tokens.Border.Style)} {Var(Flare.Css.Tokens.Color.OutlineVariant)}";
        var flat = new SettingsTokens
        {
            NavigationBg = Var(Flare.Css.Tokens.Color.SurfaceContainerLow),
            NavigationColor = Var(Flare.Css.Tokens.Color.OnSurface),
            NavigationBorder = border,
        }.FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), flat[NavigationBg]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), flat[NavigationColor]);
        Assert.Equal(border, flat[NavigationBorder]);
    }

    [Fact]
    public void Stylesheet_ReadsTheNavigationTokens()
    {
        var block = RuleBlock(ReadCss(), ".flare-settings__navigation {", NavigationBg);

        Assert.Contains($"background: var({NavigationBg}, transparent);", block);
        Assert.Contains($"color: var({NavigationColor}, inherit);", block);
        Assert.Contains($"border-inline-end: var({NavigationBorder}, none);", block);
    }

    [Fact]
    public void Stylesheet_ProvidesAFillColumnForPageContent()
    {
        var block = RuleBlock(ReadCss(), ".flare-settings__page-content {", "flex: 1 1 0;");

        Assert.Contains("display: flex;", block);
        Assert.Contains("flex-direction: column;", block);
        Assert.Contains("flex: 1 1 0;", block);
        Assert.Contains("min-block-size: 0;", block);
        Assert.Contains("min-inline-size: 0;", block);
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
