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

/// <summary>CSS variable tokens for data grid field.</summary>
public static class DataGridField
{
    // DataGrid color/bg are NOT tokenized here: the grid reuses the shared color roles and
    // --flare-state-* directly, and cell/header typography and padding are the shared --flare-table-*
    // tokens read by both FlareTable and FlareDataGrid. Only grid-specific geometry - icon sizes,
    // row heights, divider/handle widths, overlay percentages - are tokens.
    /// <summary>CSS custom-property name for the sort-direction icon size.</summary>
    public const string SortIconSize = "--flare-datagrid-sort-icon-size";
    /// <summary>CSS custom-property name for the multi-sort priority badge size.</summary>
    public const string SortPrioritySize = "--flare-datagrid-sort-priority-size";
    /// <summary>CSS custom-property name for the filter-icon size.</summary>
    public const string FilterIconSize = "--flare-datagrid-filter-icon-size";
    /// <summary>CSS custom-property name for the boolean-cell icon size.</summary>
    public const string BoolIconSize = "--flare-datagrid-bool-icon-size";
    /// <summary>CSS custom-property name for the toolbar-button icon size.</summary>
    public const string BtnIconSize = "--flare-datagrid-btn-icon-size";
    /// <summary>CSS custom-property name for the close-icon size.</summary>
    public const string CloseIconSize = "--flare-datagrid-close-icon-size";
    /// <summary>CSS custom-property name for the group/tree chevron size.</summary>
    public const string ChevronSize = "--flare-datagrid-chevron-size";
    /// <summary>CSS custom-property name for the detail-row toggle icon size.</summary>
    public const string DetailIconSize = "--flare-datagrid-detail-icon-size";
    /// <summary>CSS custom-property name for the tree-toggle icon size.</summary>
    public const string TreeToggleSize = "--flare-datagrid-tree-toggle-size";
    /// <summary>CSS custom-property name for the corner radius of the grid's scroll container.</summary>
    public const string WrapperRadius = "--flare-datagrid-wrapper-radius";
    /// <summary>CSS custom-property name for the minimum height of a data row.</summary>
    public const string RowHeight = "--flare-datagrid-row-height";
    /// <summary>CSS custom-property name for the minimum height of the header row.</summary>
    public const string HeaderHeight = "--flare-datagrid-header-height";
    /// <summary>CSS custom-property name for the minimum height of a dense data row.</summary>
    public const string RowHeightDense = "--flare-datagrid-row-height-dense";
    /// <summary>CSS custom-property name for the minimum height of the dense header row.</summary>
    public const string HeaderHeightDense = "--flare-datagrid-header-height-dense";
    /// <summary>CSS custom-property name for the composite-column label size.</summary>
    public const string CompositeLabelSize = "--flare-datagrid-composite-label-size";
    /// <summary>CSS custom-property name for the column resize-handle width.</summary>
    public const string ResizeHandleWidth = "--flare-datagrid-resize-handle-width";
    /// <summary>CSS custom-property name for the record (card) divider width.</summary>
    public const string RecordDividerWidth = "--flare-datagrid-record-divider-width";
    /// <summary>CSS custom-property name for the aggregate-row divider width.</summary>
    public const string AggregateDividerWidth = "--flare-datagrid-aggregate-divider-width";
    /// <summary>CSS custom-property name for the filter-group rail width.</summary>
    public const string FilterGroupRail = "--flare-datagrid-filter-group-rail";
    /// <summary>CSS custom-property name for the active-cell focus outline.</summary>
    public const string ActiveCellOutline = "--flare-datagrid-active-cell-outline";
    /// <summary>CSS custom-property name for the column-picker minimum width.</summary>
    public const string ColumnPickerMinWidth = "--flare-datagrid-column-picker-min-width";
    /// <summary>CSS custom-property name for the tallest the filter menu's value list grows before it scrolls.</summary>
    public const string FilterMenuListMaxHeight = "--flare-datagrid-filter-menu-list-max-height";
    /// <summary>CSS custom-property name for the tallest the column picker grows before it scrolls.</summary>
    public const string ColumnPickerMaxHeight = "--flare-datagrid-column-picker-max-height";
    /// <summary>CSS custom-property name for the tallest the filter builder tree grows before it scrolls.</summary>
    public const string FilterBuilderMaxHeight = "--flare-datagrid-filter-builder-max-height";
    /// <summary>CSS custom-property name for the cell-range selection paint.</summary>
    public const string RangeLayer = "--flare-datagrid-range-layer";
    /// <summary>CSS custom-property name for the row-being-edited tint percentage.</summary>
    public const string RowEditingPct = "--flare-datagrid-row-editing-pct";

