using System.Text;
using System.Text.RegularExpressions;

namespace Flare.Tools.CssAudit;

internal static partial class Program
{
    private static string _root = "";

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var root = FindRepoRoot();
        _root = root ?? "";
        if (root is null)
        {
            Console.Error.WriteLine("Could not locate the repo root (a folder containing src/Flare.Components).");
            return 2;
        }

        var cssDir = Path.Combine(root, "src", "Flare.Components", "wwwroot", "css");
        var cssClassesDir = Path.Combine(root, "src", "Flare.Abstractions", "Css", "Classes");

        if (!Directory.Exists(cssDir)) { Console.Error.WriteLine($"CSS folder not found: {cssDir}"); return 2; }
        if (!Directory.Exists(cssClassesDir)) { Console.Error.WriteLine($"CssClasses folder not found: {cssClassesDir}"); return 2; }

        // The css folder of every theme (Flare.Theme.*/wwwroot/css). Scanned only for the extra
        // "in a theme but not in Flare.Components" report below -- the main analysis stays
        // Flare.Components-vs-constants.
        var srcDir = Path.Combine(root, "src");
        var cssThemeDirs = Directory.GetDirectories(srcDir, "Flare.Theme.*")
            .Select(d => Path.Combine(d, "wwwroot", "css"))
            .Where(Directory.Exists)
            .ToArray();
        var themeClassDirs = ThemeClassDirs(root);

        var css = CollectCssClasses(cssDir);
        var constants = CollectConstants(new[] { cssClassesDir }.Concat(themeClassDirs).ToArray());
        var themeCss = CollectCssClasses(cssThemeDirs);

