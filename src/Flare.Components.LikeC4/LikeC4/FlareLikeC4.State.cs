using System.Globalization;
using System.Text;
using Flare.Components.LikeC4;

namespace Flare.Components;

public partial class FlareLikeC4
{
    private void EnsureLevels()
    {
        if (ZoomLevels is { Count: > 0 })
        {
            if (ReferenceEquals(ZoomLevels, _levelsInput))
            {
                return;
            }

            _levelsInput = ZoomLevels;
            _levelsCulture = null;
            _levels = LikeC4ZoomScale.Normalize(ZoomLevels);
        }
        else
        {
            if (_levelsInput is null && _levels.Count > 0 && Equals(_levelsCulture, InterfaceCulture))
            {
                return;
            }

            _levelsInput = null;
            _levelsCulture = InterfaceCulture;
            _levels = LikeC4ZoomScale.Default(Text);
        }

        BuildZoomThresholds();
    }

    private void BuildZoomThresholds()
    {
        var builder = new StringBuilder(_levels.Count * 6);
        for (var index = 0; index < _levels.Count; index++)
        {
            if (index > 0)
            {
                builder.Append(',');
            }

            builder.Append(_levels[index].MinZoom.ToString("0.###", CultureInfo.InvariantCulture));
        }

        _zoomThresholds = builder.ToString();
    }

    private void ApplyModelInput()
    {
        var modelChanged = false;
        if (Model is not null)
        {
            if (!_sourceModelActive || !ReferenceEquals(Model, _lastModelInput))
            {
                _sourceModelActive = true;
                _lastModelInput = Model;
                _model = Model;
                _parseError = null;
                modelChanged = true;
            }
        }
        else if (Source is not null)
        {
            if (_sourceModelActive || _model is null || !string.Equals(Source, _lastSource, StringComparison.Ordinal))
            {
                _sourceModelActive = false;
                _lastModelInput = null;
                _lastSource = Source;
                if (LikeC4Parser.TryParse(Source, out var parsed, out var error) && parsed is not null)
                {
                    _model = parsed;
                    _parseError = null;
                }
                else
                {
                    _model = EmptyModel;
                    _parseError = error;
                }

                modelChanged = true;
            }
        }
        else if (_model is not null)
        {
            _sourceModelActive = false;
            _lastModelInput = null;
            _lastSource = null;
            _model = null;
            _parseError = null;
            modelChanged = true;
        }

        if (!modelChanged)
        {
            return;
        }

        RebuildModelIndexes(_model ?? EmptyModel);
        _pendingFit = true;
    }

