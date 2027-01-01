using CommunityFabs.NET.Common.Models.Profiles;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabProfilesApi : PlayFabAreaApi, IPlayFabProfilesApi {

    [SetsRequiredMembers]
    public PlayFabProfilesApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabProfilesJsonContext.Default;

    /// <inheritdoc />
    public Task<GetGlobalPolicyResponse> GetGlobalPolicyAsync(GetGlobalPolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetGlobalPolicyResponse>(new PlayFabApiCall("/Profile/GetGlobalPolicy", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityProfileResponse> GetProfileAsync(GetEntityProfileRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityProfileResponse>(new PlayFabApiCall("/Profile/GetProfile", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityProfilesResponse> GetProfilesAsync(GetEntityProfilesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityProfilesResponse>(new PlayFabApiCall("/Profile/GetProfiles", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitlePlayersFromMasterPlayerAccountIdsResponse> GetTitlePlayersFromMasterPlayerAccountIdsAsync(GetTitlePlayersFromMasterPlayerAccountIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitlePlayersFromMasterPlayerAccountIdsResponse>(new PlayFabApiCall("/Profile/GetTitlePlayersFromMasterPlayerAccountIds", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitlePlayersFromProviderIDsResponse> GetTitlePlayersFromXboxLiveIDsAsync(GetTitlePlayersFromXboxLiveIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitlePlayersFromProviderIDsResponse>(new PlayFabApiCall("/Profile/GetTitlePlayersFromXboxLiveIDs", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetAvatarUrlResponse> SetAvatarUrlAsync(SetAvatarUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetAvatarUrlResponse>(new PlayFabApiCall("/Profile/SetAvatarUrl", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetDisplayNameResponse> SetDisplayNameAsync(SetDisplayNameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetDisplayNameResponse>(new PlayFabApiCall("/Profile/SetDisplayName", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetGlobalPolicyResponse> SetGlobalPolicyAsync(SetGlobalPolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetGlobalPolicyResponse>(new PlayFabApiCall("/Profile/SetGlobalPolicy", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetProfileLanguageResponse> SetProfileLanguageAsync(SetProfileLanguageRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetProfileLanguageResponse>(new PlayFabApiCall("/Profile/SetProfileLanguage", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetEntityProfilePolicyResponse> SetProfilePolicyAsync(SetEntityProfilePolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetEntityProfilePolicyResponse>(new PlayFabApiCall("/Profile/SetProfilePolicy", PlayFabAuthType.EntityToken, request), cancellationToken);

}
