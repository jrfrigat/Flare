using Flare.Components.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace Flare.Components;

/// <summary>A tab set: a bar of <see cref="FlareTab"/> headers and their panels.</summary>
public partial class FlareTabs : FlareContainerBase
{
    [CascadingParameter] private FlareLocalizationState? Localization { get; set; }
    private Microsoft.Extensions.Localization.IStringLocalizer<FlareStrings> CoreText =>
        (Localization?.Context ?? FlareLocalizationState.Ambient).GetLocalizer<FlareStrings>();
    /// <summary>FlareTab panels rendered inside the tab container.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
    /// <summary>Custom content rendered at the start (left/top) of the tab header, before the tabs - e.g. a title or action buttons.</summary>
    [Parameter] public RenderFragment? HeaderStart { get; set; }
    /// <summary>Custom content rendered at the end (right/bottom) of the tab header, after the tabs - e.g. action buttons. The tab bar grows to push this to the far edge.</summary>
    [Parameter] public RenderFragment? HeaderEnd { get; set; }
    /// <summary>Custom content rendered inside the scrolling tab strip immediately after the tab run, e.g. an add-view button. It stays beside the tabs and remains in the strip when they overflow, rather than moving to the far edge like <see cref="HeaderEnd"/>.</summary>
    [Parameter] public RenderFragment? BarTrailing { get; set; }
    /// <summary>Type scale applied to the tab labels. Null (default) keeps the theme's label scale.</summary>
    [Parameter] public TypographyScale? Typo { get; set; }
    /// <summary>Side the tab bar is placed on (Top/Bottom/Left/Right). Left/Right render a vertical bar. Default Top.</summary>
    [Parameter] public TabsPlacement Placement { get; set; } = TabsPlacement.Top;
    /// <summary>Rotation applied to each tab label (0/90/180/270 degrees). Default none.</summary>
    [Parameter] public TabLabelRotation LabelRotation { get; set; } = TabLabelRotation.None;
    /// <summary>Visual variant of the tab bar (theme-independent). Default keeps the active theme's style.</summary>
    [Parameter] public TabsVariant Variant { get; set; } = TabsVariant.Default;
    /// <summary>Callback fired with the label of a closed tab.</summary>
    [Parameter] public EventCallback<string> OnTabClose { get; set; }
    /// <summary>Zero-based index of the active tab. Supports two-way binding (<c>@bind-ActiveIndex</c>).
    /// In <see cref="BarOnly"/> mode a negative value leaves no tab selected, which lets a host represent
    /// a collapsed rail without a current item.</summary>
    [Parameter] public int ActiveIndex { get; set; }
    /// <summary>Fired with the new active-tab index whenever the selection changes.</summary>
    [Parameter] public EventCallback<int> ActiveIndexChanged { get; set; }

    /// <summary>
    /// Stable key (see <see cref="FlareTab.Key"/>) of the tab to activate, for a selection that survives
    /// reordering and tab insertion. Supports two-way binding (<c>@bind-ActiveKey</c>); when the parent
    /// changes it, that tab is selected even if <see cref="ActiveIndex"/> did not move. A key that matches
    /// no tab keeps the current selection. When both bindings are present, the parameter the parent
    /// changed last wins; the component reports both on every selection it makes itself.
    /// </summary>
    [Parameter] public string? ActiveKey { get; set; }

    /// <summary>Fired with the active tab's key when the selection changes.</summary>
    [Parameter] public EventCallback<string?> ActiveKeyChanged { get; set; }
    /// <summary>
    /// Invoked before a tab is activated or closed. Set <see cref="TabInteractionEventArgs.Cancel"/>
    /// in the handler to veto the interaction (e.g. block switching away from a tab with unsaved
    /// changes). Async handlers are awaited before the interaction proceeds.
    /// </summary>
    [Parameter] public EventCallback<TabInteractionEventArgs> OnPreviewInteraction { get; set; }
    /// <summary>
    /// When true, only the active tab's panel content is rendered: switching tabs unmounts the
    /// previous panel and mounts the new one. Keeps heavy tab content (large forms, token editors,
    /// data grids) out of the DOM and the component tree until its tab is opened. Default false
    /// renders every panel up front (inactive ones hidden with CSS), which preserves transient
    /// panel state across switches at the cost of building all panels at once.
    /// </summary>
    [Parameter] public bool Lazy { get; set; }

