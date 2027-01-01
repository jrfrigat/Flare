using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;
using static Flare.Css.Tokens.Vars;

namespace Flare.Theme.FluentUI2.Tokens;

/// <summary>
/// Fluent UI 2 baseline design-token values: the reference <see cref="DesignTokens"/> plus the
/// light/dark <c>ColorScheme</c>s and dark-mode Extended overrides. This is the shared source of
/// truth the Fluent-lineage themes build from via <c>with</c>. Fluent diverges sharply from Material,
/// so it carries its own complete baseline rather than deriving from the Material tokens.
/// </summary>
public class FluentUI2Tokens
{
    /// <summary>
    /// Theme-specific extras with no typed home: Fluent stroke/focus tokens and the Fluent-specific
    /// switch visual the base SwitchTokens does not model.
    /// <para>
    /// Palette-facing colors (surfaces, statuses, neutral states, strokes) default to their palette
    /// role here; the Fluent palettes carry the exact spec values in their own token maps. A palette
    /// that does not know Fluent therefore still recolors these values. Focus, disabled, shadows and
    /// overlay opacity stay exact: they are the language, not a color role.
    /// </para>
    /// </summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        [FluentCssVars.StrokeWidthThin] = "1px",
        [FluentCssVars.StrokeWidthThick] = "2px",
        [FluentCssVars.FocusStrokeWidth] = "2px",
        [FluentCssVars.FocusStrokeColor] = "#000000",
        [FluentCssVars.FocusStrokeOuter] = "#FFFFFF",

        // Fluent disabled palette (colorNeutralBackgroundDisabled / ...ForegroundDisabled /
        // ...StrokeDisabled). Fluent uses a flat discrete disabled look, not element opacity.
        // No semantic role maps to these exact greys, so they live here (dark values in DarkExtended).
        [FluentCssVars.DisabledBg] = "#F0F0F0",
        [FluentCssVars.DisabledFg] = "#BDBDBD",
        [FluentCssVars.DisabledBorder] = "#E0E0E0",
        // Palette-facing neutrals: each default names a role; the exact Fluent values live in the
        // theme's palettes (Fluent2Palettes), so a foreign palette follows its own roles.
        [FluentCssVars.SubtleHover] = "var(--flare-color-surface-container)",
        [FluentCssVars.SubtlePressed] = "var(--flare-color-surface-container-high)",
        [FluentCssVars.StrokeHover] =
            "color-mix(in srgb, var(--flare-color-outline) 95%, var(--flare-color-on-surface))",
        [FluentCssVars.StrokePressed] =
            "color-mix(in srgb, var(--flare-color-outline) 80%, var(--flare-color-on-surface))",
        [FluentCssVars.Stroke] = "var(--flare-color-outline)",
        [FluentCssVars.Stroke2] = "var(--flare-color-outline-variant)",
        [FluentCssVars.StrokeAccessibleHover] = "var(--flare-color-on-surface-variant)",
        [FluentCssVars.CardBg] = "var(--flare-color-surface-container-high)",
        [FluentCssVars.CardAltBg] = "var(--flare-color-secondary-container)",
        [FluentCssVars.CardHoverLayer] =
            "color-mix(in srgb, var(--flare-color-on-surface) 4%, transparent)",
        [FluentCssVars.CardPressedLayer] =
            "color-mix(in srgb, var(--flare-color-on-surface) 12%, transparent)",
        [FluentCssVars.SelectedBg] = "var(--flare-color-secondary-container)",
        [FluentCssVars.SelectedFg] = "var(--flare-color-on-secondary-container)",
        [FluentCssVars.TabFg] = "var(--flare-color-on-surface-variant)",
        [FluentCssVars.TabFgHover] = "var(--flare-color-on-surface)",
        [FluentCssVars.TabSelectedFg] = "var(--flare-color-on-surface)",
        [FluentCssVars.CarouselArrowFg] = "var(--flare-color-on-surface-variant)",
        [FluentCssVars.AppBarBg] = "var(--flare-color-surface-container-high)",
        [FluentCssVars.NeutralBg1] = "var(--flare-color-surface-container-high)",
        // colorBackgroundOverlay: the dialog and drawer backdrop.
        [FluentCssVars.OverlayOpacity] = "0.4",
        // MessageBar intents: fill, frame and icon; the status roles are the cross-palette default.
        [FluentCssVars.MessageBarInfoBg] = "var(--flare-color-info-container)",
        [FluentCssVars.MessageBarInfoBorder] = "var(--flare-color-info)",
        [FluentCssVars.MessageBarInfoIcon] = "var(--flare-color-on-surface-variant)",
        [FluentCssVars.MessageBarErrorBg] = "var(--flare-color-error-container)",
        [FluentCssVars.MessageBarErrorBorder] = "var(--flare-color-error)",
        [FluentCssVars.MessageBarErrorIcon] = "var(--flare-color-error)",
        [FluentCssVars.MessageBarWarningBg] = "var(--flare-color-warning-container)",
        [FluentCssVars.MessageBarWarningBorder] = "var(--flare-color-warning)",
        [FluentCssVars.MessageBarWarningIcon] = "var(--flare-color-warning)",
        [FluentCssVars.MessageBarSuccessBg] = "var(--flare-color-success-container)",
        [FluentCssVars.MessageBarSuccessBorder] = "var(--flare-color-success)",
        [FluentCssVars.MessageBarSuccessIcon] = "var(--flare-color-success)",
        [FluentCssVars.Shadow4] = "0 0 2px rgba(0,0,0,0.12), 0 2px 4px rgba(0,0,0,0.14)",

