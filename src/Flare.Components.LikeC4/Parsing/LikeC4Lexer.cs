using System.Text;

namespace Flare.Components.LikeC4;

internal enum LikeC4TokenKind
{
    Identifier,
    String,
    Number,
    Symbol,
    End
}

internal readonly record struct LikeC4Token(
    LikeC4TokenKind Kind,
    string Text,
    int Line,
    int Column);

/// <summary>Reports a LikeC4 syntax error with its source position.</summary>
public sealed class LikeC4ParseException : Exception
{
    /// <summary>Creates a parse error.</summary>
    /// <param name="message">The error message.</param>
    /// <param name="line">The one-based source line.</param>
    /// <param name="column">The one-based source column.</param>
    public LikeC4ParseException(string message, int line, int column)
        : base($"{message} (line {line}, column {column})")
    {
        Line = line;
        Column = column;
    }

    /// <summary>Gets the one-based source line.</summary>
    public int Line { get; }

    /// <summary>Gets the one-based source column.</summary>
    public int Column { get; }
}

internal static class LikeC4Lexer
{
    public static List<LikeC4Token> Tokenize(string source)
    {
        var tokens = new List<LikeC4Token>();
        var index = 0;
        var line = 1;
        var column = 1;
        while (index < source.Length)
        {
            var character = source[index];
            if (character == '\r')
            {
                index++;
                continue;
            }

            if (character == '\n')
            {
                index++;
                line++;
                column = 1;
                continue;
            }

            if (char.IsWhiteSpace(character))
            {
                index++;
                column++;
                continue;
            }

            if (character == '/' && index + 1 < source.Length && source[index + 1] == '/')
            {
                while (index < source.Length && source[index] != '\n')
                {
                    index++;
                    column++;
                }

                continue;
            }

            if (character == '/' && index + 1 < source.Length && source[index + 1] == '*')
            {
                index += 2;
                column += 2;
                while (index + 1 < source.Length && !(source[index] == '*' && source[index + 1] == '/'))
                {
                    if (source[index] == '\n')
                    {
                        line++;
                        column = 1;
                        index++;
                    }
                    else
                    {
                        index++;
                        column++;
                    }
                }

                if (index + 1 < source.Length)
                {
                    index += 2;
                    column += 2;
                }

                continue;
            }

            if (character == '\'')
            {
                var tokenLine = line;
                var tokenColumn = column;
                var triple = index + 2 < source.Length && source[index + 1] == '\'' && source[index + 2] == '\'';
                index += triple ? 3 : 1;
                column += triple ? 3 : 1;
                var builder = new StringBuilder();
                while (index < source.Length)
                {
                    if (triple)
                    {
                        if (index + 2 < source.Length && source[index] == '\'' && source[index + 1] == '\'' && source[index + 2] == '\'')
                        {
                            index += 3;
                            column += 3;
                            break;
                        }
                    }

                    var current = source[index];
                    if (!triple && current == '\'')
                    {
                        index++;
                        column++;
                        break;
                    }

                    if (current == '\\' && index + 1 < source.Length && !triple)
                    {
                        var escaped = source[index + 1];
                        builder.Append(escaped switch
                        {
                            'n' => '\n',
                            'r' => '\r',
                            't' => '\t',
                            _ => escaped
                        });
                        index += 2;
                        column += 2;
                        continue;
                    }

                    if (current == '\n')
                    {
                        line++;
                        column = 1;
                        index++;
                        builder.Append('\n');
                        continue;
                    }

                    builder.Append(current);
                    index++;
                    column++;
                }

                tokens.Add(new LikeC4Token(
                    LikeC4TokenKind.String,
                    triple ? NormalizeTriple(builder.ToString()) : builder.ToString(),
                    tokenLine,
                    tokenColumn));
                continue;
            }

            if (character == '"')
            {
                var tokenLine = line;
                var tokenColumn = column;
                index++;
                column++;
                var builder = new StringBuilder();
                while (index < source.Length && source[index] != '"')
                {
                    if (source[index] == '\\' && index + 1 < source.Length)
                    {
                        builder.Append(source[index + 1]);
                        index += 2;
                        column += 2;
                        continue;
                    }

                    if (source[index] == '\n')
                    {
                        line++;
                        column = 1;
                    }
                    else
                    {
                        column++;
                    }

                    builder.Append(source[index]);
                    index++;
                }

                if (index < source.Length)
                {
                    index++;
                    column++;
                }

                tokens.Add(new LikeC4Token(LikeC4TokenKind.String, builder.ToString(), tokenLine, tokenColumn));
                continue;
            }

            if (char.IsAsciiLetter(character) || character == '_')
            {
                var start = index;
                var tokenLine = line;
                var tokenColumn = column;
                while (index < source.Length && (char.IsAsciiLetterOrDigit(source[index]) || source[index] == '_'))
                {
                    index++;
                    column++;
                }

                tokens.Add(new LikeC4Token(
                    LikeC4TokenKind.Identifier,
                    source[start..index],
                    tokenLine,
                    tokenColumn));
                continue;
            }

            if (char.IsAsciiDigit(character))
            {
                var start = index;
                var tokenLine = line;
                var tokenColumn = column;
                while (index < source.Length && char.IsAsciiDigit(source[index]))
                {
                    index++;
                    column++;
                }

                if (index + 1 < source.Length && source[index] == '.' && char.IsAsciiDigit(source[index + 1]))
                {
                    index++;
                    column++;
                    while (index < source.Length && char.IsAsciiDigit(source[index]))
                    {
                        index++;
                        column++;
                    }
                }

                tokens.Add(new LikeC4Token(
                    LikeC4TokenKind.Number,
                    source[start..index],
                    tokenLine,
                    tokenColumn));
                continue;
            }

            var symbolLine = line;
            var symbolColumn = column;
            if (index + 1 < source.Length)
            {
                var pair = source.Substring(index, 2);
                if (pair is "->" or "<-" or "=>")
                {
                    tokens.Add(new LikeC4Token(LikeC4TokenKind.Symbol, pair, symbolLine, symbolColumn));
                    index += 2;
                    column += 2;
                    continue;
                }
            }

            tokens.Add(new LikeC4Token(
                LikeC4TokenKind.Symbol,
                character.ToString(),
                symbolLine,
                symbolColumn));
            index++;
            column++;
        }

        tokens.Add(new LikeC4Token(LikeC4TokenKind.End, string.Empty, line, column));
        return tokens;
    }

    private static string NormalizeTriple(string value)
    {
        var lines = value.Replace("\r", string.Empty, StringComparison.Ordinal).Split('\n');
        var indent = int.MaxValue;
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var count = 0;
            while (count < line.Length && char.IsWhiteSpace(line[count]))
            {
                count++;
            }

            indent = Math.Min(indent, count);
        }

        if (indent == int.MaxValue)
        {
            indent = 0;
        }

        for (var index = 0; index < lines.Length; index++)
        {
            lines[index] = lines[index].Length >= indent ? lines[index][indent..] : string.Empty;
        }

        return string.Join('\n', lines).Trim('\n', ' ', '\t');
    }
}
