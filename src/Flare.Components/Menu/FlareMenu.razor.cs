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

// Code-behind for FlareMenu: parameters, open/close lifecycle, keyboard navigation and focus.
/// <summary>Dropdown menu with activator, panel placement, keyboard navigation and submenus.</summary>
public partial class FlareMenu
{
    /// <summary>
    /// Element that opens the menu when clicked. The slot receives a
    /// <see cref="FlareMenuActivatorContext"/>, whose <c>Attributes</c> belong on the focusable element
    /// inside it - <c>&lt;FlareButton @attributes="context.Attributes"&gt;</c> - so that the button a
    /// screen reader lands on is the one announcing the menu and whether it is open.
    /// </summary>
    [Parameter] public RenderFragment<FlareMenuActivatorContext>? Activator { get; set; }
    /// <summary>
    /// Menu items rendered inside the dropdown panel. Keyboard order follows the order the items
    /// mount. Reordering them with <c>@key</c> while the menu is OPEN is not supported: Blazor moves
    /// the existing components without re-registering them, so the rendered order changes and the
    /// arrow keys keep the previous sequence. Render the list in its final order before opening it.
    /// </summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
    /// <summary>Logical activator edge the panel aligns to. Start is right in RTL and left in LTR.</summary>
    [Parameter] public MenuAnchor Anchor { get; set; } = MenuAnchor.BottomStart;
    /// <summary>Accessible label for the menu panel (role="menu").</summary>
    [Parameter] public string? AriaLabel { get; set; }
    /// <summary>Callback triggered whenever the menu open state changes.</summary>
    [Parameter] public EventCallback<bool> OnToggle { get; set; }
    /// <summary>Reduces item height/padding for a denser menu (consistent with other components' Dense).</summary>
    [Parameter] public bool Dense { get; set; }
    /// <summary>How the menu opens from its activator. <see cref="MenuActivation.RightClick"/> turns it into a
    /// context menu (and suppresses the browser's own menu).</summary>
    [Parameter] public MenuActivation Activation { get; set; } = MenuActivation.LeftClick;
    /// <summary>Opens the panel pinned to the pointer position instead of the activator corner - the
    /// expected behavior for a context menu.</summary>
    [Parameter] public bool PositionAtCursor { get; set; }
    /// <summary>Optional CSS max-height for the panel (e.g. <c>"20rem"</c>); a longer list scrolls instead
    /// of overflowing the viewport.</summary>
    [Parameter] public string? MaxHeight { get; set; }

    /// <summary>
    /// Declares that the panel holds ordinary focusable content - buttons, fields, anything that answers
    /// the keyboard itself - rather than <see cref="FlareMenuItem"/> entries. A menu of items keeps the
    /// focus on the panel and moves a highlight over them, so it has to swallow the keys that would
    /// otherwise move the focus away; content that is focusable in its own right needs the opposite, and
    /// swallowing those keys would leave it reachable by nothing but Escape. Set this and the panel
    /// announces itself as a group instead of a menu and lets Tab, Enter and Space through. Escape still
    /// closes either way.
    /// </summary>
    [Parameter] public bool FreeContent { get; set; }

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Menu.Root;

    private string? _denseClass => Dense ? Css.Classes.Menu.Dense : null;

    // A panel of menu items is a menu and owns the keyboard; a panel of free content is a plain grouping
    // of things that own it themselves. Both facts follow from the same parameter, so they cannot drift.
    private string _panelRole => FreeContent ? "group" : "menu";
    private bool _ownsKeyboard => !FreeContent;

