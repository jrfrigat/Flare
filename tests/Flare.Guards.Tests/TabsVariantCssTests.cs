namespace Flare.Guards.Tests;

/// <summary>
/// Guards the TextIndicator variant against inheriting the bordered tab model. The orientation rules
/// below the variant section once added a second top/right line, and Fluent's default selectors did
/// not exclude the variant at all.
/// </summary>
public sealed class TabsVariantCssTests
{
    [Fact]
    public void TextIndicator_ReassertsItsOwnOuterEdgeAfterOrientationRules()
    {
        var css = File.ReadAllText(Path.Combine(
            FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css", "tabs.css"));
        var orientation = css.IndexOf(
            @".flare-tabs--bottom .flare-tabs__tab {", StringComparison.Ordinal);
        var overrideRule = css.IndexOf(
            @".flare-tabs--text-indicator.flare-tabs--bottom .flare-tabs__tab,",
            StringComparison.Ordinal);

        Assert.True(orientation >= 0, "Expected the oriented tab border rule.");
        Assert.True(overrideRule > orientation,
            "TextIndicator must clear the generic orientation border after that rule.");
        Assert.Contains(@"background: var(--flare-tabs-active-bg);", css, StringComparison.Ordinal);
        Assert.Contains(@"var(--flare-tabs-indicator-color)", css, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Flare.Theme.FluentUI2")]
    [InlineData("Flare.Theme.VisualStudio")]
    public void ThemeDefaultTabRules_ExcludeTextIndicator(string theme)
    {
        var css = File.ReadAllText(Path.Combine(
            FindRepoRoot(), "src", theme, "wwwroot", "css", "components", "tabs.css"));
        var selectors = css.Split('\n')
            .Where(line => line.Contains(@".flare-tabs:not(", StringComparison.Ordinal))
            .ToArray();

        Assert.NotEmpty(selectors);
        Assert.All(selectors, line =>
            Assert.Contains(@".flare-tabs--text-indicator", line, StringComparison.Ordinal));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not locate the repo root.");
    }
}
