using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css.Classes;
using Flare.Css.Tokens;
using Flare.Theme.FluentUI2;
using Flare.Theming;
using Tree = Flare.Css.Tokens.Tree;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1342: FlareTreeView and FlareList select their row typography and padding through the shared
/// size scale. Their stylesheets must read the active row tokens, the size classes must remap them to
/// the per-size tokens, and the per-size typography defaults must stay Flare-token references.
/// </summary>
public sealed class RowTypographyTokenTests
{
    private static readonly string TreeCss = Read("tree.css");
    private static readonly string ListCss = Read("list.css");

    [Fact]
    public void TreeStylesheet_ReadsTheActiveRowAndIconTokens()
    {
        var root = RuleBlock(TreeCss, $".{TreeView.Root}");
        Assert.Contains($"font-family: var({Tree.RowFont})", root);
        Assert.Contains($"font-size: var({Tree.RowSize})", root);
        Assert.Contains($"font-weight: var({Tree.RowWeight})", root);
        Assert.Contains($"line-height: var({Tree.RowLineHeight})", root);
        Assert.Contains($"letter-spacing: var({Tree.RowSpacing})", root);

        var row = RuleBlock(TreeCss, $".{Flare.Css.Classes.Tree.ItemRow}");
        Assert.Contains($"padding: var({Tree.RowPaddingBlock}) var({Tree.RowPaddingInline})", row);
    }

    [Fact]
    public void TreeIconColor_KeepsAnExplicitFlareIconColor()
    {
        var icon = RuleBlock(TreeCss, $".{Flare.Css.Classes.Tree.ItemIcon}");
        Assert.Contains($"color: var({LocalColor.Main}, var({Tree.IconColor}))", icon);
        Assert.DoesNotContain($"var({Flare.Css.Tokens.Color.OnSurfaceVariant})", icon);

        var selected = RuleBlock(TreeCss, $".{TreeView.Row} .{Flare.Css.Classes.Tree.ItemIcon}");
        Assert.Contains($"color: var({LocalColor.Main}, var({Tree.SelectedColor}))", selected);
    }

    [Fact]
    public void ListStylesheet_ReadsTheActiveItemLabelTokens()
    {
        var item = RuleBlock(ListCss, $".{Flare.Css.Classes.List.Item}");
        Assert.Contains($"font-family: var({ListField.ItemLabelFont})", item);
        Assert.Contains($"font-size: var({ListField.ItemLabelSize})", item);
        Assert.Contains($"font-weight: var({ListField.ItemLabelWeight})", item);
        Assert.Contains($"line-height: var({ListField.ItemLabelLineHeight})", item);
        Assert.Contains($"letter-spacing: var({ListField.ItemLabelSpacing})", item);
        Assert.Contains($"padding: var({ListField.ItemPaddingBlock}) var({ListField.ItemPaddingInline})", item);
    }

    [Theory]
    [InlineData("xs", Tree.RowXsFont, Tree.RowXsWeight, Tree.RowXsSize, Tree.RowXsHeight, Tree.RowXsSpacing,
        Tree.RowPaddingBlockXs, Tree.RowPaddingInlineXs)]
    [InlineData("sm", Tree.RowSmFont, Tree.RowSmWeight, Tree.RowSmSize, Tree.RowSmHeight, Tree.RowSmSpacing,
        Tree.RowPaddingBlockSm, Tree.RowPaddingInlineSm)]
    [InlineData("lg", Tree.RowLgFont, Tree.RowLgWeight, Tree.RowLgSize, Tree.RowLgHeight, Tree.RowLgSpacing,
        Tree.RowPaddingBlockLg, Tree.RowPaddingInlineLg)]
    [InlineData("xl", Tree.RowXlFont, Tree.RowXlWeight, Tree.RowXlSize, Tree.RowXlHeight, Tree.RowXlSpacing,
        Tree.RowPaddingBlockXl, Tree.RowPaddingInlineXl)]
    public void TreeSizeClass_RemapsTheActiveRowTokens(
        string step, string font, string weight, string size, string height, string spacing,
        string paddingBlock, string paddingInline)
    {
        var block = RuleBlock(TreeCss, $".{TreeView.Root}--size-{step}");

        Assert.Contains($"{Tree.RowFont}: var({font})", block);
        Assert.Contains($"{Tree.RowWeight}: var({weight})", block);
        Assert.Contains($"{Tree.RowSize}: var({size})", block);
        Assert.Contains($"{Tree.RowLineHeight}: var({height})", block);
        Assert.Contains($"{Tree.RowSpacing}: var({spacing})", block);
        Assert.Contains($"{Tree.RowPaddingBlock}: var({paddingBlock})", block);
        Assert.Contains($"{Tree.RowPaddingInline}: var({paddingInline})", block);
    }

