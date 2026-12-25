using System.Text.RegularExpressions;
using Flare.Abstractions;
using Flare.Components.LikeC4;
using Flare.Css.Tokens.LikeC4;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.LikeC4.Tests;

/// <summary>
/// The LikeC4 viewer's per-theme contract: every base token the package defaults name is defined
/// by every in-box theme in both light and dark mode, so the viewer needs no theme-specific values
/// of its own.
/// </summary>
public sealed class LikeC4SpecTokensTests
{
    private static readonly Regex Reference = new(@"var\(\s*(--flare-[a-z0-9-]+)\s*\)", RegexOptions.Compiled);

    public static TheoryData<string, ITheme> Themes() => new()
    {
        { "md3-expressive", new MaterialDesign3ExpressiveTheme() },
        { "md3", new MaterialDesign3Theme() },
        { "md2", new MaterialDesign2Theme() },
        { "fluent2", new FluentUI2Theme() },
        { "aero", new AeroTheme() },
        { "liquid-glass", new LiquidGlassTheme() },
        { "visual-studio", new VisualStudioTheme() }
    };

    [Fact]
    public void RoleDefaultsNameSemanticTokens()
    {
        var flat = new LikeC4Tokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), flat[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurface), flat[Vars.OnSurface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), flat[Vars.Border]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.SurfaceContainerLow), flat[Vars.Viewport]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), flat[Vars.TonePrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Secondary), flat[Vars.ToneSecondary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Tertiary), flat[Vars.ToneTertiary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Info), flat[Vars.ToneInfo]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Success), flat[Vars.ToneSuccess]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Warning), flat[Vars.ToneWarning]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Error), flat[Vars.ToneError]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), flat[Vars.ToneMuted]);
    }

    [Theory]
    [MemberData(nameof(Themes))]
    public void ThemeDefinesEveryBaseTokenTheDefaultsReference(string name, ITheme theme)
    {
        Assert.False(string.IsNullOrWhiteSpace(name));
        var palette = theme.Palettes.First(candidate => candidate.Id == theme.DefaultPaletteId);
        var light = theme.Design.Flatten(palette.Light);
        var dark = theme.Design.Flatten(palette.Dark);

        var missing = new SortedSet<string>(StringComparer.Ordinal);
        var references = 0;
        foreach (var (_, value) in new LikeC4Tokens().FlattenTokens())
        {
            foreach (Match match in Reference.Matches(value))
            {
                references++;
                var token = match.Groups[1].Value;
                if (!light.ContainsKey(token) || !dark.ContainsKey(token))
                {
                    missing.Add(token);
                }
            }
        }

        Assert.True(references > 50, $"Only {references} token references were inspected for {name}.");
        Assert.True(missing.Count == 0, $"Theme '{theme.Id}' does not define: {string.Join(", ", missing)}");
    }
}
