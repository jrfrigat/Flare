namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4LayoutEngine
{
    private static bool TryArrangeLayered(
        List<LayoutNode> nodes,
        List<(int From, int To)> edges,
        double gapX,
        double gapY,
        double startX,
        double startY,
        out double width,
        out double height)
    {
        width = 0;
        height = 0;
        if (edges.Count == 0)
        {
            return false;
        }

        var count = nodes.Count;
        var adjacency = new List<int>[count];
        var indegree = new int[count];
        for (var index = 0; index < count; index++)
        {
            adjacency[index] = [];
        }

        foreach (var (from, to) in edges)
        {
            adjacency[from].Add(to);
            indegree[to]++;
        }

        var ranks = new int[count];
        var queue = new Queue<int>();
        for (var index = 0; index < count; index++)
        {
            if (indegree[index] == 0)
            {
                queue.Enqueue(index);
            }
        }

        var processed = 0;
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            processed++;
            foreach (var next in adjacency[current])
            {
                if (ranks[next] < ranks[current] + 1)
                {
                    ranks[next] = ranks[current] + 1;
                }

                if (--indegree[next] == 0)
                {
                    queue.Enqueue(next);
                }
            }
        }

        if (processed < count)
        {
            return false;
        }

        var maxRank = 0;
        foreach (var rank in ranks)
        {
            maxRank = Math.Max(maxRank, rank);
        }

        if (maxRank > 10)
        {
            return false;
        }

        var columns = new List<int>[maxRank + 1];
        for (var index = 0; index < columns.Length; index++)
        {
            columns[index] = [];
        }

        for (var index = 0; index < count; index++)
        {
            columns[ranks[index]].Add(index);
        }

        var x = startX;
        var maxRight = startX;
        var maxBottom = startY;
        foreach (var column in columns)
        {
            if (column.Count == 0)
            {
                continue;
            }

            var columnWidth = 0d;
            foreach (var index in column)
            {
                columnWidth = Math.Max(columnWidth, nodes[index].Width);
            }

            var y = startY;
            foreach (var index in column)
            {
                var child = nodes[index];
                child.RelX = x;
                child.RelY = y;
                y += child.Height + gapY;
                maxRight = Math.Max(maxRight, x + child.Width);
                maxBottom = Math.Max(maxBottom, child.RelY + child.Height);
            }

            x += columnWidth + gapX;
        }

        width = Math.Max(0, maxRight - startX);
        height = Math.Max(0, maxBottom - startY);
        return true;
    }

    private static void ArrangeGrid(
        List<LayoutNode> nodes,
        int columns,
        double gapX,
        double gapY,
        double startX,
        double startY,
        out double width,
        out double height)
    {
        columns = Math.Max(1, Math.Min(columns, Math.Max(1, nodes.Count)));
        var columnWidths = new double[columns];
        var rowHeights = new List<double>();
        for (var index = 0; index < nodes.Count; index++)
        {
            var column = index % columns;
            var row = index / columns;
            columnWidths[column] = Math.Max(columnWidths[column], nodes[index].Width);
            while (rowHeights.Count <= row)
            {
                rowHeights.Add(0);
            }

            rowHeights[row] = Math.Max(rowHeights[row], nodes[index].Height);
        }

        var xOffsets = new double[columns];
        var cursor = startX;
        for (var column = 0; column < columns; column++)
        {
            xOffsets[column] = cursor;
            cursor += columnWidths[column] + gapX;
        }

        var maxRight = startX;
        var maxBottom = startY;
        var y = startY;
        for (var row = 0; row < rowHeights.Count; row++)
        {
            for (var column = 0; column < columns; column++)
            {
                var index = row * columns + column;
                if (index >= nodes.Count)
                {
                    break;
                }

                var child = nodes[index];
                child.RelX = xOffsets[column];
                child.RelY = y;
                maxRight = Math.Max(maxRight, child.RelX + child.Width);
                maxBottom = Math.Max(maxBottom, child.RelY + child.Height);
            }

            y += rowHeights[row] + gapY;
        }

        width = Math.Max(0, maxRight - startX);
        height = Math.Max(0, maxBottom - startY);
    }

    private static int GridColumns(int count) =>
        count <= 1 ? 1 : count <= 4 ? 2 : 3;

    private static List<(int From, int To)> CollectChildEdges(
        List<LayoutNode> children,
        LikeC4Model model)
    {
        var owner = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var index = 0; index < children.Count; index++)
        {
            MapDescendants(children[index], index, owner);
        }

        var edges = new List<(int From, int To)>();
        var seen = new HashSet<(int From, int To)>();
        foreach (var relationship in model.Relationships)
        {
            if (!owner.TryGetValue(relationship.From, out var from) ||
                !owner.TryGetValue(relationship.To, out var to) ||
                from == to)
            {
                continue;
            }

            if (seen.Add((from, to)))
            {
                edges.Add((from, to));
            }
        }

        return edges;
    }

    private static void MapDescendants(LayoutNode node, int owner, Dictionary<string, int> map)
    {
        map.TryAdd(node.Element.Id, owner);
        foreach (var child in node.Children)
        {
            MapDescendants(child, owner, map);
        }
    }

    private void Place(LayoutNode node, double baseX, double baseY)
    {
        node.X = baseX + node.RelX;
        node.Y = baseY + node.RelY;
        foreach (var child in node.Children)
        {
            Place(child, node.X, node.Y);
        }
    }

    private static void ApplyPositions(
        List<LayoutNode> nodes,
        IReadOnlyDictionary<string, (double X, double Y)> positions)
    {
        foreach (var node in nodes)
        {
            ApplyPositions(node, positions);
        }
    }

    private static void ApplyPositions(
        LayoutNode node,
        IReadOnlyDictionary<string, (double X, double Y)> positions)
    {
        if (positions.TryGetValue(node.Element.Id, out var position))
        {
            var dx = position.X - node.X;
            var dy = position.Y - node.Y;
            if (dx != 0 || dy != 0)
            {
                Shift(node, dx, dy);
            }
        }

        foreach (var child in node.Children)
        {
            ApplyPositions(child, positions);
        }
    }

    private static void Shift(LayoutNode node, double dx, double dy)
    {
        node.X += dx;
        node.Y += dy;
        foreach (var child in node.Children)
        {
            Shift(child, dx, dy);
        }
    }

    private static void ExpandBounds(List<LayoutNode> nodes, ref double width, ref double height)
    {
        foreach (var node in nodes)
        {
            ExpandBounds(node, ref width, ref height);
        }
    }

    private static void ExpandBounds(LayoutNode node, ref double width, ref double height)
    {
        width = Math.Max(width, node.X + node.Width + ScenePadding);
        height = Math.Max(height, node.Y + node.Height + ScenePadding);
        foreach (var child in node.Children)
        {
            ExpandBounds(child, ref width, ref height);
        }
    }

    private static void Flatten(
        LayoutNode node,
        List<LikeC4SceneNode> sceneNodes,
        string? parentId,
        int depth,
        double x,
        double y)
    {
        var element = node.Element;
        sceneNodes.Add(new LikeC4SceneNode(
            element,
            element.Id,
            element.Kind,
            element.DisplayTitle,
            element.Technology,
            element.Summary,
            element.Description,
            element.Tags,
            node.Details,
            parentId,
            depth,
            node.X,
            node.Y,
            node.Width,
            node.Height,
            node.Children.Count > 0,
            node.Tone,
            node.Shape,
            node.Border,
            node.Size));
        foreach (var child in node.Children)
        {
            Flatten(child, sceneNodes, element.Id, depth + 1, x, y);
        }
    }
}
