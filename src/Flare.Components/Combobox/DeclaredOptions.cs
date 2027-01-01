using System.ComponentModel;
using System.Text;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;

// Declarative <option> parsing reads the child-content render tree. RenderTree types are framework-internal
// (BL0006); the use is deliberate and self-contained to this file. This helper is NOT part of the guarded
// pure engine (it consumes a RenderFragment); it is a shell-side ingest that feeds the engine a plain list.
// TValue is unconstrained (the option value type can be anything); the label-map keys are always the
// non-null converted values (Add skips nulls), so the notnull-key warning (CS8714) is not reachable.
#pragma warning disable BL0006
#pragma warning disable CS8714

namespace Flare.Components.Combobox;

/// <summary>The values and labels parsed from declarative <c>&lt;option&gt;</c> child content.</summary>
/// <typeparam name="TValue">The option value type.</typeparam>
public sealed class DeclaredOptionSet<TValue>
{
    private readonly HashSet<TValue> _disabled;

    internal DeclaredOptionSet(List<TValue> values, Dictionary<TValue, string> labels, HashSet<TValue> disabled)
    {
        Values = values;
        Labels = labels;
        _disabled = disabled;
    }

    /// <summary>The parsed option values, in declaration order.</summary>
    public IReadOnlyList<TValue> Values { get; }

    /// <summary>Maps a parsed value to its declared label text.</summary>
    public IReadOnlyDictionary<TValue, string> Labels { get; }

    /// <summary>Whether any declarative option was parsed.</summary>
    public bool Any => Values.Count > 0;

    /// <summary>
    /// Whether the option was declared <c>disabled</c> - visible in the list, but not selectable and
    /// skipped by the arrow keys, which is the same thing <c>ItemDisabled</c> says for the data-driven
    /// path. An option not declared here is not disabled by this set.
    /// </summary>
    /// <param name="value">The parsed option value to ask about.</param>
    public bool IsDisabled(TValue value) => value is not null && _disabled.Contains(value);
}

/// <summary>
/// Parses declarative <c>&lt;option value="..."&gt;Label&lt;/option&gt;</c> child markup into a value list
/// for the select family, replacing the previous regex scan. Dynamic options compile to element frames
/// (walked directly); static markup compiles to one raw-HTML markup frame (scanned by a forward-only
/// tokenizer that correctly skips <c>&gt;</c> inside quoted attribute values). A value that fails
/// <see cref="TypeConverter"/> conversion is skipped and reported to an optional warning sink - it is never
/// coerced to <c>default</c>, so a bad <c>&lt;option value="abc"&gt;</c> on an <c>int</c> select can no
/// longer masquerade as <c>0</c>. For typed correctness use the data-driven <c>Items</c> path; declarative
/// options remain a convenience for string/enum values.
/// </summary>
public static class DeclaredOptions
{
    /// <summary>
    /// Parses <paramref name="content"/> and returns <c>null</c> when it declares no option, so that a
    /// caller can treat "declares nothing" and "has no child content" alike. Presence of a fragment does
    /// not mean options were declared: a wrapper component that writes <c>@ChildContent</c> between the
    /// tags compiles to a non-null fragment even when its own caller supplied no children, so a source
    /// chosen on <c>content is not null</c> silently discards the data-driven item list.
    /// </summary>
    /// <typeparam name="TValue">The option value type.</typeparam>
    /// <param name="content">The child content holding <c>&lt;option&gt;</c> markup, or null.</param>
    /// <param name="comparer">Equality used to key the label map.</param>
    /// <param name="onWarning">Optional sink for a skipped, non-convertible option value.</param>
    public static DeclaredOptionSet<TValue>? ParseOrNull<TValue>(
        RenderFragment? content,
        IEqualityComparer<TValue>? comparer = null,
        Action<string>? onWarning = null)
    {
        if (content is null) return null;
        var parsed = Parse(content, comparer, onWarning);
        return parsed.Any ? parsed : null;
    }

