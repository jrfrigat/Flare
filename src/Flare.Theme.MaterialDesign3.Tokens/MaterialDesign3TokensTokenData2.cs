using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;

namespace Flare.Theme.MaterialDesign3.Tokens;

// Component token values for MaterialDesign3Tokens.
internal static partial class MaterialDesign3TokensTokenData
{
    // FAB: padding-based sizing, large/medium/extra-large rounding.
    internal static readonly FabTokens Fab = new()
    {
        PaddingLg = "1.875rem",
        // The baseline extended FAB redline: 16dp leading, 20dp trailing, 12dp icon-label gap and a
        // 24dp glyph in a 56dp container. Small extended FABs inherit these unless a theme splits them.
        ExtendedLeadingSpace = "var(--flare-spacing-8)",
        ExtendedTrailingSpace = "var(--flare-spacing-10)",
        // A FAB sizes itself as glyph plus padding on both sides, so the icon and the padding together
        // make the container. Lg is the large FAB - its 28dp corner says so - which is
        // md.comp.fab.large.*: a 36dp glyph in a 96dp container, hence 30dp of padding. Md is the
        // baseline FAB (24dp glyph, 56dp container) and Sm the small one (24dp, 40dp).
        IconSizeSm = "1.5rem",    // 24dp -> 40dp container
        IconSizeMd = "1.5rem",    // 24dp -> 56dp container
        IconSizeLg = "2.25rem",   // 36dp -> 96dp container
    };

