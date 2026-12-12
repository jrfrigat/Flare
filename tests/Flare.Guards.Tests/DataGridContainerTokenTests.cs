using Flare.Abstractions.Tokens.Components;
using Flare.Css.Classes;
using Flare.Css.Tokens;
using ColorTokens = Flare.Css.Tokens.Color;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1264: the grid and table scroll containers take their corner from a token, so a consumer theme
/// can square them without overriding an internal class. A bordered grid also paints the header and body
/// column dividers with one mechanism: a collapsed table border is centred on the grid line, while a
/// sticky header has to paint its own, and mixing the two shifted the lines apart at fractional DPI.
/// </summary>
public sealed class DataGridContainerTokenTests
{
    private static readonly string DataGridCss = Read("datagrid.css");
    private static readonly string TableCss = Read("table.css");

    // The single vertical divider both the header and the body paint inside the trailing edge of a cell.
    private static readonly string VerticalDivider =
        $"inset calc(-1 * var({Border.Width})) 0 0 var({ColorTokens.OutlineVariant})";

    [Fact]
    public void Stylesheets_ReadTheContainerRadiusTokens()
    {
        var wrapper = RuleBlock(DataGridCss, $".{DataGrid.Wrapper} {{");
        Assert.Contains($"border-radius: var({DataGridField.WrapperRadius})", wrapper);

        var container = RuleBlock(TableCss, $".{Table.Container} {{");
        Assert.Contains($"border-radius: var({TableField.ContainerRadius})", container);
    }

    [Fact]
    public void ContainerRadiusTokens_DefaultToTheMediumShape()
    {
        var table = new TableTokens { RowStateDeletedDecoration = "line-through" };
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", table.ContainerRadius);

        var grid = ThemeInstances().Single(t => t.Id == "md3").Design.DataGrid;
        Assert.Equal($"var({Css.Tokens.Shape.Medium})", grid.WrapperRadius);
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

    private static List<Flare.Abstractions.ITheme> ThemeInstances()
    {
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
                && typeof(Flare.Abstractions.ITheme).IsAssignableFrom(t)
                && t.GetConstructor(Type.EmptyTypes) is not null)
            .Select(t => (Flare.Abstractions.ITheme)Activator.CreateInstance(t)!)
            .GroupBy(t => t.Id, StringComparer.Ordinal)
            .Select(g => g.First())
            .ToList();
    }

    private static IEnumerable<Type> SafeTypes(System.Reflection.Assembly a)
    {
        try { return a.GetTypes(); }
        catch (System.Reflection.ReflectionTypeLoadException e) { return e.Types.Where(t => t is not null)!; }
    }
}