    /// <summary>Fill of the group-count chip.</summary>
    public const string GroupCountBg = "--flare-datagrid-group-count-bg";
    /// <summary>Text colour of the group-count chip.</summary>
    public const string GroupCountColor = "--flare-datagrid-group-count-color";
    /// <summary>Fill of the filter-builder condition counter.</summary>
    public const string FilterCountBg = "--flare-datagrid-filter-count-bg";
    /// <summary>Text colour of the filter-builder condition counter.</summary>
    public const string FilterCountColor = "--flare-datagrid-filter-count-color";
    /// <summary>Fill of the AND/OR connector chip.</summary>
    public const string ConnectorBg = "--flare-datagrid-connector-bg";
    /// <summary>Text colour of the AND/OR connector chip.</summary>
    public const string ConnectorColor = "--flare-datagrid-connector-color";
    /// <summary>Border colour of the AND/OR connector chip.</summary>
    public const string ConnectorBorder = "--flare-datagrid-connector-border";
    /// <summary>Accent rail of a filter-builder group.</summary>
    public const string FilterGroupRailColor = "--flare-datagrid-filter-group-rail-color";
    /// <summary>Paint of the row currently being edited (a full background value).</summary>
    public const string EditingBg = "--flare-datagrid-editing-bg";
    /// <summary>CSS custom-property name for the loading-veil opacity percentage.</summary>
    public const string LoadingVeilPct = "--flare-datagrid-loading-veil-pct";
    /// <summary>CSS custom-property name for the loading content dim opacity.</summary>
    public const string LoadingDim = "--flare-datagrid-loading-dim";
}

