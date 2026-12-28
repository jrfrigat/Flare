using Flare.Infrastructure;
using Flare.Abstractions;
using Flare.Theming;
using Flare.Abstractions.Tokens;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Flare.Extensions;

/// <summary>
/// DI entry points for Flare. Flare ships no themes of its own -- themes are independent packages
/// (<c>Flare.Theme.*</c>). Register themes explicitly with <see cref="AddFlareTheme"/>
/// or <see cref="FlareOptions.DefaultTheme"/>, and standalone palettes with <see cref="AddFlarePalette"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all Flare services. Themes and palettes are registered directly into
    /// ThemeService - not via DI - so the correct selection is available from the first render.
    /// </summary>
    public static IServiceCollection AddFlare(
        this IServiceCollection services,
        Action<FlareOptions>? configure = null)
    {
        var opts = new FlareOptions();
        configure?.Invoke(opts);

        services.AddLocalization();
        services.TryAddScoped<IFlareLocalization>(sp => new FlareLocalization(sp));

        // Themes/palettes added via AddFlareTheme/AddFlarePalette accumulate here; the ThemeService
        // factory reads this registry lazily at resolve time, so those calls may come before or
        // after AddFlare.
        var registry = GetOrAddRegistry(services);

        services.AddScoped<ICssVariableInjector, Flare.Components.Services.CssVariableInjector>();
        services.AddScoped<IThemeService>(sp =>
        {
            var injector = sp.GetRequiredService<ICssVariableInjector>();

            var themes = new List<ITheme>(registry.Themes);
            var palettes = new List<Palette>(registry.Palettes);

            if (opts.DefaultTheme is { } configuredDefault)
                themes.Insert(0, configuredDefault);

            // Palettes a theme ships with travel with it.
            foreach (var t in themes.ToList())
                palettes.AddRange(t.Palettes);

            // Dynamic Color: register a placeholder "dynamic" palette so it is selectable and
            // resolvable as the default before the client reads the real OS accent. When a fallback
            // palette is configured, the placeholder adopts its exact colors (the graceful-degradation
            // shown on browsers that do not expose a genuine accent, e.g. Chrome/Edge); otherwise it is
            // generated from the fallback seed. FlareThemeProvider regenerates it from the OS accent
            // (via the active theme's generator) at startup and on accent/theme changes.
            Palette? dynamicPalette = null;
            if (opts.UseDynamicPalette)
            {
                dynamicPalette = opts.DynamicFallbackPalette is { } fb
                    ? fb with { Id = Palette.DynamicId, Name = "Dynamic", Source = "Dynamic", StyleAsset = null }
                    : DefaultPaletteGenerator.Instance.Generate(
                        Palette.DynamicId, "Dynamic",
                        new PaletteSeed(string.IsNullOrWhiteSpace(opts.DynamicPaletteFallbackSeed)
                            ? "#6750A4" : opts.DynamicPaletteFallbackSeed!), "Dynamic");
                palettes.Add(dynamicPalette);
            }

            var defaultTheme = ResolveDefaultTheme(opts, themes);
            var defaultPalette = ResolveDefaultPalette(opts, defaultTheme, palettes);
            // When dynamic color is enabled and no explicit default palette was chosen, default to it.
            if (dynamicPalette is not null && opts.DefaultPalette is null && string.IsNullOrEmpty(opts.DefaultPaletteId))
                defaultPalette = dynamicPalette;

            var service = new ThemeService(injector, defaultTheme, defaultPalette, opts.DefaultMode, opts.Delivery);
            if (!string.IsNullOrWhiteSpace(opts.DynamicPaletteFallbackSeed))
                service.DynamicFallbackSeed = opts.DynamicPaletteFallbackSeed!;
            service.DynamicFallbackPalette = opts.DynamicFallbackPalette;

            foreach (var t in themes) service.RegisterTheme(t);
            foreach (var p in palettes) service.RegisterPalette(p);

            return service;
        });

        // AddFlare() must be sufficient on its own: every service a Flare component injects is
        // registered here. TryAdd so an app's own clock (or a test fake) wins.
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IThemeStorageService, LocalStorageThemeStorage>();
        services.AddScoped<Flare.Components.IBrowserStorage, BrowserStorage>();
        services.AddScoped<ISnackbarService, SnackbarService>();
        services.AddScoped<IDialogService, DialogService>();
        services.AddScoped<IMessageBoxService, MessageBoxService>();

        // Typed JS-interop services (wrap Flare's JS so components inject a service, not IJSRuntime).
        services.AddScoped<Flare.Components.IFlareClipboard, Flare.Components.FlareClipboardService>();
        services.AddScoped<Flare.Components.IFlareDownload, Flare.Components.FlareDownloadService>();
        services.AddScoped<Flare.Components.IFlareWebPush, Flare.Components.FlareWebPushService>();
        services.AddScoped<Flare.Components.IFlareNotifications, Flare.Components.FlareNotificationsService>();
        // The upload convenience needs an HttpClient, and a component library must not invent one. The
        // registration resolves whatever the host registered, so an application with no HttpClient only
        // finds out if it actually injects IFlareUpload - which it only does to use the convenience.
        // Applications that supply their own Uploader delegate never touch this.
        services.AddScoped<Flare.Components.IFlareUpload>(sp =>
            new Flare.Components.Services.FlareHttpUpload(sp.GetRequiredService<HttpClient>()));
        services.AddScoped<Flare.Components.IFlareColorExtractor, Flare.Components.FlareColorExtractor>();

        services.AddScoped<ICollisionService, Flare.Components.Services.CollisionService>();
        services.AddScoped<IThemeJsService, Flare.Components.Services.ThemeJsService>();
        services.AddScoped<Flare.Components.Services.ISplitterJsService, Flare.Components.Services.SplitterJsService>();
        services.AddScoped<Flare.Components.Services.IOverlayJsService, Flare.Components.Services.OverlayJsService>();
        services.AddScoped<Flare.Components.Services.IUiJsService, Flare.Components.Services.UiJsService>();
        services.AddScoped<Flare.Components.Services.IResizeJsService, Flare.Components.Services.ResizeJsService>();
        services.AddScoped<Flare.Components.Services.IDialogDragJsService, Flare.Components.Services.DialogDragJsService>();
        services.AddScoped<Flare.Components.Services.IPanelResizeJsService, Flare.Components.Services.PanelResizeJsService>();
        services.AddScoped<Flare.Components.Services.IDragDropJsService, Flare.Components.Services.DragDropJsService>();
        services.AddScoped<Flare.Components.Services.IChartMotionJsService, Flare.Components.Services.ChartMotionJsService>();
        services.AddScoped<Flare.Components.Services.IChartInputJsService, Flare.Components.Services.ChartInputJsService>();
        services.AddScoped<Flare.Components.Services.IProgressGeometryJsService, Flare.Components.Services.ProgressGeometryJsService>();
        services.AddScoped<Flare.Components.IBrowserViewportService, Flare.Components.Services.BrowserViewportService>();
        services.AddScoped<Flare.Components.IScrollService, Flare.Components.Services.ScrollService>();
        services.AddScoped<Flare.Components.Services.IColorCanvasJsService, Flare.Components.Services.ColorCanvasJsService>();
        services.AddScoped<Flare.Components.Services.IHighlightJsService, Flare.Components.Services.HighlightJsService>();
        services.AddScoped<Flare.Components.Services.IElementJsService, Flare.Components.Services.ElementJsService>();
        services.AddScoped<Flare.Components.Services.ILazyJsService, Flare.Components.Services.LazyJsService>();
        services.AddScoped<Flare.Components.Services.IInfiniteScrollJsService, Flare.Components.Services.InfiniteScrollJsService>();
        services.AddScoped<Flare.Components.Services.ITocJsService, Flare.Components.Services.TocJsService>();
        services.AddScoped<Flare.Components.Services.IDataGridJsService, Flare.Components.Services.DataGridJsService>();
        services.AddScoped<Flare.Components.Services.IVirtualWindowJsService, Flare.Components.Services.VirtualWindowJsService>();

        return services;
    }

    /// <summary>
    /// Registers a theme and the palettes it ships with.
    /// May be called before or after <see cref="AddFlare"/>.
    /// </summary>
    public static IServiceCollection AddFlareTheme(this IServiceCollection services, ITheme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        var registry = GetOrAddRegistry(services);
        registry.Themes.Add(theme);
        registry.Palettes.AddRange(theme.Palettes);
        return services;
    }

    /// <summary>
    /// Explicitly registers a standalone palette so it is selectable at runtime regardless of the
    /// active theme. May be called before or after <see cref="AddFlare"/>.
    /// </summary>
    public static IServiceCollection AddFlarePalette(this IServiceCollection services, Palette palette)
    {
        ArgumentNullException.ThrowIfNull(palette);
        var registry = GetOrAddRegistry(services);
        registry.Palettes.Add(palette);
        return services;
    }

    /// <summary>
    /// Registers the Flare version-check service (<see cref="IVersionCheckService"/>). It polls for a
    /// newer app version on the configured interval and raises <see cref="IVersionCheckService.NewVersionAvailable"/>;
    /// it renders nothing - a layout subscribes and surfaces the update (e.g. a toast). Independent of
    /// <see cref="AddFlare"/>; can be called on its own.
    /// </summary>
    public static IServiceCollection AddFlareVersionCheck(
        this IServiceCollection services,
        Action<FlareVersionCheckOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        services.AddScoped<IVersionCheckService>(sp =>
        {
            var opts = new FlareVersionCheckOptions();
            configure(opts);
            // IJSRuntime is only needed for the built-in service-worker probe; resolved best-effort.
            return new Flare.Components.Services.VersionCheckService(opts, sp.GetService<Microsoft.JSInterop.IJSRuntime>());
        });
        return services;
    }

    private static FlareThemeRegistry GetOrAddRegistry(IServiceCollection services)
    {
        foreach (var d in services)
            if (d.ServiceType == typeof(FlareThemeRegistry) && d.ImplementationInstance is FlareThemeRegistry existing)
                return existing;

        var registry = new FlareThemeRegistry();
        services.AddSingleton(registry);
        return registry;
    }

    private static ITheme ResolveDefaultTheme(FlareOptions opts, IReadOnlyList<ITheme> themes)
    {
        if (opts.DefaultTheme is { } explicitTheme)
            return explicitTheme;

        if (!string.IsNullOrEmpty(opts.DefaultThemeId))
        {
            var byId = themes.FirstOrDefault(t => t.Id == opts.DefaultThemeId);
            if (byId is not null) return byId;
            throw new InvalidOperationException(
                $"Flare: DefaultThemeId '{opts.DefaultThemeId}' was not found among the registered themes. " +
                "Register it via AddFlareTheme.");
        }

        if (themes.Count > 0) return themes[0];

        throw new InvalidOperationException(
            "Flare: no theme is registered. Flare ships no themes -- reference a theme package " +
            "and register one via AddFlareTheme / FlareOptions.DefaultTheme.");
    }

    private static Palette ResolveDefaultPalette(FlareOptions opts, ITheme defaultTheme, IReadOnlyList<Palette> palettes)
    {
        if (opts.DefaultPalette is { } explicitPalette)
            return explicitPalette;

        if (!string.IsNullOrEmpty(opts.DefaultPaletteId))
        {
            var byId = palettes.FirstOrDefault(p => p.Id == opts.DefaultPaletteId);
            if (byId is not null) return byId;
            throw new InvalidOperationException(
                $"Flare: DefaultPaletteId '{opts.DefaultPaletteId}' was not found among the registered palettes.");
        }

        // Prefer the chosen theme's own default palette, then any registered palette.
        var themeDefault = palettes.FirstOrDefault(p => p.Id == defaultTheme.DefaultPaletteId)
            ?? defaultTheme.Palettes.FirstOrDefault(p => p.Id == defaultTheme.DefaultPaletteId)
            ?? defaultTheme.Palettes.FirstOrDefault()
            ?? palettes.FirstOrDefault();

        return themeDefault ?? throw new InvalidOperationException(
            $"Flare: theme '{defaultTheme.Id}' has no palette registered. " +
            "Register one via AddFlarePalette or FlareOptions.DefaultPalette.");
    }

}