    private void RebuildModelIndexes(LikeC4Model model)
    {
        _styles = new LikeC4StyleResolver(model);
        _viewList = [.. model.Views];
        _flowList = [.. model.DynamicViews];
        _elementById.Clear();
        foreach (var root in model.Elements)
        {
            IndexElements(root);
        }

        _outgoing.Clear();
        _incoming.Clear();
        foreach (var relationship in model.Relationships)
        {
            AddRelationship(_outgoing, relationship.From, relationship);
            AddRelationship(_incoming, relationship.To, relationship);
        }

        _flowsByElement.Clear();
        foreach (var flow in _flowList)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var step in flow.Steps)
            {
                AddFlowElement(step.From, flow, seen);
                AddFlowElement(step.To, flow, seen);
            }
        }

        _layoutViewId = null;
        _layoutFlowId = null;
        _layoutFocusId = null;
        _layoutMaxDepth = null;
        _nodePositions.Clear();
    }

    private void IndexElements(LikeC4Element element)
    {
        _elementById[element.Id] = element;
        foreach (var child in element.Children)
        {
            IndexElements(child);
        }
    }

    private static void AddRelationship(
        Dictionary<string, List<LikeC4Relationship>> map,
        string key,
        LikeC4Relationship relationship)
    {
        if (!map.TryGetValue(key, out var list))
        {
            list = new List<LikeC4Relationship>();
            map[key] = list;
        }

        list.Add(relationship);
    }

    private void AddFlowElement(string elementId, LikeC4DynamicView flow, HashSet<string> seen)
    {
        if (!seen.Add(elementId))
        {
            return;
        }

        if (!_flowsByElement.TryGetValue(elementId, out var flows))
        {
            flows = new List<LikeC4DynamicView>();
            _flowsByElement[elementId] = flows;
        }

        flows.Add(flow);
    }

    private void EnsureLayout()
    {
        var model = _model ?? EmptyModel;
        if (_focusId is not null && !_elementById.ContainsKey(_focusId))
        {
            _focusId = null;
            _focusHistory.Clear();
        }

        _activeView = ResolveView();
        _activeFlow = ResolveFlow();
        var viewId = _activeView?.Id;
        var flowId = _activeFlow?.Id;
        var maxDepth = _focusId is null ? CurrentLevel.MaxDepth : null;
        if (viewId == _layoutViewId &&
            flowId == _layoutFlowId &&
            string.Equals(_focusId, _layoutFocusId, StringComparison.Ordinal) &&
            maxDepth == _layoutMaxDepth &&
            ReferenceEquals(_scene.Model, model))
        {
            ValidateSelection();
            UpdateSelectionCaches();
            return;
        }

        if (!string.Equals(_focusId, _layoutFocusId, StringComparison.Ordinal))
        {
            _pendingFit = true;
        }

        _layoutViewId = viewId;
        _layoutFlowId = flowId;
        _layoutFocusId = _focusId;
        _layoutMaxDepth = maxDepth;
        _scene = _layout.Build(
            model,
            _activeView,
            _activeFlow,
            _focusId,
            maxDepth,
            _styles,
            _nodePositions.Count > 0 ? _nodePositions : null);
        _nodeById = new Dictionary<string, LikeC4SceneNode>(_scene.Nodes.Count, StringComparer.Ordinal);
        foreach (var node in _scene.Nodes)
        {
            _nodeById[node.Id] = node;
        }

        _edgeList = _scene.Edges as List<LikeC4SceneEdge> ?? [.. _scene.Edges];
        _edgeByStep.Clear();
        _edgeTones = [];
        foreach (var edge in _edgeList)
        {
            if (edge.IsFlowStep)
            {
                _edgeByStep[edge.StepIndex] = edge;
            }

            if (!_edgeTones.Contains(edge.Tone, StringComparer.Ordinal))
            {
                _edgeTones.Add(edge.Tone);
            }
        }

        ValidateSelection();
        UpdateSelectionCaches();
    }

    private void ValidateSelection()
    {
        if (_selection.Kind == LikeC4SelectionKind.Element &&
            (_selection.Id is null || !_nodeById.ContainsKey(_selection.Id)))
        {
            _selection = LikeC4Selection.None;
        }
        else if (_selection.Kind == LikeC4SelectionKind.Relationship &&
            (_selection.Index < 0 || _selection.Index >= _edgeList.Count))
        {
            _selection = LikeC4Selection.None;
        }
        else if (_selection.Kind == LikeC4SelectionKind.DynamicStep &&
            !_edgeByStep.ContainsKey(_selection.Index))
        {
            _selection = LikeC4Selection.None;
        }
    }

    private void UpdateSelectionCaches()
    {
        _relatedNodes.Clear();
        _selectedEdge = null;
        if (_selection.Kind == LikeC4SelectionKind.Relationship)
        {
            if (_selection.Index >= 0 && _selection.Index < _edgeList.Count)
            {
                _selectedEdge = _edgeList[_selection.Index];
            }
        }
        else if (_selection.Kind == LikeC4SelectionKind.DynamicStep)
        {
            _edgeByStep.TryGetValue(_selection.Index, out _selectedEdge);
        }

        if (_selection.Kind == LikeC4SelectionKind.Element && _selection.Id is { Length: > 0 } selected)
        {
            foreach (var edge in _edgeList)
            {
                if (string.Equals(edge.FromId, selected, StringComparison.Ordinal))
                {
                    _relatedNodes.Add(edge.ToId);
                }
                else if (string.Equals(edge.ToId, selected, StringComparison.Ordinal))
                {
                    _relatedNodes.Add(edge.FromId);
                }
            }
        }
        else if (_selectedEdge is { } edge)
        {
            _relatedNodes.Add(edge.FromId);
            _relatedNodes.Add(edge.ToId);
        }
        else if (_activeFlow is { } flow)
        {
            foreach (var step in flow.Steps)
            {
                _relatedNodes.Add(step.From);
                _relatedNodes.Add(step.To);
            }
        }
    }

    private LikeC4View? ResolveView()
    {
        if (_viewList.Count == 0)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(_viewId))
        {
            for (var index = 0; index < _viewList.Count; index++)
            {
                if (string.Equals(_viewList[index].Id, _viewId, StringComparison.Ordinal))
                {
                    return _viewList[index];
                }
            }
        }

        return _viewList[0];
    }

    private LikeC4DynamicView? ResolveFlow()
    {
        if (string.IsNullOrWhiteSpace(_flowId))
        {
            return null;
        }

        for (var index = 0; index < _flowList.Count; index++)
        {
            if (string.Equals(_flowList[index].Id, _flowId, StringComparison.Ordinal))
            {
                return _flowList[index];
            }
        }

        return null;
    }

    private async Task ChangeViewAsync(string? viewId)
    {
        await ClearFocusForProjectionAsync();
        if (_flowId is not null)
        {
            _flowId = null;
            _pendingFit = true;
            if (FlowIdChanged.HasDelegate)
            {
                await FlowIdChanged.InvokeAsync(null);
            }
        }

        if (ViewIdChanged.HasDelegate)
        {
            await ViewIdChanged.InvokeAsync(viewId);
            return;
        }

        _viewId = viewId;
        _pendingFit = true;
        EnsureLayout();
        StateHasChanged();
    }

    private async Task ChangeFlowAsync(string? flowId)
    {
        await ClearFocusForProjectionAsync();
        if (FlowIdChanged.HasDelegate)
        {
            await FlowIdChanged.InvokeAsync(flowId);
            return;
        }

        _flowId = flowId;
        _pendingFit = true;
        EnsureLayout();
        StateHasChanged();
    }

    private async Task ClearFocusForProjectionAsync()
    {
        if (_focusId is null)
        {
            _focusHistory.Clear();
            return;
        }

        _focusHistory.Clear();
        _focusId = null;
        _pendingFit = true;
        if (FocusIdChanged.HasDelegate)
        {
            await FocusIdChanged.InvokeAsync(null);
        }
    }

    private async ValueTask ChangeFocusAsync(string? focusId, bool remember, bool clearHistory)
    {
        if (clearHistory)
        {
            _focusHistory.Clear();
        }

        if (string.Equals(_focusId, focusId, StringComparison.Ordinal))
        {
            StateHasChanged();
            return;
        }

        if (focusId is not null && !_elementById.ContainsKey(focusId))
        {
            return;
        }

        if (remember && !string.IsNullOrEmpty(_focusId) && !string.IsNullOrEmpty(focusId))
        {
            _focusHistory.Add(_focusId);
        }

        if (focusId is null)
        {
            _focusHistory.Clear();
        }

        _focusId = focusId;
        if (focusId is not null)
        {
            _selection = new LikeC4Selection(LikeC4SelectionKind.Element, focusId);
            if (SelectionChanged.HasDelegate)
            {
                await SelectionChanged.InvokeAsync(_selection);
            }
        }

        _pendingFit = true;
        EnsureLayout();
        if (FocusIdChanged.HasDelegate)
        {
            await FocusIdChanged.InvokeAsync(_focusId);
        }

        StateHasChanged();
    }

    private async Task NavigateRelatedAsync(string elementId)
    {
        if (string.IsNullOrWhiteSpace(elementId))
        {
            return;
        }

        if (_focusId is not null)
        {
            await ChangeFocusAsync(elementId, remember: true, clearHistory: false);
            return;
        }

        await RevealElementAsync(elementId);
    }

    private async Task FocusFromDetailsAsync(string elementId) =>
        await ChangeFocusAsync(elementId, remember: true, clearHistory: false);

    private static string? NormalizeFocusId(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task CycleFlowAsync(int direction)
    {
        if (_flowList.Count == 0)
        {
            return;
        }

        var active = _activeFlow ?? ResolveFlow();
        var current = active is null ? -1 : _flowList.IndexOf(active);
        var next = current < 0
            ? (direction >= 0 ? 0 : _flowList.Count - 1)
            : (current + direction + _flowList.Count) % _flowList.Count;
        await ChangeFlowAsync(_flowList[next].Id);
    }
}
