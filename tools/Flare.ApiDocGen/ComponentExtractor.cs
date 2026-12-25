using System.Globalization;
using System.Reflection;

namespace Flare.ApiDocGen;

/// <summary>Walks component types via reflection and builds their <see cref="ComponentDoc"/> models.</summary>
internal sealed class ComponentExtractor
{
    private const string ParameterAttr = "Microsoft.AspNetCore.Components.ParameterAttribute";
    private const string CascadingParameterAttr = "Microsoft.AspNetCore.Components.CascadingParameterAttribute";
    private const string EditorRequiredAttr = "Microsoft.AspNetCore.Components.EditorRequiredAttribute";
    internal const string BaseTypeName = "Flare.Components.FlareComponentBase";
    private const string ComponentBaseTypeName = "Microsoft.AspNetCore.Components.ComponentBase";

    private readonly XmlDocReader _docs;
    private readonly Dictionary<Type, object?> _instanceCache = new();

    public ComponentExtractor(XmlDocReader docs) => _docs = docs;

    /// <summary>Returns true if <paramref name="type"/> is a documentable Flare component.</summary>
    /// <remarks>
    /// Deriving from <see cref="BaseTypeName"/> is the common case, not the rule. A dozen public
    /// components sit directly on <c>ComponentBase</c> because they need none of the theme cascade -
    /// providers, the theme root, several DataGrid parts - and keying discovery off the Flare base
    /// silently left every one of them out of the reference, including ones the setup docs tell people
    /// to place by hand. The library's own convention decides instead: a public component is
    /// <c>Flare</c>-prefixed, so the internal composition helpers next to them (<c>DataGridExport</c>,
    /// <c>QueryConditionEditor</c>) stay out on the same rule that keeps them out of user code.
    /// </remarks>
    public static bool IsComponent(Type type)
    {
        if (!type.IsClass || type.IsAbstract || !type.IsPublic)
            return false;

        var onComponentBase = false;
        for (var b = type.BaseType; b is not null; b = b.BaseType)
        {
            if (b.FullName == BaseTypeName)
                return true;
            if (b.FullName == ComponentBaseTypeName)
                onComponentBase = true;
        }

        return onComponentBase && type.Name.StartsWith("Flare", StringComparison.Ordinal);
    }

    /// <summary>Returns true if <paramref name="type"/> is a documentable public enum.</summary>
    public static bool IsDocumentableEnum(Type type) => type.IsEnum && type.IsPublic;

    public EnumDoc ExtractEnum(Type type)
    {
        var typeDoc = _docs.ForType(type);
        var members = new List<EnumMemberDoc>();

        foreach (var name in Enum.GetNames(type))
        {
            string value;
            try { value = Convert.ToInt64(Enum.Parse(type, name)).ToString(CultureInfo.InvariantCulture); }
            catch { value = string.Empty; }

            var memberDoc = _docs.ForField(type, name);
            members.Add(new EnumMemberDoc(name, value, memberDoc?.Summary));
        }

        return new EnumDoc(
            Name: CleanName(type.Name),
            FullName: CleanName(type.FullName ?? type.Name),
            Namespace: type.Namespace ?? string.Empty,
            Summary: typeDoc?.Summary,
            Remarks: typeDoc?.Remarks,
            Members: members,
            UsedBy: System.Array.Empty<string>());
    }

    public ComponentDoc Extract(Type type)
    {
        var typeDoc = _docs.ForType(type);

        return new ComponentDoc(
            Name: CleanName(type.Name),
            FullName: CleanName(type.FullName ?? type.Name),
            Namespace: type.Namespace ?? string.Empty,
            Summary: typeDoc?.Summary,
            Remarks: typeDoc?.Remarks,
            Parameters: ExtractParameters(type),
            Methods: ExtractMethods(type),
            Inherits: BaseChain(type),
            DerivedBy: System.Array.Empty<string>());
    }

