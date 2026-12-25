using Flare.Components.LikeC4;

namespace Flare.Components;

internal sealed record LikeC4NodeDragPayload(string Id);

public partial class FlareLikeC4
{
    private readonly string _dragGroup = "flc4-" + Guid.NewGuid().ToString("N")[..8];
    private readonly string _sceneDropTarget = "flc4-scene-" + Guid.NewGuid().ToString("N")[..8];
    private readonly Dictionary<string, (double X, double Y)> _nodePositions = new(StringComparer.Ordinal);

    private bool TryResolveNodeDrag(string id, out LikeC4NodeDragPayload payload)
    {
        if (!string.IsNullOrEmpty(id) && _nodeById.ContainsKey(id))
        {
            payload = new LikeC4NodeDragPayload(id);
            return true;
        }

        payload = null!;
        return false;
    }

    private async Task OnNodeDropAsync(FlareDropEventArgs<LikeC4NodeDragPayload> args)
    {
        if (_disposed || _view is null ||
            args.ClientX is not { } clientX || args.ClientY is not { } clientY ||
            !_nodeById.ContainsKey(args.Payload.Id))
        {
            return;
        }

        var delta = await _view.DragDeltaAsync(clientX, clientY);
        if (delta is not { } travel || _disposed)
        {
            return;
        }

        if (!_nodeById.TryGetValue(args.Payload.Id, out var node))
        {
            return;
        }

        MoveNode(node, node.X + travel.X, node.Y + travel.Y);
    }

    private void MoveNode(LikeC4SceneNode node, double x, double y)
    {
        if (!double.IsFinite(x) || !double.IsFinite(y))
        {
            return;
        }

        ClampToParent(node, ref x, ref y);
        var dx = x - node.X;
        var dy = y - node.Y;
        if (Math.Abs(dx) < 0.01 && Math.Abs(dy) < 0.01)
        {
            return;
        }

        foreach (var candidate in _scene.Nodes)
        {
            if (IsNodeOrDescendant(candidate, node.Id))
            {
                _nodePositions[candidate.Id] = (candidate.X + dx, candidate.Y + dy);
            }
        }

        _layoutViewId = null;
        EnsureLayout();
        StateHasChanged();
    }

    private void ClampToParent(LikeC4SceneNode node, ref double x, ref double y)
    {
        var minX = 0d;
        var minY = 0d;
        var maxX = double.PositiveInfinity;
        var maxY = double.PositiveInfinity;
        if (node.ParentId is { Length: > 0 } parentId &&
            _nodeById.TryGetValue(parentId, out var parent))
        {
            minX = parent.X;
            minY = parent.Y;
            maxX = Math.Max(minX, parent.X + parent.Width - node.Width);
            maxY = Math.Max(minY, parent.Y + parent.Height - node.Height);
        }

        x = Math.Clamp(x, minX, maxX);
        y = Math.Clamp(y, minY, maxY);
    }

    private bool IsNodeOrDescendant(LikeC4SceneNode candidate, string ancestorId)
    {
        var current = candidate;
        while (true)
        {
            if (string.Equals(current.Id, ancestorId, StringComparison.Ordinal))
            {
                return true;
            }

            var parentId = current.ParentId;
            if (string.IsNullOrEmpty(parentId) || !_nodeById.TryGetValue(parentId, out var parent))
            {
                return false;
            }

            current = parent;
        }
    }
}
