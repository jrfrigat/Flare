using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;
namespace Flare.Abstractions.Tokens.Components;

/// <summary>Design tokens for otp - component-specific geometry read by otp.css.</summary>
public sealed record OtpTokens
{
    /// <summary>Width of each cell's border; defaults to the shared well rule width.</summary>
    [CssVar(OtpField.BorderWidth)] public string BorderWidth { get; init; } = Var(Css.Tokens.Border.Width);

    /// <summary>Fallback cell height when no shared field size is present; the size grid supplies the height.</summary>
    [CssVar(OtpField.CellHeight)] public required string CellHeight { get; init; }

    /// <summary>Fallback cell width when no shared field size is present; the size grid makes cells square.</summary>
    [CssVar(OtpField.CellWidth)] public required string CellWidth { get; init; }

    /// <summary>Width of the cell focus outline; the shared field focus tokens supply its colour and offset.</summary>
    [CssVar(OtpField.FocusRingWidth)] public required string FocusRingWidth { get; init; }

    /// <summary>Fallback cell font size; the field size grid supplies the step's text size.</summary>
    [CssVar(OtpField.FontSize)] public required string FontSize { get; init; }

    /// <summary>Font Weight.</summary>
    [CssVar(OtpField.FontWeight)] public string FontWeight { get; init; } = Var(Css.Tokens.Typography.TitleMedium.Weight);
}
