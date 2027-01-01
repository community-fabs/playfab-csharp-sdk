using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// The base for one PlayFab area's API surface. An area holds no state beyond a
/// reference to the client it came from, so it does not matter whether a caller keeps
/// one around or asks for it again.
/// </summary>
public abstract class PlayFabAreaApi
{
    protected PlayFabAreaApi(PlayFabApiClient client)
    {
        Client = client ?? throw new ArgumentNullException(nameof(client));
    }

    /// <summary> The client this area was built from, including its options and pipeline. </summary>
    public PlayFabApiClient Client { get; }

    /// <summary>
    /// Runs one call through the pipeline. The generated area classes call this and
    /// nothing else, which is what keeps a generated method down to one expression.
    /// </summary>
    protected Task<TResult> SendAsync<TResult>(PlayFabApiCall call, CancellationToken cancellationToken)
        where TResult : PlayFabResultCommon
        => Client.SendAreaRequestAsync<TResult>(call, cancellationToken);
}
