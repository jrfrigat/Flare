namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for progress field.</summary>
public static class ProgressField
{
    // Colors and buffer-color reuse shared scales. Component geometry and the timing of the stable
    // Linear/Circular structures live here; theme-specific renderers own their additional tokens.

    /// <summary>CSS custom-property names for the linear track/indicator height, one per size step. The
    /// theme emits all five on <c>:root</c> and the component's size class reads the matching one, so the
    /// ramp lives in the theme instead of being hardcoded in the component CSS. <c>FlareMeter</c> reads the
    /// same tokens, so a meter and a progress bar of the same size share one track geometry.</summary>
    public static class LinearHeight
    {
        /// <summary>CSS custom-property name for the xs linear height token.</summary>
        public const string Xs = "--flare-progress-linear-height-xs";
        /// <summary>CSS custom-property name for the sm linear height token.</summary>
        public const string Sm = "--flare-progress-linear-height-sm";
        /// <summary>CSS custom-property name for the md linear height token.</summary>
        public const string Md = "--flare-progress-linear-height-md";
        /// <summary>CSS custom-property name for the lg linear height token.</summary>
        public const string Lg = "--flare-progress-linear-height-lg";
        /// <summary>CSS custom-property name for the xl linear height token.</summary>
        public const string Xl = "--flare-progress-linear-height-xl";
    }

    /// <summary>Type size of the content an indicator centres on itself, one per size step. The
    /// smallest and largest indicators cannot carry the same label, so the ramp is the theme's rather
    /// than the caller's: a percentage dropped into the smallest one still has to fit it.</summary>
    public static class ContentSize
    {
        /// <summary>CSS custom-property name for the xs centred-content type size.</summary>
        public const string Xs = "--flare-progress-content-size-xs";
        /// <summary>CSS custom-property name for the sm centred-content type size.</summary>
        public const string Sm = "--flare-progress-content-size-sm";
        /// <summary>CSS custom-property name for the md centred-content type size.</summary>
        public const string Md = "--flare-progress-content-size-md";
        /// <summary>CSS custom-property name for the lg centred-content type size.</summary>
        public const string Lg = "--flare-progress-content-size-lg";
        /// <summary>CSS custom-property name for the xl centred-content type size.</summary>
        public const string Xl = "--flare-progress-content-size-xl";
    }

    /// <summary>CSS custom-property name for the colour of content centred on an indicator.</summary>
    public const string ContentColor = "--flare-progress-content-color";
    /// <summary>CSS custom-property name for the color of the remaining (unfilled) track, linear and circular.</summary>
    public const string TrackColor = "--flare-progress-track-color";
    /// <summary>CSS custom-property name for the linear track corner radius.</summary>
    public const string TrackRadius = "--flare-progress-track-radius";
    /// <summary>CSS custom-property name for the gap between indicator and remaining track.</summary>
    public const string Gap = "--flare-progress-gap";
    /// <summary>CSS custom-property name for one linear indeterminate animation cycle.</summary>
    public const string LinearIndeterminateDuration = "--flare-progress-linear-indeterminate-duration";
    /// <summary>CSS custom-property name for the easing of linear indeterminate segment ends.</summary>
    public const string LinearIndeterminateEasing = "--flare-progress-linear-indeterminate-easing";
    /// <summary>CSS custom-property name for the trailing stop-indicator size.</summary>
    public const string StopSize = "--flare-progress-stop-size";
    /// <summary>CSS custom-property name for the trailing stop-indicator inset.</summary>
    public const string StopInset = "--flare-progress-stop-inset";
    /// <summary>CSS custom-property name for the trailing stop-indicator color.</summary>
    public const string StopColor = "--flare-progress-stop-color";
    /// <summary>CSS custom-property name for the buffer track opacity.</summary>
    public const string BufferOpacity = "--flare-progress-buffer-opacity";
    /// <summary>CSS custom-property names for the circular variant diameter, one per size step.</summary>
    public static class CircularSize
    {
        /// <summary>CSS custom-property name for the xs circular diameter token.</summary>
        public const string Xs = "--flare-progress-circular-size-xs";
        /// <summary>CSS custom-property name for the sm circular diameter token.</summary>
        public const string Sm = "--flare-progress-circular-size-sm";
        /// <summary>CSS custom-property name for the md circular diameter token.</summary>
        public const string Md = "--flare-progress-circular-size-md";
        /// <summary>CSS custom-property name for the lg circular diameter token.</summary>
        public const string Lg = "--flare-progress-circular-size-lg";
        /// <summary>CSS custom-property name for the xl circular diameter token.</summary>
        public const string Xl = "--flare-progress-circular-size-xl";
    }

    /// <summary>CSS custom-property names for the circular indicator stroke width, one per size step. It
    /// ramps separately from the diameter because a stroke that scaled with the circle would read as a
    /// different weight at each step.</summary>
    public static class CircularWidth
    {
        /// <summary>CSS custom-property name for the xs circular stroke width token.</summary>
        public const string Xs = "--flare-progress-circular-width-xs";
        /// <summary>CSS custom-property name for the sm circular stroke width token.</summary>
        public const string Sm = "--flare-progress-circular-width-sm";
        /// <summary>CSS custom-property name for the md circular stroke width token.</summary>
        public const string Md = "--flare-progress-circular-width-md";
        /// <summary>CSS custom-property name for the lg circular stroke width token.</summary>
        public const string Lg = "--flare-progress-circular-width-lg";
        /// <summary>CSS custom-property name for the xl circular stroke width token.</summary>
        public const string Xl = "--flare-progress-circular-width-xl";
    }
    /// <summary>CSS custom-property name for the circular indicator line cap.</summary>
    public const string CircularCap = "--flare-progress-circular-cap";
    /// <summary>CSS custom-property name for the circular indicator/track gap.</summary>
    public const string CircularGap = "--flare-progress-circular-gap";
    /// <summary>CSS custom-property name for one circular indeterminate rotation.</summary>
    public const string CircularIndeterminateRotationDuration = "--flare-progress-circular-indeterminate-rotation-duration";
    /// <summary>CSS custom-property name for one circular indeterminate grow and shrink cycle.</summary>
    public const string CircularIndeterminateProgressDuration = "--flare-progress-circular-indeterminate-progress-duration";
}
