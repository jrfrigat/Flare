namespace Flare.Components;

/// <summary>Clipboard access with a non-secure-context fallback. Inject instead of using IJSRuntime.</summary>
public interface IFlareClipboard
{
    /// <summary>Copies text to the clipboard (uses the async Clipboard API, falls back to execCommand).</summary>
    ValueTask CopyAsync(string text);

    /// <summary>Copies HTML and its plain-text alternative as one clipboard item when supported.</summary>
    /// <param name="text">The plain-text alternative, used alone when HTML copying is unavailable.</param>
    /// <param name="html">HTML markup. Encode any untrusted text before including it in the markup.</param>
    ValueTask CopyHtmlAsync(string text, string html) => CopyAsync(text);

    /// <summary>Reads text from the clipboard; returns an empty string if unavailable/denied.</summary>
    ValueTask<string> ReadAsync();
}
