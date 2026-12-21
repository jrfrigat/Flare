using Flare.Components.IDE;
using Flare.Theming;
using IdeNames = Flare.Css.Tokens.Ide.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The IDE chrome's package contract: the visual values that used to be CSS literals are typed
/// tokens whose defaults name base-theme steps.
/// </summary>
public sealed class IdeTokenTests : FlareTestContext
{
    [Fact]
    public void PackageVisualsComeFromBaseTokens()
    {
        var flat = new IdeTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), flat[IdeNames.RibbonIconSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S12), flat[IdeNames.RibbonLargeIconSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S8), flat[IdeNames.RibbonCaretSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Typography.BodySmall.Size)} * 0.02)", flat[IdeNames.ToolPanelTitleTracking]);
        Assert.Equal(
            $"var({IdeNames.BorderWidth}, {Var(Flare.Css.Tokens.Border.Width)}) var({IdeNames.Spacing1}, {Var(Flare.Css.Tokens.Spacing.S1)})",
            flat[IdeNames.ToolbarGroupPadding]);
        Assert.Equal(
            $"var({IdeNames.BorderWidth}, {Var(Flare.Css.Tokens.Border.Width)})",
            flat[IdeNames.ToolbarGroupBorderWidth]);
        Assert.Equal(Var(Flare.Css.Tokens.Button.IconOnlyIconSize.Xs), flat[IdeNames.ToolbarIconSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Button.IconOnlySize.Xs), flat[IdeNames.ToolbarIconButtonSize]);
    }
}
