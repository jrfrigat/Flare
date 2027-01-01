using System.Text.RegularExpressions;

namespace Flare.Components.Tests;

/// <summary>Reads the IDE stylesheet from its authored parts in manifest order.</summary>
internal static class IdeCss
{
    public static string Read()
    {
        var root = FindRepoRoot();
        var cssDir = Path.Combine(root, "src", "Flare.Components.IDE", "wwwroot", "css");
        var manifest = File.ReadAllText(Path.Combine(root, "src", "Flare.Components.IDE", "flare-ide.imports.css"));
        var names = Regex.Matches(manifest, @"@import\s+['""]([^'""]+)['""]")
            .Select(match => match.Groups[1].Value);
        return string.Concat(names.Select(name => File.ReadAllText(Path.Combine(cssDir, name))));
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components.IDE")))
                return dir.FullName;

        throw new DirectoryNotFoundException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
