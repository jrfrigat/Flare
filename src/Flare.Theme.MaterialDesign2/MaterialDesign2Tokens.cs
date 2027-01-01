using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;

namespace Flare.Theme.MaterialDesign2;

/// <summary>
/// Every Material Design 2 design token: typography, shape, motion, state, elevation and each
/// component family, plus the light and dark Material 2 color schemes.
/// <para>
/// Self-contained: Material 2 predates Material 3 and shares none of its opinions - not the tonal
/// color roles, not the pill shapes, not surface-tint elevation - so it states all of its own values
/// rather than inheriting a set and overriding parts of it.
/// </para>
/// </summary>
internal static class MaterialDesign2Tokens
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

    /// <summary>The complete Material Design 2 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = new()
    {
        AppBar = MaterialDesign2TokensTokenData.AppBar,
        Breadcrumb = MaterialDesign2TokensTokenData.Breadcrumb,
        DateTimePicker = MaterialDesign2TokensTokenData.DateTimePicker,
        FileUpload = MaterialDesign2TokensTokenData.FileUpload,
        Form = MaterialDesign2TokensTokenData.Form,
        Layout = MaterialDesign2TokensTokenData.Layout,
        Link = MaterialDesign2TokensTokenData.Link,
        Otp = MaterialDesign2TokensTokenData.Otp,
        Picker = MaterialDesign2TokensTokenData.Picker,
        Scrim = MaterialDesign2TokensTokenData.Scrim,
        Touch = MaterialDesign2TokensTokenData.Touch,
        ScrollTop = MaterialDesign2TokensTokenData.ScrollTop,
        PageHeader = MaterialDesign2TokensTokenData.PageHeader,
        Skeleton = MaterialDesign2TokensTokenData.Skeleton,
        Icon = MaterialDesign2TokensTokenData.Icon,
        Stripe = MaterialDesign2TokensTokenData.Stripe,
        Splitter = MaterialDesign2TokensTokenData.Splitter,
        Table = MaterialDesign2TokensTokenData.Table,
        TimePicker = MaterialDesign2TokensTokenData.TimePicker,
        Spacing = MaterialDesign2TokensTokenData.Spacing,
        Border = MaterialDesign2TokensTokenBase.Border,
        Scrollbar = MaterialDesign2TokensTokenData.Scrollbar,
        Switch = MaterialDesign2TokensTokenData.Switch,
        DataGrid = MaterialDesign2TokensTokenData.DataGrid,
        Overlay = MaterialDesign2TokensTokenData.Overlay,
        Drag = MaterialDesign2TokensTokenBase.Drag,
        Rating = MaterialDesign2TokensTokenData.Rating,
        Pagination = MaterialDesign2TokensTokenData.Pagination,
        Timeline = MaterialDesign2TokensTokenData.Timeline,
        Stepper = MaterialDesign2TokensTokenData.Stepper,
        Tree = MaterialDesign2TokensTokenData.Tree,
        Calendar = MaterialDesign2TokensTokenData.Calendar,
        Slider = MaterialDesign2TokensTokenData.Slider,
        Dialog = MaterialDesign2TokensTokenBase.Dialog,
        Drawer = MaterialDesign2TokensTokenBase.Drawer,
        Snackbar = MaterialDesign2TokensTokenBase.Snackbar,
        Nav = MaterialDesign2TokensTokenData.Nav,
        BottomNav = MaterialDesign2TokensTokenData.BottomNav,
        Layer = MaterialDesign2TokensTokenData.Layer,
        TableOfContents = MaterialDesign2TokensTokenData.TableOfContents,
        ColorPicker = MaterialDesign2TokensTokenData.ColorPicker,
        // A 2px ring, not the 3px Material 3 widened it to.
        FocusRing = "2px solid var(--flare-color-primary)",
        Typography = MaterialDesign2TokensTokenBase.Typography,
        Shape = MaterialDesign2TokensTokenData.Shape,
        Elevation = MaterialDesign2TokensTokenData.Elevation,
        Motion = MaterialDesign2TokensTokenData.Motion,
        State = MaterialDesign2TokensTokenData.State,
        Badge = MaterialDesign2TokensTokenData.Badge,
        Alert = MaterialDesign2TokensTokenData.Alert,
        EmptyState = MaterialDesign2TokensTokenData.EmptyState,
        Button = MaterialDesign2TokensTokenData.Button,
        ButtonGroup = MaterialDesign2TokensTokenData.ButtonGroup,
        SplitButton = MaterialDesign2TokensTokenData.SplitButton,
        MenuButton = MaterialDesign2TokensTokenData.MenuButton,
        ToggleButton = MaterialDesign2TokensTokenData.ToggleButton,
        Fab = MaterialDesign2TokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        Menu = MaterialDesign2TokensTokenBase.Menu,
        List = MaterialDesign2TokensTokenData.List,
        Accordion = MaterialDesign2TokensTokenData.Accordion,
        Collapse = MaterialDesign2TokensTokenData.Collapse,
        Checkbox = MaterialDesign2TokensTokenData.Checkbox,
        Radio = MaterialDesign2TokensTokenData.Radio,
        Chip = MaterialDesign2TokensTokenData.Chip,
        Tabs = MaterialDesign2TokensTokenData.Tabs,
        // M2 has no carousel; Flare's extension sits on the plain surface with the theme's 4px
        // small/medium shape (the record's default radius already resolves to it) and flat arrows.
        Carousel = new()
        {
            Background = "var(--flare-color-surface)",
            ArrowBlur = "0",
        },
        // M2 cards: a raised card rests at 1dp and lifts to the spec's 4dp hover; the 8dp step is the
        // picked-up (dragged) card, which Flare does not model. Outlined cards stay at 0dp on a 1px
        // 12% on-surface stroke; 16px inner padding on raw-content cards. Variant bg roles come from
        // the base CardTokens.
        Card = new()
        {
            ElevationHover = "var(--flare-elevation-3)",
            OutlinedBorder = "1px solid var(--flare-color-outline-variant)",
            PaddingTop = "16px",
            PaddingRight = "16px",
            PaddingBottom = "16px",
            PaddingLeft = "16px",
            // Neutral baseline members, carried explicitly.
            FilledBorder = "none",
            // Material 2 has an elevated card and an outlined one, and the outlined card rests at 0dp
            // (spec "Outlined cards"). A text card has no container, so no shadow either.
            FilledElevation = "var(--flare-elevation-1)",
            TonalElevation = "var(--flare-elevation-1)",
            // Only the elevated card lifts on hover; the others keep their resting shadow.
            OutlinedElevationHover = "none",
            TonalElevationHover = "var(--flare-elevation-1)",
            FocusRing = "var(--flare-focus-ring)",
            ContentPadding = "16px",
            HeaderPadding = "16px 16px 0 16px",
            FooterPadding = "8px 16px 16px 16px",
            ActionsPadding = "8px 16px 16px 16px",
            ActionsGap = "8px",
            MediaRadius = "0",
        },
        // The Material 2 divider page states no inset value; the group's 16px default applies until the
        // theme's own fidelity task finds a spec value that differs.
        Divider = new(),
        Input = MaterialDesign2TokensTokenData.Input,
        Chart = MaterialDesign2TokensTokenData.Chart,
        Gauge = MaterialDesign2TokensTokenData.Gauge,
        Progress = MaterialDesign2TokensTokenData.Progress,
        // Popover / dropdown panels use the medium shape (Snackbar/Dialog/Nav already match defaults).
        Popover = MaterialDesign2TokensTokenBase.Popover,
        Tooltip = MaterialDesign2TokensTokenBase.Tooltip,
        Avatar = MaterialDesign2TokensTokenData.Avatar,
        Extended = Extended,
    };

    // ---- Color schemes: the Material Design 2 baseline palette. ----
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#6200EE",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#3700B3",        // MD2 primaryVariant
        OnPrimaryContainer = "#FFFFFF",
        Secondary = "#03DAC6",
        OnSecondary = "#000000",
        SecondaryContainer = "#018786",      // MD2 secondaryVariant
        OnSecondaryContainer = "#FFFFFF",
        Tertiary = "#018786",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#B2DFDB",
        OnTertiaryContainer = "#00201E",
        Error = "#B00020",
        OnError = "#FFFFFF",
        ErrorContainer = "#FDE7E9",
        OnErrorContainer = "#5F0014",
        Success = "#2E7D32",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#C8E6C9",
        OnSuccessContainer = "#0A3D0C",
        Warning = "#ED6C02",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFE0B2",
        OnWarningContainer = "#4A2700",
        Info = "#0288D1",
        OnInfo = "#FFFFFF",
        InfoContainer = "#B3E5FC",
        OnInfoContainer = "#013654",
        Surface = "#FFFFFF",
        OnSurface = "#212121",
        SurfaceVariant = "#F5F5F5",
        OnSurfaceVariant = "#616161",
        OnSurfaceVariant2 = "#6B6B6B",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#FAFAFA",
        SurfaceContainer = "#F5F5F5",
        SurfaceContainerHigh = "#EEEEEE",
        SurfaceContainerHighest = "#E0E0E0",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#E0E0E0",
        PrimaryFixed = "#3700B3",
        PrimaryFixedDim = "#BB86FC",
        OnPrimaryFixed = "#FFFFFF",
        OnPrimaryFixedVariant = "#FFFFFF",
        SecondaryFixed = "#018786",
        SecondaryFixedDim = "#03DAC6",
        OnSecondaryFixed = "#FFFFFF",
        OnSecondaryFixedVariant = "#FFFFFF",
        TertiaryFixed = "#B2DFDB",
        TertiaryFixedDim = "#03DAC6",
        OnTertiaryFixed = "#00201E",
        OnTertiaryFixedVariant = "#00201E",
        // The baseline background AND surface are both #FFFFFF: in this language a card is told apart
        // from the page it sits on by its shadow, not by a different grey.
        Background = "#FFFFFF",
        OnBackground = "#212121",
        Outline = "#757575",
        OutlineVariant = "#E0E0E0",
        InverseSurface = "#323232",
        InverseOnSurface = "#FFFFFF",
        InversePrimary = "#BB86FC",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.2)",
        ShadowPenumbra = "rgba(0,0,0,0.14)",
    };

    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#BB86FC",
        OnPrimary = "#000000",
        PrimaryContainer = "#3700B3",
        OnPrimaryContainer = "#FFFFFF",
        Secondary = "#03DAC6",
        OnSecondary = "#000000",
        SecondaryContainer = "#00504D",
        OnSecondaryContainer = "#B2FFF5",
        Tertiary = "#03DAC6",
        OnTertiary = "#000000",
        TertiaryContainer = "#00504D",
        OnTertiaryContainer = "#B2FFF5",
        Error = "#CF6679",
        OnError = "#000000",
        ErrorContainer = "#8C1D2A",
        OnErrorContainer = "#FFDAD6",
        Success = "#81C784",
        OnSuccess = "#00390A",
        SuccessContainer = "#1B5E20",
        OnSuccessContainer = "#C8E6C9",
        Warning = "#FFB74D",
        OnWarning = "#3E2500",
        WarningContainer = "#6D3B00",
        OnWarningContainer = "#FFE0B2",
        Info = "#4FC3F7",
        OnInfo = "#00344D",
        InfoContainer = "#014A6B",
        OnInfoContainer = "#B3E5FC",
        Surface = "#121212",
        // 87% white over #121212 - the dark high-emphasis level, mirroring #212121 on the light side.
        // #E6E1E5 is Material 3's dark on-surface and had been carried in from the reference package.
        OnSurface = "#E0E0E0",
        SurfaceVariant = "#2C2C2C",
        OnSurfaceVariant = "#BDBDBD",
        OnSurfaceVariant2 = "#A3A3A3",
        SurfaceContainerLowest = "#0D0D0D",
        SurfaceContainerLow = "#1E1E1E",
        SurfaceContainer = "#242424",
        SurfaceContainerHigh = "#2C2C2C",
        SurfaceContainerHighest = "#333333",
        SurfaceBright = "#333333",
        SurfaceDim = "#121212",
        PrimaryFixed = "#3700B3",
        PrimaryFixedDim = "#BB86FC",
        OnPrimaryFixed = "#FFFFFF",
        OnPrimaryFixedVariant = "#FFFFFF",
        SecondaryFixed = "#018786",
        SecondaryFixedDim = "#03DAC6",
        OnSecondaryFixed = "#FFFFFF",
        OnSecondaryFixedVariant = "#FFFFFF",
        TertiaryFixed = "#B2DFDB",
        TertiaryFixedDim = "#03DAC6",
        OnTertiaryFixed = "#00201E",
        OnTertiaryFixedVariant = "#00201E",
        Background = "#121212",
        OnBackground = "#E0E0E0",
        Outline = "#8A8A8A",
        OutlineVariant = "#3A3A3A",
        InverseSurface = "#E0E0E0",
        InverseOnSurface = "#121212",
        InversePrimary = "#6200EE",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.2)",
        ShadowPenumbra = "rgba(0,0,0,0.14)",
    };
}
