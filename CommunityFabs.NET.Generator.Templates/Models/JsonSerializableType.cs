namespace CommunityFabs.NET.Generator.Templates.Models;

/// <summary>
/// One type to register on the source-generated JSON context, and the name its metadata is
/// reachable under.
/// </summary>
/// <remarks>
/// <para>
/// The names matter as much as the list. Where two registered types would want the same
/// property name, the generator emits metadata for the first and leaves the rest with none
/// (SYSLIB1031) — and the hole is not a warning at the point of use but a throw while the
/// model that reaches it is being configured, so a warning-free build is not proof of a
/// complete context. PlayFab reuses type names across areas, so nothing can be left to the
/// generator's own naming.
/// </para>
/// <para>
/// That covers the types named in the metadata, but not the ones the models only imply:
/// <c>List&lt;X&gt;</c> for an array property and <c>Nullable&lt;X&gt;</c> for an optional
/// enum are types too, and their generated names are derived from the element's short name,
/// which is exactly the name that collides. <see cref="All"/> therefore registers the
/// wrappers as well, not only the declarations.
/// </para>
/// </remarks>
public record JsonSerializableType
{
    /// <summary> The type to register, spelled as a C# expression usable in <c>typeof</c>. </summary>
    public required string TypeName { get; init; }

    /// <summary> A name unique within the context. </summary>
    public required string TypeInfoPropertyName { get; init; }

    /// <summary>
    /// Every type the generated models can put on the wire: each declared type, each
    /// collection a property declares, and each <c>Nullable&lt;T&gt;</c> an optional enum
    /// property implies.
    /// </summary>
    public static IEnumerable<JsonSerializableType> All(IEnumerable<LegacyApiDocument> documents)
    {
        foreach (var document in documents)
        {
            var area = document.Name!;
            var declared = document.Datatypes!;

            // A bare type name in a model only resolves against its own area's namespace, so
            // that is what it gets qualified with. Anything else is already spelled so that
            // it resolves anywhere, which keeps System.String out of the qualification and
            // the list honest about what actually needs it.
            foreach (var (name, datatype) in declared)
            {
                yield return Register(area, Qualify(area, declared, name));

                foreach (var property in datatype.Properties ?? [])
                {
                    var element = Element(property.GetTypeName());

                    // Only PlayFab's own types can collide, because only they are declared
                    // once per area. There is exactly one System.Boolean, so the wrappers the
                    // generator names after it are already unique, and registering them would
                    // be worse than pointless: for a well-known type the generator reaches for
                    // a fixed JsonMetadataServices member and a custom name breaks it.
                    if (element is null || !declared.TryGetValue(element, out var elementDatatype))
                    {
                        continue;
                    }

                    var qualified = $"CommunityFabs.NET.Common.Models.{area}.{element}";
                    var collection = property.Collection;

                    if (collection == "array")
                    {
                        yield return Register(area, $"List<{qualified}>");
                    }
                    else if (collection == "map")
                    {
                        yield return Register(area, $"Dictionary<string, {qualified}>");
                    }

                    // Optional enums are the value types, so they are the properties the
                    // compiler writes as Nullable<T>; an optional class or string is only
                    // annotated, and produces no type that needs registering.
                    if ((property.Optional ?? false) && (elementDatatype.IsEnum ?? false))
                    {
                        yield return Register(area, $"Nullable<{qualified}>");
                    }
                }
            }
        }
    }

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

    private static string Qualify(string area, Dictionary<string, LegacyDatatype> declared, string typeName)
        => declared.ContainsKey(typeName)
            ? $"CommunityFabs.NET.Common.Models.{area}.{typeName}"
            : typeName;

    private static JsonSerializableType Register(string area, string typeName)
        => new JsonSerializableType
        {
            TypeName = typeName,
            TypeInfoPropertyName = $"{area}_{Sanitised(typeName)}",
        };

    /// <summary>
    /// Collapses everything that is not an identifier character, because the generated name
    /// has to survive <c>List&lt;Namespace.Type&gt;</c> and its ilk.
    /// </summary>
    private static string Sanitised(string typeName)
        => new(typeName.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
}
