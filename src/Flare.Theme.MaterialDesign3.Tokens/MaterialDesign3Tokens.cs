using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Css;
using Flare.Css.Tokens;

namespace Flare.Theme.MaterialDesign3.Tokens;

/// <summary>
/// Material Design 3 baseline design-token values: the reference <see cref="DesignTokens"/> plus the
/// light/dark <c>ColorScheme</c>s. Themes of the Material 3 lineage (MD3 Expressive and any custom
/// Material 3 theme) build from it via <c>with</c>.
/// <para>
/// It carries Material 3's opinions - the tonal color roles, the pill shapes, the surface-tint
/// elevation - so it is a base only for themes that share them. Material 2 predates all three and
/// ships its own complete set; a theme from another design language should do the same rather than
/// inherit a language it does not speak.
/// </para>
/// </summary>
public class MaterialDesign3Tokens
{
    /// <summary>
    /// Theme-specific extras with no typed home in the core schema. Everything that maps to a typed
    /// component token (dialog/input/menu/progress/snackbar/popover/nav) now lives on the matching
    /// record above, not here.
    /// </summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // DateTimePicker panels (Variant.Panels): MD3 spacing between the calendar and time panes.
        ["--flare-datetimepicker-panel-gap"] = "1.5rem",
    };

    /// <summary>The complete baseline MD3 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = new()
    {
        AppBar = MaterialDesign3TokensTokenData.AppBar,
        Breadcrumb = MaterialDesign3TokensTokenData.Breadcrumb,
        DateTimePicker = MaterialDesign3TokensTokenData.DateTimePicker,
        FileUpload = MaterialDesign3TokensTokenData.FileUpload,
        Form = MaterialDesign3TokensTokenData.Form,
        Layout = MaterialDesign3TokensTokenData.Layout,
        Link = MaterialDesign3TokensTokenData.Link,
        Otp = MaterialDesign3TokensTokenData.Otp,
        Picker = MaterialDesign3TokensTokenData.Picker,
        Scrim = MaterialDesign3TokensTokenData.Scrim,
        Touch = MaterialDesign3TokensTokenData.Touch,
        ScrollTop = MaterialDesign3TokensTokenData.ScrollTop,
        PageHeader = MaterialDesign3TokensTokenData.PageHeader,
        Skeleton = MaterialDesign3TokensTokenData.Skeleton,
        Icon = MaterialDesign3TokensTokenData.Icon,
        Stripe = MaterialDesign3TokensTokenData.Stripe,
        Splitter = MaterialDesign3TokensTokenData.Splitter,
        Table = MaterialDesign3TokensTokenData.Table,
        TimePicker = MaterialDesign3TokensTokenData.TimePicker,
        Spacing = MaterialDesign3TokensTokenData.Spacing,
        Border = MaterialDesign3TokensTokenBase.Border,
        Scrollbar = MaterialDesign3TokensTokenData.Scrollbar,
        Switch = MaterialDesign3TokensTokenData.Switch,
        DataGrid = MaterialDesign3TokensTokenData.DataGrid,
        Overlay = MaterialDesign3TokensTokenData.Overlay,
        Drag = MaterialDesign3TokensTokenBase.Drag,
        Rating = MaterialDesign3TokensTokenData.Rating,
        Pagination = MaterialDesign3TokensTokenData.Pagination,
        Timeline = MaterialDesign3TokensTokenData.Timeline,
        Stepper = MaterialDesign3TokensTokenData.Stepper,
        Tree = MaterialDesign3TokensTokenData.Tree,
        Calendar = MaterialDesign3TokensTokenData.Calendar,
        Slider = MaterialDesign3TokensTokenData.Slider,
        Dialog = MaterialDesign3TokensTokenBase.Dialog,
        Drawer = MaterialDesign3TokensTokenBase.Drawer,
        Snackbar = MaterialDesign3TokensTokenBase.Snackbar,
        Nav = MaterialDesign3TokensTokenData.Nav,
        BottomNav = MaterialDesign3TokensTokenData.BottomNav,
        Layer = MaterialDesign3TokensTokenData.Layer,
        TableOfContents = MaterialDesign3TokensTokenData.TableOfContents,
        ColorPicker = MaterialDesign3TokensTokenData.ColorPicker,
        FocusRing = "3px solid var(--flare-color-primary)",
        Typography = MaterialDesign3TokensTokenBase.Typography,
        Shape = MaterialDesign3TokensTokenData.Shape,
        Elevation = MaterialDesign3TokensTokenData.Elevation,
        Motion = MaterialDesign3TokensTokenData.Motion,
        State = MaterialDesign3TokensTokenData.State,
        Badge = MaterialDesign3TokensTokenData.Badge,
        Alert = MaterialDesign3TokensTokenData.Alert,
        EmptyState = MaterialDesign3TokensTokenData.EmptyState,
        Button = MaterialDesign3TokensTokenData.Button,
        ButtonGroup = MaterialDesign3TokensTokenData.ButtonGroup,
        SplitButton = MaterialDesign3TokensTokenData.SplitButton,
        MenuButton = MaterialDesign3TokensTokenData.MenuButton,
        ToggleButton = MaterialDesign3TokensTokenData.ToggleButton,
        Fab = MaterialDesign3TokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        Menu = MaterialDesign3TokensTokenBase.Menu,
        List = MaterialDesign3TokensTokenData.List,
        Accordion = MaterialDesign3TokensTokenData.Accordion,
        Collapse = MaterialDesign3TokensTokenData.Collapse,
        Checkbox = MaterialDesign3TokensTokenData.Checkbox,
        Radio = MaterialDesign3TokensTokenData.Radio,
        Chip = MaterialDesign3TokensTokenData.Chip,
        Tabs = MaterialDesign3TokensTokenData.Tabs,
        // M3 carousel item: the item container is `surface` with a 28dp corner; Flare shows one
        // full-page slide, so that radius lands on the outer container. Arrows and dots are Flare
        // extensions - the Material carousel navigates by swipe - and stay flat like M3 surfaces.
        Carousel = new()
        {
            Radius = "var(--flare-shape-extra-large)",
            Background = "var(--flare-color-surface)",
            ArrowBlur = "0",
        },
        // MD3 cards: elevated hover = 3dp, which is level 2 on Flare's elevation scale, not level 3;
        // the outlined card's stroke is outline-variant (the card token table's outline.color);
        // 16px inner padding on raw-content cards. Variant bg roles come from the base CardTokens.
        Card = new()
        {
            OutlinedBorder = "1px solid var(--flare-color-outline-variant)",
            PaddingTop = "16px",
            PaddingRight = "16px",
            PaddingBottom = "16px",
            PaddingLeft = "16px",
            // Neutral baseline members, carried explicitly.
            FilledBorder = "none",
            // Only the elevated card rests on a shadow; filled and outlined sit at level 0 (md.comp.*-card.container.elevation).
            FilledElevation = "none",
            TonalElevation = "none",
            // Tonal is not an M3 variant and stays flat on hover.
            TonalElevationHover = "none",
            // md.sys.state.focus-indicator: 3dp, secondary.
            FocusRing = "3px solid var(--flare-color-secondary)",
            ContentPadding = "16px",
            HeaderPadding = "16px 16px 0 16px",
            FooterPadding = "8px 16px 16px 16px",
            ActionsPadding = "8px 16px 16px 16px",
            ActionsGap = "8px",
            MediaRadius = "0",
        },
        // Material insets a divider 16dp from the leading edge and a middle-inset one 16dp from both;
        // the group's default is the theme's 16px spacing step, so nothing needs restating here.
        Divider = new(),
        Input = MaterialDesign3TokensTokenData.Input,
        Chart = MaterialDesign3TokensTokenData.Chart,
        Gauge = MaterialDesign3TokensTokenData.Gauge,
        Progress = MaterialDesign3TokensTokenData.Progress,
        // Popover / dropdown panels use the medium shape (Snackbar/Dialog/Nav already match defaults).
        Popover = MaterialDesign3TokensTokenBase.Popover,
        Tooltip = MaterialDesign3TokensTokenBase.Tooltip,
        Avatar = MaterialDesign3TokensTokenData.Avatar,
        Extended = Extended,
    };

    public static readonly ColorScheme LightColors = new()
    {
        Primary = "#6750A4",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#EADDFF",
        // Updated MD3 (Expressive) color spec: light on-*-container roles use tone 30 (was tone 10).
        OnPrimaryContainer = "#4F378B",
        Secondary = "#625B71",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#E8DEF8",
        OnSecondaryContainer = "#4A4458",
        Tertiary = "#7D5260",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#FFD8E4",
        OnTertiaryContainer = "#633B48",
        Error = "#B3261E",
        OnError = "#FFFFFF",
        ErrorContainer = "#F9DEDC",
        OnErrorContainer = "#8C1D18",
        Success = "#2E6C47",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#B2F1C5",
        OnSuccessContainer = "#002111",
        Warning = "#7D5700",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFDEA6",
        OnWarningContainer = "#271900",
        Info = "#00639B",
        OnInfo = "#FFFFFF",
        InfoContainer = "#CDE5FF",
        OnInfoContainer = "#001D33",
        Surface = "#FEF7FF",
        OnSurface = "#1D1B20",
        SurfaceVariant = "#E7E0EC",
        OnSurfaceVariant = "#49454F",
        OnSurfaceVariant2 = "#615D67",
        SurfaceContainer = "#F3EDF7",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#F7F2FA",
        SurfaceContainerHigh = "#ECE6F0",
        SurfaceContainerHighest = "#E6E0E9",
        // md.sys.color.surface-bright / -dim: neutral98 / neutral87.
        SurfaceBright = "#FEF7FF",
        SurfaceDim = "#DED8E1",
        // Fixed roles are the same in both modes: tones 90 / 80 / 10 / 30 of each accent palette.
        PrimaryFixed = "#EADDFF",
        PrimaryFixedDim = "#D0BCFF",
        OnPrimaryFixed = "#21005D",
        OnPrimaryFixedVariant = "#4F378B",
        SecondaryFixed = "#E8DEF8",
        SecondaryFixedDim = "#CCC2DC",
        OnSecondaryFixed = "#1D192B",
        OnSecondaryFixedVariant = "#4A4458",
        TertiaryFixed = "#FFD8E4",
        TertiaryFixedDim = "#EFB8C8",
        OnTertiaryFixed = "#31111D",
        OnTertiaryFixedVariant = "#633B48",
        Background = "#FEF7FF",
        OnBackground = "#1D1B20",
        Outline = "#79747E",
        OutlineVariant = "#CAC4D0",
        InverseSurface = "#322F35",
        InverseOnSurface = "#F5EFF7",
        InversePrimary = "#D0BCFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.3)",
        ShadowPenumbra = "rgba(0,0,0,0.15)",
    };

    public static readonly ColorScheme DarkColors = new()
    {
        Primary = "#D0BCFF",
        OnPrimary = "#381E72",
        PrimaryContainer = "#4F378B",
        OnPrimaryContainer = "#EADDFF",
        Secondary = "#CCC2DC",
        OnSecondary = "#332D41",
        SecondaryContainer = "#4A4458",
        OnSecondaryContainer = "#E8DEF8",
        Tertiary = "#EFB8C8",
        OnTertiary = "#492532",
        TertiaryContainer = "#633B48",
        OnTertiaryContainer = "#FFD8E4",
        Error = "#F2B8B5",
        OnError = "#601410",
        ErrorContainer = "#8C1D18",
        OnErrorContainer = "#F9DEDC",
        Success = "#97D5A9",
        OnSuccess = "#00391E",
        SuccessContainer = "#0F5130",
        OnSuccessContainer = "#B2F1C5",
        Warning = "#F5BC49",
        OnWarning = "#412D00",
        WarningContainer = "#5E4200",
        OnWarningContainer = "#FFDEA6",
        Info = "#94CCFF",
        OnInfo = "#003353",
        InfoContainer = "#004A77",
        OnInfoContainer = "#CDE5FF",
        Surface = "#141218",
        OnSurface = "#E6E0E9",
        SurfaceVariant = "#49454F",
        OnSurfaceVariant = "#CAC4D0",
        OnSurfaceVariant2 = "#AFAAB6",
        SurfaceContainer = "#211F26",
        SurfaceContainerLowest = "#0F0D13",
        SurfaceContainerLow = "#1D1B20",
        SurfaceContainerHigh = "#2B2930",
        SurfaceContainerHighest = "#36343B",
        // md.sys.color.surface-bright / -dim: neutral24 / neutral6.
        SurfaceBright = "#3B383E",
        SurfaceDim = "#141218",
        // Fixed roles are the same in both modes: tones 90 / 80 / 10 / 30 of each accent palette.
        PrimaryFixed = "#EADDFF",
        PrimaryFixedDim = "#D0BCFF",
        OnPrimaryFixed = "#21005D",
        OnPrimaryFixedVariant = "#4F378B",
        SecondaryFixed = "#E8DEF8",
        SecondaryFixedDim = "#CCC2DC",
        OnSecondaryFixed = "#1D192B",
        OnSecondaryFixedVariant = "#4A4458",
        TertiaryFixed = "#FFD8E4",
        TertiaryFixedDim = "#EFB8C8",
        OnTertiaryFixed = "#31111D",
        OnTertiaryFixedVariant = "#633B48",
        Background = "#141218",
        OnBackground = "#E6E0E9",
        Outline = "#938F99",
        OutlineVariant = "#49454F",
        InverseSurface = "#E6E0E9",
        InverseOnSurface = "#322F35",
        InversePrimary = "#6750A4",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.3)",
        ShadowPenumbra = "rgba(0,0,0,0.15)",
    };
}
