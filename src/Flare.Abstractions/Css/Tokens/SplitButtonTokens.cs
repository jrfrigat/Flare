namespace Flare.Css.Tokens;

/// <summary>CSS variable tokens for split button.</summary>
public static class SplitButton
{
    /// <summary>CSS custom-property name for the gap token.</summary>
    public const string Gap = "--flare-split-btn-gap";

    /// <summary>Inline padding of the main button, one value per side and size. The seam side may be
    /// narrower than the outer side.</summary>
    public static class MainPadding
    {
        /// <summary>The outer (inline-start) side of the main button.</summary>
        public static class Start
        {
            /// <summary>CSS custom-property name for the xs inline-start padding.</summary>
            public const string Xs = "--flare-split-btn-main-padding-start-xs";
            /// <summary>CSS custom-property name for the sm inline-start padding.</summary>
            public const string Sm = "--flare-split-btn-main-padding-start-sm";
            /// <summary>CSS custom-property name for the md inline-start padding.</summary>
            public const string Md = "--flare-split-btn-main-padding-start-md";
            /// <summary>CSS custom-property name for the lg inline-start padding.</summary>
            public const string Lg = "--flare-split-btn-main-padding-start-lg";
            /// <summary>CSS custom-property name for the xl inline-start padding.</summary>
            public const string Xl = "--flare-split-btn-main-padding-start-xl";
        }

        /// <summary>The seam (inline-end) side of the main button.</summary>
        public static class End
        {
            /// <summary>CSS custom-property name for the xs inline-end padding.</summary>
            public const string Xs = "--flare-split-btn-main-padding-end-xs";
            /// <summary>CSS custom-property name for the sm inline-end padding.</summary>
            public const string Sm = "--flare-split-btn-main-padding-end-sm";
            /// <summary>CSS custom-property name for the md inline-end padding.</summary>
            public const string Md = "--flare-split-btn-main-padding-end-md";
            /// <summary>CSS custom-property name for the lg inline-end padding.</summary>
            public const string Lg = "--flare-split-btn-main-padding-end-lg";
            /// <summary>CSS custom-property name for the xl inline-end padding.</summary>
            public const string Xl = "--flare-split-btn-main-padding-end-xl";
        }
    }

    /// <summary>Per-corner radii for the main (left) split button across all 5 sizes.</summary>
    public static class MainRadius
    {
        /// <summary>CSS custom-property name for the xs top left token.</summary>
        public const string XsTopLeft = "--flare-split-btn-main-radius-xs-top-left";
        /// <summary>CSS custom-property name for the xs top right token.</summary>
        public const string XsTopRight = "--flare-split-btn-main-radius-xs-top-right";
        /// <summary>CSS custom-property name for the xs bottom right token.</summary>
        public const string XsBottomRight = "--flare-split-btn-main-radius-xs-bottom-right";
        /// <summary>CSS custom-property name for the xs bottom left token.</summary>
        public const string XsBottomLeft = "--flare-split-btn-main-radius-xs-bottom-left";

        /// <summary>CSS custom-property name for the sm top left token.</summary>
        public const string SmTopLeft = "--flare-split-btn-main-radius-sm-top-left";
        /// <summary>CSS custom-property name for the sm top right token.</summary>
        public const string SmTopRight = "--flare-split-btn-main-radius-sm-top-right";
        /// <summary>CSS custom-property name for the sm bottom right token.</summary>
        public const string SmBottomRight = "--flare-split-btn-main-radius-sm-bottom-right";
        /// <summary>CSS custom-property name for the sm bottom left token.</summary>
        public const string SmBottomLeft = "--flare-split-btn-main-radius-sm-bottom-left";

        /// <summary>CSS custom-property name for the md top left token.</summary>
        public const string MdTopLeft = "--flare-split-btn-main-radius-md-top-left";
        /// <summary>CSS custom-property name for the md top right token.</summary>
        public const string MdTopRight = "--flare-split-btn-main-radius-md-top-right";
        /// <summary>CSS custom-property name for the md bottom right token.</summary>
        public const string MdBottomRight = "--flare-split-btn-main-radius-md-bottom-right";
        /// <summary>CSS custom-property name for the md bottom left token.</summary>
        public const string MdBottomLeft = "--flare-split-btn-main-radius-md-bottom-left";

        /// <summary>CSS custom-property name for the lg top left token.</summary>
        public const string LgTopLeft = "--flare-split-btn-main-radius-lg-top-left";
        /// <summary>CSS custom-property name for the lg top right token.</summary>
        public const string LgTopRight = "--flare-split-btn-main-radius-lg-top-right";
        /// <summary>CSS custom-property name for the lg bottom right token.</summary>
        public const string LgBottomRight = "--flare-split-btn-main-radius-lg-bottom-right";
        /// <summary>CSS custom-property name for the lg bottom left token.</summary>
        public const string LgBottomLeft = "--flare-split-btn-main-radius-lg-bottom-left";

