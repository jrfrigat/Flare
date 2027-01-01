using System.Text;
using System.Text.RegularExpressions;

namespace Flare.Components;

// Inline Markdown rendering (emphasis, code spans, links and images).
public static partial class MarkdownParser
{
    #region Inline Rendering

    // Emphasis and link bodies recurse through here rather than being encoded flat, so a construct
    // nested in another is parsed: `code` inside **bold** is the common one, and it is what technical
    // prose is written in. Recursion is safe on both counts - every span it consumes is strictly shorter
    // than its parent, and literal text still reaches HtmlEncode on the fallback path below, so nesting
    // cannot smuggle raw markup through.
    private static string RenderInline(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        // Process inline elements in order of precedence (longest patterns first)
        var result = new StringBuilder();
        int pos = 0;

        while (pos < text.Length)
        {
            // Image: ![alt](src)
            if (pos < text.Length - 1 && text[pos] == '!' && text[pos + 1] == '[')
            {
                int end = TryMatchImageOrLink(text, pos + 1, out var inner, out var href);
                if (end > pos)
                {
                    var safeSrc = IsImageSrcSafe(href) ? href : string.Empty;
                    result.Append($"<img alt=\"{HtmlEncode(inner)}\" src=\"{HtmlEncode(safeSrc)}\">");
                    pos = end;
                    continue;
                }
            }

            // Link: [text](url)
            if (text[pos] == '[')
            {
                int end = TryMatchImageOrLink(text, pos, out var linkText, out var href);
                if (end > pos)
                {
                    result.Append($"<a href=\"{HtmlEncode(href)}\" target=\"_blank\" rel=\"noopener noreferrer\">{RenderInline(linkText)}</a>");
                    pos = end;
                    continue;
                }
            }

            // Inline code: `code`
            if (text[pos] == '`')
            {
                int close = text.IndexOf('`', pos + 1);
                if (close > pos)
                {
                    result.Append($"<code>{HtmlEncode(text[(pos + 1)..close])}</code>");
                    pos = close + 1;
                    continue;
                }
            }

            // Bold+Italic: ***text*** or ___text___
            if (pos + 2 < text.Length &&
                ((text[pos] == '*' && text[pos + 1] == '*' && text[pos + 2] == '*') ||
                 (text[pos] == '_' && text[pos + 1] == '_' && text[pos + 2] == '_')))
            {
                char marker = text[pos];
                string tag3 = new string(marker, 3);
                int close = text.IndexOf(tag3, pos + 3, StringComparison.Ordinal);
                if (close > pos)
                {
                    result.Append($"<strong><em>{RenderInline(text[(pos + 3)..close])}</em></strong>");
                    pos = close + 3;
                    continue;
                }
            }

            // Bold: **text** or __text__
            if (pos + 1 < text.Length &&
                ((text[pos] == '*' && text[pos + 1] == '*') ||
                 (text[pos] == '_' && text[pos + 1] == '_')))
            {
                char marker = text[pos];
                string tag2 = new string(marker, 2);
                int close = text.IndexOf(tag2, pos + 2, StringComparison.Ordinal);
                if (close > pos)
                {
                    result.Append($"<strong>{RenderInline(text[(pos + 2)..close])}</strong>");
                    pos = close + 2;
                    continue;
                }
            }

            // Italic: *text* or _text_
            if (text[pos] == '*' || text[pos] == '_')
            {
                char marker = text[pos];
                int close = text.IndexOf(marker, pos + 1);
                if (close > pos)
                {
                    result.Append($"<em>{RenderInline(text[(pos + 1)..close])}</em>");
                    pos = close + 1;
                    continue;
                }
            }

            result.Append(HtmlEncode(text[pos].ToString()));
            pos++;
        }

        return result.ToString();
    }

    /// <summary>
    /// Tries to match [text](url) starting at <paramref name="start"/>.
    /// Returns the position after the closing ')' on success, or <paramref name="start"/> on failure.
    /// </summary>
    private static int TryMatchImageOrLink(string text, int start, out string inner, out string href)
    {
        inner = string.Empty;
        href = string.Empty;

        int bracketClose = text.IndexOf(']', start + 1);
        if (bracketClose < 0) return start;
        if (bracketClose + 1 >= text.Length || text[bracketClose + 1] != '(') return start;

        int parenClose = text.IndexOf(')', bracketClose + 2);
        if (parenClose < 0) return start;

        inner = text[(start + 1)..bracketClose];
        href = text[(bracketClose + 2)..parenClose];
        return parenClose + 1;
    }

    #endregion
}
