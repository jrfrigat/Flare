using System.Text;
using System.Text.RegularExpressions;

namespace Flare.Tools.CssAudit;

// CSS class/token collection and comparison helpers for the CSS audit tool.
internal static partial class Program
{
    // Matches a class selector: a '.' followed by a flare-* identifier. No lookbehind, so compound
    // selectors (".a.b") are both captured; the "flare-" prefix rules out CSS decimals (.5rem).
    private static readonly Regex ClassRx =
        new(@"\.(flare-[A-Za-z0-9_-]+)", RegexOptions.Compiled);

    internal static SortedDictionary<string, SortedSet<string>> CollectCssClasses(params string[] cssDirs)
    {
        var map = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var cssDir in cssDirs)
        {
            if (!Directory.Exists(cssDir)) continue;
            foreach (var path in Directory.EnumerateFiles(cssDir, "*.css", SearchOption.AllDirectories).OrderBy(p => p))
            {
                var text = StripCommentsAndStrings(File.ReadAllText(path));
                // For theme CSS, prefix the file with the theme name (button.css exists in several themes).
                var tm = Regex.Match(path, @"Flare\.Theme\.([^\\/]+)");
                var file = tm.Success ? $"{tm.Groups[1].Value}/{Path.GetFileName(path)}" : Path.GetFileName(path);
                foreach (Match m in ClassRx.Matches(text))
                {
                    var cls = m.Groups[1].Value;
                    (map.TryGetValue(cls, out var files) ? files : map[cls] = new(StringComparer.Ordinal)).Add(file);
                }
            }
        }
        return map;
    }

    // Internal registries count too: a package whose CSS variables have no C# caller keeps its names
    // internal rather than growing the public API for the audit's sake.
    private static readonly Regex NestedClassRx =
        new(@"(?:public|internal)\s+static\s+class\s+([A-Za-z_]\w*)", RegexOptions.Compiled);
    private static readonly Regex ConstRx =
        new(@"(?:public|internal)\s+const\s+string\s+([A-Za-z_]\w*)\s*=\s*""([^""]*)""", RegexOptions.Compiled);

    // Read constants from every per-component partial under CssClasses/ (the monolithic
    // CssClasses.cs is now near-empty after the refactoring).
    internal static ConstSet CollectConstants(params string[] cssClassesDirs)
    {
        var set = new ConstSet();
        foreach (var file in cssClassesDirs.Where(Directory.Exists)
                     .SelectMany(dir => Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
                     .OrderBy(p => p, StringComparer.Ordinal))
        {
            string current = "CssClasses";
            foreach (var raw in File.ReadAllLines(file))
            {
                var nm = NestedClassRx.Match(raw);
                if (nm.Success && nm.Groups[1].Value != "CssClasses")
                    current = nm.Groups[1].Value;

                var cm = ConstRx.Match(raw);
                if (cm.Success)
                    set.Add(cm.Groups[2].Value, current, cm.Groups[1].Value);
            }
        }
        return set;
    }

    private static string StripCommentsAndStrings(string css)
    {
        css = Regex.Replace(css, @"/\*.*?\*/", " ", RegexOptions.Singleline); // comments
        css = Regex.Replace(css, "\"[^\"]*\"|'[^']*'", " ");                  // string values
        return css;
    }


    // A --flare-* custom property. The literal "--flare" (dash-dash-f) rules out the private
    // --_flare-* internals (there the '--' is followed by '_'). Comments/strings are stripped first so
    // a doc mention like "--flare-x-*" cannot leak in as a fake token.
    private static readonly Regex TokenRx = new(@"--flare-[a-z0-9-]+", RegexOptions.Compiled);
    private static readonly Regex StringLitRx = new("\"([^\"\\\\]|\\\\.)*\"", RegexOptions.Compiled);

    /// <summary>
    /// Every distinct <c>--flare-*</c> token that appears (read via <c>var()</c> or defined) in the CSS
    /// under <paramref name="cssDirs"/>, mapped to the file(s) that mention it. The token counterpart of
    /// <see cref="CollectCssClasses"/>.
    /// </summary>
    internal static SortedDictionary<string, SortedSet<string>> CollectCssTokens(params string[] cssDirs)
    {
        var map = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
        foreach (var cssDir in cssDirs)
        {
            if (!Directory.Exists(cssDir)) continue;
            foreach (var path in Directory.EnumerateFiles(cssDir, "*.css", SearchOption.AllDirectories).OrderBy(p => p))
            {
                var text = StripCommentsAndStrings(File.ReadAllText(path));
                var tm = Regex.Match(path, @"Flare\.Theme\.([^\\/]+)");
                var file = tm.Success ? $"{tm.Groups[1].Value}/{Path.GetFileName(path)}" : Path.GetFileName(path);
                foreach (Match m in TokenRx.Matches(text))
                {
                    var tok = m.Value.TrimEnd('-'); // defensive: never key on a trailing separator
                    if (tok.Length <= "--flare-".Length) continue;
                    (map.TryGetValue(tok, out var files) ? files : map[tok] = new(StringComparer.Ordinal)).Add(file);
                }
            }
        }
        return map;
    }

    /// <summary>
    /// Adds every <c>--flare-*</c> token referenced from component <c>.razor</c>/<c>.cs</c> (e.g. a
    /// <c>ReadTokenNum("--flare-progress-wave-amplitude")</c> call or an inline style string) to
    /// <paramref name="map"/>. These are real usages the CSS scan misses, so a token consumed only in C#
    /// is not mis-reported as dead. Token NAME constants live in Flare.Abstractions, not here, so scanning
    /// Flare.Components code cannot pick up the declarations themselves.
    /// </summary>
    internal static void AddComponentCodeTokens(SortedDictionary<string, SortedSet<string>> map, string componentRoot)
    {
        if (!Directory.Exists(componentRoot)) return;
        foreach (var path in Directory.EnumerateFiles(componentRoot, "*.*", SearchOption.AllDirectories))
        {
            var ext = Path.GetExtension(path);
            if (ext is not ".razor" and not ".cs") continue;
            if (path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                || path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)) continue;
            var text = File.ReadAllText(path);
            var file = Path.GetFileName(path);
            // A token is genuinely CONSUMED by code only inside a double-quoted string literal
            // (inline style, ReadToken argument, class-builder). Scanning raw text would also pick up
            // token names mentioned in XML-doc comments (e.g. <c>--flare-tabs-*</c>), a false positive.
            foreach (Match lit in StringLitRx.Matches(text))
            {
                foreach (Match m in TokenRx.Matches(lit.Value))
                {
                    var tok = m.Value.TrimEnd('-');
                    if (tok.Length <= "--flare-".Length) continue;
                    (map.TryGetValue(tok, out var files) ? files : map[tok] = new(StringComparer.Ordinal)).Add(file);
                }
            }
        }
    }

    // A qualified reference to a token constant, e.g. `Chart.BarRadius` or `ProgressField.CircularGap`.
    // Matching only the last two segments keeps `Css.Tokens.Chart.BarRadius` and a `using`-shortened
    // `Chart.BarRadius` on the same footing.
    private static readonly Regex QualifiedRefRx =
        new(@"\b([A-Z][A-Za-z0-9_]*)\.([A-Z][A-Za-z0-9_]*)\b", RegexOptions.Compiled);

    /// <summary>
    /// Adds every token whose <c>Css.Tokens</c> CONSTANT is referenced from code under
    /// <paramref name="codeRoot"/> - <c>ReadTokenNum(Css.Tokens.Chart.BarRadius)</c>, a style string built
    /// from <c>Chart.SeriesVar(i)</c>, and so on.
    /// <para>
    /// <see cref="AddComponentCodeTokens"/> only sees a token spelled out inside a string literal, so a
    /// component that does the RIGHT thing and goes through the constant was reported as though the token
    /// were dead. That punished the better practice: FlareChart's whole token surface came back [T-] on the
    /// first run after it was introduced. Resolving the reference back to its value fixes the direction.
    /// </para>
    /// </summary>
    internal static void AddConstantReferenceTokens(
        SortedDictionary<string, SortedSet<string>> map, ConstSet constants, string codeRoot)
    {
        if (!Directory.Exists(codeRoot)) return;

        var byRef = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (owner, field, value) in constants.Declarations())
            byRef[$"{owner}.{field}"] = value;
        if (byRef.Count == 0) return;

        foreach (var path in Directory.EnumerateFiles(codeRoot, "*.*", SearchOption.AllDirectories))
        {
            var ext = Path.GetExtension(path);
            if (ext is not ".razor" and not ".cs") continue;
            if (path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)
                || path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal)) continue;

            var text = File.ReadAllText(path);
            var file = Path.GetFileName(path);
            foreach (Match m in QualifiedRefRx.Matches(text))
                if (byRef.TryGetValue(m.Value, out var tok))
                    (map.TryGetValue(tok, out var files) ? files : map[tok] = new(StringComparer.Ordinal)).Add(file);
        }
    }

    /// <summary>
    /// Adds tokens that a token record's member defaults to (<c>= Var(Css.Tokens.Spacing.S3)</c>). A default is
    /// a real consumer of the token it names, but the <c>[CssVar]</c> attributes on the same lines name the
    /// member's own variable, not a use - so only the initializer after <c>{ get; init; } =</c> is read.
    /// </summary>
    internal static void AddDefaultReferenceTokens(
        SortedDictionary<string, SortedSet<string>> map, ConstSet constants, string recordsRoot)
    {
        if (!Directory.Exists(recordsRoot)) return;
        var byRef = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (owner, field, value) in constants.Declarations())
            byRef[$"{owner}.{field}"] = value;
        foreach (var path in Directory.EnumerateFiles(recordsRoot, "*.cs", SearchOption.AllDirectories))
        {
            var file = Path.GetFileName(path);
            foreach (Match init in DefaultInitializerRx.Matches(File.ReadAllText(path)))
                foreach (Match m in QualifiedRefRx.Matches(init.Groups[1].Value))
                    if (byRef.TryGetValue(m.Value, out var tok))
                        (map.TryGetValue(tok, out var files) ? files : map[tok] = new(StringComparer.Ordinal)).Add(file);
        }
    }

    private static readonly Regex DefaultInitializerRx =
        new(@"\{\s*get;\s*init;\s*\}\s*=\s*([^;]+);", RegexOptions.Compiled);

    private static readonly Regex TokenConstDeclRx =
        new(@"^\s*public\s+const\s+string\s+([A-Za-z0-9_]+)\s*=", RegexOptions.Compiled);

    /// <summary>
    /// Adds tokens that a token class consumes through its OWN accessor - the palette indexer on
    /// <c>Css.Tokens.Chart</c> holds <c>Series1..Series12</c> in an array and hands them out by index, so no
    /// consumer ever names them and the plain scans see twelve dead constants. Declaration lines are
    /// skipped, so a constant that is only declared still reports as dead; only a reference from another
    /// member of the same file counts.
    /// </summary>
    internal static void AddIntraClassTokenReferences(
        SortedDictionary<string, SortedSet<string>> map, params string[] tokenDirs)
    {
        foreach (var dir in tokenDirs)
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var path in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
            {
                if (path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)) continue;

                var lines = File.ReadAllLines(path);
                var declared = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (var raw in lines)
                {
                    var dm = TokenConstDeclRx.Match(raw);
                    var cm = ConstRx.Match(raw);
                    if (dm.Success && cm.Success && cm.Groups[2].Value.StartsWith("--flare-", StringComparison.Ordinal))
                        declared[dm.Groups[1].Value] = cm.Groups[2].Value;
                }
                if (declared.Count == 0) continue;

                var file = Path.GetFileName(path);
                foreach (var raw in lines)
                {
                    if (TokenConstDeclRx.IsMatch(raw)) continue;   // the declaration is not a usage
                    foreach (Match m in IdentifierRx.Matches(raw))
                        if (declared.TryGetValue(m.Value, out var tok))
                            (map.TryGetValue(tok, out var files) ? files : map[tok] = new(StringComparer.Ordinal)).Add(file);
                }
            }
        }
    }

    private static readonly Regex IdentifierRx = new(@"\b[A-Z][A-Za-z0-9_]*\b", RegexOptions.Compiled);

    /// <summary>
    /// Every <c>--flare-*</c> constant declared under <c>Flare.Abstractions/Css/Tokens</c>. The token
    /// counterpart of <see cref="CollectConstants"/>; skips non-token consts (the <c>--fc-*</c> local
    /// colors and the <c>xs</c>/<c>top-left</c> Size/Side vocab) by keeping only <c>--flare-</c> values.
    /// </summary>
    internal static ConstSet CollectTokenConstants(params string[] dirs)
    {
        var set = new ConstSet("Css.Tokens");
        foreach (var dir in dirs)
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories)
                         .OrderBy(p => p, StringComparer.Ordinal))
            {
                if (file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal)) continue;
                // Brace depth, not just "the last class line seen": a token class can nest, and a constant
                // declared in the OUTER class after an inner one closes belongs to the outer. Tracking only
                // the last declaration attributed ProgressField's eight wave tokens to its nested
                // CircularWidth, so a component referencing Css.Tokens.ProgressField.WaveSpeed did not
                // resolve and the token reported as dead.
                var scope = new Stack<(string Name, int Depth)>();
                scope.Push(("Tokens", 0));
                string? pending = null;
                var depth = 0;

                foreach (var raw in File.ReadAllLines(file))
                {
                    var nm = NestedClassRx.Match(raw);
                    if (nm.Success) pending = nm.Groups[1].Value;

                    var cm = ConstRx.Match(raw);
                    if (cm.Success && cm.Groups[2].Value.StartsWith("--flare-", StringComparison.Ordinal))
                        set.Add(cm.Groups[2].Value, scope.Peek().Name, cm.Groups[1].Value);

                    foreach (var ch in raw)
                    {
                        if (ch == '{')
                        {
                            depth++;
                            if (pending is not null) { scope.Push((pending, depth)); pending = null; }
                        }
                        else if (ch == '}')
                        {
                            if (scope.Count > 1 && scope.Peek().Depth == depth) scope.Pop();
                            depth--;
                        }
                    }
                }
            }
        }
        return set;
    }

    // A semantic-scale / role primitive: color role, shape/spacing/elevation/motion scale, typescale, or
    // interaction-state opacity. These are framework tokens themes set and consumers may use, so they are
    // legitimately declared even when no base component CSS reads that particular value.
    private static readonly Regex SemanticScaleRx = new(
        @"^--flare-(color|shape|spacing|typescale|motion|state|elevation|shadow)-", RegexOptions.Compiled);
    private static bool IsSemanticScaleToken(string token) => SemanticScaleRx.IsMatch(token);

    // Per-instance / structural CSS custom properties a component sets on an element at runtime (via an
    // inline style computed in C#), NOT theme-configurable design tokens - the token counterpart of the
    // element-scoped --fc-* colors. They legitimately have no Css.Tokens constant, so they are not [T+].
    private static readonly HashSet<string> InstanceVarExact = new(StringComparer.Ordinal)
    {
        "--flare-color", "--flare-color-on", "--flare-elevation", "--flare-chart-dot", "--flare-swatch",
        "--flare-slider-length", "--flare-tab-label-rotation", "--flare-toc-depth", "--flare-vtree-indent",
        "--flare-textarea-max-lines", "--flare-layout-cols", "--flare-col-start",
    };
    private static readonly string[] InstanceVarPrefixes = { "--flare-col-span", "--flare-dial-", "--flare-z-" };
    private static bool IsInstanceVar(string token) =>
        InstanceVarExact.Contains(token)
        || Array.Exists(InstanceVarPrefixes, p => token == p || token.StartsWith(p + "-", StringComparison.Ordinal) || token.StartsWith(p, StringComparison.Ordinal) && p.EndsWith("-", StringComparison.Ordinal));

    // The three token sync reports, shared by the CLI `tokens` verb and CssAudit.RunTokens.
    //   Plus  -> tokens read in Flare.Components CSS with no Css.Tokens const (and not covered by a
    //            declared prefix const or a known runtime-prefix family like --flare-typescale-*)
    //   Minus -> Css.Tokens consts referenced by NO CSS at all (component or theme), directly or as a
    //            prefix -- i.e. dead or aliased token constants
    //   Tilde -> tokens a theme references that are neither declared nor present in the base CSS
    internal static (List<string> Plus, List<string> Minus, List<string> Tilde) CompareTokens(
        SortedDictionary<string, SortedSet<string>> css, ConstSet constants,
        SortedDictionary<string, SortedSet<string>>? themeCss, string[] knownPrefixes)
    {
        var consts = constants.Values;
        var themeKeys = (themeCss?.Keys ?? Enumerable.Empty<string>()).ToList();
        var allCss = new HashSet<string>(css.Keys, StringComparer.Ordinal);
        foreach (var k in themeKeys) allCss.Add(k);

        // A token is DECLARED if a const names it exactly, a const is a segment prefix of it (the
        // --flare-btn-label -> --flare-btn-label-md-font runtime-prefix pattern), or it belongs to a
        // known runtime-prefix family (typescale names come from Typography.Font/Weight/... methods).
        bool DeclaredByConst(string t) =>
            consts.Contains(t) || consts.Any(c => t.Length > c.Length && t.StartsWith(c + "-", StringComparison.Ordinal));
        bool DeclaredByPrefix(string t) =>
            knownPrefixes.Any(p => t == p || t.StartsWith(p + "-", StringComparison.Ordinal));
        bool Declared(string t) => DeclaredByConst(t) || DeclaredByPrefix(t);

        // A const is USED if any CSS token equals it or expands it (const is a segment prefix).
        bool UsedInCss(string c) =>
            allCss.Contains(c) || allCss.Any(t => t.Length > c.Length && t.StartsWith(c + "-", StringComparison.Ordinal));

        var plus = css.Keys.Where(t => !Declared(t) && !IsInstanceVar(t))
            .OrderBy(t => t, StringComparer.Ordinal).ToList();
        // A semantic-scale/role primitive (color/shape/spacing/typescale/motion/state/elevation) is a
        // framework token themes set and consumers may use; it is legitimately declared even when no base
        // component CSS reads that particular value, so it is exempt from the "unused const" report.
        var minus = consts.Where(c => !UsedInCss(c) && !IsSemanticScaleToken(c))
            .OrderBy(c => c, StringComparer.Ordinal).ToList();
        var tilde = themeKeys.Where(t => !Declared(t) && !css.ContainsKey(t))
            .OrderBy(t => t, StringComparer.Ordinal).ToList();
        return (plus, minus, tilde);
    }

    // Prefer the file whose name matches the class prefix (avoids dumping into shared files like a11y.css).
    private static string PickOwningFile(string cls, SortedSet<string> files)
    {
        foreach (var f in files)
            if (cls.StartsWith("flare-" + Path.GetFileNameWithoutExtension(f), StringComparison.Ordinal))
                return f;
        return files.FirstOrDefault(f => !string.Equals(f, "a11y.css", StringComparison.OrdinalIgnoreCase)) ?? files.First();
    }


    private static string FieldName(string cls, string filePrefix)
    {
        var rest = cls.StartsWith(filePrefix + "--", StringComparison.Ordinal) ? cls[(filePrefix.Length)..]
                 : cls.StartsWith(filePrefix + "__", StringComparison.Ordinal) ? cls[(filePrefix.Length)..]
                 : cls == filePrefix ? ""
                 : cls.StartsWith("flare-", StringComparison.Ordinal) ? cls["flare-".Length..]
                 : cls;
        var name = Pascal(rest);
        return string.IsNullOrEmpty(name) ? "Root" : name;
    }

    private static string Pascal(string s)
    {
        var parts = Regex.Split(s, @"[^A-Za-z0-9]+").Where(p => p.Length > 0);
        var sb = new StringBuilder();
        foreach (var p in parts)
            sb.Append(char.ToUpperInvariant(p[0])).Append(p[1..]);
        var name = sb.ToString();
        // Ensure a valid C# identifier (numeric span classes like flare-col--1 -> "N1").
        if (name.Length > 0 && char.IsDigit(name[0])) name = "N" + name;
        return name;
    }
}
