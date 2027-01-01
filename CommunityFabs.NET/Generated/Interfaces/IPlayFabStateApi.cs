using CommunityFabs.NET.Common.Models.State;

namespace CommunityFabs.NET;

/// <summary>
/// The State area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabStateApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabStateApi {
    /// <summary>
    /// Creates a link to previously stored state.
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/createlinkforstate">Microsoft Documentation</see>
    /// </summary>
    Task<CreateLinkResponse> CreateLinkForStateAsync(CreateLinkRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Create state.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.CreateStateAsync({
    ///   "Description": "Specific map location",
    ///   "Expiry": "2023-12-01T20:20:20Z",
    ///   "Label": "Map location",
    ///   "PlatformTitleId": "12345678",
    ///   "RedemptionLimit": 12,
    ///   "State": "{ \"loc\": [ 23, 45, 67 ]}",
    ///   "ThumbnailUri": "https://example.com/someimage.png",
    ///   "Visibility": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/createstate">Microsoft Documentation</see>
    /// </summary>
    Task<CreateStateResponse> CreateStateAsync(CreateStateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a link.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.DeleteLinkForStateAsync({
    ///   "StateId": "77a00990-50d1-4703-a018-68bfa2c46750"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/deletelinkforstate">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteLinkForStateAsync(DeleteLinkRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Delete state.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.DeleteStateAsync({
    ///   "Id": "4eb6d9f2-bc22-4d3d-823e-8ada5773a41a"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/deletestate">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteStateAsync(DeleteStateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get public and private metadata for a link.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.GetLinkMetadataAsync({
    ///   "LinkToken": "sometoken"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/getlinkmetadata">Microsoft Documentation</see>
    /// </summary>
    Task<GetLinkMetadataResponse> GetLinkMetadataAsync(GetLinkMetadataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get state.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.GetStateAsync({
    ///   "Id": "25078688-3905-4b10-a780-374a2e4364f3",
    ///   "PlatformToken": "sometoken"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/getstate">Microsoft Documentation</see>
    /// </summary>
    Task<GetStateResponse> GetStateAsync(GetStateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// List state ids.
    /// <example><br/>Example:<code>
    /// var response = await stateApi.ListStateIdsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/stateshare/player-data-management/liststateids">Microsoft Documentation</see>
    /// </summary>
    Task<ListStateIdsResponse> ListStateIdsAsync(ListStateIdsRequest? request = null, CancellationToken cancellationToken = default);
}
