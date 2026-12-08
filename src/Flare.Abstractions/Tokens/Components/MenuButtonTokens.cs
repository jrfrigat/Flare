using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Abstractions.Tokens.Components;

/// <summary>Per-theme geometry for <c>FlareMenuButton</c>.</summary>
public sealed record MenuButtonTokens
{
    /// <summary>Chevron size at the xs size. Defaults to the button icon size of the same step, so a
    /// theme that says nothing draws the chevron like any other icon in its buttons; a theme whose
    /// menu chevron has its own size (often the split-button caret size) overrides it.</summary>
    [CssVar(MenuButton.CaretSize.Xs)] public string CaretSizeXs { get; init; } = Var(Css.Tokens.Button.IconSize.Xs);
    /// <summary>Chevron size at the sm size. Defaults to the button icon size of the same step.</summary>
    [CssVar(MenuButton.CaretSize.Sm)] public string CaretSizeSm { get; init; } = Var(Css.Tokens.Button.IconSize.Sm);
    /// <summary>Chevron size at the md size. Defaults to the button icon size of the same step.</summary>
    [CssVar(MenuButton.CaretSize.Md)] public string CaretSizeMd { get; init; } = Var(Css.Tokens.Button.IconSize.Md);
    /// <summary>Chevron size at the lg size. Defaults to the button icon size of the same step.</summary>
    [CssVar(MenuButton.CaretSize.Lg)] public string CaretSizeLg { get; init; } = Var(Css.Tokens.Button.IconSize.Lg);
    /// <summary>Chevron size at the xl size. Defaults to the button icon size of the same step.</summary>
    [CssVar(MenuButton.CaretSize.Xl)] public string CaretSizeXl { get; init; } = Var(Css.Tokens.Button.IconSize.Xl);
}
