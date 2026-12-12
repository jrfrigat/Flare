using Flare.Abstractions;
using Flare.Theming;
using Flare.Abstractions.Tokens;
using Flare.Theme.MaterialDesign3.Tokens;

namespace Flare.Core.Tests;

public class ThemeServiceTests
{
    private static TypeStyle TS() => new() { FontFamily = "Test", FontWeight = "400", FontSize = "1rem", LineHeight = "1.5rem", LetterSpacing = "0" };

    private static DesignTokens Design() => MaterialDesign3Tokens.Design with
    {
        FocusRing = "2px solid #000",
        Typography = new()
        {
            MonoFont = "monospace, monospace",
            WeightBold = "700",
            DisplayLarge = TS(),
            DisplayMedium = TS(),
            DisplaySmall = TS(),
            HeadlineLarge = TS(),
            HeadlineMedium = TS(),
            HeadlineSmall = TS(),
            TitleLarge = TS(),
            TitleMedium = TS(),
            TitleSmall = TS(),
            BodyLarge = TS(),
            BodyMedium = TS(),
            BodySmall = TS(),
            LabelLarge = TS(),
            LabelMedium = TS(),
            LabelSmall = TS(),
        },
        Shape = new() { None = "0", ExtraSmall = "4px", Small = "8px", Medium = "12px", Large = "16px", ExtraLarge = "28px", Full = "9999px", MorphDuration = "0s", MorphEasing = "ease" },
        Elevation = new() { Level0 = "none", Level1 = $"0 1px 2px var({Css.Tokens.Color.ShadowUmbra})", Level2 = "x", Level3 = "x", Level4 = "x", Level5 = "x" },
        Motion = TestMotionTokens.Minimal,
        State = new() { HoverOpacity = "0.08", SelectedOpacity = "0.12", FocusOpacity = "0.12", PressedOpacity = "0.12", DraggedOpacity = "0.16", DisabledOpacity = "0.38", DisabledContainerOpacity = "0.12", HoverLayer = "currentColor", FocusLayer = "currentColor", PressedLayer = "currentColor", DraggedLayer = "currentColor", FocusHoverLayer = "currentColor", SelectedLayer = "currentColor", SelectedHoverLayer = "currentColor" },
    };

    private static ColorScheme Colors(string primary) => new()
    {
        Primary = primary,
        OnPrimary = "#FFF",
        PrimaryContainer = "#FFF",
        OnPrimaryContainer = "#000",
        Secondary = "#000",
        OnSecondary = "#FFF",
        SecondaryContainer = "#FFF",
        OnSecondaryContainer = "#000",
        Tertiary = "#000",
        OnTertiary = "#FFF",
        TertiaryContainer = "#FFF",
        OnTertiaryContainer = "#000",
        Error = "#F00",
        OnError = "#FFF",
        ErrorContainer = "#FFF",
        OnErrorContainer = "#000",
        Success = "#0A0",
        OnSuccess = "#FFF",
        SuccessContainer = "#DFD",
        OnSuccessContainer = "#020",
        Warning = "#A60",
        OnWarning = "#FFF",
        WarningContainer = "#FED",
        OnWarningContainer = "#210",
        Info = "#06A",
        OnInfo = "#FFF",
        InfoContainer = "#DEF",
        OnInfoContainer = "#013",
        Surface = "#FFF",
        OnSurface = "#000",
        SurfaceVariant = "#EEE",
        OnSurfaceVariant = "#333",
        OnSurfaceVariant2 = "#444",
        SurfaceContainer = "#EEE",
        SurfaceContainerLowest = "#ffffff",
        SurfaceContainerLow = "#F5F5F5",
        SurfaceContainerHigh = "#DDD",
        SurfaceContainerHighest = "#CCC",
        SurfaceBright = "#CCC",
        SurfaceDim = "#CCC",
        PrimaryFixed = "#CCC",
        PrimaryFixedDim = "#CCC",
        OnPrimaryFixed = "#CCC",
        OnPrimaryFixedVariant = "#CCC",
        SecondaryFixed = "#CCC",
        SecondaryFixedDim = "#CCC",
        OnSecondaryFixed = "#CCC",
        OnSecondaryFixedVariant = "#CCC",
        TertiaryFixed = "#CCC",
        TertiaryFixedDim = "#CCC",
        OnTertiaryFixed = "#CCC",
        OnTertiaryFixedVariant = "#CCC",
        Background = "#FFF",
        OnBackground = "#000",
        Outline = "#999",
        OutlineVariant = "#CCC",
        InverseSurface = "#000",
        InverseOnSurface = "#FFF",
        InversePrimary = "#FFF",
        Scrim = "#000",
        Shadow = "#000",
        ShadowUmbra = "rgba(0,0,0,0.3)",
        ShadowPenumbra = "rgba(0,0,0,0.15)",
    };

