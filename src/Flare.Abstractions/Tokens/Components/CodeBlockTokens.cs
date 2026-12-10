using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for the code block.</summary>
public sealed record CodeBlockTokens
{
    /// <summary>
    /// Tallest the suggestion popup grows before its list scrolls. Defaults to the select dropdown's cap,
    /// so every anchored option list in a theme follows one height; a theme whose code suggestions need
    /// a different height overrides it, and <c>FlareCodeBlock.MaxHeight</c> overrides it for one instance.
    /// </summary>
    [CssVar(CodeBlock.SuggestionsMaxHeight)]
    public string SuggestionsMaxHeight { get; init; } = Var(Css.Tokens.InputField.DropdownMaxHeight);
}
