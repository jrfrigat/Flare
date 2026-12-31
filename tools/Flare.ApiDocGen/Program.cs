using Flare.ApiDocGen;
using System.Globalization;
using System.Reflection;

// Usage: Flare.ApiDocGen <outputFile.g.cs> [probeDirectory] [--markdown <outputDirectory>]
// Emits a generated C# registry of Flare component API docs for Flare.Gallery and, optionally,
// a portable Markdown reference split into component and enum pages.

// Constructors and parameter getters can resolve localized defaults. Use the resource fallback
// culture so the generated reference does not depend on the developer's or CI runner's locale.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;

var remainingArgs = new List<string>();
string? markdownOutputDirectory = null;
for (var i = 0; i < args.Length; i++)
{
    if (args[i] != "--markdown")
    {
        remainingArgs.Add(args[i]);
        continue;
    }

    if (markdownOutputDirectory is not null || ++i >= args.Length || string.IsNullOrWhiteSpace(args[i]))
        throw new ArgumentException("Use --markdown exactly once followed by an output directory.");

    markdownOutputDirectory = args[i];
}

if (remainingArgs.Count > 2)
    throw new ArgumentException("Usage: Flare.ApiDocGen <outputFile.g.cs> [probeDirectory] [--markdown <outputDirectory>]");

var outputPath = remainingArgs.Count > 0
    ? remainingArgs[0]
    : Path.Combine(AppContext.BaseDirectory, "ComponentApiRegistry.g.cs");

var probeDir = remainingArgs.Count > 1 ? remainingArgs[1] : AppContext.BaseDirectory;

Console.WriteLine($"[ApiDocGen] Probing assemblies in: {probeDir}");

var assemblies = LoadFlareAssemblies(probeDir);
Console.WriteLine($"[ApiDocGen] Loaded {assemblies.Count} Flare assemblies.");

var docs = new XmlDocReader();
// Filesystem enumeration order is not a contract and differs between Windows and Linux.
// Keep the committed registry byte-for-byte reproducible in CI and on developer machines.
docs.Load(Directory.EnumerateFiles(probeDir, "Flare.*.xml")
    .OrderBy(path => path, StringComparer.Ordinal));

var extractor = new ComponentExtractor(docs);
var components = new List<ComponentDoc>();
var enums = new List<EnumDoc>();

Type? baseComponentType = null;

foreach (var assembly in assemblies)
{
    foreach (var type in SafeGetTypes(assembly).OrderBy(type => type.FullName, StringComparer.Ordinal))
    {
        if (ComponentExtractor.IsComponent(type))
        {
            components.Add(extractor.Extract(type));
            baseComponentType ??= FindBaseComponent(type);
        }
        else if (ComponentExtractor.IsDocumentableEnum(type))
        {
            enums.Add(extractor.ExtractEnum(type));
        }
    }
}

// Document the shared base class itself so inheritance links resolve to a real page.
if (baseComponentType is not null)
    components.Add(extractor.Extract(baseComponentType));

// De-duplicate (umbrella + component assemblies can surface the same type) by full name.
components = components
    .GroupBy(c => c.FullName)
    .Select(g => g.First())
    .ToList();

// Build inheritance children: which components derive from each documented type.
var componentNames = new HashSet<string>(components.Select(c => c.Name), StringComparer.Ordinal);
var derived = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
foreach (var component in components)
{
    foreach (var baseName in component.Inherits)
    {
        // A closed or open generic base (FlareField<string>, FlareColumnBase<TItem>) still names its
        // component definition (FlareField, FlareColumnBase) for the derived-by backlink.
        var lt = baseName.IndexOf('<');
        var definitionName = lt > 0 ? baseName[..lt] : baseName;
        if (!componentNames.Contains(definitionName))
            continue;
        if (!derived.TryGetValue(definitionName, out var set))
            derived[definitionName] = set = new SortedSet<string>(StringComparer.Ordinal);
        set.Add(component.Name);
    }
}