    private bool _open;
    private bool _wasOpen;
    // Pointer coordinates captured when a menu opens at the cursor (context menu / PositionAtCursor).
    private double? _cursorX;
    private double? _cursorY;
    private ElementReference _panelEl;
    private ElementReference _activatorEl;
    private readonly AnchoredLayer _layer = new();
    private DotNetObjectReference<FlareMenu>? _selfRef;
    private bool _escapeLayerRegistered;
    private bool _disposing;
    private IMenuEntry? _focusedItem;
    // Whether this opening came from the keyboard, which decides if an item starts out active. A pointer
    // user is looking at where they clicked and has no use for a highlight on the first item; a keyboard
    // user has nowhere to look without one. A click raised by Enter/Space on the activator carries
    // detail 0, which is how the two are told apart.
    private bool _openedByKeyboard;
    private readonly List<IMenuEntry> _items = [];
    private readonly string _panelId = "flare-menu-" + Guid.NewGuid().ToString("N")[..8];
    // Stable close/register callbacks shared with every FlareMenuItem via one cascading context.
    private FlareMenuContext? _menuContext;
    // A top-level bar menu shares the backdrop and switches on hover.
    [CascadingParameter] private FlareMenuBarContext? MenuBarContext { get; set; }
    [CascadingParameter] private FlareMenuContext? ParentMenuContext { get; set; }
    // A top-level menu opened by the pointer moving onto its title. A click that follows confirms that
    // switch instead of toggling the menu shut.
    private bool _openedByHover;
    // Set while another menu takes over: focus belongs to the new menu, not back on this activator.
    private bool _suppressActivatorFocus;
    // Set when an item closed the menu: its action may have moved focus into a dialog or a field, so the
    // activator is restored only if nothing claimed the focus.
    private bool _restoreFocusIfUnclaimed;
    // What the activator slot is handed. Rebuilt only when the open state moves: the slot re-renders
    // together with its parent, and a fresh dictionary every frame would allocate for three values that
    // did not change.
    private FlareMenuActivatorContext? _activatorContext;
    private ElementReference _rootEl;
    private bool _dismissRegistered;

    private FlareMenuActivatorContext ActivatorContext =>
        _activatorContext is { } ctx && ctx.Open == _open
            ? ctx
            : _activatorContext = new FlareMenuActivatorContext(_open, _panelId);

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        _menuContext = new FlareMenuContext(CloseAsync, CloseFromItemAsync, RegisterItem, UnregisterItem);
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // A menu is the plainest case of a panel that has to leave its component: it is anchored to a
        // button that can be anywhere - in a card, in a grid cell, in a dialog - and it opens outside
        // whatever box that button sits in. The placement engine positions it and raises it into the top
        // layer; the CSS below only says what it looks like and where it rests for one frame.
        await _layer.SyncAsync(Overlay, _open, _activatorEl, _panelEl, new AnchoredPanelOptions
        {
            Placement = _placement,
            // The theme decides the distance; the same token places the panel for the frame before this.
            GapToken = Css.Tokens.MenuPanel.Offset,
            AnchorRect = _cursorX is not null && _cursorY is not null
                ? new PanelAnchorRect(_cursorX.Value, _cursorY.Value)
                : null,
        });

