using System.Text.Json;
using Microsoft.Playwright;

namespace Flare.Browser.Tests;

/// <summary>
/// Waits for a script module to take over an element. A marker in the markup proves only that Blazor rendered it: on
/// a slow machine a key or a pointer sent before the module attaches reaches an element nobody listens to yet.
/// </summary>
internal static class ListenerWait
{
    /// <summary>Returns once the first element matching <paramref name="selector"/> has a listener of <paramref name="type"/>.</summary>
    public static Task ForAsync(IPage page, string selector, string type) =>
        WaitAsync(page, $"document.querySelector({JsonSerializer.Serialize(selector)})", type,
            $"No '{type}' listener on {selector}.");

    /// <summary>Returns once the document itself has a listener of <paramref name="type"/> (global shortcuts).</summary>
    public static Task ForDocumentAsync(IPage page, string type) =>
        WaitAsync(page, "document", type, $"No '{type}' listener on document.");

    private static async Task WaitAsync(IPage page, string expression, string type, string failure)
    {
        var cdp = await page.Context.NewCDPSessionAsync(page);
        try
        {
            var deadline = DateTime.UtcNow.AddSeconds(15);
            while (true)
            {
                if (await HasListenerAsync(cdp, expression, type)) return;
                if (DateTime.UtcNow > deadline) throw new TimeoutException(failure);
                await Task.Delay(100);
            }
        }
        finally
        {
            await cdp.DetachAsync();
        }
    }

    private static async Task<bool> HasListenerAsync(ICDPSession cdp, string expression, string type)
    {
        var found = await cdp.SendAsync("Runtime.evaluate", new()
        {
            ["expression"] = expression,
        });
        if (found is not { } result || !result.GetProperty("result").TryGetProperty("objectId", out var id)) return false;
        var listeners = await cdp.SendAsync("DOMDebugger.getEventListeners", new() { ["objectId"] = id.GetString()! });
        return listeners is { } list
            && list.GetProperty("listeners").EnumerateArray().Any(l => l.GetProperty("type").GetString() == type);
    }
}
