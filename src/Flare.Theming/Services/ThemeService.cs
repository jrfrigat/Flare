using System.Collections.ObjectModel;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;

namespace Flare.Theming;

/// <summary>Default <see cref="Flare.Abstractions.IThemeService"/> managing the active theme, palette and light/dark mode.</summary>
public sealed class ThemeService : IThemeService
{
    private readonly ICssVariableInjector _injector;
    private readonly object _lock = new();
    private readonly List<ITheme> _themes = [];
    private readonly List<Palette> _palettes = [];
    private readonly Dictionary<string, string> _customTokens = new();
    private static readonly IReadOnlyDictionary<string, string> EmptyCustomTokens =
        new ReadOnlyDictionary<string, string>(new Dictionary<string, string>());
    private IReadOnlyDictionary<string, string>? _customTokensSnapshot;

    // Cached read-only snapshots of the registered theme/palette lists, rebuilt only when membership
    // changes. Avoids allocating a fresh copy on every Themes/Palettes read -- these are enumerated on
    // every render by FlareThemeProvider, FlareStyles, FlareBootstrap and the consuming app.
    private IReadOnlyList<ITheme>? _themesSnapshot;
    private IReadOnlyList<Palette>? _palettesSnapshot;

    // Only the theme/palette combinations actually in use (the active axes plus any requested by
    // a FlareThemeScope) are emitted into the static stylesheet -- not every registered one.
    private readonly HashSet<string> _neededThemeIds = new(StringComparer.Ordinal);
    private readonly HashSet<string> _neededPaletteIds = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _staticCssGate = new(1);
    private long _staticCssRevision;
    private long _emittedCssRevision = -1;
    private string? _emittedCss;

    private ITheme _theme;
    private Palette _palette;
    private ThemeMode _mode;
    private bool _systemDark;
    private bool _isRtl;

    /// <summary>Initializes a new <see cref="ThemeService"/> with the given injector and default theme/palette/mode.</summary>
    public ThemeService(
        ICssVariableInjector injector,
        ITheme defaultTheme,
        Palette defaultPalette,
        ThemeMode defaultMode = ThemeMode.Auto,
        ThemeDelivery delivery = ThemeDelivery.ClassToggle)
    {
        _injector = injector;
        _theme = defaultTheme;
        // Catch a malformed theme-private token map before it reaches the DOM: the map is a public
        // extension point, so the boundary is the registration, not every render.
        PaletteTokens.Validate(defaultPalette);
        _palette = defaultPalette;
        _mode = defaultMode;
        Delivery = delivery;
        _themes.Add(defaultTheme);
        _palettes.Add(defaultPalette);
    }

    /// <summary>The active design-system theme.</summary>
    public ITheme CurrentTheme => _theme;
    /// <summary>The active color palette.</summary>
    public Palette CurrentPalette => _palette;
    /// <summary>Whether the active palette is the runtime-generated Dynamic Color palette.</summary>
    public bool IsDynamicPalette => _palette.Id == Palette.DynamicId;
    /// <summary>Seed color used for the Dynamic Color palette when the OS accent is unavailable.</summary>
    public string DynamicFallbackSeed { get; set; } = "#6750A4";
    /// <summary>Palette used for the Dynamic Color palette when the OS accent is unavailable. Takes precedence over <see cref="DynamicFallbackSeed"/>.</summary>
    public Palette? DynamicFallbackPalette { get; set; }
    /// <summary>The selected mode (Light/Dark/Auto/HighContrast).</summary>
    public ThemeMode Mode => _mode;
    /// <summary>The effective dark state (resolves <see cref="ThemeMode.Auto"/> against the OS preference).</summary>
    public bool IsDark => _mode == ThemeMode.Dark || _mode == ThemeMode.HighContrast || (_mode == ThemeMode.Auto && _systemDark);
    /// <summary>Whether high-contrast mode is active.</summary>
    public bool IsHighContrast => _mode == ThemeMode.HighContrast;
    /// <summary>Whether right-to-left layout is enabled.</summary>
    public bool IsRtl => _isRtl;
    /// <summary>How theme CSS is delivered (class-toggle static CSS vs CSS-variable injection).</summary>
    public ThemeDelivery Delivery { get; }

