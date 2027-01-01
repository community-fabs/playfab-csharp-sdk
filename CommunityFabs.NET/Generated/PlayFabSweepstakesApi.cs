using CommunityFabs.NET.Common.Models.Sweepstakes;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabSweepstakesApi : PlayFabAreaApi, IPlayFabSweepstakesApi {

    public PlayFabSweepstakesApi(PlayFabApiClient client) : base(client) {
    }

    /// <inheritdoc />
    public Task<CreateSweepstakeResponse> CreateSweepstakeAsync(CreateSweepstakeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateSweepstakeResponse>(new PlayFabApiCall("/Sweepstakes/CreateSweepstake", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSweepstakeResponse> GetSweepstakeAsync(GetSweepstakeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSweepstakeResponse>(new PlayFabApiCall("/Sweepstakes/GetSweepstake", PlayFabAuthType.EntityToken, request), cancellationToken);

}
