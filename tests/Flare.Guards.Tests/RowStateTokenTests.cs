using System.Reflection;
using System.Runtime.CompilerServices;
using Flare.Abstractions.Tokens.Components;
using Flare.Css.Tokens;

namespace Flare.Guards.Tests;

/// <summary>TASK-1248: both table stylesheets read the shared row-state tokens, the six state classes
/// exist in both, and the deleted decoration is optional: its default adds no decoration.</summary>
public sealed class RowStateTokenTests
{
    private static readonly string TableCss = Read("table.css");
    private static readonly string DataGridCss = CssSource.ReadCore("datagrid.css");

    [Fact]
    public void BothStylesheets_ReadTheSharedRowStateTokens()
    {
        string[] tokens =
        [
            TableField.RowStateDeletedColor, TableField.RowStateDeletedTint, TableField.RowStateDeletedDecoration,
            TableField.RowStateErrorColor, TableField.RowStateErrorTint,
            TableField.RowStateWarningColor, TableField.RowStateWarningTint,
            TableField.RowStateInfoColor, TableField.RowStateInfoTint,
            TableField.RowStateSuccessColor, TableField.RowStateSuccessTint,
            TableField.RowStateMutedColor, TableField.RowStateMutedTint,
        ];

        foreach (var token in tokens)
        {
            Assert.Contains($"var({token})", TableCss);
            Assert.Contains($"var({token})", DataGridCss);
        }
    }

    [Fact]
    public void BothStylesheets_UseTheSharedStateClasses()
    {
        string[] tableClasses =
        [
            Css.Classes.Table.RowStateDeleted, Css.Classes.Table.RowStateError,
            Css.Classes.Table.RowStateWarning, Css.Classes.Table.RowStateInfo,
            Css.Classes.Table.RowStateSuccess, Css.Classes.Table.RowStateMuted,
        ];
        string[] gridClasses =
        [
            Css.Classes.DataGrid.RowStateDeleted, Css.Classes.DataGrid.RowStateError,
            Css.Classes.DataGrid.RowStateWarning, Css.Classes.DataGrid.RowStateInfo,
            Css.Classes.DataGrid.RowStateSuccess, Css.Classes.DataGrid.RowStateMuted,
        ];

        foreach (var cssClass in tableClasses) Assert.Contains($".{cssClass}", TableCss);
        foreach (var cssClass in gridClasses) Assert.Contains($".{cssClass}", DataGridCss);
    }

    [Fact]
    public void Stylesheets_PaintOnlyThroughTokens()
    {
        foreach (var css in new[] { TableCss, DataGridCss })
        {
            Assert.DoesNotContain("#", css);
            Assert.DoesNotContain("rgb(", css);
            Assert.DoesNotContain("hsl(", css);
        }
    }

    [Fact]
    public void DeletedDecoration_IsOptionalAndDefaultsToNoDecoration()
    {
        var property = typeof(TableTokens).GetProperty(nameof(TableTokens.RowStateDeletedDecoration))!;
        Assert.Null(property.GetCustomAttribute<RequiredMemberAttribute>());
        Assert.Equal("none", new TableTokens().RowStateDeletedDecoration);
    }

    private static string Read(string file) =>
        File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css", file));

    private static string FindRepoRoot([CallerFilePath] string thisFile = "")
    {
        var dir = Path.GetDirectoryName(thisFile);
        while (dir is not null && !Directory.Exists(Path.Combine(dir, "src")))
            dir = Path.GetDirectoryName(dir);
        Assert.False(dir is null, "Could not locate the repository root (no ancestor 'src' folder).");
        return dir!;
    }
}