    /// <summary>All registered themes.</summary>
    public IReadOnlyList<ITheme> Themes
    {
        get { lock (_lock) return _themesSnapshot ??= _themes.ToArray(); }
    }

    /// <summary>All registered color palettes.</summary>
    public IReadOnlyList<Palette> Palettes
    {
        get { lock (_lock) return _palettesSnapshot ??= _palettes.ToArray(); }
    }

    /// <summary>Raised after any theme axis (theme, palette, mode or RTL) changes.</summary>
    public event Func<Task> OnThemeChanged = () => Task.CompletedTask;

    /// <summary>Registers a design-system theme so it can be activated by id.</summary>
    public void RegisterTheme(ITheme theme)
    {
        lock (_lock)
        {
            if (_themes.All(t => t.Id != theme.Id))
            {
                _themes.Add(theme);
                _themesSnapshot = null;
            }
        }
    }

    /// <summary>Registers a color palette so it can be activated by id.</summary>
    public void RegisterPalette(Palette palette)
    {
        PaletteTokens.Validate(palette);
        lock (_lock)
        {
            if (_palettes.All(p => p.Id != palette.Id))
            {
                _palettes.Add(palette);
                _palettesSnapshot = null;
            }
        }
    }

    /// <summary>Switches the active design-system theme by id and re-applies it.</summary>
    public async Task SetThemeAsync(string themeId)
    {
        ITheme theme;
        lock (_lock)
        {
            theme = _themes.FirstOrDefault(t => t.Id == themeId)
                ?? throw new InvalidOperationException($"Theme '{themeId}' is not registered.");
            _theme = theme;
        }
        await ApplyAsync();
    }

    /// <summary>Switches the active color palette by id and re-applies it.</summary>
    public async Task SetPaletteAsync(string paletteId)
    {
        Palette palette;
        lock (_lock)
        {
            palette = _palettes.FirstOrDefault(p => p.Id == paletteId)
                ?? throw new InvalidOperationException($"Palette '{paletteId}' is not registered.");
            _palette = palette;
        }
        await ApplyAsync();
    }

    /// <summary>Switches the light/dark/auto mode and re-applies it.</summary>
    public async Task SetModeAsync(ThemeMode mode)
    {
        _mode = mode;
        await ApplyAsync();
    }

    /// <summary>Enables or disables right-to-left layout.</summary>
    public async Task SetRtlAsync(bool isRtl)
    {
        _isRtl = isRtl;
        await ApplyAsync();
    }

    /// <summary>Feeds the current OS prefers-color-scheme so Auto mode can resolve.</summary>
    public async Task SetSystemDarkAsync(bool isDark)
    {
        if (_systemDark == isDark) return;
        _systemDark = isDark;
        if (_mode == ThemeMode.Auto)
            await ApplyAsync();
    }

    /// <summary>Generates a palette from a seed using the active theme's generator. Does not register or apply it.</summary>
    public Palette GeneratePalette(string id, string name, PaletteSeed seed, string? source = null) =>
        (_theme.PaletteGenerator ?? DefaultPaletteGenerator.Instance).Generate(id, name, seed, source);

    /// <summary>
    /// Dynamic Color: generates a palette from <paramref name="seed"/> via the active theme's generator,
    /// upserts it under <see cref="Palette.DynamicId"/>, makes it active and re-applies.
    /// </summary>
    public async Task ApplyDynamicPaletteAsync(PaletteSeed seed)
    {
        var generated = GeneratePalette(Palette.DynamicId, "Dynamic", seed, "Dynamic");
        await UpsertDynamicPaletteAsync(generated);
    }

    /// <summary>
    /// Dynamic Color fallback: adopts <paramref name="source"/>'s exact colors under
    /// <see cref="Palette.DynamicId"/>, makes it active and re-applies. Used when the OS accent is
    /// unavailable so the Dynamic palette shows a curated fallback rather than a seed approximation.
    /// </summary>
    public async Task ApplyDynamicPaletteAsync(Palette source)
    {
        ArgumentNullException.ThrowIfNull(source);
        // Re-id the curated palette as the Dynamic palette so it stays selected; drop any static-asset
        // href since the Dynamic palette is delivered via the injected/static style, not a file.
        var dynamic = source with { Id = Palette.DynamicId, Name = "Dynamic", Source = "Dynamic", StyleAsset = null };
        await UpsertDynamicPaletteAsync(dynamic);
    }

