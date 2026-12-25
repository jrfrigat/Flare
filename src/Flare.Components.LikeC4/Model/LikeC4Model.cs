namespace Flare.Components.LikeC4;

/// <summary>Describes the notation declared in the <c>specification</c> block of a LikeC4 model.</summary>
public sealed record LikeC4Specification
{
    /// <summary>Gets the declared element kinds.</summary>
    public IReadOnlyList<LikeC4ElementKindInfo> Elements { get; init; } = [];

    /// <summary>Gets the declared relationship kinds.</summary>
    public IReadOnlyList<LikeC4RelationshipKindInfo> Relationships { get; init; } = [];

    /// <summary>Gets the declared tags.</summary>
    public IReadOnlyList<LikeC4TagInfo> Tags { get; init; } = [];
}

/// <summary>Describes one element kind declared by a LikeC4 specification.</summary>
/// <param name="Id">The kind identifier used by model elements.</param>
/// <param name="Title">The human-readable notation or title, when declared.</param>
/// <param name="Technology">The technology caption, when declared.</param>
/// <param name="Style">The visual style hints, when declared.</param>
public sealed record LikeC4ElementKindInfo(
    string Id,
    string? Title = null,
    string? Technology = null,
    LikeC4Style? Style = null);

/// <summary>Describes one relationship kind declared by a LikeC4 specification.</summary>
/// <param name="Id">The kind identifier used by relationships.</param>
/// <param name="Title">The human-readable notation or title, when declared.</param>
/// <param name="Technology">The technology caption, when declared.</param>
/// <param name="Line">The line style: <c>solid</c>, <c>dashed</c> or <c>dotted</c>.</param>
/// <param name="Color">The color role name, when declared.</param>
public sealed record LikeC4RelationshipKindInfo(
    string Id,
    string? Title = null,
    string? Technology = null,
    string? Line = null,
    string? Color = null);

/// <summary>Describes one tag declared by a LikeC4 specification.</summary>
/// <param name="Id">The tag identifier without the leading hash.</param>
/// <param name="Color">The color role name, when declared.</param>
public sealed record LikeC4TagInfo(string Id, string? Color = null);

/// <summary>Describes visual style hints parsed from a LikeC4 <c>style</c> block.</summary>
public sealed record LikeC4Style
{
    /// <summary>Gets the color role name, such as <c>primary</c>, <c>amber</c> or <c>green</c>.</summary>
    public string? Color { get; init; }

    /// <summary>Gets the shape hint, such as <c>queue</c>, <c>cylinder</c>, <c>rectangle</c> or <c>component</c>.</summary>
    public string? Shape { get; init; }

    /// <summary>Gets the size hint, such as <c>large</c> or <c>small</c>.</summary>
    public string? Size { get; init; }

    /// <summary>Gets the border style hint, such as <c>dashed</c> or <c>dotted</c>.</summary>
    public string? Border { get; init; }

    /// <summary>Gets the line style hint.</summary>
    public string? Line { get; init; }

    /// <summary>Gets the opacity hint, when declared.</summary>
    public string? Opacity { get; init; }
}

/// <summary>Describes one element of a LikeC4 model, including nested elements.</summary>
public sealed record LikeC4Element
{
    /// <summary>Gets the fully qualified element identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the element kind identifier.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the display title, when declared.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the technology caption, when declared.</summary>
    public string? Technology { get; init; }

    /// <summary>Gets the one-line summary, when declared.</summary>
    public string? Summary { get; init; }

    /// <summary>Gets the free-form description, when declared; lines may be paragraphs or <c>-</c> list items.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tags attached to the element without the leading hash.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];

    /// <summary>Gets the metadata key-value pairs attached to the element.</summary>
    public IReadOnlyDictionary<string, string> Metadata { get; init; } = EmptyMetadata;

    private static readonly Dictionary<string, string> EmptyMetadata = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Gets the nested child elements.</summary>
    public IReadOnlyList<LikeC4Element> Children { get; init; } = [];

    /// <summary>Gets the element label: <see cref="Title"/> when present, otherwise <see cref="Id"/>.</summary>
    public string DisplayTitle => string.IsNullOrWhiteSpace(Title) ? Id : Title;
}

/// <summary>Describes one directed relationship of a LikeC4 model.</summary>
public sealed record LikeC4Relationship
{
    /// <summary>Gets the source element identifier.</summary>
    public required string From { get; init; }

