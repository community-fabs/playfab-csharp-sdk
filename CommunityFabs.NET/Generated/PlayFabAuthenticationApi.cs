using CommunityFabs.NET.Common.Models.Authentication;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabAuthenticationApi : PlayFabAreaApi, IPlayFabAuthenticationApi {

    [SetsRequiredMembers]
    public PlayFabAuthenticationApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabAuthenticationJsonContext.Default;

    /// <inheritdoc />
    public async Task<AuthenticateCustomIdResult> AuthenticateGameServerWithCustomIdAsync(AuthenticateCustomIdRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<AuthenticateCustomIdResult>(new PlayFabApiCall("/GameServerIdentity/AuthenticateGameServerWithCustomId", PlayFabAuthType.EntityToken, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.AdoptEntityToken(result.EntityToken?.EntityToken, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteAsync(DeleteRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/GameServerIdentity/Delete", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public async Task<GetEntityTokenResponse> GetEntityTokenAsync(GetEntityTokenRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<GetEntityTokenResponse>(new PlayFabApiCall("/Authentication/GetEntityToken", PlayFabAuthType.Any, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.AdoptEntityToken(result.EntityToken, result.Entity?.Id, result.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public Task<ValidateEntityTokenResponse> ValidateEntityTokenAsync(ValidateEntityTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateEntityTokenResponse>(new PlayFabApiCall("/Authentication/ValidateEntityToken", PlayFabAuthType.EntityToken, request), cancellationToken);

}