        // Non-interactive mode.
        var cmd = args.Length > 0 ? args[0].Trim().ToLowerInvariant().TrimStart('-') : null;
        return cmd switch
        {
            "check" => Check(css, constants, themeCss, cssThemeDirs, cssDir) ? 0 : 1,
            "packages" or "pkg" => PackageCheck(root),
            "tokens" => TokenCheck(root),
            "generate" or "gen" => Generate(css, constants),
            "merge" => Merge(css, cssClassesDir),
            null => Menu(css, constants, cssDir, cssClassesDir, themeCss, cssThemeDirs),
            _ => Usage(),
        };
    }

    // Prints the token audit (--flare-* CSS usage vs Css.Tokens constants). Report-only: always returns
    // 0 so it never fails a build or CI step -- tokens are not expected to be fully in sync yet.
    private static int TokenCheck(string? root = null)
    {
        var report = CssAudit.RunTokens(root);
        Console.WriteLine();
        Console.WriteLine("=== Flare Token Audit (report only -- NOT a build gate) ===");
        Console.WriteLine($"  [T+] used in Flare.Components CSS, no Css.Tokens const : {report.TokensMissingConstant.Count}");
        Console.WriteLine($"  [T-] Css.Tokens const with NO CSS reference anywhere   : {report.ConstantsMissingCss.Count}");
        Console.WriteLine($"  [T~] used in a theme, undeclared, not in base CSS      : {report.ThemeOnlyTokens.Count}");
        Console.WriteLine();

        if (report.InSync)
        {
            Console.WriteLine("OK - Css.Tokens and CSS token usage are fully in sync.");
            return 0;
        }

        if (report.TokensMissingConstant.Count > 0)
        {
            Console.WriteLine($"--- {report.TokensMissingConstant.Count} token(s) in CSS but MISSING from Css.Tokens ---");
            foreach (var f in report.TokensMissingConstant) Console.WriteLine($"  {f}");
            Console.WriteLine("      (a component-internal CSS token with a fallback default, or a token that should gain a const)");
            Console.WriteLine();
        }

        if (report.ConstantsMissingCss.Count > 0)
        {
            Console.WriteLine($"--- {report.ConstantsMissingCss.Count} const(s) in Css.Tokens but referenced by NO CSS ---");
            foreach (var f in report.ConstantsMissingCss) Console.WriteLine($"  {f}");
            Console.WriteLine("      (dead or aliased token const, or one consumed only from C#/inline styles)");
            Console.WriteLine();
        }

        if (report.ThemeOnlyTokens.Count > 0)
        {
            Console.WriteLine($"--- {report.ThemeOnlyTokens.Count} token(s) used by a theme but undeclared and absent from base CSS ---");
            foreach (var f in report.ThemeOnlyTokens) Console.WriteLine($"  {f}");
            Console.WriteLine();
        }

        return 0;
    }

    private static int Usage()
    {
        Console.WriteLine("Flare.CssAudit - keeps CssClasses and Css.Tokens in sync with component CSS.");
        Console.WriteLine("Usage: cssaudit [check|packages|tokens|generate|merge]");
        Console.WriteLine("  check     Report classes missing in CssClasses and constants missing in CSS (exit 1 on mismatch).");
        Console.WriteLine("  packages  Same check per optional package (src/Flare.Components.*), each against its own registry.");
        Console.WriteLine("  tokens    Report --flare-* token drift between CSS and Css.Tokens (report only, always exit 0).");
        Console.WriteLine("  generate  Emit C# constants for CSS classes missing from CssClasses, grouped by CSS file.");
        Console.WriteLine("  merge     Add missing CSS class constants directly to the CssClasses partials.");
        Console.WriteLine("  (no arg)  Interactive menu.");
        return 0;
    }

    // Theme/root marker classes the theme system sets on the wrapper element and styles via
    // attribute or compound selectors (e.g. [dir=rtl], .flare-theme-x) -- never a standalone rule.
    internal static bool IsThemeInfrastructure(string cls) =>
        cls is "flare-root" or "flare-rtl"
        || cls.StartsWith("flare-theme-", StringComparison.Ordinal)
        || cls.StartsWith("flare-mode-", StringComparison.Ordinal);

    // Theme names parsed from "...Flare.Theme.<Name>/wwwroot/css" dir paths.
    private static string ThemeNames(string[]? themeDirs) =>
        themeDirs is { Length: > 0 }
            ? string.Join(", ", themeDirs.Select(d => Regex.Match(d, @"Flare\.Theme\.([^\\/]+)").Groups[1].Value)
                                         .Where(n => n.Length > 0))
            : "(none)";



    /// <summary>
    /// Every optional component package: <c>src/Flare.Components.&lt;Name&gt;</c>. The prefix is tested on
    /// the name rather than left to the search pattern, because a Win32 <c>.*</c> also matches a name
    /// with no suffix at all - which quietly pulled <c>Flare.Components</c> itself into the list.
    /// </summary>
    internal static string[] PackageDirs(string root) =>
        Directory.GetDirectories(Path.Combine(root, "src"), "Flare.Components.*")
            .Where(d => Path.GetFileName(d).StartsWith("Flare.Components.", StringComparison.Ordinal))
            .OrderBy(d => d, StringComparer.Ordinal)
            .ToArray();

    // A flare-* name written as text. The lookbehind excludes the three things that are NOT class
    // names: a --flare-* custom property, a data-flare-* attribute, and a path segment such as
    // _content/Flare.Components.IDE/js/flare-ide.js.
    private static readonly Regex BareCssNameRx =
        new(@"(?<![-a-z0-9/.])flare-[a-z0-9_-]+", RegexOptions.Compiled);

    // A class attribute whose value holds no nested quote. A value that DOES nest one (the
    // "@Const @(flag ? Const : "")" shape) is matched only up to that quote, which is enough: the part
    // a name would be spelled in bare is the head.
    private static readonly Regex ClassAttrRx =
        new(@"\b[cC]lass=""([^""]*)""", RegexOptions.Compiled);

    // The last two segments of a Css.Classes[.Package].Owner.Field reference, which is how a component
    // names a class now that nothing spells one out. The quantifier is greedy and the tail is guarded
    // against another dot on purpose: lazy matching took the FIRST two segments, so a package reference
    // such as Css.Classes.Ide.Backstage.NavLabel resolved to "Ide.Backstage" and the real field looked
    // like a name nothing used.
    private static readonly Regex ClassRefRx =
        new(@"Css\.Classes(?:\.\w+)*\.(\w+)\.(\w+)\b(?!\.)", RegexOptions.Compiled);

    /// <summary>
    /// The <c>Owner.Field</c> pairs an assembly's components actually reference, so a constant can be
    /// told apart from a dead one: a class with no CSS rule is a styling hook while something emits it,
    /// and a dead name only when nothing does.
    /// </summary>
    internal static HashSet<string> CollectClassReferences(string sourceDir)
    {
        var refs = new HashSet<string>(StringComparer.Ordinal);
        var sep = Path.DirectorySeparatorChar;

        foreach (var file in Directory.EnumerateFiles(sourceDir, "*.*", SearchOption.AllDirectories)
                     .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                              || f.EndsWith(".razor", StringComparison.OrdinalIgnoreCase)))
        {
            if (file.Contains($"{sep}obj{sep}", StringComparison.Ordinal)
                || file.Contains($"{sep}bin{sep}", StringComparison.Ordinal)
                || file.Contains($"{sep}Css{sep}", StringComparison.Ordinal))
                continue;

            foreach (Match m in ClassRefRx.Matches(File.ReadAllText(file)))
                refs.Add($"{m.Groups[1].Value}.{m.Groups[2].Value}");
        }

        return refs;
    }

    /// <summary>
    /// Written on the line itself, this says the string is not a CSS class despite reading like one.
    /// The reason belongs after it, because a marker without one is an allow-list entry in disguise.
    /// </summary>
    internal const string AllowLiteralMarker = "cssaudit:allow-literal";

    // Block comments in both flavours, C# and Razor. Blanked rather than removed so line numbers in a
    // finding still point at the line the reader will open.
    private static readonly Regex BlockCommentRx =
        new(@"/\*.*?\*/|@\*.*?\*@", RegexOptions.Compiled | RegexOptions.Singleline);

    /// <summary>
    /// Names an assembly writes as text where a constant belongs. Two shapes are reported: a name some
    /// registry already owns, spelled out anywhere in the C#/Razor, and any <c>flare-*</c> name sitting
    /// bare inside a class attribute - which is what an assembled class name looks like.
    /// <para>
    /// Comments are not code, so they are dropped first: a doc comment naming the class it emits is
    /// documentation, and nothing renames along with it. The registry folder is skipped too, being
    /// where the names are declared.
    /// </para>
    /// </summary>
    internal static List<string> ScanSpelledOutNames(string sourceDir, string label, params ConstSet[] registries)
    {
        var known = new HashSet<string>(registries.SelectMany(r => r.Values), StringComparer.Ordinal);
        var findings = new List<string>();
        var sep = Path.DirectorySeparatorChar;

        foreach (var file in Directory.EnumerateFiles(sourceDir, "*.*", SearchOption.AllDirectories)
                     .Where(f => f.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
                              || f.EndsWith(".razor", StringComparison.OrdinalIgnoreCase))
                     .OrderBy(f => f, StringComparer.Ordinal))
        {
            if (file.Contains($"{sep}obj{sep}", StringComparison.Ordinal)
                || file.Contains($"{sep}bin{sep}", StringComparison.Ordinal)
                || file.Contains($"{sep}Css{sep}", StringComparison.Ordinal))
                continue;

            var raw = File.ReadAllText(file);
            var text = BlockCommentRx.Replace(raw, m => Regex.Replace(m.Value, @"[^\r\n]", " "));

            var rawLines = raw.Replace("\r\n", "\n").Split('\n');
            var lines = text.Replace("\r\n", "\n").Split('\n');
            for (var i = 0; i < lines.Length; i++)
            {
                // The one legitimate reason to write a name out is that it is not a class at all - a
                // storage key that happens to read like one. Marking the line says so where a reader
                // will see it, and is greppable, which an unexplained allow-list is not.
                if (rawLines[i].Contains(AllowLiteralMarker, StringComparison.Ordinal)) continue;

                var line = lines[i];
                var slashes = line.IndexOf("//", StringComparison.Ordinal);
                if (slashes >= 0) line = line[..slashes];

                foreach (Match m in BareCssNameRx.Matches(line))
                    if (known.Contains(m.Value))
                        findings.Add($"[L] {label}: \"{m.Value}\" spelled out, {Path.GetFileName(file)}:{i + 1}");

                foreach (Match attr in ClassAttrRx.Matches(line))
                    foreach (Match m in BareCssNameRx.Matches(attr.Groups[1].Value))
                        if (!known.Contains(m.Value))
                            findings.Add($"[L] {label}: \"{m.Value}\" is a class nothing declares, "
                                + $"{Path.GetFileName(file)}:{i + 1}");
            }
        }

        return findings;
    }

    // Prints the optional-package audit: each package's own CSS against its own registry.
    private static int PackageCheck(string root)
    {
        var report = CssAudit.RunPackages(root);
        Console.WriteLine();
        Console.WriteLine("=== Flare Optional-Package CSS Audit ===");
        Console.WriteLine($"  packages examined                                : {report.Packages.Count}");
        Console.WriteLine($"  [+] in a package's CSS, no constant              : {report.ClassesMissingConstant.Count}");
        Console.WriteLine($"  [-] constant declared, no rule                   : {report.ConstantsMissingCss.Count}");
        Console.WriteLine($"  [L] name spelled out instead of named            : {report.NamesSpelledOut.Count}");
        Console.WriteLine($"  [h] emitted, no rule (hooks - reported, not failed): {report.StylingHooks.Count}");
        Console.WriteLine();

        if (report.StylingHooks.Count > 0)
        {
            foreach (var hook in report.StylingHooks) Console.WriteLine($"  {hook}");
            Console.WriteLine("      (a class on an element its parent lays out, kept so a theme can reach it)");
            Console.WriteLine();
        }

        if (report.InSync)
        {
            Console.WriteLine("OK - every optional package's CSS, registry and markup agree.");
            return 0;
        }

        foreach (var finding in report.AllFindings) Console.WriteLine($"  {finding}");
        Console.WriteLine();
        return 1;
    }



    internal static string? FindRepoRoot()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;
            dir = dir.Parent;
        }
        // Fall back to walking up from the binary location.
        dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