    private static Palette Pal(string id, string light = "#111111", string dark = "#EEEEEE") =>
        new() { Id = id, Name = id, Light = Colors(light), Dark = Colors(dark) };

    private sealed class FakeTheme(string id, IPaletteGenerator? gen = null) : ITheme
    {
        public string Id => id;
        public string DisplayName => id;
        private DesignTokens _design = ThemeServiceTests.Design();
        public int DesignReads { get; private set; }
        public DesignTokens Design
        {
            get
            {
                DesignReads++;
                return _design;
            }
            set => _design = value;
        }
        public string DefaultPaletteId => "p1";
        public IReadOnlyList<string> StyleAssets => [];
        public IPaletteGenerator? PaletteGenerator => gen;
    }

    private sealed class FakeGen : IPaletteGenerator
    {
        public Palette Generate(string id, string name, PaletteSeed seed, string? source = null) =>
            new() { Id = id, Name = "FAKE", Source = source, Light = Colors("#ABCDEF"), Dark = Colors("#123456") };
    }

    /// <summary>A generator whose output follows the seed, so a replacement is observable.</summary>
    private sealed class SeedGen : IPaletteGenerator
    {
        public Palette Generate(string id, string name, PaletteSeed seed, string? source = null) =>
            new() { Id = id, Name = name, Source = source, Light = Colors(seed.Main), Dark = Colors("#010203") };
    }

    private sealed class FakeInjector : ICssVariableInjector
    {
        public DesignTokens? LastDesign { get; private set; }
        public ColorScheme? LastColors { get; private set; }
        public int InjectCount { get; private set; }
        public string? LastStaticCss { get; private set; }
        public ValueTask InjectAsync(DesignTokens design, ColorScheme colors, CancellationToken ct = default)
        {
            LastDesign = design; LastColors = colors; InjectCount++; return ValueTask.CompletedTask;
        }
        public ValueTask SetStaticCssAsync(string css, CancellationToken ct = default)
        {
            LastStaticCss = css; return ValueTask.CompletedTask;
        }
        public Dictionary<string, string> Custom { get; } = new();
        public ValueTask SetCustomTokensAsync(IReadOnlyDictionary<string, string> tokens, CancellationToken ct = default)
        {
            foreach (var (k, v) in tokens) Custom[k] = v;
            return ValueTask.CompletedTask;
        }
        public ValueTask ClearCustomTokensAsync(IEnumerable<string> tokenNames, CancellationToken ct = default)
        {
            foreach (var n in tokenNames) Custom.Remove(n);
            return ValueTask.CompletedTask;
        }
    }

    /// <summary>A theme whose Extended dict shadows a component token's CSS var (like Fluent2 does).</summary>
    private sealed class ExtShadowTheme : ITheme
    {
        public string Id => "ext";
        public string DisplayName => "ext";
        public DesignTokens Design { get; } = ThemeServiceTests.Design() with
        {
            Extended = new Dictionary<string, string> { [Css.Tokens.CardField.Radius] = $"var({Css.Tokens.Shape.Medium})" },
        };
        public string DefaultPaletteId => "p1";
        public IReadOnlyList<string> StyleAssets => [];
    }

    private static ThemeService Make(out FakeInjector injector, ThemeDelivery delivery = ThemeDelivery.ClassToggle)
    {
        injector = new FakeInjector();
        return new ThemeService(injector, new FakeTheme("t1"), Pal("p1"), ThemeMode.Light, delivery);
    }

