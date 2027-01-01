using Flare.Abstractions.Tokens.Components;
using Flare.Css.Classes;
using Flare.Css.Tokens;
using ColorTokens = Flare.Css.Tokens.Color;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1264, TASK-1266: the grid and table scroll containers take their corner from one shared table
/// token, so a consumer theme can square both without overriding an internal class and without a second
/// name for the same idea. A bordered grid also paints the header and body column dividers with one
/// mechanism: a collapsed table border is centred on the grid line, while a sticky header has to paint
/// its own, and mixing the two shifted the lines apart at fractional DPI.
/// </summary>
public sealed class DataGridContainerTokenTests
{
    private static readonly string DataGridCss = CssSource.ReadCore("datagrid.css");
    private static readonly string TableCss = Read("table.css");

    // The single vertical divider both the header and the body paint inside the trailing edge of a cell.
    private static readonly string VerticalDivider =
        $"inset calc(-1 * var({Border.Width})) 0 0 var({ColorTokens.OutlineVariant})";

    [Fact]
    public void BothStylesheets_ReadTheSharedContainerRadiusToken()
    {
        var wrapper = RuleBlock(DataGridCss, $".{DataGrid.Wrapper} {{");
        var container = RuleBlock(TableCss, $".{Table.Container} {{");

        Assert.Contains($"border-radius: var({TableField.ContainerRadius})", wrapper);
        Assert.Contains($"border-radius: var({TableField.ContainerRadius})", container);
        Assert.DoesNotContain("--flare-datagrid-wrapper-radius", DataGridCss);
    }

    [Fact]
    public void ContainerRadiusToken_DefaultsToTheMediumShape()
    {
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", new TableTokens().ContainerRadius);
    }

    [Fact]
    public void BorderedHeaderAndBody_PaintTheSameVerticalDivider()
    {
        Assert.DoesNotContain($"border-right: var({Border.Divider})", DataGridCss);

        var start = DataGridCss.IndexOf($".{DataGrid.Bordered} .{DataGrid.Th}:not(:last-child)", StringComparison.Ordinal);
        Assert.True(start >= 0, "The bordered cell divider rule is missing.");
        var blockStart = DataGridCss.IndexOf('{', start);
        var selectors = DataGridCss[start..blockStart];
        Assert.Contains($".{DataGrid.Bordered} .{DataGrid.Td}:not(:last-child)", selectors);

        var block = DataGridCss[blockStart..DataGridCss.IndexOf('}', blockStart)];
        Assert.Contains("border-right: none", block);
        Assert.Contains(VerticalDivider, block);
    }

    [Fact]
    public void StickyBorderedHeader_KeepsBothItsEdges()
    {
        var block = RuleBlock(DataGridCss,
            $".{DataGrid.Bordered} .{DataGrid.WrapperStickyHead} thead th:not(:last-child)");

        Assert.Contains($"inset 0 calc(-1 * var({Border.Width})) 0 var({ColorTokens.OutlineVariant})", block);
        Assert.Contains(VerticalDivider, block);
    }

    [Fact]
    public void ResizeHandle_IsAHitAreaAroundTheDivider_NotAWideBar()
    {
        var handle = RuleBlock(DataGridCss, $".{DataGrid.ResizeHandle} {{");
        Assert.Contains("background: none", handle);
        Assert.DoesNotContain(ColorTokens.OutlineVariant, handle);

        var indicator = RuleBlock(DataGridCss, $".{DataGrid.ResizeHandle}::after");
        Assert.Contains("right: 0", indicator);
        Assert.Contains($"width: var({Border.Width})", indicator);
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
