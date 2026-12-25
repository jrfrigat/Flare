namespace Flare.Components.LikeC4;

/// <summary>Parses LikeC4 DSL source into an immutable <see cref="LikeC4Model"/>.</summary>
public static class LikeC4Parser
{
    /// <summary>Parses LikeC4 source text.</summary>
    /// <param name="source">The LikeC4 DSL text.</param>
    /// <returns>The parsed model.</returns>
    /// <exception cref="LikeC4ParseException">Thrown when the source is not valid LikeC4 text.</exception>
    public static LikeC4Model Parse(string source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new LikeC4Reader(LikeC4Lexer.Tokenize(source)).Read();
    }

    /// <summary>Parses LikeC4 source text without throwing on syntax errors.</summary>
    /// <param name="source">The LikeC4 DSL text.</param>
    /// <param name="model">The parsed model, when parsing succeeded.</param>
    /// <param name="error">The parse error message, when parsing failed.</param>
    /// <returns><see langword="true"/> when the source was parsed.</returns>
    public static bool TryParse(string source, out LikeC4Model? model, out string? error)
    {
        model = null;
        error = null;
        if (string.IsNullOrWhiteSpace(source))
        {
            error = "The LikeC4 source is empty.";
            return false;
        }

        try
        {
            model = Parse(source);
            return true;
        }
        catch (LikeC4ParseException exception)
        {
            error = exception.Message;
            return false;
        }
    }
}

internal sealed partial class LikeC4Reader
{
    private readonly List<LikeC4Token> _tokens;
    private readonly List<LikeC4ElementKindInfo> _elementKinds = [];
    private readonly List<LikeC4RelationshipKindInfo> _relationshipKinds = [];
    private readonly List<LikeC4TagInfo> _tags = [];
    private readonly List<LikeC4Element> _roots = [];
    private readonly List<LikeC4Relationship> _relationships = [];
    private readonly List<LikeC4View> _views = [];
    private readonly List<LikeC4DynamicView> _dynamicViews = [];
    private int _index;

    public LikeC4Reader(List<LikeC4Token> tokens) => _tokens = tokens;

    private LikeC4Token Current => _tokens[Math.Min(_index, _tokens.Count - 1)];

    private LikeC4Token Peek(int offset) => _tokens[Math.Min(_index + offset, _tokens.Count - 1)];

    private LikeC4Token Advance()
    {
        var token = Current;
        if (_index < _tokens.Count - 1)
        {
            _index++;
        }

        return token;
    }

    private bool IsSymbol(string text, int offset = 0) =>
        Peek(offset).Kind == LikeC4TokenKind.Symbol && Peek(offset).Text == text;

    private bool IsIdentifier(string text, int offset = 0) =>
        Peek(offset).Kind == LikeC4TokenKind.Identifier && Peek(offset).Text == text;

    private bool MatchSymbol(string text)
    {
        if (!IsSymbol(text))
        {
            return false;
        }

        Advance();
        return true;
    }

    private bool MatchIdentifier(string text)
    {
        if (!IsIdentifier(text))
        {
            return false;
        }

        Advance();
        return true;
    }

    private void ExpectSymbol(string text)
    {
        if (!MatchSymbol(text))
        {
            throw Error($"Expected '{text}'.");
        }
    }

    private string ExpectIdentifier()
    {
        if (Current.Kind != LikeC4TokenKind.Identifier)
        {
            throw Error("Expected an identifier.");
        }

        return Advance().Text;
    }

    private LikeC4ParseException Error(string message) =>
        new(message, Current.Line, Current.Column);

    public LikeC4Model Read()
    {
        while (Current.Kind != LikeC4TokenKind.End)
        {
            if (Current.Kind == LikeC4TokenKind.Identifier)
            {
                switch (Current.Text)
                {
                    case "specification":
                        Advance();
                        ReadSpecification();
                        continue;
                    case "model":
                        Advance();
                        ReadModel();
                        continue;
                    case "views":
                        Advance();
                        ReadViews();
                        continue;
                    case "view":
                    case "dynamic":
                        ReadViewItem();
                        continue;
                    case "import":
                    case "deployments":
                    case "globals":
                    case "extend":
                    case "metadata":
                        Advance();
                        SkipStatement();
                        continue;
                }
            }

            if (Current.Kind == LikeC4TokenKind.Symbol && Current.Text == "{")
            {
                SkipBalancedBlock();
                continue;
            }

            Advance();
        }

        return new LikeC4Model
        {
            Specification = new LikeC4Specification
            {
                Elements = _elementKinds,
                Relationships = _relationshipKinds,
                Tags = _tags
            },
            Elements = _roots,
            Relationships = _relationships,
            Views = _views,
            DynamicViews = _dynamicViews
        };
    }

