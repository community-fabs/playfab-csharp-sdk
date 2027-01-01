using CommunityFabs.NET.Common.Models.Matchmaker;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabMatchmakerApi : PlayFabAreaApi, IPlayFabMatchmakerApi {

    [SetsRequiredMembers]
    public PlayFabMatchmakerApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabMatchmakerJsonContext.Default;

    /// <inheritdoc />
    public Task<AuthUserResponse> AuthUserAsync(AuthUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AuthUserResponse>(new PlayFabApiCall("/Matchmaker/AuthUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeregisterGameResponse> DeregisterGameAsync(DeregisterGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeregisterGameResponse>(new PlayFabApiCall("/Matchmaker/DeregisterGame", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<PlayerJoinedResponse> PlayerJoinedAsync(PlayerJoinedRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PlayerJoinedResponse>(new PlayFabApiCall("/Matchmaker/PlayerJoined", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<PlayerLeftResponse> PlayerLeftAsync(PlayerLeftRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PlayerLeftResponse>(new PlayFabApiCall("/Matchmaker/PlayerLeft", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RegisterGameResponse> RegisterGameAsync(RegisterGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RegisterGameResponse>(new PlayFabApiCall("/Matchmaker/RegisterGame", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<StartGameResponse> StartGameAsync(StartGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<StartGameResponse>(new PlayFabApiCall("/Matchmaker/StartGame", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UserInfoResponse> UserInfoAsync(UserInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UserInfoResponse>(new PlayFabApiCall("/Matchmaker/UserInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

}
