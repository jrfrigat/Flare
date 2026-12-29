using Flare.Components.Gantt;
using Flare.Css.Tokens.Gantt;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the drop feedback rings are widths a theme can set, and their
/// defaults are multiples of the base border width, so a theme that thickens its lines thickens them.
/// </summary>
public sealed class GanttTokenTests : FlareTestContext
{
    [Fact]
    public void DropRingsComeFromTheBorderWidth()
    {
        var flat = new GanttTokens().FlattenTokens();

        Assert.Equal($"calc({Var(Flare.Css.Tokens.Border.Width)} * 2)", flat[Vars.DropInsetRing]);
        Assert.Equal(Var(Flare.Css.Tokens.Border.Width), flat[Vars.DropCandidateRing]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Border.Width)} * 3)", flat[Vars.DropOverRing]);
    }

    [Fact]
    public void PanelSplitterFollowsTheSharedSplitterTokens()
    {
        var flat = new GanttTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Splitter.GutterSize), flat[Vars.PanelSplitterSize]);
        Assert.Equal(Var(Flare.Css.Tokens.Splitter.Color), flat[Vars.PanelSplitterColor]);
        Assert.Equal(Var(Flare.Css.Tokens.Splitter.HoverColor), flat[Vars.PanelSplitterHoverColor]);
    }
}
