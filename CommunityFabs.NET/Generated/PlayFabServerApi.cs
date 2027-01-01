using CommunityFabs.NET.Common.Models.Server;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabServerApi : PlayFabAreaApi, IPlayFabServerApi {

    [SetsRequiredMembers]
    public PlayFabServerApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabServerJsonContext.Default;

    /// <inheritdoc />
    public Task<ModifyCharacterVirtualCurrencyResult> AddCharacterVirtualCurrencyAsync(AddCharacterVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyCharacterVirtualCurrencyResult>(new PlayFabApiCall("/Server/AddCharacterVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> AddFriendAsync(AddFriendRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/AddFriend", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> AddGenericIDAsync(AddGenericIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/AddGenericID", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddOrUpdateContactEmailResult> AddOrUpdateContactEmailAsync(AddOrUpdateContactEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddOrUpdateContactEmailResult>(new PlayFabApiCall("/Server/AddOrUpdateContactEmail", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddPlayerTagResult> AddPlayerTagAsync(AddPlayerTagRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddPlayerTagResult>(new PlayFabApiCall("/Server/AddPlayerTag", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddSharedGroupMembersResult> AddSharedGroupMembersAsync(AddSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddSharedGroupMembersResult>(new PlayFabApiCall("/Server/AddSharedGroupMembers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> AddUserVirtualCurrencyAsync(AddUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Server/AddUserVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AuthenticateSessionTicketResult> AuthenticateSessionTicketAsync(AuthenticateSessionTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AuthenticateSessionTicketResult>(new PlayFabApiCall("/Server/AuthenticateSessionTicket", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AwardSteamAchievementResult> AwardSteamAchievementAsync(AwardSteamAchievementRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AwardSteamAchievementResult>(new PlayFabApiCall("/Server/AwardSteamAchievement", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BanUsersResult> BanUsersAsync(BanUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BanUsersResult>(new PlayFabApiCall("/Server/BanUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ConsumeItemResult> ConsumeItemAsync(ConsumeItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ConsumeItemResult>(new PlayFabApiCall("/Server/ConsumeItem", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateSharedGroupResult> CreateSharedGroupAsync(CreateSharedGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateSharedGroupResult>(new PlayFabApiCall("/Server/CreateSharedGroup", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteCharacterFromUserResult> DeleteCharacterFromUserAsync(DeleteCharacterFromUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteCharacterFromUserResult>(new PlayFabApiCall("/Server/DeleteCharacterFromUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerResult> DeletePlayerAsync(DeletePlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerResult>(new PlayFabApiCall("/Server/DeletePlayer", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerCustomPropertiesResult> DeletePlayerCustomPropertiesAsync(DeletePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerCustomPropertiesResult>(new PlayFabApiCall("/Server/DeletePlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePushNotificationTemplateResult> DeletePushNotificationTemplateAsync(DeletePushNotificationTemplateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePushNotificationTemplateResult>(new PlayFabApiCall("/Server/DeletePushNotificationTemplate", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteSharedGroupAsync(DeleteSharedGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/DeleteSharedGroup", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteUsersResult> DeleteUsersAsync(DeleteUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteUsersResult>(new PlayFabApiCall("/Server/DeleteUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeregisterGameResponse> DeregisterGameAsync(DeregisterGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeregisterGameResponse>(new PlayFabApiCall("/Server/DeregisterGame", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EvaluateRandomResultTableResult> EvaluateRandomResultTableAsync(EvaluateRandomResultTableRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EvaluateRandomResultTableResult>(new PlayFabApiCall("/Server/EvaluateRandomResultTable", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExecuteCloudScriptResult> ExecuteCloudScriptAsync(ExecuteCloudScriptServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteCloudScriptResult>(new PlayFabApiCall("/Server/ExecuteCloudScript", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExportPlayersInSegmentResult> ExportPlayersInSegmentAsync(ExportPlayersInSegmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExportPlayersInSegmentResult>(new PlayFabApiCall("/Server/ExportPlayersInSegment", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAllActionGroupsResult> GetAllActionGroupsAsync(GetAllActionGroupsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAllActionGroupsResult>(new PlayFabApiCall("/Server/GetAllActionGroups", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAllSegmentsResult> GetAllSegmentsAsync(GetAllSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAllSegmentsResult>(new PlayFabApiCall("/Server/GetAllSegments", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListUsersCharactersResult> GetAllUsersCharactersAsync(ListUsersCharactersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListUsersCharactersResult>(new PlayFabApiCall("/Server/GetAllUsersCharacters", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCatalogItemsResult> GetCatalogItemsAsync(GetCatalogItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCatalogItemsResult>(new PlayFabApiCall("/Server/GetCatalogItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterDataResult> GetCharacterDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterDataResult>(new PlayFabApiCall("/Server/GetCharacterData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterDataResult> GetCharacterInternalDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterDataResult>(new PlayFabApiCall("/Server/GetCharacterInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterInventoryResult> GetCharacterInventoryAsync(GetCharacterInventoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterInventoryResult>(new PlayFabApiCall("/Server/GetCharacterInventory", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterLeaderboardResult> GetCharacterLeaderboardAsync(GetCharacterLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterLeaderboardResult>(new PlayFabApiCall("/Server/GetCharacterLeaderboard", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterDataResult> GetCharacterReadOnlyDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterDataResult>(new PlayFabApiCall("/Server/GetCharacterReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCharacterStatisticsResult> GetCharacterStatisticsAsync(GetCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCharacterStatisticsResult>(new PlayFabApiCall("/Server/GetCharacterStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetContentDownloadUrlResult> GetContentDownloadUrlAsync(GetContentDownloadUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetContentDownloadUrlResult>(new PlayFabApiCall("/Server/GetContentDownloadUrl", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardResult> GetFriendLeaderboardAsync(GetFriendLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardResult>(new PlayFabApiCall("/Server/GetFriendLeaderboard", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFriendsListResult> GetFriendsListAsync(GetFriendsListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFriendsListResult>(new PlayFabApiCall("/Server/GetFriendsList", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardResult> GetLeaderboardAsync(GetLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardResult>(new PlayFabApiCall("/Server/GetLeaderboard", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardAroundCharacterResult> GetLeaderboardAroundCharacterAsync(GetLeaderboardAroundCharacterRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardAroundCharacterResult>(new PlayFabApiCall("/Server/GetLeaderboardAroundCharacter", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardAroundUserResult> GetLeaderboardAroundUserAsync(GetLeaderboardAroundUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardAroundUserResult>(new PlayFabApiCall("/Server/GetLeaderboardAroundUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardForUsersCharactersResult> GetLeaderboardForUserCharactersAsync(GetLeaderboardForUsersCharactersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardForUsersCharactersResult>(new PlayFabApiCall("/Server/GetLeaderboardForUserCharacters", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerCombinedInfoResult> GetPlayerCombinedInfoAsync(GetPlayerCombinedInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerCombinedInfoResult>(new PlayFabApiCall("/Server/GetPlayerCombinedInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerCustomPropertyResult> GetPlayerCustomPropertyAsync(GetPlayerCustomPropertyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerCustomPropertyResult>(new PlayFabApiCall("/Server/GetPlayerCustomProperty", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerProfileResult> GetPlayerProfileAsync(GetPlayerProfileRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerProfileResult>(new PlayFabApiCall("/Server/GetPlayerProfile", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSegmentsResult> GetPlayerSegmentsAsync(GetPlayersSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSegmentsResult>(new PlayFabApiCall("/Server/GetPlayerSegments", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticsResult> GetPlayerStatisticsAsync(GetPlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticsResult>(new PlayFabApiCall("/Server/GetPlayerStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticVersionsResult> GetPlayerStatisticVersionsAsync(GetPlayerStatisticVersionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticVersionsResult>(new PlayFabApiCall("/Server/GetPlayerStatisticVersions", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerTagsResult> GetPlayerTagsAsync(GetPlayerTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerTagsResult>(new PlayFabApiCall("/Server/GetPlayerTags", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromBattleNetAccountIdsResult> GetPlayFabIDsFromBattleNetAccountIdsAsync(GetPlayFabIDsFromBattleNetAccountIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromBattleNetAccountIdsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromBattleNetAccountIds", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromFacebookIDsResult> GetPlayFabIDsFromFacebookIDsAsync(GetPlayFabIDsFromFacebookIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromFacebookIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromFacebookIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromFacebookInstantGamesIdsResult> GetPlayFabIDsFromFacebookInstantGamesIdsAsync(GetPlayFabIDsFromFacebookInstantGamesIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromFacebookInstantGamesIdsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromFacebookInstantGamesIds", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromGenericIDsResult> GetPlayFabIDsFromGenericIDsAsync(GetPlayFabIDsFromGenericIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromGenericIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromGenericIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromNintendoServiceAccountIdsResult> GetPlayFabIDsFromNintendoServiceAccountIdsAsync(GetPlayFabIDsFromNintendoServiceAccountIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromNintendoServiceAccountIdsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromNintendoServiceAccountIds", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> GetPlayFabIDsFromNintendoSwitchDeviceIdsAsync(GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromNintendoSwitchDeviceIds", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromOpenIdsResult> GetPlayFabIDsFromOpenIdSubjectIdentifiersAsync(GetPlayFabIDsFromOpenIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromOpenIdsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromOpenIdSubjectIdentifiers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromPSNAccountIDsResult> GetPlayFabIDsFromPSNAccountIDsAsync(GetPlayFabIDsFromPSNAccountIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromPSNAccountIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromPSNAccountIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromPSNOnlineIDsResult> GetPlayFabIDsFromPSNOnlineIDsAsync(GetPlayFabIDsFromPSNOnlineIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromPSNOnlineIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromPSNOnlineIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromServerCustomIDsResult> GetPlayFabIDsFromServerCustomIDsAsync(GetPlayFabIDsFromServerCustomIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromServerCustomIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromServerCustomIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromSteamIDsResult> GetPlayFabIDsFromSteamIDsAsync(GetPlayFabIDsFromSteamIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromSteamIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromSteamIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromSteamNamesResult> GetPlayFabIDsFromSteamNamesAsync(GetPlayFabIDsFromSteamNamesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromSteamNamesResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromSteamNames", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromTwitchIDsResult> GetPlayFabIDsFromTwitchIDsAsync(GetPlayFabIDsFromTwitchIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromTwitchIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromTwitchIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayFabIDsFromXboxLiveIDsResult> GetPlayFabIDsFromXboxLiveIDsAsync(GetPlayFabIDsFromXboxLiveIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayFabIDsFromXboxLiveIDsResult>(new PlayFabApiCall("/Server/GetPlayFabIDsFromXboxLiveIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPublisherDataResult> GetPublisherDataAsync(GetPublisherDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPublisherDataResult>(new PlayFabApiCall("/Server/GetPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetRandomResultTablesResult> GetRandomResultTablesAsync(GetRandomResultTablesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetRandomResultTablesResult>(new PlayFabApiCall("/Server/GetRandomResultTables", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayersInSegmentExportResponse> GetSegmentExportAsync(GetPlayersInSegmentExportRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayersInSegmentExportResponse>(new PlayFabApiCall("/Server/GetSegmentExport", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSegmentPlayerCountResult> GetSegmentPlayerCountAsync(GetSegmentPlayerCountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSegmentPlayerCountResult>(new PlayFabApiCall("/Server/GetSegmentPlayerCount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetServerCustomIDsFromPlayFabIDsResult> GetServerCustomIDsFromPlayFabIDsAsync(GetServerCustomIDsFromPlayFabIDsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetServerCustomIDsFromPlayFabIDsResult>(new PlayFabApiCall("/Server/GetServerCustomIDsFromPlayFabIDs", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSharedGroupDataResult> GetSharedGroupDataAsync(GetSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSharedGroupDataResult>(new PlayFabApiCall("/Server/GetSharedGroupData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStoreItemsResult> GetStoreItemsAsync(GetStoreItemsServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStoreItemsResult>(new PlayFabApiCall("/Server/GetStoreItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTimeResult> GetTimeAsync(GetTimeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTimeResult>(new PlayFabApiCall("/Server/GetTime", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleDataResult> GetTitleDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleDataResult>(new PlayFabApiCall("/Server/GetTitleData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleDataResult> GetTitleInternalDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleDataResult>(new PlayFabApiCall("/Server/GetTitleInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleNewsResult> GetTitleNewsAsync(GetTitleNewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleNewsResult>(new PlayFabApiCall("/Server/GetTitleNews", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserAccountInfoResult> GetUserAccountInfoAsync(GetUserAccountInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserAccountInfoResult>(new PlayFabApiCall("/Server/GetUserAccountInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserBansResult> GetUserBansAsync(GetUserBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserBansResult>(new PlayFabApiCall("/Server/GetUserBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserInventoryResult> GetUserInventoryAsync(GetUserInventoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserInventoryResult>(new PlayFabApiCall("/Server/GetUserInventory", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserPublisherInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserPublisherReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Server/GetUserReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserStatisticsResult> GetUserStatisticsAsync(GetUserStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserStatisticsResult>(new PlayFabApiCall("/Server/GetUserStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantCharacterToUserResult> GrantCharacterToUserAsync(GrantCharacterToUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantCharacterToUserResult>(new PlayFabApiCall("/Server/GrantCharacterToUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantItemsToCharacterResult> GrantItemsToCharacterAsync(GrantItemsToCharacterRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantItemsToCharacterResult>(new PlayFabApiCall("/Server/GrantItemsToCharacter", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantItemsToUserResult> GrantItemsToUserAsync(GrantItemsToUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantItemsToUserResult>(new PlayFabApiCall("/Server/GrantItemsToUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantItemsToUsersResult> GrantItemsToUsersAsync(GrantItemsToUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantItemsToUsersResult>(new PlayFabApiCall("/Server/GrantItemsToUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkBattleNetAccountAsync(LinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/LinkBattleNetAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkNintendoServiceAccountAsync(LinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/LinkNintendoServiceAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkNintendoServiceAccountSubjectAsync(LinkNintendoServiceAccountSubjectRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/LinkNintendoServiceAccountSubject", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkNintendoSwitchDeviceIdResult> LinkNintendoSwitchDeviceIdAsync(LinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkNintendoSwitchDeviceIdResult>(new PlayFabApiCall("/Server/LinkNintendoSwitchDeviceId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkPSNAccountResult> LinkPSNAccountAsync(LinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkPSNAccountResult>(new PlayFabApiCall("/Server/LinkPSNAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkPSNIdResponse> LinkPSNIdAsync(LinkPSNIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkPSNIdResponse>(new PlayFabApiCall("/Server/LinkPSNId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkServerCustomIdResult> LinkServerCustomIdAsync(LinkServerCustomIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkServerCustomIdResult>(new PlayFabApiCall("/Server/LinkServerCustomId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkSteamIdResult> LinkSteamIdAsync(LinkSteamIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkSteamIdResult>(new PlayFabApiCall("/Server/LinkSteamId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> LinkTwitchAccountAsync(LinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/LinkTwitchAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkXboxAccountResult> LinkXboxAccountAsync(LinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkXboxAccountResult>(new PlayFabApiCall("/Server/LinkXboxAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LinkXboxAccountResult> LinkXboxIdAsync(LinkXboxIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LinkXboxAccountResult>(new PlayFabApiCall("/Server/LinkXboxId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListPlayerCustomPropertiesResult> ListPlayerCustomPropertiesAsync(ListPlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListPlayerCustomPropertiesResult>(new PlayFabApiCall("/Server/ListPlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LogEventResult> LogEventAsync(LogEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LogEventResult>(new PlayFabApiCall("/Server/LogEvent", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithAndroidDeviceIDAsync(LoginWithAndroidDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithAndroidDeviceID", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithBattleNetAsync(LoginWithBattleNetRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithBattleNet", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithCustomIDAsync(LoginWithCustomIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithCustomID", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithIOSDeviceIDAsync(LoginWithIOSDeviceIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithIOSDeviceID", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithNintendoServiceAccountAsync(LoginWithNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithNintendoServiceAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithPSNAsync(LoginWithPSNRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithPSN", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithServerCustomIdAsync(LoginWithServerCustomIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithServerCustomId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithSteamIdAsync(LoginWithSteamIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithSteamId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithTwitchAsync(LoginWithTwitchRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithTwitch", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithXboxAsync(LoginWithXboxRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithXbox", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ServerLoginResult> LoginWithXboxIdAsync(LoginWithXboxIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ServerLoginResult>(new PlayFabApiCall("/Server/LoginWithXboxId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyItemUsesResult> ModifyItemUsesAsync(ModifyItemUsesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyItemUsesResult>(new PlayFabApiCall("/Server/ModifyItemUses", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<MoveItemToCharacterFromCharacterResult> MoveItemToCharacterFromCharacterAsync(MoveItemToCharacterFromCharacterRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<MoveItemToCharacterFromCharacterResult>(new PlayFabApiCall("/Server/MoveItemToCharacterFromCharacter", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<MoveItemToCharacterFromUserResult> MoveItemToCharacterFromUserAsync(MoveItemToCharacterFromUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<MoveItemToCharacterFromUserResult>(new PlayFabApiCall("/Server/MoveItemToCharacterFromUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<MoveItemToUserFromCharacterResult> MoveItemToUserFromCharacterAsync(MoveItemToUserFromCharacterRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<MoveItemToUserFromCharacterResult>(new PlayFabApiCall("/Server/MoveItemToUserFromCharacter", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<NotifyMatchmakerPlayerLeftResult> NotifyMatchmakerPlayerLeftAsync(NotifyMatchmakerPlayerLeftRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<NotifyMatchmakerPlayerLeftResult>(new PlayFabApiCall("/Server/NotifyMatchmakerPlayerLeft", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemCouponResult> RedeemCouponAsync(RedeemCouponRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemCouponResult>(new PlayFabApiCall("/Server/RedeemCoupon", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RedeemMatchmakerTicketResult> RedeemMatchmakerTicketAsync(RedeemMatchmakerTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RedeemMatchmakerTicketResult>(new PlayFabApiCall("/Server/RedeemMatchmakerTicket", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RefreshGameServerInstanceHeartbeatResult> RefreshGameServerInstanceHeartbeatAsync(RefreshGameServerInstanceHeartbeatRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RefreshGameServerInstanceHeartbeatResult>(new PlayFabApiCall("/Server/RefreshGameServerInstanceHeartbeat", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RegisterGameResponse> RegisterGameAsync(RegisterGameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RegisterGameResponse>(new PlayFabApiCall("/Server/RegisterGame", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> RemoveFriendAsync(RemoveFriendRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/RemoveFriend", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> RemoveGenericIDAsync(RemoveGenericIDRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/RemoveGenericID", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemovePlayerTagResult> RemovePlayerTagAsync(RemovePlayerTagRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemovePlayerTagResult>(new PlayFabApiCall("/Server/RemovePlayerTag", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveSharedGroupMembersResult> RemoveSharedGroupMembersAsync(RemoveSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveSharedGroupMembersResult>(new PlayFabApiCall("/Server/RemoveSharedGroupMembers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ReportPlayerServerResult> ReportPlayerAsync(ReportPlayerServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ReportPlayerServerResult>(new PlayFabApiCall("/Server/ReportPlayer", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeAllBansForUserResult> RevokeAllBansForUserAsync(RevokeAllBansForUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeAllBansForUserResult>(new PlayFabApiCall("/Server/RevokeAllBansForUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeBansResult> RevokeBansAsync(RevokeBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeBansResult>(new PlayFabApiCall("/Server/RevokeBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeInventoryResult> RevokeInventoryItemAsync(RevokeInventoryItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeInventoryResult>(new PlayFabApiCall("/Server/RevokeInventoryItem", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeInventoryItemsResult> RevokeInventoryItemsAsync(RevokeInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeInventoryItemsResult>(new PlayFabApiCall("/Server/RevokeInventoryItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SavePushNotificationTemplateResult> SavePushNotificationTemplateAsync(SavePushNotificationTemplateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SavePushNotificationTemplateResult>(new PlayFabApiCall("/Server/SavePushNotificationTemplate", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendCustomAccountRecoveryEmailResult> SendCustomAccountRecoveryEmailAsync(SendCustomAccountRecoveryEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendCustomAccountRecoveryEmailResult>(new PlayFabApiCall("/Server/SendCustomAccountRecoveryEmail", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendEmailFromTemplateResult> SendEmailFromTemplateAsync(SendEmailFromTemplateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendEmailFromTemplateResult>(new PlayFabApiCall("/Server/SendEmailFromTemplate", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendPushNotificationResult> SendPushNotificationAsync(SendPushNotificationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendPushNotificationResult>(new PlayFabApiCall("/Server/SendPushNotification", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendPushNotificationResult> SendPushNotificationFromTemplateAsync(SendPushNotificationFromTemplateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendPushNotificationResult>(new PlayFabApiCall("/Server/SendPushNotificationFromTemplate", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> SetFriendTagsAsync(SetFriendTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/SetFriendTags", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetGameServerInstanceDataResult> SetGameServerInstanceDataAsync(SetGameServerInstanceDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetGameServerInstanceDataResult>(new PlayFabApiCall("/Server/SetGameServerInstanceData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetGameServerInstanceStateResult> SetGameServerInstanceStateAsync(SetGameServerInstanceStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetGameServerInstanceStateResult>(new PlayFabApiCall("/Server/SetGameServerInstanceState", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetGameServerInstanceTagsResult> SetGameServerInstanceTagsAsync(SetGameServerInstanceTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetGameServerInstanceTagsResult>(new PlayFabApiCall("/Server/SetGameServerInstanceTags", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPlayerSecretResult> SetPlayerSecretAsync(SetPlayerSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPlayerSecretResult>(new PlayFabApiCall("/Server/SetPlayerSecret", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPublisherDataResult> SetPublisherDataAsync(SetPublisherDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPublisherDataResult>(new PlayFabApiCall("/Server/SetPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTitleDataResult> SetTitleDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTitleDataResult>(new PlayFabApiCall("/Server/SetTitleData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTitleDataResult> SetTitleInternalDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTitleDataResult>(new PlayFabApiCall("/Server/SetTitleInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyCharacterVirtualCurrencyResult> SubtractCharacterVirtualCurrencyAsync(SubtractCharacterVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyCharacterVirtualCurrencyResult>(new PlayFabApiCall("/Server/SubtractCharacterVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> SubtractUserVirtualCurrencyAsync(SubtractUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Server/SubtractUserVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkAppleResult> UnlinkAppleAsync(UnlinkAppleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkAppleResult>(new PlayFabApiCall("/Server/UnlinkApple", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkBattleNetAccountAsync(UnlinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/UnlinkBattleNetAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkFacebookAccountResult> UnlinkFacebookAccountAsync(UnlinkFacebookAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkFacebookAccountResult>(new PlayFabApiCall("/Server/UnlinkFacebookAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkFacebookInstantGamesIdResult> UnlinkFacebookInstantGamesIdAsync(UnlinkFacebookInstantGamesIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkFacebookInstantGamesIdResult>(new PlayFabApiCall("/Server/UnlinkFacebookInstantGamesId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkGameCenterAccountResult> UnlinkGameCenterAccountAsync(UnlinkGameCenterAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkGameCenterAccountResult>(new PlayFabApiCall("/Server/UnlinkGameCenterAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkNintendoServiceAccountAsync(UnlinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/UnlinkNintendoServiceAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkNintendoSwitchDeviceIdResult> UnlinkNintendoSwitchDeviceIdAsync(UnlinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkNintendoSwitchDeviceIdResult>(new PlayFabApiCall("/Server/UnlinkNintendoSwitchDeviceId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkPSNAccountResult> UnlinkPSNAccountAsync(UnlinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkPSNAccountResult>(new PlayFabApiCall("/Server/UnlinkPSNAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkServerCustomIdResult> UnlinkServerCustomIdAsync(UnlinkServerCustomIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkServerCustomIdResult>(new PlayFabApiCall("/Server/UnlinkServerCustomId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkSteamIdResult> UnlinkSteamIdAsync(UnlinkSteamIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkSteamIdResult>(new PlayFabApiCall("/Server/UnlinkSteamId", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> UnlinkTwitchAccountAsync(UnlinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/Server/UnlinkTwitchAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlinkXboxAccountResult> UnlinkXboxAccountAsync(UnlinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlinkXboxAccountResult>(new PlayFabApiCall("/Server/UnlinkXboxAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlockContainerItemResult> UnlockContainerInstanceAsync(UnlockContainerInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlockContainerItemResult>(new PlayFabApiCall("/Server/UnlockContainerInstance", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnlockContainerItemResult> UnlockContainerItemAsync(UnlockContainerItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnlockContainerItemResult>(new PlayFabApiCall("/Server/UnlockContainerItem", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateAvatarUrlAsync(UpdateAvatarUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/UpdateAvatarUrl", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateBansResult> UpdateBansAsync(UpdateBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateBansResult>(new PlayFabApiCall("/Server/UpdateBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterDataResult> UpdateCharacterDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterDataResult>(new PlayFabApiCall("/Server/UpdateCharacterData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterDataResult> UpdateCharacterInternalDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterDataResult>(new PlayFabApiCall("/Server/UpdateCharacterInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterDataResult> UpdateCharacterReadOnlyDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterDataResult>(new PlayFabApiCall("/Server/UpdateCharacterReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCharacterStatisticsResult> UpdateCharacterStatisticsAsync(UpdateCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCharacterStatisticsResult>(new PlayFabApiCall("/Server/UpdateCharacterStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerCustomPropertiesResult> UpdatePlayerCustomPropertiesAsync(UpdatePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerCustomPropertiesResult>(new PlayFabApiCall("/Server/UpdatePlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerStatisticsResult> UpdatePlayerStatisticsAsync(UpdatePlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerStatisticsResult>(new PlayFabApiCall("/Server/UpdatePlayerStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateSharedGroupDataResult> UpdateSharedGroupDataAsync(UpdateSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateSharedGroupDataResult>(new PlayFabApiCall("/Server/UpdateSharedGroupData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateUserInventoryItemCustomDataAsync(UpdateUserInventoryItemDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Server/UpdateUserInventoryItemCustomData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserPublisherInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserPublisherReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Server/UpdateUserReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserStatisticsResult> UpdateUserStatisticsAsync(UpdateUserStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserStatisticsResult>(new PlayFabApiCall("/Server/UpdateUserStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WriteCharacterEventAsync(WriteServerCharacterEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Server/WriteCharacterEvent", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WritePlayerEventAsync(WriteServerPlayerEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Server/WritePlayerEvent", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventResponse> WriteTitleEventAsync(WriteTitleEventRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventResponse>(new PlayFabApiCall("/Server/WriteTitleEvent", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

}
