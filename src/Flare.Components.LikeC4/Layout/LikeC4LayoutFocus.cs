namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4LayoutEngine
{
    private const double FocusGapX = 72;
    private const double FocusGapY = 26;

    private static LikeC4Scene BuildFocused(
        LikeC4Model model,
        Dictionary<string, ElementInfo> byId,
        LikeC4StyleResolver styles,
        string focusId,
        IReadOnlyDictionary<string, (double X, double Y)>? positions = null)
    {
        var outgoing = new HashSet<string>(StringComparer.Ordinal);
        var incoming = new HashSet<string>(StringComparer.Ordinal);
        foreach (var relationship in model.Relationships)
        {
            if (string.Equals(relationship.From, focusId, StringComparison.Ordinal) &&
                relationship.To != focusId &&
                byId.ContainsKey(relationship.To))
            {
                outgoing.Add(relationship.To);
            }
            else if (string.Equals(relationship.To, focusId, StringComparison.Ordinal) &&
                     relationship.From != focusId &&
                     byId.ContainsKey(relationship.From))
            {
                incoming.Add(relationship.From);
            }
        }

        var focusNode = CreateFocusNode(byId[focusId].Element, styles);
        var left = new List<LayoutNode>();
        var right = new List<LayoutNode>();
        var neighbourIds = new HashSet<string>(outgoing, StringComparer.Ordinal);
        neighbourIds.UnionWith(incoming);
        var ordered = neighbourIds.ToArray();
        Array.Sort(ordered, StringComparer.Ordinal);
        foreach (var id in ordered)
        {
            var node = CreateFocusNode(byId[id].Element, styles);
            if (outgoing.Contains(id))
            {
                right.Add(node);
            }
            else
            {
                left.Add(node);
            }
        }

        left.Sort(CompareFocusNodes);
        right.Sort(CompareFocusNodes);

        var leftHeight = ColumnHeight(left);
        var rightHeight = ColumnHeight(right);
        var contentHeight = Math.Max(focusNode.Height, Math.Max(leftHeight, rightHeight));
        var leftWidth = ColumnWidth(left);
        var rightWidth = ColumnWidth(right);
        var width = ScenePadding * 2 + leftWidth + (left.Count > 0 ? FocusGapX : 0) +
            focusNode.Width + (right.Count > 0 ? FocusGapX : 0) + rightWidth;
        var height = ScenePadding * 2 + contentHeight;

        focusNode.X = ScenePadding + leftWidth + (left.Count > 0 ? FocusGapX : 0);
        focusNode.Y = ScenePadding + (contentHeight - focusNode.Height) / 2;
        PlaceFocusColumn(left, ScenePadding, ScenePadding + (contentHeight - leftHeight) / 2, leftWidth);
        PlaceFocusColumn(
            right,
            focusNode.X + focusNode.Width + FocusGapX,
            ScenePadding + (contentHeight - rightHeight) / 2,
            rightWidth);

        if (positions is { Count: > 0 })
        {
            ApplyPositions(focusNode, positions);
            ApplyPositions(left, positions);
            ApplyPositions(right, positions);
            ExpandBounds(focusNode, ref width, ref height);
            ExpandBounds(left, ref width, ref height);
            ExpandBounds(right, ref width, ref height);
        }

        var sceneNodes = new List<LikeC4SceneNode>(1 + left.Count + right.Count);
        sceneNodes.Add(ToSceneNode(focusNode));
        foreach (var node in left)
        {
            sceneNodes.Add(ToSceneNode(node));
        }

        foreach (var node in right)
        {
            sceneNodes.Add(ToSceneNode(node));
        }

        var nodeMap = new Dictionary<string, LikeC4SceneNode>(sceneNodes.Count, StringComparer.Ordinal);
        foreach (var node in sceneNodes)
        {
            nodeMap[node.Id] = node;
        }

        var edges = BuildEdges(model, sceneNodes, nodeMap, styles, flow: null, focusId);
        var legend = BuildLegend(model, sceneNodes, edges, styles);
        return new LikeC4Scene(model, null, null)
        {
            FocusId = focusId,
            Width = Math.Max(width, 0),
            Height = Math.Max(height, 0),
            Nodes = sceneNodes,
            Edges = edges,
            Legend = legend
        };
    }

    private static LayoutNode CreateFocusNode(LikeC4Element element, LikeC4StyleResolver styles)
    {
        var node = new LayoutNode(element, parentId: null, styles);
        foreach (var child in element.Children)
        {
            if (IsDetailKind(child.Kind))
            {
                node.Details.Add(child);
            }
        }

        MeasureLeaf(node);
        return node;
    }

    private static int CompareFocusNodes(LayoutNode left, LayoutNode right) =>
        string.Compare(left.Element.DisplayTitle, right.Element.DisplayTitle, StringComparison.OrdinalIgnoreCase);

    private static double ColumnHeight(List<LayoutNode> column)
    {
        if (column.Count == 0)
        {
            return 0;
        }

        var height = 0d;
        for (var index = 0; index < column.Count; index++)
        {
            height += column[index].Height;
            if (index > 0)
            {
                height += FocusGapY;
            }
        }

        return height;
    }

    private static double ColumnWidth(List<LayoutNode> column)
    {
        var width = 0d;
        foreach (var node in column)
        {
            width = Math.Max(width, node.Width);
        }

        return width;
    }

    private static void PlaceFocusColumn(List<LayoutNode> column, double x, double y, double width)
    {
        foreach (var node in column)
        {
            node.X = x + (width - node.Width) / 2;
            node.Y = y;
            y += node.Height + FocusGapY;
        }
    }

    private static LikeC4SceneNode ToSceneNode(LayoutNode node) =>
        new(
            node.Element,
            node.Element.Id,
            node.Element.Kind,
            node.Element.DisplayTitle,
            node.Element.Technology,
            node.Element.Summary,
            node.Element.Description,
            node.Element.Tags,
            node.Details,
            ParentId: null,
            Depth: 0,
            node.X,
            node.Y,
            node.Width,
            node.Height,
            IsContainer: false,
            node.Tone,
            node.Shape,
            node.Border,
            node.Size);
}
