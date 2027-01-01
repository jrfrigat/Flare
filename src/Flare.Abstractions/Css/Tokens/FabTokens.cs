namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for fab.</summary>
public static class Fab
{
    /// <summary>Padding around the glyph, per size.</summary>
    public static class Padding
    {
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-fab-padding-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-fab-padding-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-fab-padding-lg";
    }

    /// <summary>Corner radius, per size (names match the legacy variables).</summary>
    public static class Radius
    {
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-fab-radius-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-fab-radius-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-fab-radius-lg";
    }

    /// <summary>CSS custom-property name for the gap token.</summary>
    public const string Gap = "--flare-fab-gap";
    /// <summary>CSS custom-property name for the small extended FAB's gap token.</summary>
    public const string GapSm = "--flare-fab-gap-sm";
    /// <summary>CSS custom-property name for the large extended FAB's gap token.</summary>
    public const string GapLg = "--flare-fab-gap-lg";
    /// <summary>CSS custom-property name for the extended FAB's block padding.</summary>
    public const string ExtendedPaddingBlock = "--flare-fab-extended-padding-block";
    /// <summary>CSS custom-property name for the extended FAB's inline padding.</summary>
    public const string ExtendedPaddingInline = "--flare-fab-extended-padding-inline";
    /// <summary>CSS custom-property name for the extended FAB's leading inset.</summary>
    public const string ExtendedLeadingSpace = "--flare-fab-extended-leading-space";
    /// <summary>CSS custom-property name for the extended FAB's trailing inset.</summary>
    public const string ExtendedTrailingSpace = "--flare-fab-extended-trailing-space";
    /// <summary>CSS custom-property name for the small extended FAB's leading inset.</summary>
    public const string ExtendedLeadingSpaceSm = "--flare-fab-extended-leading-space-sm";
    /// <summary>CSS custom-property name for the small extended FAB's trailing inset.</summary>
    public const string ExtendedTrailingSpaceSm = "--flare-fab-extended-trailing-space-sm";
    /// <summary>CSS custom-property name for the large extended FAB's leading inset.</summary>
    public const string ExtendedLeadingSpaceLg = "--flare-fab-extended-leading-space-lg";
    /// <summary>CSS custom-property name for the large extended FAB's trailing inset.</summary>
    public const string ExtendedTrailingSpaceLg = "--flare-fab-extended-trailing-space-lg";
    /// <summary>CSS custom-property name for the large extended FAB's block padding.</summary>
    public const string ExtendedPaddingBlockLg = "--flare-fab-extended-padding-block-lg";
    /// <summary>CSS custom-property name for the large extended FAB's inline padding.</summary>
    public const string ExtendedPaddingInlineLg = "--flare-fab-extended-padding-inline-lg";
    /// <summary>CSS custom-property name for the shadow token.</summary>
    public const string Shadow = "--flare-fab-shadow";
    /// <summary>CSS custom-property name for the hover shadow token.</summary>
    public const string HoverShadow = "--flare-fab-hover-shadow";
    /// <summary>CSS custom-property name for the pressed shadow token.</summary>
    public const string PressedShadow = "--flare-fab-pressed-shadow";

    /// <summary>Label typography of a FAB carrying a label, one set per size step because the
    /// extended FAB ramps its label with the container.</summary>
    public static class Label
    {
        /// <summary>The small step's label typography.</summary>
        public static class Sm
        {
            /// <summary>CSS custom-property name for the sm label family.</summary>
            public const string Font = "--flare-fab-label-sm-font";
            /// <summary>CSS custom-property name for the sm label weight.</summary>
            public const string Weight = "--flare-fab-label-sm-weight";
            /// <summary>CSS custom-property name for the sm label size.</summary>
            public const string Size = "--flare-fab-label-sm-size";
            /// <summary>CSS custom-property name for the sm label line height.</summary>
            public const string Height = "--flare-fab-label-sm-height";
            /// <summary>CSS custom-property name for the sm label letter spacing.</summary>
            public const string Spacing = "--flare-fab-label-sm-spacing";
        }

        /// <summary>The medium (baseline) step's label typography.</summary>
        public static class Md
        {
            /// <summary>CSS custom-property name for the md label family.</summary>
            public const string Font = "--flare-fab-label-md-font";
            /// <summary>CSS custom-property name for the md label weight.</summary>
            public const string Weight = "--flare-fab-label-md-weight";
            /// <summary>CSS custom-property name for the md label size.</summary>
            public const string Size = "--flare-fab-label-md-size";
            /// <summary>CSS custom-property name for the md label line height.</summary>
            public const string Height = "--flare-fab-label-md-height";
            /// <summary>CSS custom-property name for the md label letter spacing.</summary>
            public const string Spacing = "--flare-fab-label-md-spacing";
        }

        /// <summary>The large step's label typography.</summary>
        public static class Lg
        {
            /// <summary>CSS custom-property name for the lg label family.</summary>
            public const string Font = "--flare-fab-label-lg-font";
            /// <summary>CSS custom-property name for the lg label weight.</summary>
            public const string Weight = "--flare-fab-label-lg-weight";
            /// <summary>CSS custom-property name for the lg label size.</summary>
            public const string Size = "--flare-fab-label-lg-size";
            /// <summary>CSS custom-property name for the lg label line height.</summary>
            public const string Height = "--flare-fab-label-lg-height";
            /// <summary>CSS custom-property name for the lg label letter spacing.</summary>
            public const string Spacing = "--flare-fab-label-lg-spacing";
        }
    }

    /// <summary>CSS custom-property name for the anchor offset token.</summary>
    public const string AnchorOffset = "--flare-fab-anchor-offset";
    /// <summary>CSS custom-property name for the distance between the FAB trigger and its menu.</summary>
    public const string MenuOffset = "--flare-fab-menu-offset";

    /// <summary>Fill of a FAB with no Color set.</summary>
    public const string Container = "--flare-fab-container";
    /// <summary>Label and icon colour of a FAB with no Color set.</summary>
    public const string Content = "--flare-fab-content";
    /// <summary>Fill of a surface FAB (the small actions inside a FAB menu) with no Color set.</summary>
    public const string SurfaceContainer = "--flare-fab-surface-container";
    /// <summary>Label and icon colour of a surface FAB with no Color set.</summary>
    public const string SurfaceContent = "--flare-fab-surface-content";

    /// <summary>Glyph size of the FAB's icon, one per size step. The icon grows with the container: a
    /// language that sizes the hero FAB up sizes its glyph up too.</summary>
    public static class IconSize
    {
        /// <summary>CSS custom-property name for the sm FAB icon size.</summary>
        public const string Sm = "--flare-fab-icon-size-sm";
        /// <summary>CSS custom-property name for the md FAB icon size.</summary>
        public const string Md = "--flare-fab-icon-size-md";
        /// <summary>CSS custom-property name for the lg FAB icon size.</summary>
        public const string Lg = "--flare-fab-icon-size-lg";
    }
}
