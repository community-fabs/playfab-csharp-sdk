using CommunityFabs.NET.Common.Models.Addon;

namespace CommunityFabs.NET;

/// <summary>
/// The Addon area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabAddonApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabAddonApi {
    /// <summary>
    /// Configures PSN event streams for an existing PSN addon on a title, without requiring a full addon upsert.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.ConfigurePSNEventStreamsAsync({
    ///   "BackOfficeClientID": "backOfficeId",
    ///   "BackOfficeClientSecret": "backOfficeSecret",
    ///   "EventStreamInformation": [
    ///     {
    ///       "StreamURL": "https://example.com/stream",
    ///       "EnableEventListener": true,
    ///       "TitleId": "NP-TITLE-001"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/configurepsneventstreams">Microsoft Documentation</see>
    /// </summary>
    Task<ConfigurePSNEventStreamsResponse> ConfigurePSNEventStreamsAsync(ConfigurePSNEventStreamsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Apple addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateAppleAsync({
    ///   "AppBundleId": "123456",
    ///   "AppSharedSecret": "654321",
    ///   "AppId": "78901",
    ///   "IssuerId": "345678",
    ///   "KeyId": "901234",
    ///   "PrivateKey": "567890",
    ///   "AllowSandbox": true,
    ///   "AllowProduction": true,
    ///   "RequireSecureAuthentication": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdateapple">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateAppleResponse> CreateOrUpdateAppleAsync(CreateOrUpdateAppleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Facebook addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateFacebookAsync({
    ///   "AppID": "123456",
    ///   "AppSecret": "654321",
    ///   "NotificationEmail": "user@example.com"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatefacebook">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateFacebookResponse> CreateOrUpdateFacebookAsync(CreateOrUpdateFacebookRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Facebook Instant Games addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateFacebookInstantGamesAsync({
    ///   "AppID": "123456",
    ///   "AppSecret": "654321"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatefacebookinstantgames">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateFacebookInstantGamesResponse> CreateOrUpdateFacebookInstantGamesAsync(CreateOrUpdateFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Google addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateGoogleAsync({
    ///   "AppPackageID": "abcdef",
    ///   "AppLicenseKey": "fedcba",
    ///   "OAuthClientID": "123456",
    ///   "OAuthClientSecret": "654321",
    ///   "OAuthCustomRedirectUri": "https://yourdomaingoeshere.com"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdategoogle">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateGoogleResponse> CreateOrUpdateGoogleAsync(CreateOrUpdateGoogleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Kongregate addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateKongregateAsync({
    ///   "SecretAPIKey": "123456"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatekongregate">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateKongregateResponse> CreateOrUpdateKongregateAsync(CreateOrUpdateKongregateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Nintendo addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateNintendoAsync({
    ///   "ApplicationID": "123456",
    ///   "Environments": [
    ///     {
    ///       "ID": "1",
    ///       "ClientID": "123456",
    ///       "ClientSecret": "654321"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatenintendo">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateNintendoResponse> CreateOrUpdateNintendoAsync(CreateOrUpdateNintendoRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the PSN addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdatePSNAsync({
    ///   "ClientID": "123456",
    ///   "ClientSecret": "abcdef",
    ///   "NextGenClientID": "654321",
    ///   "NextGenClientSecret": "fedcba"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatepsn">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdatePSNResponse> CreateOrUpdatePSNAsync(CreateOrUpdatePSNRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Steam addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateSteamAsync({
    ///   "ApplicationId": "123456",
    ///   "SecretKey": "654321",
    ///   "UseSandbox": true,
    ///   "EnforceServiceSpecificTickets": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatesteam">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateSteamResponse> CreateOrUpdateSteamAsync(CreateOrUpdateSteamRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the ToxMod addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateToxModAsync({
    ///   "Enabled": false,
    ///   "AccountId": "123456",
    ///   "AccountKey": "654321"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatetoxmod">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateToxModResponse> CreateOrUpdateToxModAsync(CreateOrUpdateToxModRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates the Twitch addon on a title, or updates it if it already exists.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.CreateOrUpdateTwitchAsync({
    ///   "ClientID": "123456",
    ///   "ClientSecret": "654321"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/createorupdatetwitch">Microsoft Documentation</see>
    /// </summary>
    Task<CreateOrUpdateTwitchResponse> CreateOrUpdateTwitchAsync(CreateOrUpdateTwitchRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Apple addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteAppleAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deleteapple">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteAppleResponse> DeleteAppleAsync(DeleteAppleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Facebook addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteFacebookAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletefacebook">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteFacebookResponse> DeleteFacebookAsync(DeleteFacebookRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Facebook addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteFacebookInstantGamesAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletefacebookinstantgames">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteFacebookInstantGamesResponse> DeleteFacebookInstantGamesAsync(DeleteFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Google addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteGoogleAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletegoogle">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteGoogleResponse> DeleteGoogleAsync(DeleteGoogleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Kongregate addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteKongregateAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletekongregate">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteKongregateResponse> DeleteKongregateAsync(DeleteKongregateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Nintendo addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteNintendoAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletenintendo">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteNintendoResponse> DeleteNintendoAsync(DeleteNintendoRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the PSN addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeletePSNAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletepsn">Microsoft Documentation</see>
    /// </summary>
    Task<DeletePSNResponse> DeletePSNAsync(DeletePSNRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Steam addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteSteamAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletesteam">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteSteamResponse> DeleteSteamAsync(DeleteSteamRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the ToxMod addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteToxModAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletetoxmod">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteToxModResponse> DeleteToxModAsync(DeleteToxModRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the Twitch addon on a title.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.DeleteTwitchAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/deletetwitch">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteTwitchResponse> DeleteTwitchAsync(DeleteTwitchRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Apple addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetAppleAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getapple">Microsoft Documentation</see>
    /// </summary>
    Task<GetAppleResponse> GetAppleAsync(GetAppleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Facebook addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetFacebookAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getfacebook">Microsoft Documentation</see>
    /// </summary>
    Task<GetFacebookResponse> GetFacebookAsync(GetFacebookRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Facebook Instant Games addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetFacebookInstantGamesAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getfacebookinstantgames">Microsoft Documentation</see>
    /// </summary>
    Task<GetFacebookInstantGamesResponse> GetFacebookInstantGamesAsync(GetFacebookInstantGamesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Google addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetGoogleAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getgoogle">Microsoft Documentation</see>
    /// </summary>
    Task<GetGoogleResponse> GetGoogleAsync(GetGoogleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Kongregate addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetKongregateAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getkongregate">Microsoft Documentation</see>
    /// </summary>
    Task<GetKongregateResponse> GetKongregateAsync(GetKongregateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Nintendo addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetNintendoAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getnintendo">Microsoft Documentation</see>
    /// </summary>
    Task<GetNintendoResponse> GetNintendoAsync(GetNintendoRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the PSN addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetPSNAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getpsn">Microsoft Documentation</see>
    /// </summary>
    Task<GetPSNResponse> GetPSNAsync(GetPSNRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Steam addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetSteamAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/getsteam">Microsoft Documentation</see>
    /// </summary>
    Task<GetSteamResponse> GetSteamAsync(GetSteamRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the ToxMod addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetToxModAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/gettoxmod">Microsoft Documentation</see>
    /// </summary>
    Task<GetToxModResponse> GetToxModAsync(GetToxModRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information of the Twitch addon on a title, omits secrets.
    /// <example><br/>Example:<code>
    /// var response = await addonApi.GetTwitchAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/addon/addon/gettwitch">Microsoft Documentation</see>
    /// </summary>
    Task<GetTwitchResponse> GetTwitchAsync(GetTwitchRequest? request = null, CancellationToken cancellationToken = default);
}
