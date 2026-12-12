using Flare.Abstractions;
using Flare.Theming;
using Flare.Abstractions.Tokens;
using Flare.Theme.FluentUI2.Tokens;

namespace Flare.Theme.FluentUI2;

/// <summary>Fluent UI 2 theme (design tokens). Light/dark is a mode; colors come from a palette.</summary>
public sealed class FluentUI2Theme : ITheme
{
    /// <summary>The stable theme id - use this constant to switch themes without a magic string.</summary>

    public const string ThemeId = "fluent2";

    /// <inheritdoc />

    public string Id => ThemeId;
    public string DisplayName => "Fluent UI 2";
    public DesignTokens Design => FluentUI2Tokens.Design;
    public string DefaultPaletteId => Fluent2Palettes.Blue.Id;
    public IReadOnlyList<Palette> Palettes => Fluent2Palettes.All;
    public IPaletteGenerator? PaletteGenerator => Fluent2RampGenerator.Instance;

    public IReadOnlyList<string> StyleAssets =>
    [
        "_content/Flare.Theme.FluentUI2/css/components.css",
    ];

    // Fluent flips a few focus/switch colors in dark mode (mode-specific Extended keys).
    public IReadOnlyDictionary<string, string>? ExtendedDarkOverride => FluentUI2Tokens.DarkExtended;
}

/// <summary>Built-in Fluent UI 2 palettes (Office brand colors).</summary>
public static class Fluent2Palettes
{
    /// <summary>Palette id for <c>Blue</c> (<c>fluent-blue</c>); switch palettes without a magic string.</summary>
    public const string BlueId = "fluent-blue";
    /// <summary>Palette id for <c>Word</c> (<c>fluent-word</c>); switch palettes without a magic string.</summary>
    public const string WordId = "fluent-word";
    /// <summary>Palette id for <c>Excel</c> (<c>fluent-excel</c>); switch palettes without a magic string.</summary>
    public const string ExcelId = "fluent-excel";
    /// <summary>Palette id for <c>PowerPoint</c> (<c>fluent-powerpoint</c>); switch palettes without a magic string.</summary>
    public const string PowerPointId = "fluent-powerpoint";
    /// <summary>Palette id for <c>Teams</c> (<c>fluent-teams</c>); switch palettes without a magic string.</summary>
    public const string TeamsId = "fluent-teams";
    /// <summary>Palette id for <c>Outlook</c> (<c>fluent-outlook</c>); switch palettes without a magic string.</summary>
    public const string OutlookId = "fluent-outlook";
    /// <summary>Palette id for <c>OneNote</c> (<c>fluent-onenote</c>); switch palettes without a magic string.</summary>
    public const string OneNoteId = "fluent-onenote";

    /// <summary>Source label for grouping Fluent palettes in pickers.</summary>
    public const string SourceName = "Fluent UI 2";

    // The exact Fluent spec values for the palette-facing private tokens. They live on the palette,
    // not in the theme's design half: a foreign palette that does not define them gets the theme's
    // role defaults instead. This is what lets any palette recolor Fluent without a manual
    // ComponentColors override while the built-in palettes keep the exact Fluent look.
    internal static readonly IReadOnlyDictionary<string, string> PaletteTokens = new Dictionary<string, string>
    {
        [FluentCssVars.SubtleHover] = "#F5F5F5",
        [FluentCssVars.SubtlePressed] = "#E0E0E0",
        [FluentCssVars.StrokeHover] = "#C7C7C7",
        [FluentCssVars.StrokePressed] = "#B3B3B3",
        [FluentCssVars.Stroke] = "#D1D1D1",
        [FluentCssVars.Stroke2] = "#E0E0E0",
        [FluentCssVars.StrokeAccessibleHover] = "#575757",
        [FluentCssVars.CardBg] = "#FFFFFF",
        [FluentCssVars.CardAltBg] = "#FAFAFA",
        [FluentCssVars.CardHoverLayer] = "rgba(0,0,0,0.04)",
        [FluentCssVars.CardPressedLayer] = "rgba(0,0,0,0.12)",
        [FluentCssVars.SelectedBg] = "#EBEBEB",
        [FluentCssVars.SelectedFg] = "#242424",
        [FluentCssVars.TabFg] = "#424242",
        [FluentCssVars.TabFgHover] = "#242424",
        [FluentCssVars.TabSelectedFg] = "#242424",
        [FluentCssVars.CarouselArrowFg] = "#424242",
        [FluentCssVars.AppBarBg] = "#FFFFFF",
        [FluentCssVars.NeutralBg1] = "#FFFFFF",
        [FluentCssVars.MessageBarInfoBg] = "#F5F5F5",
        [FluentCssVars.MessageBarInfoBorder] = "#D1D1D1",
        [FluentCssVars.MessageBarInfoIcon] = "#616161",
        [FluentCssVars.MessageBarErrorBg] = "#FDF3F4",
        [FluentCssVars.MessageBarErrorBorder] = "#EEACB2",
        [FluentCssVars.MessageBarErrorIcon] = "#B10E1C",
        [FluentCssVars.MessageBarWarningBg] = "#FFF9F5",
        [FluentCssVars.MessageBarWarningBorder] = "#FDCFB4",
        [FluentCssVars.MessageBarWarningIcon] = "#BC4B09",
        [FluentCssVars.MessageBarSuccessBg] = "#F1FAF1",
        [FluentCssVars.MessageBarSuccessBorder] = "#9FD89F",
        [FluentCssVars.MessageBarSuccessIcon] = "#0E700E",
        ["--flare-switch-track-hover-on-bg"] = "#115EA3",
    };