    private async Task UpsertDynamicPaletteAsync(Palette dynamic)
    {
        PaletteTokens.Validate(dynamic);
        lock (_lock)
        {
            _palettes.RemoveAll(p => p.Id == Palette.DynamicId);
            _palettes.Add(dynamic);
            _palette = dynamic;
            _neededPaletteIds.Add(Palette.DynamicId);
            _palettesSnapshot = null;
            _staticCssRevision++;
        }
        await ApplyAsync();
    }

    /// <summary>Ensures the class-scoped static stylesheet is present (ClassToggle delivery; no-op otherwise).</summary>
    public Task EnsureStaticCssAsync() => EnsureStaticCssAsync(refresh: true);

    private async Task EnsureStaticCssAsync(bool refresh)
    {
        if (Delivery != ThemeDelivery.ClassToggle) return;

        await _staticCssGate.WaitAsync();
        try
        {
            ITheme[] themesCopy;
            Palette[] palettesCopy;
            long revision;
            lock (_lock)
            {
                // The stylesheet covers the active axes and those requested by scopes.
                if (_neededThemeIds.Add(_theme.Id) | _neededPaletteIds.Add(_palette.Id))
                    _staticCssRevision++;
                revision = _staticCssRevision;
                if (!refresh && revision == _emittedCssRevision) return;

                themesCopy = _themes.Where(t => _neededThemeIds.Contains(t.Id)).ToArray();
                palettesCopy = _palettes.Where(p => _neededPaletteIds.Contains(p.Id)).ToArray();
            }

            var css = TokensToCss.Bundle(themesCopy, palettesCopy);
            if (css != _emittedCss)
                await _injector.SetStaticCssAsync(css);

            _emittedCss = css;
            _emittedCssRevision = revision;
        }
        finally
        {
            _staticCssGate.Release();
        }
    }

    /// <summary>Ensures a specific theme/palette's class-scoped CSS is emitted even when not active.</summary>
    public async Task RequireThemeAssetsAsync(string? themeId, string? paletteId)
    {
        if (Delivery != ThemeDelivery.ClassToggle) return;

        bool needed;
        lock (_lock)
        {
            var themeNeeded = themeId is not null && (_neededThemeIds.Contains(themeId) || _themes.Any(t => t.Id == themeId));
            var paletteNeeded = paletteId is not null && (_neededPaletteIds.Contains(paletteId) || _palettes.Any(p => p.Id == paletteId));
            needed = themeNeeded || paletteNeeded;
            var changed = themeNeeded && _neededThemeIds.Add(themeId!);
            changed |= paletteNeeded && _neededPaletteIds.Add(paletteId!);
            if (changed) _staticCssRevision++;
        }

        if (needed) await EnsureStaticCssAsync(refresh: false);
    }

    private async Task ApplyAsync()
    {
        if (Delivery == ThemeDelivery.ClassToggle)
        {
            await EnsureStaticCssAsync(refresh: false);
        }
        else
        {
            var design = _theme.Design;
            if (IsDark && _theme.ExtendedDarkOverride is { } darkExt)
                design = design with { Extended = darkExt };
            // The palette is the color axis: a theme's private token defaults to a role, and the
            // palette's map replaces that default for this mode. Applying it after the theme's dark
            // override keeps both the mode flip and the palette's own values.
            if (PaletteTokens.For(_palette, _mode, _systemDark) is { Count: > 0 } paletteTokens)
            {
                var merged = new Dictionary<string, string>(design.Extended, StringComparer.Ordinal);
                foreach (var (key, value) in paletteTokens)
                    merged[key] = value;
                design = design with { Extended = merged };
            }
            await _injector.InjectAsync(design, ResolveColors());
        }

        var customCopy = GetCustomTokens();
        if (customCopy.Count > 0)
            await _injector.SetCustomTokensAsync(customCopy);
        await OnThemeChanged();
    }

    /// <summary>Resolves the <see cref="ColorScheme"/> effective for the active mode.</summary>
    private ColorScheme ResolveColors() => _mode switch
    {
        ThemeMode.HighContrast => _palette.HighContrast ?? _palette.Dark,
        ThemeMode.Dark => _palette.Dark,
        ThemeMode.Auto when _systemDark => _palette.Dark,
        _ => _palette.Light,
    };

