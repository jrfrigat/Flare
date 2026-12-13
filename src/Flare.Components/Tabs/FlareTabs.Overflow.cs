using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Flare.Components;

public partial class FlareTabs
{
    // Fold state: the visible window reported by the measurer (first visible index and count).
    // Until it answers, every tab counts as visible so nothing is folded and no menu promises a fold.
    private ElementReference _rootRef;
    private FlareMenu? _overflowMenu;
    private bool _tabsFoldRegistered;
    private bool _tabsFitRegistered;
    private int _overflowStart;
    private int _overflowVisible = int.MaxValue;
    private int _foldSignature;
    private bool _foldSignatureSeen;
    private string _overflowLabel => OverflowLabel ?? CoreText["Aria_MoreActions"];
    private int _hiddenCount => _overflowVisible >= _tabs.Count ? 0 : Math.Max(0, _tabs.Count - _overflowVisible);

    private bool IsFolded(int index) => _hiddenCount > 0
        && (index < _overflowStart || index >= _overflowStart + _overflowVisible);

    // Registers the fold measurer on first use and re-runs it once per render while Fold is on.
    private async Task SyncTabsFoldAsync()
    {
        if (Overflow != TabsOverflow.Fold)
        {
            if (!_tabsFoldRegistered) return;
            _tabsFoldRegistered = false;
            _foldSignatureSeen = false;
            try { await Ui.RemoveTabsCollapseAsync(_rootRef); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
            return;
        }

        try
        {
            if (!_tabsFoldRegistered)
            {
                await Ui.RegisterTabsCollapseAsync(_rootRef, _dotNetRef!);
                _tabsFoldRegistered = true;
                _foldSignatureSeen = false;
            }
            // The fold window depends on the active tab, the tab set and their order. A render that
            // changes none of them does not need another measurement; the JS observer covers size
            // and DOM changes.
            var signature = TabsFoldSignature();
            if (_foldSignatureSeen && signature == _foldSignature) return;
            _foldSignature = signature;
            _foldSignatureSeen = true;
            await Ui.ApplyTabsOverflowAsync(_rootRef, _dotNetRef!, _currentIndex);
        }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
    }

    private int TabsFoldSignature()
    {
        var hash = new HashCode();
        hash.Add(_currentIndex);
        hash.Add(_tabs.Count);
        foreach (var tab in _tabs)
        {
            hash.Add(tab);
            // A label, badge or icon change can change a tab's width without replacing its element;
            // the fold window has to be measured again for it.
            hash.Add(tab.Label);
            hash.Add(tab.Badge);
            hash.Add(tab.BadgeDot);
            hash.Add(tab.Disabled);
            hash.Add(tab.Closeable);
            hash.Add(tab.Tooltip);
            hash.Add(tab.LeadingIcon);
            hash.Add(tab.ChildContent);
        }
        if (_internalOrder is { } order)
            foreach (var key in order) hash.Add(key);
        return hash.ToHashCode();
    }

    // The Fit measurer needs no .NET callback: the shared module writes the compact data attribute and
    // a mutation observer in the module keeps it right across renders, so it is registered once per
    // fit session and removed when the mode changes or the component goes away.
    private async Task SyncTabsFitAsync()
    {
        if (Overflow != TabsOverflow.Fit)
        {
            if (!_tabsFitRegistered) return;
            _tabsFitRegistered = false;
            try { await Ui.RemoveTabsFitAsync(_rootRef); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
            return;
        }
        if (_tabsFitRegistered) return;

        try
        {
            await Ui.RegisterTabsFitAsync(_rootRef);
            _tabsFitRegistered = true;
        }
        catch (JSDisconnectedException) { }
        catch (JSException) { }
        catch (InvalidOperationException) { }
    }

    /// <summary>Receives the visible window of a folding tab bar: the first visible index and how
    /// many tabs fit. Tabs outside the window are folded into the overflow menu.</summary>
    /// <param name="start">Zero-based index of the first visible tab.</param>
    /// <param name="visible">How many tabs fit in the bar.</param>
    [JSInvokable]
    public async Task OnTabsOverflowChanged(int start, int visible)
    {
        if (start == _overflowStart && visible == _overflowVisible) return;
        var wasOverflowing = _hiddenCount > 0;
        _overflowStart = start;
        _overflowVisible = visible;
        // Room came back while the panel was open: it now lists nothing, and the control it hangs from
        // is display:none. Leaving it open would park an empty floating panel under a hidden button.
        if (wasOverflowing && _hiddenCount == 0 && _overflowMenu is not null)
        {
            try { await _overflowMenu.CloseAsync(); }
            catch (JSDisconnectedException) { }
            catch (JSException) { }
            catch (InvalidOperationException) { }
        }
        StateHasChanged();
    }

    private async Task SelectFromOverflowAsync(FlareTab tab)
    {
        if (_overflowMenu is not null) await _overflowMenu.CloseAsync();
        await OnTabClick(tab);
    }
}
