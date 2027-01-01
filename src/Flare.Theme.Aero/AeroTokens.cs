using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.Aero;

/// <summary>
/// Design tokens for the "Aero" theme - the glossy gradient look of Windows 7 Aero, Office 2010 and
/// 1C: cool blue-gray surfaces, Segoe UI / Tahoma type, square-ish 3px geometry, an Aero blue accent
/// and soft drop shadows. The signature gradient/gloss/glow effects live in the scoped component CSS
/// (wwwroot/css), driven by these tokens.
/// </summary>
internal class AeroTokens
{
    /// <summary>Theme-specific extras (geometry/gloss hooks consumed by the scoped CSS).</summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // Aero focus glow color used by the scoped button/input CSS. The default follows the palette
        // accent; the Aero palettes carry the exact blue values so their look is unchanged.
        [AeroCssVars.Glow] = "color-mix(in srgb, var(--flare-color-primary) 55%, transparent)",
        // The glass highlight on panels. It is a shadow, so every state that resets the card's shadow
        // names it as well - otherwise hover or a press would wipe the gloss off the panel. The white
        // gloss is the material, not a palette role, so it stays exact.
        [AeroCssVars.CardGloss] = "inset 0 1px 0 rgba(255,255,255,0.5)",
    };

    /// <summary>The complete Aero design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = MaterialDesign3Tokens.Design with
    {
        FocusRing = "1px dotted var(--flare-color-on-surface)",
        Typography = AeroTokensTokenBase.Typography,
        Shape = AeroTokensTokenData.Shape,
        Spacing = AeroTokensTokenData.Spacing,
        Elevation = AeroTokensTokenData.Elevation,
        Motion = AeroTokensTokenData.Motion,
        State = AeroTokensTokenData.State,
        DataGrid = MaterialDesign3Tokens.Design.DataGrid with
        {
            RowHeight = "42px",
            HeaderHeight = "42px",
            RowHeightDense = "28px",
            HeaderHeightDense = "28px",
        },
        Badge = AeroTokensTokenData.Badge,
        Alert = AeroTokensTokenData.Alert,
        EmptyState = AeroTokensTokenData.EmptyState,
        Button = AeroTokensTokenData.Button,
        ButtonGroup = AeroTokensTokenData.ButtonGroup,
        SplitButton = AeroTokensTokenData.SplitButton,
        MenuButton = AeroTokensTokenData.MenuButton,
        ToggleButton = AeroTokensTokenData.ToggleButton,
        Fab = AeroTokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        List = AeroTokensTokenData.List,
        Menu = AeroTokensTokenBase.Menu,
        Checkbox = AeroTokensTokenData.Checkbox,
        Radio = AeroTokensTokenData.Radio,
        Chip = AeroTokensTokenData.Chip,
        AppBar = AeroTokensTokenData.AppBar,
        Tabs = AeroTokensTokenData.Tabs,
        Pagination = AeroTokensTokenData.Pagination,
        // Weights, label sizes and fades this theme set before the Material record moved onto its type scale.
        TableOfContents = MaterialDesign3Tokens.Design.TableOfContents with { ActiveWeight = "600" },
        Otp = MaterialDesign3Tokens.Design.Otp with { FontWeight = "600" },
        Chart = MaterialDesign3Tokens.Design.Chart with { LabelSize = "9px" },
        Calendar = MaterialDesign3Tokens.Design.Calendar with { OtherMonthOpacity = "0.3" },
        // The date and time pickers keep their own fades and headline spacing; the Material record states the spec's.
        Picker = MaterialDesign3Tokens.Design.Picker with
        {
            OutsideOpacity = "0.8", DisabledOpacity = "0.3",
            CalendarPanelPadding = "var(--flare-spacing-6)", HeaderGap = "var(--flare-spacing-4)",
            ActionHeight = "var(--flare-btn-height-md)", ActionPadding = "var(--flare-spacing-4) 0 0",
            ActionMargin = "var(--flare-spacing-4)", ActionBorder = "var(--flare-border-divider)",
            TodayBorder = "none", TodayWeight = "700",
        },
        TimePicker = MaterialDesign3Tokens.Design.TimePicker with { HeadlineTracking = "0.05em" },
        // Flat and compact: the shared nav language marks the selected item with the accent (the
        // Material pill is suppressed through Nav.ActiveIndicator = none), on a 56px bar with a hairline
        // above it.
        BottomNav = MaterialDesign3Tokens.Design.BottomNav with
        {
            BarHeight = "3.5rem",
            LabelFontWeight = "500",
            LabelFontWeightActive = "600",
            BorderColor = "var(--flare-color-surface-variant)",
            ActiveColor = "var(--flare-color-primary)",
            IndicatorBg = "none",
        },
        Slider = AeroTokensTokenData.Slider,
        // Aero cards: flat glass panels with a 1px border, small radius, no drop shadow.
        Card = MaterialDesign3Tokens.Design.Card with
        {
            ElevatedBg = "var(--flare-color-surface)",
            Elevation = "none",
            FilledBg = "var(--flare-color-surface)",
            OutlinedBorder = "1px solid var(--flare-color-outline-variant)",
            TonalBg = "var(--flare-color-surface-container-high)",
            TonalColor = "var(--flare-color-on-surface)",
            Radius = "var(--flare-shape-small)",
            PaddingTop = "8px",
            PaddingRight = "8px",
            PaddingBottom = "8px",
            PaddingLeft = "8px",
            // Flat panels stay flat - no drop shadow, whatever the Material card steps to - and every
            // interactive state keeps the glass highlight rather than overwriting it with `none`.
            ElevationHover = "var(--flare-aero-card-gloss)",
            PressedElevation = "var(--flare-aero-card-gloss)",
            FilledElevationHover = "var(--flare-aero-card-gloss)",
            FilledPressedElevation = "var(--flare-aero-card-gloss)",
            OutlinedElevationHover = "var(--flare-aero-card-gloss)",
            OutlinedPressedElevation = "var(--flare-aero-card-gloss)",
            TonalElevationHover = "var(--flare-aero-card-gloss)",
            TonalPressedElevation = "var(--flare-aero-card-gloss)",
        },
        // The carousel is a Flare extension: a flat glass panel on the surface plane with the
        // compact 4px corner, and arrows that keep the glass blur behind their 1px frame.
        Carousel = MaterialDesign3Tokens.Design.Carousel with
        {
            Radius = "var(--flare-shape-large)",
            Background = "var(--flare-color-surface)",
            ArrowBlur = "4px",
        },
        // The rich tooltip keeps its on-surface text and level 3 shadow; the Material record states the spec's.
        Tooltip = MaterialDesign3Tokens.Design.Tooltip with { RichColor = "var(--flare-color-on-surface)", RichShadow = "var(--flare-elevation-3)" },
        Input = AeroTokensTokenData.Input,
        Progress = AeroTokensTokenData.Progress,
        Nav = AeroTokensTokenData.Nav,
        Dialog = MaterialDesign3Tokens.Design.Dialog with { Radius = "var(--flare-shape-large)" },
        Popover = MaterialDesign3Tokens.Design.Popover with { Radius = "var(--flare-shape-small)", Shadow = "var(--flare-elevation-3)" },
        Snackbar = MaterialDesign3Tokens.Design.Snackbar with { Radius = "var(--flare-shape-small)" },
        // The drawer toggle keeps the burger this theme drew before the Material record took the icon button's size.
        Layout = MaterialDesign3Tokens.Design.Layout with
        {
            AppBarHeight = "2.5rem", AppBarHeightDense = "2rem",
            AppBarToggleSize = "36px", AppBarToggleGlyphWidth = "18px", AppBarToggleGlyphHeight = "14px", AppBarToggleBarThickness = "2px",
        },
        // The splitter keeps the geometry and pressed colour it had before the Material record took the drag handle spec.
        Splitter = MaterialDesign3Tokens.Design.Splitter with
        {
            GutterSize = "0.5rem", GripThickness = "2px", GripLength = "1.75rem",
            Color = "var(--flare-color-surface-variant)",
            GripPressedColor = "var(--flare-splitter-grip-color)",
            GripPressedThickness = "var(--flare-splitter-grip-thickness)",
            GripPressedLength = "var(--flare-splitter-grip-length)",
            GripPressedRadius = "var(--flare-splitter-grip-radius)",
        },
        Extended = Extended,
    };

    // Aero / Office 2010 / Win7 light scheme: cool blue-gray surfaces + an Aero blue accent.
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#2A72C9",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#CFE3F7",
        OnPrimaryContainer = "#0A3D70",
        Secondary = "#5A5A5A",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#EAEAEA",
        OnSecondaryContainer = "#1C1C1C",
        Tertiary = "#7A5BA6",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#E9DFF5",
        OnTertiaryContainer = "#33155F",
        Error = "#C42B1C",
        OnError = "#FFFFFF",
        ErrorContainer = "#FDE7E4",
        OnErrorContainer = "#5C0A05",
        Success = "#107C10",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#DFF6DD",
        OnSuccessContainer = "#052505",
        Warning = "#9D5D00",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFF4CE",
        OnWarningContainer = "#3D2C00",
        Info = "#2A72C9",
        OnInfo = "#FFFFFF",
        InfoContainer = "#D6E8FB",
        OnInfoContainer = "#0A3D70",
        Surface = "#FFFFFF",
        OnSurface = "#1F1F1F",
        SurfaceVariant = "#E6ECF2",
        OnSurfaceVariant = "#44505C",
        OnSurfaceVariant2 = "#66727E",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#F4F7FB",
        SurfaceContainer = "#E9EFF5",
        SurfaceContainerHigh = "#DDE5EE",
        SurfaceContainerHighest = "#D0DAE6",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#D0DAE6",
        PrimaryFixed = "#CFE3F7",
        PrimaryFixedDim = "#5B9BE0",
        OnPrimaryFixed = "#0A3D70",
        OnPrimaryFixedVariant = "#0A3D70",
        SecondaryFixed = "#EAEAEA",
        SecondaryFixedDim = "#A8B2BC",
        OnSecondaryFixed = "#1C1C1C",
        OnSecondaryFixedVariant = "#1C1C1C",
        TertiaryFixed = "#E9DFF5",
        TertiaryFixedDim = "#BBA3DC",
        OnTertiaryFixed = "#33155F",
        OnTertiaryFixedVariant = "#33155F",
        Background = "#E7EDF4",
        OnBackground = "#1F1F1F",
        Outline = "#8A97A4",
        OutlineVariant = "#BCC7D2",
        InverseSurface = "#2A2F35",
        InverseOnSurface = "#F0F3F7",
        InversePrimary = "#9FC6F0",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.18)",
        ShadowPenumbra = "rgba(0,0,0,0.12)",
    };

    // Dark "glass" variant - slate blue-gray (Aero never shipped a true dark mode; this is a tasteful one).
    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#5B9BE0",
        OnPrimary = "#06243F",
        PrimaryContainer = "#0E3A66",
        OnPrimaryContainer = "#CFE3F7",
        Secondary = "#A8B2BC",
        OnSecondary = "#1A1F24",
        SecondaryContainer = "#39414A",
        OnSecondaryContainer = "#E8EDF2",
        Tertiary = "#BBA3DC",
        OnTertiary = "#2A1248",
        TertiaryContainer = "#42306A",
        OnTertiaryContainer = "#ECE3FA",
        Error = "#E8897C",
        OnError = "#4A0A03",
        ErrorContainer = "#6E1208",
        OnErrorContainer = "#FDE7E4",
        Success = "#5EC75E",
        OnSuccess = "#0B2E0B",
        SuccessContainer = "#0E5814",
        OnSuccessContainer = "#C9F4C9",
        Warning = "#E0B33C",
        OnWarning = "#3D2C00",
        WarningContainer = "#6B5300",
        OnWarningContainer = "#FFF1B3",
        Info = "#5B9BE0",
        OnInfo = "#06243F",
        InfoContainer = "#0E3A66",
        OnInfoContainer = "#CFE3F7",
        Surface = "#1E242B",
        OnSurface = "#E6EBF0",
        SurfaceVariant = "#2A323B",
        OnSurfaceVariant = "#AEB9C4",
        OnSurfaceVariant2 = "#828D98",
        SurfaceContainerLowest = "#171C22",
        SurfaceContainerLow = "#222A31",
        SurfaceContainer = "#28313A",
        SurfaceContainerHigh = "#313B45",
        SurfaceContainerHighest = "#3A4550",
        SurfaceBright = "#3A4550",
        SurfaceDim = "#1E242B",
        PrimaryFixed = "#CFE3F7",
        PrimaryFixedDim = "#5B9BE0",
        OnPrimaryFixed = "#0A3D70",
        OnPrimaryFixedVariant = "#0A3D70",
        SecondaryFixed = "#EAEAEA",
        SecondaryFixedDim = "#A8B2BC",
        OnSecondaryFixed = "#1C1C1C",
        OnSecondaryFixedVariant = "#1C1C1C",
        TertiaryFixed = "#E9DFF5",
        TertiaryFixedDim = "#BBA3DC",
        OnTertiaryFixed = "#33155F",
        OnTertiaryFixedVariant = "#33155F",
        Background = "#171C22",
        OnBackground = "#E6EBF0",
        Outline = "#56616C",
        OutlineVariant = "#3A434D",
        InverseSurface = "#E6EBF0",
        InverseOnSurface = "#1E242B",
        InversePrimary = "#2A72C9",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.45)",
        ShadowPenumbra = "rgba(0,0,0,0.30)",
    };

    /// <summary>
    /// Dark-mode map: the glow is a role mix in both modes; the exact dark value lives in the Aero
    /// palettes, so a foreign palette still follows its own primary.
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, string> DarkExtended =
        new Dictionary<string, string>(Extended);
}
