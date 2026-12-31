using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Flare.Components;

public partial class FlareTabs
{
    // The tablist whose keyboard listener and focus reveal are owned by the script module.
    private ElementReference _barRef;
    private ElementReference _keyboardBar;
    private DotNetObjectReference<FlareTabs>? _dotNetRef;
    private bool _jsKeyboardRegistered;
    private int _keyboardRegistrationAttempts;
    private bool _retryKeyboardPending;

    // The C# path for the keys the module owns. It stays bound while the module is registered, because
    // an event attribute cannot take a nullable handler; the early return keeps a live module at one
    // step per key, and the C# path drives navigation only after a failed registration.
    private async Task OnFallbackKeyDown(KeyboardEventArgs e)
    {
        if (_jsKeyboardRegistered) return;
        if (Reorderable && e.AltKey && e.Key is "ArrowLeft" or "ArrowRight")
        {
            await OnTabReorder(e.Key, ThemeService?.IsRtl == true);
            return;
        }
        // No module means no computed-direction read: the resolved theme RTL state is the best truth
        // available, and the module path overrides it with what the browser actually lays out.
        if (e.Key is "Home" or "End" or "ArrowLeft" or "ArrowRight" or "ArrowUp" or "ArrowDown" or "Delete")
            await OnTabNavigation(e.Key, ThemeService?.IsRtl == true);
    }

    // The listener lives in flare-ui.js, which a stale PWA can serve as a failed module. One retry on
    // the next render recovers when the module becomes available; without it the failure was silent
    // and the arrows, Home, End and Delete stayed dead for the life of the page.
    private async Task RegisterKeyboardAsync()
    {
        var wasRegistered = _jsKeyboardRegistered;
        try
        {
            await Ui.RegisterTabKeyboardAsync(_barRef, _dotNetRef!);
            _keyboardBar = _barRef;
            _jsKeyboardRegistered = true;
        }
        catch (InvalidOperationException) { _jsKeyboardRegistered = false; }
        catch (JSDisconnectedException) { _jsKeyboardRegistered = false; }
        catch (JSException) { _jsKeyboardRegistered = false; }

        // The marker is part of the markup: a child tab render can land while the module call is in
        // flight, so the bar has to re-render after the outcome is known or it keeps reporting the
        // C# fallback even though the module owns the keyboard.
        if (_jsKeyboardRegistered != wasRegistered)
            StateHasChanged();

        if (!_jsKeyboardRegistered && _keyboardRegistrationAttempts == 0)
        {
            _keyboardRegistrationAttempts = 1;
            _retryKeyboardPending = true;
            StateHasChanged();
        }
    }

    /// <summary>Activates and focuses the available tab addressed by an orientation-aware navigation key.</summary>
    /// <param name="key">The navigation key whose native scroll behavior was prevented.</param>
    /// <param name="rtl">Whether the tablist resolves to right-to-left in the browser.</param>
    [JSInvokable]
    public async Task OnTabNavigation(string key, bool rtl)
    {
        if (key == "Delete")
        {
            if (_active is { Closeable: true, Disabled: false } tab) await CloseTab(tab);
            return;
        }
        var enabled = _tabs.Where(t => !t.Disabled).ToList();
        if (enabled.Count == 0) return;
        var current = _active is not null ? enabled.IndexOf(_active) : -1;

        var forward = _vertical ? "ArrowDown" : rtl ? "ArrowLeft" : "ArrowRight";
        var backward = _vertical ? "ArrowUp" : rtl ? "ArrowRight" : "ArrowLeft";
        FlareTab? target = key switch
        {
            var k when k == forward => enabled[(current + 1) % enabled.Count],
            var k when k == backward => enabled[current <= 0 ? enabled.Count - 1 : current - 1],
            "Home" => enabled[0],
            "End" => enabled[^1],
            _ => null,
        };
        if (target is null) return;
        await SelectTab(target);
        if (_active == target)
        {
            _focusPending = target;
            StateHasChanged();
        }
    }
}
