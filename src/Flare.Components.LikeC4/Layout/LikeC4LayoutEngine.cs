namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4LayoutEngine
{
    private const double ScenePadding = 40;
    private const double ContainerHeader = 42;
    private const double ContainerPadding = 16;
    private const double ChildGapX = 32;
    private const double ChildGapY = 22;
    private const double RootGapX = 64;
    private const double RootGapY = 30;
    private const double LeafHeader = 40;
    private const double LeafLine = 18;
    private const double LeafPadding = 10;

    public LikeC4Scene Build(
        LikeC4Model model,
        LikeC4View? view,
        LikeC4DynamicView? flow,
        string? focusId = null,
        int? maxDepth = null,
        LikeC4StyleResolver? styles = null,
        IReadOnlyDictionary<string, (double X, double Y)>? positions = null)
    {
        ArgumentNullException.ThrowIfNull(model);
        var resolver = styles ?? new LikeC4StyleResolver(model);
        var all = new List<ElementInfo>();
        foreach (var root in model.Elements)
        {
            Collect(all, root, null, 0);
        }

        var byId = all.ToDictionary(item => item.Element.Id, StringComparer.Ordinal);
        if (!string.IsNullOrWhiteSpace(focusId) && byId.ContainsKey(focusId!))
        {
            return BuildFocused(model, byId, resolver, focusId!, positions);
        }

        LikeC4View? effectiveView = flow is null ? view : null;
        var included = ComputeVisibility(model, all, effectiveView);
        if (included.Count == 0)
        {
            return LikeC4Scene.Empty(model) with { View = effectiveView, Flow = flow };
        }

        var roots = new List<LayoutNode>();
        var scope = effectiveView?.Of;
        if (!string.IsNullOrWhiteSpace(scope) &&
            byId.TryGetValue(scope, out var scopeInfo) &&
            included.Contains(scope))
        {
            roots.Add(BuildTree(scopeInfo.Element, included, resolver, parentId: null));
        }
        else
        {
            foreach (var root in model.Elements)
            {
                if (included.Contains(root.Id))
                {
                    roots.Add(BuildTree(root, included, resolver, parentId: null));
                }
            }
        }

        if (roots.Count == 0)
        {
            return LikeC4Scene.Empty(model) with { View = effectiveView, Flow = flow };
        }

        foreach (var root in roots)
        {
            Measure(root, model, resolver);
        }

        var scoped = !string.IsNullOrWhiteSpace(scope) &&
                     byId.ContainsKey(scope!) &&
                     included.Contains(scope!) &&
                     roots.Count == 1;
        double width;
        double height;
        if (scoped)
        {
            var root = roots[0];
            root.RelX = ScenePadding;
            root.RelY = ScenePadding;
            width = root.Width + ScenePadding * 2;
            height = root.Height + ScenePadding * 2;
        }
        else
        {
            ArrangeRoots(roots, model, resolver, out width, out height);
        }

        foreach (var root in roots)
        {
            Place(root, 0, 0);
        }

        if (positions is { Count: > 0 })
        {
            ApplyPositions(roots, positions);
            ExpandBounds(roots, ref width, ref height);
        }

        var sceneNodes = new List<LikeC4SceneNode>();
        foreach (var root in roots)
        {
            Flatten(root, sceneNodes, parentId: null, depth: 0, x: 0, y: 0);
        }

        var nodeMap = new Dictionary<string, LikeC4SceneNode>(StringComparer.Ordinal);
        foreach (var node in sceneNodes)
        {
            nodeMap[node.Id] = node;
        }

        var edges = BuildEdges(model, sceneNodes, nodeMap, resolver, flow, focusId: null, maxDepth, byId);
        var legend = BuildLegend(model, sceneNodes, edges, resolver);
        return new LikeC4Scene(model, effectiveView, flow)
        {
            Width = Math.Max(width, 0),
            Height = Math.Max(height, 0),
            Nodes = sceneNodes,
            Edges = edges,
            Legend = legend
        };
    }

    private static void Collect(List<ElementInfo> list, LikeC4Element element, string? parentId, int depth)
    {
        list.Add(new ElementInfo(element, parentId, depth));
        foreach (var child in element.Children)
        {
            Collect(list, child, element.Id, depth + 1);
        }
    }

    private static HashSet<string> ComputeVisibility(
        LikeC4Model model,
        List<ElementInfo> all,
        LikeC4View? view)
    {
        var included = new HashSet<string>(StringComparer.Ordinal);
        var scope = view?.Of;
        var inScope = new HashSet<string>(StringComparer.Ordinal);
        if (!string.IsNullOrWhiteSpace(scope))
        {
            foreach (var item in all)
            {
                if (item.Element.Id == scope || IsDescendant(item.Element.Id, scope!))
                {
                    inScope.Add(item.Element.Id);
                }
            }
        }

        var includeAll = view is null || view.IncludeAll || view.Include.Count == 0;
        foreach (var item in all)
        {
            var id = item.Element.Id;
            if (inScope.Count > 0 && !inScope.Contains(id))
            {
                continue;
            }

            var include = includeAll;
            if (!include && view is not null)
            {
                foreach (var pattern in view.Include)
                {
                    if (Matches(pattern, item))
                    {
                        include = true;
                        break;
                    }
                }
            }

            if (!include)
            {
                continue;
            }

            included.Add(id);
        }

        if (view is not null && view.Exclude.Count > 0)
        {
            var removed = new HashSet<string>(StringComparer.Ordinal);
            foreach (var item in all)
            {
                var id = item.Element.Id;
                if (!included.Contains(id))
                {
                    continue;
                }

                foreach (var pattern in view.Exclude)
                {
                    if (Matches(pattern, item))
                    {
                        removed.Add(id);
                        break;
                    }
                }
            }

            foreach (var item in all)
            {
                var id = item.Element.Id;
                foreach (var excluded in removed)
                {
                    if (id == excluded || IsDescendant(id, excluded))
                    {
                        included.Remove(id);
                        break;
                    }
                }
            }
        }

        if (included.Count == 0)
        {
            return included;
        }

        var byId = new Dictionary<string, ElementInfo>(all.Count, StringComparer.Ordinal);
        foreach (var item in all)
        {
            byId[item.Element.Id] = item;
        }

        var withAncestors = new HashSet<string>(included, StringComparer.Ordinal);
        foreach (var id in included.ToArray())
        {
            if (!byId.TryGetValue(id, out var info))
            {
                continue;
            }

            var parentId = info.ParentId;
            while (parentId is not null && byId.TryGetValue(parentId, out var parent))
            {
                if (inScope.Count > 0 && !inScope.Contains(parentId))
                {
                    break;
                }

                withAncestors.Add(parentId);
                parentId = parent.ParentId;
            }
        }

        return withAncestors;
    }

    private static bool Matches(string pattern, ElementInfo item)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            return false;
        }

        if (pattern.StartsWith("#", StringComparison.Ordinal))
        {
            var tag = pattern[1..];
            foreach (var itemTag in item.Element.Tags)
            {
                if (string.Equals(itemTag, tag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        var id = item.Element.Id;
        if (pattern == "*")
        {
            return true;
        }

        if (pattern.EndsWith(".*", StringComparison.Ordinal))
        {
            var prefix = pattern[..^2];
            return id == prefix || id.StartsWith(prefix + ".", StringComparison.Ordinal);
        }

        return id == pattern ||
               id.StartsWith(pattern + ".", StringComparison.Ordinal) ||
               pattern.StartsWith(id + ".", StringComparison.Ordinal);
    }

    private static bool IsDescendant(string id, string ancestor) =>
        id.StartsWith(ancestor + ".", StringComparison.Ordinal);

    private static LayoutNode BuildTree(
        LikeC4Element element,
        HashSet<string> included,
        LikeC4StyleResolver styles,
        string? parentId)
    {
        var node = new LayoutNode(element, parentId, styles);
        foreach (var child in element.Children)
        {
            if (IsDetailKind(child.Kind))
            {
                node.Details.Add(child);
                continue;
            }

            if (included.Contains(child.Id))
            {
                node.Children.Add(BuildTree(child, included, styles, element.Id));
            }
        }

        return node;
    }

    private static bool IsDetailKind(string kind) =>
        kind.Equals("column", StringComparison.OrdinalIgnoreCase);

    private static void Measure(LayoutNode node, LikeC4Model model, LikeC4StyleResolver styles)
    {
        if (node.Children.Count == 0)
        {
            MeasureLeaf(node);
            return;
        }

        foreach (var child in node.Children)
        {
            Measure(child, model, styles);
        }

        ArrangeChildren(node, model);
    }

    private static void MeasureLeaf(LayoutNode node)
    {
        var element = node.Element;
        var widest = Math.Max(
            element.DisplayTitle.Length,
            Math.Max(element.Technology?.Length ?? 0, (element.Summary?.Length ?? 0) + 4));
        var (minWidth, maxWidth) = node.Size switch
        {
            "small" => (140d, 230d),
            "large" => (210d, 360d),
            _ => (170d, 300d)
        };
        var width = Math.Clamp(widest * 6.8 + 52, minWidth, maxWidth);
        var height = LeafHeader + LeafPadding;
        if (!string.IsNullOrWhiteSpace(element.Technology))
        {
            height += LeafLine;
        }

        if (!string.IsNullOrWhiteSpace(element.Summary))
        {
            height += LeafLine;
        }

        node.Width = width;
        node.Height = height;
    }

    private static void ArrangeChildren(LayoutNode node, LikeC4Model model)
    {
        var children = node.Children;
        var edges = CollectChildEdges(children, model);
        double contentWidth;
        double contentHeight;
        var layered = TryArrangeLayered(children, edges, ChildGapX, ChildGapY, ContainerPadding, ContainerHeader + ContainerPadding, out contentWidth, out contentHeight);
        if (!layered)
        {
            ArrangeGrid(children, GridColumns(children.Count), ChildGapX, ChildGapY, ContainerPadding, ContainerHeader + ContainerPadding, out contentWidth, out contentHeight);
        }

        node.Width = Math.Max(190, contentWidth + ContainerPadding * 2);
        node.Height = ContainerHeader + ContainerPadding * 2 + contentHeight;
    }

    private void ArrangeRoots(
        List<LayoutNode> roots,
        LikeC4Model model,
        LikeC4StyleResolver styles,
        out double width,
        out double height)
    {
        var edges = CollectChildEdges(roots, model);
        double contentWidth;
        double contentHeight;
        var layered = TryArrangeLayered(roots, edges, RootGapX, RootGapY, ScenePadding, ScenePadding, out contentWidth, out contentHeight);
        if (!layered)
        {
            ArrangeGrid(roots, roots.Count <= 2 ? roots.Count : roots.Count <= 6 ? 2 : 3, RootGapX, RootGapY, ScenePadding, ScenePadding, out contentWidth, out contentHeight);
        }

        width = contentWidth + ScenePadding * 2;
        height = contentHeight + ScenePadding * 2;
    }

    private sealed class ElementInfo(LikeC4Element element, string? parentId, int depth)
    {
        public LikeC4Element Element { get; } = element;
        public string? ParentId { get; } = parentId;
        public int Depth { get; } = depth;
    }

    private sealed class LayoutNode
    {
        public LayoutNode(LikeC4Element element, string? parentId, LikeC4StyleResolver styles)
        {
            Element = element;
            ParentId = parentId;
            var resolved = styles.ResolveElement(element.Kind);
            Tone = resolved.Tone;
            Shape = resolved.Shape;
            Border = resolved.Border;
            Size = resolved.Size;
        }

        public LikeC4Element Element { get; }
        public string? ParentId { get; }
        public string Tone { get; }
        public string Shape { get; }
        public string Border { get; }
        public string Size { get; }
        public List<LayoutNode> Children { get; } = [];
        public List<LikeC4Element> Details { get; } = [];
        public double Width { get; set; }
        public double Height { get; set; }
        public double RelX { get; set; }
        public double RelY { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
    }
}
