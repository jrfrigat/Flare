using Flare.Abstractions;
using Flare.Theming;
using Flare.Abstractions.Tokens;

namespace Flare.Theme.VisualStudio;

/// <summary>Visual Studio 2026 theme (modern VS shell). Light/dark is a mode; colors come from a palette.</summary>
public sealed class VisualStudioTheme : ITheme
{
    /// <summary>The stable theme id - use this constant to switch themes without a magic string.</summary>

    public const string ThemeId = "visualstudio";

    /// <inheritdoc />

    public string Id => ThemeId;
    public string DisplayName => "Visual Studio 2026";
    public DesignTokens Design => VisualStudioTokens.Design;
    public string DefaultPaletteId => VisualStudioPalettes.Blue.Id;
    public IReadOnlyList<Palette> Palettes => VisualStudioPalettes.All;
    public IPaletteGenerator? PaletteGenerator => VisualStudioRampGenerator.Instance;

    public IReadOnlyList<string> StyleAssets =>
    [
        "_content/Flare.Theme.VisualStudio/css/components.css",
    ];

    // The measured VS 2026 chrome and focus colors differ between the light and dark shells.
    public IReadOnlyDictionary<string, string>? ExtendedDarkOverride => VisualStudioTokens.DarkExtended;
}

/// <summary>Built-in Visual Studio palettes (VS accent colors).</summary>
public static class VisualStudioPalettes
{
    /// <summary>Palette id for <c>Blue</c> (<c>vs-blue</c>); switch palettes without a magic string.</summary>
    public const string BlueId = "vs-blue";
    /// <summary>Palette id for <c>Purple</c> (<c>vs-purple</c>); switch palettes without a magic string.</summary>
    public const string PurpleId = "vs-purple";
    /// <summary>Palette id for <c>Teal</c> (<c>vs-teal</c>); switch palettes without a magic string.</summary>
    public const string TealId = "vs-teal";
    /// <summary>Palette id for <c>Green</c> (<c>vs-green</c>); switch palettes without a magic string.</summary>
    public const string GreenId = "vs-green";
    /// <summary>Palette id for <c>Amber</c> (<c>vs-amber</c>); switch palettes without a magic string.</summary>
    public const string AmberId = "vs-amber";

    /// <summary>Source label for grouping Visual Studio palettes in pickers.</summary>
    public const string SourceName = "Visual Studio";

    // The measured VS 2026 dark chrome. The theme's dark map names palette roles, so a foreign
    // palette recolors the shell; the built-in palettes carry these exact values. ChromeAccent is
    // deliberately absent: it stays var(--flare-color-primary), so it follows every palette.
    internal static readonly IReadOnlyDictionary<string, string> PaletteDarkTokens = new Dictionary<string, string>
    {
        [VisualStudioCssVars.ChromeTitleBar] = "#1C1C1C",
        [VisualStudioCssVars.ChromeCommandBar] = "#262626",
        [VisualStudioCssVars.ChromeCommandWell] = "#333333",
        [VisualStudioCssVars.ChromeCommandWellBorder] = "#353535",
        [VisualStudioCssVars.ChromeTabStrip] = "#262626",
        [VisualStudioCssVars.ChromeTabActive] = "#282828",
        [VisualStudioCssVars.ChromeEditor] = "#1E1E1E",
        [VisualStudioCssVars.ChromeBreadcrumb] = "#2B2B2B",
        [VisualStudioCssVars.ChromeBreadcrumbEdge] = "#2E2E2E",
        [VisualStudioCssVars.ChromeToolWindow] = "#282828",
        [VisualStudioCssVars.ChromeToolTab] = "#282828",
        [VisualStudioCssVars.ChromeField] = "#353535",
        [VisualStudioCssVars.ChromeBottomPanel] = "#1C1C1C",
        [VisualStudioCssVars.ChromeBottomTabUnderline] = "#404040",
        [VisualStudioCssVars.ChromeStatusBar] = "#141414",
        [VisualStudioCssVars.ChromeBarEdge] = "#0E0E0E",
        [VisualStudioCssVars.ChromeDivider] = "#3D3D3D",
        [VisualStudioCssVars.ChromeOutline] = "#454545",
        [VisualStudioCssVars.ChromeMenu] = "#2C2C2C",
        [VisualStudioCssVars.ChromeHover] = "#383838",
        [VisualStudioCssVars.ChromeMenuBarHover] = "#292929",
        [VisualStudioCssVars.ChromeText] = "#FFFFFF",
        [VisualStudioCssVars.ChromeTextSecondary] = "#CCCCCC",
        [VisualStudioCssVars.ChromeTextDisabled] = "#858585",
        [VisualStudioCssVars.ChromeScrollbarThumb] = "#9D9D9D",
        [VisualStudioCssVars.ChromeScrollbarTrack] = "#282828",
    };

    /// <summary>The default Visual Studio blue palette -- light + dark.</summary>
    public static readonly Palette Blue = new()
    {
        Id = BlueId,
        Name = "VS Blue",
        Source = SourceName,
        Light = VisualStudioTokens.LightColors,
        Dark = VisualStudioTokens.DarkColors,
        DarkTokens = PaletteDarkTokens,
    };

    private static Palette Brand(string id, string name, string seed) =>
        PaletteFactory.Brand(id, name, VisualStudioTokens.LightColors, VisualStudioTokens.DarkColors, seed, SourceName)
            with { DarkTokens = PaletteDarkTokens };

    /// <summary>The classic Visual Studio brand purple.</summary>
    public static readonly Palette Purple = Brand(PurpleId, "VS Purple", "#68217A");
    /// <summary>The classic VS 2017 teal accent.</summary>
    public static readonly Palette Teal = Brand(TealId, "VS Teal", "#007E7E");
    /// <summary>.NET / build green.</summary>
    public static readonly Palette Green = Brand(GreenId, "VS Green", "#16825D");
    /// <summary>Warm amber accent.</summary>
    public static readonly Palette Amber = Brand(AmberId, "VS Amber", "#CA5010");

    /// <summary>All built-in Visual Studio palettes.</summary>
    public static IReadOnlyList<Palette> All => [Blue, Purple, Teal, Green, Amber];
}
