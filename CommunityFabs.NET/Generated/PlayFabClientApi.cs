using CommunityFabs.NET.Common.Models.Client;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabClientApi : PlayFabAreaApi, IPlayFabClientApi {

    [SetsRequiredMembers]
    public PlayFabClientApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabClientJsonContext.Default;

    /// <inheritdoc />
    public Task<AcceptTradeResponse> AcceptTradeAsync(AcceptTradeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AcceptTradeResponse>(new PlayFabApiCall("/Client/AcceptTrade", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddFriendResult> AddFriendAsync(AddFriendRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddFriendResult>(new PlayFabApiCall("/Client/AddFriend", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddGenericIDResult> AddGenericIDAsync(AddGenericIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddGenericIDResult>(new PlayFabApiCall("/Client/AddGenericID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddOrUpdateContactEmailResult> AddOrUpdateContactEmailAsync(AddOrUpdateContactEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddOrUpdateContactEmailResult>(new PlayFabApiCall("/Client/AddOrUpdateContactEmail", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddSharedGroupMembersResult> AddSharedGroupMembersAsync(AddSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddSharedGroupMembersResult>(new PlayFabApiCall("/Client/AddSharedGroupMembers", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddUsernamePasswordResult> AddUsernamePasswordAsync(AddUsernamePasswordRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddUsernamePasswordResult>(new PlayFabApiCall("/Client/AddUsernamePassword", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> AddUserVirtualCurrencyAsync(AddUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Client/AddUserVirtualCurrency", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AndroidDevicePushNotificationRegistrationResult> AndroidDevicePushNotificationRegistrationAsync(AndroidDevicePushNotificationRegistrationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AndroidDevicePushNotificationRegistrationResult>(new PlayFabApiCall("/Client/AndroidDevicePushNotificationRegistration", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<AttributeInstallResult> AttributeInstallAsync(AttributeInstallRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AttributeInstallResult>(new PlayFabApiCall("/Client/AttributeInstall", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<CancelTradeResponse> CancelTradeAsync(CancelTradeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelTradeResponse>(new PlayFabApiCall("/Client/CancelTrade", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConfirmPurchaseResult> ConfirmPurchaseAsync(ConfirmPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConfirmPurchaseResult>(new PlayFabApiCall("/Client/ConfirmPurchase", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumeItemResult> ConsumeItemAsync(ConsumeItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumeItemResult>(new PlayFabApiCall("/Client/ConsumeItem", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumeMicrosoftStoreEntitlementsResponse> ConsumeMicrosoftStoreEntitlementsAsync(ConsumeMicrosoftStoreEntitlementsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumeMicrosoftStoreEntitlementsResponse>(new PlayFabApiCall("/Client/ConsumeMicrosoftStoreEntitlements", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumePS5EntitlementsResult> ConsumePS5EntitlementsAsync(ConsumePS5EntitlementsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumePS5EntitlementsResult>(new PlayFabApiCall("/Client/ConsumePS5Entitlements", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumePSNEntitlementsResult> ConsumePSNEntitlementsAsync(ConsumePSNEntitlementsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumePSNEntitlementsResult>(new PlayFabApiCall("/Client/ConsumePSNEntitlements", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumeXboxEntitlementsResult> ConsumeXboxEntitlementsAsync(ConsumeXboxEntitlementsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumeXboxEntitlementsResult>(new PlayFabApiCall("/Client/ConsumeXboxEntitlements", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateSharedGroupResult> CreateSharedGroupAsync(CreateSharedGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateSharedGroupResult>(new PlayFabApiCall("/Client/CreateSharedGroup", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerCustomPropertiesResult> DeletePlayerCustomPropertiesAsync(DeletePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerCustomPropertiesResult>(new PlayFabApiCall("/Client/DeletePlayerCustomProperties", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExecuteCloudScriptResult> ExecuteCloudScriptAsync(ExecuteCloudScriptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteCloudScriptResult>(new PlayFabApiCall("/Client/ExecuteCloudScript", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAccountInfoResult> GetAccountInfoAsync(GetAccountInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAccountInfoResult>(new PlayFabApiCall("/Client/GetAccountInfo", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAdPlacementsResult> GetAdPlacementsAsync(GetAdPlacementsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAdPlacementsResult>(new PlayFabApiCall("/Client/GetAdPlacements", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListUsersCharactersResult> GetAllUsersCharactersAsync(ListUsersCharactersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListUsersCharactersResult>(new PlayFabApiCall("/Client/GetAllUsersCharacters", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCatalogItemsResult> GetCatalogItemsAsync(GetCatalogItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCatalogItemsResult>(new PlayFabApiCall("/Client/GetCatalogItems", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterDataResult> GetCharacterDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterDataResult>(new PlayFabApiCall("/Client/GetCharacterData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterInventoryResult> GetCharacterInventoryAsync(GetCharacterInventoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterInventoryResult>(new PlayFabApiCall("/Client/GetCharacterInventory", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterLeaderboardResult> GetCharacterLeaderboardAsync(GetCharacterLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterLeaderboardResult>(new PlayFabApiCall("/Client/GetCharacterLeaderboard", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterDataResult> GetCharacterReadOnlyDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterDataResult>(new PlayFabApiCall("/Client/GetCharacterReadOnlyData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterStatisticsResult> GetCharacterStatisticsAsync(GetCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterStatisticsResult>(new PlayFabApiCall("/Client/GetCharacterStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCloudScriptUrlResult> GetCloudScriptUrlAsync(GetCloudScriptUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCloudScriptUrlResult>(new PlayFabApiCall("/Client/GetCloudScriptUrl", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetContentDownloadUrlResult> GetContentDownloadUrlAsync(GetContentDownloadUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetContentDownloadUrlResult>(new PlayFabApiCall("/Client/GetContentDownloadUrl", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<CurrentGamesResult> GetCurrentGamesAsync(CurrentGamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CurrentGamesResult>(new PlayFabApiCall("/Client/GetCurrentGames", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardResult> GetFriendLeaderboardAsync(GetFriendLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardResult>(new PlayFabApiCall("/Client/GetFriendLeaderboard", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFriendLeaderboardAroundCurrentUserResult> GetFriendLeaderboardAroundCurrentUserAsync(GetFriendLeaderboardAroundCurrentUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFriendLeaderboardAroundCurrentUserResult>(new PlayFabApiCall("/Client/GetFriendLeaderboardAroundCurrentUser", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFriendLeaderboardAroundPlayerResult> GetFriendLeaderboardAroundPlayerAsync(GetFriendLeaderboardAroundPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFriendLeaderboardAroundPlayerResult>(new PlayFabApiCall("/Client/GetFriendLeaderboardAroundPlayer", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFriendsListResult> GetFriendsListAsync(GetFriendsListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFriendsListResult>(new PlayFabApiCall("/Client/GetFriendsList", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GameServerRegionsResult> GetGameServerRegionsAsync(GameServerRegionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GameServerRegionsResult>(new PlayFabApiCall("/Client/GetGameServerRegions", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardResult> GetLeaderboardAsync(GetLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardResult>(new PlayFabApiCall("/Client/GetLeaderboard", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardAroundCharacterResult> GetLeaderboardAroundCharacterAsync(GetLeaderboardAroundCharacterRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardAroundCharacterResult>(new PlayFabApiCall("/Client/GetLeaderboardAroundCharacter", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardAroundCurrentUserResult> GetLeaderboardAroundCurrentUserAsync(GetLeaderboardAroundCurrentUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardAroundCurrentUserResult>(new PlayFabApiCall("/Client/GetLeaderboardAroundCurrentUser", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardAroundPlayerResult> GetLeaderboardAroundPlayerAsync(GetLeaderboardAroundPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardAroundPlayerResult>(new PlayFabApiCall("/Client/GetLeaderboardAroundPlayer", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardForUsersCharactersResult> GetLeaderboardForUserCharactersAsync(GetLeaderboardForUsersCharactersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardForUsersCharactersResult>(new PlayFabApiCall("/Client/GetLeaderboardForUserCharacters", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPaymentTokenResult> GetPaymentTokenAsync(GetPaymentTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPaymentTokenResult>(new PlayFabApiCall("/Client/GetPaymentToken", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPhotonAuthenticationTokenResult> GetPhotonAuthenticationTokenAsync(GetPhotonAuthenticationTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPhotonAuthenticationTokenResult>(new PlayFabApiCall("/Client/GetPhotonAuthenticationToken", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerCombinedInfoResult> GetPlayerCombinedInfoAsync(GetPlayerCombinedInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerCombinedInfoResult>(new PlayFabApiCall("/Client/GetPlayerCombinedInfo", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerCustomPropertyResult> GetPlayerCustomPropertyAsync(GetPlayerCustomPropertyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerCustomPropertyResult>(new PlayFabApiCall("/Client/GetPlayerCustomProperty", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerProfileResult> GetPlayerProfileAsync(GetPlayerProfileRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerProfileResult>(new PlayFabApiCall("/Client/GetPlayerProfile", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSegmentsResult> GetPlayerSegmentsAsync(GetPlayerSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSegmentsResult>(new PlayFabApiCall("/Client/GetPlayerSegments", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticsResult> GetPlayerStatisticsAsync(GetPlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticsResult>(new PlayFabApiCall("/Client/GetPlayerStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticVersionsResult> GetPlayerStatisticVersionsAsync(GetPlayerStatisticVersionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticVersionsResult>(new PlayFabApiCall("/Client/GetPlayerStatisticVersions", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerTagsResult> GetPlayerTagsAsync(GetPlayerTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerTagsResult>(new PlayFabApiCall("/Client/GetPlayerTags", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerTradesResponse> GetPlayerTradesAsync(GetPlayerTradesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerTradesResponse>(new PlayFabApiCall("/Client/GetPlayerTrades", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromBattleNetAccountIdsResult> GetPlayFabIDsFromBattleNetAccountIdsAsync(GetPlayFabIDsFromBattleNetAccountIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromBattleNetAccountIdsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromBattleNetAccountIds", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromFacebookIDsResult> GetPlayFabIDsFromFacebookIDsAsync(GetPlayFabIDsFromFacebookIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromFacebookIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromFacebookIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromFacebookInstantGamesIdsResult> GetPlayFabIDsFromFacebookInstantGamesIdsAsync(GetPlayFabIDsFromFacebookInstantGamesIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromFacebookInstantGamesIdsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromFacebookInstantGamesIds", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromGameCenterIDsResult> GetPlayFabIDsFromGameCenterIDsAsync(GetPlayFabIDsFromGameCenterIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromGameCenterIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromGameCenterIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromGenericIDsResult> GetPlayFabIDsFromGenericIDsAsync(GetPlayFabIDsFromGenericIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromGenericIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromGenericIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromGoogleIDsResult> GetPlayFabIDsFromGoogleIDsAsync(GetPlayFabIDsFromGoogleIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromGoogleIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromGoogleIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult> GetPlayFabIDsFromGooglePlayGamesPlayerIDsAsync(GetPlayFabIDsFromGooglePlayGamesPlayerIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromGooglePlayGamesPlayerIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromGooglePlayGamesPlayerIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromKongregateIDsResult> GetPlayFabIDsFromKongregateIDsAsync(GetPlayFabIDsFromKongregateIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromKongregateIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromKongregateIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromNintendoServiceAccountIdsResult> GetPlayFabIDsFromNintendoServiceAccountIdsAsync(GetPlayFabIDsFromNintendoServiceAccountIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromNintendoServiceAccountIdsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromNintendoServiceAccountIds", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> GetPlayFabIDsFromNintendoSwitchDeviceIdsAsync(GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromNintendoSwitchDeviceIds", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromOpenIdsResult> GetPlayFabIDsFromOpenIdSubjectIdentifiersAsync(GetPlayFabIDsFromOpenIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromOpenIdsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromOpenIdSubjectIdentifiers", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromPSNAccountIDsResult> GetPlayFabIDsFromPSNAccountIDsAsync(GetPlayFabIDsFromPSNAccountIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromPSNAccountIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromPSNAccountIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromPSNOnlineIDsResult> GetPlayFabIDsFromPSNOnlineIDsAsync(GetPlayFabIDsFromPSNOnlineIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromPSNOnlineIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromPSNOnlineIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromSteamIDsResult> GetPlayFabIDsFromSteamIDsAsync(GetPlayFabIDsFromSteamIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromSteamIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromSteamIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromSteamNamesResult> GetPlayFabIDsFromSteamNamesAsync(GetPlayFabIDsFromSteamNamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromSteamNamesResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromSteamNames", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromTwitchIDsResult> GetPlayFabIDsFromTwitchIDsAsync(GetPlayFabIDsFromTwitchIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromTwitchIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromTwitchIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromXboxLiveIDsResult> GetPlayFabIDsFromXboxLiveIDsAsync(GetPlayFabIDsFromXboxLiveIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromXboxLiveIDsResult>(new PlayFabApiCall("/Client/GetPlayFabIDsFromXboxLiveIDs", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPublisherDataResult> GetPublisherDataAsync(GetPublisherDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPublisherDataResult>(new PlayFabApiCall("/Client/GetPublisherData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPurchaseResult> GetPurchaseAsync(GetPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPurchaseResult>(new PlayFabApiCall("/Client/GetPurchase", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSharedGroupDataResult> GetSharedGroupDataAsync(GetSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSharedGroupDataResult>(new PlayFabApiCall("/Client/GetSharedGroupData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStoreItemsResult> GetStoreItemsAsync(GetStoreItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStoreItemsResult>(new PlayFabApiCall("/Client/GetStoreItems", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTimeResult> GetTimeAsync(GetTimeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTimeResult>(new PlayFabApiCall("/Client/GetTime", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleDataResult> GetTitleDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleDataResult>(new PlayFabApiCall("/Client/GetTitleData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleNewsResult> GetTitleNewsAsync(GetTitleNewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleNewsResult>(new PlayFabApiCall("/Client/GetTitleNews", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitlePublicKeyResult> GetTitlePublicKeyAsync(GetTitlePublicKeyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitlePublicKeyResult>(new PlayFabApiCall("/Client/GetTitlePublicKey", PlayFabAuthType.None, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTradeStatusResponse> GetTradeStatusAsync(GetTradeStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTradeStatusResponse>(new PlayFabApiCall("/Client/GetTradeStatus", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserCombinedInfoResult> GetUserCombinedInfoAsync(GetUserCombinedInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserCombinedInfoResult>(new PlayFabApiCall("/Client/GetUserCombinedInfo", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Client/GetUserData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserInventoryResult> GetUserInventoryAsync(GetUserInventoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserInventoryResult>(new PlayFabApiCall("/Client/GetUserInventory", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Client/GetUserPublisherData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Client/GetUserPublisherReadOnlyData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Client/GetUserReadOnlyData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserStatisticsResult> GetUserStatisticsAsync(GetUserStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserStatisticsResult>(new PlayFabApiCall("/Client/GetUserStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantCharacterToUserResult> GrantCharacterToUserAsync(GrantCharacterToUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantCharacterToUserResult>(new PlayFabApiCall("/Client/GrantCharacterToUser", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkAndroidDeviceIDResult> LinkAndroidDeviceIDAsync(LinkAndroidDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkAndroidDeviceIDResult>(new PlayFabApiCall("/Client/LinkAndroidDeviceID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkAppleAsync(LinkAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Client/LinkApple", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> LinkBattleNetAccountAsync(LinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/LinkBattleNetAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkCustomIDResult> LinkCustomIDAsync(LinkCustomIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkCustomIDResult>(new PlayFabApiCall("/Client/LinkCustomID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkFacebookAccountResult> LinkFacebookAccountAsync(LinkFacebookAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkFacebookAccountResult>(new PlayFabApiCall("/Client/LinkFacebookAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkFacebookInstantGamesIdResult> LinkFacebookInstantGamesIdAsync(LinkFacebookInstantGamesIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkFacebookInstantGamesIdResult>(new PlayFabApiCall("/Client/LinkFacebookInstantGamesId", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkGameCenterAccountResult> LinkGameCenterAccountAsync(LinkGameCenterAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkGameCenterAccountResult>(new PlayFabApiCall("/Client/LinkGameCenterAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkGoogleAccountResult> LinkGoogleAccountAsync(LinkGoogleAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkGoogleAccountResult>(new PlayFabApiCall("/Client/LinkGoogleAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkGooglePlayGamesServicesAccountResult> LinkGooglePlayGamesServicesAccountAsync(LinkGooglePlayGamesServicesAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkGooglePlayGamesServicesAccountResult>(new PlayFabApiCall("/Client/LinkGooglePlayGamesServicesAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkIOSDeviceIDResult> LinkIOSDeviceIDAsync(LinkIOSDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkIOSDeviceIDResult>(new PlayFabApiCall("/Client/LinkIOSDeviceID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkKongregateAccountResult> LinkKongregateAsync(LinkKongregateAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkKongregateAccountResult>(new PlayFabApiCall("/Client/LinkKongregate", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkNintendoServiceAccountAsync(LinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Client/LinkNintendoServiceAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkNintendoSwitchDeviceIdResult> LinkNintendoSwitchDeviceIdAsync(LinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkNintendoSwitchDeviceIdResult>(new PlayFabApiCall("/Client/LinkNintendoSwitchDeviceId", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkOpenIdConnectAsync(LinkOpenIdConnectRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Client/LinkOpenIdConnect", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkPSNAccountResult> LinkPSNAccountAsync(LinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkPSNAccountResult>(new PlayFabApiCall("/Client/LinkPSNAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkSteamAccountResult> LinkSteamAccountAsync(LinkSteamAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkSteamAccountResult>(new PlayFabApiCall("/Client/LinkSteamAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkTwitchAccountResult> LinkTwitchAsync(LinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkTwitchAccountResult>(new PlayFabApiCall("/Client/LinkTwitch", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkXboxAccountResult> LinkXboxAccountAsync(LinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkXboxAccountResult>(new PlayFabApiCall("/Client/LinkXboxAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListPlayerCustomPropertiesResult> ListPlayerCustomPropertiesAsync(ListPlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListPlayerCustomPropertiesResult>(new PlayFabApiCall("/Client/ListPlayerCustomProperties", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<LogEventResult> LogEventAsync(LogEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LogEventResult>(new PlayFabApiCall("/Client/LogEvent", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithAndroidDeviceIDAsync(LoginWithAndroidDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithAndroidDeviceID", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithAppleAsync(LoginWithAppleRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithApple", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithBattleNetAsync(LoginWithBattleNetRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithBattleNet", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithCustomIDAsync(LoginWithCustomIDRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithCustomID", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithEmailAddressAsync(LoginWithEmailAddressRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithEmailAddress", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithFacebookAsync(LoginWithFacebookRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithFacebook", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithFacebookInstantGamesIdAsync(LoginWithFacebookInstantGamesIdRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithFacebookInstantGamesId", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithGameCenterAsync(LoginWithGameCenterRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithGameCenter", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithGoogleAccountAsync(LoginWithGoogleAccountRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithGoogleAccount", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithGooglePlayGamesServicesAsync(LoginWithGooglePlayGamesServicesRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithGooglePlayGamesServices", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithIOSDeviceIDAsync(LoginWithIOSDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithIOSDeviceID", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithKongregateAsync(LoginWithKongregateRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithKongregate", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithNintendoServiceAccountAsync(LoginWithNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithNintendoServiceAccount", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithNintendoSwitchDeviceIdAsync(LoginWithNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithNintendoSwitchDeviceId", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithOpenIdConnectAsync(LoginWithOpenIdConnectRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithOpenIdConnect", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithPlayFabAsync(LoginWithPlayFabRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithPlayFab", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithPSNAsync(LoginWithPSNRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithPSN", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithSteamAsync(LoginWithSteamRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithSteam", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithTwitchAsync(LoginWithTwitchRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithTwitch", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public async Task<LoginResult> LoginWithXboxAsync(LoginWithXboxRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<LoginResult>(new PlayFabApiCall("/Client/LoginWithXbox", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public Task<MatchmakeResult> MatchmakeAsync(MatchmakeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<MatchmakeResult>(new PlayFabApiCall("/Client/Matchmake", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<OpenTradeResponse> OpenTradeAsync(OpenTradeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<OpenTradeResponse>(new PlayFabApiCall("/Client/OpenTrade", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<PayForPurchaseResult> PayForPurchaseAsync(PayForPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PayForPurchaseResult>(new PlayFabApiCall("/Client/PayForPurchase", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<PurchaseItemResult> PurchaseItemAsync(PurchaseItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<PurchaseItemResult>(new PlayFabApiCall("/Client/PurchaseItem", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemCouponResult> RedeemCouponAsync(RedeemCouponRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemCouponResult>(new PlayFabApiCall("/Client/RedeemCoupon", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> RefreshPSNAuthTokenAsync(RefreshPSNAuthTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/RefreshPSNAuthToken", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RegisterForIOSPushNotificationResult> RegisterForIOSPushNotificationAsync(RegisterForIOSPushNotificationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RegisterForIOSPushNotificationResult>(new PlayFabApiCall("/Client/RegisterForIOSPushNotification", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public async Task<RegisterPlayFabUserResult> RegisterPlayFabUserAsync(RegisterPlayFabUserRequest? request = null, CancellationToken cancellationToken = default)
    {
        var result = await SendAsync<RegisterPlayFabUserResult>(new PlayFabApiCall("/Client/RegisterPlayFabUser", PlayFabAuthType.None, request), cancellationToken).ConfigureAwait(false);

        Client.AuthContext.Replace(result.SessionTicket, result.EntityToken?.EntityToken, result.PlayFabId, result.EntityToken?.Entity?.Id, result.EntityToken?.Entity?.Type);

        return result;
    }

    /// <inheritdoc />
    public Task<RemoveContactEmailResult> RemoveContactEmailAsync(RemoveContactEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveContactEmailResult>(new PlayFabApiCall("/Client/RemoveContactEmail", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveFriendResult> RemoveFriendAsync(RemoveFriendRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveFriendResult>(new PlayFabApiCall("/Client/RemoveFriend", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveGenericIDResult> RemoveGenericIDAsync(RemoveGenericIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveGenericIDResult>(new PlayFabApiCall("/Client/RemoveGenericID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveSharedGroupMembersResult> RemoveSharedGroupMembersAsync(RemoveSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveSharedGroupMembersResult>(new PlayFabApiCall("/Client/RemoveSharedGroupMembers", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReportAdActivityResult> ReportAdActivityAsync(ReportAdActivityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReportAdActivityResult>(new PlayFabApiCall("/Client/ReportAdActivity", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> ReportDeviceInfoAsync(DeviceInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/ReportDeviceInfo", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReportPlayerClientResult> ReportPlayerAsync(ReportPlayerClientRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReportPlayerClientResult>(new PlayFabApiCall("/Client/ReportPlayer", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RestoreIOSPurchasesResult> RestoreIOSPurchasesAsync(RestoreIOSPurchasesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RestoreIOSPurchasesResult>(new PlayFabApiCall("/Client/RestoreIOSPurchases", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RewardAdActivityResult> RewardAdActivityAsync(RewardAdActivityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RewardAdActivityResult>(new PlayFabApiCall("/Client/RewardAdActivity", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<RunCloudScriptResult> RunCloudScriptAsync(RunCloudScriptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RunCloudScriptResult>(new PlayFabApiCall("/Client/RunCloudScript", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendAccountRecoveryEmailResult> SendAccountRecoveryEmailAsync(SendAccountRecoveryEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendAccountRecoveryEmailResult>(new PlayFabApiCall("/Client/SendAccountRecoveryEmail", PlayFabAuthType.None, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetFriendTagsResult> SetFriendTagsAsync(SetFriendTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetFriendTagsResult>(new PlayFabApiCall("/Client/SetFriendTags", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPlayerSecretResult> SetPlayerSecretAsync(SetPlayerSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPlayerSecretResult>(new PlayFabApiCall("/Client/SetPlayerSecret", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<StartGameResult> StartGameAsync(StartGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<StartGameResult>(new PlayFabApiCall("/Client/StartGame", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<StartPurchaseResult> StartPurchaseAsync(StartPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<StartPurchaseResult>(new PlayFabApiCall("/Client/StartPurchase", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> SubtractUserVirtualCurrencyAsync(SubtractUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Client/SubtractUserVirtualCurrency", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkAndroidDeviceIDResult> UnlinkAndroidDeviceIDAsync(UnlinkAndroidDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkAndroidDeviceIDResult>(new PlayFabApiCall("/Client/UnlinkAndroidDeviceID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkAppleAsync(UnlinkAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/UnlinkApple", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkBattleNetAccountAsync(UnlinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/UnlinkBattleNetAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkCustomIDResult> UnlinkCustomIDAsync(UnlinkCustomIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkCustomIDResult>(new PlayFabApiCall("/Client/UnlinkCustomID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkFacebookAccountResult> UnlinkFacebookAccountAsync(UnlinkFacebookAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkFacebookAccountResult>(new PlayFabApiCall("/Client/UnlinkFacebookAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkFacebookInstantGamesIdResult> UnlinkFacebookInstantGamesIdAsync(UnlinkFacebookInstantGamesIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkFacebookInstantGamesIdResult>(new PlayFabApiCall("/Client/UnlinkFacebookInstantGamesId", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkGameCenterAccountResult> UnlinkGameCenterAccountAsync(UnlinkGameCenterAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkGameCenterAccountResult>(new PlayFabApiCall("/Client/UnlinkGameCenterAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkGoogleAccountResult> UnlinkGoogleAccountAsync(UnlinkGoogleAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkGoogleAccountResult>(new PlayFabApiCall("/Client/UnlinkGoogleAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkGooglePlayGamesServicesAccountResult> UnlinkGooglePlayGamesServicesAccountAsync(UnlinkGooglePlayGamesServicesAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkGooglePlayGamesServicesAccountResult>(new PlayFabApiCall("/Client/UnlinkGooglePlayGamesServicesAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkIOSDeviceIDResult> UnlinkIOSDeviceIDAsync(UnlinkIOSDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkIOSDeviceIDResult>(new PlayFabApiCall("/Client/UnlinkIOSDeviceID", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkKongregateAccountResult> UnlinkKongregateAsync(UnlinkKongregateAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkKongregateAccountResult>(new PlayFabApiCall("/Client/UnlinkKongregate", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkNintendoServiceAccountAsync(UnlinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/UnlinkNintendoServiceAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkNintendoSwitchDeviceIdResult> UnlinkNintendoSwitchDeviceIdAsync(UnlinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkNintendoSwitchDeviceIdResult>(new PlayFabApiCall("/Client/UnlinkNintendoSwitchDeviceId", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkOpenIdConnectAsync(UnlinkOpenIdConnectRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/UnlinkOpenIdConnect", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkPSNAccountResult> UnlinkPSNAccountAsync(UnlinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkPSNAccountResult>(new PlayFabApiCall("/Client/UnlinkPSNAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkSteamAccountResult> UnlinkSteamAccountAsync(UnlinkSteamAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkSteamAccountResult>(new PlayFabApiCall("/Client/UnlinkSteamAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkTwitchAccountResult> UnlinkTwitchAsync(UnlinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkTwitchAccountResult>(new PlayFabApiCall("/Client/UnlinkTwitch", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkXboxAccountResult> UnlinkXboxAccountAsync(UnlinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkXboxAccountResult>(new PlayFabApiCall("/Client/UnlinkXboxAccount", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlockContainerItemResult> UnlockContainerInstanceAsync(UnlockContainerInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlockContainerItemResult>(new PlayFabApiCall("/Client/UnlockContainerInstance", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlockContainerItemResult> UnlockContainerItemAsync(UnlockContainerItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlockContainerItemResult>(new PlayFabApiCall("/Client/UnlockContainerItem", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateAvatarUrlAsync(UpdateAvatarUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Client/UpdateAvatarUrl", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterDataResult> UpdateCharacterDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterDataResult>(new PlayFabApiCall("/Client/UpdateCharacterData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterStatisticsResult> UpdateCharacterStatisticsAsync(UpdateCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterStatisticsResult>(new PlayFabApiCall("/Client/UpdateCharacterStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerCustomPropertiesResult> UpdatePlayerCustomPropertiesAsync(UpdatePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerCustomPropertiesResult>(new PlayFabApiCall("/Client/UpdatePlayerCustomProperties", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerStatisticsResult> UpdatePlayerStatisticsAsync(UpdatePlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerStatisticsResult>(new PlayFabApiCall("/Client/UpdatePlayerStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateSharedGroupDataResult> UpdateSharedGroupDataAsync(UpdateSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateSharedGroupDataResult>(new PlayFabApiCall("/Client/UpdateSharedGroupData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Client/UpdateUserData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Client/UpdateUserPublisherData", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserStatisticsResult> UpdateUserStatisticsAsync(UpdateUserStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserStatisticsResult>(new PlayFabApiCall("/Client/UpdateUserStatistics", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserTitleDisplayNameResult> UpdateUserTitleDisplayNameAsync(UpdateUserTitleDisplayNameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserTitleDisplayNameResult>(new PlayFabApiCall("/Client/UpdateUserTitleDisplayName", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ValidateAmazonReceiptResult> ValidateAmazonIAPReceiptAsync(ValidateAmazonReceiptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateAmazonReceiptResult>(new PlayFabApiCall("/Client/ValidateAmazonIAPReceipt", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ValidateGooglePlayPurchaseResult> ValidateGooglePlayPurchaseAsync(ValidateGooglePlayPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateGooglePlayPurchaseResult>(new PlayFabApiCall("/Client/ValidateGooglePlayPurchase", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ValidateIOSReceiptResult> ValidateIOSReceiptAsync(ValidateIOSReceiptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateIOSReceiptResult>(new PlayFabApiCall("/Client/ValidateIOSReceipt", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<ValidateWindowsReceiptResult> ValidateWindowsStoreReceiptAsync(ValidateWindowsReceiptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateWindowsReceiptResult>(new PlayFabApiCall("/Client/ValidateWindowsStoreReceipt", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WriteCharacterEventAsync(WriteClientCharacterEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Client/WriteCharacterEvent", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WritePlayerEventAsync(WriteClientPlayerEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Client/WritePlayerEvent", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WriteTitleEventAsync(WriteTitleEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Client/WriteTitleEvent", PlayFabAuthType.ClientSessionTicket, request), cancellationToken);

}