    [Fact]
    public void TreeMedium_NamesTheDefaultStepWithoutRemapping()
    {
        var block = RuleBlock(TreeCss, $".{TreeView.Root}--size-md");
        Assert.DoesNotContain(Tree.RowFont, block);
        Assert.DoesNotContain(Tree.RowPaddingBlock, block);
    }

    [Theory]
    [InlineData("xs", ListField.ItemXsFont, ListField.ItemXsWeight, ListField.ItemXsSize, ListField.ItemXsHeight,
        ListField.ItemXsSpacing, ListField.ItemPaddingBlockXs, ListField.ItemPaddingInlineXs)]
    [InlineData("sm", ListField.ItemSmFont, ListField.ItemSmWeight, ListField.ItemSmSize, ListField.ItemSmHeight,
        ListField.ItemSmSpacing, ListField.ItemPaddingBlockSm, ListField.ItemPaddingInlineSm)]
    [InlineData("lg", ListField.ItemLgFont, ListField.ItemLgWeight, ListField.ItemLgSize, ListField.ItemLgHeight,
        ListField.ItemLgSpacing, ListField.ItemPaddingBlockLg, ListField.ItemPaddingInlineLg)]
    [InlineData("xl", ListField.ItemXlFont, ListField.ItemXlWeight, ListField.ItemXlSize, ListField.ItemXlHeight,
        ListField.ItemXlSpacing, ListField.ItemPaddingBlockXl, ListField.ItemPaddingInlineXl)]
    public void ListSizeClass_RemapsTheActiveRowTokens(
        string step, string font, string weight, string size, string height, string spacing,
        string paddingBlock, string paddingInline)
    {
        var block = RuleBlock(ListCss, $".{Flare.Css.Classes.List.Root}--size-{step}");

        Assert.Contains($"{ListField.ItemLabelFont}: var({font})", block);
        Assert.Contains($"{ListField.ItemLabelWeight}: var({weight})", block);
        Assert.Contains($"{ListField.ItemLabelSize}: var({size})", block);
        Assert.Contains($"{ListField.ItemLabelLineHeight}: var({height})", block);
        Assert.Contains($"{ListField.ItemLabelSpacing}: var({spacing})", block);
        Assert.Contains($"{ListField.ItemPaddingBlock}: var({paddingBlock})", block);
        Assert.Contains($"{ListField.ItemPaddingInline}: var({paddingInline})", block);
    }

    [Fact]
    public void ListMedium_NamesTheDefaultStepWithoutRemapping()
    {
        var block = RuleBlock(ListCss, $".{Flare.Css.Classes.List.Root}--size-md");
        Assert.DoesNotContain(ListField.ItemLabelFont, block);
        Assert.DoesNotContain(ListField.ItemPaddingBlock, block);
    }

    [Fact]
    public void PerSizeTypography_DefaultsToFlareTokens()
    {
        AssertTypeStyles(new TreeTokens { ToggleSize = "1rem", IconSize = "1rem" }, expectedCount: 4);
        AssertTypeStyles(new ListTokens { ItemHeight = "1rem", ItemHeightTwoLine = "1rem",
            ItemHeightDense = "1rem", ItemHeightTwoLineDense = "1rem", ItemRadius = "0", ItemIconSize = "1rem" },
            expectedCount: 4);
    }

