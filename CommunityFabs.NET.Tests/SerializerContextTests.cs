using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// The guarantee the package advertises: every model the API surface can send or receive
/// has generated JSON metadata, so a trimmed or Native AOT build does not fall back to
/// reflection a linker has already taken away — and each model has exactly one context that
/// claims it, which is what keeps the per-area split from quietly duplicating.
/// </summary>
/// <remarks>
/// <para>
/// This is worth a test rather than a code review because the source generator reports a
/// name collision by generating metadata for only the first type of that name and warning
/// about the rest. PlayFab declares the same type name in several areas, so the failure is a
/// green build plus a runtime exception on one area's endpoint — the worst shape a bug like
/// that can take, since the endpoint still works for everyone not AOT compiled.
/// </para>
/// <para>
/// The contexts are internal, which is why this reflects rather than naming them: an area
/// hands its context to the pipeline itself, so no caller ever has to.
/// </para>
/// </remarks>
public class SerializerContextTests
{
    private static readonly Assembly CommonAssembly = typeof(PlayFabResultCommon).Assembly;

    private static readonly string[] AreaNames = typeof(PlayFabApiClient).Assembly.GetTypes()
        .Where(type => type.IsPublic && !type.IsAbstract && typeof(PlayFabAreaApi).IsAssignableFrom(type))
        .Select(type => type.Name)
        .Where(name => name.EndsWith("Api", StringComparison.Ordinal))
        .Select(name => name["PlayFab".Length..^"Api".Length])
        .OrderBy(name => name, StringComparer.Ordinal)
        .ToArray();

    private static readonly JsonSerializerContext[] Contexts = typeof(PlayFabApiClient).Assembly.GetTypes()
        .Where(type => typeof(JsonSerializerContext).IsAssignableFrom(type) && !type.IsAbstract)
        .Select(type => type.GetProperty("Default")?.GetValue(null) as JsonSerializerContext)
        .Where(context => context is not null)
        .Select(context => context!)
        .ToArray();

    [Fact]
    public void ThereIsOneContextPerArea()
    {
        // The whole point of the split: metadata that is one flat registry cannot be dropped a
        // piece at a time, so an application pays for every area or none.
        Assert.Equal(
            AreaNames.Select(area => $"PlayFab{area}JsonContext")
                // The error body is not a PlayFab model, so it is registered apart from the
                // areas rather than inside one of them.
                .Append("PlayFabErrorJsonContext")
                .OrderBy(name => name, StringComparer.Ordinal),
            Contexts.Select(context => context.GetType().Name).OrderBy(name => name, StringComparer.Ordinal));
    }

    [Fact]
    public void EveryModelTypeIsClaimedByExactlyOneContext()
    {
        var models = CommonAssembly.GetTypes()
            .Where(type => type.Namespace is not null
                           && type.Namespace.StartsWith("CommunityFabs.NET.Common.Models.", StringComparison.Ordinal)
                           && !type.IsAbstract)
            .ToList();

        // The scan is as much under test as the metadata is: an empty list would let every
        // assertion below it pass for the wrong reason.
        Assert.True(models.Count > 1000, $"found only {models.Count} model types");

        var claimed = models.ToDictionary(type => type, ClaimedBy);

        Assert.Empty(claimed.Where(pair => pair.Value.Count == 0).Select(pair => Name(pair.Key)));

        // Two claims means one area's closure reached into another's, so the same type is
        // generated twice: correct, but it undoes the saving and nobody chose it.
        Assert.Empty(
            claimed
                .Where(pair => pair.Value.Count > 1)
                .Select(pair => $"{Name(pair.Key)} by {string.Join(", ", pair.Value)}"));
    }

    [Fact]
    public void EveryApiParameterAndResultHasGeneratedJsonMetadata()
    {
        Assert.Equal(19, AreaNames.Length);

        var areas = typeof(PlayFabApiClient).Assembly.GetTypes()
            .Where(type => type.IsPublic && !type.IsAbstract && typeof(PlayFabAreaApi).IsAssignableFrom(type))
            .ToList();

        var surface = areas
            .SelectMany(area => area.GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .SelectMany(ParametersAndResult)
            .Distinct()
            .ToList();

        // 845 methods, each taking or returning a PlayFab model; the distinct count is far
        // lower because so many calls share a request or result type.
        Assert.True(surface.Count > 500, $"found only {surface.Count} types on the api surface");

        Assert.Empty(surface.Where(type => ClaimedBy(type).Count == 0).Select(Name));
    }

    private static IEnumerable<Type> ParametersAndResult(MethodInfo method)
    {
        var serialised = method.GetParameters()
            .Select(parameter => parameter.ParameterType)
            // A CancellationToken travels with the call, never in its body.
            .Where(type => type.Assembly == CommonAssembly);

        var returned = method.ReturnType;

        if (returned.IsGenericType && returned.GetGenericTypeDefinition() == typeof(Task<>))
        {
            var result = returned.GetGenericArguments()[0];

            if (result.Assembly == CommonAssembly)
            {
                return serialised.Append(result);
            }
        }

        return serialised;
    }

    /// <summary> The contexts that answer for a type, by name. </summary>
    private static List<string> ClaimedBy(Type type)
        => Contexts
            .Where(context => Resolves(context, type))
            .Select(context => context.GetType().Name)
            .ToList();

    /// <remarks>
    /// Asking a context for a type configures it, so a registration with an incomplete
    /// object graph throws rather than returning null. Either way the metadata is not
    /// actually there, and a caller would find out the same way.
    /// </remarks>
    private static bool Resolves(JsonSerializerContext context, Type type)
    {
        try
        {
            return context.GetTypeInfo(type) is not null;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    private static string Name(Type type) => type.FullName ?? type.Name;
}