        if (_open && !_wasOpen)
        {
            _wasOpen = true;
            // A point-opened panel has no activator to return focus to: read the active element here,
            // immediately before the panel takes focus - the tree row the user right-clicked, say.
            if (_openedAtPoint)
            {
                try
                {
                    await Overlay.RememberFocusAsync(_panelId);
                    _rememberedFocus = true;
                }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
                catch (InvalidOperationException) { }
            }
            // Focus the panel so its keydown handler receives arrow/Home/End/Tab keys. The active item is
            // only started off for a keyboard opening; after a click there is nothing to highlight yet, and
            // the first arrow key still lands on the first item because the index starts at -1.
            if (_openedByKeyboard)
                _focusedItem ??= _items.FirstOrDefault(i => !i.Disabled);
            try { await _panelEl.FocusAsync(); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
            _suppressActivatorFocus = false;
            StateHasChanged();
        }
        else if (!_open && _wasOpen)
        {
            _wasOpen = false;
            // The focus was on the panel, and the panel has just gone: without this it falls to the
            // document body and a keyboard user resumes from the top of the page instead of from the
            // button they pressed. The menu asks the wrapper for its first focusable element rather than
            // holding a reference of its own, because which element the activator is belongs to whoever
            // filled the slot. A point-opened menu instead returns focus to the element remembered before
            // the panel took it, because its wrapper may be empty. A menu that closed because another took
            // over skips this: the new menu owns the focus now. An item or outside dismissal restores
            // only unclaimed focus, so a dialog or field that received focus keeps it.
            if (!_suppressActivatorFocus)
            {
                try
                {
                    if (_rememberedFocus)
                        await Overlay.RestoreRememberedFocusAsync(_panelId, _restoreFocusIfUnclaimed);
                    else if (_restoreFocusIfUnclaimed)
                        await Overlay.FocusFirstIfUnclaimedAsync(_activatorEl);
                    else
                        await Overlay.FocusFirstAsync(_activatorEl);
                }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
            else if (_rememberedFocus)
            {
                // The replacement menu is taking the focus; only drop the entry this one remembered.
                try { await Overlay.ForgetRememberedFocusAsync(_panelId); }
                catch (JSDisconnectedException) { }
                catch (JSException) { }
            }
            _rememberedFocus = false;
            _restoreFocusIfUnclaimed = false;
            _suppressActivatorFocus = false;
        }

        // The open menu owns Escape: it registers as the topmost layer, so a dialog around it stays open even
        // though the panel, not the activator, holds the focus.
        if (_open && !_escapeLayerRegistered)
        {
            _selfRef ??= DotNetObjectReference.Create(this);
            try
            {
                await Overlay.PushPopupLayerAsync(_panelId, _selfRef, nameof(CloseFromEscape));
                _escapeLayerRegistered = true;
            }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        else if (!_open && _escapeLayerRegistered)
        {
            try { await Overlay.RemovePopupLayerAsync(_panelId); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            _escapeLayerRegistered = false;
        }

        // Outside dismissal is a document-level pointerdown outside this menu, not a full-screen
        // backdrop: a fixed backdrop is confined to the nearest containing block, so a menu inside a
        // FlareLazy demo, a container query box or a transformed ancestor stopped closing on clicks
        // outside that box. A menu that belongs to a menu bar keeps its dismissal with the bar, which
        // coordinates which menu is open.
        var hasOwnDismissal = _open && MenuBarContext is null;
        if (hasOwnDismissal && !_dismissRegistered)
        {
            _selfRef ??= DotNetObjectReference.Create(this);
            try
            {
                await Overlay.RegisterDismissAsync(_panelId + "-dismiss", _rootEl, _selfRef, nameof(CloseFromDismiss));
                _dismissRegistered = true;
                StateHasChanged();
            }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        else if (!hasOwnDismissal && _dismissRegistered)
        {
            try { await Overlay.RemoveDismissAsync(_panelId + "-dismiss"); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            _dismissRegistered = false;
        }
    }

    /// <summary>Closes the menu when the overlay layer receives Escape.</summary>
    [JSInvokable]
    public Task CloseFromEscape() => InvokeAsync(CloseAsync);

    /// <summary>Closes the menu when a pointer-down lands outside it or focus leaves it.</summary>
    [JSInvokable]
    public Task CloseFromDismiss() => InvokeAsync(() => CloseCoreAsync(restoreFocusIfUnclaimed: true));

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        _disposing = true;
        // A menu removed while it is the bar's open one must give that state up: the bar would otherwise
        // keep a backdrop pointing at a component that no longer exists.
        MenuBarContext?.NotifyClosed(this);
        // A point-opened menu that goes away still holds the element it was going to restore; drop it
        // without moving the focus, which belongs to whatever is replacing this menu.
        if (_rememberedFocus)
        {
            try { await Overlay.ForgetRememberedFocusAsync(_panelId); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        if (_escapeLayerRegistered)
        {
            try { await Overlay.RemovePopupLayerAsync(_panelId); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        if (_dismissRegistered)
        {
            try { await Overlay.RemoveDismissAsync(_panelId + "-dismiss"); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
        _selfRef?.Dispose();
        await _layer.ReleaseAsync(Overlay);
        await base.DisposeAsync();
    }

    private string? _contextClass => _openedAtPoint || Activation == MenuActivation.RightClick
        ? Css.Classes.Menu.PanelContext : null;

    // The anchor class now carries only the corner the open animation expands FROM; where the panel
    // actually lands is the placement engine's answer, and it can differ (a menu near the bottom of the
    // window flips above the button whatever the parameter says).
    private string _anchorClass => _cursorX is not null ? Css.Classes.Menu.AtCursor : Anchor switch
    {
        MenuAnchor.BottomEnd   => Css.Classes.Menu.BottomRight,
        MenuAnchor.TopStart    => Css.Classes.Menu.TopLeft,
        MenuAnchor.TopEnd      => Css.Classes.Menu.TopRight,
        MenuAnchor.BottomStart => Css.Classes.Menu.BottomLeft,
        _                      => Css.Classes.Menu.BottomLeft,
    };

    private string _placement => Anchor switch
    {
        MenuAnchor.BottomEnd   => PanelPlacement.BottomEnd,
        MenuAnchor.TopStart    => PanelPlacement.TopStart,
        MenuAnchor.TopEnd      => PanelPlacement.TopEnd,
        _                      => PanelPlacement.BottomStart,
    };

    private string _scrollClass => string.IsNullOrEmpty(MaxHeight) ? string.Empty : Css.Classes.Menu.PanelScroll;
    // Only the MaxHeight cap rides on an inline style; sanitize the caller-supplied length before
    // injecting it. The cursor coordinates used to be written here too and are now handed to the
    // placement engine as an anchor rectangle - one owner for top/left, or the two overwrite each other.
    private string? _panelStyle
    {
        get
        {
            if (string.IsNullOrEmpty(MaxHeight)) return null;
            var safe = Flare.Components.Security.CssValidator.StripDangerous(MaxHeight);
            return string.IsNullOrEmpty(safe) ? null : $"max-height:{safe}";
        }
    }

    // Left-click activation only toggles when Activation is LeftClick; RightClick uses oncontextmenu.
    private async Task HandleActivatorClick(MouseEventArgs e)
    {
        if (Activation != MenuActivation.LeftClick) return;
        // The pointer already switched to this menu on the way in; the click confirms that switch
        // instead of toggling the menu shut and making the user click a third time.
        if (_open && _openedByHover)
        {
            _openedByHover = false;
            return;
        }
        await Toggle(e);
    }

    // Only a left-click menu inside a coordinating bar can switch on hover. Every other menu leaves the
    // handler out of the render tree entirely, so an ordinary hover never travels to the server.
    private IReadOnlyDictionary<string, object>? ActivatorHoverAttributes =>
        MenuBarContext is not null && Activation == MenuActivation.LeftClick
            ? new Dictionary<string, object>
            {
                ["onmouseenter"] = EventCallback.Factory.Create<MouseEventArgs>(this, HandleActivatorMouseEnter),
            }
            : null;

    // A real menu bar opens another top-level menu as soon as the pointer reaches its title while one
    // is already open; with nothing open, hovering a title does nothing and the user clicks it.
    private async Task HandleActivatorMouseEnter()
    {
        if (Activation != MenuActivation.LeftClick) return;
        if (_open || MenuBarContext is not { HasOpenMenu: true } bar) return;
        _openedByHover = true;
        _openedByKeyboard = false;
        _openedAtPoint = false;
        _cursorX = null;
        _cursorY = null;
        _open = true;
        await bar.NotifyOpenedAsync(this);
        await OnToggle.InvokeAsync(true);
    }

    private async Task HandleActivatorContextMenu(MouseEventArgs e)
    {
        if (Activation != MenuActivation.RightClick) return;
        if (_open) { await CloseAsync(); return; }
        await OpenAt(e);
    }

    /// <summary>Opens the menu when closed, or closes it when open, and raises <see cref="OnToggle"/>.</summary>
    private async Task Toggle(MouseEventArgs e)
    {
        if (_open) { await CloseAsync(); return; }
        await OpenAt(e);
    }

    // Open the panel, capturing the pointer position when PositionAtCursor so it pins to the cursor.
    private async Task OpenAt(MouseEventArgs e)
    {
        if (PositionAtCursor)
        {
            _cursorX = e.ClientX;
            _cursorY = e.ClientY;
        }
        // Enter/Space on the activator raises a click with no click count; a real press reports at least one.
        _openedByKeyboard = e.Detail == 0;
        _openedByHover = false;
        _openedAtPoint = false;
        _open = true;
        if (MenuBarContext is { } bar) await bar.NotifyOpenedAsync(this);
        await OnToggle.InvokeAsync(true);
        StateHasChanged();
    }

    /// <summary>Registers a child <see cref="FlareMenuItem"/> for keyboard navigation. Called by items on init.</summary>
    /// <param name="item">The menu item to track.</param>
    internal void RegisterItem(IMenuEntry item)
    {
        if (!_items.Contains(item))
            _items.Add(item);
    }

    /// <summary>Removes a disposed item and moves the keyboard focus to the nearest survivor.</summary>
    /// <param name="item">The item that left the tree.</param>
    internal void UnregisterItem(IMenuEntry item)
    {
        var index = _items.IndexOf(item);
        if (index < 0) return;
        _items.RemoveAt(index);
        if (!ReferenceEquals(_focusedItem, item)) return;
        _focusedItem = _items.Skip(index).FirstOrDefault(i => !i.Disabled)
            ?? _items.Take(index).LastOrDefault(i => !i.Disabled);
        if (!_disposing) StateHasChanged();
    }

    /// <summary>Handles keyboard navigation inside the open panel (Escape closes; Arrow/Home/End move focus; Tab cycles).</summary>
    /// <param name="e">The keyboard event arguments.</param>
    private async Task HandleMenuKeyDown(KeyboardEventArgs e)
    {
        if (!_open) return;

        if (e.Key == "Escape") { await CloseAsync(); return; }

        // Free content answers its own arrows, Tab, Enter and Space; the roving highlight below is for
        // menu items, which are not focusable and would be unreachable without it.
        if (FreeContent) return;

        // Tab releases the keyboard instead of cycling the highlight. CloseAsync returns focus to the
        // activator, so the next Tab continues in the page rather than in the menu.
        if (e.Key == "Tab")
        {
            await CloseAsync();
            return;
        }

        var enabled = _items.Where(i => !i.Disabled).ToList();
        if (enabled.Count == 0) return;

        if (e.Key is "Enter" or " " or "Spacebar")
        {
            // Repeat would run the action again while the key is held; a menu item activates once.
            if (e.Repeat || _focusedItem is null) return;
            await _focusedItem.ActivateAsync();
            return;
        }

        // A submenu trigger opens in the direction its placement asks for, which is a physical
        // direction: End is right in LTR and left in RTL.
        if (e.Key is "ArrowRight" or "ArrowLeft" && _focusedItem is FlareSubMenu submenu)
        {
            var opensRight = (submenu.Placement == SubmenuPlacement.End) ^ (Theme?.IsRtl == true);
            if (e.Key == (opensRight ? "ArrowRight" : "ArrowLeft"))
                await submenu.OpenSubmenuAsync();
            else if (submenu.IsSubmenuOpen)
                await submenu.CloseSubmenuAsync();
            return;
        }

        var currentIdx = _focusedItem is not null ? enabled.IndexOf(_focusedItem) : -1;

        if (e.Key == "ArrowDown")
            _focusedItem = enabled[(currentIdx + 1) % enabled.Count];
        else if (e.Key == "ArrowUp")
            _focusedItem = currentIdx < 0 ? enabled[^1] : enabled[((currentIdx - 1) + enabled.Count) % enabled.Count];
        else if (e.Key == "Home")
            _focusedItem = enabled[0];
        else if (e.Key == "End")
            _focusedItem = enabled[^1];
        else
            return;

        // A long menu scrolls inside MaxHeight; the active item has to be brought into view or the
        // keyboard user moves an invisible highlight.
        if (_focusedItem is not null)
        {
            try { await Overlay.ScrollIntoViewAsync(_focusedItem.ItemId); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
        }
    }
}