    /// <summary>Enables reordering tabs through the shared Flare drag model and pressing
    /// Alt+ArrowLeft/Right while a tab is focused. The active tab stays selected and keyboard focus
    /// follows the moved tab.</summary>
    [Parameter] public bool Reorderable { get; set; }

    /// <summary>Controlled order of tab keys (see <see cref="FlareTab.Key"/>). Unlisted tabs follow in
    /// declaration order. Null keeps the order inside the component.</summary>
    [Parameter] public IReadOnlyList<string>? TabOrder { get; set; }

    /// <summary>Invoked with the new key order after a drag or an Alt+Arrow reorder.</summary>
    [Parameter] public EventCallback<IReadOnlyList<string>> TabOrderChanged { get; set; }

    /// <summary>How the bar handles tabs that do not fit its width. Default <see cref="TabsOverflow.Scroll"/>
    /// keeps the scrolling bar with its arrows; <see cref="TabsOverflow.Fold"/> folds them into a trailing
    /// overflow menu; <see cref="TabsOverflow.Fit"/> shares the width and compacts narrow tabs.</summary>
    [Parameter] public TabsOverflow Overflow { get; set; } = TabsOverflow.Scroll;

    /// <summary>
    /// Renders the tab bar only, without the panel container: <see cref="FlareTab"/> children act as
    /// tab descriptors (label, icon, badge, tooltip, key, closeable) and the host renders the selected
    /// content itself, following <see cref="ActiveIndexChanged"/> or <see cref="ActiveKeyChanged"/>.
    /// A negative <see cref="ActiveIndex"/> leaves no tab selected in this mode. No tabpanel is emitted,
    /// so the tabs carry no <c>aria-controls</c>. Default false renders every tab's panel as usual.
    /// </summary>
    [Parameter] public bool BarOnly { get; set; }

    /// <summary>Accessible label of the overflow button. Null uses the built-in localized label.</summary>
    [Parameter] public string? OverflowLabel { get; set; }

    /// <summary>Optional CSS max-height for the folded-tabs overflow menu; a longer list scrolls
    /// instead of overflowing the viewport.</summary>
    [Parameter] public string? OverflowMenuMaxHeight { get; set; }

    /// <inheritdoc />
    protected override string ComponentCssClass => Css.Classes.Tabs.Root;

    private readonly List<FlareTab> _tabs = [];
    private FlareTab? _active;
    private int _currentIndex = -1;
    private IReadOnlyList<string>? _internalOrder;
    private IReadOnlyList<string>? _appliedTabOrder;
    // Last ActiveIndex value seen from the parent; lets OnParametersSet tell a parent-driven change
    // apart from the user's own clicks (which advance _currentIndex but not ActiveIndex).
    private int _lastBoundIndex;
    // Last ActiveKey seen from the parent, and the last key reported to it. The pair does for the
    // key binding what _lastBoundIndex/_lastReportedIndex do for the index binding.
    private string? _lastBoundKey;
    private string? _lastReportedKey;
    private FlareTabsContext? _context;

