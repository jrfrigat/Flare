using Flare.Components.RichTextEditor;
using Flare.Theming;
using RteNames = Flare.Css.Tokens.RichTextEditor.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the link field width, the separator and focus offsets and the
/// heading label type are values a theme can set, and their defaults are multiples of base tokens.
/// </summary>
public sealed class RichTextEditorTokenTests : FlareTestContext
{
    [Fact]
    public void PackageLiteralsComeFromBaseTokens()
    {
        var flat = new RichTextEditorTokens().FlattenTokens();

        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S20)} * 4)", flat[RteNames.LinkInputMinWidth]);
        Assert.Equal(Var(Flare.Css.Tokens.Border.Width), flat[RteNames.SeparatorWidth]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S1), flat[RteNames.FocusRingOffset]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Size), flat[RteNames.HeadingLabelSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.WeightBold), flat[RteNames.HeadingLabelWeight]);
    }

    [Fact]
    public void HeadingButtonsRenderTheTokenClass()
    {
        var cut = Render<FlareRichTextEditor>(p => p.Add(x => x.ShowHeadings, true));

        Assert.Equal(3, cut.FindAll($".{Css.Classes.Rte.HeadingLabel}").Count);
    }
}
