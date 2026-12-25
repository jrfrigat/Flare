using System.Globalization;

namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4LayoutEngine
{
    private static List<LikeC4SceneEdge> BuildEdges(
        LikeC4Model model,
        List<LikeC4SceneNode> nodes,
        Dictionary<string, LikeC4SceneNode> nodeMap,
        LikeC4StyleResolver styles,
        LikeC4DynamicView? flow,
        string? focusId,
        int? maxDepth = null,
        IReadOnlyDictionary<string, ElementInfo>? elements = null)
    {
        if (flow is null &&
            focusId is null &&
            maxDepth is { } visibleDepth &&
            elements is not null)
        {
            return BuildAggregatedEdges(model, nodeMap, styles, visibleDepth, elements);
        }

        var edges = new List<LikeC4SceneEdge>();
        var covered = new HashSet<string>(StringComparer.Ordinal);
        if (flow is not null)
        {
            for (var stepIndex = 0; stepIndex < flow.Steps.Count; stepIndex++)
            {
                var step = flow.Steps[stepIndex];
                if (step.From == step.To ||
                    !nodeMap.TryGetValue(step.From, out var from) ||
                    !nodeMap.TryGetValue(step.To, out var to))
                {
                    continue;
                }

                var relationshipIndex = FindRelationshipIndex(model, step.From, step.To);
                var relationship = relationshipIndex >= 0 ? model.Relationships[relationshipIndex] : null;
                var kind = relationship?.Kind ?? "call";
                var (tone, line) = styles.ResolveRelationship(kind);
                var (path, labelX, labelY) = Route(from, to, edges.Count);
                edges.Add(new LikeC4SceneEdge(
                    edges.Count,
                    stepIndex,
                    IsFlowStep: true,
                    from.Id,
                    to.Id,
                    kind,
                    step.Label,
                    relationship?.Description,
                    relationship?.Tags ?? [],
                    tone,
                    line,
                    Math.Max(from.Depth, to.Depth),
                    path,
                    labelX,
                    labelY));
                covered.Add(step.From + "\u001F" + step.To);
            }
        }

        for (var relationshipIndex = 0; relationshipIndex < model.Relationships.Count; relationshipIndex++)
        {
            var relationship = model.Relationships[relationshipIndex];
            if (!nodeMap.TryGetValue(relationship.From, out var from) ||
                !nodeMap.TryGetValue(relationship.To, out var to) ||
                from.Id == to.Id)
            {
                continue;
            }

            if (focusId is not null &&
                !string.Equals(relationship.From, focusId, StringComparison.Ordinal) &&
                !string.Equals(relationship.To, focusId, StringComparison.Ordinal))
            {
                continue;
            }

            if (flow is not null && covered.Contains(relationship.From + "\u001F" + relationship.To))
            {
                continue;
            }

            var (tone, line) = styles.ResolveRelationship(relationship.Kind);
            var (path, labelX, labelY) = Route(from, to, edges.Count);
            edges.Add(new LikeC4SceneEdge(
                edges.Count,
                StepIndex: -1,
                IsFlowStep: false,
                from.Id,
                to.Id,
                relationship.Kind,
                relationship.Label,
                relationship.Description,
                relationship.Tags,
                tone,
                line,
                Math.Max(from.Depth, to.Depth),
                path,
                labelX,
                labelY));
        }

        return edges;
    }

    private static List<LikeC4SceneEdge> BuildAggregatedEdges(
        LikeC4Model model,
        Dictionary<string, LikeC4SceneNode> nodeMap,
        LikeC4StyleResolver styles,
        int maxDepth,
        IReadOnlyDictionary<string, ElementInfo> elements)
    {
        var edges = new List<LikeC4SceneEdge>();
        var order = new List<string>();
        var groups = new Dictionary<string, AggregatedEdgeGroup>(StringComparer.Ordinal);
        for (var relationshipIndex = 0; relationshipIndex < model.Relationships.Count; relationshipIndex++)
        {
            var relationship = model.Relationships[relationshipIndex];
            if (!elements.TryGetValue(relationship.From, out var fromInfo) ||
                !elements.TryGetValue(relationship.To, out var toInfo))
            {
                continue;
            }

            var fromId = VisibleAncestor(fromInfo, elements, maxDepth);
            var toId = VisibleAncestor(toInfo, elements, maxDepth);
            if (fromId is null ||
                toId is null ||
                string.Equals(fromId, toId, StringComparison.Ordinal) ||
                !nodeMap.ContainsKey(fromId) ||
                !nodeMap.ContainsKey(toId))
            {
                continue;
            }

            var key = $"{fromId}\u001F{toId}\u001F{relationship.Kind}";
            if (!groups.TryGetValue(key, out var group))
            {
                group = new AggregatedEdgeGroup(
                    fromId,
                    toId,
                    relationship.Kind,
                    relationship);
                groups[key] = group;
                order.Add(key);
            }
            else
            {
                group.Count++;
            }

            if (string.Equals(fromId, relationship.From, StringComparison.Ordinal) &&
                string.Equals(toId, relationship.To, StringComparison.Ordinal))
            {
                group.Direct = true;
            }
        }

        foreach (var key in order)
        {
            var group = groups[key];
            if (!nodeMap.TryGetValue(group.FromId, out var from) ||
                !nodeMap.TryGetValue(group.ToId, out var to))
            {
                continue;
            }

            var (tone, line) = styles.ResolveRelationship(group.Kind);
            var (path, labelX, labelY) = Route(from, to, edges.Count);
            string label;
            if (group.Count == 1 && group.Direct)
            {
                label = group.First.Label ?? string.Empty;
            }
            else if (group.Count == 1)
            {
                label = styles.RelationshipLegendLabel(group.Kind);
            }
            else
            {
                label = string.Format(
                    CultureInfo.CurrentCulture,
                    "{0} \u00D7{1}",
                    styles.RelationshipLegendLabel(group.Kind),
                    group.Count);
            }

            var direct = group.Count == 1 && group.Direct;
            edges.Add(new LikeC4SceneEdge(
                edges.Count,
                StepIndex: -1,
                IsFlowStep: false,
                group.FromId,
                group.ToId,
                group.Kind,
                label,
                direct ? group.First.Description : null,
                direct ? group.First.Tags : [],
                tone,
                line,
                Math.Max(from.Depth, to.Depth),
                path,
                labelX,
                labelY));
        }

        return edges;
    }

    private static string? VisibleAncestor(
        ElementInfo info,
        IReadOnlyDictionary<string, ElementInfo> elements,
        int maxDepth)
    {
        var current = info;
        while (current.Depth > maxDepth)
        {
            if (current.ParentId is null || !elements.TryGetValue(current.ParentId, out var parent))
            {
                return null;
            }

            current = parent;
        }

        return current.Element.Id;
    }

    private sealed class AggregatedEdgeGroup(
        string fromId,
        string toId,
        string kind,
        LikeC4Relationship first)
    {
        public string FromId { get; } = fromId;
        public string ToId { get; } = toId;
        public string Kind { get; } = kind;
        public LikeC4Relationship First { get; } = first;
        public int Count { get; set; } = 1;
        public bool Direct { get; set; }
    }

    private static int FindRelationshipIndex(LikeC4Model model, string from, string to)
    {
        for (var index = 0; index < model.Relationships.Count; index++)
        {
            var relationship = model.Relationships[index];
            if (relationship.From == from && relationship.To == to)
            {
                return index;
            }
        }

        return -1;
    }

    private static (string Path, double LabelX, double LabelY) Route(
        LikeC4SceneNode source,
        LikeC4SceneNode target,
        int edgeIndex)
    {
        var sourceCenterX = source.X + source.Width / 2;
        var sourceCenterY = source.Y + source.Height / 2;
        var targetCenterX = target.X + target.Width / 2;
        var targetCenterY = target.Y + target.Height / 2;
        var dx = targetCenterX - sourceCenterX;
        var dy = targetCenterY - sourceCenterY;
        var jitter = (edgeIndex % 3 - 1) * 5.0;
        if (Math.Abs(dx) >= Math.Abs(dy) * 0.75)
        {
            var forward = dx >= 0;
            var startX = forward ? source.X + source.Width : source.X;
            var endX = forward ? target.X : target.X + target.Width;
            var startY = sourceCenterY + jitter;
            var endY = targetCenterY + jitter;
            var handle = Math.Max(36, Math.Abs(endX - startX) * 0.42);
            var firstX = forward ? startX + handle : startX - handle;
            var secondX = forward ? endX - handle : endX + handle;
            var path = string.Create(
                CultureInfo.InvariantCulture,
                $"M {startX:0.##} {startY:0.##} C {firstX:0.##} {startY:0.##}, {secondX:0.##} {endY:0.##}, {endX:0.##} {endY:0.##}");
            return (path, (startX + endX) / 2, (startY + endY) / 2 - 6);
        }
        else
        {
            var down = dy >= 0;
            var startY = down ? source.Y + source.Height : source.Y;
            var endY = down ? target.Y : target.Y + target.Height;
            var startX = sourceCenterX + jitter;
            var endX = targetCenterX + jitter;
            var handle = Math.Max(30, Math.Abs(endY - startY) * 0.42);
            var firstY = down ? startY + handle : startY - handle;
            var secondY = down ? endY - handle : endY + handle;
            var path = string.Create(
                CultureInfo.InvariantCulture,
                $"M {startX:0.##} {startY:0.##} C {startX:0.##} {firstY:0.##}, {endX:0.##} {secondY:0.##}, {endX:0.##} {endY:0.##}");
            return (path, (startX + endX) / 2 + 6, (startY + endY) / 2);
        }
    }

    private static List<LikeC4SceneLegendEntry> BuildLegend(
        LikeC4Model model,
        List<LikeC4SceneNode> nodes,
        List<LikeC4SceneEdge> edges,
        LikeC4StyleResolver styles)
    {
        var entries = new List<LikeC4SceneLegendEntry>();
        var elementKinds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var node in nodes)
        {
            if (!elementKinds.Add(node.Kind))
            {
                continue;
            }

            entries.Add(new LikeC4SceneLegendEntry(
                node.Kind,
                styles.ElementLegendLabel(node.Kind),
                IsElement: true,
                node.Tone,
                null,
                node.Shape));
        }

        var relationshipKinds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var edge in edges)
        {
            if (!relationshipKinds.Add(edge.Kind))
            {
                continue;
            }

            entries.Add(new LikeC4SceneLegendEntry(
                edge.Kind,
                styles.RelationshipLegendLabel(edge.Kind),
                IsElement: false,
                edge.Tone,
                edge.Line,
                null));
        }

        return entries;
    }
}
