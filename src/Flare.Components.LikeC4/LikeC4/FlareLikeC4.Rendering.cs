using System.Globalization;
using System.Text;
using Flare.Components.LikeC4;
using Flare.Css;
using Microsoft.AspNetCore.Components;

namespace Flare.Components;

/// <summary>Glyphs the viewer draws as text. Kept as escapes so the source stays ASCII.</summary>
internal static class LikeC4Glyphs
{
    /// <summary>Directed relationship arrow.</summary>
    public const string Arrow = "\u2192";
    /// <summary>Description bullet.</summary>
    public const string Bullet = "\u2022";
    /// <summary>Inline separator.</summary>
    public const string Dash = "\u2014";
    /// <summary>Aggregate count separator.</summary>
    public const string Times = "\u00D7";
}

public partial class FlareLikeC4
{
    private static readonly IReadOnlyList<LikeC4Relationship> NoRelationships = [];
    private static readonly IReadOnlyList<LikeC4DynamicView> NoFlows = [];
    private readonly record struct DescriptionLine(bool IsBullet, string Text);
    private string? _descriptionKey;
    private IReadOnlyList<DescriptionLine> _descriptionLines = [];

    private string SceneStyle =>
        FormattableString.Invariant($"width:{_scene.Width:0.##}px;height:{_scene.Height:0.##}px");

    private string SceneWidth => _scene.Width.ToString("0.##", CultureInfo.InvariantCulture);

    private string SceneHeight => _scene.Height.ToString("0.##", CultureInfo.InvariantCulture);

    private string ZoomPercent => string.Format(FormattingCulture, "{0:0}%", _zoom * 100);

    private string ViewportLabel => string.IsNullOrWhiteSpace(AriaLabel) ? Text["LikeC4_AriaLabel"].Value : AriaLabel!;

    private string EmptyLabel => string.IsNullOrWhiteSpace(EmptyText) ? Text["LikeC4_Empty"].Value : EmptyText!;

    private bool LegendVisible => _legendVisible && _scene.Legend.Count > 0;

    private bool HasDetails =>
        ShowDetails && (SelectedNode is not null || SelectedEdge is not null || ActiveFlow is not null);

    private bool HasFocus => !string.IsNullOrWhiteSpace(_focusId);

    private bool CanGoBack => _focusHistory.Count > 0;

    private LikeC4Element? FocusElement => HasFocus ? FindElement(_focusId!) : null;

    private string FocusLabel => LikeC4Strings.FocusTitle(
        FocusElement?.DisplayTitle ?? _focusId ?? string.Empty,
        Text,
        FormattingCulture);

    private LikeC4ZoomLevel CurrentLevel => _levels[Math.Clamp(_levelIndex, 0, _levels.Count - 1)];

    private string ZoomThresholds => _zoomThresholds;

    private static string LevelTitle(LikeC4ZoomLevel level) =>
        string.IsNullOrWhiteSpace(level.Title) ? level.Id : level.Title!;

    private bool IsDepthHidden(int depth) =>
        _levels.Count > 0 && !LikeC4ZoomScale.IsDepthVisible(CurrentLevel, depth);

    private bool IsLevelLabel(LikeC4SceneNode node) =>
        _focusId is null &&
        CurrentLevel.MaxDepth is { } maxDepth &&
        node.Depth == maxDepth &&
        !IsDepthHidden(node.Depth);

    private LikeC4DynamicView? ActiveFlow => _activeFlow;

    private LikeC4SceneNode? SelectedNode =>
        _selection.Kind == LikeC4SelectionKind.Element &&
        _selection.Id is { Length: > 0 } id &&
        _nodeById.TryGetValue(id, out var node)
            ? node
            : null;

    private LikeC4SceneEdge? SelectedEdge => _selectedEdge;

    private string ViewSelectValue => _viewId ?? _activeView?.Id ?? string.Empty;

    private string FlowSelectValue => _flowId ?? string.Empty;

