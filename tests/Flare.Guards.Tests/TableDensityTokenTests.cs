using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css.Classes;
using Flare.Css.Tokens;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1236: FlareTable and FlareDataGrid share one table token family, so a theme that compacts one
/// compacts the other. The stylesheets must read those variables rather than the raw type scale.
/// </summary>
public sealed class TableDensityTokenTests
{
    private static readonly string TableCss = Read("table.css");
    private static readonly string DataGridCss = Read("datagrid.css");

    [Fact]
    public void BothStylesheets_ReadTheSharedCellAndHeaderTokens()
    {
        string[] shared =
        [
            TableField.CellPaddingH, TableField.CellPaddingV,
            TableField.CellPaddingHDense, TableField.CellPaddingVDense,
            TableField.CellFont, TableField.CellSize, TableField.CellWeight, TableField.CellLineHeight,
            TableField.CellSpacing,
            TableField.HeaderFont, TableField.HeaderSize, TableField.HeaderWeight, TableField.HeaderLineHeight,
            TableField.HeaderSpacing,
            TableField.HeaderTextTransform,
            TableField.GroupLabelFont, TableField.GroupLabelSize, TableField.GroupLabelWeight, TableField.GroupLabelLineHeight,
            TableField.GroupLabelSpacing,
        ];

        foreach (var name in shared)
        {
            Assert.Contains($"var({name})", TableCss);
            Assert.Contains($"var({name})", DataGridCss);
        }
    }

    [Fact]
    public void DataGrid_ResetsHeadingCasingInsideTheFilterPopup()
    {
        var start = DataGridCss.IndexOf($".{DataGrid.FilterWidget}", StringComparison.Ordinal);
        Assert.True(start >= 0, "The filter widget rule is missing.");
        var blockStart = DataGridCss.IndexOf('{', start);
        var blockEnd = DataGridCss.IndexOf('}', blockStart);
        Assert.True(blockStart >= 0 && blockEnd > blockStart, "The filter widget rule is malformed.");

        Assert.Contains("text-transform: none", DataGridCss[blockStart..blockEnd]);
    }

    [Fact]
    public void GroupHeadings_UseTheGroupLabelRole()
    {
        var groupFont = $"var({TableField.GroupLabelFont})";
        var groupSize = $"var({TableField.GroupLabelSize})";
        var groupWeight = $"var({TableField.GroupLabelWeight})";
        var groupLine = $"var({TableField.GroupLabelLineHeight})";
        var groupSpacing = $"var({TableField.GroupLabelSpacing})";
        var groupPaddingV = $"var({TableField.GroupPaddingV})";
        var groupPaddingH = $"var({TableField.GroupPaddingH})";

        var tableGroup = RuleBlock(TableCss, $".{Table.Root} tbody .{Table.GroupRow} td");
        Assert.Contains($"font-family: {groupFont}", tableGroup);
        Assert.Contains($"font-size: {groupSize}", tableGroup);
        Assert.Contains($"font-weight: {groupWeight}", tableGroup);
        Assert.Contains($"line-height: {groupLine}", tableGroup);
        Assert.Contains($"letter-spacing: {groupSpacing}", tableGroup);
        Assert.Contains($"padding: {groupPaddingV} {groupPaddingH}", tableGroup);
        Assert.DoesNotContain("font-weight: 600", tableGroup);

        var gridGroup = RuleBlock(DataGridCss, $".{DataGrid.GroupHeader} td");
        Assert.Contains($"font-size: {groupSize}", gridGroup);
        Assert.Contains($"font-weight: {groupWeight}", gridGroup);
        Assert.DoesNotContain("font-weight: 600", gridGroup);

        // The band header is a column heading, not a group label.
        var band = RuleBlock(DataGridCss, $".{DataGrid.ThBand}");
        Assert.Contains($"font-weight: var({TableField.HeaderWeight})", band);

        Assert.DoesNotContain("font-weight", RuleBlock(TableCss, $".{Table.GroupToggle}"));
        Assert.DoesNotContain("font-weight", RuleBlock(DataGridCss, $".{DataGrid.GroupToggle}"));
    }

    [Theory]
    [InlineData("xs", TableField.CellPaddingVXs, TableField.CellPaddingHXs, TableField.CellXsFont, TableField.HeaderXsFont)]
    [InlineData("sm", TableField.CellPaddingVSm, TableField.CellPaddingHSm, TableField.CellSmFont, TableField.HeaderSmFont)]
    [InlineData("lg", TableField.CellPaddingVLg, TableField.CellPaddingHLg, TableField.CellLgFont, TableField.HeaderLgFont)]
    [InlineData("xl", TableField.CellPaddingVXl, TableField.CellPaddingHXl, TableField.CellXlFont, TableField.HeaderXlFont)]
    public void SizeClass_RemapsTheActiveCellAndHeaderTokens(
        string step, string paddingV, string paddingH, string cellFont, string headerFont)
    {
        var block = RuleBlock(TableCss, $".{Table.Root}--size-{step}");

        Assert.Contains($"{TableField.CellPaddingV}: var({paddingV})", block);
        Assert.Contains($"{TableField.CellPaddingH}: var({paddingH})", block);
        Assert.Contains($"{TableField.CellFont}: var({cellFont})", block);
        Assert.Contains($"{TableField.HeaderFont}: var({headerFont})", block);
        Assert.Contains($"{TableField.GroupLabelFont}: var({headerFont})", block);
        Assert.Contains($"{TableField.GroupPaddingV}: var({paddingV})", block);
        Assert.Contains($"{TableField.FooterPaddingV}: var({paddingV})", block);
    }

    [Fact]
    public void Medium_NamesTheDefaultStepWithoutRemapping()
    {
        Assert.Contains($".{Table.Root}--size-md", TableCss);

        var block = RuleBlock(TableCss, $".{Table.Root}--size-md");
        Assert.DoesNotContain(TableField.CellPaddingV, block);
        Assert.DoesNotContain(TableField.CellFont, block);
        Assert.DoesNotContain(TableField.HeaderFont, block);
    }

    [Fact]
    public void PerSizeTypography_DefaultsToFlareTokens()
    {
        var tokens = new TableTokens { RowStateDeletedDecoration = "line-through" };
        var styleProperties = typeof(TableTokens).GetProperties()
            .Where(property => property.PropertyType == typeof(TypeStyle))
            .ToArray();

        Assert.Equal(8, styleProperties.Length);
        foreach (var property in styleProperties)
        {
            var style = (TypeStyle)property.GetValue(tokens)!;
            foreach (var member in new[]
            {
                nameof(TypeStyle.FontFamily), nameof(TypeStyle.FontWeight), nameof(TypeStyle.FontSize),
                nameof(TypeStyle.LineHeight), nameof(TypeStyle.LetterSpacing),
            })
            {
                var memberProperty = typeof(TypeStyle).GetProperty(member)!;
                var value = (string?)memberProperty.GetValue(style);
                Assert.True(ThemeIndependenceTests.IsFlareTokenDefault(memberProperty, value),
                    $"{property.Name}.{member} = \"{value}\" does not reference a Flare token.");
            }
        }
    }

    private static string RuleBlock(string css, string selector)
    {
        var start = css.IndexOf(selector, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The rule {selector} is missing.");
        var blockStart = css.IndexOf('{', start);
        var blockEnd = css.IndexOf('}', blockStart);
        Assert.True(blockStart >= 0 && blockEnd > blockStart, $"The rule {selector} is malformed.");
        return css[blockStart..blockEnd];
    }

    private static string Read(string file) =>
        File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css", file));

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;

        throw new DirectoryNotFoundException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
