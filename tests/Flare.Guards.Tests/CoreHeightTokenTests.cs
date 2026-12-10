namespace Flare.Guards.Tests;

/// <summary>
/// Guards the two remaining core height caps against sliding back to unnamed literals: the code
/// block's suggestion popup and the transfer lists must read a named custom property with a
/// base-token fallback.
/// </summary>
public sealed class CoreHeightTokenTests
{
    [Fact]
    public void CodeBlockSuggestions_ReadAHeightToken()
    {
        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "Flare.Components", "wwwroot", "css", "codeblock.css"));

        Assert.Contains($"var({Css.Tokens.CodeBlock.SuggestionsMaxHeight}", css);
        Assert.DoesNotContain("max-height: 16rem", css);
    }

    [Fact]
    public void TransferLists_ReadAHeightToken()
    {
        var css = File.ReadAllText(Path.Combine(FindRepoRoot(), "src", "Flare.Components.Transfer", "wwwroot", "css", "transfer.css"));

        Assert.Contains("var(--flare-transfer-list-max-height", css);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "src", "Flare.Components")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