/// <summary>Mutable, DI-shared collection of themes/palettes added via AddFlareTheme / AddFlarePalette.</summary>
internal sealed class FlareThemeRegistry
{
    public List<ITheme> Themes { get; } = [];
    public List<Palette> Palettes { get; } = [];
}

/// <summary>Configuration for <see cref="ServiceCollectionExtensions.AddFlare"/>.</summary>
public sealed class FlareOptions
{
    /// <summary>
    /// The default design-system theme. When null, the default is resolved from
    /// <see cref="DefaultThemeId"/>, else the first registered theme. Flare ships no themes, so
    /// at least one theme must be referenced/registered.
    /// </summary>
    public ITheme? DefaultTheme { get; set; }

    /// <summary>
    /// Selects the default theme by id from the registered themes, without taking a
    /// compile-time dependency on the theme type. Ignored when <see cref="DefaultTheme"/> is set.
    /// </summary>
    public string? DefaultThemeId { get; set; }

    /// <summary>The default color palette. When null, the chosen theme's default palette is used.</summary>
    public Palette? DefaultPalette { get; set; }

    /// <summary>Selects the default palette by id. Ignored when <see cref="DefaultPalette"/> is set.</summary>
    public string? DefaultPaletteId { get; set; }

    /// <summary>The default light/dark mode. Defaults to <see cref="ThemeMode.Auto"/>.</summary>
    public ThemeMode DefaultMode { get; set; } = ThemeMode.Auto;

