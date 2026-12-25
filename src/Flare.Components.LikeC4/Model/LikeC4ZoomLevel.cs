using Microsoft.Extensions.Localization;

namespace Flare.Components.LikeC4;

/// <summary>Describes one zoom level (detail band) of the LikeC4 viewer.</summary>
/// <param name="Id">Stable identifier of the level.</param>
/// <param name="Title">Button label of the level; the identifier is shown when omitted.</param>
/// <param name="MinZoom">Zoom factor from which the level becomes active.</param>
/// <param name="MaxDepth">Deepest element depth visible at the level; <see langword="null"/> shows every depth.</param>
/// <param name="TargetZoom">Zoom factor applied when the level is chosen; <see langword="null"/> derives it from the neighbouring levels.</param>
/// <param name="Compact">Whether node summary, technology and tags are hidden at the level.</param>
/// <param name="ShowEdgeLabels">Whether relationship labels are shown at the level.</param>
public sealed record LikeC4ZoomLevel(
    string Id,
    string? Title = null,
    double MinZoom = 0,
    int? MaxDepth = null,
    double? TargetZoom = null,
    bool Compact = false,
    bool ShowEdgeLabels = false);

internal static class LikeC4ZoomScale
{
    public static IReadOnlyList<LikeC4ZoomLevel> Default() => Create(
        LikeC4Strings.Overview,
        LikeC4Strings.Containers,
        LikeC4Strings.Components,
        LikeC4Strings.Details);

    public static IReadOnlyList<LikeC4ZoomLevel> Default(IStringLocalizer<LikeC4Strings> text) => Create(
        text["LikeC4_Overview"].Value,
        text["LikeC4_Containers"].Value,
        text["LikeC4_Components"].Value,
        text["LikeC4_Details"].Value);

    public static IReadOnlyList<LikeC4ZoomLevel> Normalize(IReadOnlyList<LikeC4ZoomLevel>? configured)
    {
        if (configured is not { Count: > 0 })
        {
            return Default();
        }

        var levels = new List<LikeC4ZoomLevel>(configured.Count);
        var position = 0;
        foreach (var level in configured)
        {
            if (level is null)
            {
                continue;
            }

            position++;
            var id = string.IsNullOrWhiteSpace(level.Id) ? $"level-{position}" : level.Id.Trim();
            var minZoom = double.IsFinite(level.MinZoom) && level.MinZoom > 0 ? level.MinZoom : 0;
            var maxDepth = level.MaxDepth is { } depth && depth >= 0 ? depth : (int?)null;
            var targetZoom = level.TargetZoom is { } target && double.IsFinite(target) && target > 0
                ? target
                : (double?)null;
            levels.Add(level with
            {
                Id = id,
                MinZoom = minZoom,
                MaxDepth = maxDepth,
                TargetZoom = targetZoom
            });
        }

        if (levels.Count == 0)
        {
            return Default();
        }

        levels.Sort((left, right) => left.MinZoom.CompareTo(right.MinZoom));
        return levels;
    }

    public static int ResolveIndex(IReadOnlyList<LikeC4ZoomLevel> levels, double zoom)
    {
        if (levels.Count == 0)
        {
            return 0;
        }

        var index = 0;
        for (var candidate = 1; candidate < levels.Count; candidate++)
        {
            if (zoom >= levels[candidate].MinZoom)
            {
                index = candidate;
            }
        }

        return index;
    }

    public static double TargetZoom(IReadOnlyList<LikeC4ZoomLevel> levels, int index)
    {
        if (index < 0 || index >= levels.Count)
        {
            return 0;
        }

        var level = levels[index];
        if (level.TargetZoom is { } explicitTarget)
        {
            return explicitTarget;
        }

        if (index == 0)
        {
            if (levels.Count > 1 && levels[1].MinZoom > level.MinZoom)
            {
                return 0;
            }

            return levels.Count > 1 ? levels[1].MinZoom * 0.85 : 0;
        }

        if (index + 1 < levels.Count)
        {
            var next = levels[index + 1].MinZoom;
            if (next > level.MinZoom)
            {
                return level.MinZoom + (next - level.MinZoom) * 0.5;
            }
        }

        return Math.Max(level.MinZoom + 0.2, 1.15);
    }

    public static bool IsDepthVisible(LikeC4ZoomLevel level, int depth) =>
        level.MaxDepth is not { } maxDepth || depth <= maxDepth;

    private static IReadOnlyList<LikeC4ZoomLevel> Create(
        string overview,
        string containers,
        string components,
        string details) =>
    [
        new("overview", overview, 0, MaxDepth: 0, Compact: true),
        new("containers", containers, 0.35, MaxDepth: 1),
        new("components", components, 0.6, MaxDepth: 2),
        new("details", details, 0.95, ShowEdgeLabels: true)
    ];
}
