using Flare.Components.Services;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>Default <see cref="IFlareClipboard"/> over the browser clipboard.</summary>
/// <remarks>
/// Plain text can use <c>navigator.clipboard.writeText</c> directly; rich writes, the fallback,
/// and reads use the Flare module.
/// </remarks>
public sealed class FlareClipboardService : FlareJsModule, IFlareClipboard
{
    private readonly IJSRuntime _js;

    /// <param name="js">The JS runtime (injected).</param>
    public FlareClipboardService(IJSRuntime js)
        : base(js, "./_content/Flare.Components/js/flare-components.js") => _js = js;

    /// <summary>Copies the given text to the system clipboard.</summary>
    public async ValueTask CopyAsync(string text)
    {
        try { await _js.InvokeVoidAsync("navigator.clipboard.writeText", text); }
        catch { await InvokeVoidAsync("FlareClipboardFallback.copy", text); }
    }

    /// <inheritdoc />
    public async ValueTask CopyHtmlAsync(string text, string html)
    {
        try
        {
            if (await InvokeAsync<bool>("FlareClipboardFallback.tryCopyHtml", text, html)) return;
        }
        catch (JSException) { }

        await CopyAsync(text);
    }

    /// <summary>Reads the current text contents of the system clipboard.</summary>
    public async ValueTask<string> ReadAsync()
    {
        try { return await InvokeAsync<string>("flareOtp.getClipboardText"); }
        catch { return string.Empty; }
    }
}