    /// <summary>
    /// Registers the Dynamic Color palette (<see cref="Palette.DynamicId"/>) -- a palette generated at
    /// runtime from the OS/browser accent color (Windows/macOS accent, Android Material You) via the
    /// active theme's generator, so it adapts to whichever theme is active. When enabled and no other
    /// default palette is set, it also becomes the default. Apps that don't want it leave this
    /// <c>false</c> and pick a fixed palette; the dynamic palette is still selectable at runtime via
    /// <c>SetPaletteAsync("dynamic")</c> once registered.
    /// </summary>
    public bool UseDynamicPalette { get; set; }

    /// <summary>
    /// Seed color for the Dynamic Color palette when the OS accent is unavailable and no
    /// <see cref="DynamicFallbackPalette"/> is set. A full palette is generated from this seed via the
    /// active theme's generator. Defaults to the MD3 primary (<c>#6750A4</c>).
    /// </summary>
    public string? DynamicPaletteFallbackSeed { get; set; }

    /// <summary>
    /// Palette used for the Dynamic Color palette when the OS accent is unavailable. Takes precedence
    /// over <see cref="DynamicPaletteFallbackSeed"/>: instead of generating an approximation from a seed,
    /// the Dynamic palette adopts this palette's exact (typically hand-tuned) colors.
    /// <para>
    /// This is the recommended graceful-degradation for the open web: <b>Chrome and Edge do not expose
    /// the real OS accent</b> (they return a fixed placeholder to mitigate fingerprinting), so on those
    /// browsers the Dynamic palette uses this fallback. Only Firefox (and similar) expose the genuine
    /// accent, which still overrides the fallback. Null keeps the seed-based fallback.
    /// </para>
    /// </summary>
    public Palette? DynamicFallbackPalette { get; set; }

    /// <summary>How theme CSS is delivered. Defaults to <see cref="ThemeDelivery.ClassToggle"/> (fastest).</summary>
    public ThemeDelivery Delivery { get; set; } = ThemeDelivery.ClassToggle;

}
