using CommunityFabs.NET.Common.Models.Addon;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabAddonApi : PlayFabAreaApi, IPlayFabAddonApi {

    [SetsRequiredMembers]
    public PlayFabAddonApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabAddonJsonContext.Default;

    /// <inheritdoc />
    public Task<ConfigurePSNEventStreamsResponse> ConfigurePSNEventStreamsAsync(ConfigurePSNEventStreamsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConfigurePSNEventStreamsResponse>(new PlayFabApiCall("/Addon/ConfigurePSNEventStreams", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateAppleResponse> CreateOrUpdateAppleAsync(CreateOrUpdateAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateAppleResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateApple", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateFacebookResponse> CreateOrUpdateFacebookAsync(CreateOrUpdateFacebookRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateFacebookResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateFacebook", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateFacebookInstantGamesResponse> CreateOrUpdateFacebookInstantGamesAsync(CreateOrUpdateFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateFacebookInstantGamesResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateFacebookInstantGames", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateGoogleResponse> CreateOrUpdateGoogleAsync(CreateOrUpdateGoogleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateGoogleResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateGoogle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateKongregateResponse> CreateOrUpdateKongregateAsync(CreateOrUpdateKongregateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateKongregateResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateKongregate", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateNintendoResponse> CreateOrUpdateNintendoAsync(CreateOrUpdateNintendoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateNintendoResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateNintendo", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdatePSNResponse> CreateOrUpdatePSNAsync(CreateOrUpdatePSNRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdatePSNResponse>(new PlayFabApiCall("/Addon/CreateOrUpdatePSN", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateSteamResponse> CreateOrUpdateSteamAsync(CreateOrUpdateSteamRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateSteamResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateSteam", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateToxModResponse> CreateOrUpdateToxModAsync(CreateOrUpdateToxModRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateToxModResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateToxMod", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateOrUpdateTwitchResponse> CreateOrUpdateTwitchAsync(CreateOrUpdateTwitchRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateOrUpdateTwitchResponse>(new PlayFabApiCall("/Addon/CreateOrUpdateTwitch", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteAppleResponse> DeleteAppleAsync(DeleteAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteAppleResponse>(new PlayFabApiCall("/Addon/DeleteApple", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteFacebookResponse> DeleteFacebookAsync(DeleteFacebookRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteFacebookResponse>(new PlayFabApiCall("/Addon/DeleteFacebook", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteFacebookInstantGamesResponse> DeleteFacebookInstantGamesAsync(DeleteFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteFacebookInstantGamesResponse>(new PlayFabApiCall("/Addon/DeleteFacebookInstantGames", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteGoogleResponse> DeleteGoogleAsync(DeleteGoogleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteGoogleResponse>(new PlayFabApiCall("/Addon/DeleteGoogle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteKongregateResponse> DeleteKongregateAsync(DeleteKongregateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteKongregateResponse>(new PlayFabApiCall("/Addon/DeleteKongregate", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteNintendoResponse> DeleteNintendoAsync(DeleteNintendoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteNintendoResponse>(new PlayFabApiCall("/Addon/DeleteNintendo", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePSNResponse> DeletePSNAsync(DeletePSNRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePSNResponse>(new PlayFabApiCall("/Addon/DeletePSN", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteSteamResponse> DeleteSteamAsync(DeleteSteamRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteSteamResponse>(new PlayFabApiCall("/Addon/DeleteSteam", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteToxModResponse> DeleteToxModAsync(DeleteToxModRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteToxModResponse>(new PlayFabApiCall("/Addon/DeleteToxMod", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteTwitchResponse> DeleteTwitchAsync(DeleteTwitchRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteTwitchResponse>(new PlayFabApiCall("/Addon/DeleteTwitch", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAppleResponse> GetAppleAsync(GetAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAppleResponse>(new PlayFabApiCall("/Addon/GetApple", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFacebookResponse> GetFacebookAsync(GetFacebookRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFacebookResponse>(new PlayFabApiCall("/Addon/GetFacebook", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFacebookInstantGamesResponse> GetFacebookInstantGamesAsync(GetFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFacebookInstantGamesResponse>(new PlayFabApiCall("/Addon/GetFacebookInstantGames", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetGoogleResponse> GetGoogleAsync(GetGoogleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetGoogleResponse>(new PlayFabApiCall("/Addon/GetGoogle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetKongregateResponse> GetKongregateAsync(GetKongregateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetKongregateResponse>(new PlayFabApiCall("/Addon/GetKongregate", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetNintendoResponse> GetNintendoAsync(GetNintendoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetNintendoResponse>(new PlayFabApiCall("/Addon/GetNintendo", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPSNResponse> GetPSNAsync(GetPSNRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPSNResponse>(new PlayFabApiCall("/Addon/GetPSN", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSteamResponse> GetSteamAsync(GetSteamRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSteamResponse>(new PlayFabApiCall("/Addon/GetSteam", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetToxModResponse> GetToxModAsync(GetToxModRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetToxModResponse>(new PlayFabApiCall("/Addon/GetToxMod", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTwitchResponse> GetTwitchAsync(GetTwitchRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTwitchResponse>(new PlayFabApiCall("/Addon/GetTwitch", PlayFabAuthType.EntityToken, request), cancellationToken);

}
