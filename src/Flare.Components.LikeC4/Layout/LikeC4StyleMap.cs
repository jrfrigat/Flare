using System.Text;

namespace Flare.Components.LikeC4;

internal sealed class LikeC4StyleResolver
{
    private readonly Dictionary<string, LikeC4ElementKindInfo> _elements =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, LikeC4RelationshipKindInfo> _relationships =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, LikeC4TagInfo> _tags =
        new(StringComparer.OrdinalIgnoreCase);

    public LikeC4StyleResolver(LikeC4Model model)
    {
        foreach (var kind in model.Specification.Elements)
        {
            _elements.TryAdd(kind.Id, kind);
        }

        foreach (var kind in model.Specification.Relationships)
        {
            _relationships.TryAdd(kind.Id, kind);
        }

        foreach (var tag in model.Specification.Tags)
        {
            _tags.TryAdd(tag.Id, tag);
        }
    }

    public (string Tone, string Shape, string Border, string Size) ResolveElement(string kind)
    {
        _elements.TryGetValue(kind, out var info);
        var style = info?.Style;
        return (
            NormalizeTone(style?.Color) ?? DefaultElementTone(kind),
            NormalizeShape(style?.Shape, kind),
            NormalizeBorder(style?.Border, kind),
            NormalizeSize(style?.Size, kind));
    }

    public (string Tone, string Line) ResolveRelationship(string kind)
    {
        _relationships.TryGetValue(kind, out var info);
        var tone = NormalizeTone(info?.Color) ?? DefaultRelationshipTone(kind);
        var line = NormalizeLine(info?.Line) ?? DefaultRelationshipLine(kind);
        return (tone, line);
    }

    public string ElementLegendLabel(string kind) =>
        _elements.TryGetValue(kind, out var info) && !string.IsNullOrWhiteSpace(info.Title)
            ? info.Title!
            : kind;

    public string RelationshipLegendLabel(string kind) =>
        _relationships.TryGetValue(kind, out var info) && !string.IsNullOrWhiteSpace(info.Title)
            ? info.Title!
            : kind;

    public string? TagTone(string tag) =>
        _tags.TryGetValue(tag, out var info) ? NormalizeTone(info.Color) : null;

    private static string? NormalizeTone(string? color)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return null;
        }

        var tone = color.Trim().TrimStart('#').ToLowerInvariant();
        return tone switch
        {
            "primary" => "primary",
            "secondary" => "secondary",
            "tertiary" or "indigo" or "purple" or "violet" => "tertiary",
            "info" or "sky" or "blue" or "cyan" or "teal" => "sky",
            "success" or "green" => "success",
            "warning" or "amber" or "gold" or "yellow" or "orange" => "warning",
            "error" or "red" or "pink" => "error",
            "muted" or "gray" or "grey" or "neutral" => "muted",
            _ => "muted"
        };
    }

    private static string NormalizeShape(string? shape, string kind)
    {
        if (!string.IsNullOrWhiteSpace(shape))
        {
            var clean = Sanitize(shape);
            if (clean.Length > 0)
            {
                return clean;
            }
        }

        return kind.Trim().ToLowerInvariant() switch
        {
            "queue" => "queue",
            "database" => "cylinder",
            "idp" => "rectangle",
            "module" => "module",
            "service" => "service",
            "externalservice" or "external" or "system" => "external",
            "serviceinterface" or "interface" => "interface",
            _ => "card"
        };
    }

    private static string NormalizeBorder(string? border, string kind)
    {
        if (!string.IsNullOrWhiteSpace(border))
        {
            var clean = border.Trim().ToLowerInvariant();
            if (clean is "dashed" or "dotted" or "solid")
            {
                return clean;
            }
        }

        return kind.Equals("module", StringComparison.OrdinalIgnoreCase) ? "dashed" : "solid";
    }

    private static string NormalizeSize(string? size, string kind)
    {
        if (!string.IsNullOrWhiteSpace(size))
        {
            var clean = size.Trim().ToLowerInvariant();
            if (clean is "small" or "large" or "normal")
            {
                return clean;
            }
        }

        return kind.Equals("service", StringComparison.OrdinalIgnoreCase) ? "large" : "normal";
    }

    private static string? NormalizeLine(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        return line.Trim().ToLowerInvariant() switch
        {
            "dashed" => "dashed",
            "dotted" => "dotted",
            "solid" => "solid",
            _ => "solid"
        };
    }

    private static string DefaultElementTone(string kind) => kind.Trim().ToLowerInvariant() switch
    {
        "database" or "table" or "repository" => "success",
        "schema" or "module" or "column" => "muted",
        "dbview" or "view" or "controller" or "client" => "sky",
        "procedure" or "listener" or "sender" or "queue" => "warning",
        "function" or "processor" or "component" => "tertiary",
        "service" => "primary",
        "externalservice" or "external" or "system" => "muted",
        "serviceinterface" or "interface" or "idp" => "error",
        "scheduler" => "tertiary",
        _ => "sky"
    };

    private static string DefaultRelationshipTone(string kind) => kind.Trim().ToLowerInvariant() switch
    {
        "reads" or "foreignkey" or "sql" => "success",
        "writes" or "jms" or "schedule" => "warning",
        "calls" => "tertiary",
        "uses" or "references" or "http" => "sky",
        "call" or "owns" => "muted",
        "auth" => "error",
        _ => "muted"
    };

    private static string DefaultRelationshipLine(string kind) => kind.Trim().ToLowerInvariant() switch
    {
        "jms" or "writes" or "auth" or "foreignkey" or "owns" => "dashed",
        "call" or "schedule" => "dotted",
        _ => "solid"
    };

    private static string Sanitize(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var character in value.Trim())
        {
            if (char.IsAsciiLetterOrDigit(character) || character == '_' || character == '-')
            {
                builder.Append(char.ToLowerInvariant(character));
            }
        }

        return builder.ToString();
    }
}