components = components
    .Select(c => c with
    {
        DerivedBy = derived.TryGetValue(c.Name, out var kids)
            ? kids.ToList()
            : System.Array.Empty<string>()
    })
    .ToList();

enums = enums
    .GroupBy(e => e.FullName)
    .Select(g => g.First())
    .ToList();

// Build "used by" cross-references: which components reference each type name.
var usage = new Dictionary<string, SortedSet<string>>(StringComparer.Ordinal);
foreach (var component in components)
{
    foreach (var token in ReferencedTypeNames(component))
    {
        if (!usage.TryGetValue(token, out var set))
            usage[token] = set = new SortedSet<string>(StringComparer.Ordinal);
        set.Add(component.Name);
    }
}

enums = enums
    .Select(e => e with
    {
        UsedBy = usage.TryGetValue(e.Name, out var users)
            ? users.ToList()
            : System.Array.Empty<string>()
    })
    .ToList();

// Supporting types are public classes or records a consumer constructs or reads directly, but that
// are not components. The list is explicit rather than a heuristic over every public type: the
// libraries carry dozens of DTOs and internal helpers, and documenting all of them would bury the
// consumer-facing ones. Add a type here when its members are part of how a component is used.
string[] supportingTypeNames =
[
    "Flare.Components.FlareTableColumn`1",
    "Flare.Components.DataGridColumn`1",
    "Flare.Components.DataGridRowHeader`1",
    "Flare.Components.IDE.DockNode",
    "Flare.Components.IDE.DockGroup",
    "Flare.Components.IDE.DockGroupTabs",
    "Flare.Components.IDE.DockSplit",
    "Flare.Components.IDE.DockItem",
    "Flare.Components.IDE.DockLayoutChange",
    "Flare.Components.IDE.DockTabContext",
    "Flare.Components.LikeC4.LikeC4Model",
    "Flare.Components.LikeC4.LikeC4Specification",
    "Flare.Components.LikeC4.LikeC4Element",
    "Flare.Components.LikeC4.LikeC4ElementKindInfo",
    "Flare.Components.LikeC4.LikeC4Relationship",
    "Flare.Components.LikeC4.LikeC4RelationshipKindInfo",
    "Flare.Components.LikeC4.LikeC4TagInfo",
    "Flare.Components.LikeC4.LikeC4Style",
    "Flare.Components.LikeC4.LikeC4View",
    "Flare.Components.LikeC4.LikeC4DynamicView",
    "Flare.Components.LikeC4.LikeC4DynamicStep",
    "Flare.Components.LikeC4.LikeC4ZoomLevel",
    "Flare.Components.LikeC4.LikeC4Selection",
];

var allTypes = assemblies
    .SelectMany(SafeGetTypes)
    .Where(type => type.FullName is not null)
    .GroupBy(type => type.FullName!, StringComparer.Ordinal)
    .ToDictionary(group => group.Key, group => group.First(), StringComparer.Ordinal);

var supportingTypes = new List<SupportingTypeDoc>();
foreach (var fullName in supportingTypeNames)
{
    if (allTypes.TryGetValue(fullName, out var type))
        supportingTypes.Add(extractor.ExtractSupportingType(type));
    else
        Console.WriteLine($"[ApiDocGen] Supporting type not found: {fullName}");
}

