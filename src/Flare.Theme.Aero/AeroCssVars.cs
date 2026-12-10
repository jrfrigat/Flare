namespace Flare.Theme.Aero;

/// <summary>
/// Aero theme-private CSS custom-property names. These are the theme's OWN tokens (not part of the Flare
/// core contract), so they live here in the theme project - the core stays theme-agnostic. The scoped Aero
/// CSS reads them and <see cref="AeroTokens"/> assigns their values per mode.
/// </summary>
public static class AeroCssVars
{
    /// <summary>The Aero focus-glow color, consumed by the scoped button/input CSS.</summary>
    public const string Glow = "--flare-aero-glow";

    /// <summary>The top highlight that makes a panel read as glass. It is the card's whole shadow, so
    /// the card's hover and pressed elevation tokens name it too and the gloss survives interaction.</summary>
    public const string CardGloss = "--flare-aero-card-gloss";
}