        // Switch - Fluent UI 2: 1px border, white thumb, hover track fill, double focus ring.
        // The geometry (its compact ramp) lives in SwitchTokens now; only the non-geometry look stays here.
        ["--flare-switch-track-border"] = "1px solid var(--flare-color-secondary)",
        ["--flare-switch-track-off-bg"] = "transparent",
        ["--flare-switch-thumb-off-color"] = "var(--flare-color-secondary)",
        // Hover: subtle fill on track instead of MD3 state-layer bubble
        ["--flare-switch-hover-shadow-off"] = "none",
        ["--flare-switch-hover-shadow-on"] = "none",
        // Fluent keeps its handle color on hover/focus/pressed and has no MD3 focus state layer.
        ["--flare-switch-thumb-state-off-color"] = "var(--flare-color-secondary)",
        ["--flare-switch-thumb-state-on-color"] = "var(--flare-color-on-primary)",
        ["--flare-switch-focus-shadow-off"] = "none",
        ["--flare-switch-focus-shadow-on"] = "none",
        ["--flare-switch-track-hover-off-bg"] = "var(--flare-color-surface-container-low)",
        ["--flare-switch-track-hover-border-color"] = "var(--flare-color-on-surface-variant)",
        ["--flare-switch-track-hover-on-bg"] =
            "color-mix(in srgb, var(--flare-color-primary) 88%, var(--flare-color-on-surface))",
        // Focus: Fluent double-ring (inner dark + outer light)
        ["--flare-switch-focus-outline"] = "2px solid var(--flare-fluent-focus-stroke-color)",
        ["--flare-switch-focus-shadow"] = "0 0 0 5px var(--flare-fluent-focus-stroke-outer)",
    };

    /// <summary>The complete Fluent UI 2 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = new()
    {
        AppBar = FluentUI2TokensTokenData.AppBar,
        Breadcrumb = FluentUI2TokensTokenData.Breadcrumb,
        DateTimePicker = FluentUI2TokensTokenData.DateTimePicker,
        FileUpload = FluentUI2TokensTokenData.FileUpload,
        Form = FluentUI2TokensTokenData.Form,
        Layout = FluentUI2TokensTokenData.Layout,
        Link = FluentUI2TokensTokenData.Link,
        Otp = FluentUI2TokensTokenData.Otp,
        Picker = FluentUI2TokensTokenData.Picker,
        Scrim = FluentUI2TokensTokenData.Scrim,
        Touch = FluentUI2TokensTokenData.Touch,
        ScrollTop = FluentUI2TokensTokenData.ScrollTop,
        PageHeader = FluentUI2TokensTokenData.PageHeader,
        Skeleton = FluentUI2TokensTokenData.Skeleton,
        Icon = FluentUI2TokensTokenData.Icon,
        Stripe = FluentUI2TokensTokenData.Stripe,
        Splitter = FluentUI2TokensTokenData.Splitter,
        Table = FluentUI2TokensTokenData.Table,
        TimePicker = FluentUI2TokensTokenData.TimePicker,
        Dialog = FluentUI2TokensTokenBase.Dialog,
        Drawer = FluentUI2TokensTokenBase.Drawer,
        Snackbar = FluentUI2TokensTokenBase.Snackbar,
        BottomNav = FluentUI2TokensTokenData.BottomNav,
        Layer = FluentUI2TokensTokenData.Layer,
        ColorPicker = FluentUI2TokensTokenData.ColorPicker,
        Tooltip = FluentUI2TokensTokenBase.Tooltip,
        Avatar = FluentUI2TokensTokenData.Avatar,
        FocusRing = "2px solid var(--flare-color-primary)",
        Typography = FluentUI2TokensTokenBase.Typography,
        Shape = FluentUI2TokensTokenData.Shape,
        Spacing = FluentUI2TokensTokenData.Spacing,
        Border = FluentUI2TokensTokenBase.Border,
        Scrollbar = FluentUI2TokensTokenData.Scrollbar,
        Elevation = FluentUI2TokensTokenData.Elevation,
        Motion = FluentUI2TokensTokenData.Motion,
        State = FluentUI2TokensTokenData.State,
        Badge = FluentUI2TokensTokenData.Badge,
        Alert = FluentUI2TokensTokenData.Alert,
        EmptyState = FluentUI2TokensTokenData.EmptyState,
        Button = FluentUI2TokensTokenData.Button,
        ButtonGroup = FluentUI2TokensTokenData.ButtonGroup,
        SplitButton = FluentUI2TokensTokenData.SplitButton,
        MenuButton = FluentUI2TokensTokenData.MenuButton,
        ToggleButton = FluentUI2TokensTokenData.ToggleButton,
        Fab = FluentUI2TokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        Menu = FluentUI2TokensTokenBase.Menu,
        List = FluentUI2TokensTokenData.List,
        Accordion = FluentUI2TokensTokenData.Accordion,
        Collapse = FluentUI2TokensTokenData.Collapse,
        Checkbox = FluentUI2TokensTokenData.Checkbox,
        Radio = FluentUI2TokensTokenData.Radio,
        Chip = FluentUI2TokensTokenData.Chip,
        Tabs = FluentUI2TokensTokenData.Tabs,
        TableOfContents = FluentUI2TokensTokenData.TableOfContents,
        Slider = FluentUI2TokensTokenData.Slider,
        // Fluent carousel (react-carousel v9): the root draws no container - the cards carry
        // background1. Nav dots are neutral foreground1 at 60% fading to 75% on hover and full on
        // press; the selected dot grows to 16px with a 4px corner and keeps the neutral fill (the
        // opt-in brand appearance is not exposed by FlareCarousel). Nav buttons sit on the 50%
        // neutral alpha background - equal to color-mix(surface 50%, transparent) in both modes -
        // with foreground2 glyphs and no frame.
        Carousel = new()
        {
            Background = "transparent",
            ArrowBlur = "0",
            ArrowBackground = "color-mix(in srgb, var(--flare-color-surface) 50%, transparent)",
            ArrowColor = "var(--flare-fluent-carousel-arrow-fg, var(--flare-color-on-surface))",
            ArrowBorder = "none",
            DotActiveWidth = "var(--flare-spacing-8)",
            DotsGap = "var(--flare-spacing-8)",
            DotBackground = "color-mix(in srgb, var(--flare-color-on-surface) 60%, transparent)",
            DotBackgroundHover = "color-mix(in srgb, var(--flare-color-on-surface) 75%, transparent)",
            DotBackgroundPressed = "var(--flare-color-on-surface)",
            DotActiveBackground = "var(--flare-color-on-surface)",
            DotActiveBackgroundHover = "color-mix(in srgb, var(--flare-color-on-surface) 75%, transparent)",
            DotActiveBackgroundPressed = "color-mix(in srgb, var(--flare-color-on-surface) 65%, transparent)",
            DotActiveRadius = "var(--flare-shape-small)",
        },
        // Fluent UI 2 cards: the filled appearance is the raised card - background1 with shadow4 at
        // rest and shadow8 on hover and under the pointer; the outline appearance has no container and
        // only its stroke changes; tonal maps to the filled-alternative appearance. Flare's Elevated
        // and Filled variants both read the filled card. Sizes take Fluent's 2/4/6px radii.
        Card = new()
        {
            ElevatedBg = "var(--flare-fluent-card-bg)",
            FilledBg = "var(--flare-fluent-card-bg)",
            OutlinedBg = "transparent",
            TonalBg = "var(--flare-fluent-card-alt-bg)",
            TonalColor = "var(--flare-color-on-surface)",
            Radius = "var(--flare-shape-small)",
            RadiusSm = "var(--flare-shape-extra-small)",
            RadiusLg = "var(--flare-shape-medium)",
            Elevation = "var(--flare-elevation-2)",
            ElevationHover = "var(--flare-elevation-3)",
            PressedElevation = "var(--flare-elevation-3)",
            // Filled cards cast the shadow; the outline and subtle appearances do not.
            FilledElevation = "var(--flare-elevation-2)",
            FilledElevationHover = "var(--flare-elevation-3)",
            FilledPressedElevation = "var(--flare-elevation-3)",
            TonalElevation = "var(--flare-elevation-2)",
            TonalElevationHover = "var(--flare-elevation-3)",
            TonalPressedElevation = "var(--flare-elevation-3)",
            OutlinedBorder = "1px solid var(--flare-fluent-stroke)",
            OutlinedBorderHover = "1px solid var(--flare-fluent-stroke-hover)",
            OutlinedBorderPressed = "1px solid var(--flare-fluent-stroke-pressed)",
            OutlinedElevationHover = "none",
            FocusRing = "var(--flare-focus-ring)",
            PaddingTop = "12px",
            PaddingRight = "12px",
            PaddingBottom = "12px",
            PaddingLeft = "12px",
            // Neutral baseline members, carried explicitly.
            FilledBorder = "none",
            ContentPadding = "12px",
            HeaderPadding = "12px 12px 0 12px",
            FooterPadding = "12px",
            ActionsPadding = "12px",
            ActionsGap = "12px",
            MediaRadius = "0",
            // The Fluent card changes state without an explicit transition.
            TransitionDuration = "0ms",
        },
        // `insetSpacing` in @fluentui/react-divider is a 12px literal, against Material's 16dp, and the
        // line is the quieter stroke2 rather than the outline role.
        Divider = new()
        {
            InsetStart = "12px",
            InsetEnd = "12px",
            Line = "var(--flare-fluent-stroke-width-thin) solid var(--flare-fluent-stroke2)",
            Color = "var(--flare-fluent-stroke2)",
        },
        Input = FluentUI2TokensTokenData.Input,
        Chart = FluentUI2TokensTokenData.Chart,
        Gauge = FluentUI2TokensTokenData.Gauge,
        Progress = FluentUI2TokensTokenData.Progress,
        Nav = FluentUI2TokensTokenData.Nav,
        Switch = FluentUI2TokensTokenData.Switch,
        DataGrid = FluentUI2TokensTokenData.DataGrid,
        Overlay = FluentUI2TokensTokenData.Overlay,
        Drag = FluentUI2TokensTokenBase.Drag,
        Rating = FluentUI2TokensTokenData.Rating,
        Pagination = FluentUI2TokensTokenData.Pagination,
        Timeline = FluentUI2TokensTokenData.Timeline,
        Stepper = FluentUI2TokensTokenData.Stepper,
        Tree = FluentUI2TokensTokenData.Tree,
        Calendar = FluentUI2TokensTokenData.Calendar,
        Popover = FluentUI2TokensTokenBase.Popover,
        Extended = Extended,
    };

    public static readonly ColorScheme LightColors = new()
    {
        Primary = "#0F6CBD",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#CFE4F7",
        OnPrimaryContainer = "#003966",
        Secondary = "#616161",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#EBEBEB",
        OnSecondaryContainer = "#242424",
        Tertiary = "#8764B8",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#F5F0FF",
        OnTertiaryContainer = "#3B0077",
        Error = "#B10E1C",
        OnError = "#FFFFFF",
        ErrorContainer = "#FDE7E9",
        OnErrorContainer = "#6E0811",
        Success = "#0E700E",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#DFF6DD",
        OnSuccessContainer = "#052505",
        Warning = "#835B00",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFF4CE",
        OnWarningContainer = "#3D2C00",
        Info = "#0F6CBD",
        OnInfo = "#FFFFFF",
        InfoContainer = "#EBF3FC",
        OnInfoContainer = "#003966",
        Surface = "#FFFFFF",
        OnSurface = "#242424",
        SurfaceVariant = "#F5F5F5",
        OnSurfaceVariant = "#616161",
        OnSurfaceVariant2 = "#8A8A8A",
        SurfaceContainer = "#EBEBEB",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#F5F5F5",
        SurfaceContainerHigh = "#E0E0E0",
        SurfaceContainerHighest = "#D6D6D6",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#D6D6D6",
        PrimaryFixed = "#CFE4F7",
        PrimaryFixedDim = "#479EF5",
        OnPrimaryFixed = "#003966",
        OnPrimaryFixedVariant = "#003966",
        SecondaryFixed = "#EBEBEB",
        SecondaryFixedDim = "#ADADAD",
        OnSecondaryFixed = "#242424",
        OnSecondaryFixedVariant = "#242424",
        TertiaryFixed = "#F5F0FF",
        TertiaryFixedDim = "#C1A3E0",
        OnTertiaryFixed = "#3B0077",
        OnTertiaryFixedVariant = "#3B0077",
        Background = "#F5F5F5",
        OnBackground = "#242424",
        Outline = "#D1D1D1",
        OutlineVariant = "#E0E0E0",
        InverseSurface = "#292929",
        InverseOnSurface = "#F5F5F5",
        InversePrimary = "#82CFFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.14)",
        ShadowPenumbra = "rgba(0,0,0,0.12)",
    };

    public static readonly ColorScheme DarkColors = new()
    {
        Primary = "#479EF5",
        OnPrimary = "#00224A",
        PrimaryContainer = "#004578",
        OnPrimaryContainer = "#CFE4F7",
        Secondary = "#ADADAD",
        OnSecondary = "#1A1A1A",
        SecondaryContainer = "#3D3D3D",
        OnSecondaryContainer = "#F0F0F0",
        Tertiary = "#C1A3E0",
        OnTertiary = "#1A0033",
        TertiaryContainer = "#4B2E72",
        OnTertiaryContainer = "#F0E5FF",
        Error = "#F1707B",
        OnError = "#4A0007",
        ErrorContainer = "#750014",
        OnErrorContainer = "#FDE7E9",
        Success = "#5EC75E",
        OnSuccess = "#0B2E0B",
        SuccessContainer = "#0E5814",
        OnSuccessContainer = "#C9F4C9",
        Warning = "#F2C811",
        OnWarning = "#3D3000",
        WarningContainer = "#6B5300",
        OnWarningContainer = "#FFF1B3",
        Info = "#479EF5",
        OnInfo = "#002744",
        InfoContainer = "#004578",
        OnInfoContainer = "#CFE4FA",
        Surface = "#1A1A1A",
        OnSurface = "#F0F0F0",
        SurfaceVariant = "#2A2A2A",
        OnSurfaceVariant = "#ADADAD",
        OnSurfaceVariant2 = "#7A7A7A",
        SurfaceContainer = "#2A2A2A",
        SurfaceContainerLowest = "#141414",
        SurfaceContainerLow = "#222222",
        SurfaceContainerHigh = "#333333",
        SurfaceContainerHighest = "#3D3D3D",
        SurfaceBright = "#3D3D3D",
        SurfaceDim = "#1A1A1A",
        PrimaryFixed = "#CFE4F7",
        PrimaryFixedDim = "#479EF5",
        OnPrimaryFixed = "#003966",
        OnPrimaryFixedVariant = "#003966",
        SecondaryFixed = "#EBEBEB",
        SecondaryFixedDim = "#ADADAD",
        OnSecondaryFixed = "#242424",
        OnSecondaryFixedVariant = "#242424",
        TertiaryFixed = "#F5F0FF",
        TertiaryFixedDim = "#C1A3E0",
        OnTertiaryFixed = "#3B0077",
        OnTertiaryFixedVariant = "#3B0077",
        Background = "#141414",
        OnBackground = "#F0F0F0",
        Outline = "#4A4A4A",
        OutlineVariant = "#3D3D3D",
        InverseSurface = "#F0F0F0",
        InverseOnSurface = "#1A1A1A",
        InversePrimary = "#0F6CBD",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.3)",
        ShadowPenumbra = "rgba(0,0,0,0.25)",
    };

    /// <summary>Dark-mode overrides of the 4 mode-specific Extended keys (focus stroke, switch hover).</summary>
    public static readonly IReadOnlyDictionary<string, string> DarkExtended = BuildDarkExtended();

    private static IReadOnlyDictionary<string, string> BuildDarkExtended()
    {
        return new Dictionary<string, string>(Extended)
        {
            [FluentCssVars.FocusStrokeColor] = "#FFFFFF",
            [FluentCssVars.FocusStrokeOuter] = "#000000",
            // Fluent dark disabled palette - the language's own look, not a palette role.
            [FluentCssVars.DisabledBg] = "#141414",
            [FluentCssVars.DisabledFg] = "#5C5C5C",
            [FluentCssVars.DisabledBorder] = "#424242",
            // colorBackgroundOverlay is darker in the dark mode.
            [FluentCssVars.OverlayOpacity] = "0.5",
            // The switch's hover track keeps the lighter surface step in dark.
            ["--flare-switch-track-hover-off-bg"] = "var(--flare-color-surface-container)",
            [FluentCssVars.Shadow4] = "0 0 2px rgba(0,0,0,0.24), 0 2px 4px rgba(0,0,0,0.28)",
        };
    }
}
