namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for popover popup.</summary>
public static class PopoverPopup
{
    // Padding/width/scrim/motion reuse the shared scales. The radius is a popover-family token (the pickers
    // read it too); the anchor distance and the panel surface, text and shadow are the popover's own.
    /// <summary>CSS custom-property name for the popover-family corner radius.</summary>
    public const string Radius = "--flare-popover-radius";
    /// <summary>CSS custom-property name for the distance between a popover and its anchor.</summary>
    public const string Offset = "--flare-popover-offset";
    /// <summary>CSS custom-property name for the popover panel background.</summary>
    public const string Bg = "--flare-popover-bg";
    /// <summary>CSS custom-property name for the popover panel text color.</summary>
    public const string Color = "--flare-popover-color";
    /// <summary>CSS custom-property name for the popover panel shadow.</summary>
    public const string Shadow = "--flare-popover-shadow";
}
