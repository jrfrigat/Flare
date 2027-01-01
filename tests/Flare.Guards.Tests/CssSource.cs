using System.Text.RegularExpressions;

namespace Flare.Guards.Tests;

/// <summary>
/// Reads a core component stylesheet together with every part split out of it, in manifest order.
/// A guard that names `datagrid.css` means the grid stylesheet as a whole, not only its first part.
/// </summary>
internal static class CssSource
{
    public static string ReadCore(string file)
    {
        var root = FindRepoRoot();
        var cssDir = Path.Combine(root, "src", "Flare.Components", "wwwroot", "css");
        var manifest = File.ReadAllText(Path.Combine(root, "src", "Flare.Components", "flare-components.imports.css"));
        var stem = Path.GetFileNameWithoutExtension(file);
        var names = Regex.Matches(manifest, @"@import\s+(?:url\()?['""]([^'""]+)['""]")
            .Select(m => m.Groups[1].Value)
            .Where(n => n == file || n.StartsWith(stem + ".", StringComparison.Ordinal))
            .ToList();
        if (names.Count == 0) names.Add(file);
        return string.Concat(names.Select(n => File.ReadAllText(Path.Combine(cssDir, n))));
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;

        throw new DirectoryNotFoundException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