    /// <summary>Gets the target element identifier.</summary>
    public required string To { get; init; }

    /// <summary>Gets the relationship kind identifier.</summary>
    public required string Kind { get; init; }

    /// <summary>Gets the relationship label, when declared.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the relationship description, when declared.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the tags attached to the relationship without the leading hash.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];
}

/// <summary>Describes a static LikeC4 view.</summary>
public sealed record LikeC4View
{
    /// <summary>Gets the view identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the view title, when declared.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the view description, when declared.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the element the view is scoped to (<c>of</c>), when present.</summary>
    public string? Of { get; init; }

    /// <summary>Gets whether the view includes every element (<c>include *</c>).</summary>
    public bool IncludeAll { get; init; } = true;

    /// <summary>Gets explicit include patterns, when the view does not include everything.</summary>
    public IReadOnlyList<string> Include { get; init; } = [];

    /// <summary>Gets explicit exclude patterns.</summary>
    public IReadOnlyList<string> Exclude { get; init; } = [];
}

/// <summary>Describes a LikeC4 dynamic view - a named flow through the model.</summary>
public sealed record LikeC4DynamicView
{
    /// <summary>Gets the flow identifier.</summary>
    public required string Id { get; init; }

    /// <summary>Gets the flow title, when declared.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the flow description, when declared.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the ordered flow steps.</summary>
    public IReadOnlyList<LikeC4DynamicStep> Steps { get; init; } = [];
}

/// <summary>Describes one step of a LikeC4 dynamic view.</summary>
/// <param name="From">The source element identifier.</param>
/// <param name="To">The target element identifier.</param>
/// <param name="Label">The step caption.</param>
/// <param name="Notes">Additional notes shown with the step, when declared.</param>
public sealed record LikeC4DynamicStep(
    string From,
    string To,
    string? Label = null,
    string? Notes = null);

/// <summary>Describes a parsed LikeC4 architecture model.</summary>
public sealed record LikeC4Model
{
    /// <summary>Gets the parsed specification.</summary>
    public LikeC4Specification Specification { get; init; } = new();

    /// <summary>Gets the root elements of the model.</summary>
    public IReadOnlyList<LikeC4Element> Elements { get; init; } = [];

    /// <summary>Gets the model relationships.</summary>
    public IReadOnlyList<LikeC4Relationship> Relationships { get; init; } = [];

    /// <summary>Gets the static views declared in the model.</summary>
    public IReadOnlyList<LikeC4View> Views { get; init; } = [];

    /// <summary>Gets the dynamic views (flows) declared in the model.</summary>
    public IReadOnlyList<LikeC4DynamicView> DynamicViews { get; init; } = [];

    /// <summary>Finds an element anywhere in the model by its fully qualified identifier.</summary>
    /// <param name="id">The element identifier.</param>
    /// <returns>The element, or <see langword="null"/> when it does not exist.</returns>
    public LikeC4Element? FindElement(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return null;
        }

        foreach (var root in Elements)
        {
            if (FindIn(root, id) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private static LikeC4Element? FindIn(LikeC4Element element, string id)
    {
        if (string.Equals(element.Id, id, StringComparison.Ordinal))
        {
            return element;
        }

        foreach (var child in element.Children)
        {
            if (FindIn(child, id) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}

/// <summary>Selects what kind of item of the map is selected.</summary>
public enum LikeC4SelectionKind
{
    /// <summary>Nothing is selected.</summary>
    None,

    /// <summary>An element card or container is selected; <see cref="LikeC4Selection.Id"/> holds its identifier.</summary>
    Element,

    /// <summary>A relationship is selected; <see cref="LikeC4Selection.Index"/> holds its relationship index.</summary>
    Relationship,

    /// <summary>A dynamic view step is selected; <see cref="LikeC4Selection.Index"/> holds its step index.</summary>
    DynamicStep
}

/// <summary>Describes the current selection of the LikeC4 viewer.</summary>
/// <param name="Kind">The selected item kind.</param>
/// <param name="Id">The element identifier for <see cref="LikeC4SelectionKind.Element"/>.</param>
/// <param name="Index">The relationship or step index for the indexed selection kinds.</param>
public sealed record LikeC4Selection(
    LikeC4SelectionKind Kind = LikeC4SelectionKind.None,
    string? Id = null,
    int Index = -1)
{
    /// <summary>Gets the empty selection.</summary>
    public static LikeC4Selection None { get; } = new();
}
