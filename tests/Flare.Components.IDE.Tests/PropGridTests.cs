using Flare.Components;
using Flare.Components.IDE;
using Flare.Css;
using Flare.Theming;
using Microsoft.AspNetCore.Components;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// TASK-1343: the property sheet exposes its visual values as PropGridTokens, selects row typography
/// and padding with Size, takes a per-instance name column track and honors Class, Style and
/// additional attributes on both roots.
/// </summary>
public sealed class PropGridTests : FlareTestContext
{
    private static Dictionary<string, object> Unmatched(string name, object value) =>
        new() { [name] = value };

    [Fact]
    public void PropertyGrid_RootAppliesClassStyleAndAdditionalAttributes()
    {
        var cut = Render<FlarePropertyGrid>(p => p
            .Add(x => x.Class, "q-grid")
            .Add(x => x.Style, "width:12rem")
            .Add(x => x.AdditionalAttributes, Unmatched("data-test", "grid")));
        var root = cut.Find($".{Css.Classes.Ide.PropGrid.Root}");

        Assert.Contains("q-grid", root.ClassList);
        Assert.Equal("width:12rem", root.GetAttribute("style"));
        Assert.Equal("grid", root.GetAttribute("data-test"));
    }

    [Fact]
    public void PropertyGridItem_RootAppliesClassStyleAndAdditionalAttributes()
    {
        var cut = Render<FlarePropertyGridItem>(p => p
            .Add(x => x.Name, "Width")
            .Add(x => x.Class, "q-row")
            .Add(x => x.Style, "align-items:start")
            .Add(x => x.AdditionalAttributes, Unmatched("data-test", "row")));
        var row = cut.Find($".{Css.Classes.Ide.PropGrid.Row}");

        Assert.Contains("q-row", row.ClassList);
        Assert.Equal("align-items:start", row.GetAttribute("style"));
        Assert.Equal("row", row.GetAttribute("data-test"));
    }

    [Theory]
    [InlineData(FlareSize.Xs, Css.Classes.Ide.PropGrid.SizeXs)]
    [InlineData(FlareSize.Sm, Css.Classes.Ide.PropGrid.SizeSm)]
    [InlineData(FlareSize.Md, Css.Classes.Ide.PropGrid.SizeMd)]
    [InlineData(FlareSize.Lg, Css.Classes.Ide.PropGrid.SizeLg)]
    [InlineData(FlareSize.Xl, Css.Classes.Ide.PropGrid.SizeXl)]
    public void PropertyGrid_SizeSelectsItsSizeClass(FlareSize size, string expectedClass)
    {
        var cut = Render<FlarePropertyGrid>(p => p.Add(x => x.Size, size));

        Assert.Contains(expectedClass, cut.Find($".{Css.Classes.Ide.PropGrid.Root}").ClassList);
    }

    [Fact]
    public void PropertyGrid_WithoutSizeNamesTheDefaultStep()
    {
        var cut = Render<FlarePropertyGrid>();

        var className = cut.Find($".{Css.Classes.Ide.PropGrid.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.Ide.PropGrid.SizeMd, className);
        Assert.DoesNotContain(Css.Classes.Ide.PropGrid.SizeXs, className);
        Assert.DoesNotContain(Css.Classes.Ide.PropGrid.SizeSm, className);
    }

    [Fact]
    public void PropertyGrid_WithoutSizeInheritsScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlarePropertyGrid>());