    internal static readonly IReadOnlyDictionary<string, string> PaletteDarkTokens = new Dictionary<string, string>
    {
        [FluentCssVars.SubtleHover] = "#383838",
        [FluentCssVars.SubtlePressed] = "#2E2E2E",
        [FluentCssVars.StrokeHover] = "#757575",
        [FluentCssVars.StrokePressed] = "#6B6B6B",
        [FluentCssVars.Stroke] = "#666666",
        [FluentCssVars.Stroke2] = "#525252",
        [FluentCssVars.StrokeAccessibleHover] = "#C7C7C7",
        [FluentCssVars.CardBg] = "#292929",
        [FluentCssVars.CardAltBg] = "#1F1F1F",
        [FluentCssVars.CardHoverLayer] = "rgba(255,255,255,0.093)",
        [FluentCssVars.CardPressedLayer] = "rgba(0,0,0,0.24)",
        [FluentCssVars.SelectedBg] = "#1F1F1F",
        [FluentCssVars.SelectedFg] = "#FFFFFF",
        [FluentCssVars.TabFg] = "#D6D6D6",
        [FluentCssVars.TabFgHover] = "#FFFFFF",
        [FluentCssVars.TabSelectedFg] = "#FFFFFF",
        [FluentCssVars.CarouselArrowFg] = "#D6D6D6",
        [FluentCssVars.AppBarBg] = "#292929",
        [FluentCssVars.NeutralBg1] = "#292929",
        [FluentCssVars.MessageBarInfoBg] = "#141414",
        [FluentCssVars.MessageBarInfoBorder] = "#666666",
        [FluentCssVars.MessageBarInfoIcon] = "#ADADAD",
        [FluentCssVars.MessageBarErrorBg] = "#3B0509",
        [FluentCssVars.MessageBarErrorBorder] = "#C50F1F",
        [FluentCssVars.MessageBarErrorIcon] = "#DC626D",
        [FluentCssVars.MessageBarWarningBg] = "#4A1E04",
        [FluentCssVars.MessageBarWarningBorder] = "#F7630C",
        [FluentCssVars.MessageBarWarningIcon] = "#F98845",
        [FluentCssVars.MessageBarSuccessBg] = "#052505",
        [FluentCssVars.MessageBarSuccessBorder] = "#107C10",
        [FluentCssVars.MessageBarSuccessIcon] = "#54B054",
        ["--flare-switch-track-hover-on-bg"] = "#2886D4",
    };

    /// <summary>The default Fluent (communication blue) palette -- light + dark.</summary>
    public static readonly Palette Blue = new()
    {
        Id = BlueId,
        Name = "Blue",
        Source = SourceName,
        Light = FluentUI2Tokens.LightColors,
        Dark = FluentUI2Tokens.DarkColors,
        Tokens = PaletteTokens,
        DarkTokens = PaletteDarkTokens,
    };

    private static Palette Brand(string id, string name, string seed) =>
        PaletteFactory.Brand(id, name, FluentUI2Tokens.LightColors, FluentUI2Tokens.DarkColors, seed, SourceName)
            with { Tokens = PaletteTokens, DarkTokens = PaletteDarkTokens };

    /// <summary>Word blue.</summary>
    public static readonly Palette Word = Brand(WordId, "Word", "#2B579A");
    /// <summary>Excel green.</summary>
    public static readonly Palette Excel = Brand(ExcelId, "Excel", "#217346");
    /// <summary>PowerPoint orange-red.</summary>
    public static readonly Palette PowerPoint = Brand(PowerPointId, "PowerPoint", "#C43E1C");
    /// <summary>Teams purple.</summary>
    public static readonly Palette Teams = Brand(TeamsId, "Teams", "#5B5FC7");
    /// <summary>Outlook blue.</summary>
    public static readonly Palette Outlook = Brand(OutlookId, "Outlook", "#0078D4");
    /// <summary>OneNote purple.</summary>
    public static readonly Palette OneNote = Brand(OneNoteId, "OneNote", "#7719AA");

    /// <summary>All built-in Fluent palettes.</summary>
    public static IReadOnlyList<Palette> All => [Blue, Word, Excel, PowerPoint, Teams, Outlook, OneNote];
}