    private void ReadModel()
    {
        if (!MatchSymbol("{"))
        {
            SkipStatement();
            return;
        }

        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            ReadModelStatement();
        }

        MatchSymbol("}");
    }

    private void ReadModelStatement()
    {
        if (Current.Kind != LikeC4TokenKind.Identifier)
        {
            if (Current.Kind == LikeC4TokenKind.Symbol && Current.Text == "#")
            {
                ReadInlineTags();
                return;
            }

            if (IsSymbol("{"))
            {
                SkipBalancedBlock();
                return;
            }

            Advance();
            return;
        }

        var start = _index;
        var first = ParsePath();
        if (IsSymbol("="))
        {
            Advance();
            if (Current.Kind == LikeC4TokenKind.Identifier && IsRelationStart(1))
            {
                var from = ParsePath();
                ReadRelationship(from, null);
                return;
            }

            if (Current.Kind == LikeC4TokenKind.Identifier)
            {
                var kind = Advance().Text;
                _roots.Add(ReadElementDefinition(null, first, kind));
                return;
            }

            throw Error("Expected an element kind or relationship.");
        }

        if (IsRelationStart(0))
        {
            ReadRelationship(first, null);
            return;
        }

        _index = start;
        Advance();
        SkipStatement();
    }

    private bool IsRelationStart(int offset)
    {
        if (IsSymbol("->", offset) || IsSymbol("<-", offset))
        {
            return true;
        }

        return IsSymbol("-", offset) && IsSymbol("[", offset + 1);
    }

    private LikeC4Element ReadElementDefinition(string? prefix, string localId, string kind)
    {
        var fullId = string.IsNullOrEmpty(prefix) ? localId : prefix + "." + localId;
        var inlineTitle = Current.Kind == LikeC4TokenKind.String ? Advance().Text : null;
        var draft = new ElementDraft(kind);
        if (MatchSymbol("{"))
        {
            ReadElementBody(fullId, draft);
            MatchSymbol("}");
        }

        return new LikeC4Element
        {
            Id = fullId,
            Kind = kind,
            Title = draft.Title ?? inlineTitle,
            Technology = draft.Technology,
            Summary = draft.Summary,
            Description = draft.Description,
            Tags = draft.Tags,
            Metadata = draft.Metadata,
            Children = draft.Children
        };
    }

    private void ReadElementBody(string parentId, ElementDraft draft)
    {
        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (IsSymbol("#"))
            {
                ReadInlineTags(draft.Tags);
                continue;
            }

            if (Current.Kind != LikeC4TokenKind.Identifier)
            {
                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                }
                else
                {
                    Advance();
                }

                continue;
            }

            var key = Current.Text;
            if (IsSymbol("=", 1))
            {
                Advance();
                Advance();
                var nestedKind = ExpectIdentifier();
                var nested = ReadElementDefinition(parentId, key, nestedKind);
                draft.Children.Add(nested);
                continue;
            }

            Advance();
            if (IsSymbol("{"))
            {
                if (key == "metadata")
                {
                    ReadMetadata(draft.Metadata);
                }
                else
                {
                    SkipBalancedBlock();
                }

                continue;
            }

            switch (key)
            {
                case "technology":
                    draft.Technology = ReadValueToken();
                    break;
                case "summary":
                    draft.Summary = ReadValueToken();
                    break;
                case "title":
                    draft.Title = ReadValueToken();
                    break;
                case "description":
                    draft.Description = ReadValueToken();
                    break;
                case "tags":
                    ReadTagList(draft.Tags);
                    break;
                default:
                    SkipLineRest();
                    break;
            }
        }
    }


    private sealed class ElementDraft(string kind)
    {
        public string Kind { get; } = kind;
        public string? Title { get; set; }
        public string? Technology { get; set; }
        public string? Summary { get; set; }
        public string? Description { get; set; }
        public List<string> Tags { get; } = [];
        public Dictionary<string, string> Metadata { get; } = new(StringComparer.OrdinalIgnoreCase);
        public List<LikeC4Element> Children { get; } = [];
    }
}
