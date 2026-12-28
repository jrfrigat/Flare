using System.Reflection;
using System.Runtime.CompilerServices;
using Flare.Abstractions;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.Aero;
using Flare.Theme.FluentUI2;
using Flare.Theme.FluentUI2.Tokens;
using Flare.Theme.LiquidGlass;
using Flare.Theme.MaterialDesign2;
using Flare.Theme.MaterialDesign3;
using Flare.Theme.MaterialDesign3Expressive;
using Flare.Theme.VisualStudio;
using Flare.Theming;
using ButtonClass = Flare.Css.Classes.Button;
using ButtonToken = Flare.Css.Tokens.Button;
using LocalColor = Flare.Css.Tokens.LocalColor;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1389: Fluent UI 2 firms up the stroke of its ordinary (secondary) and Outlined button on hover
/// and press (colorNeutralStroke1Hover/Pressed). A theme derived from Fluent UI 2 may repaint the
/// ordinary button as a filled primary command and needs those strokes as tokens of their own, or the
/// border jumps to the neutral stroke. The stylesheet must read the button tokens (an explicit Color
/// still winning through --fc-main), Fluent UI 2 must assign the strokes it has always used, and every
/// other theme must leave the optional tokens at its resting border.
/// </summary>
public sealed class ButtonHoverBorderTokenTests
{
    private static readonly string FluentButtonCss = File.ReadAllText(
        Path.Combine(RepoRoot(), "src", "Flare.Theme.FluentUI2", "wwwroot", "css", "components", "button.css"));

    [Fact]
    public void FluentStateRules_ReadTheButtonTokens()
    {
        (string Selector, string Token)[] rules =
        [
            ($".{ButtonClass.Default}:hover", ButtonToken.DefaultHoverBorderColor),
            ($".{ButtonClass.Default}:active", ButtonToken.DefaultPressedBorderColor),
            ($".{ButtonClass.Outlined}:hover", ButtonToken.OutlinedHoverBorderColor),
            ($".{ButtonClass.Outlined}:active", ButtonToken.OutlinedPressedBorderColor),
        ];

        foreach (var (selector, token) in rules)
        {
            var declarations = DeclarationsFor(FluentButtonCss, selector);
            Assert.True(declarations.Count > 0, $"The Fluent button stylesheet no longer declares '{selector}'.");
            Assert.All(declarations, body => Assert.Contains($"var({LocalColor.Main}, var({token}))", body));
        }
    }

    [Fact]
    public void AbstractionsDefaults_AreOptionalAndFollowTheRestBorder()
    {
        var grid = (ButtonTokens)Activator.CreateInstance(typeof(ButtonTokens))!;
        (string Member, string Expected)[] cases =
        [
            (nameof(ButtonTokens.DefaultHoverBorderColor), ButtonToken.DefaultBorderColor),
            (nameof(ButtonTokens.DefaultPressedBorderColor), ButtonToken.DefaultBorderColor),
            (nameof(ButtonTokens.OutlinedHoverBorderColor), ButtonToken.OutlinedBorderColor),
            (nameof(ButtonTokens.OutlinedPressedBorderColor), ButtonToken.OutlinedBorderColor),
        ];

        foreach (var (member, expected) in cases)
        {
            var property = typeof(ButtonTokens).GetProperty(member)!;
            Assert.False(property.IsDefined(typeof(RequiredMemberAttribute), inherit: true),
                $"{member} is required; a theme with no hover stroke of its own has to keep the resting border.");
            Assert.Equal($"var({expected})", property.GetValue(grid));
        }
    }

    [Fact]
    public void Fluent_AssignsItsOwnHoverAndPressedStrokes()
    {
        var flat = new FluentUI2Theme().Design.FlattenDesign();

        Assert.Equal($"var({FluentCssVars.StrokeHover})", flat[ButtonToken.DefaultHoverBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokePressed})", flat[ButtonToken.DefaultPressedBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokeHover})", flat[ButtonToken.OutlinedHoverBorderColor]);
        Assert.Equal($"var({FluentCssVars.StrokePressed})", flat[ButtonToken.OutlinedPressedBorderColor]);
    }

    [Fact]
    public void OtherThemes_LeaveTheStateStrokesAtTheRestBorder()
    {
        ITheme[] themes =
        [
            new AeroTheme(),
            new LiquidGlassTheme(),
            new MaterialDesign2Theme(),
            new MaterialDesign3Theme(),
            new MaterialDesign3ExpressiveTheme(),
            new VisualStudioTheme(),
        ];

        foreach (var theme in themes)
        {
            var flat = theme.Design.FlattenDesign();
            Assert.Equal($"var({ButtonToken.DefaultBorderColor})", flat[ButtonToken.DefaultHoverBorderColor]);
            Assert.Equal($"var({ButtonToken.DefaultBorderColor})", flat[ButtonToken.DefaultPressedBorderColor]);
            Assert.Equal($"var({ButtonToken.OutlinedBorderColor})", flat[ButtonToken.OutlinedHoverBorderColor]);
            Assert.Equal($"var({ButtonToken.OutlinedBorderColor})", flat[ButtonToken.OutlinedPressedBorderColor]);
        }
    }

    private static List<string> DeclarationsFor(string css, string selector)
    {
        var bodies = new List<string>();
        var index = 0;
        while ((index = css.IndexOf(selector, index, StringComparison.Ordinal)) >= 0)
        {
            var open = css.IndexOf('{', index);
            var close = open >= 0 ? css.IndexOf('}', open) : -1;
            if (open >= 0 && close > open) bodies.Add(css[(open + 1)..close]);
            index += selector.Length;
        }
        return bodies;
    }

    private static string RepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException("Could not locate the repository root.");
    }
}
