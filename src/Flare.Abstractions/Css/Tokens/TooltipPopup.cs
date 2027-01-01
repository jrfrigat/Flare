namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for tooltip popup.</summary>
public static class TooltipPopup
{
    // Radius/font/motion reuse the shared shape/typescale/motion scales; surface, text, shadow and padding
    // are tokens per bubble kind, because each design language picks its own.
    /// <summary>CSS custom-property name for the rich-tooltip max width.</summary>
    public const string MaxWidth = "--flare-tooltip-max-width";
    /// <summary>CSS custom-property name for the tooltip's distance from its anchor.</summary>
    public const string Offset = "--flare-tooltip-offset";
    /// <summary>CSS custom-property name for the plain tooltip background.</summary>
    public const string Bg = "--flare-tooltip-bg";
    /// <summary>CSS custom-property name for the plain tooltip text color.</summary>
    public const string Color = "--flare-tooltip-color";
    /// <summary>CSS custom-property name for the plain tooltip padding.</summary>
    public const string Padding = "--flare-tooltip-padding";
    /// <summary>CSS custom-property name for the plain tooltip shadow.</summary>
    public const string Shadow = "--flare-tooltip-shadow";
    /// <summary>CSS custom-property name for the rich tooltip background.</summary>
    public const string RichBg = "--flare-tooltip-rich-bg";
    /// <summary>CSS custom-property name for the rich tooltip text color.</summary>
    public const string RichColor = "--flare-tooltip-rich-color";
    /// <summary>CSS custom-property name for the rich tooltip shadow.</summary>
    public const string RichShadow = "--flare-tooltip-rich-shadow";
    /// <summary>CSS custom-property name for the rich tooltip padding.</summary>
    public const string RichPadding = "--flare-tooltip-rich-padding";
}
