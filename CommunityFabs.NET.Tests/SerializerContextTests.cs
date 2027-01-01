using System.Reflection;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET.Tests;

/// <summary>
/// The guarantee the package advertises: every model the API surface can send or receive
/// has generated JSON metadata, so a trimmed or Native AOT build does not fall back to
/// reflection that a linker has already taken away.
/// </summary>
/// <remarks>
/// This is worth a test rather than a code review because the source generator reports a
/// name collision by generating metadata for only the first type of that name and warning
/// about the rest. PlayFab declares the same type name in several areas, so the failure is a
/// green build plus a runtime exception on one area's endpoint — which is the worst shape a
/// bug like that can take, since the endpoint still works for everyone not AOT compiled.
/// </remarks>
public class SerializerContextTests
{
    private static readonly Assembly CommonAssembly = typeof(PlayFabResultCommon).Assembly;

    [Fact]
    public void EveryModelTypeHasGeneratedJsonMetadata()
    {
        var models = CommonAssembly.GetTypes()
            .Where(type => type.Namespace is not null
                           && type.Namespace.StartsWith("CommunityFabs.NET.Common.Models.", StringComparison.Ordinal)
                           && !type.IsAbstract)
            .ToList();

        // The scan is as much under test as the metadata is: an empty list would let every
        // assertion below it pass for the wrong reason.
        Assert.True(models.Count > 1000, $"found only {models.Count} model types");

        Assert.Empty(Missing(models));
    }

    [Fact]
    public void EveryApiParameterAndResultHasGeneratedJsonMetadata()
    {
        var areas = typeof(PlayFabApiClient).Assembly.GetTypes()
            .Where(type => type.IsPublic && !type.IsAbstract && typeof(PlayFabAreaApi).IsAssignableFrom(type))
            .ToList();

        Assert.Equal(19, areas.Count);

        var surface = areas
            .SelectMany(area => area.GetMethods(
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .SelectMany(method => ParametersAndResult(method))
            .Distinct()
            .ToList();

        // 845 methods, each taking or returning a PlayFab model; the distinct count is far
        // lower because so many calls share a request or result type.
        Assert.True(surface.Count > 500, $"found only {surface.Count} types on the api surface");

        Assert.Empty(Missing(surface));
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

    private static IEnumerable<string> Missing(IEnumerable<Type> types)
        => types
            .Where(type => !HasMetadata(type))
            .Select(type => type.FullName ?? type.Name);

    /// <remarks>
    /// Asking for a registered type configures it, so an incomplete object graph surfaces as
    /// a throw rather than a null: the wrapper it reaches for may not have been generated.
    /// Both shapes mean the same thing to a caller, so both count as missing here.
    /// </remarks>
    private static bool HasMetadata(Type type)
    {
        try
        {
            return PlayFabJsonSerializerContext.Default.GetTypeInfo(type) is not null;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }
}
