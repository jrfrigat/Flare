using Flare.Components.Gantt;

namespace Flare.Components;

// Resizable panes: the panels' height shares, their bounds and the separator that changes them.
public partial class FlareGantt
{
    private readonly Dictionary<string, double> _panelFractions = [];
    private Dictionary<string, double>? _panelSizesSnapshot;
    private int _panelStyleRevision;
    private bool _panelsDirty;
    private bool? _lastResizablePanels;

    // The parameter wins only when its content changed: an uncontrolled chart keeps the shares dragged in the
    // browser across parent renders that pass the same (possibly re-created) dictionary again.
    private void ApplyPanelSizes()
    {
        var sizes = PanelSizes;
        if (PanelSizesChanged.HasDelegate)
        {
            if (sizes is not null)
            {
                AdoptPanelSizes(sizes);
                _panelSizesSnapshot = null;
            }
            return;
        }
        if (sizes is null)
        {
            if (_panelSizesSnapshot is not null)
            {
                _panelSizesSnapshot = null;
                _panelFractions.Clear();
                _panelsDirty = true;
            }
            return;
        }
        if (_panelSizesSnapshot is not null && SizesEqual(sizes, _panelSizesSnapshot)) return;
        AdoptPanelSizes(sizes);
        _panelSizesSnapshot = SnapshotSizes(sizes);
    }

    private void AdoptPanelSizes(IReadOnlyDictionary<string, double> sizes)
    {
        _panelFractions.Clear();
        foreach (var pair in sizes)
        {
            if (string.IsNullOrEmpty(pair.Key)) continue;
            if (double.IsFinite(pair.Value) && pair.Value >= 0) _panelFractions[pair.Key] = pair.Value;
        }
    }

    private static Dictionary<string, double> SnapshotSizes(IReadOnlyDictionary<string, double> sizes)
    {
        var copy = new Dictionary<string, double>(sizes.Count, StringComparer.Ordinal);
        foreach (var pair in sizes) copy[pair.Key] = pair.Value;
        return copy;
    }

    private static bool SizesEqual(IReadOnlyDictionary<string, double> sizes, Dictionary<string, double> snapshot)
    {
        if (sizes.Count != snapshot.Count) return false;
        foreach (var pair in sizes)
            if (!snapshot.TryGetValue(pair.Key, out var value) || !value.Equals(pair.Value)) return false;
        return true;
    }

    // Keeps the shares to the registered panels, gives new panels their part and makes the shares sum to one.
    // Cheap by design: a chart has a handful of panels and this runs on a render or a resize event, not per row.
    private void EnsurePanelFractions()
    {
        var count = _panels.Count;
        if (count == 0)
        {
            if (_panelFractions.Count > 0) _panelFractions.Clear();
            return;
        }
        var known = 0;
        for (var i = 0; i < count; i++)
            if (_panelFractions.ContainsKey(_panels[i].SizeKey)) known++;
        if (_panelFractions.Count != known)
        {
            List<string>? stale = null;
            foreach (var key in _panelFractions.Keys)
            {
                var found = false;
                for (var i = 0; i < count; i++)
                    if (string.Equals(_panels[i].SizeKey, key, StringComparison.Ordinal)) { found = true; break; }
                if (!found) (stale ??= []).Add(key);
            }
            if (stale is not null)
                for (var i = 0; i < stale.Count; i++) _panelFractions.Remove(stale[i]);
            known = 0;
            for (var i = 0; i < count; i++)
                if (_panelFractions.ContainsKey(_panels[i].SizeKey)) known++;
        }
        var missing = count - known;
        if (missing > 0)
        {
            var sumKnown = 0d;
            foreach (var value in _panelFractions.Values)
                if (value > 0) sumKnown += value;
            if (known == 0 || sumKnown <= 0)
            {
                var share = 1d / count;
                _panelFractions.Clear();
                for (var i = 0; i < count; i++) _panelFractions[_panels[i].SizeKey] = share;
                return;
            }
            var remaining = 1d - sumKnown;
            double shareForNew;
            if (remaining > 1e-9)
            {
                shareForNew = remaining / missing;
            }
            else
            {
                var factor = (count - missing) / (count * sumKnown);
                List<string>? keys = null;
                foreach (var key in _panelFractions.Keys) (keys ??= []).Add(key);
                if (keys is not null)
                    for (var i = 0; i < keys.Count; i++) _panelFractions[keys[i]] *= factor;
                shareForNew = 1d / count;
            }
            for (var i = 0; i < count; i++)
            {
                var key = _panels[i].SizeKey;
                if (!_panelFractions.ContainsKey(key)) _panelFractions[key] = shareForNew;
            }
        }
        var total = 0d;
        foreach (var value in _panelFractions.Values) total += value;
        if (!(total > 0) || !double.IsFinite(total))
        {
            var share = 1d / count;
            _panelFractions.Clear();
            for (var i = 0; i < count; i++) _panelFractions[_panels[i].SizeKey] = share;
        }
        else if (Math.Abs(total - 1d) > 1e-9)
        {
            for (var i = 0; i < count; i++)
            {
                var key = _panels[i].SizeKey;
                if (_panelFractions.TryGetValue(key, out var value)) _panelFractions[key] = value / total;
            }
        }
    }