/// <summary>CSS variable tokens for card field.</summary>
public static class CardField
{
    /// <summary>CSS custom-property name for the elevated bg token.</summary>
    public const string ElevatedBg = "--flare-card-elevated-bg";
    /// <summary>CSS custom-property name for the filled bg token.</summary>
    public const string FilledBg = "--flare-card-filled-bg";
    /// <summary>CSS custom-property name for the filled border token.</summary>
    public const string FilledBorder = "--flare-card-filled-border";
    /// <summary>CSS custom-property name for the outlined bg token.</summary>
    public const string OutlinedBg = "--flare-card-outlined-bg";
    /// <summary>CSS custom-property name for the outlined border token.</summary>
    public const string OutlinedBorder = "--flare-card-outlined-border";
    /// <summary>CSS custom-property name for the tonal bg token.</summary>
    public const string TonalBg = "--flare-card-tonal-bg";
    /// <summary>CSS custom-property name for the tonal color token.</summary>
    public const string TonalColor = "--flare-card-tonal-color";
    /// <summary>CSS custom-property name for the text color token.</summary>
    public const string TextColor = "--flare-card-text-color";
    /// <summary>CSS custom-property name for the radius token.</summary>
    public const string Radius = "--flare-card-radius";
    /// <summary>CSS custom-property name for the small-size radius token.</summary>
    public const string RadiusSm = "--flare-card-radius-sm";
    /// <summary>CSS custom-property name for the large-size radius token.</summary>
    public const string RadiusLg = "--flare-card-radius-lg";
    /// <summary>CSS custom-property name for the elevation token.</summary>
    public const string Elevation = "--flare-card-elevation";
    /// <summary>CSS custom-property name for the elevation hover token.</summary>
    public const string ElevationHover = "--flare-card-elevation-hover";
    /// <summary>CSS custom-property name for the filled card elevation token.</summary>
    public const string FilledElevation = "--flare-card-filled-elevation";
    /// <summary>CSS custom-property name for the outlined card elevation token.</summary>
    public const string OutlinedElevation = "--flare-card-outlined-elevation";
    /// <summary>CSS custom-property name for the outlined card's pressed elevation token.</summary>
    public const string OutlinedPressedElevation = "--flare-card-outlined-pressed-elevation";
    /// <summary>CSS custom-property name for the outlined card's hover border token.</summary>
    public const string OutlinedBorderHover = "--flare-card-outlined-border-hover";
    /// <summary>CSS custom-property name for the outlined card's pressed border token.</summary>
    public const string OutlinedBorderPressed = "--flare-card-outlined-border-pressed";
    /// <summary>CSS custom-property name for the tonal card elevation token.</summary>
    public const string TonalElevation = "--flare-card-tonal-elevation";
    /// <summary>CSS custom-property name for the elevated card's pressed elevation token.</summary>
    public const string PressedElevation = "--flare-card-pressed-elevation";
    /// <summary>CSS custom-property name for the filled card's pressed elevation token.</summary>
    public const string FilledPressedElevation = "--flare-card-filled-pressed-elevation";
    /// <summary>CSS custom-property name for the tonal card's pressed elevation token.</summary>
    public const string TonalPressedElevation = "--flare-card-tonal-pressed-elevation";
    /// <summary>CSS custom-property name for the text card elevation token.</summary>
    public const string TextElevation = "--flare-card-text-elevation";
    /// <summary>CSS custom-property name for the filled card hover elevation token.</summary>
    public const string FilledElevationHover = "--flare-card-filled-elevation-hover";
    /// <summary>CSS custom-property name for the outlined card hover elevation token.</summary>
    public const string OutlinedElevationHover = "--flare-card-outlined-elevation-hover";
    /// <summary>CSS custom-property name for the tonal card hover elevation token.</summary>
    public const string TonalElevationHover = "--flare-card-tonal-elevation-hover";
    /// <summary>CSS custom-property name for the interactive card focus ring token.</summary>
    public const string FocusRing = "--flare-card-focus-ring";
    /// <summary>CSS custom-property name for the selected border token.</summary>
    public const string SelectedBorder = "--flare-card-selected-border";
    /// <summary>CSS custom-property name for the selected bg token.</summary>
    public const string SelectedBg = "--flare-card-selected-bg";
    /// <summary>CSS custom-property name for the state layer token.</summary>
    public const string StateLayer = "--flare-card-state-layer";
    /// <summary>CSS custom-property name for the pressed state layer token.</summary>
    public const string PressedStateLayer = "--flare-card-pressed-state-layer";
    /// <summary>CSS custom-property name for the padding top token.</summary>
    public const string PaddingTop = "--flare-card-padding-top";
    /// <summary>CSS custom-property name for the padding right token.</summary>
    public const string PaddingRight = "--flare-card-padding-right";
    /// <summary>CSS custom-property name for the padding bottom token.</summary>
    public const string PaddingBottom = "--flare-card-padding-bottom";
    /// <summary>CSS custom-property name for the padding left token.</summary>
    public const string PaddingLeft = "--flare-card-padding-left";
    /// <summary>CSS custom-property name for the content padding token.</summary>
    public const string ContentPadding = "--flare-card-content-padding";
    /// <summary>CSS custom-property name for the header padding token.</summary>
    public const string HeaderPadding = "--flare-card-header-padding";
    /// <summary>CSS custom-property name for the footer padding token.</summary>
    public const string FooterPadding = "--flare-card-footer-padding";
    /// <summary>CSS custom-property name for the actions padding token.</summary>
    public const string ActionsPadding = "--flare-card-actions-padding";
    /// <summary>CSS custom-property name for the actions gap token.</summary>
    public const string ActionsGap = "--flare-card-actions-gap";
    /// <summary>CSS custom-property name for the media radius token.</summary>
    public const string MediaRadius = "--flare-card-media-radius";
    /// <summary>CSS custom-property name for the title color token.</summary>
    public const string TitleColor = "--flare-card-title-color";
    /// <summary>CSS custom-property name for the title font family token.</summary>
    public const string TitleFontFamily = "--flare-card-title-font-family";
    /// <summary>CSS custom-property name for the title font size token.</summary>
    public const string TitleFontSize = "--flare-card-title-font-size";
    /// <summary>CSS custom-property name for the subtitle color token.</summary>
    public const string SubtitleColor = "--flare-card-subtitle-color";
    /// <summary>CSS custom-property name for the subtitle font family token.</summary>
    public const string SubtitleFontFamily = "--flare-card-subtitle-font-family";
    /// <summary>CSS custom-property name for the subtitle font size token.</summary>
    public const string SubtitleFontSize = "--flare-card-subtitle-font-size";
    /// <summary>CSS custom-property name for the transition duration token.</summary>
    public const string TransitionDuration = "--flare-card-transition-duration";
    /// <summary>CSS custom-property name for the transition easing token.</summary>
    public const string TransitionEasing = "--flare-card-transition-easing";
}

