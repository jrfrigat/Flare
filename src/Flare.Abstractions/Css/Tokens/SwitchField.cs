namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for switch field.</summary>
public static class SwitchField
{
    // Track radius, transition, disabled/pressed-layer and the sm/lg size variants are gone: switch.css
    // reuses the shared shape/motion/state scales and its own size classes. What remains is the per-state
    // geometry and colors the CSS reads.
    /// <summary>Per-size track width.</summary>
    public static class TrackWidth
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-track-width-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-track-width-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-track-width-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-track-width-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-track-width-xl";
    }
    /// <summary>Per-size track height.</summary>
    public static class TrackHeight
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-track-height-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-track-height-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-track-height-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-track-height-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-track-height-xl";
    }
    /// <summary>CSS custom-property name for the track background when off.</summary>
    public const string TrackOffBg = "--flare-switch-track-off-bg";
    /// <summary>CSS custom-property name for the track background when on.</summary>
    public const string TrackOnBg = "--flare-switch-track-on-bg";
    /// <summary>CSS custom-property name for the track border (shorthand) when off.</summary>
    public const string TrackBorder = "--flare-switch-track-border";
    /// <summary>CSS custom-property name for the track border color on hover.</summary>
    public const string TrackHoverBorderColor = "--flare-switch-track-hover-border-color";
    /// <summary>Per-size thumb diameter when off.</summary>
    public static class ThumbOffSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-off-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-off-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-off-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-off-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-off-size-xl";
    }
    /// <summary>Per-size thumb diameter when on.</summary>
    public static class ThumbOnSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-on-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-on-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-on-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-on-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-on-size-xl";
    }
    /// <summary>Per-size thumb diameter when pressed and off.</summary>
    public static class ThumbPressedOffSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-pressed-off-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-pressed-off-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-pressed-off-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-pressed-off-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-pressed-off-size-xl";
    }
    /// <summary>Per-size thumb diameter when pressed and on.</summary>
    public static class ThumbPressedOnSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-pressed-on-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-pressed-on-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-pressed-on-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-pressed-on-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-pressed-on-size-xl";
    }
    /// <summary>Per-size thumb inline position when off.</summary>
    public static class ThumbOffLeft
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-off-left-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-off-left-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-off-left-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-off-left-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-off-left-xl";
    }
    /// <summary>Per-size thumb inline position when on.</summary>
    public static class ThumbOnLeft
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-switch-thumb-on-left-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-switch-thumb-on-left-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-switch-thumb-on-left-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-switch-thumb-on-left-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-switch-thumb-on-left-xl";
    }
    /// <summary>CSS custom-property name for the thumb color when off.</summary>
    public const string ThumbOffColor = "--flare-switch-thumb-off-color";
    /// <summary>CSS custom-property name for the thumb color when on.</summary>
    public const string ThumbOnColor = "--flare-switch-thumb-on-color";
    /// <summary>CSS custom-property name for the thumb color in the off state layer.</summary>
    public const string ThumbStateOffColor = "--flare-switch-thumb-state-off-color";
    /// <summary>CSS custom-property name for the thumb color in the on state layer.</summary>
    public const string ThumbStateOnColor = "--flare-switch-thumb-state-on-color";
    /// <summary>CSS custom-property name for the thumb icon size.</summary>
    public const string IconSize = "--flare-switch-icon-size";
    /// <summary>CSS custom-property name for the thumb icon color when off.</summary>
    public const string IconOffColor = "--flare-switch-icon-off-color";
    /// <summary>CSS custom-property name for the thumb icon color when on.</summary>
    public const string IconOnColor = "--flare-switch-icon-on-color";
    /// <summary>CSS custom-property name for the focus outline (shorthand).</summary>
    public const string FocusOutline = "--flare-switch-focus-outline";
    /// <summary>CSS custom-property name for the focus outline offset.</summary>
    public const string FocusOutlineOffset = "--flare-switch-focus-outline-offset";
    /// <summary>CSS custom-property name for the focus shadow.</summary>
    public const string FocusShadow = "--flare-switch-focus-shadow";
    /// <summary>CSS custom-property name for the off-state focus layer around the handle.</summary>
    public const string FocusShadowOff = "--flare-switch-focus-shadow-off";
    /// <summary>CSS custom-property name for the on-state focus layer around the handle.</summary>
    public const string FocusShadowOn = "--flare-switch-focus-shadow-on";
    /// <summary>CSS custom-property name for the track background on off-hover.</summary>
    public const string TrackHoverOffBg = "--flare-switch-track-hover-off-bg";
    /// <summary>CSS custom-property name for the track background on on-hover.</summary>
    public const string TrackHoverOnBg = "--flare-switch-track-hover-on-bg";
    /// <summary>CSS custom-property name for the off-state hover state-layer shadow.</summary>
    public const string HoverShadowOff = "--flare-switch-hover-shadow-off";
    /// <summary>CSS custom-property name for the on-state hover state-layer shadow.</summary>
    public const string HoverShadowOn = "--flare-switch-hover-shadow-on";
    /// <summary>CSS custom-property name for the disabled track background.</summary>
    public const string DisabledTrackBg = "--flare-switch-disabled-track-bg";
    /// <summary>CSS custom-property name for the disabled track border color.</summary>
    public const string DisabledTrackBorder = "--flare-switch-disabled-track-border";
    /// <summary>CSS custom-property name for the disabled thumb (handle) background.</summary>
    public const string DisabledHandleBg = "--flare-switch-disabled-handle-bg";
}
