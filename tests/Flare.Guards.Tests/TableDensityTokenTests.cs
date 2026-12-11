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
            TableField.HeaderFont, TableField.HeaderSize, TableField.HeaderWeight, TableField.HeaderLineHeight,
            TableField.HeaderTextTransform,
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