    private readonly Dictionary<FlareTab, ElementReference> _tabElements = new();
    private FlareTab? _focusPending;
    private FlareTab? _closingTab;
    private bool _focusBarPending;
    private int _lastReportedIndex = -2;

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        _headerRefreshPending = false;
        if (firstRender)
        {
            _dotNetRef = DotNetObjectReference.Create(this);
            await RegisterKeyboardAsync();
        }
        else if (_retryKeyboardPending)
        {
            _retryKeyboardPending = false;
            await RegisterKeyboardAsync();
        }
        else if (_jsKeyboardRegistered && _keyboardBar.Id != _barRef.Id)
        {
            // Toggling Reorderable wraps the bar in a drag context, which replaces the element the
            // keyboard listener was attached to; move the registration to the new bar.
            _jsKeyboardRegistered = false;
            try { await Ui.RemoveTabKeyboardAsync(_keyboardBar); }
            catch (InvalidOperationException) { }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            await RegisterKeyboardAsync();
        }
        // Re-applied after EVERY render: the fold is written into an attribute on tab items and on the
        // overflow control, and a render can replace the element it was written on. It also has to run
        // before a pending focus move so a tab revealed by the window shift is focusable.
        await SyncTabsFoldAsync();
        await SyncTabsFitAsync();
        if (_focusPending is { } target)
        {
            _focusPending = null;
            if (_tabElements.TryGetValue(target, out var element))
            {
                await element.FocusAsync(preventScroll: true);
                // The reveal is an enhancement of the module that owns the keyboard. When that module
                // failed to load, calling it throws and the circuit dies - which is what made the
                // C# fallback look like it lost the second key.
                if (_jsKeyboardRegistered)
                {
                    try { await Ui.RevealFocusedTabAsync(_barRef); }
                    catch (InvalidOperationException) { }
                    catch (JSDisconnectedException) { }
                    catch (JSException) { }
                }
            }
        }
        else if (_focusBarPending)
        {
            _focusBarPending = false;
            await _barRef.FocusAsync(preventScroll: true);
        }
        if (ActiveIndexChanged.HasDelegate && _currentIndex != ActiveIndex && _lastReportedIndex != _currentIndex)
        {
            _lastReportedIndex = _currentIndex;
            await ActiveIndexChanged.InvokeAsync(_currentIndex);
        }
        // The key binding reports independently of the index one: a tab whose key is stable across a
        // reorder can change index without changing the selected tab, and vice versa. Gated on the
        // key parameter so a host that never uses the key binding gets no unsolicited first event.
        if (ActiveKeyChanged.HasDelegate && ActiveKey is not null && _active is { } active
            && _lastReportedKey != active.EffectiveKey)
        {
            _lastReportedKey = active.EffectiveKey;
            await ActiveKeyChanged.InvokeAsync(active.EffectiveKey);
        }
    }

    /// <inheritdoc />
    public override async ValueTask DisposeAsync()
    {
        if (_tabsFoldRegistered)
        {
            try { await Ui.RemoveTabsCollapseAsync(_rootRef); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
        }
        if (_tabsFitRegistered)
        {
            try { await Ui.RemoveTabsFitAsync(_rootRef); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
        }
        try { await Ui.RemoveTabKeyboardAsync(_barRef); }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
        _dotNetRef?.Dispose();
        await base.DisposeAsync();
    }

    /// <inheritdoc />
    protected override void OnInitialized()
    {
        base.OnInitialized();
        RebuildContext();
    }

    // React only when the PARENT changes a binding (two-way binding / programmatic), tracked via
    // _lastBoundIndex and _lastBoundKey. Comparing against _currentIndex instead would snap the
    // selection back to ActiveIndex on ANY unrelated parent re-render after the user clicked a
    // different tab.
    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        _rootStyle = BuildRootStyle();
        ApplyExternalOrder();
        if (ActiveKey is not null && !string.Equals(ActiveKey, _lastBoundKey, StringComparison.Ordinal))
        {
            // The key binding moved: apply it, and remember the index value it was applied with so a
            // stale ActiveIndex does not pull the selection back on the next render.
            _lastBoundKey = ActiveKey;
            if (!SetActiveByKey(ActiveKey))
                SetActiveByIndexIfNeeded();
            _lastBoundIndex = ActiveIndex;
        }
        else
        {
            if (ActiveKey is null) _lastBoundKey = null;
            if (ActiveIndex != _lastBoundIndex || _active is null || _active.Disabled)
            {
                _lastBoundIndex = ActiveIndex;
                SetActiveByIndex();
            }
        }
        if (_context?.ActiveTab != _active || _context?.Lazy != Lazy || _context?.BarOnly != BarOnly)
            RebuildContext();
    }

    private void RebuildContext()
    {
        _context = new FlareTabsContext(
            _active,
            tab => _ = InvokeAsync(() => SelectTab(tab)),
            RegisterTab,
            UnregisterTab,
            Lazy,
            OnHeaderChanged,
            BarOnly);
    }

    // A tab's header change re-renders the bar, and that render hands the tabs their parameters again.
    // A label that differs on every evaluation (a clock, a random id) would then ping-pong forever, so
    // the bar catches up at most once per render batch; the flag clears after the batch lands.
    private bool _headerRefreshPending;

    private void OnHeaderChanged()
    {
        ApplyExternalOrder();
        ApplyOrder();
        if (_active is not null) _currentIndex = _tabs.IndexOf(_active);
        if (_active?.Disabled == true || (_active is null && _tabs.Any(t => !t.Disabled)))
        {
            if (ActiveKey is null || !SetActiveByKey(ActiveKey)) SetActiveByIndex();
            RebuildContext();
        }
        if (_headerRefreshPending) return;
        _headerRefreshPending = true;
        StateHasChanged();
    }

    private void RegisterTab(FlareTab tab)
    {
        if (_tabs.Contains(tab)) return;
        _tabs.Add(tab);
        ApplyOrder();
        // Honor the bound key or index as tabs arrive: the registered tab may be the target that was
        // not reachable before, and a controlled key that named nothing now resolves.
        if (ActiveKey is not null && string.Equals(tab.EffectiveKey, ActiveKey, StringComparison.Ordinal)
            && !tab.Disabled)
        {
            SetActiveByKey(ActiveKey);
        }
        else if (_active is null || _active.Disabled || (ActiveKey is null && _tabs.IndexOf(tab) == ActiveIndex))
        {
            if (ActiveKey is null || !SetActiveByKey(ActiveKey)) SetActiveByIndex();
        }
        RebuildContext();
        StateHasChanged();
    }

    private void UnregisterTab(FlareTab tab)
    {
        _tabElements.Remove(tab);
        var oldIndex = _tabs.IndexOf(tab);
        var wasActive = _active == tab;
        _tabs.Remove(tab);
        ApplyOrder();
        if (_active == tab)
        {
            _active = null;
            if (ActiveKey is null || !SetActiveByKey(ActiveKey)) SetActiveByIndex();
        }
        else
        {
            _currentIndex = _active is null ? -1 : _tabs.IndexOf(_active);
        }
        RebuildContext();
        if (_closingTab == tab)
        {
            _closingTab = null;
            var next = _tabs.Skip(Math.Max(0, oldIndex)).FirstOrDefault(t => !t.Disabled)
                ?? _tabs.Take(Math.Max(0, oldIndex)).LastOrDefault(t => !t.Disabled);
            if (!(BarOnly && ActiveIndex < 0) && (wasActive || _active is null || _active.Disabled || !_tabs.Contains(_active)))
                _active = next;
            if (_active is { Disabled: false }) _focusPending = _active;
            else _focusBarPending = true;
            _currentIndex = _active is null ? -1 : _tabs.IndexOf(_active);
            RebuildContext();
        }
        StateHasChanged();
    }

    // Selects the tab at the bound ActiveIndex. A bar-only set accepts a negative value as no selection;
    // the regular panel mode keeps clamping out-of-range values to the first enabled tab.
    private void SetActiveByIndex()
    {
        if (_tabs.Count == 0 || (BarOnly && ActiveIndex < 0))
        {
            _active = null;
            _currentIndex = -1;
            return;
        }
        var idx = ActiveIndex >= 0 && ActiveIndex < _tabs.Count ? ActiveIndex : 0;
        _active = _tabs.Skip(idx).FirstOrDefault(t => !t.Disabled)
            ?? _tabs.Take(idx).FirstOrDefault(t => !t.Disabled);
        _currentIndex = _active is null ? -1 : _tabs.IndexOf(_active);
    }

    // Falls back to the index binding only when the key binding names nothing available right now.
    private void SetActiveByIndexIfNeeded()
    {
        if (_active is null || _active.Disabled) SetActiveByIndex();
    }

    // Selects the enabled tab whose effective key matches. A stale or not-yet-registered key reports
    // false and leaves the current selection alone; the tab may register later and claim the key then.
    private bool SetActiveByKey(string key)
    {
        var tab = _tabs.FirstOrDefault(t => !t.Disabled &&
            string.Equals(t.EffectiveKey, key, StringComparison.Ordinal));
        if (tab is null) return false;
        _active = tab;
        _currentIndex = _tabs.IndexOf(tab);
        return true;
    }

    // Single funnel for selection: runs the preview guard, updates state, and notifies the binding.
    private async Task SelectTab(FlareTab tab)
    {
        if (tab.Disabled || tab == _active) return;
        var index = _tabs.IndexOf(tab);
        if (index < 0) return;
        if (!await AllowInteraction(index, tab.Label, TabInteractionType.Activate)) return;

        _active = tab;
        _currentIndex = index;
        RebuildContext();
        _lastReportedIndex = index;
        if (ActiveIndexChanged.HasDelegate) await ActiveIndexChanged.InvokeAsync(index);
        _lastReportedKey = tab.EffectiveKey;
        if (ActiveKeyChanged.HasDelegate) await ActiveKeyChanged.InvokeAsync(_lastReportedKey);
        StateHasChanged();
    }

    private async Task OnTabClick(FlareTab tab)
    {
        if (tab.OnClick.HasDelegate) await tab.OnClick.InvokeAsync();
        await SelectTab(tab);
    }

    private async Task CloseTab(FlareTab tab)
    {
        if (tab.Disabled) return;
        var index = _tabs.IndexOf(tab);
        if (index < 0) return;
        if (!await AllowInteraction(index, tab.Label, TabInteractionType.Close)) return;
        _closingTab = tab;
        await OnTabClose.InvokeAsync(tab.Label);
    }

    private async Task<bool> AllowInteraction(int index, string label, TabInteractionType type)
    {
        if (!OnPreviewInteraction.HasDelegate) return true;
        var args = new TabInteractionEventArgs { PanelIndex = index, Label = label, InteractionType = type };
        await OnPreviewInteraction.InvokeAsync(args);
        return !args.Cancel;
    }

    private void ApplyExternalOrder()
    {
        if (TabOrder is null)
        {
            _appliedTabOrder = null;
            return;
        }
        if (_appliedTabOrder is not null && TabOrder.SequenceEqual(_appliedTabOrder)) return;
        _appliedTabOrder = TabOrder.ToArray();
        ApplyOrder();
    }

    private void ApplyOrder()
    {
        var order = TabOrder ?? _internalOrder;
        if (order is null || order.Count == 0) return;
        var ordered = TabOrdering.Apply(_tabs, order, tab => tab.EffectiveKey).ToList();
        if (ordered.Count == _tabs.Count && ordered.SequenceEqual(_tabs)) return;
        _tabs.Clear();
        _tabs.AddRange(ordered);
        if (_active is not null) _currentIndex = _tabs.IndexOf(_active);
    }

    private static string? DragItemClass(FlareTab tab) =>
        tab.Disabled ? $"{Css.Classes.Drag.Item} {Css.Classes.Drag.ItemDisabled}" : Css.Classes.Drag.Item;

    private bool TryResolveDragTab(string id, out FlareTab tab)
    {
        for (var i = 0; i < _tabs.Count; i++)
        {
            if (!string.Equals(_tabs[i].EffectiveKey, id, StringComparison.Ordinal)) continue;
            tab = _tabs[i];
            return true;
        }
        tab = null!;
        return false;
    }

    private Task OnTabDropAsync(FlareDropEventArgs<FlareTab> args) =>
        Reorderable ? MoveTabAsync(args.Payload, args.Index) : Task.CompletedTask;

    private async Task MoveTabAsync(FlareTab tab, int destination)
    {
        if (!Reorderable) return;
        var order = TabOrdering.Move(_tabs, tab, destination, item => item.EffectiveKey);
        if (order is null) return;
        if (TabOrder is null)
        {
            _internalOrder = order;
            ApplyOrder();
        }
        _focusPending = tab;
        if (_active is not null) _currentIndex = _tabs.IndexOf(_active);
        if (TabOrderChanged.HasDelegate) await TabOrderChanged.InvokeAsync(order);
        StateHasChanged();
    }

    /// <summary>Moves the active tab one position for an orientation-aware Alt+Arrow.</summary>
    /// <param name="key">The pressed arrow key.</param>
    /// <param name="rtl">Whether the tab bar resolves to right-to-left in the browser.</param>
    [JSInvokable]
    public async Task OnTabReorder(string key, bool rtl)
    {
        if (!Reorderable || key is not ("ArrowLeft" or "ArrowRight") || _active is not { } tab) return;
        var index = _tabs.IndexOf(tab);
        if (index < 0) return;
        var step = (key == "ArrowRight") != rtl ? 1 : -1;
        await MoveTabAsync(tab, index + step);
    }
}
