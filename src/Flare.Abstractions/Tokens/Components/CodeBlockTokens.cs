using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for the code block.</summary>
public sealed record CodeBlockTokens
{
    /// <summary>
    /// Tallest the suggestion popup grows before its list scrolls. A theme raises it for larger screens
    /// or lowers it to keep the popup clear of a compact layout.
    /// </summary>
    [CssVar(CodeBlock.SuggestionsMaxHeight)]
    public string SuggestionsMaxHeight { get; init; } = $"calc({Var(Css.Tokens.Spacing.S32)} * 4)";
}
