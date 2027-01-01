using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Flare.Abstractions;
using Flare.Abstractions.Tokens.Components;
using Flare.Css.Classes;
using Flare.Css.Tokens;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1152: a data table's row height is a design-language decision, so the grid reads it from
/// tokens instead of letting cell padding and line height decide it. The stylesheet must apply the
/// four tokens, every theme must supply absolute lengths, and the Material data-table themes must
/// match the 52/56dp row and header heights from their specification.
/// </summary>
public sealed class DataGridRowHeightTokenTests
{
    private static readonly string DataGridCss = CssSource.ReadCore("datagrid.css");

    private static readonly Regex LengthPattern =
        new(@"^(?<value>\d+(?:\.\d+)?)(?<unit>rem|px)$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private const double PxPerRem = 16;

    [Fact]
    public void Stylesheet_ReadsTheRowHeightTokens()
    {
        string[] tokens =
        [
            DataGridField.RowHeight,
            DataGridField.HeaderHeight,
            DataGridField.RowHeightDense,
            DataGridField.HeaderHeightDense,
        ];

        foreach (var token in tokens)
            Assert.Contains($"var({token})", DataGridCss);

        Assert.Contains("height: var(--_dg-row-height)", DataGridCss);
        Assert.Contains("height: var(--_dg-header-height)", DataGridCss);
    }

    [Fact]
    public void HeightRules_SkipTheStackedPresentation()
    {
        // TASK-1388: a stacked record is a block box, where height is a fixed value instead of the
        // floor a table row gives it. The row and header tokens must therefore only match the table
        // presentation; reaching the stacked cards clips them and lets the cells overlap.
        foreach (var token in new[] { "--_dg-row-height", "--_dg-header-height" })
        {
            var declaration = $"height: var({token})";
            var selectors = SelectorsFor(DataGridCss, declaration);
            Assert.True(selectors.Count > 0, $"The stylesheet no longer declares '{declaration}'.");
            foreach (var selector in selectors)
                Assert.Contains($":not(.{DataGrid.Stacked})", selector);
        }
    }

    private static List<string> SelectorsFor(string css, string declaration)
    {
        var selectors = new List<string>();
        var index = 0;
        while ((index = css.IndexOf(declaration, index, StringComparison.Ordinal)) >= 0)
        {
            var open = css.LastIndexOf('{', index);
            var close = css.LastIndexOf('}', open);
            selectors.Add(css[(close + 1)..open].Trim());
            index += declaration.Length;
        }
        return selectors;
    }

    [Fact]
    public void RowHeightTokens_AreOptionalAndDefaultToContentSizing()
    {
        string[] members =
            [nameof(DataGridTokens.RowHeight), nameof(DataGridTokens.HeaderHeight),
             nameof(DataGridTokens.RowHeightDense), nameof(DataGridTokens.HeaderHeightDense)];

        var grid = (DataGridTokens)Activator.CreateInstance(typeof(DataGridTokens))!;

        foreach (var member in members)
        {
            var property = typeof(DataGridTokens).GetProperty(member)!;
            Assert.False(property.IsDefined(typeof(System.Runtime.CompilerServices.RequiredMemberAttribute), inherit: true),
                $"{member} is required; a theme that does not choose a row height has to keep content sizing.");
            Assert.Equal("auto", (string?)property.GetValue(grid));
        }
    }

    [Theory]
    [MemberData(nameof(Themes))]
    public void Theme_SuppliesPositiveHeightsAndACompactDensePair(string themeId)
    {
        var grid = ThemeInstances().Single(t => t.Id == themeId).Design.DataGrid;
        var row = LengthPx(themeId, nameof(grid.RowHeight), grid.RowHeight);
        var header = LengthPx(themeId, nameof(grid.HeaderHeight), grid.HeaderHeight);
        var rowDense = LengthPx(themeId, nameof(grid.RowHeightDense), grid.RowHeightDense);
        var headerDense = LengthPx(themeId, nameof(grid.HeaderHeightDense), grid.HeaderHeightDense);

        Assert.True(row > 0 && header > 0, $"Theme '{themeId}' leaves a zero row or header height.");
        Assert.True(rowDense > 0 && headerDense > 0, $"Theme '{themeId}' leaves a zero dense height.");
        Assert.True(rowDense < row,
            $"Theme '{themeId}' gives a dense row {rowDense}px, which is not shorter than the regular {row}px. "
            + "Dense is a compact layout; a taller or equal floor cancels its padding change.");
        Assert.True(headerDense < header,
            $"Theme '{themeId}' gives a dense header {headerDense}px, which is not shorter than the regular {header}px.");
    }

    // The Material data-table specification (docs/spec/data-table/md2-spec.md) states a 52dp row and a
    // 56dp header. MD3 and its Expressive derivation use the same table roles, so all three must state it.
    [Theory]
    [InlineData("md2")]
    [InlineData("md3")]
    [InlineData("md3-expressive")]
    public void MaterialDataTableThemes_MatchTheirSpecHeights(string themeId)
    {
        var grid = ThemeInstances().Single(t => t.Id == themeId).Design.DataGrid;

        Assert.Equal(52, LengthPx(themeId, nameof(grid.RowHeight), grid.RowHeight));
        Assert.Equal(56, LengthPx(themeId, nameof(grid.HeaderHeight), grid.HeaderHeight));
    }

    public static IEnumerable<object[]> Themes() =>
        ThemeInstances().Select(t => new object[] { t.Id });

    private static double LengthPx(string themeId, string token, string value)
    {
        var match = LengthPattern.Match(value.Trim());
        Assert.True(match.Success,
            $"Theme '{themeId}' gives DataGrid.{token} = \"{value}\", which this guard cannot compare. "
            + "Row heights must be absolute rem or px lengths.");

        var number = double.Parse(match.Groups["value"].Value, CultureInfo.InvariantCulture);
        return match.Groups["unit"].Value == "rem" ? number * PxPerRem : number;
    }

    private static List<ITheme> ThemeInstances()
    {
        // Touch one type per theme package so the assembly is loaded before it is reflected over.
        _ = new[]
        {
            typeof(Flare.Theme.Aero.AeroTheme),
            typeof(Flare.Theme.FluentUI2.FluentUI2Theme),
            typeof(Flare.Theme.LiquidGlass.LiquidGlassTheme),
            typeof(Flare.Theme.MaterialDesign2.MaterialDesign2Theme),
            typeof(Flare.Theme.MaterialDesign3.MaterialDesign3Theme),
            typeof(Flare.Theme.MaterialDesign3Expressive.MaterialDesign3ExpressiveTheme),
            typeof(Flare.Theme.VisualStudio.VisualStudioTheme),
        };

        return AppDomain.CurrentDomain.GetAssemblies()
            .Where(a => a.GetName().Name?.StartsWith("Flare.Theme.", StringComparison.Ordinal) == true)
            .SelectMany(SafeTypes)
            .Where(t => t is { IsAbstract: false, IsInterface: false }
                && typeof(ITheme).IsAssignableFrom(t)
                && t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (ITheme)Activator.CreateInstance(t)!)
            .GroupBy(t => t.Id, StringComparer.Ordinal)
            .Select(g => g.First())
            .OrderBy(t => t.Id, StringComparer.Ordinal)
            .ToList();
    }

    private static IEnumerable<Type> SafeTypes(Assembly a)
    {
        try { return a.GetTypes(); }
        catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t is not null)!; }
    }

    private static string Read(string file)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
            dir = dir.Parent;

        Assert.False(dir is null, "Could not locate the repository root from " + AppContext.BaseDirectory);
        return File.ReadAllText(Path.Combine(dir!.FullName, "src", "Flare.Components", "wwwroot", "css", file));
    }
}
