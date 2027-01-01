namespace Flare.Css.Tokens;



/// <summary>CSS variable tokens for button.</summary>
public static class Button
{
    /// <summary>CSS custom-property name for the loading opacity token.</summary>
    public const string LoadingOpacity = "--flare-btn-loading-opacity";
    /// <summary>CSS custom-property name for the loading spinner stroke width.</summary>
    public const string SpinnerWidth = "--flare-btn-spinner-width";
    /// <summary>Fallback container corner radius for buttons that do not set a per-size radius.</summary>
    public const string ContainerRadius = "--flare-btn-radius";
    /// <summary>Minimum inline size of a labelled standalone button; icon-only and composite controls ignore it.</summary>
    public const string MinWidth = "--flare-btn-min-width";

    /// <summary>Per-size overrides of <see cref="MinWidth"/>, for a language whose redline minimum grows
    /// with the button (Fluent: 64px small, 96px medium and large). Each defaults to
    /// <see cref="MinWidth"/>, so a theme that names one value keeps it at every size.</summary>
    public static class MinWidthBySize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-min-width-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-min-width-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-min-width-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-min-width-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-min-width-xl";
    }
    /// <summary>Negative inline offset used by edge alignment, per size.</summary>
    public static class EdgeOffset
    {
        /// <summary>CSS custom-property name for the xs edge offset.</summary>
        public const string Xs = "--flare-btn-edge-offset-xs";
        /// <summary>CSS custom-property name for the sm edge offset.</summary>
        public const string Sm = "--flare-btn-edge-offset-sm";
        /// <summary>CSS custom-property name for the md edge offset.</summary>
        public const string Md = "--flare-btn-edge-offset-md";
        /// <summary>CSS custom-property name for the lg edge offset.</summary>
        public const string Lg = "--flare-btn-edge-offset-lg";
        /// <summary>CSS custom-property name for the xl edge offset.</summary>
        public const string Xl = "--flare-btn-edge-offset-xl";
    }
    /// <summary>Inline padding of a text button, per size. Separate from <see cref="PaddingInline"/>
    /// because a text button has no container to balance, so a language usually sets it tighter.</summary>
    public static class TextPaddingInline
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-text-padding-inline-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-text-padding-inline-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-text-padding-inline-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-text-padding-inline-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-text-padding-inline-xl";
    }
    /// <summary>Per-corner button radii, addressable by size and side.</summary>
    public static class Radius
    {
        /// <summary>CSS custom-property name for the xs top left token.</summary>
        public const string XsTopLeft = "--flare-btn-radius-xs-top-left";
        /// <summary>CSS custom-property name for the xs top right token.</summary>
        public const string XsTopRight = "--flare-btn-radius-xs-top-right";
        /// <summary>CSS custom-property name for the xs bottom right token.</summary>
        public const string XsBottomRight = "--flare-btn-radius-xs-bottom-right";
        /// <summary>CSS custom-property name for the xs bottom left token.</summary>
        public const string XsBottomLeft = "--flare-btn-radius-xs-bottom-left";

        /// <summary>CSS custom-property name for the sm top left token.</summary>
        public const string SmTopLeft = "--flare-btn-radius-sm-top-left";
        /// <summary>CSS custom-property name for the sm top right token.</summary>
        public const string SmTopRight = "--flare-btn-radius-sm-top-right";
        /// <summary>CSS custom-property name for the sm bottom right token.</summary>
        public const string SmBottomRight = "--flare-btn-radius-sm-bottom-right";
        /// <summary>CSS custom-property name for the sm bottom left token.</summary>
        public const string SmBottomLeft = "--flare-btn-radius-sm-bottom-left";

        /// <summary>CSS custom-property name for the md top left token.</summary>
        public const string MdTopLeft = "--flare-btn-radius-md-top-left";
        /// <summary>CSS custom-property name for the md top right token.</summary>
        public const string MdTopRight = "--flare-btn-radius-md-top-right";
        /// <summary>CSS custom-property name for the md bottom right token.</summary>
        public const string MdBottomRight = "--flare-btn-radius-md-bottom-right";
        /// <summary>CSS custom-property name for the md bottom left token.</summary>
        public const string MdBottomLeft = "--flare-btn-radius-md-bottom-left";

        /// <summary>CSS custom-property name for the lg top left token.</summary>
        public const string LgTopLeft = "--flare-btn-radius-lg-top-left";
        /// <summary>CSS custom-property name for the lg top right token.</summary>
        public const string LgTopRight = "--flare-btn-radius-lg-top-right";
        /// <summary>CSS custom-property name for the lg bottom right token.</summary>
        public const string LgBottomRight = "--flare-btn-radius-lg-bottom-right";
        /// <summary>CSS custom-property name for the lg bottom left token.</summary>
        public const string LgBottomLeft = "--flare-btn-radius-lg-bottom-left";

        /// <summary>CSS custom-property name for the xl top left token.</summary>
        public const string XlTopLeft = "--flare-btn-radius-xl-top-left";
        /// <summary>CSS custom-property name for the xl top right token.</summary>
        public const string XlTopRight = "--flare-btn-radius-xl-top-right";
        /// <summary>CSS custom-property name for the xl bottom right token.</summary>
        public const string XlBottomRight = "--flare-btn-radius-xl-bottom-right";
        /// <summary>CSS custom-property name for the xl bottom left token.</summary>
        public const string XlBottomLeft = "--flare-btn-radius-xl-bottom-left";
    }

    /// <summary>Gap between the icon and label inside a button, per size.</summary>
    public static class Gap
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-gap-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-gap-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-gap-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-gap-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-gap-xl";
    }

    /// <summary>Button container heights, per size.</summary>
    public static class Height
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-height-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-height-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-height-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-height-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-height-xl";
    }

    /// <summary>CSS variable tokens for padding inline.</summary>
    public static class PaddingInline
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-padding-inline-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-padding-inline-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-padding-inline-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-padding-inline-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-padding-inline-xl";
    }

    /// <summary>Button icon size, per size.</summary>
    public static class IconSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-size-xl";
    }

    /// <summary>Glyph size of an icon-only button, per size. A separate ramp from <see cref="IconSize"/>
    /// because a design language may draw a lone glyph larger than one beside a label in a button of the
    /// same height.</summary>
    public static class IconOnlyIconSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-only-icon-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-only-icon-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-only-icon-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-only-icon-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-only-icon-size-xl";
    }

    /// <summary>Side of an icon-only button, per size. Separate from the labelled heights because a design
    /// language may give a lone icon a larger (or smaller) square than a labelled button of the same size.</summary>
    public static class IconOnlySize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-only-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-only-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-only-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-only-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-only-size-xl";
    }

    /// <summary>Space on each side of the glyph in the NARROW icon-only width, per size. The default
    /// square centres the glyph; a narrow button trades width for a tighter content box, as the
    /// Expressive icon-button size table does with its narrow leading space.</summary>
    public static class IconOnlyNarrowSpace
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-only-narrow-space-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-only-narrow-space-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-only-narrow-space-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-only-narrow-space-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-only-narrow-space-xl";
    }

    /// <summary>Space on each side of the glyph in the WIDE icon-only width, per size.</summary>
    public static class IconOnlyWideSpace
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-only-wide-space-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-only-wide-space-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-only-wide-space-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-only-wide-space-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-only-wide-space-xl";
    }

    /// <summary>Corner radius of the explicit square shape, per size. A language whose square is a
    /// rounded square - Expressive - ramps this; the default points at the sharp shape none token, so
    /// every other theme keeps the square corners it had.</summary>
    public static class SquareRadius
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-square-radius-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-square-radius-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-square-radius-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-square-radius-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-square-radius-xl";
    }

    /// <summary>Corner radius of an icon-only button, per size. Separate from the labelled radii because a
    /// design language may round a lone icon differently from a button with a label of the same size.</summary>
    public static class IconOnlyRadius
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-icon-only-radius-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-icon-only-radius-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-icon-only-radius-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-icon-only-radius-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-icon-only-radius-xl";
    }

    /// <summary>CSS custom-property name for how far a leading or trailing icon is pulled toward the
    /// button edge on its side, so the icon side of a labelled button carries less inline space than the
    /// label side.</summary>
    public const string IconInset = "--flare-btn-icon-inset";
    /// <summary>CSS custom-property name for the icon inset of the Text variant, which has its own
    /// padding ladder and so its own balance between the icon side and the label side.</summary>
    public const string TextIconInset = "--flare-btn-text-icon-inset";
    /// <summary>CSS custom-property name for the icon and label colour of an Outlined button that has
    /// no Color of its own.</summary>
    public const string OutlinedColor = "--flare-btn-outlined-color";
    /// <summary>CSS custom-property name for the outline colour of an Outlined button that has no Color
    /// of its own.</summary>
    public const string OutlinedBorderColor = "--flare-btn-outlined-border-color";
    /// <summary>CSS custom-property name for the outline colour of an Outlined button that has no Color
    /// of its own while a pointer hovers it. Defaults to the resting outline.</summary>
    public const string OutlinedHoverBorderColor = "--flare-btn-outlined-hover-border-color";
    /// <summary>CSS custom-property name for the outline colour of an Outlined button that has no Color
    /// of its own while it is pressed. Defaults to the resting outline.</summary>
    public const string OutlinedPressedBorderColor = "--flare-btn-outlined-pressed-border-color";

    // Variant paint. The component picks which role each variant uses; these tokens let a theme retarget
    // the default without touching the role palette, and a Color on the button still wins over them.

    /// <summary>Fill of a Filled button with no Color set.</summary>
    public const string FilledContainer = "--flare-btn-filled-container";
    /// <summary>Label and icon colour of a Filled button with no Color set.</summary>
    public const string FilledContent = "--flare-btn-filled-content";
    /// <summary>Fill of the theme's ordinary button (the Default variant) with no Color set.</summary>
    public const string DefaultContainer = "--flare-btn-default-container";
    /// <summary>Label and icon colour of the ordinary button with no Color set.</summary>
    public const string DefaultContent = "--flare-btn-default-content";
    /// <summary>Border colour of the ordinary button with no Color set.</summary>
    public const string DefaultBorderColor = "--flare-btn-default-border-color";
    /// <summary>Border colour of the ordinary button with no Color set while a pointer hovers it.
    /// Defaults to the resting border.</summary>
    public const string DefaultHoverBorderColor = "--flare-btn-default-hover-border-color";
    /// <summary>Border colour of the ordinary button with no Color set while it is pressed. Defaults to
    /// the resting border.</summary>
    public const string DefaultPressedBorderColor = "--flare-btn-default-pressed-border-color";
    /// <summary>Shadow the ordinary button lifts to on hover.</summary>
    public const string DefaultHoverShadow = "--flare-btn-default-hover-shadow";
    /// <summary>Label and icon colour of a Text button with no Color set.</summary>
    public const string TextContent = "--flare-btn-text-content";
    /// <summary>Fill of a Tonal button with no Color set.</summary>
    public const string TonalContainer = "--flare-btn-tonal-container";
    /// <summary>Label and icon colour of a Tonal button with no Color set.</summary>
    public const string TonalContent = "--flare-btn-tonal-content";
    /// <summary>Fill of an Elevated button with no Color set.</summary>
    public const string ElevatedContainer = "--flare-btn-elevated-container";
    /// <summary>Label and icon colour of an Elevated button with no Color set.</summary>
    public const string ElevatedContent = "--flare-btn-elevated-content";

    /// <summary>Width of the container's border, per size. Reserved on every button whatever its variant
    /// so switching variant never shifts layout, and painted only by the ones that draw an outline.</summary>
    public static class OutlineWidth
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-outline-width-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-outline-width-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-outline-width-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-outline-width-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-outline-width-xl";
    }

    /// <summary>Corner radius a SELECTED button takes, per size. Selection is a shape change as much as a
    /// colour change, and the two directions are not the same value, which is why this is a family of its
    /// own rather than a reuse of the rest radii.</summary>
    public static class SelectedRadius
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-btn-selected-radius-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-btn-selected-radius-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-btn-selected-radius-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-btn-selected-radius-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-btn-selected-radius-xl";
    }

    /// <summary>CSS custom-property name for the corner radius a selected button takes when its rest
    /// shape is the explicit square. One value rather than a ramp: a language that opens a square out
    /// on selection opens it to a capsule, which is arithmetic on the segment's own height.</summary>
    public const string SelectedRadiusSquare = "--flare-btn-selected-radius-square";
    /// <summary>CSS custom-property name for the selected container background token, used by any variant
    /// that does not name its own.</summary>
    public const string SelectedBg = "--flare-btn-selected-bg";
    /// <summary>CSS custom-property name for the selected foreground token.</summary>
    public const string SelectedColor = "--flare-btn-selected-color";

    /// <summary>Per-variant paint for a toggle button, which Material states as a table of its own: "the
    /// default and toggle buttons use different colors". A selected button of each variant lands somewhere
    /// the variant does not otherwise go, and one variant - filled - also differs from its own default
    /// while UNselected, which is why that pair exists here too.</summary>
    public static class Toggle
    {
        /// <summary>CSS custom-property name for the selected elevated container.</summary>
        public const string ElevatedSelectedBg = "--flare-btn-elevated-selected-bg";        /// <summary>CSS custom-property name for the selected elevated icon and label.</summary>
        public const string ElevatedSelectedColor = "--flare-btn-elevated-selected-color";
        /// <summary>CSS custom-property name for the selected filled container.</summary>
        public const string FilledSelectedBg = "--flare-btn-filled-selected-bg";
        /// <summary>CSS custom-property name for the selected filled icon and label.</summary>
        public const string FilledSelectedColor = "--flare-btn-filled-selected-color";
        /// <summary>CSS custom-property name for the selected tonal container.</summary>
        public const string TonalSelectedBg = "--flare-btn-tonal-selected-bg";
        /// <summary>CSS custom-property name for the selected tonal icon and label.</summary>
        public const string TonalSelectedColor = "--flare-btn-tonal-selected-color";
        /// <summary>CSS custom-property name for the selected outlined container.</summary>
        public const string OutlinedSelectedBg = "--flare-btn-outlined-selected-bg";
        /// <summary>CSS custom-property name for the selected outlined icon and label.</summary>
        public const string OutlinedSelectedColor = "--flare-btn-outlined-selected-color";
        /// <summary>CSS custom-property name for the selected standard (text) button's icon and label.</summary>
        public const string TextSelectedColor = "--flare-btn-text-selected-color";
        /// <summary>CSS custom-property name for the UNselected filled toggle container - the one place a
        /// toggle differs from its variant's default before anything is selected.</summary>
        public const string FilledUnselectedBg = "--flare-btn-filled-unselected-bg";
        /// <summary>CSS custom-property name for the unselected filled toggle icon and label.</summary>
        public const string FilledUnselectedColor = "--flare-btn-filled-unselected-color";
        /// <summary>CSS custom-property name for the UNselected tonal toggle container.</summary>
        public const string TonalUnselectedBg = "--flare-btn-tonal-unselected-bg";
        /// <summary>CSS custom-property name for the unselected tonal toggle icon and label.</summary>
        public const string TonalUnselectedColor = "--flare-btn-tonal-unselected-color";
    }

    /// <summary>
    /// Label typography, one nested class per button size. Spelled out rather than built from a
    /// prefix plus a size: a name assembled at runtime is one <c>Flare.CssAudit</c> cannot match
    /// against the stylesheet, so nothing could tell whether all twenty-five exist.
    /// </summary>
    public static class Label
    {
        /// <summary>Label typography tokens for the xs button size.</summary>
        public static class Xs
        {
            /// <summary>CSS custom-property name for the font-family of the xs button label.</summary>
            public const string Font = "--flare-btn-label-xs-font";
            /// <summary>CSS custom-property name for the font-weight of the xs button label.</summary>
            public const string Weight = "--flare-btn-label-xs-weight";
            /// <summary>CSS custom-property name for the font-size of the xs button label.</summary>
            public const string Size = "--flare-btn-label-xs-size";
            /// <summary>CSS custom-property name for the line-height of the xs button label.</summary>
            public const string Height = "--flare-btn-label-xs-height";
            /// <summary>CSS custom-property name for the letter-spacing of the xs button label.</summary>
            public const string Spacing = "--flare-btn-label-xs-spacing";
        }
        /// <summary>Label typography tokens for the sm button size.</summary>
        public static class Sm
        {
            /// <summary>CSS custom-property name for the font-family of the sm button label.</summary>
            public const string Font = "--flare-btn-label-sm-font";
            /// <summary>CSS custom-property name for the font-weight of the sm button label.</summary>
            public const string Weight = "--flare-btn-label-sm-weight";
            /// <summary>CSS custom-property name for the font-size of the sm button label.</summary>
            public const string Size = "--flare-btn-label-sm-size";
            /// <summary>CSS custom-property name for the line-height of the sm button label.</summary>
            public const string Height = "--flare-btn-label-sm-height";
            /// <summary>CSS custom-property name for the letter-spacing of the sm button label.</summary>
            public const string Spacing = "--flare-btn-label-sm-spacing";
        }
        /// <summary>Label typography tokens for the md button size.</summary>
        public static class Md
        {
            /// <summary>CSS custom-property name for the font-family of the md button label.</summary>
            public const string Font = "--flare-btn-label-md-font";
            /// <summary>CSS custom-property name for the font-weight of the md button label.</summary>
            public const string Weight = "--flare-btn-label-md-weight";
            /// <summary>CSS custom-property name for the font-size of the md button label.</summary>
            public const string Size = "--flare-btn-label-md-size";
            /// <summary>CSS custom-property name for the line-height of the md button label.</summary>
            public const string Height = "--flare-btn-label-md-height";
            /// <summary>CSS custom-property name for the letter-spacing of the md button label.</summary>
            public const string Spacing = "--flare-btn-label-md-spacing";
        }
        /// <summary>Label typography tokens for the lg button size.</summary>
        public static class Lg
        {
            /// <summary>CSS custom-property name for the font-family of the lg button label.</summary>
            public const string Font = "--flare-btn-label-lg-font";
            /// <summary>CSS custom-property name for the font-weight of the lg button label.</summary>
            public const string Weight = "--flare-btn-label-lg-weight";
            /// <summary>CSS custom-property name for the font-size of the lg button label.</summary>
            public const string Size = "--flare-btn-label-lg-size";
            /// <summary>CSS custom-property name for the line-height of the lg button label.</summary>
            public const string Height = "--flare-btn-label-lg-height";
            /// <summary>CSS custom-property name for the letter-spacing of the lg button label.</summary>
            public const string Spacing = "--flare-btn-label-lg-spacing";
        }
        /// <summary>Label typography tokens for the xl button size.</summary>
        public static class Xl
        {
            /// <summary>CSS custom-property name for the font-family of the xl button label.</summary>
            public const string Font = "--flare-btn-label-xl-font";
            /// <summary>CSS custom-property name for the font-weight of the xl button label.</summary>
            public const string Weight = "--flare-btn-label-xl-weight";
            /// <summary>CSS custom-property name for the font-size of the xl button label.</summary>
            public const string Size = "--flare-btn-label-xl-size";
            /// <summary>CSS custom-property name for the line-height of the xl button label.</summary>
            public const string Height = "--flare-btn-label-xl-height";
            /// <summary>CSS custom-property name for the letter-spacing of the xl button label.</summary>
            public const string Spacing = "--flare-btn-label-xl-spacing";
        }
    }

    /// <summary>CSS custom-property name for the focus outline token.</summary>
    public const string FocusOutline = "--flare-btn-focus-outline";
    /// <summary>CSS custom-property name for the focus outline offset token.</summary>
    public const string FocusOutlineOffset = "--flare-btn-focus-outline-offset";
    /// <summary>CSS custom-property name for the focus shadow token.</summary>
    public const string FocusShadow = "--flare-btn-focus-shadow";
    /// <summary>CSS custom-property name for the filled hover shadow token.</summary>
    public const string FilledHoverShadow = "--flare-btn-filled-hover-shadow";
    /// <summary>CSS custom-property name for the disabled opacity token.</summary>
    public const string DisabledOpacity = "--flare-btn-disabled-opacity";
    /// <summary>CSS custom-property name for how far a disabled button repaints toward its disabled colours.</summary>
    public const string DisabledRepaint = "--flare-btn-disabled-repaint";
    /// <summary>CSS custom-property name for the disabled container colour.</summary>
    public const string DisabledContainer = "--flare-btn-disabled-container";
    /// <summary>CSS custom-property name for the disabled label and icon colour.</summary>
    public const string DisabledContent = "--flare-btn-disabled-content";
    /// <summary>CSS custom-property name for the disabled outline colour.</summary>
    public const string DisabledStroke = "--flare-btn-disabled-stroke";
}
