using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for <c>FlareDivider</c>: the indents of its inset variants. The line itself
/// takes its thickness and colour from the theme's border and outline roles.</summary>
public sealed record DividerTokens
{
    /// <summary>Indent from the leading edge of an inset divider, and from the leading edge of a
    /// middle-inset one. The theme states its own inset; by default it follows the spacing scale.</summary>
    [CssVar(DividerField.InsetStart)] public string InsetStart { get; init; } = Var(Css.Tokens.Spacing.S8);

    /// <summary>Indent from the trailing edge of a middle-inset divider. The plain inset variant stays
    /// flush with the trailing edge and does not read it.</summary>
    [CssVar(DividerField.InsetEnd)] public string InsetEnd { get; init; } = Var(Css.Tokens.Spacing.S8);
}