        /// <summary>CSS custom-property name for the xl top left token.</summary>
        public const string XlTopLeft = "--flare-split-btn-main-radius-xl-top-left";
        /// <summary>CSS custom-property name for the xl top right token.</summary>
        public const string XlTopRight = "--flare-split-btn-main-radius-xl-top-right";
        /// <summary>CSS custom-property name for the xl bottom right token.</summary>
        public const string XlBottomRight = "--flare-split-btn-main-radius-xl-bottom-right";
        /// <summary>CSS custom-property name for the xl bottom left token.</summary>
        public const string XlBottomLeft = "--flare-split-btn-main-radius-xl-bottom-left";
    }

    /// <summary>Per-corner radii for the trigger (right) split button across all 5 sizes.</summary>
    public static class TriggerRadius
    {
        /// <summary>CSS custom-property name for the xs top left token.</summary>
        public const string XsTopLeft = "--flare-split-btn-trigger-radius-xs-top-left";
        /// <summary>CSS custom-property name for the xs top right token.</summary>
        public const string XsTopRight = "--flare-split-btn-trigger-radius-xs-top-right";
        /// <summary>CSS custom-property name for the xs bottom right token.</summary>
        public const string XsBottomRight = "--flare-split-btn-trigger-radius-xs-bottom-right";
        /// <summary>CSS custom-property name for the xs bottom left token.</summary>
        public const string XsBottomLeft = "--flare-split-btn-trigger-radius-xs-bottom-left";

        /// <summary>CSS custom-property name for the sm top left token.</summary>
        public const string SmTopLeft = "--flare-split-btn-trigger-radius-sm-top-left";
        /// <summary>CSS custom-property name for the sm top right token.</summary>
        public const string SmTopRight = "--flare-split-btn-trigger-radius-sm-top-right";
        /// <summary>CSS custom-property name for the sm bottom right token.</summary>
        public const string SmBottomRight = "--flare-split-btn-trigger-radius-sm-bottom-right";
        /// <summary>CSS custom-property name for the sm bottom left token.</summary>
        public const string SmBottomLeft = "--flare-split-btn-trigger-radius-sm-bottom-left";

        /// <summary>CSS custom-property name for the md top left token.</summary>
        public const string MdTopLeft = "--flare-split-btn-trigger-radius-md-top-left";
        /// <summary>CSS custom-property name for the md top right token.</summary>
        public const string MdTopRight = "--flare-split-btn-trigger-radius-md-top-right";
        /// <summary>CSS custom-property name for the md bottom right token.</summary>
        public const string MdBottomRight = "--flare-split-btn-trigger-radius-md-bottom-right";
        /// <summary>CSS custom-property name for the md bottom left token.</summary>
        public const string MdBottomLeft = "--flare-split-btn-trigger-radius-md-bottom-left";

        /// <summary>CSS custom-property name for the lg top left token.</summary>
        public const string LgTopLeft = "--flare-split-btn-trigger-radius-lg-top-left";
        /// <summary>CSS custom-property name for the lg top right token.</summary>
        public const string LgTopRight = "--flare-split-btn-trigger-radius-lg-top-right";
        /// <summary>CSS custom-property name for the lg bottom right token.</summary>
        public const string LgBottomRight = "--flare-split-btn-trigger-radius-lg-bottom-right";
        /// <summary>CSS custom-property name for the lg bottom left token.</summary>
        public const string LgBottomLeft = "--flare-split-btn-trigger-radius-lg-bottom-left";

        /// <summary>CSS custom-property name for the xl top left token.</summary>
        public const string XlTopLeft = "--flare-split-btn-trigger-radius-xl-top-left";
        /// <summary>CSS custom-property name for the xl top right token.</summary>
        public const string XlTopRight = "--flare-split-btn-trigger-radius-xl-top-right";
        /// <summary>CSS custom-property name for the xl bottom right token.</summary>
        public const string XlBottomRight = "--flare-split-btn-trigger-radius-xl-bottom-right";
        /// <summary>CSS custom-property name for the xl bottom left token.</summary>
        public const string XlBottomLeft = "--flare-split-btn-trigger-radius-xl-bottom-left";
    }

    /// <summary>Trigger width across the 5 sizes.</summary>
    public static class TriggerWidth
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-split-btn-trigger-width-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-split-btn-trigger-width-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-split-btn-trigger-width-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-split-btn-trigger-width-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-split-btn-trigger-width-xl";
    }

    /// <summary>Arrow icon size across the 5 sizes.</summary>
    public static class CaretSize
    {
        /// <summary>CSS custom-property name for the xs token.</summary>
        public const string Xs = "--flare-split-btn-caret-size-xs";
        /// <summary>CSS custom-property name for the sm token.</summary>
        public const string Sm = "--flare-split-btn-caret-size-sm";
        /// <summary>CSS custom-property name for the md token.</summary>
        public const string Md = "--flare-split-btn-caret-size-md";
        /// <summary>CSS custom-property name for the lg token.</summary>
        public const string Lg = "--flare-split-btn-caret-size-lg";
        /// <summary>CSS custom-property name for the xl token.</summary>
        public const string Xl = "--flare-split-btn-caret-size-xl";
    }
}
