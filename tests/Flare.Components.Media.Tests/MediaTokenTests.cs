using Flare.Components.Media;
using Flare.Theming;
using MediaNames = Flare.Css.Tokens.Media.Vars;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.Tests;

/// <summary>
/// The package's own token contract: the player's control icon size and volume slider width are
/// values a theme can set, and their defaults are multiples of base tokens.
/// </summary>
public sealed class MediaTokenTests : FlareTestContext
{
    [Fact]
    public void PackageLiteralsComeFromBaseTokens()
    {
        var flat = new MediaTokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Spacing.S10), flat[MediaNames.ControlIconSize]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S8)} * 5)", flat[MediaNames.VolumeWidth]);
    }
}
