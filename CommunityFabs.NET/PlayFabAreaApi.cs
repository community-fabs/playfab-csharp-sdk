using System.Text.Json.Serialization;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// The base for one PlayFab area's API surface. An area holds no state beyond a
/// reference to the client it came from, so it does not matter whether a caller keeps
/// one around or asks for it again.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Client"/> is a property rather than a constructor argument so that
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/> can create an area through a
/// <c>new()</c> constraint, which is a direct allocation. Reflection is what a linker
/// cannot follow, and an unreferenced constructor is exactly what it strips.
/// </para>
/// <para>
/// The cost is that the wiring cannot be enforced at compile time. A type with required
/// members does not satisfy <c>new()</c> at all, so the generated areas carry a
/// <c>[SetsRequiredMembers]</c> parameterless constructor, which tells the compiler the
/// members are set even though only an object initializer can set them. The guard in
/// <see cref="Client"/> is what catches an area that was constructed and never wired.
/// </para>
/// </remarks>
public abstract class PlayFabAreaApi
{
    private PlayFabApiClient? _client;

    /// <summary> The client this area was built from, including its options and pipeline. </summary>
    public required PlayFabApiClient Client
    {
        get => _client ?? throw new InvalidOperationException(
            $"{GetType().Name} was created without a {nameof(PlayFabApiClient)}. Build it with "
            + "PlayFabApiClient.BuildClient<T>() or set Client before use.");
        init => _client = value;
    }

    /// <summary>
    /// The generated metadata for this area's models, which the pipeline puts in front of
    /// any resolvers the caller configured. The generated areas supply it; an area written
    /// by hand does not, and falls back to whatever else the chain can offer.
    /// </summary>
    /// <remarks>
    /// A virtual property rather than something the client collects on construction, so that
    /// the only contexts an application reaches are the ones for the areas it calls. That is
    /// what makes the per-area split worth having: a context is a class, and a class nothing
    /// references is a class a linker removes.
    /// </remarks>
    protected virtual JsonSerializerContext? JsonContext => null;

    /// <summary>
    /// Runs one call through the pipeline. The generated area classes call this and
    /// nothing else, which is what keeps a generated method down to one expression.
    /// </summary>
    protected Task<TResult> SendAsync<TResult>(PlayFabApiCall call, CancellationToken cancellationToken)
        where TResult : PlayFabResultCommon
        => Client.SendAreaRequestAsync<TResult>(call, JsonContext, cancellationToken);
}
