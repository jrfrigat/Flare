using Flare.Css;
using static Flare.Css.Tokens.Vars;
using Names = Flare.Css.Tokens.QrCode.Vars;

namespace Flare.Components.QrCode;

/// <summary>Optional QrCode design overrides. Defaults follow the base theme; map with CssVarMap.FlattenTokens.</summary>
public sealed record QrCodeTokens
{
    /// <summary>Design override for <c>--flare-qrcode-fallback-font-size</c>.</summary>
    [CssVar(Names.FallbackFontSize)] public string FallbackFontSize { get; init; } = Var(Css.Tokens.Spacing.S6);
    /// <summary>Design override for <c>--flare-qrcode-icon-radius</c>.</summary>
    [CssVar(Names.IconRadius)] public string IconRadius { get; init; } = Var(Css.Tokens.Spacing.S3);
}
