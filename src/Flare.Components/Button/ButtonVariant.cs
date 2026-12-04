namespace Flare.Components;

/// <summary>Visual style of a FlareButton.</summary>
public enum ButtonVariant
{
    /// <summary>The theme's ordinary button. Each theme decides whether that is filled, outlined or neutral;
    /// a plain <see cref="FlareButton"/> uses this variant.</summary>
    Default,
    /// <summary>Filled.</summary>
    Filled,
    /// <summary>Outlined.</summary>
    Outlined,
    /// <summary>Text.</summary>
    Text,
    /// <summary>Elevated.</summary>
    Elevated,
    /// <summary>Tonal.</summary>
    Tonal,
}
