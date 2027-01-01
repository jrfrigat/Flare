using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.VisualStudio;

/// <summary>
/// Design tokens for the "Visual Studio 2026" theme - the modern VS shell look: neutral gray
/// surfaces layered editor/tool-window/tab-strip, Segoe UI type, tight 4px geometry, the measured
/// #9184EE accent in dark and flat shadows. The signature document-tab gap and active-tab selection
/// live in the theme-scoped CSS (wwwroot/css/components/tabs.css), driven by these tokens and the
/// `--flare-vs-chrome-*` roles.
/// </summary>
internal class VisualStudioTokens
{
    /// <summary>Theme-specific extras (VS chrome hooks consumed by the scoped CSS and by hosts).</summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // VS focus ring color used by the scoped button/input CSS.
        [VisualStudioCssVars.Focus] = "var(--flare-color-primary)",

        // The checkbox, radio and menu focus rings inherited from Fluent 2 name these, and this map
        // replaces Fluent's rather than extending it.
        [FluentCssVars.FocusStrokeColor] = "#000000",
        [FluentCssVars.FocusStrokeOuter] = "#FFFFFF",

        // Tabs - VS 2026 "flowing" document tabs, consumed by the theme-scoped tabs.css.
        [VisualStudioCssVars.TabGap] = "2px",
        [VisualStudioCssVars.TabStripBg] = "var(--flare-vs-chrome-tab-strip)",
        // Rounded top corners so the strip flows around the active/hovered tab (wrap-around).
        [VisualStudioCssVars.TabRadius] = "var(--flare-shape-large)",
        [VisualStudioCssVars.TabActiveBg] = "var(--flare-vs-chrome-tab-active)",

