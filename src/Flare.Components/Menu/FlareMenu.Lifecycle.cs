using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.JSInterop;
using Flare.Abstractions;
using Flare.Abstractions.Tokens;
using Flare.Theming;
using Flare.Components.Resources;
using Flare.Components.Services;
using Flare.Components.Security;
using Flare.Icons;

namespace Flare.Components;

// Programmatic open and close lifecycle for FlareMenu.
public partial class FlareMenu
{
    /// <summary>Opens the menu programmatically (no-op if already open) and raises <see cref="OnToggle"/>.</summary>
    public async Task OpenAsync()
    {
        if (_open) return;
        // Opened from code, with no way to know what the user was doing: leave the highlight off, the same
        // as a click. A keyboard user's first arrow key still lands on the first item.
        _openedByKeyboard = false;
        _openedByHover = false;
        _openedAtPoint = false;
        _open = true;
        if (MenuBarContext is { } bar) await bar.NotifyOpenedAsync(this);
        await OnToggle.InvokeAsync(true);
        StateHasChanged();
    }

    /// <summary>Closes the menu (also callable programmatically), clears registered items and keyboard
    /// focus, and raises <see cref="OnToggle"/>.</summary>
    public Task CloseAsync() => CloseCoreAsync(restoreFocusIfUnclaimed: false);

    // An item's action has already run by the time its menu closes. That action may have moved the focus
    // into a dialog or a field, so the close asks the browser to restore only an unclaimed focus.
    internal Task CloseFromItemAsync() => CloseCoreAsync(restoreFocusIfUnclaimed: true);

    private async Task CloseCoreAsync(bool restoreFocusIfUnclaimed)
    {
        if (!_open) return;
        _restoreFocusIfUnclaimed = restoreFocusIfUnclaimed;
        _open = false;
        _openedByHover = false;
        _openedAtPoint = false;
        MenuBarContext?.NotifyClosed(this);
        _items.Clear();
        _focusedItem = null;
        _openedByKeyboard = false;
        _cursorX = null;
        _cursorY = null;

        await OnToggle.InvokeAsync(false);
#pragma warning disable BL0012 // Public API: callers outside the renderer need this render.
        StateHasChanged();
#pragma warning restore BL0012
    }

    // Called by the bar when another top-level menu takes over. The focus must not snap back to this
    // menu's activator: the replacement is about to move it into its own panel.
    internal async Task CloseFromMenuBarAsync()
    {
        if (!_open) return;
        _suppressActivatorFocus = true;
        await CloseAsync();
    }
}
