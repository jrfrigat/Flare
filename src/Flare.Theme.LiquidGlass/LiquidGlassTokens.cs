using Flare.Abstractions.Tokens;
using Flare.Abstractions.Tokens.Components;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Theme.LiquidGlass;

/// <summary>
/// Design tokens for the "Liquid Glass" theme - Apple's "liquid glass" look: translucent tinted
/// surfaces, the SF Pro type stack, a #007AFF accent, generous continuous corner radii (capsule
/// buttons), the green iOS switch and soft diffuse shadows. The glass material (tints, specular
/// sheen, lensing rim) lives in the scoped component CSS (wwwroot/css), driven by these tokens.
/// It deliberately avoids backdrop-filter for performance.
/// </summary>
internal class LiquidGlassTokens
{
    /// <summary>Theme-specific extras: translucent fills + blur hooks consumed by the scoped glass CSS.</summary>
    public static readonly Dictionary<string, string> Extended = new()
    {
        // Palette-facing: the glow and the frosted fills follow the palette roles by default. The
        // exact iOS values live in the LiquidGlass palettes, so the built-in look is unchanged while
        // a foreign palette recolors the glass.
        [LiquidGlassCssVars.Glow] = "color-mix(in srgb, var(--flare-color-primary) 35%, transparent)",
        [LiquidGlassCssVars.Tint] = "color-mix(in srgb, var(--flare-color-surface) 74%, transparent)",
        [LiquidGlassCssVars.TintStrong] = "color-mix(in srgb, var(--flare-color-surface) 88%, transparent)",
        [LiquidGlassCssVars.ContentTint] = "color-mix(in srgb, var(--flare-color-surface) 96%, transparent)",
        // Theme language: the specular rim/sheen and the float shadow are the glass material itself,
        // not a palette role. A palette may override them, but the default stays exact.
        [LiquidGlassCssVars.ContentSheen] = "rgba(255,255,255,0.22)",
        [LiquidGlassCssVars.Rim] = "rgba(255,255,255,0.75)",
        [LiquidGlassCssVars.RimLow] = "rgba(255,255,255,0.30)",
        [LiquidGlassCssVars.Edge] = "rgba(255,255,255,0.50)",
        [LiquidGlassCssVars.Sheen] = "rgba(255,255,255,0.55)",
        [LiquidGlassCssVars.Shadow] = "0 8px 30px rgba(0,0,0,0.12)",
        // The card's whole glass shadow: the lensing rim top and bottom plus the float. One value for
        // every card state; the typed Card elevation tokens name it so a hover or press cannot strip
        // the rim. It reads the mode-specific rim and shadow variables, so light and dark both work.
        [LiquidGlassCssVars.CardGlass] =
            "inset 0 1px 1px var(--flare-liquid-rim), inset 0 -1px 1px var(--flare-liquid-rim-low), var(--flare-liquid-shadow)",

        // Card + input backgrounds are palette-facing translucent fills; the exact iOS values live in
        // the palettes. Geometry (radius/border) moves to the typed records below.
        ["--flare-card-elevated-bg"] = "color-mix(in srgb, var(--flare-color-surface) 80%, transparent)",
        ["--flare-card-filled-bg"] = "color-mix(in srgb, var(--flare-color-surface) 80%, transparent)",
        ["--flare-card-outlined-bg"] = "color-mix(in srgb, var(--flare-color-surface) 70%, transparent)",
        ["--flare-card-tonal-bg"] = "color-mix(in srgb, var(--flare-color-surface) 70%, transparent)",
        // Input = iOS translucent gray fill (the borderless/rounded geometry is on InputTokens).
        ["--flare-input-bg"] =
            "color-mix(in srgb, var(--flare-color-on-surface-variant2) 12%, transparent)",
    };

