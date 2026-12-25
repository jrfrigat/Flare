namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4Reader
{
    private void ReadRelationship(string left, string? relationId)
    {
        string kind;
        string right;
        var reverse = false;
        if (IsSymbol("-") && IsSymbol("[", 1))
        {
            Advance();
            Advance();
            kind = ExpectIdentifier();
            ExpectSymbol("]");
            if (MatchSymbol("->"))
            {
                right = ParsePath();
            }
            else if (MatchSymbol("<-"))
            {
                right = ParsePath();
                reverse = true;
            }
            else if (IsSymbol("-") && IsSymbol(">", 1))
            {
                Advance();
                Advance();
                right = ParsePath();
            }
            else
            {
                throw Error("Expected '->' after the relationship kind.");
            }
        }
        else if (MatchSymbol("->"))
        {
            kind = "uses";
            right = ParsePath();
        }
        else if (MatchSymbol("<-"))
        {
            kind = "uses";
            right = ParsePath();
            reverse = true;
        }
        else
        {
            throw Error("Expected a relationship arrow.");
        }

        var label = Current.Kind == LikeC4TokenKind.String ? Advance().Text : null;
        var tags = new List<string>();
        string? description = null;
        string? notes = null;
        if (MatchSymbol("{"))
        {
            ReadRelationshipBody(tags, ref description, ref notes);
            MatchSymbol("}");
        }

        var from = reverse ? right : left;
        var to = reverse ? left : right;
        _relationships.Add(new LikeC4Relationship
        {
            From = from,
            To = to,
            Kind = kind,
            Label = label,
            Description = description,
            Tags = tags
        });
    }

    private void ReadRelationshipBody(List<string> tags, ref string? description, ref string? notes)
    {
        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (IsSymbol("#"))
            {
                ReadInlineTags(tags);
                continue;
            }

            if (Current.Kind == LikeC4TokenKind.Identifier)
            {
                var key = Advance().Text;
                if (IsSymbol("{"))
                {
                    if (key == "metadata")
                    {
                        var ignored = new Dictionary<string, string>();
                        ReadMetadata(ignored);
                    }
                    else
                    {
                        SkipBalancedBlock();
                    }

                    continue;
                }

                if (key == "tags")
                {
                    ReadTagList(tags);
                    continue;
                }

                var value = ReadValueToken();
                switch (key)
                {
                    case "description":
                        description = value;
                        break;
                    case "notes":
                        notes = value;
                        break;
                    default:
                        SkipLineRest();
                        break;
                }

                continue;
            }

            Advance();
        }
    }

    private void ReadInlineTags(List<string>? target = null)
    {
        while (IsSymbol("#"))
        {
            Advance();
            if (Current.Kind is LikeC4TokenKind.Identifier or LikeC4TokenKind.String)
            {
                var tag = Advance().Text;
                if (target is not null)
                {
                    target.Add(tag);
                }
            }
        }
    }

    private void ReadTagList(List<string> target)
    {
        if (MatchSymbol("["))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("]"))
            {
                if (Current.Kind is LikeC4TokenKind.Identifier or LikeC4TokenKind.String)
                {
                    target.Add(Advance().Text);
                }
                else
                {
                    Advance();
                }

                MatchSymbol(",");
            }

            MatchSymbol("]");
            return;
        }

        if (Current.Kind is LikeC4TokenKind.Identifier or LikeC4TokenKind.String)
        {
            target.Add(Advance().Text);
        }
    }

    private void ReadMetadata(Dictionary<string, string> target)
    {
        if (!MatchSymbol("{"))
        {
            return;
        }

        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (Current.Kind != LikeC4TokenKind.Identifier && Current.Kind != LikeC4TokenKind.String)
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

            target[key] = ReadValueToken();
        }

        MatchSymbol("}");
    }

    private string ParsePath()
    {
        if (Current.Kind != LikeC4TokenKind.Identifier && !IsSymbol("*"))
        {
            throw Error("Expected an identifier.");
        }

        var builder = new System.Text.StringBuilder(Advance().Text);
        while (IsSymbol("."))
        {
            Advance();
            if (Current.Kind == LikeC4TokenKind.Identifier || IsSymbol("*"))
            {
                builder.Append('.').Append(Advance().Text);
            }
            else
            {
                throw Error("Expected an identifier or '*' after '.'.");
            }
        }

        return builder.ToString();
    }

    private string ReadValueToken()
    {
        if (IsSymbol("#") && Peek(1).Kind is LikeC4TokenKind.Identifier or LikeC4TokenKind.String)
        {
            Advance();
            return "#" + Advance().Text;
        }

        if (IsSymbol("{") || IsSymbol("}"))
        {
            return string.Empty;
        }

        return Current.Kind == LikeC4TokenKind.End ? string.Empty : Advance().Text;
    }

    private void SkipStatement()
    {
        if (IsSymbol("{"))
        {
            SkipBalancedBlock();
            return;
        }

        var line = Current.Line;
        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (IsSymbol("{"))
            {
                SkipBalancedBlock();
                return;
            }

            if (Current.Line != line)
            {
                return;
            }

            if (IsSymbol(";"))
            {
                Advance();
                return;
            }

            Advance();
        }
    }

    private void SkipLineRest()
    {
        var line = Current.Line;
        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}") && Current.Line == line)
        {
            Advance();
        }
    }

    private void SkipBalancedBlock()
    {
        if (!MatchSymbol("{"))
        {
            return;
        }

        var depth = 1;
        while (Current.Kind != LikeC4TokenKind.End && depth > 0)
        {
            if (IsSymbol("{"))
            {
                depth++;
            }
            else if (IsSymbol("}"))
            {
                depth--;
            }

            Advance();
        }
    }
}
