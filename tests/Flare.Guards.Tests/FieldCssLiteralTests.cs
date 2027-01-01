using System.Globalization;
using System.Text.RegularExpressions;

namespace Flare.Guards.Tests;

/// <summary>
/// Guards the field and button stylesheets against raw geometry and typography literals. Every length,
/// stroke, weight, tracking and line height in these sheets belongs to a theme token (or an arithmetic
/// expression over one), so a design language can retune the family without core deciding for it.
/// Zero values, percentages, unitless transforms and anything inside a token var() are not looks and pass.
/// </summary>
public sealed class FieldCssLiteralTests
{
    private static readonly string[] Files =
    [
        "numericfield.css", "slider.css", "multiselect.css", "checkbox.css", "radio.css",
        "listbox.css", "select.css", "taginput.css", "input.css", "timespanfield.css", "otpinput.css",
        "button.css", "fab.css", "fabmenu.css", "splitbutton.css", "menubutton.css",
    ];

    private static readonly Regex Length = new(@"(?<![\w-])(?<n>\d*\.?\d+)(?:px|rem|em|ch|ms|s)\b", RegexOptions.Compiled);
    private static readonly Regex Weight = new(@"font-weight\s*:\s*(?<n>\d+)", RegexOptions.Compiled);
    private static readonly Regex Tracking = new(@"letter-spacing\s*:\s*(?<n>[\d.]+)", RegexOptions.Compiled);
    private static readonly Regex LineHeight = new(@"line-height\s*:\s*(?<n>[\d.]+)(?![\w-])", RegexOptions.Compiled);

    [Fact]
    public void FieldAndButtonStylesheets_UseNoRawGeometryOrTypographyLiterals()
    {
        var cssDir = Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css");
        var offenders = new List<string>();

        foreach (var name in Files)
        {
            var path = Path.Combine(cssDir, name);
            Assert.True(File.Exists(path), "Missing field/button stylesheet: " + name);
            var css = WithoutVars(StripComments(CssSource.ReadCore(name)));

            foreach (Match m in Length.Matches(css))
                if (double.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) != 0)
                    offenders.Add($"{name}: length '{m.Value}'");

            foreach (Match m in Weight.Matches(css))
                offenders.Add($"{name}: font-weight {m.Groups["n"].Value}");

            foreach (Match m in Tracking.Matches(css))
                if (double.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) != 0)
                    offenders.Add($"{name}: letter-spacing {m.Groups["n"].Value}");

            foreach (Match m in LineHeight.Matches(css))
                if (double.Parse(m.Groups["n"].Value, CultureInfo.InvariantCulture) != 1)
                    offenders.Add($"{name}: line-height {m.Groups["n"].Value}");
        }

        Assert.True(offenders.Count == 0,
            "Field/button CSS carries raw geometry or typography literals instead of theme tokens:\n  "
            + string.Join("\n  ", offenders));
    }

    private static string WithoutVars(string css)
    {
        string previous;
        do
        {
            previous = css;
            css = Regex.Replace(css, @"var\([^()]*\)", " ");
        }
        while (css != previous);
        return css;
    }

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
