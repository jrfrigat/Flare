namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for tabs.</summary>
public static class Tabs
{
    /// <summary>CSS custom-property name for the active weight token.</summary>
    public const string ActiveWeight = "--flare-tabs-active-weight";
    /// <summary>CSS custom-property name for the close opacity token.</summary>
    public const string CloseOpacity = "--flare-tabs-close-opacity";
    /// <summary>CSS custom-property name for the label font token.</summary>
    public const string LabelFont = "--flare-tabs-label-font";
    /// <summary>CSS custom-property name for the label size token.</summary>
    public const string LabelSize = "--flare-tabs-label-size";
    /// <summary>CSS custom-property name for the tab label letter-spacing token.</summary>
    public const string LabelSpacing = "--flare-tabs-label-spacing";
    /// <summary>CSS custom-property name for the label weight token.</summary>
    public const string LabelWeight = "--flare-tabs-label-weight";
    /// <summary>CSS custom-property name for the gap between a tab's icon and its label.</summary>
    public const string LabelGap = "--flare-tabs-label-gap";
    /// <summary>CSS custom-property name for the scroll shadow opacity token.</summary>
    public const string ScrollShadowOpacity = "--flare-tabs-scroll-shadow-opacity";

    /// <summary>CSS custom-property name for the scroll shadow's inline reach.</summary>
    public const string ScrollShadowOffset = "--flare-tabs-scroll-shadow-offset";

    /// <summary>CSS custom-property name for the scroll shadow's blur radius.</summary>
    public const string ScrollShadowBlur = "--flare-tabs-scroll-shadow-blur";
    /// <summary>CSS custom-property name for the indicator thickness token.</summary>
    public const string IndicatorThickness = "--flare-tabs-indicator-thickness";
    /// <summary>CSS custom-property name for the active-tab label and icon color token.</summary>
    public const string ActiveColor = "--flare-tabs-active-color";
    /// <summary>CSS custom-property name for the active-indicator color token.</summary>
    public const string IndicatorColor = "--flare-tabs-indicator-color";
    /// <summary>CSS custom-property name for the <c>TextIndicator</c> hover line color.</summary>
    public const string HoverIndicatorColor = "--flare-tabs-hover-indicator-color";
    /// <summary>CSS custom-property name for the secondary-variant indicator thickness token.</summary>
    public const string SecondaryIndicatorThickness = "--flare-tabs-secondary-indicator-thickness";
    /// <summary>CSS custom-property name for the secondary-variant active label color token.</summary>
    public const string SecondaryActiveColor = "--flare-tabs-secondary-active-color";
    /// <summary>CSS custom-property name for the inactive color token.</summary>
    public const string InactiveColor = "--flare-tabs-inactive-color";
    /// <summary>CSS custom-property name for the label color of an inactive tab under the pointer.</summary>
    public const string InactiveHoverColor = "--flare-tabs-inactive-hover-color";
    /// <summary>CSS custom-property name for the divider color token.</summary>
    public const string DividerColor = "--flare-tabs-divider-color";

    // Default (non-variant) tab surface and shape.
    /// <summary>CSS custom-property name for the corner radius of a default tab.</summary>
    public const string TabRadius = "--flare-tabs-tab-radius";
    /// <summary>CSS custom-property name for the background of the active default tab.</summary>
    public const string ActiveBg = "--flare-tabs-active-bg";

    // Variant surfaces (Tonal / Filled / Outlined), per FlareTabs.Variant.
    /// <summary>CSS custom-property name for the selected bg token.</summary>
    public const string SelectedBg = "--flare-tabs-selected-bg";
    /// <summary>CSS custom-property name for the selected fg token.</summary>
    public const string SelectedFg = "--flare-tabs-selected-fg";
    /// <summary>CSS custom-property name for the filled bg token.</summary>
    public const string FilledBg = "--flare-tabs-filled-bg";
    /// <summary>CSS custom-property name for the filled fg token.</summary>
    public const string FilledFg = "--flare-tabs-filled-fg";
    /// <summary>CSS custom-property name for the track bg token.</summary>
    public const string TrackBg = "--flare-tabs-track-bg";
    /// <summary>CSS custom-property name for the pill radius token.</summary>
    public const string PillRadius = "--flare-tabs-pill-radius";
    /// <summary>CSS custom-property name for the disabled tab opacity token.</summary>
    public const string TabDisabledOpacity = "--flare-tabs-tab-disabled-opacity";
    /// <summary>CSS custom-property name for the disabled scroll-button opacity token.</summary>
    public const string ScrollDisabledOpacity = "--flare-tabs-scroll-disabled-opacity";
    /// <summary>CSS custom-property name for the tab height token.</summary>
    public const string TabHeight = "--flare-tabs-tab-height";
    /// <summary>CSS custom-property name for the tab minimum width token.</summary>
    public const string TabMinWidth = "--flare-tabs-tab-min-width";
    /// <summary>CSS custom-property name for the tab inline padding token.</summary>
    public const string TabPaddingInline = "--flare-tabs-tab-padding-inline";
    /// <summary>CSS custom-property name for the tab block padding token.</summary>
    public const string TabPaddingBlock = "--flare-tabs-tab-padding-block";
    /// <summary>CSS custom-property name for the block padding of a vertical tab.</summary>
    public const string VerticalTabPaddingBlock = "--flare-tabs-tab-vertical-padding-block";
    /// <summary>CSS custom-property name for the block padding between the panels and the tab bar at Top/Bottom placement.</summary>
    public const string PanelPaddingBlock = "--flare-tabs-panel-padding-block";
    /// <summary>CSS custom-property name for the glyph size of a tab's leading icon.</summary>
    public const string IconSize = "--flare-tabs-icon-size";
    /// <summary>CSS custom-property name for the scroll-arrow glyph size.</summary>
    public const string ScrollIconSize = "--flare-tabs-scroll-icon-size";
    /// <summary>CSS custom-property name for the close button's size.</summary>
    public const string CloseSize = "--flare-tabs-close-size";
    /// <summary>CSS custom-property name for the close glyph's size.</summary>
    public const string CloseIconSize = "--flare-tabs-close-icon-size";
    /// <summary>CSS custom-property name for the badge's minimum size.</summary>
    public const string BadgeSize = "--flare-tabs-badge-size";
    /// <summary>CSS custom-property name for the primary indicator's inset from the tab edges.</summary>
    public const string PrimaryIndicatorInset = "--flare-tabs-primary-indicator-inset";
    /// <summary>CSS custom-property name for the plane behind an outlined tab strip.</summary>
    public const string OutlinedStripBg = "--flare-tabs-outlined-strip-bg";
    /// <summary>CSS custom-property name for the top-corner radius of outlined tabs and their strip.</summary>
    public const string OutlinedTabRadius = "--flare-tabs-outlined-tab-radius";
    /// <summary>CSS custom-property name for the border color of an outlined tab.</summary>
    public const string OutlinedBorderColor = "--flare-tabs-outlined-border-color";
    /// <summary>CSS custom-property name for the fill of the active outlined tab.</summary>
    public const string OutlinedActiveBg = "--flare-tabs-outlined-active-bg";
    /// <summary>CSS custom-property name for the accent line inside the active outlined tab.</summary>
    public const string OutlinedIndicatorColor = "--flare-tabs-outlined-indicator-color";
}
