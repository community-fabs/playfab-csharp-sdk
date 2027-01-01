using CommunityFabs.NET.Common.Models.Sweepstakes;
using System.Diagnostics.CodeAnalysis;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabSweepstakesApi : PlayFabAreaApi, IPlayFabSweepstakesApi {

    [SetsRequiredMembers]
    public PlayFabSweepstakesApi() {
        Client = null!;
    }

    /// <inheritdoc />
    public Task<CreateSweepstakeResponse> CreateSweepstakeAsync(CreateSweepstakeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateSweepstakeResponse>(new PlayFabApiCall("/Sweepstakes/CreateSweepstake", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSweepstakeResponse> GetSweepstakeAsync(GetSweepstakeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSweepstakeResponse>(new PlayFabApiCall("/Sweepstakes/GetSweepstake", PlayFabAuthType.EntityToken, request), cancellationToken);

}