    internal static readonly CheckboxTokens Checkbox = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "0.875rem",
        SizeSm = "1rem",
        SizeMd = "1.125rem",
        SizeLg = "1.375rem",
        SizeXl = "1.625rem",
        StateLayerSize = "2.5rem",
        BorderWidth = "2px",
        Radius = "2px",
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };

    internal static readonly RadioTokens Radio = new()
    {
        // The size ramp, one token per size so a theme can move any of the five steps.
        SizeXs = "1rem",
        SizeSm = "1.125rem",
        SizeMd = "1.25rem",
        SizeLg = "1.5rem",
        SizeXl = "1.75rem",
        StateLayerSize = "2.5rem",
        // The focus this theme already states for the checkbox and the switch - the selection
        // controls answer as one family rather than each drawing its own ring.
        FocusOutline = "3px solid var(--flare-color-secondary)",
        FocusOutlineOffset = "2px",
        FocusShadow = "none",
    };

    internal static readonly ChipTokens Chip = new()
    {
        // 18dp at md - md.comp.*-chip.with-icon.icon.size; the ramp follows the label scale.
        IconSizeXs = "0.875rem",
        IconSizeSm = "1rem",
        IconSizeMd = "1.125rem",
        IconSizeLg = "1.25rem",
        IconSizeXl = "1.5rem",
        AvatarSizeXs = "1rem",
        AvatarSizeSm = "1.125rem",
        AvatarSizeMd = "1.5rem",
        AvatarSizeLg = "1.875rem",
        AvatarSizeXl = "2.25rem",
        Height = "2rem",                       // MD3 = 32dp
    };

    internal static readonly TabsTokens Tabs = new()
    {
        // md.comp.primary-navigation-tab.with-icon.icon.size: 24dp.
        IconSize = "1.5rem",
        ActiveWeight = "700",
        CloseOpacity = "0.6",
        ScrollShadowOpacity = "35%",
        IndicatorThickness = "3px",
        // Secondary navigation tab: 2dp indicator, active label on-surface (spec md.comp
        // .secondary-navigation-tab.active-indicator.height / .label-text.color).
        SecondaryIndicatorThickness = "2px",
        // md.comp.primary-navigation-tab.inactive.hover.label-text.color: an inactive tab's label
        // rises from on-surface-variant to on-surface under the pointer.
        InactiveHoverColor = "var(--flare-color-on-surface)",
        TrackBg = "transparent",
        // The label and its padding decide the height here; no minimum width.
        TabHeight = "3rem",                          // md.comp.primary-navigation-tab.container.height 48dp
        TabMinWidth = "0",
        // Flare's own part sizes, which no Material table states.
        ScrollIconSize = "1.25rem",
        CloseSize = "1.25rem",
        CloseIconSize = "1rem",
        BadgeSize = "1.25rem",
    };

    // Menu (MD3 Expressive "Menus"): container 16dp (shape-large), elevation 3,
    // item 4dp (end items 12dp), label-large text, vertical 8dp, gap 2dp, focus-ring secondary.
    /// <summary>List container and row tokens.</summary>
    internal static readonly ListTokens List = new()
    {
        ItemHeight = "3.5rem",
        ItemHeightTwoLine = "4.5rem",
        ItemHeightDense = "3rem",
        ItemHeightTwoLineDense = "3.5rem",
        ItemRadius = "0",
        ItemIconSize = "1.5rem", // md.comp.list.list-item.leading-icon.size / trailing-icon.size 24dp
    };

    /// <summary>Accordion container, header and body tokens.</summary>
    internal static readonly AccordionTokens Accordion = new()
    {
        IconSize = "0.875rem",
    };

    /// <summary>Standalone collapse header tokens.</summary>
    internal static readonly CollapseTokens Collapse = new()
    {
        HeaderBg = "transparent",
    };

    // Input - filled style (md.comp.filled-text-field): surface-container-highest container, 56dp
    // height (1rem block padding + 24px line), 1dp on-surface-variant active indicator, hover ->
    // on-surface indicator + 8% state layer, focus -> 3dp primary (Expressive).
    internal static readonly InputTokens Input = new()
    {
        SelectAllFontWeight = "500",
        TimespanInputWidth = "3ch",
        BorderColor = "transparent",                  // filled default: no side border, colour only
        // Focus = the 2dp primary active indicator (md.comp.filled-text-field.focus.active-indicator.height):
        // the 1dp bottom border turns primary and a 1dp inset shadow adds the second pixel without a jump.
        FocusRing = "inset 0 -1px 0 0 var(--fc-main, var(--flare-color-primary))",
        FocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        FocusOutline = "none",
        FocusOutlineOffset = "0",
        PaddingXs = "0.4375rem 0.5rem",
        PaddingSm = "0.4375rem 0.625rem",
        PaddingMd = "0.4375rem 1rem",
        PaddingLg = "0.6875rem 1.125rem",
        PaddingXl = "0.8125rem 1.25rem",
        // Owner decision 2026-11-22: the Xs..Xl steps name one height for every control, so the field
        // family follows the button ramp step for step (32/36/40/48/56). This departs from the Material
        // field spec - its baseline field is 56dp - and the README records that as a Flare decision.
        // Each block padding leaves room for the step's line box inside the fixed height.
        HeightXs = "2rem",     // 32dp - equal to Button Xs
        HeightSm = "2.25rem",  // 36dp - equal to Button Sm
        HeightMd = "2.5rem",   // 40dp - equal to Button Md
        HeightLg = "3rem",     // 48dp - equal to Button Lg
        HeightXl = "3.5rem",   // 56dp - equal to Button Xl
        IconSize = "1.5rem",                          // leading/trailing icon 24dp
        FocusBorderColor = "transparent",
        // The default field is filled, so an error is the active indicator alone
        // (md.comp.filled-text-field.error-active-indicator.color), 2dp while focused.
        ErrorBorderColor = "transparent",
        ErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // md.comp.filled-text-field: container surface-container-highest, corner-extra-small-top, a 1dp
        // on-surface-variant indicator that turns primary and 2dp on focus, error-coloured on error.
        FilledVariantBorderColor = "transparent",
        FilledVariantFocusRing = "inset 0 -1px 0 0 var(--fc-main, var(--flare-color-primary))",
        FilledVariantFocusBorderColor = "transparent",
        FilledVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        FilledVariantErrorBorderColor = "transparent",
        FilledVariantErrorFocusRing = "inset 0 -1px 0 0 var(--flare-color-error)",
        // md.comp.outlined-text-field: a 1dp outline, corner-extra-small, and a 3dp primary outline on focus -
        // the border turns primary and a 2dp inset ring adds the rest without a layout shift.
        OutlinedVariantBg = "transparent",
        OutlinedVariantFocusRing = "inset 0 0 0 2px var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantFocusBorderBottomColor = "var(--fc-main, var(--flare-color-primary))",
        OutlinedVariantErrorFocusRing = "inset 0 0 0 2px var(--flare-color-error)",
        // md.comp.outlined-text-field.disabled.outline: on-surface at 12%, lighter than the filled
        // field's 38% disabled indicator, so the shared outlined disabled rule needs its own value.
        OutlinedVariantDisabledBorderColor = "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)",
        DropdownMaxHeight = "16rem",
    };

    // Chart. The categorical palette is built from the theme's OWN hues rather than from fixed ink, so a
    // dynamic palette and a mode switch both carry through to the plot: three source hues (primary,
    // tertiary, secondary) crossed with four tonal treatments - pure, deepened toward on-surface, lightened
    // toward surface, and blended with a neighbour. The error role is deliberately ABSENT: red carries a
    // meaning here that a fourth series does not have. A theme that wants twelve genuinely distinct hues
    // overrides these twelve values; that is what the tokens are for.
    // Sizes without a unit are viewBox units: the gauge is 200 wide and scales to its container, so
    // these are proportions of the gauge rather than pixels. Band colors are absent by design - a band is
    // a FlareZone carrying its own FlareColor, and which part of a scale is "bad" is the application's
    // statement about its data, not the theme's.
    internal static readonly GaugeTokens Gauge = new()
    {
        ValueWeight = "500",
        TrackWidth = "14",
        TrackCap = "round",

        FillWidth = "14",

        NeedleWidth = "3",
        NeedleLength = "0.78",
        PivotRadius = "5",

        TickWidth = "1.5",
        TickLength = "7",
        TickMinorWidth = "1",
        TickMinorLength = "4",
        TickGap = "5",

        LabelSize = "9",

        BandOpacity = "0.55",
        TargetWidth = "2.5",
    };

    internal static readonly ChartTokens Chart = new()
    {

        // Marks. Sizes without a unit are viewBox units: the plot is 400 wide and scales to its container,
        // so these are proportions of the chart, not pixels.
        LineWidth = "2",
        LineCap = "round",
        PointRadius = "2.5",
        PointOpacity = "0.6",
        BubbleMinRadius = "4",
        BubbleMaxRadius = "24",
        BarRadius = "2",
        AreaOpacity = "0.35",
        RadarFillOpacity = "0.2",
        WedgeOpacity = "0.7",
        SliceStrokeWidth = "1.5",

        // Sequential ramp: one hue, intensity carries the value. The floor keeps a zero cell visible as a
        // cell rather than as a hole in the grid.
        RampMinOpacity = "0.12",
        RampMaxOpacity = "1",
        CellRadius = "2",
        CellGap = "2",
        CellHoverOpacity = "0.85",

        // Axes. A grid line is thinner than an outline: it sits behind the data and must not compete.
        GridWidth = "0.5",
        GridDash = "none",
        GridMinorWidth = "0.5",
        ValueSize = "8px",
        AxisTitleSize = "10px",

        BorderWidth = "1px",

        LegendDotSize = "0.625rem",
        LegendOffOpacity = "0.4",

        // Overlays. The annotation default IS the error role - a threshold line means what red means,
        // which is exactly why a data series must not borrow it.
        TrendWidth = "1.5",
        TrendDash = "5 4",
        TrendOpacity = "0.7",
        AnnotationWidth = "1.5",
        AnnotationDash = "4 3",
        AnnotationBandOpacity = "0.12",
        AnnotationArrowSize = "7",
        AnnotationPointRadius = "3.5",

        // Dash rhythm is measured in stroke widths, not absolute units, because a round cap adds half a
        // stroke width to BOTH ends of every dash: the painted dash grows by one width and the painted gap
        // shrinks by one. Absolute arrays therefore only hold for the width they were authored against -
        // at Expressive's 3 the old "6 4" painted 9-long dashes separated by 1, i.e. a solid line.
        // Authored 2w/3w paints as 3w of ink and 2w of air at any width, and a dash shorter than the cap
        // paints as a round dot exactly one stroke wide, which is what Dotted has to be.
        LineDashDashed = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)",
        LineDashDotted = "0.1 calc(var(--flare-chart-line-width) * 3)",
        LineDashDashDot = "calc(var(--flare-chart-line-width) * 2) calc(var(--flare-chart-line-width) * 3)" +
                          " 0.1 calc(var(--flare-chart-line-width) * 3)",

    };

    // Progress - shared Material geometry. Optional Expressive wave behavior is supplied by the
    // Expressive theme package, so this baseline token bundle stays reusable by flat themes.
    internal static readonly ProgressTokens Progress = new()
    {
        // Size ramp. The spec names two steps of each - linear 4dp with an 8dp "thick", circular 40dp with a
        // 52dp "thick" - and they anchor Md (the default) and the step above it. The ramp runs BOTH ways
        // from Md because a progress indicator's natural default sits mid-scale, not at the bottom: the
        // hairline steps below it are what an inline spinner or a dense table row needs.
        LinearHeightXs = "2px",
        LinearHeightSm = "3px",
        LinearHeightMd = "4px",   // spec: linear height (the default)
        LinearHeightLg = "6px",
        LinearHeightXl = "8px",   // spec: linear thick height
        // Centred content: the ramp follows the indicator sizes, so a label dropped into the
        // smallest ring still fits it.
        ContentSizeXs = "0.5rem",
        ContentSizeSm = "0.625rem",
        ContentSizeMd = "0.75rem",
        ContentSizeLg = "1rem",
        ContentSizeXl = "1.25rem",
        Gap = "4px",
        LinearIndeterminateDuration = "1500ms",
        StopSize = "4px",
        StopInset = "0px",
        StopColor = "var(--fc-main, var(--flare-color-primary))",
        BufferOpacity = "30%",
        CircularSizeXs = "24px",
        CircularSizeSm = "32px",
        CircularSizeMd = "40px",  // spec: circular size (the default)
        CircularSizeLg = "52px",  // spec: circular thick size
        CircularSizeXl = "64px",
        // The spec pins the circular stroke at 4dp for both the default and the thick ring, so it holds
        // flat across md..lg and only moves where the spec stops speaking.
        CircularWidthXs = "3px",
        CircularWidthSm = "3px",
        CircularWidthMd = "4px",  // spec: circular active-indicator thickness
        CircularWidthLg = "4px",  // spec: same 4dp as the default ring
        CircularWidthXl = "5px",
        CircularCap = "round",
        CircularGap = "4px",
        CircularIndeterminateRotationDuration = "1400ms",
        CircularIndeterminateProgressDuration = "1400ms",
    };

    internal static readonly NavTokens Nav = new()
    {
        ActiveWeight = "700",
        RailLabelLineHeight = "1.15",
        ActiveLeftBar = "none",
        // md.comp.navigation-drawer: 24dp icon in a 56dp active indicator.
        IconSize = "1.5rem",
        ItemHeight = "3.5rem",
    };

    // The stacking ladder. The order is universal - every design language agrees a dialog covers a
    // navigation bar - so what this states is where the ladder sits and how far apart the rungs are.
    // The gaps leave a component room to lift one of its own parts with calc(var(--rung) + 1), such as
    // a drawer panel over its own scrim, without reaching the rung above.
    internal static readonly LayerTokens Layer = new()
    {
        Chrome = "100",
        Drawer = "200",
        Dropdown = "300",
        Modal = "400",
        Toast = "500",
        Tooltip = "600",
        Drag = "700",
    };

    internal static readonly BottomNavTokens BottomNav = new()
    {
        BarHeight = "5rem",
        // The tonal container is the edge (md.comp.navigation-bar has no divider); the 1px stays reserved.
        BorderColor = "transparent",
        SafeAreaPadding = "env(safe-area-inset-bottom, 0px)",
        IconSize = "1.5rem",
        IndicatorSize = "2rem",
        IndicatorWidth = "4rem",           // md.comp.navigation-bar.active-indicator.width 64dp
    };

    internal static readonly TableOfContentsTokens TableOfContents = new()
    {
        TitleTracking = "0.05em",
        ActiveWeight = "700", // weight-prominent, as the active navigation item
        HoverBgOpacity = "40%",
        LineHeight = "1.4",
        RailColor = "transparent",
        RailWidth = "0",
        // "0px", not "0": the marker is also pulled over the rail with calc(-1 * var(--flare-toc-marker-width)),
        // and a unitless value there yields a <number>, which margin rejects. At zero the dropped declaration
        // happens to compute the same margin, so nothing shows - but the trap is real the moment it is read
        // as anything other than a length, and the sibling themes already write the unit.
        MarkerWidth = "0px",
        LinkPadX = "0.75rem",
    };

    internal static readonly ColorPickerTokens ColorPicker = new()
    {
    };

    internal static readonly AvatarTokens Avatar = new()
    {
        GroupSpacing = "-0.75rem",
        SizeXs = "1.5rem",  SizeSm = "2rem",   SizeMd = "2.5rem", SizeLg = "3rem",   SizeXl = "4rem",
        FontXs = "0.625rem", FontSm = "0.75rem", FontMd = "1rem", FontLg = "1.125rem", FontXl = "1.5rem",
    };
}