    /// <summary>Pushes a typed override of the color axis into the custom-token layer.</summary>
    public void CustomizeColors(Func<ColorScheme, ColorScheme> mutate)
    {
        var baseline = ResolveColors();
        ApplyCustomDelta(baseline.FlattenColors(), mutate(baseline).FlattenColors());
    }

    /// <summary>Pushes a typed override of the design axis into the custom-token layer.</summary>
    public void CustomizeDesign(Func<DesignTokens, DesignTokens> mutate)
    {
        var baseline = _theme.Design;
        ApplyCustomDelta(FlattenComponentPriority(baseline), FlattenComponentPriority(mutate(baseline)));
    }

    /// <summary>
    /// Flattens design tokens with the component/core tokens taking precedence over the theme's
    /// <see cref="DesignTokens.Extended"/> overrides (the opposite of <see cref="CssVarMap.FlattenDesign"/>,
    /// where Extended wins). Used for the runtime override diff so that an edited component token wins
    /// over a shadowing Extended entry; Extended-only keys are still included. Because the diff cancels
    /// unchanged keys, the live (Extended-wins) rendering of untouched tokens is preserved.
    /// </summary>
    private static Dictionary<string, string> FlattenComponentPriority(DesignTokens d)
    {
        var result = new Dictionary<string, string>(d.Extended);
        foreach (var (k, v) in (d with { Extended = _noExtended }).FlattenDesign())
            result[k] = v;
        return result;
    }

    private static readonly IReadOnlyDictionary<string, string> _noExtended = new Dictionary<string, string>();

    /// <summary>Pushes only the vars that the mutator actually changed into the custom-token layer.</summary>
    private void ApplyCustomDelta(
        IReadOnlyDictionary<string, string> before,
        IReadOnlyDictionary<string, string> after)
    {
        var delta = new Dictionary<string, string>();
        foreach (var (k, val) in after)
            if (!before.TryGetValue(k, out var old) || old != val)
                delta[k] = val;

        if (delta.Count == 0) return;

        lock (_lock)
        {
            foreach (var (k, val) in delta)
                _customTokens[k] = val;
            _customTokensSnapshot = null;
        }
        _ = _injector.SetCustomTokensAsync(delta);
    }

    /// <summary>Overrides a single CSS variable at runtime.</summary>
    public void SetCustomToken(string tokenName, string value)
    {
        lock (_lock)
        {
            _customTokens[tokenName] = value;
            _customTokensSnapshot = null;
        }
        _ = _injector.SetCustomTokensAsync(new Dictionary<string, string> { [tokenName] = value });
    }

    /// <summary>Overrides multiple CSS variables at runtime.</summary>
    public void SetCustomTokens(IReadOnlyDictionary<string, string> tokens)
    {
        IReadOnlyDictionary<string, string> snapshot;
        lock (_lock)
        {
            _customTokensSnapshot = null;
            foreach (var (k, v) in tokens)
                _customTokens[k] = v;
            snapshot = GetCustomTokensSnapshot();
        }
        _ = _injector.SetCustomTokensAsync(snapshot);
    }

    /// <summary>Removes a previously set custom token override.</summary>
    public void ClearCustomToken(string tokenName)
    {
        lock (_lock)
        {
            if (_customTokens.Remove(tokenName))
                _customTokensSnapshot = null;
        }
        _ = _injector.ClearCustomTokensAsync([tokenName]);
    }

    /// <summary>Removes all custom token overrides.</summary>
    public void ClearAllCustomTokens()
    {
        string[] names;
        lock (_lock)
        {
            names = _customTokens.Keys.ToArray();
            _customTokens.Clear();
            _customTokensSnapshot = null;
        }
        _ = _injector.ClearCustomTokensAsync(names);
    }

    /// <summary>Returns all currently active custom token overrides.</summary>
    public IReadOnlyDictionary<string, string> GetCustomTokens()
    {
        lock (_lock) return GetCustomTokensSnapshot();
    }

    private IReadOnlyDictionary<string, string> GetCustomTokensSnapshot() =>
        _customTokensSnapshot ??= _customTokens.Count == 0
            ? EmptyCustomTokens
            : new ReadOnlyDictionary<string, string>(new Dictionary<string, string>(_customTokens));
}