/// <summary>
/// CSS variable tokens for the avatar and its GROUP (overlapping stack + overflow badge). The color and
/// the shape still come from the shared systems - the color role / tonal <c>--fc-*</c> model and
/// <c>--flare-shape-*</c>; the diameter and the text size are the component's own scale, so they are
/// tokens the theme sets.
/// </summary>
public static class AvatarField
{
    /// <summary>CSS custom-property name for the group overlap spacing (negative inline margin).</summary>
    public const string GroupSpacing = "--flare-avatar-group-spacing";
    /// <summary>CSS custom-property name for the group overlap ring width.</summary>
    public const string GroupBorderWidth = "--flare-avatar-group-border-width";
    /// <summary>CSS custom-property name for the group overlap ring color.</summary>
    public const string GroupBorderColor = "--flare-avatar-group-border-color";
    /// <summary>CSS custom-property name for the overflow badge background.</summary>
    public const string OverflowBg = "--flare-avatar-overflow-bg";
    /// <summary>CSS custom-property name for the overflow badge text color.</summary>
    public const string OverflowColor = "--flare-avatar-overflow-color";
    /// <summary>CSS custom-property name for the extra-small avatar diameter.</summary>
    public const string SizeXs = "--flare-avatar-size-xs";
    /// <summary>CSS custom-property name for the small avatar diameter.</summary>
    public const string SizeSm = "--flare-avatar-size-sm";
    /// <summary>CSS custom-property name for the medium avatar diameter.</summary>
    public const string SizeMd = "--flare-avatar-size-md";
    /// <summary>CSS custom-property name for the large avatar diameter.</summary>
    public const string SizeLg = "--flare-avatar-size-lg";
    /// <summary>CSS custom-property name for the extra-large avatar diameter.</summary>
    public const string SizeXl = "--flare-avatar-size-xl";
    /// <summary>CSS custom-property name for the extra-small avatar text size.</summary>
    public const string FontXs = "--flare-avatar-font-xs";
    /// <summary>CSS custom-property name for the small avatar text size.</summary>
    public const string FontSm = "--flare-avatar-font-sm";
    /// <summary>CSS custom-property name for the medium avatar text size.</summary>
    public const string FontMd = "--flare-avatar-font-md";
    /// <summary>CSS custom-property name for the large avatar text size.</summary>
    public const string FontLg = "--flare-avatar-font-lg";
    /// <summary>CSS custom-property name for the extra-large avatar text size.</summary>
    public const string FontXl = "--flare-avatar-font-xl";
}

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

/// <summary>CSS variable tokens for navigation (drawer/rail nav items and the active indicator).</summary>
public static class NavField
{
    /// <summary>CSS custom-property name for the active weight token.</summary>
    public const string ActiveWeight = "--flare-nav-active-weight";
    /// <summary>CSS custom-property name for the badge weight token.</summary>
    public const string BadgeWeight = "--flare-nav-badge-weight";
    /// <summary>CSS custom-property name for the rail label line height token.</summary>
    public const string RailLabelLineHeight = "--flare-nav-rail-label-line-height";
    /// <summary>CSS custom-property name for the nav item hover/focus radius token.</summary>
    public const string ItemRadius = "--flare-nav-item-radius";
    /// <summary>CSS custom-property name for the active-indicator radius token.</summary>
    public const string IndicatorRadius = "--flare-nav-indicator-radius";
    /// <summary>CSS custom-property name for the active-indicator background token.</summary>
    public const string ActiveIndicator = "--flare-nav-active-indicator";
    /// <summary>CSS custom-property name for the text and icon colour of the active item - the other
    /// half of <see cref="ActiveIndicator"/>, which is the background it is read against.</summary>
    public const string ActiveColor = "--flare-nav-active-color";
    /// <summary>CSS custom-property name for the resting text and icon colour of a nav item.</summary>
    public const string ItemColor = "--flare-nav-item-color";
    /// <summary>CSS custom-property name for the text and icon colour of a hovered nav item.</summary>
    public const string ItemHoverColor = "--flare-nav-item-hover-color";
    /// <summary>CSS custom-property name for the colour of a nav group's header.</summary>
    public const string GroupColor = "--flare-nav-group-color";
    /// <summary>CSS custom-property name for the colour of the supplementary caption pinned in a nav
    /// menu's header or footer.</summary>
    public const string MetaColor = "--flare-nav-meta-color";
    /// <summary>CSS custom-property name for the active item left-bar token (an optional left accent bar).</summary>
    public const string ActiveLeftBar = "--flare-nav-active-left-bar";
    /// <summary>CSS custom-property name for the disabled nav-link opacity token.</summary>
    public const string LinkDisabledOpacity = "--flare-nav-link-disabled-opacity";
    /// <summary>CSS custom-property name for the nav item icon size token.</summary>
    public const string IconSize = "--flare-nav-icon-size";
    /// <summary>CSS custom-property name for the nav item minimum height token.</summary>
    public const string ItemHeight = "--flare-nav-item-height";
}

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