    /// <summary>The complete Liquid Glass design tokens. Use this as the base for custom themes.</summary>
    public static readonly DesignTokens Design = MaterialDesign3Tokens.Design with
    {
        FocusRing = "2px solid var(--flare-color-primary)",
        Typography = LiquidGlassTokensTokenBase.Typography,
        Shape = LiquidGlassTokensTokenData.Shape,
        Spacing = LiquidGlassTokensTokenData.Spacing,
        Elevation = LiquidGlassTokensTokenData.Elevation,
        Motion = LiquidGlassTokensTokenData.Motion,
        State = LiquidGlassTokensTokenData.State,
        DataGrid = MaterialDesign3Tokens.Design.DataGrid with
        {
            RowHeight = "44px",
            HeaderHeight = "44px",
            RowHeightDense = "28px",
            HeaderHeightDense = "28px",
        },
        Badge = LiquidGlassTokensTokenData.Badge,
        Alert = LiquidGlassTokensTokenData.Alert,
        EmptyState = LiquidGlassTokensTokenData.EmptyState,
        Button = LiquidGlassTokensTokenData.Button,
        ButtonGroup = LiquidGlassTokensTokenData.ButtonGroup,
        SplitButton = LiquidGlassTokensTokenData.SplitButton,
        MenuButton = LiquidGlassTokensTokenData.MenuButton,
        ToggleButton = LiquidGlassTokensTokenData.ToggleButton,
        Fab = LiquidGlassTokensTokenData.Fab,
        FabMenu = new FabMenuTokens { ItemHiddenScale = "0.4" },
        List = LiquidGlassTokensTokenData.List,
        Menu = LiquidGlassTokensTokenBase.Menu,
        Checkbox = LiquidGlassTokensTokenData.Checkbox,
        Radio = LiquidGlassTokensTokenData.Radio,
        Chip = LiquidGlassTokensTokenData.Chip,
        Tabs = LiquidGlassTokensTokenData.Tabs,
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
        // The iOS tab bar: the glass chrome, the selected item tinted by the accent and no Material
        // pill. 64px is exactly what the shared item anatomy needs (padding 6+6, indicator 32, gap 4,
        // label 16); the safe area stays reserved beneath it.
        BottomNav = MaterialDesign3Tokens.Design.BottomNav with
        {
            BarHeight = "4rem",
            BarBg = "color-mix(in srgb, var(--flare-color-surface) 90%, transparent)",
            LabelFontWeight = "500",
            BorderColor = "var(--flare-color-surface-variant)",
            ActiveColor = "var(--flare-color-primary)",
            IndicatorBg = "none",
        },
        Switch = LiquidGlassTokensTokenData.Switch,
        Slider = LiquidGlassTokensTokenData.Slider,
        // Card geometry is typed; the translucent variant fills stay mode-specific in Extended.
        Card = MaterialDesign3Tokens.Design.Card with
        {
            Radius = "var(--flare-shape-large)",
            PaddingTop = "16px",
            PaddingRight = "16px",
            PaddingBottom = "16px",
            PaddingLeft = "16px",
            OutlinedBorder = "1px solid var(--flare-liquid-edge)",
            OutlinedBorderHover = "1px solid var(--flare-liquid-edge)",
            OutlinedBorderPressed = "1px solid var(--flare-liquid-edge)",
            // Every variant is the same glass material. The full rim + float sits in the state tokens
            // too, so hover and press keep the lensing instead of replacing it with a Material step.
            Elevation = "var(--flare-liquid-card-glass)",
            ElevationHover = "var(--flare-liquid-card-glass)",
            PressedElevation = "var(--flare-liquid-card-glass)",
            FilledElevation = "var(--flare-liquid-card-glass)",
            FilledElevationHover = "var(--flare-liquid-card-glass)",
            FilledPressedElevation = "var(--flare-liquid-card-glass)",
            OutlinedElevation = "var(--flare-liquid-card-glass)",
            OutlinedElevationHover = "var(--flare-liquid-card-glass)",
            OutlinedPressedElevation = "var(--flare-liquid-card-glass)",
            TonalElevation = "var(--flare-liquid-card-glass)",
            TonalElevationHover = "var(--flare-liquid-card-glass)",
            TonalPressedElevation = "var(--flare-liquid-card-glass)",
        },
        // The rich tooltip keeps its on-surface text and level 3 shadow; the Material record states the spec's.
        Tooltip = MaterialDesign3Tokens.Design.Tooltip with { RichColor = "var(--flare-color-on-surface)", RichShadow = "var(--flare-elevation-3)" },
        Input = LiquidGlassTokensTokenData.Input,
        Progress = LiquidGlassTokensTokenData.Progress,
        Nav = LiquidGlassTokensTokenData.Nav,
        Pagination = LiquidGlassTokensTokenData.Pagination,
        Dialog = MaterialDesign3Tokens.Design.Dialog with { Radius = "var(--flare-shape-extra-large)" },
        Popover = MaterialDesign3Tokens.Design.Popover with { Radius = "var(--flare-shape-large)" },
        Snackbar = MaterialDesign3Tokens.Design.Snackbar with { Radius = "var(--flare-shape-large)" },
        // The carousel is a Flare extension: a glass card surface at the theme's 20px corner. The
        // theme paints glass with gradients and rims, never backdrop-filter, so arrows keep their
        // translucent wash without a compositor pass.
        Carousel = MaterialDesign3Tokens.Design.Carousel with
        {
            Radius = "var(--flare-shape-large)",
            Background = "var(--flare-color-surface)",
            ArrowBlur = "0",
        },
        // The drawer toggle keeps the burger this theme drew before the Material record took the icon button's size.
        Layout = MaterialDesign3Tokens.Design.Layout with { AppBarToggleSize = "36px", AppBarToggleGlyphWidth = "18px", AppBarToggleGlyphHeight = "14px", AppBarToggleBarThickness = "2px" },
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

    // iOS light system colors over a soft tinted backdrop.
    internal static readonly ColorScheme LightColors = new()
    {
        Primary = "#007AFF",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#D6E9FF",
        OnPrimaryContainer = "#003E80",
        Secondary = "#8E8E93",
        OnSecondary = "#FFFFFF",
        SecondaryContainer = "#E9E9EB",
        OnSecondaryContainer = "#1C1C1E",
        Tertiary = "#AF52DE",
        OnTertiary = "#FFFFFF",
        TertiaryContainer = "#F2E4FB",
        OnTertiaryContainer = "#4A1A6B",
        Error = "#FF3B30",
        OnError = "#FFFFFF",
        ErrorContainer = "#FFE2E0",
        OnErrorContainer = "#7A0B04",
        Success = "#34C759",
        OnSuccess = "#FFFFFF",
        SuccessContainer = "#DCF6E3",
        OnSuccessContainer = "#0A3D1B",
        Warning = "#FF9500",
        OnWarning = "#FFFFFF",
        WarningContainer = "#FFEBCC",
        OnWarningContainer = "#5C3600",
        Info = "#5AC8FA",
        OnInfo = "#00344A",
        InfoContainer = "#D4F0FB",
        OnInfoContainer = "#00344A",
        Surface = "#FFFFFF",
        OnSurface = "#1C1C1E",
        SurfaceVariant = "#F2F2F7",
        OnSurfaceVariant = "#6C6C70",
        OnSurfaceVariant2 = "#99999C",
        SurfaceContainerLowest = "#FFFFFF",
        SurfaceContainerLow = "#FBFBFD",
        SurfaceContainer = "#F2F2F7",
        SurfaceContainerHigh = "#E5E5EA",
        SurfaceContainerHighest = "#D1D1D6",
        SurfaceBright = "#FFFFFF",
        SurfaceDim = "#D1D1D6",
        PrimaryFixed = "#D6E9FF",
        PrimaryFixedDim = "#0A84FF",
        OnPrimaryFixed = "#003E80",
        OnPrimaryFixedVariant = "#003E80",
        SecondaryFixed = "#E9E9EB",
        SecondaryFixedDim = "#98989D",
        OnSecondaryFixed = "#1C1C1E",
        OnSecondaryFixedVariant = "#1C1C1E",
        TertiaryFixed = "#F2E4FB",
        TertiaryFixedDim = "#BF5AF2",
        OnTertiaryFixed = "#4A1A6B",
        OnTertiaryFixedVariant = "#4A1A6B",
        Background = "#EEF1F6",
        OnBackground = "#1C1C1E",
        Outline = "#C6C6C8",
        OutlineVariant = "#E5E5EA",
        InverseSurface = "#2C2C2E",
        InverseOnSurface = "#F2F2F7",
        InversePrimary = "#9FCBFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.12)",
        ShadowPenumbra = "rgba(0,0,0,0.08)",
    };

    // iOS dark - near-black backdrop with frosted dark-gray glass.
    internal static readonly ColorScheme DarkColors = new()
    {
        Primary = "#0A84FF",
        OnPrimary = "#FFFFFF",
        PrimaryContainer = "#0A3866",
        OnPrimaryContainer = "#D6E9FF",
        Secondary = "#98989D",
        OnSecondary = "#1C1C1E",
        SecondaryContainer = "#2C2C2E",
        OnSecondaryContainer = "#F2F2F7",
        Tertiary = "#BF5AF2",
        OnTertiary = "#2A0A40",
        TertiaryContainer = "#43205F",
        OnTertiaryContainer = "#F2E4FB",
        Error = "#FF453A",
        OnError = "#4A0700",
        ErrorContainer = "#6E0E06",
        OnErrorContainer = "#FFE2E0",
        Success = "#30D158",
        OnSuccess = "#06330F",
        SuccessContainer = "#0C5121",
        OnSuccessContainer = "#DCF6E3",
        Warning = "#FF9F0A",
        OnWarning = "#3D2600",
        WarningContainer = "#5C3600",
        OnWarningContainer = "#FFEBCC",
        Info = "#64D2FF",
        OnInfo = "#00344A",
        InfoContainer = "#00496B",
        OnInfoContainer = "#D4F0FB",
        Surface = "#1C1C1E",
        OnSurface = "#FFFFFF",
        SurfaceVariant = "#2C2C2E",
        OnSurfaceVariant = "#AEAEB2",
        OnSurfaceVariant2 = "#7B7B7E",
        SurfaceContainerLowest = "#0B0B0C",
        SurfaceContainerLow = "#161618",
        SurfaceContainer = "#1C1C1E",
        SurfaceContainerHigh = "#2C2C2E",
        SurfaceContainerHighest = "#3A3A3C",
        SurfaceBright = "#3A3A3C",
        SurfaceDim = "#1C1C1E",
        PrimaryFixed = "#D6E9FF",
        PrimaryFixedDim = "#0A84FF",
        OnPrimaryFixed = "#003E80",
        OnPrimaryFixedVariant = "#003E80",
        SecondaryFixed = "#E9E9EB",
        SecondaryFixedDim = "#98989D",
        OnSecondaryFixed = "#1C1C1E",
        OnSecondaryFixedVariant = "#1C1C1E",
        TertiaryFixed = "#F2E4FB",
        TertiaryFixedDim = "#BF5AF2",
        OnTertiaryFixed = "#4A1A6B",
        OnTertiaryFixedVariant = "#4A1A6B",
        Background = "#000000",
        OnBackground = "#FFFFFF",
        Outline = "#48484A",
        OutlineVariant = "#38383A",
        InverseSurface = "#F2F2F7",
        InverseOnSurface = "#1C1C1E",
        InversePrimary = "#007AFF",
        Scrim = "#000000",
        Shadow = "#000000",
        ShadowUmbra = "rgba(0,0,0,0.50)",
        ShadowPenumbra = "rgba(0,0,0,0.35)",
    };

    /// <summary>Dark-mode overrides: dark frosted fills + glow.</summary>
    internal static readonly IReadOnlyDictionary<string, string> DarkExtended = BuildDarkExtended();

    private static IReadOnlyDictionary<string, string> BuildDarkExtended()
    {
        return new Dictionary<string, string>(Extended)
        {
            // Palette-facing dark fills: roles here, exact iOS values in the palettes.
            [LiquidGlassCssVars.Glow] = "color-mix(in srgb, var(--flare-color-primary) 40%, transparent)",
            [LiquidGlassCssVars.Tint] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 74%, transparent)",
            [LiquidGlassCssVars.TintStrong] =
                "color-mix(in srgb, var(--flare-color-surface-container-highest) 88%, transparent)",
            [LiquidGlassCssVars.ContentTint] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 97%, transparent)",
            // Theme language: dimmer rim/sheen and the deeper float shadow.
            [LiquidGlassCssVars.ContentSheen] = "rgba(255,255,255,0.07)",
            [LiquidGlassCssVars.Rim] = "rgba(255,255,255,0.28)",
            [LiquidGlassCssVars.RimLow] = "rgba(255,255,255,0.10)",
            [LiquidGlassCssVars.Edge] = "rgba(255,255,255,0.14)",
            [LiquidGlassCssVars.Sheen] = "rgba(255,255,255,0.16)",
            [LiquidGlassCssVars.Shadow] = "0 8px 30px rgba(0,0,0,0.45)",
            ["--flare-card-elevated-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 78%, transparent)",
            ["--flare-card-filled-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 78%, transparent)",
            ["--flare-card-outlined-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-high) 70%, transparent)",
            ["--flare-card-tonal-bg"] =
                "color-mix(in srgb, var(--flare-color-surface-container-highest) 78%, transparent)",
            ["--flare-input-bg"] =
                "color-mix(in srgb, var(--flare-color-on-surface-variant2) 24%, transparent)",
        };
    }
}