supportingTypes = supportingTypes
    .Select(supporting => supporting with
    {
        UsedBy = components
            .Where(component => component.Parameters.Any(parameter =>
                parameter.Type.Contains(supporting.Name, StringComparison.Ordinal)))
            .Select(component => component.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToList()
    })
    .ToList();

Console.WriteLine($"[ApiDocGen] Documented {components.Count} components, " +
    $"{components.Sum(c => c.Parameters.Count)} parameters, " +
    $"{components.Sum(c => c.Methods.Count)} methods, " +
    $"{enums.Count} enums, {supportingTypes.Count} supporting types.");

var source = RegistryEmitter.Emit(components, enums);

var outDir = Path.GetDirectoryName(Path.GetFullPath(outputPath));
if (!string.IsNullOrEmpty(outDir))
    Directory.CreateDirectory(outDir);

// Avoid rewriting (and retriggering builds) when nothing changed.
if (File.Exists(outputPath) && File.ReadAllText(outputPath) == source)
{
    Console.WriteLine($"[ApiDocGen] Up to date: {outputPath}");
    if (markdownOutputDirectory is not null)
        MarkdownEmitter.Write(markdownOutputDirectory, components, enums, supportingTypes);
    return 0;
}

File.WriteAllText(outputPath, source);
Console.WriteLine($"[ApiDocGen] Wrote: {outputPath}");

if (markdownOutputDirectory is not null)
    MarkdownEmitter.Write(markdownOutputDirectory, components, enums, supportingTypes);
return 0;

static List<Assembly> LoadFlareAssemblies(string dir)
{
    var result = new List<Assembly>();
    foreach (var path in Directory.EnumerateFiles(dir, "Flare.*.dll")
        .OrderBy(path => path, StringComparer.Ordinal))
    {
        var name = Path.GetFileNameWithoutExtension(path);
        if (IsNotALibrary(name))
            continue;

        try { result.Add(Assembly.LoadFrom(path)); }
        catch (Exception ex) { Console.WriteLine($"[ApiDocGen] Skipped {name}: {ex.Message}"); }
    }
    return result;
}

// The registry documents the SHIPPED packages. Everything else that carries the "Flare." prefix -
// the Gallery, the samples, the tests, this tool - is an application, and its internal enums are not
// public API. Skipping them by name keeps the output identical whichever directory is probed: the
// tool's own bin holds only libraries, a Gallery bin holds the Gallery too, and without this filter
// the same sources produce two different registries depending on where the generator was run.
static bool IsNotALibrary(string assemblyName) =>
    assemblyName.StartsWith("Flare.ApiDocGen", StringComparison.Ordinal)
    || assemblyName.StartsWith("Flare.Gallery", StringComparison.Ordinal)
    || assemblyName.StartsWith("Flare.Sample", StringComparison.Ordinal)
    || assemblyName.StartsWith("Flare.Legacy", StringComparison.Ordinal)
    || assemblyName.EndsWith(".Tests", StringComparison.Ordinal);

// Walks up to the FlareComponentBase type in a component's inheritance chain.
static Type? FindBaseComponent(Type type)
{
    for (var b = type.BaseType; b is not null; b = b.BaseType)
        if (b.FullName == ComponentExtractor.BaseTypeName)
            return b;
    return null;
}

static IEnumerable<Type> SafeGetTypes(Assembly assembly)
{
    try { return assembly.GetTypes(); }
    catch (ReflectionTypeLoadException ex) { return ex.Types.Where(t => t is not null)!; }
    catch { return Array.Empty<Type>(); }
}

// All identifier tokens used in a component's parameter/method type strings.
static IEnumerable<string> ReferencedTypeNames(ComponentDoc component)
{
    var seen = new HashSet<string>(StringComparer.Ordinal);

    foreach (var p in component.Parameters)
        foreach (var token in IdentifierTokens(p.Type))
            if (seen.Add(token)) yield return token;

    foreach (var m in component.Methods)
    {
        foreach (var token in IdentifierTokens(m.ReturnType))
            if (seen.Add(token)) yield return token;
        foreach (var mp in m.Parameters)
            foreach (var token in IdentifierTokens(mp.Type))
                if (seen.Add(token)) yield return token;
    }
}

static IEnumerable<string> IdentifierTokens(string text)
{
    var start = -1;
    for (var i = 0; i < text.Length; i++)
    {
        var isIdChar = char.IsLetterOrDigit(text[i]) || text[i] == '_';
        if (isIdChar && start < 0)
            start = i;
        else if (!isIdChar && start >= 0)
        {
            yield return text[start..i];
            start = -1;
        }
    }
    if (start >= 0)
        yield return text[start..];
}