    [Fact]
    public void TreePadding_GrowsWithTheSizeStep()
    {
        var tokens = new TreeTokens { ToggleSize = "1rem", IconSize = "1rem" };

        AssertPaddingGrows("tree block padding", [
            ("Xs", tokens.RowPaddingBlockXs), ("Sm", tokens.RowPaddingBlockSm), ("Md", tokens.RowPaddingBlock),
            ("Lg", tokens.RowPaddingBlockLg), ("Xl", tokens.RowPaddingBlockXl),
        ]);
        AssertPaddingGrows("tree inline padding", [
            ("Xs", tokens.RowPaddingInlineXs), ("Sm", tokens.RowPaddingInlineSm), ("Md", tokens.RowPaddingInline),
            ("Lg", tokens.RowPaddingInlineLg), ("Xl", tokens.RowPaddingInlineXl),
        ]);
    }

    [Fact]
    public void ListPadding_GrowsWithTheSizeStep()
    {
        var tokens = new ListTokens { ItemHeight = "1rem", ItemHeightTwoLine = "1rem",
            ItemHeightDense = "1rem", ItemHeightTwoLineDense = "1rem", ItemRadius = "0", ItemIconSize = "1rem" };

        AssertPaddingGrows("list block padding", [
            ("Xs", tokens.ItemPaddingBlockXs), ("Sm", tokens.ItemPaddingBlockSm), ("Md", tokens.ItemPaddingBlock),
            ("Lg", tokens.ItemPaddingBlockLg), ("Xl", tokens.ItemPaddingBlockXl),
        ]);
        AssertPaddingGrows("list inline padding", [
            ("Xs", tokens.ItemPaddingInlineXs), ("Sm", tokens.ItemPaddingInlineSm), ("Md", tokens.ItemPaddingInline),
            ("Lg", tokens.ItemPaddingInlineLg), ("Xl", tokens.ItemPaddingInlineXl),
        ]);
    }

    // QuasTheme.Tree configures the compact row this way: it swaps a per-size TypeStyle on the tree
    // tokens. Fluent UI 2 is Quas's basis, so its BodySmall (12px) must reach the CSS variables.
    [Fact]
    public void TreeSmTypography_CanBeConfiguredThroughTheTheme()
    {
        var theme = new FluentUI2Theme();
        var design = theme.Design with
        {
            Tree = theme.Design.Tree with { RowTypographySm = theme.Design.Typography.BodySmall },
        };

        var flat = design.FlattenDesign();

        Assert.Equal("0.75rem", flat[Tree.RowSmSize]);
        Assert.Equal(theme.Design.Typography.BodySmall.FontSize, flat[Tree.RowSmSize]);
        Assert.Equal(theme.Design.Typography.BodySmall.FontWeight, flat[Tree.RowSmWeight]);
        Assert.Equal(theme.Design.Typography.BodySmall.FontFamily, flat[Tree.RowSmFont]);
        Assert.Equal(theme.Design.Typography.BodySmall.LineHeight, flat[Tree.RowSmHeight]);
        Assert.Equal(theme.Design.Typography.BodySmall.LetterSpacing, flat[Tree.RowSmSpacing]);
    }

    private static void AssertTypeStyles(object tokens, int expectedCount)
    {
        var properties = tokens.GetType().GetProperties()
            .Where(property => property.PropertyType == typeof(TypeStyle))
            .ToArray();

        Assert.Equal(expectedCount, properties.Length);
        foreach (var property in properties)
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
                    $"{tokens.GetType().Name}.{property.Name}.{member} = \"{value}\" does not reference a Flare token.");
            }
        }
    }

    private static readonly Regex SpacingToken =
        new(@"^var\(--flare-spacing-(?<step>\d+)\)$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static void AssertPaddingGrows(string name, (string Step, string Value)[] ladder)
    {
        var measured = ladder.Select(step => (step.Step, Px: PaddingPx(step.Value))).ToArray();

        for (var i = 1; i < measured.Length; i++)
            Assert.True(measured[i].Px > measured[i - 1].Px,
                $"{name} at {measured[i].Step} is {measured[i].Px}px, not larger than "
                + $"{measured[i - 1].Step} at {measured[i - 1].Px}px; the size steps are a density ladder.");
    }

    private static double PaddingPx(string value)
    {
        var match = SpacingToken.Match(value.Trim());
        Assert.True(match.Success,
            $"The guard cannot compare a padding of \"{value}\". Use a spacing token.");
        var step = int.Parse(match.Groups["step"].Value, CultureInfo.InvariantCulture);
        return step * 2;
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
