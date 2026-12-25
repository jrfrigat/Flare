namespace Flare.Components.LikeC4;

internal sealed record LikeC4SceneNode(
    LikeC4Element Element,
    string Id,
    string Kind,
    string Title,
    string? Technology,
    string? Summary,
    string? Description,
    IReadOnlyList<string> Tags,
    IReadOnlyList<LikeC4Element> Details,
    string? ParentId,
    int Depth,
    double X,
    double Y,
    double Width,
    double Height,
    bool IsContainer,
    string Tone,
    string Shape,
    string Border,
    string Size);

internal sealed record LikeC4SceneEdge(
    int Index,
    int StepIndex,
    bool IsFlowStep,
    string FromId,
    string ToId,
    string Kind,
    string? Label,
    string? Description,
    IReadOnlyList<string> Tags,
    string Tone,
    string Line,
    int Depth,
    string Path,
    double LabelX,
    double LabelY);

internal sealed record LikeC4SceneLegendEntry(
    string Kind,
    string Label,
    bool IsElement,
    string Tone,
    string? Line,
    string? Shape);

internal sealed record LikeC4Scene(
    LikeC4Model Model,
    LikeC4View? View,
    LikeC4DynamicView? Flow)
{
    public double Width { get; init; }

    public double Height { get; init; }

    /// <summary>Gets the focused element identifier when the scene is a connections projection.</summary>
    public string? FocusId { get; init; }

    public IReadOnlyList<LikeC4SceneNode> Nodes { get; init; } = [];

    public IReadOnlyList<LikeC4SceneEdge> Edges { get; init; } = [];

    public IReadOnlyList<LikeC4SceneLegendEntry> Legend { get; init; } = [];

    public static LikeC4Scene Empty(LikeC4Model model) => new(model, null, null);
}
