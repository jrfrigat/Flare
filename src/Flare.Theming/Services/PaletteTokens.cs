using Flare.Abstractions;
using Flare.Abstractions.Tokens;

namespace Flare.Theming;

/// <summary>
/// Validates the theme-private token maps a <see cref="Palette"/> may carry and resolves the map that
/// applies for a mode. The maps let a palette override a theme's own CSS variables (for example a
/// Fluent surface) without the theme knowing the palette. A theme-private color token defaults to a
/// palette role, so a palette without an entry still follows the palette.
/// </summary>
internal static class PaletteTokens
{
    /// <summary>Validates every map of the palette.</summary>
    public static void Validate(Palette palette)
    {
        ArgumentNullException.ThrowIfNull(palette);
        ValidateMap(palette, palette.Tokens, nameof(palette.Tokens));
        ValidateMap(palette, palette.DarkTokens, nameof(palette.DarkTokens));
        ValidateMap(palette, palette.HighContrastTokens, nameof(palette.HighContrastTokens));
    }

    /// <summary>The map that applies to the mode, or null when the palette overrides nothing.</summary>
    public static IReadOnlyDictionary<string, string>? For(Palette palette, ThemeMode mode, bool systemDark)
    {
        var highContrast = mode == ThemeMode.HighContrast;
        // Light and dark maps are aliases of the public properties, so a malformed palette is caught
        // at registration; keeping the resolution here means both delivery paths agree.
        if (highContrast && palette.HighContrast is not null && palette.HighContrastTokens is { Count: > 0 })
            return palette.HighContrastTokens;
        var dark = highContrast || mode == ThemeMode.Dark || (mode == ThemeMode.Auto && systemDark);
        return dark ? palette.DarkTokens : palette.Tokens;
    }

    private static void ValidateMap(Palette palette, IReadOnlyDictionary<string, string>? map, string mapName)
    {
        if (map is null) return;
        foreach (var (key, value) in map)
        {
            if (string.IsNullOrWhiteSpace(key) || !key.StartsWith("--flare-", StringComparison.Ordinal))
                throw new ArgumentException(
                    $"Palette '{palette.Id}' {mapName} key '{key}' must start with '--flare-'.");
            // Roles have one owner. A palette that wants a different role value does so on ColorScheme.
            if (key.StartsWith("--flare-color-", StringComparison.Ordinal))
                throw new ArgumentException(
                    $"Palette '{palette.Id}' {mapName} key '{key}' is a color role; set roles on ColorScheme instead.");
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(
                    $"Palette '{palette.Id}' {mapName} key '{key}' has an empty value.");
        }
    }
}