    [Fact]
    public void CustomTokenReadsReuseSnapshotsAndKeepOldValues()
    {
        var service = Make(out var injector);
        const string token = "--flare-test";
        var empty = service.GetCustomTokens();

        service.SetCustomToken(token, "one");
        var one = service.GetCustomTokens();
        Assert.Same(one, service.GetCustomTokens());
        Assert.Empty(empty);

        service.SetCustomTokens(new Dictionary<string, string> { [token] = "two" });
        Assert.Equal("one", one[token]);
        Assert.Equal("two", service.GetCustomTokens()[token]);
        Assert.Equal("two", injector.Custom[token]);

        service.ClearCustomToken(token);
        Assert.Same(empty, service.GetCustomTokens());

        service.CustomizeColors(colors => colors with { Primary = "#123456" });
        Assert.Equal("#123456", service.GetCustomTokens()[Css.Tokens.Color.Primary]);
        service.ClearAllCustomTokens();
        Assert.Same(empty, service.GetCustomTokens());
        Assert.Empty(injector.Custom);
    }

    [Fact]
    public void CustomizeColors_PushesOnlyChangedRoles()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1"), Pal("p1"), ThemeMode.Light);

        s.CustomizeColors(c => c with { Primary = "#123456" });

        Assert.Equal("#123456", injector.Custom[Css.Tokens.Color.Primary]);
        Assert.False(injector.Custom.ContainsKey(Css.Tokens.Color.Secondary));
    }

    [Fact]
    public void CustomizeDesign_EditedComponentToken_WinsOverShadowingExtended()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new ExtShadowTheme(), Pal("p1"), ThemeMode.Light);

        // The theme's Extended shadows --flare-card-radius; editing the typed Card.Radius must still win.
        s.CustomizeDesign(d => d with { Card = d.Card with { Radius = "2px" } });

        Assert.Equal("2px", injector.Custom[Css.Tokens.CardField.Radius]);
    }

    // The palette is the color axis: its private map replaces the theme's default in the injected
    // design, and the mode picks the map. This is what makes a foreign palette recolor a theme's own
    // surfaces without the consumer overriding the theme.
    [Fact]
    public async Task PaletteTokenMap_IsMergedIntoTheInjectedDesignPerMode()
    {
        var injector = new FakeInjector();
        var palette = Pal("p1") with
        {
            Tokens = new Dictionary<string, string> { ["--flare-test-token"] = "light-value" },
            DarkTokens = new Dictionary<string, string> { ["--flare-test-token"] = "dark-value" },
        };
        var service = new ThemeService(injector, new FakeTheme("t1"), palette, ThemeMode.Light,
            ThemeDelivery.Inject);

        await service.SetModeAsync(ThemeMode.Light);
        Assert.Equal("light-value", injector.LastDesign!.Extended["--flare-test-token"]);

        await service.SetModeAsync(ThemeMode.Dark);
        Assert.Equal("dark-value", injector.LastDesign!.Extended["--flare-test-token"]);
    }

    [Fact]
    public async Task PaletteTokenMap_OverridesTheThemeExtendedValue()
    {
        var injector = new FakeInjector();
        var theme = new FakeTheme("t1")
        {
            Design = Design() with
            {
                Extended = new Dictionary<string, string> { ["--flare-test-token"] = "theme-value" },
            },
        };
        var palette = Pal("p1") with
        {
            Tokens = new Dictionary<string, string> { ["--flare-test-token"] = "palette-value" },
        };
        var service = new ThemeService(injector, theme, palette, ThemeMode.Light,
            ThemeDelivery.Inject);

        await service.SetPaletteAsync("p1");

        Assert.Equal("palette-value", injector.LastDesign!.Extended["--flare-test-token"]);
    }

    [Fact]
    public void RegisterPalette_RejectsAMalformedThemePrivateMap()
    {
        var service = Make(out _);
        var bad = Pal("bad") with
        {
            Tokens = new Dictionary<string, string> { ["not-a-flare-token"] = "x" },
        };

        Assert.Throws<ArgumentException>(() => service.RegisterPalette(bad));
    }

    [Fact]
    public void Constructor_SetsDefaults()
    {
        var s = Make(out _);
        Assert.Equal("t1", s.CurrentTheme.Id);
        Assert.Equal("p1", s.CurrentPalette.Id);
        Assert.Equal(ThemeMode.Light, s.Mode);
        Assert.False(s.IsDark);
        Assert.Equal(ThemeDelivery.ClassToggle, s.Delivery);
    }

    [Fact]
    public async Task ClassToggle_StaticBundle_ContainsActiveThemeAndPalette()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.EnsureStaticCssAsync();

        // Only the active theme/palette are emitted up front -- not every registered palette.
        Assert.Contains(".flare-theme-t1{", inj.LastStaticCss);
        Assert.Contains(".flare-palette-p1{", inj.LastStaticCss);
        Assert.DoesNotContain(".flare-palette-p2{", inj.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_ReusesBundleForModeAndRefreshesDesignExplicitly()
    {
        var injector = new FakeInjector();
        var theme = new FakeTheme("t1");
        var service = new ThemeService(injector, theme, Pal("p1"));
        await service.EnsureStaticCssAsync();
        var reads = theme.DesignReads;
        var css = injector.LastStaticCss;

        await service.SetModeAsync(ThemeMode.Dark);
        await service.SetRtlAsync(true);
        Assert.Equal(reads, theme.DesignReads);
        Assert.Same(css, injector.LastStaticCss);

        theme.Design = Design() with { FocusRing = "1px solid #123456" };
        await service.EnsureStaticCssAsync();
        Assert.True(theme.DesignReads > reads);
        Assert.Contains("1px solid #123456", injector.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_RequireThemeAssets_AddsNonActivePaletteToBundle()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.EnsureStaticCssAsync();
        Assert.DoesNotContain(".flare-palette-p2{", inj.LastStaticCss);

        // A FlareThemeScope requesting p2 makes its class rules available without switching.
        await s.RequireThemeAssetsAsync(null, "p2");

        Assert.Contains(".flare-palette-p1{", inj.LastStaticCss);   // active stays
        Assert.Contains(".flare-palette-p2{", inj.LastStaticCss);
        Assert.Contains($"{Css.Tokens.Color.Primary}:#222222;", inj.LastStaticCss);
    }

    [Fact]
    public async Task ClassToggle_SetPalette_SwitchesWithoutVarInjection()
    {
        var s = Make(out var inj);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.SetPaletteAsync("p2");

        Assert.Equal("p2", s.CurrentPalette.Id);
        Assert.Equal(0, inj.InjectCount);            // no full var injection
        Assert.NotNull(inj.LastStaticCss);            // static bundle applied
    }

    [Fact]
    public async Task Inject_SetPalette_InjectsLightColors()
    {
        var s = Make(out var inj, ThemeDelivery.Inject);
        s.RegisterPalette(Pal("p2", light: "#222222"));
        await s.SetPaletteAsync("p2");

        Assert.Equal("#222222", inj.LastColors!.Primary);
    }

    [Fact]
    public async Task Inject_SetMode_Dark_InjectsDarkColors()
    {
        var s = Make(out var inj, ThemeDelivery.Inject);
        await s.SetModeAsync(ThemeMode.Dark);

        Assert.True(s.IsDark);
        Assert.Equal("#EEEEEE", inj.LastColors!.Primary);
    }

    [Fact]
    public async Task AutoMode_FollowsSystemDark()
    {
        var s = Make(out _);
        await s.SetModeAsync(ThemeMode.Auto);
        Assert.False(s.IsDark);

        await s.SetSystemDarkAsync(true);
        Assert.True(s.IsDark);
    }

    [Fact]
    public async Task SetTheme_SwitchesAndFiresEvent()
    {
        var s = Make(out _);
        s.RegisterTheme(new FakeTheme("t2"));
        var fired = false;
        s.OnThemeChanged += () => { fired = true; return Task.CompletedTask; };

        await s.SetThemeAsync("t2");

        Assert.Equal("t2", s.CurrentTheme.Id);
        Assert.True(fired);
    }

    [Fact]
    public async Task SetTheme_ThrowsForUnregistered()
    {
        var s = Make(out _);
        await Assert.ThrowsAsync<InvalidOperationException>(() => s.SetThemeAsync("nope"));
    }

    [Fact]
    public void GeneratePalette_UsesDefaultGenerator_WhenThemeHasNone()
    {
        var s = Make(out _);
        var p = s.GeneratePalette("g", "G", new PaletteSeed("#2B579A"));
        Assert.Equal("#2B579A", p.Light.Primary); // default generator keeps the seed as primary
    }

    [Fact]
    public async Task GeneratePalette_UsesCurrentThemeGenerator_WhenPresent()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new FakeGen()), Pal("p1"), ThemeMode.Light);
        var p = s.GeneratePalette("g", "G", new PaletteSeed("#2B579A"));
        Assert.Equal("FAKE", p.Name); // routed to the theme's generator

        // switching to a theme without a generator falls back to the default
        s.RegisterTheme(new FakeTheme("t2"));
        await s.SetThemeAsync("t2");
        Assert.Equal("#2B579A", s.GeneratePalette("g2", "G2", new PaletteSeed("#2B579A")).Light.Primary);
    }

    [Fact]
    public void RegisterTheme_And_Palette_NoDuplicates()
    {
        var s = Make(out _);
        s.RegisterTheme(new FakeTheme("t1"));
        s.RegisterPalette(Pal("p1"));
        Assert.Single(s.Themes);
        Assert.Single(s.Palettes);
    }

    [Fact]
    public void Themes_And_Palettes_ReturnCachedSnapshot_UntilMembershipChanges()
    {
        var s = Make(out _);

        // Repeated reads return the same cached instance (no per-access allocation).
        var themes1 = s.Themes;
        var palettes1 = s.Palettes;
        Assert.Same(themes1, s.Themes);
        Assert.Same(palettes1, s.Palettes);

        // Registering a new theme invalidates the theme snapshot only.
        s.RegisterTheme(new FakeTheme("t2"));
        Assert.NotSame(themes1, s.Themes);
        Assert.Same(palettes1, s.Palettes);
        Assert.Equal(2, s.Themes.Count);

        // Registering a new palette invalidates the palette snapshot.
        var palettes2 = s.Palettes;
        s.RegisterPalette(Pal("p2"));
        Assert.NotSame(palettes2, s.Palettes);
        Assert.Equal(2, s.Palettes.Count);

        // Registering a duplicate id is a no-op and keeps the cached snapshot.
        var themes2 = s.Themes;
        s.RegisterTheme(new FakeTheme("t2"));
        Assert.Same(themes2, s.Themes);
    }

    [Fact]
    public async Task ApplyDynamicPalette_SeedInstallsOneActivePalette()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        var fired = 0;
        s.OnThemeChanged += () => { fired++; return Task.CompletedTask; };

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        Assert.True(s.IsDynamicPalette);
        Assert.Equal(Palette.DynamicId, s.CurrentPalette.Id);
        Assert.Equal("Dynamic", s.CurrentPalette.Source);
        Assert.Equal("#2B579A", s.CurrentPalette.Light.Primary);
        var dynamic = Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
        Assert.Equal("Dynamic", dynamic.Source);
        Assert.Equal(1, fired);
        Assert.Contains($".{Css.Classes.Theme.ForPalette(Palette.DynamicId)}{{", injector.LastStaticCss);
    }

    [Fact]
    public async Task ApplyDynamicPalette_RepeatedCallReplacesInsteadOfAdding()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));
        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#C2185B"));

        var dynamic = Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
        Assert.Equal("#C2185B", dynamic.Light.Primary);
        Assert.Equal("#C2185B", s.CurrentPalette.Light.Primary);
        Assert.Equal(2, s.Palettes.Count);   // the registered p1 and the one dynamic palette
    }

    [Fact]
    public async Task ApplyDynamicPalette_CuratedPaletteKeepsItsColorsAndDropsTheAsset()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        var curated = Pal("curated", light: "#123456", dark: "#654321") with { StyleAsset = "curated.css" };

        await s.ApplyDynamicPaletteAsync(curated);

        Assert.True(s.IsDynamicPalette);
        Assert.Equal(Palette.DynamicId, s.CurrentPalette.Id);
        Assert.Equal("Dynamic", s.CurrentPalette.Name);
        Assert.Equal("Dynamic", s.CurrentPalette.Source);
        Assert.Null(s.CurrentPalette.StyleAsset);
        Assert.Equal("#123456", s.CurrentPalette.Light.Primary);
        Assert.Single(s.Palettes, p => p.Id == Palette.DynamicId);
    }

    [Fact]
    public async Task ApplyDynamicPalette_InDarkModeInjectsTheDarkScheme()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"),
            ThemeMode.Dark, ThemeDelivery.Inject);

        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        Assert.True(s.IsDark);
        Assert.Equal("#010203", injector.LastColors!.Primary);
    }

    [Fact]
    public async Task LeavingTheDynamicPalette_ClearsTheFlag()
    {
        var injector = new FakeInjector();
        var s = new ThemeService(injector, new FakeTheme("t1", new SeedGen()), Pal("p1"), ThemeMode.Light);
        await s.ApplyDynamicPaletteAsync(new PaletteSeed("#2B579A"));

        await s.SetPaletteAsync("p1");

        Assert.False(s.IsDynamicPalette);
        Assert.Equal("p1", s.CurrentPalette.Id);
    }
}
