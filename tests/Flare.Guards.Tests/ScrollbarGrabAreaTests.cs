using System.Text.RegularExpressions;

namespace Flare.Guards.Tests;

/// <summary>
/// A bar can be wider than the thumb it paints. The thumb is inset by a transparent border and its
/// background is clipped to the padding box, so the whole bar stays draggable while the paint stays
/// thin; hovering shrinks the inset instead of resizing the bar, which would move the content.
///
/// The declarations are what can be checked without a browser, and they are the mechanism itself:
/// dropping the clip or the per-axis insets silently returns a 2px bar that a pointer cannot grab.
/// </summary>
public class ScrollbarGrabAreaTests
{
    public static TheoryData<string, string> Rules => new()
    {
        { ":where(*)::-webkit-scrollbar", $"width: var({Css.Tokens.Scrollbar.HitSize})" },
        { ":where(*)::-webkit-scrollbar", $"height: var({Css.Tokens.Scrollbar.HitSize})" },
        { ":where(*)::-webkit-scrollbar-thumb", "background-clip: padding-box" },
        { ":where(*)::-webkit-scrollbar-thumb:hover", $"background-color: var({Css.Tokens.Scrollbar.ThumbHover})" },
        { ":where(*)::-webkit-scrollbar-thumb:vertical",
            $"border-left-width: calc((var({Css.Tokens.Scrollbar.HitSize}) - var({Css.Tokens.Scrollbar.Size})) / 2)" },
        { ":where(*)::-webkit-scrollbar-thumb:horizontal",
            $"border-top-width: calc((var({Css.Tokens.Scrollbar.HitSize}) - var({Css.Tokens.Scrollbar.Size})) / 2)" },
        { ":where(*)::-webkit-scrollbar-thumb:hover:vertical",
            $"border-left-width: calc((var({Css.Tokens.Scrollbar.HitSize}) - var({Css.Tokens.Scrollbar.ThumbHoverSize})) / 2)" },
        { ":where(*)::-webkit-scrollbar-thumb:hover:horizontal",
            $"border-top-width: calc((var({Css.Tokens.Scrollbar.HitSize}) - var({Css.Tokens.Scrollbar.ThumbHoverSize})) / 2)" },
    };

    [Theory]
    [MemberData(nameof(Rules))]
    public void TheThumbIsThinnerThanTheBarAndWidensOnHover(string selector, string declaration)
    {
        var css = StripComments(File.ReadAllText(Path.Combine(CssDir, "reset.css")));
        var body = RuleBody(css, selector);

        Assert.True(body is not null, $"`{selector}` is missing from reset.css.");
        Assert.True(Normalize(body!).Contains(Normalize(declaration), StringComparison.Ordinal),
            $"`{selector}` must declare `{declaration}`.");
    }

    private static string CssDir =>
        Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css");

    private static string? RuleBody(string css, string selector) =>
        Regex.Matches(css, @"(?<selectors>[^{}]+)\{(?<body>[^{}]*)\}")
            .Where(m => m.Groups["selectors"].Value.Split(',').Any(s => Normalize(s) == Normalize(selector)))
            .Select(m => m.Groups["body"].Value)
            .FirstOrDefault();

    private static string Normalize(string s) => Regex.Replace(s, @"\s+", " ").Trim();

    private static string StripComments(string css) =>
        Regex.Replace(css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Could not locate the repository root from " + AppContext.BaseDirectory);
    }
}
