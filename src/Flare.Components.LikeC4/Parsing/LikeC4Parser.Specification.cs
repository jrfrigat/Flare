namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4Reader
{
    private void ReadSpecification()
    {
        if (!MatchSymbol("{"))
        {
            SkipStatement();
            return;
        }

        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (IsIdentifier("element"))
            {
                Advance();
                var id = ExpectIdentifier();
                ReadElementKind(id);
                continue;
            }

            if (IsIdentifier("relationship"))
            {
                Advance();
                var id = ExpectIdentifier();
                ReadRelationshipKind(id);
                continue;
            }

            if (IsIdentifier("tag"))
            {
                Advance();
                var id = ExpectIdentifier();
                ReadTagKind(id);
                continue;
            }

            SkipStatement();
        }

        MatchSymbol("}");
    }

    private void ReadElementKind(string id)
    {
        string? title = null;
        string? technology = null;
        LikeC4Style? style = null;
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (IsIdentifier("style") && IsSymbol("{", 1))
                {
                    Advance();
                    style = ReadStyle();
                    continue;
                }

                if (Current.Kind != LikeC4TokenKind.Identifier)
                {
                    Advance();
                    continue;
                }

                var key = Advance().Text;
                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                var value = ReadValueToken();
                switch (key)
                {
                    case "title":
                    case "notation":
                        title = value;
                        break;
                    case "technology":
                        technology = value;
                        break;
                    default:
                        SkipLineRest();
                        break;
                }
            }

            MatchSymbol("}");
        }

        _elementKinds.Add(new LikeC4ElementKindInfo(id, title, technology, style));
    }

    private void ReadRelationshipKind(string id)
    {
        string? title = null;
        string? technology = null;
        string? line = null;
        string? color = null;
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (Current.Kind != LikeC4TokenKind.Identifier)
                {
                    Advance();
                    continue;
                }

                var key = Advance().Text;
                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                var value = ReadValueToken();
                switch (key)
                {
                    case "title":
                    case "notation":
                        title = value;
                        break;
                    case "technology":
                        technology = value;
                        break;
                    case "line":
                        line = value;
                        break;
                    case "color":
                        color = value;
                        break;
                    default:
                        SkipLineRest();
                        break;
                }
            }

            MatchSymbol("}");
        }

        _relationshipKinds.Add(new LikeC4RelationshipKindInfo(id, title, technology, line, color));
    }

    private void ReadTagKind(string id)
    {
        string? color = null;
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (IsIdentifier("color"))
                {
                    Advance();
                    color = ReadValueToken();
                    continue;
                }

                SkipStatement();
            }

            MatchSymbol("}");
        }

        _tags.Add(new LikeC4TagInfo(id, color));
    }

    private LikeC4Style ReadStyle()
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (Current.Kind != LikeC4TokenKind.Identifier)
                {
                    Advance();
                    continue;
                }

                var key = Advance().Text;
                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                values[key] = ReadValueToken();
            }

            MatchSymbol("}");
        }

        return new LikeC4Style
        {
            Color = values.GetValueOrDefault("color"),
            Shape = values.GetValueOrDefault("shape"),
            Size = values.GetValueOrDefault("size"),
            Border = values.GetValueOrDefault("border"),
            Line = values.GetValueOrDefault("line"),
            Opacity = values.GetValueOrDefault("opacity")
        };
    }

}