    // A panel separator reported a new pixel height for the previous panel; the pair keeps its combined share.
    internal async Task ResizePanelBoundaryAsync(IGanttPanel previous, IGanttPanel current, string newSize)
    {
        if (GanttFormat.ParsePx(newSize) is not { } previousPixels || previousPixels <= 0) return;
        var index = _panels.IndexOf(previous);
        if (index < 0 || index + 1 >= _panels.Count || !ReferenceEquals(_panels[index + 1], current)) return;
        EnsurePanelFractions();
        var previousKey = previous.SizeKey;
        var currentKey = current.SizeKey;
        if (!_panelFractions.TryGetValue(previousKey, out var previousShare) ||
            !_panelFractions.TryGetValue(currentKey, out var currentShare)) return;
        var combined = previousShare + currentShare;
        if (combined <= 0) return;
        var total = _browser is null ? 0d : await _browser.PanelsHeightAsync();
        _panelStyleRevision++;
        if (total > 0)
        {
            var newPrevious = Math.Clamp(previousPixels / total, 0d, combined);
            var newCurrent = combined - newPrevious;
            if (PanelSizesChanged.HasDelegate)
            {
                var proposed = new Dictionary<string, double>(_panelFractions)
                {
                    [previousKey] = newPrevious,
                    [currentKey] = newCurrent
                };
                await PanelSizesChanged.InvokeAsync(proposed);
            }
            else
            {
                _panelFractions[previousKey] = newPrevious;
                _panelFractions[currentKey] = newCurrent;
            }
        }
        StateHasChanged();
    }

    internal IGanttPanel? PreviousPanel(IGanttPanel panel)
    {
        var index = _panels.IndexOf(panel);
        return index > 0 ? _panels[index - 1] : null;
    }

    internal double PanelFractionOf(IGanttPanel panel)
    {
        EnsurePanelFractions();
        return _panelFractions.TryGetValue(panel.SizeKey, out var fraction) ? fraction : 0d;
    }

    internal int PanelStyleRevision => _panelStyleRevision;

    internal void Register(IGanttPanel panel)
    {
        for (var i = 0; i < _panels.Count; i++)
        {
            if (!string.Equals(_panels[i].SizeKey, panel.SizeKey, StringComparison.Ordinal)) continue;
            throw new InvalidOperationException(
                $"A panel with the key '{panel.SizeKey}' is already registered in this {nameof(FlareGantt)}; PanelKey must be unique among the chart's panels.");
        }
        _panels.Add(panel);
        if (ResizablePanels) _panelsDirty = true;
    }

    internal void Unregister(IGanttPanel panel)
    {
        if (!_panels.Remove(panel)) return;
        _visible.Remove(panel.Id);
        _panelFractions.Remove(panel.SizeKey);
        if (ResizablePanels) _panelsDirty = true;
    }
}