    /// <summary>Parses <paramref name="content"/> into option values and labels.</summary>
    /// <typeparam name="TValue">The option value type.</typeparam>
    /// <param name="content">The child content holding <c>&lt;option&gt;</c> markup, or null.</param>
    /// <param name="comparer">Equality used to key the label map.</param>
    /// <param name="onWarning">Optional sink for a skipped, non-convertible option value.</param>
    public static DeclaredOptionSet<TValue> Parse<TValue>(
        RenderFragment? content,
        IEqualityComparer<TValue>? comparer = null,
        Action<string>? onWarning = null)
    {
        if (content is null) return EmptySet<TValue>(comparer);
        var builder = new RenderTreeBuilder();
        try
        {
            content(builder);
            return ParseFrames(builder.GetFrames(), comparer, onWarning);
        }
        finally
        {
            ((IDisposable)builder).Dispose();
        }
    }

    internal static DeclaredOptionSet<TValue>? ParseOrNullCached<TValue>(
        RenderFragment? content,
        ref DeclaredOptionsCache<TValue>? cache,
        IEqualityComparer<TValue>? comparer = null,
        Action<string>? onWarning = null)
    {
        cache ??= new DeclaredOptionsCache<TValue>();
        return cache.GetOrParse(content, comparer, onWarning);
    }

    private static DeclaredOptionSet<TValue> EmptySet<TValue>(IEqualityComparer<TValue>? comparer)
    {
        var eq = comparer ?? EqualityComparer<TValue>.Default;
        return new DeclaredOptionSet<TValue>(new List<TValue>(), new Dictionary<TValue, string>(eq), new HashSet<TValue>(eq));
    }

    private static DeclaredOptionSet<TValue> ParseFrames<TValue>(
        ArrayRange<RenderTreeFrame> range,
        IEqualityComparer<TValue>? comparer,
        Action<string>? onWarning)
    {
        var values = new List<TValue>();
        var eq = comparer ?? EqualityComparer<TValue>.Default;
        var labels = new Dictionary<TValue, string>(eq);
        var disabled = new HashSet<TValue>(eq);

        void Add(string? rawValue, string labelText, bool isDisabled)
        {
            var raw = rawValue ?? labelText;
            if (!TryConvert<TValue>(raw, out var converted) || converted is null)
            {
                onWarning?.Invoke($"<option value=\"{raw}\"> is not a valid {typeof(TValue).Name}; option skipped.");
                return;
            }
            values.Add(converted);
            labels[converted] = labelText;
            if (isDisabled) disabled.Add(converted);
        }

        var frames = range.Array;
        for (var i = 0; i < range.Count; i++)
        {
            ref readonly var frame = ref frames[i];

            if (frame.FrameType == RenderTreeFrameType.Markup)
            {
                ScanMarkup(frame.MarkupContent, Add);
                continue;
            }

            if (frame.FrameType != RenderTreeFrameType.Element ||
                !string.Equals(frame.ElementName, "option", StringComparison.OrdinalIgnoreCase))
                continue;

            string? optionValue = null;
            var optionDisabled = false;
            var label = new StringBuilder();
            var end = i + frame.ElementSubtreeLength;
            for (var j = i + 1; j < end; j++)
            {
                ref readonly var child = ref frames[j];
                if (child.FrameType == RenderTreeFrameType.Attribute)
                {
                    if (string.Equals(child.AttributeName, "value", StringComparison.OrdinalIgnoreCase))
                        optionValue = child.AttributeValue?.ToString();
                    else if (string.Equals(child.AttributeName, "disabled", StringComparison.OrdinalIgnoreCase))
                        optionDisabled = IsTruthyAttribute(child.AttributeValue);
                }
                else if (child.FrameType is RenderTreeFrameType.Text or RenderTreeFrameType.Markup)
                {
                    label.Append(child.TextContent);
                }
            }
            i = end - 1;
            Add(optionValue, label.ToString().Trim(), optionDisabled);
        }

        return new DeclaredOptionSet<TValue>(values, labels, disabled);
    }

