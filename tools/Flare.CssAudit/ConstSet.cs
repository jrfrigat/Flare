using System.Text;
using System.Text.RegularExpressions;

namespace Flare.Tools.CssAudit;

/// <summary>
/// Constants parsed from the CssClasses partials: value -&gt; ALL declaring (nested class, field) pairs.
/// Keeping every declaration (not just the last) is what lets the audit report duplicate constants -
/// two <c>const</c>s that resolve to the same <c>"flare-x"</c> string, which the old value-keyed
/// dictionary silently collapsed.
/// </summary>
internal sealed class ConstSet
{
    private readonly Dictionary<string, List<(string Owner, string Field)>> _byValue = new(StringComparer.Ordinal);
    private readonly string _qualifier;

    /// <param name="qualifier">The <c>Css.*</c> holder these constants live under, used only to format
    /// location hints (e.g. <c>Css.Classes</c> for class names, <c>Css.Tokens</c> for token names).</param>
    public ConstSet(string qualifier = "Css.Classes") => _qualifier = qualifier;

    /// <summary>The distinct CSS-class values that have at least one constant.</summary>
    public IReadOnlyCollection<string> Values => _byValue.Keys;

    /// <summary>Total number of <c>const</c> declarations, counting duplicates separately.</summary>
    public int DeclarationCount => _byValue.Values.Sum(l => l.Count);

    public void Add(string value, string owner, string field) =>
        (_byValue.TryGetValue(value, out var list) ? list : _byValue[value] = new()).Add((owner, field));

    /// <summary>Every declaration as (Owner, Field, Value), so a caller can resolve an
    /// <c>Owner.Field</c> reference found in code back to the token name it stands for.</summary>
    public IEnumerable<(string Owner, string Field, string Value)> Declarations() =>
        _byValue.SelectMany(kv => kv.Value.Select(l => (l.Owner, l.Field, Value: kv.Key)));

    public string LocationOf(string value) =>
        _byValue.TryGetValue(value, out var locs) && locs.Count > 0
            ? $"{_qualifier}.{locs[0].Owner}.{locs[0].Field}" : "?";

    /// <summary>
    /// Values declared by MORE than one constant (redundant duplicates), each formatted as
    /// <c>flare-x  (Css.Classes.A.B, Css.Classes.C.D)</c> listing every declaration site.
    /// </summary>
    public IReadOnlyList<string> Duplicates =>
        _byValue.Where(kv => kv.Value.Count > 1)
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .Select(kv => $"{kv.Key}  ({string.Join(", ", kv.Value.Select(l => $"Css.Classes.{l.Owner}.{l.Field}"))})")
            .ToList();
}
