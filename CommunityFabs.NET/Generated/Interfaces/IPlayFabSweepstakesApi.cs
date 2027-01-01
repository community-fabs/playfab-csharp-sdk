using CommunityFabs.NET.Common.Models.Sweepstakes;

namespace CommunityFabs.NET;

/// <summary>
/// The Sweepstakes area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabSweepstakesApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabSweepstakesApi {
    /// <summary>
    /// Creates a sweepstake for the associated title. Returns information about the sweepstake that was created.
    /// <example><br/>Example:<code>
    /// var response = await sweepstakesApi.CreateSweepstakeAsync({
    ///   "Name": "Example Sweepstake",
    ///   "RewardId": "12345",
    ///   "StartDate": "2020-06-25T00:00:00Z",
    ///   "EndDate": "2020-07-02T00:00:00Z",
    ///   "DrawingDate": "2020-07-03T00:00:00Z",
    ///   "MaxNumberOfWinners": 5
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/sweepstakes/null/createsweepstake">Microsoft Documentation</see>
    /// </summary>
    Task<CreateSweepstakeResponse> CreateSweepstakeAsync(CreateSweepstakeRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a sweeepstake for the associated title. If name is empty, will return all sweepstakes in the title.
    /// <example><br/>Example:<code>
    /// var response = await sweepstakesApi.GetSweepstakeAsync({
    ///   "Name": "TestSweepstake"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/sweepstakes/null/getsweepstake">Microsoft Documentation</see>
    /// </summary>
    Task<GetSweepstakeResponse> GetSweepstakeAsync(GetSweepstakeRequest? request = null, CancellationToken cancellationToken = default);
}