        // VS 2026 chrome surfaces. Light mode names the existing light scheme roles, so the palette
        // above stays valid; DarkExtended below replaces them with the measured VS 2026 values.
        [VisualStudioCssVars.ChromeTitleBar] = "var(--flare-color-surface-container-low)",
        [VisualStudioCssVars.ChromeCommandBar] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeCommandWell] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeCommandWellBorder] = "var(--flare-color-outline)",
        [VisualStudioCssVars.ChromeTabStrip] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeTabActive] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeEditor] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeBreadcrumb] = "var(--flare-color-surface-container-low)",
        [VisualStudioCssVars.ChromeBreadcrumbEdge] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeToolWindow] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeToolTab] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeField] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeBottomPanel] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeBottomTabUnderline] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeStatusBar] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeBarEdge] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeDivider] = "var(--flare-color-outline-variant)",
        [VisualStudioCssVars.ChromeOutline] = "var(--flare-color-outline)",
        [VisualStudioCssVars.ChromeMenu] = "var(--flare-color-surface-container)",
        [VisualStudioCssVars.ChromeHover] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeMenuBarHover] = "var(--flare-color-surface-container-high)",
        [VisualStudioCssVars.ChromeAccent] = "var(--flare-color-primary)",
        [VisualStudioCssVars.ChromeText] = "var(--flare-color-on-surface)",
        [VisualStudioCssVars.ChromeTextSecondary] = "var(--flare-color-on-surface-variant)",
        [VisualStudioCssVars.ChromeTextDisabled] = "var(--flare-color-on-surface-variant2)",
        [VisualStudioCssVars.ChromeScrollbarThumb] = "var(--flare-color-on-surface-variant2)",
        [VisualStudioCssVars.ChromeScrollbarTrack] = "var(--flare-color-surface)",
        [VisualStudioCssVars.ChromeSearchRadius] = "var(--flare-shape-large)",

    };

    /// <summary>The complete Visual Studio 2026 design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = FluentUI2Tokens.Design with
    {
        FocusRing = "1px solid var(--flare-color-primary)",
        Typography = VisualStudioTokensTokenBase.Typography,
        Shape = VisualStudioTokensTokenData.Shape,
        Spacing = VisualStudioTokensTokenData.Spacing,
        Scrollbar = VisualStudioTokensTokenData.Scrollbar,
        Elevation = VisualStudioTokensTokenBase.Elevation,
        Motion = VisualStudioTokensTokenData.Motion,
        State = VisualStudioTokensTokenData.State,
        DataGrid = FluentUI2Tokens.Design.DataGrid with
        {
            RowHeight = "42px",
            HeaderHeight = "42px",
            RowHeightDense = "28px",
            HeaderHeightDense = "28px",
        },
        Badge = VisualStudioTokensTokenData.Badge,
        Alert = VisualStudioTokensTokenData.Alert,
        EmptyState = VisualStudioTokensTokenData.EmptyState,
        Button = VisualStudioTokensTokenData.Button,
        ButtonGroup = FluentUI2Tokens.Design.ButtonGroup,
        SplitButton = VisualStudioTokensTokenData.SplitButton,
        MenuButton = VisualStudioTokensTokenData.MenuButton,
        ToggleButton = VisualStudioTokensTokenData.ToggleButton,
        Fab = VisualStudioTokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        List = VisualStudioTokensTokenData.List,
        Menu = VisualStudioTokensTokenBase.Menu,
        Checkbox = VisualStudioTokensTokenData.Checkbox,
        Radio = VisualStudioTokensTokenData.Radio,
        Chip = VisualStudioTokensTokenData.Chip,
        Tabs = VisualStudioTokensTokenData.Tabs,
        Slider = VisualStudioTokensTokenData.Slider,
        Switch = VisualStudioTokensTokenData.Switch,
        Card = VisualStudioTokensTokenData.Card,
        Divider = VisualStudioTokensTokenData.Divider,
        Input = VisualStudioTokensTokenData.Input,
        Progress = VisualStudioTokensTokenData.Progress,
        Nav = VisualStudioTokensTokenData.Nav,
        Pagination = VisualStudioTokensTokenData.Pagination,
        Tree = VisualStudioTokensTokenData.Tree,
        // The dialog and the snackbar are tool-window panels on the measured chrome surface; the
        // Fluent record's background points at a Fluent-only variable this theme does not declare.
        Dialog = FluentUI2Tokens.Design.Dialog with { Radius = "var(--flare-shape-large)", Bg = "var(--flare-vs-chrome-tool-window)" },
        Popover = FluentUI2Tokens.Design.Popover with { Radius = "var(--flare-shape-large)", Shadow = "var(--flare-elevation-3)" },
        Snackbar = FluentUI2Tokens.Design.Snackbar with { Radius = "var(--flare-shape-small)", Bg = "var(--flare-vs-chrome-tool-window)" },
        // The carousel is a Flare extension on the tool-window chrome: a measured IDE panel with a
        // ChromeOutline frame on the arrows and the accent on the selected dot. It overrides the
        // Fluent record, whose foreground variable this theme does not declare.
        Carousel = FluentUI2Tokens.Design.Carousel with
        {
            Radius = "var(--flare-shape-large)",
            Background = "var(--flare-vs-chrome-tool-window)",
            ArrowSize = "var(--flare-spacing-16)",
            ArrowBackground = "var(--flare-vs-chrome-tool-window)",
            ArrowBackgroundHover = "var(--flare-vs-chrome-hover)",
            ArrowColor = "var(--flare-vs-chrome-text)",
            ArrowBorder = "1px solid var(--flare-vs-chrome-outline)",
            ArrowBlur = "0",
            DotsGap = "var(--flare-spacing-4)",
            DotActiveBackground = "var(--flare-color-primary)",
        },
        // The drawer toggle keeps the burger this theme drew before the Fluent record took the Hamburger's size and shape.
        Layout = FluentUI2Tokens.Design.Layout with { AppBarToggleSize = "36px", AppBarToggleGlyphWidth = "18px", AppBarToggleGlyphHeight = "14px", AppBarToggleBarThickness = "2px", AppBarToggleRadius = "var(--flare-shape-full)", AppBarBg = "var(--flare-color-surface)" },
        // The Fluent bar names a Fluent-only background variable this theme does not declare; the IDE
        // chrome sits on the surface role instead.
        AppBar = FluentUI2Tokens.Design.AppBar with { Bg = "var(--flare-color-surface)" },
        // The Fluent record darkens the pressed grip through a Fluent-only variable this theme does not
        // declare. Hover is the IDE's neutral chrome hover, not the Fluent accent wash; the resizable
        // handle reads the same token.
        Splitter = FluentUI2Tokens.Design.Splitter with
        {
            GripPressedColor = "var(--flare-splitter-grip-color)",
            HoverColor = "var(--flare-vs-chrome-hover)",
        },
        Extended = Extended,
    };

    // Visual Studio 2026 light scheme: neutral gray shell surfaces + the VS blue accent.
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#005FB8",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#CFE4FB",
        OnPrimaryContainer = "#003A70",
        Secondary = "#5A5A5A",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#E9E9EC",
        OnSecondaryContainer = "#1E1E1E",
        Tertiary = "#68217A",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#F0E0F4",
        OnTertiaryContainer = "#3B0B47",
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
        Info = "#005FB8",
        OnInfo = "#FFFFFF",
        InfoContainer = "#D6E8FB",
        OnInfoContainer = "#003A70",
        // Editor surface = white; shell surfaces layer up in neutral gray.
        Surface = "#FFFFFF",
        OnSurface = "#1E1E1E",
        SurfaceVariant = "#EEEEF2",
        // #6B6B6B, not the measured #6E6E6E: secondary text on SurfaceVariant has to clear 4.5:1
        // (4.61 measured), and the panel header reads that pair.
        OnSurfaceVariant = "#6B6B6B",
        OnSurfaceVariant2 = "#9C9DA4",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#F5F5F7",
        SurfaceContainer = "#EEEEF2",
        SurfaceContainerHigh = "#E4E4E8",
        SurfaceContainerHighest = "#DADADE",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#DADADE",
        PrimaryFixed = "#CFE4FB",
        PrimaryFixedDim = "#3794FF",
        OnPrimaryFixed = "#003A70",
        OnPrimaryFixedVariant = "#003A70",
        SecondaryFixed = "#E9E9EC",
        SecondaryFixedDim = "#A8A8AC",
        OnSecondaryFixed = "#1E1E1E",
        OnSecondaryFixedVariant = "#1E1E1E",
        TertiaryFixed = "#F0E0F4",
        TertiaryFixedDim = "#C58FD6",
        OnTertiaryFixed = "#3B0B47",
        OnTertiaryFixedVariant = "#3B0B47",
        Background = "#F5F5F7",
        OnBackground = "#1E1E1E",
        Outline = "#CCCEDB",
        OutlineVariant = "#E4E4E8",
        InverseSurface = "#2D2D30",
        InverseOnSurface = "#F1F1F1",
        InversePrimary = "#9CCBF5",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.16)",
        ShadowPenumbra = "rgba(0,0,0,0.10)",
    };

    // Visual Studio 2026 dark scheme: measured chrome surfaces (#1C1C1C/#262626/#282828/#1E1E1E),
    // #3D3D3D separators, #454545 outlines and the #9184EE purple accent.
    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#9184EE",
        OnPrimary = "#1C1C1C",
        PrimaryContainer = "#3B3168",
        OnPrimaryContainer = "#E8E2FF",
        Secondary = "#CCCCCC",
        OnSecondary = "#1C1C1C",
        SecondaryContainer = "#3D3D3D",
        OnSecondaryContainer = "#FFFFFF",
        Tertiary = "#C58FD6",
        OnTertiary = "#3B0B47",
        TertiaryContainer = "#522463",
        OnTertiaryContainer = "#F0E0F4",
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
        Info = "#9184EE",
        OnInfo = "#1C1C1C",
        InfoContainer = "#3B3168",
        OnInfoContainer = "#E8E2FF",
        // Editor #1E1E1E; tool window #282828; command bar/tab strip #262626; menu #2C2C2C;
        // status bar #141414; title bar/menu bar #1C1C1C.
        Surface = "#1E1E1E",
        OnSurface = "#FFFFFF",
        SurfaceVariant = "#282828",
        OnSurfaceVariant = "#CCCCCC",
        OnSurfaceVariant2 = "#858585",
        SurfaceContainerLowest = "#141414",
        SurfaceContainerLow = "#262626",
        SurfaceContainer = "#2C2C2C",
        SurfaceContainerHigh = "#383838",
        SurfaceContainerHighest = "#3D3D3D",
        SurfaceBright = "#383838",
        SurfaceDim = "#1E1E1E",
        PrimaryFixed = "#CFE4FB",
        PrimaryFixedDim = "#3794FF",
        OnPrimaryFixed = "#003A70",
        OnPrimaryFixedVariant = "#003A70",
        SecondaryFixed = "#E9E9EC",
        SecondaryFixedDim = "#A8A8AC",
        OnSecondaryFixed = "#1E1E1E",
        OnSecondaryFixedVariant = "#1E1E1E",
        TertiaryFixed = "#F0E0F4",
        TertiaryFixedDim = "#C58FD6",
        OnTertiaryFixed = "#3B0B47",
        OnTertiaryFixedVariant = "#3B0B47",
        Background = "#1C1C1C",
        OnBackground = "#FFFFFF",
        Outline = "#454545",
        OutlineVariant = "#3D3D3D",
        InverseSurface = "#F1F1F1",
        InverseOnSurface = "#1C1C1C",
        InversePrimary = "#005FB8",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.45)",
        ShadowPenumbra = "rgba(0,0,0,0.30)",
    };

    /// <summary>Dark-mode override of the focus ring color and chrome surfaces.</summary>
    internal static readonly IReadOnlyDictionary<string, string> DarkExtended = BuildDarkExtended();

    private static IReadOnlyDictionary<string, string> BuildDarkExtended()
    {
        // The measured VS 2026 dark chrome values live in the Visual Studio palettes' DarkTokens, so
        // a foreign palette recolors the shell through the roles named below. The theme keeps only
        // the focus flip, which is the language, not a palette role.
        return new Dictionary<string, string>(Extended)
        {
            [FluentCssVars.FocusStrokeColor] = "#FFFFFF",
            [FluentCssVars.FocusStrokeOuter] = "#000000",
        };
    }
}