    private string NodeClass(LikeC4SceneNode node)
    {
        var builder = new StringBuilder(Css.Classes.LikeC4.Node.Length + 64);
        builder.Append(Css.Classes.LikeC4.Node);
        if (node.IsContainer)
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.NodeContainer);
        }

        if (IsDepthHidden(node.Depth))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.LevelHidden);
        }

        if (CurrentLevel.Compact)
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.LevelCompact);
        }

        if (_selection.Kind == LikeC4SelectionKind.Element &&
            string.Equals(_selection.Id, node.Id, StringComparison.Ordinal))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.NodeSelected);
        }
        else if (_relatedNodes.Contains(node.Id))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.NodeRelated);
        }

        if (HasTag(node.Tags, "dead"))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.NodeDead);
        }

        return builder.ToString();
    }

    private static string NodeStyle(LikeC4SceneNode node) =>
        FormattableString.Invariant(
            $"left:{node.X:0.##}px;top:{node.Y:0.##}px;width:{node.Width:0.##}px;height:{node.Height:0.##}px");

    private string EdgeClass(LikeC4SceneEdge edge)
    {
        var builder = new StringBuilder(Css.Classes.LikeC4.Edge.Length + 64);
        builder.Append(Css.Classes.LikeC4.Edge);
        if (IsEdgeActive(edge))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeActive);
        }
        else if (IsEdgeDimmed(edge))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeDimmed);
        }

        if (ActiveFlow is not null && edge.IsFlowStep)
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeFlow);
        }

        if (HasTag(edge.Tags, "dead"))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeDead);
        }

        if (IsDepthHidden(edge.Depth))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.LevelHidden);
        }

        return builder.ToString();
    }

    private string EdgeLabelClass(LikeC4SceneEdge edge)
    {
        var builder = new StringBuilder(Css.Classes.LikeC4.EdgeLabel.Length + 48);
        builder.Append(Css.Classes.LikeC4.EdgeLabel);
        if (IsEdgeActive(edge) || (ActiveFlow is not null && edge.IsFlowStep))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeLabelActive);
        }

        if (CurrentLevel.ShowEdgeLabels)
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.EdgeLabelVisible);
        }

        if (IsDepthHidden(edge.Depth))
        {
            builder.Append(' ').Append(Css.Classes.LikeC4.LevelHidden);
        }

        return builder.ToString();
    }

    private static string EdgeLabelTransform(LikeC4SceneEdge edge) =>
        FormattableString.Invariant($"translate({edge.LabelX:0.##} {edge.LabelY:0.##})");

    private string MarkerUrl(LikeC4SceneEdge edge) => $"url(#{MarkerId(edge.Tone)})";

    private string MarkerId(string tone) => $"{_arrowMarkerPrefix}-{tone}";

    private bool IsEdgeActive(LikeC4SceneEdge edge)
    {
        if (_selection.Kind == LikeC4SelectionKind.Relationship)
        {
            return _selection.Index == edge.Index;
        }

        if (_selection.Kind == LikeC4SelectionKind.DynamicStep)
        {
            return edge.IsFlowStep && edge.StepIndex == _selection.Index;
        }

        if (_selection.Kind == LikeC4SelectionKind.Element && _selection.Id is { Length: > 0 } selected)
        {
            return string.Equals(edge.FromId, selected, StringComparison.Ordinal) ||
                   string.Equals(edge.ToId, selected, StringComparison.Ordinal);
        }

        return ActiveFlow is not null && edge.IsFlowStep;
    }

    private bool IsEdgeDimmed(LikeC4SceneEdge edge)
    {
        if (IsEdgeActive(edge))
        {
            return false;
        }

        if (_selection.Kind != LikeC4SelectionKind.None)
        {
            return true;
        }

        return ActiveFlow is not null && !edge.IsFlowStep;
    }

    private bool IsFlowStepActive(int stepIndex)
    {
        if (_selection.Kind == LikeC4SelectionKind.DynamicStep && _selection.Index == stepIndex)
        {
            return true;
        }

        return SelectedEdge is { IsFlowStep: true } edge && edge.StepIndex == stepIndex;
    }

    private static bool HasTag(IReadOnlyList<string> tags, string tag)
    {
        for (var index = 0; index < tags.Count; index++)
        {
            if (string.Equals(tags[index], tag, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    private string KindLabel(string kind) => _styles.ElementLegendLabel(kind);

    private string RelationshipKindLabel(string kind) => _styles.RelationshipLegendLabel(kind);

    private string TagTone(string tag) => _styles.TagTone(tag) ?? "muted";

    private LikeC4Element? FindElement(string id) =>
        _elementById.TryGetValue(id, out var element) ? element : null;

    private string ElementTitle(string id) => FindElement(id)?.DisplayTitle ?? id;

    private IReadOnlyList<LikeC4Relationship> Outgoing(string id) =>
        _outgoing.TryGetValue(id, out var list) ? list : NoRelationships;

    private IReadOnlyList<LikeC4Relationship> Incoming(string id) =>
        _incoming.TryGetValue(id, out var list) ? list : NoRelationships;

    private IReadOnlyList<LikeC4DynamicView> FlowsUsing(string elementId) =>
        _flowsByElement.TryGetValue(elementId, out var flows) ? flows : NoFlows;

    private IReadOnlyList<DescriptionLine> DescriptionLines(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return [];
        }

        if (string.Equals(_descriptionKey, description, StringComparison.Ordinal))
        {
            return _descriptionLines;
        }

        var result = new List<DescriptionLine>();
        var lines = description.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n');
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("- ", StringComparison.Ordinal))
            {
                result.Add(new DescriptionLine(true, line[2..].Trim()));
            }
            else
            {
                result.Add(new DescriptionLine(false, line));
            }
        }

        _descriptionKey = description;
        _descriptionLines = result;
        return result;
    }

    private string EdgeTitle(LikeC4SceneEdge edge) =>
        $"{ElementTitle(edge.FromId)} {LikeC4Glyphs.Arrow} {ElementTitle(edge.ToId)}";

    private string RelatedElementTitle(LikeC4Relationship relationship, bool outgoing) =>
        ElementTitle(outgoing ? relationship.To : relationship.From);

    private string RelatedElementId(LikeC4Relationship relationship, bool outgoing) =>
        outgoing ? relationship.To : relationship.From;
}
