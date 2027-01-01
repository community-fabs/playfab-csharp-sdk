using CommunityFabs.NET.Common.Models.Matchmaker;

namespace CommunityFabs.NET;

/// <summary>
/// The Matchmaker area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabMatchmakerApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabMatchmakerApi {
    /// <summary>
    /// Validates a user with the PlayFab service
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.AuthUserAsync({
    ///   "AuthorizationTicket": "9F856B4A071A9A5D-0-0-AD0-8D165320C16429B-72087E2356D29870.9D0410B3E78D8A5F"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/authuser">Microsoft Documentation</see>
    /// </summary>
    Task<AuthUserResponse> AuthUserAsync(AuthUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Inform the matchmaker that a Game Server Instance is removed.
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.DeregisterGameAsync({
    ///   "LobbyId": "8285313"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/deregistergame">Microsoft Documentation</see>
    /// </summary>
    Task<DeregisterGameResponse> DeregisterGameAsync(DeregisterGameRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Informs the PlayFab game server hosting service that the indicated user has joined the Game Server Instance specified
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.PlayerJoinedAsync({
    ///   "LobbyId": "serverID",
    ///   "PlayFabId": "23990802934"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/playerjoined">Microsoft Documentation</see>
    /// </summary>
    Task<PlayerJoinedResponse> PlayerJoinedAsync(PlayerJoinedRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Informs the PlayFab game server hosting service that the indicated user has left the Game Server Instance specified
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.PlayerLeftAsync({
    ///   "LobbyId": "serverID",
    ///   "PlayFabId": "23990802934"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/playerleft">Microsoft Documentation</see>
    /// </summary>
    Task<PlayerLeftResponse> PlayerLeftAsync(PlayerLeftRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Inform the matchmaker that a new Game Server Instance is added.
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.RegisterGameAsync({
    ///   "ServerHost": "118.129.31.244",
    ///   "ServerPort": "9984",
    ///   "Build": "11_034234.13",
    ///   "Region": "USEast",
    ///   "GameMode": "FreeForAll",
    ///   "Tags": {
    ///     "level_cap": "high",
    ///     "no_smoking": "1"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/registergame">Microsoft Documentation</see>
    /// </summary>
    Task<RegisterGameResponse> RegisterGameAsync(RegisterGameRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Instructs the PlayFab game server hosting service to instantiate a new Game Server Instance
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.StartGameAsync({
    ///   "Build": "6.01",
    ///   "Region": "USCentral",
    ///   "GameMode": "capture_the_flag",
    ///   "CustomCommandLineData": "custom_gameserver_commandline_parameter",
    ///   "ExternalMatchmakerEventEndpoint": "https://yourmatchmaker.com/gamestatusevents/"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/startgame">Microsoft Documentation</see>
    /// </summary>
    Task<StartGameResponse> StartGameAsync(StartGameRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the relevant details for a specified user, which the external match-making service can then use to compute
    /// effective matches
    /// <example><br/>Example:<code>
    /// var response = await matchmakerApi.UserInfoAsync({
    ///   "PlayFabId": "23990802934",
    ///   "MinCatalogVersion": 4
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/matchmaker/matchmaking/userinfo">Microsoft Documentation</see>
    /// </summary>
    Task<UserInfoResponse> UserInfoAsync(UserInfoRequest? request = null, CancellationToken cancellationToken = default);
}
