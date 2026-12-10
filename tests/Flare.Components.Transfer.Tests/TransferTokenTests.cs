using Flare.Components.Transfer;
using Flare.Theming;
using TransferNames = Flare.Css.Tokens.Transfer.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The transfer's package contract: the three design values that used to be CSS literals are
/// tokens whose defaults name base-theme steps.
/// </summary>
public sealed class TransferTokenTests : FlareTestContext
{
    [Fact]
    public void PackageLiteralsComeFromBaseTokens()
    {
        var flat = new TransferTokens().FlattenTokens();

        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S32)} * 1.875)", flat[TransferNames.ListMinHeight]);
        Assert.Equal($"calc(-1 * {Var(Flare.Css.Tokens.Spacing.S1)})", flat[TransferNames.ActiveOutlineOffset]);
        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S1), flat[TransferNames.FocusRingOffset]);
    }
}
