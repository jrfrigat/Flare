namespace Flare.Components.LikeC4;

internal sealed partial class LikeC4Reader
{
    private void ReadViews()
    {
        if (!MatchSymbol("{"))
        {
            SkipStatement();
            return;
        }

        while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
        {
            if (IsIdentifier("view") || IsIdentifier("dynamic"))
            {
                ReadViewItem();
                continue;
            }

            SkipStatement();
        }

        MatchSymbol("}");
    }

    private void ReadViewItem()
    {
        if (IsIdentifier("dynamic"))
        {
            Advance();
            MatchIdentifier("view");
            var dynamicId = ExpectIdentifier();
            ReadDynamicView(dynamicId);
            return;
        }

        if (!MatchIdentifier("view"))
        {
            SkipStatement();
            return;
        }

        var id = ExpectIdentifier();
        string? of = null;
        if (MatchIdentifier("of"))
        {
            of = ParsePath();
        }

        var title = default(string);
        var description = default(string);
        var includeAll = false;
        var include = new List<string>();
        var exclude = new List<string>();
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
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

                var key = Advance().Text;
                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                switch (key)
                {
                    case "title":
                        title = ReadValueToken();
                        break;
                    case "description":
                        description = ReadValueToken();
                        break;
                    case "include":
                        ReadViewPatterns(ref includeAll, include);
                        break;
                    case "exclude":
                        ReadViewPatterns(ref includeAll, exclude);
                        break;
                    default:
                        SkipLineRest();
                        break;
                }
            }

            MatchSymbol("}");
        }

        _views.Add(new LikeC4View
        {
            Id = id,
            Title = title,
            Description = description,
            Of = of,
            IncludeAll = includeAll || include.Count == 0,
            Include = include,
            Exclude = exclude
        });
    }

    private void ReadViewPatterns(ref bool includeAll, List<string>? patterns)
    {
        if (IsSymbol("*"))
        {
            Advance();
            if (patterns is not null && patterns.Count == 0)
            {
                includeAll = true;
            }

            return;
        }

        do
        {
            if (IsSymbol("#"))
            {
                Advance();
                if (Current.Kind is LikeC4TokenKind.Identifier or LikeC4TokenKind.String)
                {
                    patterns?.Add("#" + Advance().Text);
                }
                else
                {
                    break;
                }
            }
            else if (Current.Kind == LikeC4TokenKind.Identifier || IsSymbol("*"))
            {
                patterns?.Add(ParsePath());
            }
            else
            {
                break;
            }
        }
        while (MatchSymbol(","));
    }

    private void ReadDynamicView(string id)
    {
        var title = default(string);
        var description = default(string);
        var steps = new List<LikeC4DynamicStep>();
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (IsIdentifier("title"))
                {
                    Advance();
                    title = ReadValueToken();
                    continue;
                }

                if (IsIdentifier("description"))
                {
                    Advance();
                    description = ReadValueToken();
                    continue;
                }

                if (IsIdentifier("include") || IsIdentifier("exclude") || IsIdentifier("autoLayout"))
                {
                    Advance();
                    SkipLineRest();
                    continue;
                }

                if (IsIdentifier("style") && IsSymbol("{", 1))
                {
                    Advance();
                    SkipBalancedBlock();
                    continue;
                }

                if (Current.Kind == LikeC4TokenKind.Identifier || IsSymbol("*"))
                {
                    if (IsSymbol("{"))
                    {
                        SkipBalancedBlock();
                        continue;
                    }

                    if (Current.Kind == LikeC4TokenKind.Identifier && IsSymbol(":", 1))
                    {
                        Advance();
                        Advance();
                    }

                    if (TryReadDynamicStep(out var step))
                    {
                        steps.Add(step);
                    }
                    else
                    {
                        Advance();
                        SkipStatement();
                    }

                    continue;
                }

                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                Advance();
            }

            MatchSymbol("}");
        }

        _dynamicViews.Add(new LikeC4DynamicView
        {
            Id = id,
            Title = title,
            Description = description,
            Steps = steps
        });
    }

    private bool TryReadDynamicStep(out LikeC4DynamicStep step)
    {
        step = default!;
        var save = _index;
        if (Current.Kind != LikeC4TokenKind.Identifier)
        {
            return false;
        }

        var left = ParsePath();
        var reverse = false;
        if (MatchSymbol("->"))
        {
            reverse = false;
        }
        else if (MatchSymbol("<-"))
        {
            reverse = true;
        }
        else if (IsSymbol("-") && IsSymbol("[", 1))
        {
            Advance();
            Advance();
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("]"))
            {
                Advance();
            }

            MatchSymbol("]");
            if (MatchSymbol("->"))
            {
                reverse = false;
            }
            else if (MatchSymbol("<-"))
            {
                reverse = true;
            }
            else if (IsSymbol("-") && IsSymbol(">", 1))
            {
                Advance();
                Advance();
            }
            else
            {
                _index = save;
                return false;
            }
        }
        else
        {
            _index = save;
            return false;
        }

        if (Current.Kind != LikeC4TokenKind.Identifier)
        {
            _index = save;
            return false;
        }

        var right = ParsePath();
        var label = Current.Kind == LikeC4TokenKind.String ? Advance().Text : null;
        string? notes = null;
        if (MatchSymbol("{"))
        {
            while (Current.Kind != LikeC4TokenKind.End && !IsSymbol("}"))
            {
                if (IsIdentifier("notes") || IsIdentifier("description"))
                {
                    Advance();
                    notes = ReadValueToken();
                    continue;
                }

                if (IsSymbol("#"))
                {
                    ReadInlineTags();
                    continue;
                }

                if (IsSymbol("{"))
                {
                    SkipBalancedBlock();
                    continue;
                }

                Advance();
            }

            MatchSymbol("}");
        }

        step = new LikeC4DynamicStep(reverse ? right : left, reverse ? left : right, label, notes);
        return true;
    }
}
