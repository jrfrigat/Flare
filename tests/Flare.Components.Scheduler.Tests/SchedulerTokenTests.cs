using Flare.Components.Scheduler;
using Flare.Theming;
using SchedulerNames = Flare.Css.Tokens.Scheduler;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the remaining lengths and weights the scheduler draws are
/// widths a theme can set, and their defaults are multiples of base tokens.
/// </summary>
public sealed class SchedulerTokenTests : FlareTestContext
{
    [Fact]
    public void RemainingLiteralsComeFromBaseTokens()
    {
        var flat = new SchedulerTokens().FlattenTokens();

        Assert.Equal($"calc(-1 * {Var(Flare.Css.Tokens.Border.WidthEmphasis)})", flat[SchedulerNames.FocusRingOffset]);
        Assert.Equal(Var(Flare.Css.Tokens.Typography.LabelLarge.Weight), flat[SchedulerNames.EventTimeWeight]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S32)} * 4)", flat[SchedulerNames.YearPanelMinWidth]);
    }
}
