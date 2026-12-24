using Flare.Css.Classes;
using Flare.Css.Tokens;

namespace Flare.Guards.Tests;

/// <summary>
/// TASK-1346: the color picker trigger fills its container through FullWidth and renders its value
/// in the monospace face through Mono; both are core stylesheet rules over theme tokens.
/// </summary>
public sealed class ColorPickerTriggerStyleTests
{
    private static readonly string Css = File.ReadAllText(
        Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css", "colorpicker.css"));

    [Fact]
    public void FullWidth_FillsTheRootAndAlignsTheTriggerToTheStart()
    {
        var root = RuleBlock($".{Colorpicker.Full} {{");
        Assert.Contains("display: flex;", root);
        Assert.Contains("inline-size: 100%;", root);

        var trigger = RuleBlock($".{Colorpicker.Full} .{Colorpicker.Trigger} {{");
        Assert.Contains("justify-content: flex-start;", trigger);
    }

    [Fact]
    public void Mono_NamesTheMonospaceTokenForTheTriggerValue()
    {
        var label = RuleBlock($".{Colorpicker.Mono} .{Colorpicker.TriggerLabel} {{");
        Assert.Contains($"font-family: var({Typography.MonoFont});", label);
    }

    private static string RuleBlock(string selector)
    {
        var start = Css.IndexOf(selector, StringComparison.Ordinal);
        Assert.True(start >= 0, $"The rule {selector} is missing.");
        var open = Css.IndexOf('{', start);
        var close = Css.IndexOf('}', open);
        Assert.True(open >= 0 && close > open, $"The rule {selector} is malformed.");
        return Css[open..close];
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;

        throw new DirectoryNotFoundException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
