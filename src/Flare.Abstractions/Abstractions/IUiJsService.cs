using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components.Services;

/// <summary>
/// Typed JS-interop for miscellaneous UI utilities backed by <c>flare-ui.js</c>: a scroll-to-top
/// button, tab-bar overflow scrolling, global keyboard shortcuts and the EyeDropper API. Wraps the
/// module so components inject a service instead of importing it and calling string identifiers
/// themselves. Responsive breakpoint / viewport detection lives in <see cref="IBrowserViewportService"/>.
/// </summary>
public interface IUiJsService : IAsyncDisposable
{
    /// <summary>Handles tab-strip navigation keys without suppressing ordinary button or Tab behavior.</summary>
    /// <param name="bar">The tablist whose orientation and computed direction determine the handled keys.</param>
    /// <param name="dotNetRef">Receives OnTabNavigation(string key, bool rtl) after native scrolling is prevented.</param>
    ValueTask RegisterTabKeyboardAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference bar, DotNetObjectReference<T> dotNetRef) where T : class => ValueTask.CompletedTask;

    /// <summary>Removes the keyboard listener from a tablist.</summary>
    /// <param name="bar">The registered tablist.</param>
    ValueTask RemoveTabKeyboardAsync(ElementReference bar) => ValueTask.CompletedTask;

    /// <summary>Reveals the keyboard-focused tab by scrolling only its tablist, preserving the page position.</summary>
    /// <param name="bar">The focused tab's owning tablist.</param>
    ValueTask RevealFocusedTabAsync(ElementReference bar) => ValueTask.CompletedTask;

    /// <summary>Observes a tab bar and reports overflow state via <c>OnTabScrollState</c>.</summary>
    /// <param name="bar">The scrollable tab-bar element.</param>
    /// <param name="dotNetRef">The component reference whose <c>OnTabScrollState(bool,bool,bool)</c> is invoked.</param>
    ValueTask RegisterTabScrollerAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference bar, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>Scrolls the tab bar by ~80% of its width in <paramref name="direction"/> (-1 left, +1 right).</summary>
    ValueTask ScrollTabsAsync(ElementReference bar, int direction);

    /// <summary>Reveals the active route link within its own scrollable bar without moving the page.</summary>
    /// <param name="bar">The scrollable link-tab bar.</param>
    ValueTask RevealActiveLinkTabAsync(ElementReference bar);

    /// <summary>Removes the tab-scroller observer for <paramref name="bar"/>.</summary>
    ValueTask RemoveTabScrollerAsync(ElementReference bar);

    /// <summary>Watches a collapsible button group and folds the segments that no longer fit into its
    /// overflow menu, reporting how many were folded via <c>OnOverflowChanged</c>.</summary>
    /// <param name="root">The button-group element.</param>
    /// <param name="dotNetRef">The component reference whose <c>OnOverflowChanged(int)</c> is invoked.</param>
    ValueTask RegisterButtonGroupCollapseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference root, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>Re-runs the fold for <paramref name="root"/>. Needed after every render of the group: the
    /// decision lives in an attribute on segments the component may have just replaced.</summary>
    ValueTask ApplyButtonGroupOverflowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference root, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>Removes the collapse observer for <paramref name="root"/>.</summary>
    ValueTask RemoveButtonGroupCollapseAsync(ElementReference root);

    /// <summary>Watches a collapsible tab container and folds the tabs that no longer fit into its
    /// overflow menu, reporting the visible window via <c>OnTabsOverflowChanged(int,int)</c>.</summary>
    /// <param name="root">The tab container element.</param>
    /// <param name="dotNetRef">The component reference whose <c>OnTabsOverflowChanged(int,int)</c> is invoked.</param>
    ValueTask RegisterTabsCollapseAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference root, DotNetObjectReference<T> dotNetRef) where T : class
        => ValueTask.CompletedTask;

    /// <summary>Re-runs the fold for <paramref name="root"/> with the current active tab, so the visible
    /// window keeps the active tab on screen. Needed after every render of the tabs.</summary>
    /// <param name="root">The tab container element.</param>
    /// <param name="dotNetRef">The component reference whose <c>OnTabsOverflowChanged(int,int)</c> is invoked.</param>
    /// <param name="activeIndex">Zero-based index of the active tab, or -1 when none is active.</param>
    ValueTask ApplyTabsOverflowAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(ElementReference root, DotNetObjectReference<T> dotNetRef, int activeIndex) where T : class
        => ValueTask.CompletedTask;

    /// <summary>Removes the collapse observer for <paramref name="root"/>.</summary>
    ValueTask RemoveTabsCollapseAsync(ElementReference root) => ValueTask.CompletedTask;

    /// <summary>Watches a fitted tab bar and marks each icon tab with <c>data-flare-tab-compact</c>
    /// when its share of the bar is too narrow for text. The module owns the attribute and keeps it
    /// current across renders, so there is no callback.</summary>
    /// <param name="root">The tab container element.</param>
    ValueTask RegisterTabsFitAsync(ElementReference root) => ValueTask.CompletedTask;

    /// <summary>Removes the fit observer for <paramref name="root"/>.</summary>
    ValueTask RemoveTabsFitAsync(ElementReference root) => ValueTask.CompletedTask;

    /// <summary>Registers a global keydown listener that invokes <c>HandleKeyDown</c> with the combo string.</summary>
    /// <param name="id">Unique owner id; registering another owner does not replace this one.</param>
    /// <param name="dotNetRef">The component reference whose <c>HandleKeyDown(string)</c> is invoked.</param>
    ValueTask RegisterShortcutsAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(string id, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>Removes one owner; the document listener remains while other owners are registered.</summary>
    /// <param name="id">The id passed when registering this owner.</param>
    ValueTask RemoveShortcutsAsync(string id);

    /// <summary>Returns true when the browser supports the EyeDropper API.</summary>
    ValueTask<bool> SupportsEyeDropperAsync();

    /// <summary>Opens the system eyedropper and returns the picked color (sRGB hex), or null if cancelled.</summary>
    ValueTask<string?> OpenEyeDropperAsync();

    /// <summary>
    /// Makes the browser confirm before the tab is closed or navigated away from. The message is the
    /// caller's, but browsers have shown their own wording since 2016 and none of them will show this
    /// one - it exists for the in-app half, which CAN say what it likes.
    /// </summary>
    ValueTask SetUnloadPromptAsync(bool enabled);

    /// <summary>
    /// Keeps the browser from scrolling a virtual tree's container with the keys the tree handles itself (arrows,
    /// Home, End, Space on a row). Defaults to doing nothing, which leaves the browser's scrolling in place.
    /// </summary>
    /// <param name="root">The tree's root element (its scroll container).</param>
    ValueTask RegisterTreeKeyboardAsync(ElementReference root) => ValueTask.CompletedTask;

    /// <summary>
    /// Handles keys sent directly to a treegrid row through the same tree keyboard module. Calls
    /// <c>HandleTreeKeyAsync(index, key)</c> on the reference; controls inside a row keep their own keys.
    /// Existing adapters retain their ordinary tree keyboard behavior.
    /// </summary>
    ValueTask RegisterTreeKeyboardAsync<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] T>(
        ElementReference root, DotNetObjectReference<T> dotNetRef) where T : class
        => RegisterTreeKeyboardAsync(root);

    /// <summary>Removes the listener added by <see cref="RegisterTreeKeyboardAsync(ElementReference)"/>.</summary>
    /// <param name="root">The tree's root element.</param>
    ValueTask RemoveTreeKeyboardAsync(ElementReference root) => ValueTask.CompletedTask;

    /// <summary>
    /// Returns the longer of the element's computed animation and transition durations, in milliseconds,
    /// so a component that finishes an exit animation in C# waits for what the active theme actually
    /// plays. Returns 0 when no browser is available (prerender) or nothing is animating.
    /// </summary>
    /// <param name="element">The element whose computed timings are read.</param>
    ValueTask<double> GetAnimationDurationMsAsync(ElementReference element) => ValueTask.FromResult(0d);

    /// <summary>
    /// Focuses the element with <paramref name="elementId"/>, scrolling it into view. Used where the
    /// target is chosen from data (a validation summary row, a revealed breadcrumb) rather than from a
    /// captured <see cref="ElementReference"/>. Returns false when no such element exists.
    /// </summary>
    /// <param name="elementId">The DOM id of the element to focus.</param>
    ValueTask<bool> FocusElementAsync(string elementId) => ValueTask.FromResult(false);

    /// <summary>
    /// Keeps the browser from scrolling the page with the keys a FAB speed-dial menu handles itself
    /// (arrows, Home and End on an action). Tab, Enter, Space and Escape keep their ordinary behavior.
    /// Defaults to doing nothing, which leaves the browser's scrolling in place.
    /// </summary>
    /// <param name="list">The menu list element that holds the actions.</param>
    ValueTask RegisterFabMenuKeyboardAsync(ElementReference list) => ValueTask.CompletedTask;

    /// <summary>Removes the listener added by <see cref="RegisterFabMenuKeyboardAsync"/>.</summary>
    /// <param name="list">The menu list element.</param>
    ValueTask RemoveFabMenuKeyboardAsync(ElementReference list) => ValueTask.CompletedTask;

    /// <summary>
    /// Focuses the tree row at a flat index, scrolling a virtualized row that is not rendered yet into view first.
    /// Defaults to doing nothing.
    /// </summary>
    /// <param name="root">The tree's root element (its scroll container).</param>
    /// <param name="index">The row's index in the flattened list of visible rows.</param>
    ValueTask FocusTreeItemAsync(ElementReference root, int index) => ValueTask.CompletedTask;
}
