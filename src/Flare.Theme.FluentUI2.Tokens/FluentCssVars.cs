namespace Flare.Theme.FluentUI2.Tokens;

/// <summary>
/// Fluent UI 2 theme-private CSS custom-property names. These are the theme's OWN tokens (not part of the
/// Flare core contract), so they live in the theme project - the core stays theme-agnostic. The scoped
/// Fluent CSS reads them and <see cref="FluentUI2Tokens"/> assigns their values per mode.
/// </summary>
public static class FluentCssVars
{
    /// <summary>Thin control stroke width.</summary>
    public const string StrokeWidthThin = "--flare-fluent-stroke-width-thin";
    /// <summary>Thick control stroke width.</summary>
    public const string StrokeWidthThick = "--flare-fluent-stroke-width-thick";
    /// <summary>Focus-stroke width.</summary>
    public const string FocusStrokeWidth = "--flare-fluent-focus-stroke-width";
    /// <summary>Inner focus-stroke color.</summary>
    public const string FocusStrokeColor = "--flare-fluent-focus-stroke-color";
    /// <summary>Outer focus-stroke color.</summary>
    public const string FocusStrokeOuter = "--flare-fluent-focus-stroke-outer";
    /// <summary>Flat disabled background (colorNeutralBackgroundDisabled).</summary>
    public const string DisabledBg = "--flare-fluent-disabled-bg";
    /// <summary>Flat disabled foreground (colorNeutralForegroundDisabled).</summary>
    public const string DisabledFg = "--flare-fluent-disabled-fg";
    /// <summary>Flat disabled stroke (colorNeutralStrokeDisabled).</summary>
    public const string DisabledBorder = "--flare-fluent-disabled-border";
    /// <summary>Subtle hover fill (colorSubtleBackgroundHover).</summary>
    public const string SubtleHover = "--flare-fluent-subtle-hover";
    /// <summary>Subtle pressed fill (colorSubtleBackgroundPressed).</summary>
    public const string SubtlePressed = "--flare-fluent-subtle-pressed";
    /// <summary>Neutral stroke on hover (colorNeutralStroke1Hover).</summary>
    public const string StrokeHover = "--flare-fluent-stroke-hover";
    /// <summary>Accessible bottom stroke on hover (colorNeutralStrokeAccessibleHover).</summary>
    public const string StrokeAccessibleHover = "--flare-fluent-stroke-accessible-hover";
    /// <summary>Selected list row fill (colorNeutralBackground1Selected).</summary>
    public const string SelectedBg = "--flare-fluent-selected-bg";
    /// <summary>Selected list row foreground (colorNeutralForeground1Selected).</summary>
    public const string SelectedFg = "--flare-fluent-selected-fg";
    /// <summary>Neutral stroke on press (colorNeutralStroke1Pressed).</summary>
    public const string StrokePressed = "--flare-fluent-stroke-pressed";
    /// <summary>Resting neutral stroke (colorNeutralStroke1).</summary>
    public const string Stroke = "--flare-fluent-stroke";
    /// <summary>Quieter neutral stroke used by dividers (colorNeutralStroke2).</summary>
    public const string Stroke2 = "--flare-fluent-stroke2";
    /// <summary>Filled card container (colorNeutralBackground1).</summary>
    public const string CardBg = "--flare-fluent-card-bg";
    /// <summary>Filled-alternative card container (colorNeutralBackground2).</summary>
    public const string CardAltBg = "--flare-fluent-card-alt-bg";
    /// <summary>Card hover wash that reproduces colorNeutralBackground1Hover over the card.</summary>
    public const string CardHoverLayer = "--flare-fluent-card-hover-layer";
    /// <summary>Card pressed wash that reproduces colorNeutralBackground1Pressed over the card.</summary>
    public const string CardPressedLayer = "--flare-fluent-card-pressed-layer";

    /// <summary>Resting tab label and icon color (colorNeutralForeground2).</summary>
    public const string TabFg = "--flare-fluent-tab-fg";
    /// <summary>Carousel arrow glyph color (colorNeutralForeground2).</summary>
    public const string CarouselArrowFg = "--flare-fluent-carousel-arrow-fg";
    /// <summary>Hovered and pressed tab label and icon color (colorNeutralForeground2Hover/Pressed).</summary>
    public const string TabFgHover = "--flare-fluent-tab-fg-hover";
    /// <summary>Selected tab label color (colorNeutralForeground1).</summary>
    public const string TabSelectedFg = "--flare-fluent-tab-selected-fg";
    /// <summary>App bar container (colorNeutralBackground1).</summary>
    public const string AppBarBg = "--flare-fluent-appbar-bg";
    /// <summary>Neutral background1, the dialog and toast surface (colorNeutralBackground1).</summary>
    public const string NeutralBg1 = "--flare-fluent-neutral-bg1";
    /// <summary>Overlay backdrop opacity (colorBackgroundOverlay).</summary>
    public const string OverlayOpacity = "--flare-fluent-overlay-opacity";

    /// <summary>MessageBar info fill (colorNeutralBackground3).</summary>
    public const string MessageBarInfoBg = "--flare-fluent-messagebar-info-bg";
    /// <summary>MessageBar info frame (colorNeutralStroke1).</summary>
    public const string MessageBarInfoBorder = "--flare-fluent-messagebar-info-border";
    /// <summary>MessageBar info icon (colorNeutralForeground3).</summary>
    public const string MessageBarInfoIcon = "--flare-fluent-messagebar-info-icon";
    /// <summary>MessageBar error fill (colorStatusDangerBackground1).</summary>
    public const string MessageBarErrorBg = "--flare-fluent-messagebar-error-bg";
    /// <summary>MessageBar error frame (colorStatusDangerBorder1).</summary>
    public const string MessageBarErrorBorder = "--flare-fluent-messagebar-error-border";
    /// <summary>MessageBar error icon (colorStatusDangerForeground1).</summary>
    public const string MessageBarErrorIcon = "--flare-fluent-messagebar-error-icon";
    /// <summary>MessageBar warning fill (colorStatusWarningBackground1).</summary>
    public const string MessageBarWarningBg = "--flare-fluent-messagebar-warning-bg";
    /// <summary>MessageBar warning frame (colorStatusWarningBorder1).</summary>
    public const string MessageBarWarningBorder = "--flare-fluent-messagebar-warning-border";
    /// <summary>MessageBar warning icon (colorStatusWarningForeground3).</summary>
    public const string MessageBarWarningIcon = "--flare-fluent-messagebar-warning-icon";
    /// <summary>MessageBar success fill (colorStatusSuccessBackground1).</summary>
    public const string MessageBarSuccessBg = "--flare-fluent-messagebar-success-bg";
    /// <summary>MessageBar success frame (colorStatusSuccessBorder1).</summary>
    public const string MessageBarSuccessBorder = "--flare-fluent-messagebar-success-border";
    /// <summary>MessageBar success icon (colorStatusSuccessForeground1).</summary>
    public const string MessageBarSuccessIcon = "--flare-fluent-messagebar-success-icon";
    /// <summary>Fluent shadow4, used by the tab focus indicator.</summary>
    public const string Shadow4 = "--flare-fluent-shadow-4";
}