        Assert.Contains(Css.Classes.Ide.PropGrid.SizeXs,
            cut.Find($".{Css.Classes.Ide.PropGrid.Root}").ClassList);
    }

    [Fact]
    public void PropertyGrid_ExplicitSizeWinsOverScope()
    {
        var cut = Render<FlareSizeScope>(p => p
            .Add(x => x.Size, FlareSize.Xs)
            .AddChildContent<FlarePropertyGrid>(grid => grid.Add(x => x.Size, FlareSize.Lg)));

        var className = cut.Find($".{Css.Classes.Ide.PropGrid.Root}").ClassName ?? string.Empty;
        Assert.Contains(Css.Classes.Ide.PropGrid.SizeLg, className);
        Assert.DoesNotContain(Css.Classes.Ide.PropGrid.SizeXs, className);
    }

    [Fact]
    public void PropertyGrid_SizeCascadesToControlsInsideRows()
    {
        var cut = Render<FlarePropertyGrid>(p => p
            .Add(x => x.Size, FlareSize.Sm)
            .AddChildContent<FlarePropertyGridItem>(item => item
                .Add(x => x.Name, "Action")
                .Add(x => x.ChildContent, (RenderFragment)(builder =>
                {
                    builder.OpenComponent<FlareButton>(0);
                    builder.AddAttribute(1, nameof(FlareButton.ChildContent), (RenderFragment)(content => content.AddContent(0, "Go")));
                    builder.CloseComponent();
                }))));

        Assert.Contains(Css.Classes.Button.SizeSm, cut.Find($"button.{Css.Classes.Button.Root}").ClassName);
    }

    [Fact]
    public void NameColumnWidth_WritesThePrivateColumnVariable()
    {
        var cut = Render<FlarePropertyGrid>(p => p
            .Add(x => x.NameColumnWidth, "minmax(8rem, 26%)")
            .Add(x => x.Style, "width:12rem"));
        var style = cut.Find($".{Css.Classes.Ide.PropGrid.Root}").GetAttribute("style") ?? string.Empty;

        Assert.Contains("--_flare-propgrid-name-column:minmax(8rem, 26%);", style);
        Assert.EndsWith("width:12rem", style);
    }

    [Fact]
    public void NameColumnWidth_CannotEscapeTheStyleDeclaration()
    {
        var cut = Render<FlarePropertyGrid>(p => p
            .Add(x => x.NameColumnWidth, "40%; color:red}"));
        var style = cut.Find($".{Css.Classes.Ide.PropGrid.Root}").GetAttribute("style") ?? string.Empty;

        Assert.DoesNotContain("; color", style);
        Assert.DoesNotContain("}", style);
        Assert.Contains("--_flare-propgrid-name-column:40% color:red;", style);
    }

    [Fact]
    public void PropGridTokens_DefaultsPreserveTheCurrentLook()
    {
        var flat = new PropGridTokens().FlattenTokens();

        Assert.Equal("transparent", flat["--flare-propgrid-root-bg"]);
        Assert.Equal("inherit", flat["--flare-propgrid-root-color"]);
        Assert.Equal("none", flat["--flare-propgrid-root-border"]);
        Assert.Equal("0", flat["--flare-propgrid-root-radius"]);
        Assert.Equal("visible", flat["--flare-propgrid-root-overflow"]);
        Assert.Equal($"var(--flare-ide-typescale-body-medium-font, {Var(Flare.Css.Tokens.Typography.BodyMedium.Font)})",
            flat["--flare-propgrid-row-font"]);
        Assert.Equal($"var(--flare-ide-typescale-body-medium-size, {Var(Flare.Css.Tokens.Typography.BodyMedium.Size)})",
            flat["--flare-propgrid-row-size"]);
        Assert.Equal("transparent", flat["--flare-propgrid-row-bg"]);
        Assert.Equal("transparent", flat["--flare-propgrid-row-bg-hover"]);
        Assert.Equal("inherit", flat["--flare-propgrid-value-color"]);
        Assert.Equal($"var(--flare-ide-spacing-1, {Var(Flare.Css.Tokens.Spacing.S1)})",
            flat["--flare-propgrid-row-padding-block"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S2), flat["--flare-propgrid-row-padding-inline-xs"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S3), flat["--flare-propgrid-row-padding-inline-sm"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S5), flat["--flare-propgrid-row-padding-inline-lg"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S6), flat["--flare-propgrid-row-padding-inline-xl"]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), flat["--flare-propgrid-row-xs-size"]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodySmall.Size), flat["--flare-propgrid-row-sm-size"]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyMedium.Size), flat["--flare-propgrid-row-lg-size"]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.BodyLarge.Size), flat["--flare-propgrid-row-xl-size"]);
        Assert.False(flat.ContainsKey("--flare-propgrid-row-min-height"));
        Assert.False(flat.ContainsKey("--flare-propgrid-name-column-width"));
        Assert.False(flat.ContainsKey("--flare-propgrid-title-font"));
        Assert.False(flat.ContainsKey("--flare-propgrid-name-padding-block"));
    }

    [Fact]
    public void PropGridTokens_CustomValuesOverrideTheirRoles()
    {
        var flat = new PropGridTokens
        {
            RootBg = Var(Flare.Css.Tokens.Color.SurfaceContainerLow),
            RootBorder = "none",
            RowMinHeight = "2rem",
            NameColumnWidth = "minmax(8rem, 26%)",
            TitleWeight = Var(Flare.Css.Tokens.Typography.WeightBold),
            NamePaddingBlock = Var(Flare.Css.Tokens.Spacing.S1),
        }.FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), flat["--flare-propgrid-root-bg"]);
        Assert.Equal("2rem", flat["--flare-ide-propgrid-row-min-height"]);
        Assert.Equal("minmax(8rem, 26%)", flat["--flare-propgrid-name-column-width"]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.WeightBold), flat["--flare-propgrid-title-weight"]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S1), flat["--flare-propgrid-name-padding-block"]);
    }

    [Fact]
    public void Stylesheet_ReadsThePropertyGridTokens()
    {
        var css = ReadCss();

        var root = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Root} {{");
        Assert.Contains("background: var(--flare-propgrid-root-bg, transparent);", root);
        Assert.Contains("color: var(--flare-propgrid-root-color, inherit);", root);
        Assert.Contains("border: var(--flare-propgrid-root-border, none);", root);
        Assert.Contains("border-radius: var(--flare-propgrid-root-radius, 0);", root);
        Assert.Contains("overflow: var(--flare-propgrid-root-overflow, visible);", root);
        Assert.Contains("font-family: var(--flare-propgrid-row-font, var(--flare-ide-typescale-body-medium-font,", root);
        Assert.Contains("font-size: var(--flare-propgrid-row-size, var(--flare-ide-typescale-body-medium-size,", root);
        Assert.Contains("font-weight: var(--flare-propgrid-row-weight, var(--flare-ide-typescale-body-medium-weight,", root);
        Assert.Contains("line-height: var(--flare-propgrid-row-line-height, var(--flare-ide-typescale-body-medium-height,", root);
        Assert.Contains("letter-spacing: var(--flare-propgrid-row-spacing, var(--flare-ide-typescale-body-medium-spacing,", root);

        var title = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Title} {{");
        Assert.Contains("background: var(--flare-propgrid-title-bg,", title);
        Assert.Contains("font-weight: var(--flare-propgrid-title-weight,", title);
        Assert.Contains("font-size: var(--flare-propgrid-title-size, var(--flare-propgrid-row-size,", title);
        Assert.Contains("padding: var(--flare-propgrid-title-padding-block,", title);
        Assert.Contains("border-bottom: var(--flare-propgrid-title-border-width,", title);

        var row = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Row} {{");
        Assert.Contains("grid-template-columns: var(--_flare-propgrid-name-column, var(--flare-propgrid-name-column-width, 40%)) minmax(0, 1fr);", row);
        Assert.Contains("background: var(--flare-propgrid-row-bg, transparent);", row);
        Assert.Contains("border-bottom: var(--flare-propgrid-row-border-width,", row);
        Assert.Contains("min-height: var(--flare-ide-propgrid-row-min-height, 26px);", row);

        var hover = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Row}:hover {{");
        Assert.Contains("background: var(--flare-propgrid-row-bg-hover, transparent);", hover);

        var name = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Name} {{");
        Assert.Contains("padding-block: var(--flare-propgrid-name-padding-block, var(--flare-propgrid-row-padding-block,", name);
        Assert.Contains("padding-inline: var(--flare-propgrid-name-padding-inline, var(--flare-propgrid-row-padding-inline,", name);
        Assert.Contains("color: var(--flare-propgrid-name-color,", name);
        Assert.Contains("border-inline-end: var(--flare-propgrid-row-border-width,", name);

        var value = RuleBlock(css, $".{Css.Classes.Ide.PropGrid.Value} {{");
        Assert.Contains("padding-block: var(--flare-propgrid-value-padding-block, var(--flare-propgrid-row-padding-block,", value);
        Assert.Contains("padding-inline: var(--flare-propgrid-value-padding-inline-start, var(--flare-propgrid-row-padding-inline,", value);
        Assert.Contains("color: var(--flare-propgrid-value-color, inherit);", value);
    }

    [Theory]
    [InlineData("xs")]
    [InlineData("sm")]
    [InlineData("lg")]
    [InlineData("xl")]
    public void Stylesheet_SizeClassRemapsTheActiveRowTokens(string step)
    {
        var block = RuleBlock(ReadCss(), $".flare-propgrid--size-{step} {{");

        Assert.Contains($"--flare-propgrid-row-font: var(--flare-propgrid-row-{step}-font,", block);
        Assert.Contains($"--flare-propgrid-row-size: var(--flare-propgrid-row-{step}-size,", block);
        Assert.Contains($"--flare-propgrid-row-weight: var(--flare-propgrid-row-{step}-weight,", block);
        Assert.Contains($"--flare-propgrid-row-line-height: var(--flare-propgrid-row-{step}-height,", block);
        Assert.Contains($"--flare-propgrid-row-spacing: var(--flare-propgrid-row-{step}-spacing,", block);
        Assert.Contains($"--flare-propgrid-row-padding-block: var(--flare-propgrid-row-padding-block-{step},", block);
        Assert.Contains($"--flare-propgrid-row-padding-inline: var(--flare-propgrid-row-padding-inline-{step},", block);
    }

    [Fact]
    public void Stylesheet_MediumNamesTheDefaultStepWithoutRemapping()
    {
        var block = RuleBlock(ReadCss(), ".flare-propgrid--size-md {");

        Assert.DoesNotContain("--flare-propgrid-row-font", block);
        Assert.DoesNotContain("--flare-propgrid-row-padding-block", block);
    }

    [Fact]
    public void Stylesheet_NamesNoPropertyGridVariableWithoutAFallback()
    {
        var bare = System.Text.RegularExpressions.Regex.Matches(
            ReadCss(), @"var\(\s*--flare-propgrid[a-z0-9-]*\s*\)");

        Assert.Empty(bare);
    }

    private static string RuleBlock(string css, string selector)
    {
        var start = css.IndexOf(selector, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The rule {selector} is missing.");
        var open = css.IndexOf('{', start);
        var close = css.IndexOf('}', open);
        Assert.True(open >= 0 && close > open, $"The rule {selector} is malformed.");
        return css[open..close];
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
