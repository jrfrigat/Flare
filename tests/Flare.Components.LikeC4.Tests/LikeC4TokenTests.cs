using System.Reflection;
using System.Text.RegularExpressions;
using Flare.Components.LikeC4;
using Flare.Css;
using Flare.Css.Tokens.LikeC4;
using Flare.Theming;
using static Flare.Css.Tokens.Vars;

namespace Flare.Components.LikeC4.Tests;

/// <summary>
/// The package's token contract: every visual value in the viewer stylesheet has a
/// <see cref="LikeC4Tokens"/> override whose default is built from theme base tokens, and the
/// stylesheet itself carries no literal colours or motion.
/// </summary>
public sealed class LikeC4TokenTests
{
    private static readonly string Css = ReadCss();

    private static string ReadCss()
    {
        var root = Root();
        var cssDir = Path.Combine(root, "src", "Flare.Components.LikeC4", "wwwroot", "css");
        var manifest = File.ReadAllText(Path.Combine(root, "src", "Flare.Components.LikeC4", "likec4.imports.css"));
        var names = Regex.Matches(manifest, @"@import\s+['""]([^'""]+)['""]")
            .Select(match => match.Groups[1].Value);
        return string.Concat(names.Select(name => File.ReadAllText(Path.Combine(cssDir, name))));
    }

    [Fact]
    public void DefaultsComeFromBaseTokens()
    {
        var flat = new LikeC4Tokens().FlattenTokens();

        Assert.Equal(Var(Flare.Css.Tokens.Color.Surface), flat[Vars.Surface]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OutlineVariant), flat[Vars.Border]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.Primary), flat[Vars.TonePrimary]);
        Assert.Equal(Var(Flare.Css.Tokens.Color.OnSurfaceVariant), flat[Vars.ToneMuted]);
        Assert.Equal(Var(Flare.Css.Tokens.Border.Width), flat[Vars.BorderWidth]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.Medium), flat[Vars.Radius]);
        Assert.Equal(Var(Flare.Css.Tokens.Shape.ExtraLarge), flat[Vars.RadiusExtraLarge]);
        Assert.Equal(Var(Flare.Css.Tokens.Motion.DurationStateChange), flat[Vars.MotionDuration]);
        Assert.Equal(Var(Flare.Css.Tokens.Motion.EasingLinear), flat[Vars.FlowEasing]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Border.Width)} * 3)", flat[Vars.AccentWidth]);
        Assert.Equal($"calc({Var(Flare.Css.Tokens.Spacing.S32)} * 5)", flat[Vars.PanelWidth]);
        Assert.Equal($"{Var(Flare.Css.Tokens.Spacing.S4)} {Var(Flare.Css.Tokens.Spacing.S2)}", flat[Vars.DashDashed]);
        Assert.Equal($"{Var(Flare.Css.Tokens.Spacing.S6)} {Var(Flare.Css.Tokens.Spacing.S3)}", flat[Vars.FlowDash]);
        Assert.Equal(
            $"calc(({Var(Flare.Css.Tokens.Spacing.S6)} + {Var(Flare.Css.Tokens.Spacing.S3)}) * 2)",
            flat[Vars.FlowOffset]);
    }

    [Fact]
    public void FlowAnimationTravelsWholeDashPeriods()
    {
        var offset = new LikeC4Tokens().FlattenTokens()[Vars.FlowOffset];
        var expected = $"calc(({Var(Flare.Css.Tokens.Spacing.S6)} + {Var(Flare.Css.Tokens.Spacing.S3)}) * 2)";
        Assert.Equal(expected, offset);
        Assert.Contains("stroke-dashoffset: 0;", Css);
        Assert.Contains($"stroke-dashoffset: calc(var({Vars.FlowOffset}, {expected}) * -1);", Css);
    }

    [Fact]
    public void RecordVarsAndStylesheetDeclareTheSameTokens()
    {
        var properties = typeof(LikeC4Tokens).GetProperties(BindingFlags.Public | BindingFlags.Instance);
        Assert.NotEmpty(properties);

        var mapped = properties
            .Select(property =>
            {
                Assert.Equal(typeof(string), property.PropertyType);
                return property.GetCustomAttribute<CssVarAttribute>()?.Name
                    ?? throw new InvalidOperationException(property.Name + " has no CssVar attribute.");
            })
            .ToHashSet(StringComparer.Ordinal);

        var vars = typeof(Vars)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(properties.Length, mapped.Count);
        Assert.Equal(vars, mapped);

        var css = Regex.Replace(Css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        var used = Regex.Matches(css, @"--flare-likec4-[a-z0-9-]+")
            .Select(match => match.Value)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Empty(vars.Except(used));
        Assert.Empty(used.Except(vars));
    }

    [Fact]
    public void DefaultsNeverCarryLiteralColoursLengthsOrTimes()
    {
        var flat = new LikeC4Tokens().FlattenTokens();
        foreach (var (name, value) in flat)
        {
            Assert.False(string.IsNullOrWhiteSpace(value), name);
            var withoutVars = Regex.Replace(value, @"var\(\s*--flare-[a-z0-9-]+\s*\)", " ");
            if (!value.Contains("var(--flare-", StringComparison.Ordinal))
            {
                Assert.Matches(@"^(0(\.\d+)?|1|uppercase|none|transparent|inherit|\d+%)$", value);
                continue;
            }

            Assert.DoesNotContain("#", withoutVars, StringComparison.Ordinal);
            Assert.DoesNotMatch(@"\b(rgb|rgba|hsl|hsla|hwb|lab|lch|oklab|oklch|color)\s*\(", withoutVars);
            Assert.DoesNotMatch(@"\d(px|rem|em|ms|s|deg)\b", withoutVars);
        }
    }

    [Fact]
    public void StylesheetHasNoLiteralColoursOrMotion()
    {
        var css = Regex.Replace(Css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        Assert.DoesNotMatch(@"#[0-9a-fA-F]{3,8}\b", css);
        Assert.DoesNotMatch(@"\b(rgb|rgba|hsl|hsla|hwb|lab|lch|oklab|oklch)\s*\(", css);

        foreach (Match declaration in Regex.Matches(
                     css,
                     @"(?<![-\w])(?<prop>(transition|animation)(-duration|-delay|-timing-function)?)\s*:\s*(?<value>[^;{}]+)"))
        {
            var value = declaration.Groups["value"].Value;
            while (Regex.IsMatch(value, @"var\([^()]*\)"))
            {
                value = Regex.Replace(value, @"var\([^()]*\)", string.Empty);
            }

            Assert.DoesNotMatch(@"\d*\.?\d+(ms|s)\b", value);
            Assert.DoesNotMatch(@"\b(ease|ease-in|ease-out|ease-in-out|linear)\b|cubic-bezier\(|steps\(", value);
        }
    }

    [Fact]
    public void StylesheetEveryClassComesFromTheRegistry()
    {
        var css = Regex.Replace(Css, @"/\*.*?\*/", string.Empty, RegexOptions.Singleline);
        var cssClasses = Regex.Matches(css, @"\.(flare-likec4[A-Za-z0-9_-]*)")
            .Select(match => match.Groups[1].Value)
            .ToHashSet(StringComparer.Ordinal);

        var constants = typeof(Flare.Css.Classes.LikeC4)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral)
            .Select(field => (string)field.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        Assert.NotEmpty(cssClasses);
        Assert.Empty(cssClasses.Except(constants));
        Assert.Empty(constants.Except(cssClasses));
    }

    private static string Root()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Flare.slnx")))
            {
                return directory.FullName;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate the repository root.");
    }
}