    /// <summary>
    /// Extracts a public supporting type: all public instance properties (not only [Parameter]) and
    /// the public methods that carry XML documentation. Compiler-generated record members such as
    /// ToString and Equals have no docs, so they stay out of the reference.
    /// </summary>
    public SupportingTypeDoc ExtractSupportingType(Type type)
    {
        var typeDoc = _docs.ForType(type);
        var properties = new List<PropertyDoc>();

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (prop.GetIndexParameters().Length > 0 || !prop.CanRead)
                continue;

            var doc = _docs.ForProperty(prop);
            properties.Add(new PropertyDoc(
                Name: prop.Name,
                Type: TypeNameFormatter.Format(prop.PropertyType, NullabilityAnnotations.Read(prop)),
                Default: ReadDefault(type, prop, IsEventCallback(prop.PropertyType)),
                Summary: doc?.Summary,
                Remarks: doc?.Remarks));
        }

        var methods = ExtractMethods(type)
            .Where(method => !string.IsNullOrWhiteSpace(method.Summary))
            .ToList();

        return new SupportingTypeDoc(
            Name: CleanName(type.Name),
            FullName: CleanName(type.FullName ?? type.Name),
            Namespace: type.Namespace ?? string.Empty,
            Summary: typeDoc?.Summary,
            Remarks: typeDoc?.Remarks,
            Properties: properties.OrderBy(p => p.Name, StringComparer.Ordinal).ToList(),
            Methods: methods,
            UsedBy: System.Array.Empty<string>());
    }

    private List<ParameterDoc> ExtractParameters(Type type)
    {
        var result = new List<ParameterDoc>();

        foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var isParameter = HasAttribute(prop, ParameterAttr);
            var isCascading = HasAttribute(prop, CascadingParameterAttr);
            if (!isParameter && !isCascading)
                continue;

            var doc = _docs.ForProperty(prop);
            var propType = prop.PropertyType;
            var isEventCallback = IsEventCallback(propType);

            result.Add(new ParameterDoc(
                Name: prop.Name,
                Type: TypeNameFormatter.Format(propType, NullabilityAnnotations.Read(prop)),
                Default: ReadDefault(type, prop, isEventCallback),
                Summary: doc?.Summary,
                Remarks: doc?.Remarks,
                IsCascading: isCascading,
                IsEventCallback: isEventCallback,
                IsRequired: HasAttribute(prop, EditorRequiredAttr),
                DeclaringType: CleanName(prop.DeclaringType?.Name ?? type.Name)));
        }

        // Stable, readable ordering: own parameters first (alphabetical), inherited last. Compared
        // against the CLEANED name because a generic type's Name carries the arity (`FlareSelect`1`)
        // while DeclaringType has already had it stripped - so every parameter of every generic
        // component read as inherited and the two groups collapsed into one alphabetical list.
        var ownName = CleanName(type.Name);
        return result
            .OrderBy(p => p.DeclaringType == ownName ? 0 : 1)
            .ThenBy(p => p.Name, StringComparer.Ordinal)
            .ToList();
    }

    private List<MethodDoc> ExtractMethods(Type type)
    {
        var result = new List<MethodDoc>();
        var signatures = new HashSet<string>(StringComparer.Ordinal);
        var methods = new List<MethodInfo>();
        for (var owner = type; owner is not null && owner != typeof(object)
            && owner.FullName != BaseTypeName && owner.FullName != ComponentBaseTypeName; owner = owner.BaseType)
            methods.AddRange(owner.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));

        foreach (var method in methods)
        {
            if (method.IsSpecialName || method.Name is "BuildRenderTree" or "SetParametersAsync")
                continue;
            if (method.GetParameters().Length == 0 && method.Name is "Dispose" or "DisposeAsync")
                continue;
            if (!signatures.Add(DocId.MethodSignature(method)))
                continue;

            var doc = _docs.ForMethod(method);
            var parameters = new List<MethodParamDoc>();
            foreach (var p in method.GetParameters())
            {
                var paramName = p.Name ?? string.Empty;
                string? pSummary = null;
                doc?.Parameters.TryGetValue(paramName, out pSummary);
                parameters.Add(new MethodParamDoc(
                    Name: paramName,
                    Type: TypeNameFormatter.Format(p.ParameterType),
                    Summary: pSummary));
            }

            result.Add(new MethodDoc(
                Name: method.Name,
                Signature: BuildSignature(method),
                ReturnType: TypeNameFormatter.Format(method.ReturnType),
                ReturnSummary: doc?.Returns,
                Summary: doc?.Summary,
                Parameters: parameters));
        }

        return result.OrderBy(m => m.Name, StringComparer.Ordinal).ThenBy(m => m.Signature, StringComparer.Ordinal).ToList();
    }

    private static string BuildSignature(MethodInfo method)
    {
        var paramText = method.GetParameters()
            .Select(p => $"{TypeNameFormatter.Format(p.ParameterType)} {p.Name}");
        var generic = method.IsGenericMethod ? "<" + string.Join(", ", method.GetGenericArguments().Select(x => x.Name)) + ">" : "";
        return $"{method.Name}{generic}({string.Join(", ", paramText)})";
    }

    private string? ReadDefault(Type type, PropertyInfo prop, bool isEventCallback)
    {
        if (isEventCallback || !prop.CanRead)
            return null;

        var instance = GetInstance(type);
        if (instance is null)
            return null;

        // The PropertyInfo came from the type as declared, which for a generic component is the OPEN
        // definition - reading it against an instance of the closed type throws. Resolve it by name on
        // the instance's own type; for a non-generic component that lands on the same property.
        var readable = instance.GetType().GetProperty(
            prop.Name,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy)
            ?? prop;

        object? value;
        try { value = readable.GetValue(instance); }
        catch { return null; }

        return FormatValue(value, prop.PropertyType);
    }

    private object? GetInstance(Type type)
    {
        if (_instanceCache.TryGetValue(type, out var cached))
            return cached;

        // A default is read off a constructed instance, so an OPEN generic has to be closed first or
        // every parameter of every generic component reports no default at all - which is what the
        // reference used to say about FlareSelect, FlareField and the rest of them. The type argument
        // is arbitrary because a default (`FieldSize.Md`, `LabelPlacement.End`) is a constant on the
        // component, not a function of what it holds; object is the one that satisfies an unconstrained
        // parameter. A component whose constraints it does not satisfy simply keeps the old answer.
        object? instance = null;
        var constructible = type;
        if (type.ContainsGenericParameters)
        {
            try { constructible = type.MakeGenericType([.. type.GetGenericArguments().Select(_ => typeof(object))]); }
            catch { constructible = null; }
        }

        if (constructible is not null)
        {
            try { instance = Activator.CreateInstance(constructible); }
            catch { instance = null; }
        }

        _instanceCache[type] = instance;
        return instance;
    }

    private static string? FormatValue(object? value, Type type)
    {
        if (value is null)
            return null;

        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        switch (value)
        {
            case bool b:
                return b ? "true" : "false";
            case string s:
                return s.Length == 0 ? "\"\"" : "\"" + s + "\"";
            case char c:
                return "'" + c + "'";
        }

        if (underlying.IsEnum)
            return underlying.Name + "." + value;

        if (value is IFormattable formattable)
            return formattable.ToString(null, CultureInfo.InvariantCulture);

        // Collections, structs (EventCallback) and other complex objects have no meaningful
        // textual default; show nothing rather than an internal runtime type name.
        return null;
    }

    /// <summary>Strips generic arity markers (e.g. "FlareInput`1" -> "FlareInput") for route-safe names.</summary>
    private static string CleanName(string name) =>
        System.Text.RegularExpressions.Regex.Replace(name, "`\\d+", string.Empty);

    /// <summary>Base-type chain from the immediate base up to (and including) System.Object.</summary>
    private static List<string> BaseChain(Type type)
    {
        var chain = new List<string>();
        for (var b = type.BaseType; b is not null; b = b.BaseType)
        {
            if (b == typeof(object)) chain.Add("object");
            else if (b.IsGenericType)
                chain.Add($"{CleanName(b.Name)}<{string.Join(", ", b.GetGenericArguments().Select(TypeNameFormatter.Format))}>");
            else chain.Add(CleanName(b.Name));
        }
        return chain;
    }

    private static bool IsEventCallback(Type type) =>
        type.Namespace == "Microsoft.AspNetCore.Components" &&
        (type.Name == "EventCallback" || type.Name == "EventCallback`1");

    private static bool HasAttribute(MemberInfo member, string attributeFullName)
    {
        foreach (var attr in member.GetCustomAttributes(inherit: true))
            if (attr.GetType().FullName == attributeFullName)
                return true;
        return false;
    }
}