    // A rendered child fragment is recreated as a delegate on every parent render, so reference equality
    // never detects an unchanged set. Render into a builder and compare the frames with the last parse
    // instead: an unchanged declarative list then costs one pooled render and no allocation of option
    // strings, lists or dictionaries, and a changed one is parsed again exactly as before.
    private static bool FramesEqual(ArrayRange<RenderTreeFrame> range, RenderTreeFrame[] snapshot)
    {
        if (range.Count != snapshot.Length) return false;
        var frames = range.Array;
        for (var i = 0; i < range.Count; i++)
        {
            ref readonly var a = ref frames[i];
            ref readonly var b = ref snapshot[i];
            if (a.FrameType != b.FrameType) return false;
            switch (a.FrameType)
            {
                case RenderTreeFrameType.Markup:
                    if (!string.Equals(a.MarkupContent, b.MarkupContent, StringComparison.Ordinal)) return false;
                    break;
                case RenderTreeFrameType.Text:
                    if (!string.Equals(a.TextContent, b.TextContent, StringComparison.Ordinal)) return false;
                    break;
                case RenderTreeFrameType.Element:
                    if (!string.Equals(a.ElementName, b.ElementName, StringComparison.Ordinal)) return false;
                    break;
                case RenderTreeFrameType.Attribute:
                    if (!string.Equals(a.AttributeName, b.AttributeName, StringComparison.Ordinal)
                        || !Equals(a.AttributeValue, b.AttributeValue)) return false;
                    break;
            }
        }
        return true;
    }

    internal sealed class DeclaredOptionsCache<TValue>
    {
        private RenderTreeFrame[]? _snapshot;
        private DeclaredOptionSet<TValue>? _result;
        private IEqualityComparer<TValue>? _comparer;
        private bool _parsed;

        public DeclaredOptionSet<TValue>? GetOrParse(
            RenderFragment? content,
            IEqualityComparer<TValue>? comparer = null,
            Action<string>? onWarning = null)
        {
            if (content is null)
            {
                _snapshot = null;
                _result = null;
                _parsed = false;
                return null;
            }

            var builder = new RenderTreeBuilder();
            DeclaredOptionSet<TValue>? parsed;
            try
            {
                content(builder);
                var range = builder.GetFrames();
                if (_parsed && ReferenceEquals(_comparer, comparer)
                    && _snapshot is not null && FramesEqual(range, _snapshot))
                    return _result;
                parsed = ParseFrames(range, comparer, onWarning);
                var snapshot = new RenderTreeFrame[range.Count];
                if (range.Count > 0) Array.Copy(range.Array, snapshot, range.Count);
                _snapshot = snapshot;
                _comparer = comparer;
            }
            finally
            {
                ((IDisposable)builder).Dispose();
            }
            _result = parsed.Any ? parsed : null;
            _parsed = true;
            return _result;
        }
    }

    /// <summary>
    /// Whether a boolean HTML attribute counts as set. Presence alone means true - that is what
    /// <c>&lt;option disabled&gt;</c> is - and Blazor hands a bare attribute through as <c>true</c>, as
    /// an empty string, or as its own name. Only an explicit <c>false</c> turns it off, which is the
    /// spelling a caller reaches for when the flag is bound to a variable.
    /// </summary>
    private static bool IsTruthyAttribute(object? attributeValue) => attributeValue switch
    {
        null => true,
        bool b => b,
        string s => !string.Equals(s, "false", StringComparison.OrdinalIgnoreCase),
        _ => true,
    };

