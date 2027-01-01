namespace CommunityFabs.NET.Generator.Templates.Models;

/// <summary>
/// One type to register on an area's JSON context, and the name its metadata is reachable
/// under.
/// </summary>
/// <remarks>
/// <para>
/// The names matter as much as the list. Where two registrations in one context would want
/// the same property name, the generator emits metadata for the first and silently leaves
/// the rest with none (SYSLIB1031) — and the hole is not a warning at the point of use but a
/// throw while the model that reaches it is being configured, so a clean build is not proof
/// of a complete context. PlayFab reuses type names across areas, which is why nothing is
/// left to the generator's own naming, and why the contexts are per area in the first place:
/// an application that never calls Multiplayer should not have to carry it.
/// </para>
/// <para>
/// The types named in the metadata are not the only ones the models imply.
/// <c>List&lt;X&gt;</c> for an array property and <c>Nullable&lt;X&gt;</c> for an optional
/// enum are types too, and the generator names them after the element's short name — which is
/// the name that collides. <see cref="ForArea"/> therefore registers the wrappers as well as
/// the declarations.
/// </para>
/// </remarks>
public record JsonSerializableType
{
    /// <summary> The type to register, spelled as a C# expression usable in <c>typeof</c>. </summary>
    public required string TypeName { get; init; }

    /// <summary> A name unique within the context. </summary>
    public required string TypeInfoPropertyName { get; init; }

    /// <summary>
    /// Every type one area's models can put on the wire: each type the area declares, each
    /// collection a property declares, and each <c>Nullable&lt;T&gt;</c> an optional enum
    /// property implies.
    /// </summary>
    public static List<JsonSerializableType> ForArea(LegacyApiDocument document)
    {
        var area = document.Name!;
        var declared = document.Datatypes!;
        var registration = new Dictionary<string, JsonSerializableType>(StringComparer.Ordinal);

        // A bare type name in a model can only resolve against its own area's namespace, so
        // that is what it is qualified with. Types outside that namespace are .NET types,
        // and there is exactly one of each of those anywhere, so they can neither collide nor
        // be named differently per area: registering them would only add metadata that no
        // context can be asked about.
        foreach (var (name, datatype) in declared)
        {
            Add($"{ModelNamespace(area)}.{name}");

            foreach (var property in datatype.Properties ?? [])
            {
                var element = Element(property.GetTypeName());

                if (element is null || !declared.TryGetValue(element, out var elementDatatype))
                {
                    continue;
                }

                var qualified = $"{ModelNamespace(area)}.{element}";

                if (property.Collection == "array")
                {
                    Add($"List<{qualified}>");
                }
                else if (property.Collection == "map")
                {
                    Add($"Dictionary<string, {qualified}>");
                }

                // Optional enums are the value types, so they are the properties the compiler
                // writes as Nullable<T>; an optional class or string is only annotated and
                // produces no type that needs registering.
                if ((property.Optional ?? false) && (elementDatatype.IsEnum ?? false))
                {
                    Add($"Nullable<{qualified}>");
                }
            }
        }

        return registration.Values
            .OrderBy(type => type.TypeName, StringComparer.Ordinal)
            .ToList();

        // A wrapper reached from several properties is registered once; the name is a
        // function of the type, so there is nothing to choose between the candidates.
        void Add(string typeName)
        {
            registration.TryAdd(typeName, new JsonSerializableType
            {
                TypeName = typeName,
                TypeInfoPropertyName = $"{area}_{Sanitised(typeName)}",
            });
        }
    }

    internal static string ModelNamespace(string area) => $"CommunityFabs.NET.Common.Models.{area}";

    /// <summary> The type behind a property declaration, unwrapped from its collection. </summary>
    private static string? Element(string typeName)
    {
        if (typeName.StartsWith("List<", StringComparison.Ordinal))
        {
            return typeName[5..^1];
        }

        if (typeName.StartsWith("Dictionary<string, ", StringComparison.Ordinal))
        {
            return typeName[19..^1];
        }

        return typeName;
    }

    /// <summary>
    /// Collapses everything that is not an identifier character, because the generated name
    /// has to survive <c>List&lt;Namespace.Type&gt;</c> and its ilk.
    /// </summary>
    private static string Sanitised(string typeName)
        => new(typeName.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
}