    // Forward-only scan for <option ...>label</option> in a raw HTML string. Attribute values are read
    // quote-aware so a '>' inside value="a>b" does not end the tag early (the regex could not do this).
    private static void ScanMarkup(string? html, Action<string?, string, bool> add)
    {
        if (string.IsNullOrEmpty(html)) return;
        int i = 0, n = html.Length;
        while (i < n)
        {
            var open = html.IndexOf("<option", i, StringComparison.OrdinalIgnoreCase);
            if (open < 0) break;
            var p = open + 7;
            if (p < n && !(char.IsWhiteSpace(html[p]) || html[p] == '>' || html[p] == '/'))
            {
                i = p; // e.g. <optiongroup - not an <option> tag
                continue;
            }

            string? value = null;
            var isDisabled = false;
            var selfClose = false;
            while (p < n && html[p] != '>')
            {
                while (p < n && char.IsWhiteSpace(html[p])) p++;
                if (p >= n || html[p] == '>') break;
                if (html[p] == '/') { selfClose = true; p++; continue; }

                var nameStart = p;
                while (p < n && html[p] != '=' && html[p] != '>' && html[p] != '/' && !char.IsWhiteSpace(html[p])) p++;
                var name = html.Substring(nameStart, p - nameStart);

                string? attrVal = null;
                while (p < n && char.IsWhiteSpace(html[p])) p++;
                if (p < n && html[p] == '=')
                {
                    p++;
                    while (p < n && char.IsWhiteSpace(html[p])) p++;
                    if (p < n && (html[p] == '"' || html[p] == '\''))
                    {
                        var q = html[p++];
                        var vs = p;
                        while (p < n && html[p] != q) p++;
                        attrVal = html.Substring(vs, p - vs);
                        if (p < n) p++;
                    }
                    else
                    {
                        var vs = p;
                        while (p < n && !char.IsWhiteSpace(html[p]) && html[p] != '>') p++;
                        attrVal = html.Substring(vs, p - vs);
                    }
                }
                if (string.Equals(name, "value", StringComparison.OrdinalIgnoreCase)) value = attrVal;
                // Bare in raw markup (`<option disabled>`) it has no value at all, which is the usual
                // spelling and still means true.
                else if (string.Equals(name, "disabled", StringComparison.OrdinalIgnoreCase))
                    isDisabled = IsTruthyAttribute(attrVal);
            }
            if (p < n && html[p] == '>') p++;

            if (selfClose)
            {
                add(value, string.Empty, isDisabled);
                i = p;
                continue;
            }

            var close = html.IndexOf("</option>", p, StringComparison.OrdinalIgnoreCase);
            var inner = close < 0 ? html[p..] : html.Substring(p, close - p);
            add(value, StripTags(inner), isDisabled);
            i = close < 0 ? n : close + 9;
        }
    }

    // Removes any nested tags, decodes entities and trims - the option's visible label text.
    private static string StripTags(string inner)
    {
        if (inner.IndexOf('<') < 0)
            return System.Net.WebUtility.HtmlDecode(inner).Trim();

        var sb = new StringBuilder(inner.Length);
        var inTag = false;
        foreach (var c in inner)
        {
            if (c == '<') inTag = true;
            else if (c == '>') inTag = false;
            else if (!inTag) sb.Append(c);
        }
        return System.Net.WebUtility.HtmlDecode(sb.ToString()).Trim();
    }

    // Converts an <option> string value to TValue (identity for string; TypeConverter otherwise).
    // Returns false on failure so the caller can skip (never coerce to default).
    private static bool TryConvert<TValue>(string raw, out TValue? value)
    {
        if (typeof(TValue) == typeof(string))
        {
            value = (TValue)(object)raw;
            return true;
        }
        var target = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue);
        try
        {
            var converter = InvariantConverter.For(target);
            if (converter.CanConvertFrom(typeof(string)))
            {
                value = (TValue?)converter.ConvertFromInvariantString(raw);
                return value is not null;
            }
        }
        catch (Exception ex) when (ex is FormatException or InvalidOperationException or NotSupportedException or ArgumentException)
        {
            // fall through to the skip path
        }
        value = default;
        return false;
    }
}

#pragma warning restore CS8714
#pragma warning restore BL0006
