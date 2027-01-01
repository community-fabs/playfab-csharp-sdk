using CommunityFabs.NET.Common.Models.Server;

namespace CommunityFabs.NET;

/// <summary>
/// The Server area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabServerApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabServerApi {
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Increments the character's balance of the specified virtual currency by the stated amount
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddCharacterVirtualCurrencyAsync({
    ///   "PlayFabId": "20394883",
    ///   "CharacterId": "23424524523",
    ///   "VirtualCurrency": "GC",
    ///   "Amount": 100
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/addcharactervirtualcurrency">Microsoft Documentation</see>
    /// </summary>
    Task<ModifyCharacterVirtualCurrencyResult> AddCharacterVirtualCurrencyAsync(AddCharacterVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds the Friend user to the friendlist of the user with PlayFabId. At least one of
    /// FriendPlayFabId,FriendUsername,FriendEmail, or FriendTitleDisplayName should be initialized.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddFriendAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "FriendPlayFabId": "20394883"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/friend-list-management/addfriend">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> AddFriendAsync(AddFriendRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds the specified generic service identifier to the player's PlayFab account. This is designed to allow for a PlayFab
    /// ID lookup of any arbitrary service identifier a title wants to add. This identifier should never be used as
    /// authentication credentials, as the intent is that it is easily accessible by other players.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddGenericIDAsync({
    ///   "GenericId": {
    ///     "ServiceName": "BigBizSocial",
    ///     "UserId": "1234567890"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/addgenericid">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> AddGenericIDAsync(AddGenericIDRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds or updates a contact email to the specified player's profile.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddOrUpdateContactEmailAsync({
    ///   "PlayFabId": "A01DC15D8E12E230",
    ///   "EmailAddress": "user@example.com"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/addorupdatecontactemail">Microsoft Documentation</see>
    /// </summary>
    Task<AddOrUpdateContactEmailResult> AddOrUpdateContactEmailAsync(AddOrUpdateContactEmailRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds a given tag to a player profile. The tag's namespace is automatically generated based on the source of the tag.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddPlayerTagAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "TagName": "MostKilled"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/addplayertag">Microsoft Documentation</see>
    /// </summary>
    Task<AddPlayerTagResult> AddPlayerTagAsync(AddPlayerTagRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds users to the set of those able to update both the shared data, as well as the set of users in the group. Only
    /// users in the group (and the server) can add new members. Shared Groups are designed for sharing data between a very
    /// small number of players, please see our guide:
    /// https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddSharedGroupMembersAsync({
    ///   "SharedGroupId": "Clan Data",
    ///   "PlayFabIds": [
    ///     "D984A64B832",
    ///     "F74A523E1562"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/addsharedgroupmembers">Microsoft Documentation</see>
    /// </summary>
    Task<AddSharedGroupMembersResult> AddSharedGroupMembersAsync(AddSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Increments the user's balance of the specified virtual currency by the stated amount
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AddUserVirtualCurrencyAsync({
    ///   "PlayFabId": "20394883",
    ///   "VirtualCurrency": "GC",
    ///   "Amount": 100
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/adduservirtualcurrency">Microsoft Documentation</see>
    /// </summary>
    Task<ModifyUserVirtualCurrencyResult> AddUserVirtualCurrencyAsync(AddUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Validated a client's session ticket, and if successful, returns details for that user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AuthenticateSessionTicketAsync({
    ///   "SessionTicket": "4D2----8D11F4249A80000-7C64AB0A9F1D8D1A.CD803BF233CE76CC"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/authenticatesessionticket">Microsoft Documentation</see>
    /// </summary>
    Task<AuthenticateSessionTicketResult> AuthenticateSessionTicketAsync(AuthenticateSessionTicketRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Awards the specified users the specified Steam achievements
    /// <example><br/>Example:<code>
    /// var response = await serverApi.AwardSteamAchievementAsync({
    ///   "Achievements": [
    ///     {
    ///       "PlayFabId": "234974573892",
    ///       "AchievementName": "FinishLevel1",
    ///       "Result": false
    ///     },
    ///     {
    ///       "PlayFabId": "334353433",
    ///       "AchievementName": "FinishLevel1",
    ///       "Result": false
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/platform-specific-methods/awardsteamachievement">Microsoft Documentation</see>
    /// </summary>
    Task<AwardSteamAchievementResult> AwardSteamAchievementAsync(AwardSteamAchievementRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Bans users by PlayFab ID for the provided game.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.BanUsersAsync({
    ///   "Bans": [
    ///     {
    ///       "PlayFabId": "1679AF5CD04BD838",
    ///       "Reason": "You cheated!",
    ///       "DurationInHours": 7
    ///     },
    ///     {
    ///       "PlayFabId": "2329AF5CD04BF513",
    ///       "Reason": "Caught you using speed hack!"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/banusers">Microsoft Documentation</see>
    /// </summary>
    Task<BanUsersResult> BanUsersAsync(BanUsersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Consume uses of a consumable item. When all uses are consumed, it will be removed from the player's
    /// inventory.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ConsumeItemAsync({
    ///   "ItemInstanceId": "94585729",
    ///   "ConsumeCount": 1
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/consumeitem">Microsoft Documentation</see>
    /// </summary>
    Task<ConsumeItemResult> ConsumeItemAsync(ConsumeItemRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Requests the creation of a shared group object, containing key/value pairs which may be updated by all members of the
    /// group. When created by a server, the group will initially have no members. Shared Groups are designed for sharing data
    /// between a very small number of players, please see our guide:
    /// https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.CreateSharedGroupAsync({
    ///   "SharedGroupId": "Clan Data"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/createsharedgroup">Microsoft Documentation</see>
    /// </summary>
    Task<CreateSharedGroupResult> CreateSharedGroupAsync(CreateSharedGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the specific character ID from the specified user.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeleteCharacterFromUserAsync({
    ///   "PlayFabId": "12345",
    ///   "CharacterId": "98765432",
    ///   "SaveCharacterInventory": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/deletecharacterfromuser">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteCharacterFromUserResult> DeleteCharacterFromUserAsync(DeleteCharacterFromUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes a user's player account from a title and deletes all associated data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeletePlayerAsync({
    ///   "PlayFabId": "A68C908B66C23C5"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/deleteplayer">Microsoft Documentation</see>
    /// </summary>
    Task<DeletePlayerResult> DeletePlayerAsync(DeletePlayerRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes title-specific custom properties for a player
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeletePlayerCustomPropertiesAsync({
    ///   "PlayFabId": "2039475",
    ///   "PropertyNames": [
    ///     "level",
    ///     "created"
    ///   ],
    ///   "ExpectedPropertiesVersion": 12
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/deleteplayercustomproperties">Microsoft Documentation</see>
    /// </summary>
    Task<DeletePlayerCustomPropertiesResult> DeletePlayerCustomPropertiesAsync(DeletePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes push notification template for title
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeletePushNotificationTemplateAsync({
    ///   "PushNotificationTemplateId": "6bc7dbf0-075a-46e9-8e84-35737a22c6a4"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/deletepushnotificationtemplate">Microsoft Documentation</see>
    /// </summary>
    Task<DeletePushNotificationTemplateResult> DeletePushNotificationTemplateAsync(DeletePushNotificationTemplateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a shared group, freeing up the shared group ID to be reused for a new group. Shared Groups are designed for
    /// sharing data between a very small number of players, please see our guide:
    /// https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeleteSharedGroupAsync({
    ///   "SharedGroupId": "Clan Data"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/deletesharedgroup">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteSharedGroupAsync(DeleteSharedGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes custom data, all account linkages, and statistics.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeleteUsersAsync({
    ///   "PlayFabIds": [
    ///     "203945882"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/deleteusers">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteUsersResult> DeleteUsersAsync(DeleteUsersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Inform the matchmaker that a Game Server Instance is removed.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.DeregisterGameAsync({
    ///   "LobbyId": "8285313"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/deregistergame">Microsoft Documentation</see>
    /// </summary>
    Task<DeregisterGameResponse> DeregisterGameAsync(DeregisterGameRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Returns the result of an evaluation of a Random Result Table - the ItemId from the game Catalog which would
    /// have been added to the player inventory, if the Random Result Table were added via a Bundle or a call to
    /// UnlockContainer.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.EvaluateRandomResultTableAsync({
    ///   "TableId": "RareElementCard",
    ///   "CatalogVersion": "1"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/evaluaterandomresulttable">Microsoft Documentation</see>
    /// </summary>
    Task<EvaluateRandomResultTableResult> EvaluateRandomResultTableAsync(EvaluateRandomResultTableRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Executes a CloudScript function, with the 'currentPlayerId' set to the PlayFab ID of the authenticated player. The
    /// PlayFab ID is the entity ID of the player's master_player_account entity.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ExecuteCloudScriptAsync({
    ///   "PlayFabId": "1337D00D",
    ///   "FunctionName": "levelCompleted",
    ///   "FunctionParameter": {
    ///     "level": 3,
    ///     "points": 400
    ///   },
    ///   "RevisionSelection": "Live",
    ///   "GeneratePlayStreamEvent": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/server-side-cloud-script/executecloudscript">Microsoft Documentation</see>
    /// </summary>
    Task<ExecuteCloudScriptResult> ExecuteCloudScriptAsync(ExecuteCloudScriptServerRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Starts an export for the player profiles in a segment. This API creates a snapshot of all the player profiles which
    /// match the segment definition at the time of the API call. Profiles which change while an export is in progress will not
    /// be reflected in the results.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ExportPlayersInSegmentAsync({
    ///   "SegmentId": "ABCDEF1234567890"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/exportplayersinsegment">Microsoft Documentation</see>
    /// </summary>
    Task<ExportPlayersInSegmentResult> ExportPlayersInSegmentAsync(ExportPlayersInSegmentRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieve a list of all PlayStream actions groups.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetAllActionGroupsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getallactiongroups">Microsoft Documentation</see>
    /// </summary>
    Task<GetAllActionGroupsResult> GetAllActionGroupsAsync(GetAllActionGroupsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves an array of player segment definitions. Results from this can be used in subsequent API calls such as
    /// ExportPlayersInSegment which requires a Segment ID. While segment names can change the ID for that segment will not
    /// change.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetAllSegmentsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getallsegments">Microsoft Documentation</see>
    /// </summary>
    Task<GetAllSegmentsResult> GetAllSegmentsAsync(GetAllSegmentsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all of the characters that belong to a specific user. CharacterIds are not globally unique; characterId must be
    /// evaluated with the parent PlayFabId to guarantee uniqueness.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetAllUsersCharactersAsync({
    ///   "PlayFabId": "98333765432"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/getalluserscharacters">Microsoft Documentation</see>
    /// </summary>
    Task<ListUsersCharactersResult> GetAllUsersCharactersAsync(ListUsersCharactersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Retrieves the specified version of the title's catalog of virtual goods, including all defined properties
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCatalogItemsAsync({
    ///   "CatalogVersion": "1"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/getcatalogitems">Microsoft Documentation</see>
    /// </summary>
    Task<GetCatalogItemsResult> GetCatalogItemsAsync(GetCatalogItemsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 1
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/getcharacterdata">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterDataResult> GetCharacterDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user's character which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 1
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/getcharacterinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterDataResult> GetCharacterInternalDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Retrieves the specified character's current inventory of virtual goods
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterInventoryAsync({
    ///   "PlayFabId": "204883457",
    ///   "CharacterId": "9890723423",
    ///   "CatalogVersion": "5"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/getcharacterinventory">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterInventoryResult> GetCharacterInventoryAsync(GetCharacterInventoryRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of ranked characters for the given statistic, starting from the indicated point in the leaderboard
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterLeaderboardAsync({
    ///   "StatisticName": "Kills",
    ///   "StartPosition": 0,
    ///   "MaxResultsCount": 20
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/getcharacterleaderboard">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterLeaderboardResult> GetCharacterLeaderboardAsync(GetCharacterLeaderboardRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user's character which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 1
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/getcharacterreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterDataResult> GetCharacterReadOnlyDataAsync(GetCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the details of all title-specific statistics for the specific character
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetCharacterStatisticsAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "CharacterId": "98765432"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/getcharacterstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<GetCharacterStatisticsResult> GetCharacterStatisticsAsync(GetCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// This API retrieves a pre-signed URL for accessing a content file for the title. A subsequent HTTP GET to the returned
    /// URL will attempt to download the content. A HEAD query to the returned URL will attempt to retrieve the metadata of the
    /// content. Note that a successful result does not guarantee the existence of this content - if it has not been uploaded,
    /// the query to retrieve the data will fail. See this post for more information:
    /// https://community.playfab.com/hc/community/posts/205469488-How-to-upload-files-to-PlayFab-s-Content-Service. Also,
    /// please be aware that the Content service is specifically PlayFab's CDN offering, for which standard CDN rates apply.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetContentDownloadUrlAsync({
    ///   "Key": "images/sword_icon.png"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/content/getcontentdownloadurl">Microsoft Documentation</see>
    /// </summary>
    Task<GetContentDownloadUrlResult> GetContentDownloadUrlAsync(GetContentDownloadUrlRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of ranked friends of the given player for the given statistic, starting from the indicated point in
    /// the leaderboard
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetFriendLeaderboardAsync({
    ///   "PlayFabId": "98092347523",
    ///   "StatisticName": "Kills",
    ///   "StartPosition": 1258,
    ///   "MaxResultsCount": 20,
    ///   "ExternalPlatformFriends": "None"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getfriendleaderboard">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardResult> GetFriendLeaderboardAsync(GetFriendLeaderboardRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the current friends for the user with PlayFabId, constrained to users who have PlayFab accounts. Friends from
    /// linked accounts (Facebook, Steam) are also included. You may optionally exclude some linked services' friends.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetFriendsListAsync({
    ///   "PlayFabId": "93798903892789754",
    ///   "ExternalPlatformFriends": "All"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/friend-list-management/getfriendslist">Microsoft Documentation</see>
    /// </summary>
    Task<GetFriendsListResult> GetFriendsListAsync(GetFriendsListRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of ranked users for the given statistic, starting from the indicated point in the leaderboard
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetLeaderboardAsync({
    ///   "StatisticName": "Kills",
    ///   "StartPosition": 0,
    ///   "MaxResultsCount": 20
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getleaderboard">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardResult> GetLeaderboardAsync(GetLeaderboardRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of ranked characters for the given statistic, centered on the requested user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetLeaderboardAroundCharacterAsync({
    ///   "StatisticName": "Kills",
    ///   "PlayFabId": "10931252888739651331",
    ///   "CharacterId": "987343220",
    ///   "MaxResultsCount": 20
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/getleaderboardaroundcharacter">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardAroundCharacterResult> GetLeaderboardAroundCharacterAsync(GetLeaderboardAroundCharacterRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of ranked users for the given statistic, centered on the currently signed-in user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetLeaderboardAroundUserAsync({
    ///   "StatisticName": "Kills",
    ///   "PlayFabId": "10931252888739651331",
    ///   "MaxResultsCount": 20
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getleaderboardarounduser">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardAroundUserResult> GetLeaderboardAroundUserAsync(GetLeaderboardAroundUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a list of all of the user's characters for the given statistic.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetLeaderboardForUserCharactersAsync({
    ///   "StatisticName": "Kills",
    ///   "PlayFabId": "10931252888739651331"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/getleaderboardforusercharacters">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardForUsersCharactersResult> GetLeaderboardForUserCharactersAsync(GetLeaderboardForUsersCharactersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Returns whatever info is requested in the response for the user. Note that PII (like email address, facebook id) may be
    /// returned. All parameters default to false.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerCombinedInfoAsync({
    ///   "PlayFabId": "4027527BF22653D1",
    ///   "InfoRequestParameters": {
    ///     "GetUserAccountInfo": true,
    ///     "GetUserInventory": false,
    ///     "GetUserVirtualCurrency": true,
    ///     "GetUserData": true,
    ///     "UserDataKeys": [
    ///       "preferences",
    ///       "progress"
    ///     ],
    ///     "GetUserReadOnlyData": false,
    ///     "GetCharacterInventories": false,
    ///     "GetCharacterList": false,
    ///     "GetTitleData": false,
    ///     "GetPlayerStatistics": false,
    ///     "GetPlayerProfile": false,
    ///     "GetEntityLineage": false
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getplayercombinedinfo">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerCombinedInfoResult> GetPlayerCombinedInfoAsync(GetPlayerCombinedInfoRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a title-specific custom property value for a player.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerCustomPropertyAsync({
    ///   "PlayFabId": "2039475",
    ///   "PropertyName": "level"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getplayercustomproperty">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerCustomPropertyResult> GetPlayerCustomPropertyAsync(GetPlayerCustomPropertyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the player's profile
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerProfileAsync({
    ///   "PlayFabId": "621EF20237534A44"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayerprofile">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerProfileResult> GetPlayerProfileAsync(GetPlayerProfileRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// List all segments that a player currently belongs to at this moment in time.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerSegmentsAsync({
    ///   "PlayFabId": "1337AA00"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getplayersegments">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerSegmentsResult> GetPlayerSegmentsAsync(GetPlayersSegmentsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the current version and values for the indicated statistics, for the local player.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerStatisticsAsync({
    ///   "PlayFabId": "621EF2023753444",
    ///   "StatisticNames": [
    ///     "Points",
    ///     "Wins"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getplayerstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerStatisticsResult> GetPlayerStatisticsAsync(GetPlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the information on the available versions of the specified statistic.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerStatisticVersionsAsync({
    ///   "StatisticName": "headshots"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getplayerstatisticversions">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerStatisticVersionsResult> GetPlayerStatisticVersionsAsync(GetPlayerStatisticVersionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get all tags with a given Namespace (optional) from a player profile.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayerTagsAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "Namespace": "title.AAA"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getplayertags">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayerTagsResult> GetPlayerTagsAsync(GetPlayerTagsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Battle.net account identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromBattleNetAccountIdsAsync({
    ///   "BattleNetAccountIds": [
    ///     "526f79204261747478",
    ///     "526f79204261747479"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfrombattlenetaccountids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromBattleNetAccountIdsResult> GetPlayFabIDsFromBattleNetAccountIdsAsync(GetPlayFabIDsFromBattleNetAccountIdsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Facebook identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromFacebookIDsAsync({
    ///   "FacebookIDs": [
    ///     "857498576495",
    ///     "759374651209"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromfacebookids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromFacebookIDsResult> GetPlayFabIDsFromFacebookIDsAsync(GetPlayFabIDsFromFacebookIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Facebook Instant Games identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromFacebookInstantGamesIdsAsync({
    ///   "FacebookInstantGamesIds": [
    ///     "1114685845316172",
    ///     "1114685845316173"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromfacebookinstantgamesids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromFacebookInstantGamesIdsResult> GetPlayFabIDsFromFacebookInstantGamesIdsAsync(GetPlayFabIDsFromFacebookInstantGamesIdsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of generic service identifiers. A generic identifier is the
    /// service name plus the service-specific ID for the player, as specified by the title when the generic identifier was
    /// added to the player account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromGenericIDsAsync({
    ///   "GenericIDs": [
    ///     {
    ///       "ServiceName": "BigBizSocial",
    ///       "UserId": "1234567890"
    ///     },
    ///     {
    ///       "ServiceName": "VeeCeeMe",
    ///       "UserId": "og5igh85gf43gf"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromgenericids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromGenericIDsResult> GetPlayFabIDsFromGenericIDsAsync(GetPlayFabIDsFromGenericIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Nintendo Service Account identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromNintendoServiceAccountIdsAsync({
    ///   "NintendoAccountIds": [
    ///     "526f79204261747478",
    ///     "526f79204261747479"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromnintendoserviceaccountids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromNintendoServiceAccountIdsResult> GetPlayFabIDsFromNintendoServiceAccountIdsAsync(GetPlayFabIDsFromNintendoServiceAccountIdsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Nintendo Switch Device identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromNintendoSwitchDeviceIdsAsync({
    ///   "NintendoSwitchDeviceIds": [
    ///     "526f79204261747478",
    ///     "526f79204261747479"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromnintendoswitchdeviceids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromNintendoSwitchDeviceIdsResult> GetPlayFabIDsFromNintendoSwitchDeviceIdsAsync(GetPlayFabIDsFromNintendoSwitchDeviceIdsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of OpenId subject identifiers. A OpenId subject identifier
    /// is the OpenId issuer plus the OpenId subject for the player, as specified by the title when the OpenId identifier was
    /// added to the player account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromOpenIdSubjectIdentifiersAsync({
    ///   "OpenIdSubjectIdentifiers": [
    ///     {
    ///       "Issuer": "https://example.com",
    ///       "Subject": "123456789012345678"
    ///     },
    ///     {
    ///       "Issuer": "https://example-2.com",
    ///       "Subject": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromopenidsubjectidentifiers">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromOpenIdsResult> GetPlayFabIDsFromOpenIdSubjectIdentifiersAsync(GetPlayFabIDsFromOpenIdsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of PlayStation :tm: Network identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromPSNAccountIDsAsync({
    ///   "PSNAccountIDs": [
    ///     "857498576495",
    ///     "759374651209"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfrompsnaccountids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromPSNAccountIDsResult> GetPlayFabIDsFromPSNAccountIDsAsync(GetPlayFabIDsFromPSNAccountIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of PlayStation :tm: Network identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromPSNOnlineIDsAsync({
    ///   "PSNOnlineIDs": [
    ///     "857555576495",
    ///     "759345551209"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfrompsnonlineids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromPSNOnlineIDsResult> GetPlayFabIDsFromPSNOnlineIDsAsync(GetPlayFabIDsFromPSNOnlineIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the associated PlayFab account identifiers for the given set of server custom player identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromServerCustomIDsAsync({
    ///   "ServerCustomIds": [
    ///     "asdjas09u23jfa"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromservercustomids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromServerCustomIDsResult> GetPlayFabIDsFromServerCustomIDsAsync(GetPlayFabIDsFromServerCustomIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Steam identifiers. The Steam identifiers are the profile
    /// IDs for the user accounts, available as SteamId in the Steamworks Community API calls.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromSteamIDsAsync({
    ///   "SteamStringIDs": [
    ///     "857498576495",
    ///     "759374651209"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromsteamids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromSteamIDsResult> GetPlayFabIDsFromSteamIDsAsync(GetPlayFabIDsFromSteamIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Steam identifiers. The Steam identifiers are persona
    /// names.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromSteamNamesAsync({
    ///   "SteamNames": [
    ///     "steamPersonaName1",
    ///     "steamPersonaName2"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromsteamnames">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromSteamNamesResult> GetPlayFabIDsFromSteamNamesAsync(GetPlayFabIDsFromSteamNamesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of Twitch identifiers. The Twitch identifiers are the IDs
    /// for the user accounts, available as "_id" from the Twitch API methods (ex:
    /// https://github.com/justintv/Twitch-API/blob/master/v3_resources/users.md#get-usersuser).
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromTwitchIDsAsync({
    ///   "TwitchIds": [
    ///     "127168541",
    ///     "88315720"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromtwitchids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromTwitchIDsResult> GetPlayFabIDsFromTwitchIDsAsync(GetPlayFabIDsFromTwitchIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the unique PlayFab identifiers for the given set of XboxLive identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPlayFabIDsFromXboxLiveIDsAsync({
    ///   "XboxLiveAccountIDs": [
    ///     "857498576495",
    ///     "759374651209"
    ///   ],
    ///   "Sandbox": "RETAIL"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getplayfabidsfromxboxliveids">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayFabIDsFromXboxLiveIDsResult> GetPlayFabIDsFromXboxLiveIDsAsync(GetPlayFabIDsFromXboxLiveIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the key-value store of custom publisher settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetPublisherDataAsync({
    ///   "Keys": [
    ///     "color",
    ///     "propertyA"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/getpublisherdata">Microsoft Documentation</see>
    /// </summary>
    Task<GetPublisherDataResult> GetPublisherDataAsync(GetPublisherDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Retrieves the configuration information for the specified random results tables for the title, including
    /// all ItemId values and weights
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetRandomResultTablesAsync({
    ///   "CatalogVersion": "1",
    ///   "TableIDs": [
    ///     "CommonElementCard",
    ///     "UncommonElementCard",
    ///     "RareElementCard"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/getrandomresulttables">Microsoft Documentation</see>
    /// </summary>
    Task<GetRandomResultTablesResult> GetRandomResultTablesAsync(GetRandomResultTablesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the result of an export started by ExportPlayersInSegment API. If the ExportPlayersInSegment is successful
    /// and complete, this API returns the IndexUrl from which the index file can be downloaded. The index file has a list of
    /// urls from which the files containing the player profile data can be downloaded. Otherwise, it returns the current
    /// 'State' of the export
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetSegmentExportAsync({
    ///   "ExportId": "ABCDEF1234567890"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getsegmentexport">Microsoft Documentation</see>
    /// </summary>
    Task<GetPlayersInSegmentExportResponse> GetSegmentExportAsync(GetPlayersInSegmentExportRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Returns the total number of players in a given segment.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetSegmentPlayerCountAsync({
    ///   "SegmentId": "1337AA00"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/getsegmentplayercount">Microsoft Documentation</see>
    /// </summary>
    Task<GetSegmentPlayerCountResult> GetSegmentPlayerCountAsync(GetSegmentPlayerCountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the associated PlayFab account identifiers for the given set of server custom identifiers.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetServerCustomIDsFromPlayFabIDsAsync({
    ///   "PlayFabIDs": [
    ///     "1232421311"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getservercustomidsfromplayfabids">Microsoft Documentation</see>
    /// </summary>
    Task<GetServerCustomIDsFromPlayFabIDsResult> GetServerCustomIDsFromPlayFabIDsAsync(GetServerCustomIDsFromPlayFabIDsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves data stored in a shared group object, as well as the list of members in the group. The server can access all
    /// public and private group data. Shared Groups are designed for sharing data between a very small number of players,
    /// please see our guide: https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetSharedGroupDataAsync({
    ///   "SharedGroupId": "Clan Data",
    ///   "Keys": [
    ///     "ClanKills",
    ///     "LastClanUpdate"
    ///   ],
    ///   "GetMembers": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/getsharedgroupdata">Microsoft Documentation</see>
    /// </summary>
    Task<GetSharedGroupDataResult> GetSharedGroupDataAsync(GetSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Retrieves the set of items defined for the specified store, including all prices defined, for the specified
    /// player
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetStoreItemsAsync({
    ///   "StoreId": "BonusStore",
    ///   "PlayFabId": "20394883"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/getstoreitems">Microsoft Documentation</see>
    /// </summary>
    Task<GetStoreItemsResult> GetStoreItemsAsync(GetStoreItemsServerRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the current server time
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetTimeAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/gettime">Microsoft Documentation</see>
    /// </summary>
    Task<GetTimeResult> GetTimeAsync(GetTimeRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the key-value store of custom title settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetTitleDataAsync({
    ///   "Keys": [
    ///     "color",
    ///     "propertyA"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/gettitledata">Microsoft Documentation</see>
    /// </summary>
    Task<GetTitleDataResult> GetTitleDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the key-value store of custom internal title settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetTitleInternalDataAsync({
    ///   "Keys": [
    ///     "color",
    ///     "propertyA"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/gettitleinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<GetTitleDataResult> GetTitleInternalDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title news feed, as configured in the developer portal
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetTitleNewsAsync({
    ///   "Count": 25
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/gettitlenews">Microsoft Documentation</see>
    /// </summary>
    Task<GetTitleNewsResult> GetTitleNewsAsync(GetTitleNewsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the relevant details for a specified user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserAccountInfoAsync({
    ///   "PlayFabId": "10931252888739651331"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getuseraccountinfo">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserAccountInfoResult> GetUserAccountInfoAsync(GetUserAccountInfoRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets all bans for a user.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserBansAsync({
    ///   "PlayFabId": "1679AF5CD04BD838"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/getuserbans">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserBansResult> GetUserBansAsync(GetUserBansRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserdata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Retrieves the specified user's current inventory of virtual goods
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserInventoryAsync({
    ///   "PlayFabId": "204883457"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/getuserinventory">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserInventoryResult> GetUserInventoryAsync(GetUserInventoryRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the publisher-specific custom data for the user which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserPublisherDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserpublisherdata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserPublisherDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the publisher-specific custom data for the user which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserPublisherInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserpublisherinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserPublisherInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the publisher-specific custom data for the user which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserPublisherReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserpublisherreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserPublisherReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the title-specific custom data for the user which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Keys": [
    ///     "preferences",
    ///     "progress"
    ///   ],
    ///   "IfChangedFromDataVersion": 13
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserDataResult> GetUserReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the details of all title-specific statistics for the user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GetUserStatisticsAsync({
    ///   "PlayFabId": "10931252888739651331"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/getuserstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<GetUserStatisticsResult> GetUserStatisticsAsync(GetUserStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Grants the specified character type to the user. CharacterIds are not globally unique; characterId must be evaluated
    /// with the parent PlayFabId to guarantee uniqueness.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GrantCharacterToUserAsync({
    ///   "PlayFabId": "20394883567",
    ///   "CharacterName": "FighterDude",
    ///   "CharacterType": "Blue Warrior"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/grantcharactertouser">Microsoft Documentation</see>
    /// </summary>
    Task<GrantCharacterToUserResult> GrantCharacterToUserAsync(GrantCharacterToUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Adds the specified items to the specified character's inventory
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GrantItemsToCharacterAsync({
    ///   "CharacterId": "9876543268",
    ///   "PlayFabId": "20394883",
    ///   "Annotation": "Entered Level 2",
    ///   "ItemIds": [
    ///     "shield_level_5",
    ///     "shield_level_6"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/grantitemstocharacter">Microsoft Documentation</see>
    /// </summary>
    Task<GrantItemsToCharacterResult> GrantItemsToCharacterAsync(GrantItemsToCharacterRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Adds the specified items to the specified user's inventory
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GrantItemsToUserAsync({
    ///   "PlayFabId": "20394883",
    ///   "Annotation": "Entered Level 2",
    ///   "ItemIds": [
    ///     "shield_level_3",
    ///     "shield_level_4"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/grantitemstouser">Microsoft Documentation</see>
    /// </summary>
    Task<GrantItemsToUserResult> GrantItemsToUserAsync(GrantItemsToUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Adds the specified items to the specified user inventories
    /// <example><br/>Example:<code>
    /// var response = await serverApi.GrantItemsToUsersAsync({
    ///   "CatalogVersion": "5",
    ///   "ItemGrants": [
    ///     {
    ///       "PlayFabId": "20394883",
    ///       "ItemId": "shield_level_1",
    ///       "Annotation": "Entered Level 2"
    ///     },
    ///     {
    ///       "PlayFabId": "20394883",
    ///       "ItemId": "shield_level_2",
    ///       "Annotation": "Entered Level 2",
    ///       "Data": {
    ///         "Equipped": "True",
    ///         "Slot": "Head"
    ///       }
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/grantitemstousers">Microsoft Documentation</see>
    /// </summary>
    Task<GrantItemsToUsersResult> GrantItemsToUsersAsync(GrantItemsToUsersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Battle.net account associated with the token to the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkBattleNetAccountAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "IdentityToken": "eyJraWQi..."
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkbattlenetaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> LinkBattleNetAccountAsync(LinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Nintendo account associated with the token to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkNintendoServiceAccountAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "IdentityToken": "eyJraWQi..."
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linknintendoserviceaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> LinkNintendoServiceAccountAsync(LinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Nintendo account associated with the Nintendo Service Account subject or id to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkNintendoServiceAccountSubjectAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "Subject": "8e7Eju4j9"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linknintendoserviceaccountsubject">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> LinkNintendoServiceAccountSubjectAsync(LinkNintendoServiceAccountSubjectRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the NintendoSwitchDeviceId to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkNintendoSwitchDeviceIdAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "NintendoSwitchDeviceId": "526f79204261747479"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linknintendoswitchdeviceid">Microsoft Documentation</see>
    /// </summary>
    Task<LinkNintendoSwitchDeviceIdResult> LinkNintendoSwitchDeviceIdAsync(LinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the PlayStation :tm: Network account associated with the provided access code to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkPSNAccountAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "AuthCode": "LKJDG7DDE",
    ///   "RedirectUri": "orbis://games"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkpsnaccount">Microsoft Documentation</see>
    /// </summary>
    Task<LinkPSNAccountResult> LinkPSNAccountAsync(LinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the PlayStation :tm: Network account associated with the provided user id to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkPSNIdAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "PSNUserId": "LKJDG7DDE"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkpsnid">Microsoft Documentation</see>
    /// </summary>
    Task<LinkPSNIdResponse> LinkPSNIdAsync(LinkPSNIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the custom server identifier, generated by the title, to the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkServerCustomIdAsync({
    ///   "PlayFabId": "123412341234",
    ///   "ServerCustomId": "67AB-5397-CC54-EA31"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkservercustomid">Microsoft Documentation</see>
    /// </summary>
    Task<LinkServerCustomIdResult> LinkServerCustomIdAsync(LinkServerCustomIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Steam account associated with the provided Steam ID to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkSteamIdAsync({
    ///   "SteamId": "22223333",
    ///   "PlayFabId": "5a446c83645201"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linksteamid">Microsoft Documentation</see>
    /// </summary>
    Task<LinkSteamIdResult> LinkSteamIdAsync(LinkSteamIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Twitch account associated with the token to the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkTwitchAccountAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "AccessToken": "twitch-access-token",
    ///   "ForceLink": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linktwitchaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> LinkTwitchAccountAsync(LinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Xbox Live account associated with the provided access code to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkXboxAccountAsync({
    ///   "XboxToken": "XBL3.0 x=1981989841;akljdlkafdknad",
    ///   "PlayFabId": "5a446c83645201"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkxboxaccount">Microsoft Documentation</see>
    /// </summary>
    Task<LinkXboxAccountResult> LinkXboxAccountAsync(LinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Links the Xbox Live account associated with the provided Xbox ID and Sandbox to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LinkXboxIdAsync({
    ///   "XboxId": "12344553",
    ///   "Sandbox": "RETAIL",
    ///   "PlayFabId": "5A446C83645201",
    ///   "ForceLink": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/linkxboxid">Microsoft Documentation</see>
    /// </summary>
    Task<LinkXboxAccountResult> LinkXboxIdAsync(LinkXboxIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves title-specific custom property values for a player.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ListPlayerCustomPropertiesAsync({
    ///   "PlayFabId": "2039475"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/listplayercustomproperties">Microsoft Documentation</see>
    /// </summary>
    Task<ListPlayerCustomPropertiesResult> ListPlayerCustomPropertiesAsync(ListPlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Logs a custom analytics event
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LogEventAsync({
    ///   "EventName": "Headshot",
    ///   "Body": {
    ///     "victim": "B76543AEAE65",
    ///     "gun": "sniper_rifle",
    ///     "x_coord": 10,
    ///     "y_coord": 20,
    ///     "z_coord": 1,
    ///     "damage": 1000,
    ///     "aim_assist": false
    ///   },
    ///   "ProfileSetEvent": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/analytics/logevent">Microsoft Documentation</see>
    /// </summary>
    Task<LogEventResult> LogEventAsync(LogEventRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using the Android device identifier, returning a session identifier that can subsequently be used for
    /// API calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithAndroidDeviceIDAsync({
    ///   "AndroidDeviceId": "526f79204261747479",
    ///   "OS": "5.0",
    ///   "AndroidDevice": "Nexus 6",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithandroiddeviceid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithAndroidDeviceIDAsync(LoginWithAndroidDeviceIDRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sign in the user with a Battle.net identity token
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithBattleNetAsync({
    ///   "IdentityToken": "eyJraWQi..."
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithbattlenet">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithBattleNetAsync(LoginWithBattleNetRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using a custom unique identifier generated by the title, returning a session identifier that can
    /// subsequently be used for API calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithCustomIDAsync({
    ///   "CustomId": "67AB-5397-CC54-EA31",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithcustomid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithCustomIDAsync(LoginWithCustomIDRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using the iOS device identifier, returning a session identifier that can subsequently be used for API
    /// calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithIOSDeviceIDAsync({
    ///   "DeviceId": "29848d9bh8900a0b003",
    ///   "OS": "7.11",
    ///   "DeviceModel": "Iphone 5s",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithiosdeviceid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithIOSDeviceIDAsync(LoginWithIOSDeviceIDRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs in the user with a Nintendo service account token from a trusted server, returning a session identifier.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithNintendoServiceAccountAsync({
    ///   "IdentityToken": "eyJraWQi...",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithnintendoserviceaccount">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithNintendoServiceAccountAsync(LoginWithNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using a PlayStation :tm: Network authentication code, returning a session identifier that can
    /// subsequently be used for API calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithPSNAsync({
    ///   "AuthCode": "LKJ6D896D",
    ///   "RedirectUri": "orbis://games",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithpsn">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithPSNAsync(LoginWithPSNRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Securely login a game client from an external server backend using a custom identifier for that player. Server Custom
    /// ID and Client Custom ID are mutually exclusive and cannot be used to retrieve the same player account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithServerCustomIdAsync({
    ///   "ServerCustomId": "asdalsdkjar09u23ijf",
    ///   "CreateAccount": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithservercustomid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithServerCustomIdAsync(LoginWithServerCustomIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using an Steam ID, returning a session identifier that can subsequently be used for API calls which
    /// require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithSteamIdAsync({
    ///   "SteamId": "12344553",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithsteamid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithSteamIdAsync(LoginWithSteamIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sign in the user with a Twitch access token
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithTwitchAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "AccessToken": "twitch-access-token",
    ///   "CreateAccount": true
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithtwitch">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithTwitchAsync(LoginWithTwitchRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using a Xbox Live Token from an external server backend, returning a session identifier that can
    /// subsequently be used for API calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithXboxAsync({
    ///   "XboxToken": "XBL3.0 x=1981989841;akljdlkafdknad",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithxbox">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithXboxAsync(LoginWithXboxRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Signs the user in using an Xbox ID and Sandbox ID, returning a session identifier that can subsequently be used for API
    /// calls which require an authenticated user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.LoginWithXboxIdAsync({
    ///   "XboxId": "12344553",
    ///   "Sandbox": "RETAIL",
    ///   "CreateAccount": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/loginwithxboxid">Microsoft Documentation</see>
    /// </summary>
    Task<ServerLoginResult> LoginWithXboxIdAsync(LoginWithXboxIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Modifies the number of remaining uses of a player's inventory item
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ModifyItemUsesAsync({
    ///   "PlayFabId": "20394883",
    ///   "ItemInstanceId": "94585729",
    ///   "UsesToAdd": 1
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/modifyitemuses">Microsoft Documentation</see>
    /// </summary>
    Task<ModifyItemUsesResult> ModifyItemUsesAsync(ModifyItemUsesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Moves an item from a character's inventory into another of the users's character's inventory.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.MoveItemToCharacterFromCharacterAsync({
    ///   "PlayFabId": "234234897234",
    ///   "GivingCharacterId": "98092347523",
    ///   "ReceivingCharacterId": "6323489712",
    ///   "ItemInstanceId": "701231299999"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/moveitemtocharacterfromcharacter">Microsoft Documentation</see>
    /// </summary>
    Task<MoveItemToCharacterFromCharacterResult> MoveItemToCharacterFromCharacterAsync(MoveItemToCharacterFromCharacterRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Moves an item from a user's inventory into their character's inventory.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.MoveItemToCharacterFromUserAsync({
    ///   "PlayFabId": "234234897234",
    ///   "CharacterId": "98092347523",
    ///   "ItemInstanceId": "701231299999"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/moveitemtocharacterfromuser">Microsoft Documentation</see>
    /// </summary>
    Task<MoveItemToCharacterFromUserResult> MoveItemToCharacterFromUserAsync(MoveItemToCharacterFromUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Moves an item from a character's inventory into the owning user's inventory.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.MoveItemToUserFromCharacterAsync({
    ///   "PlayFabId": "234234897234",
    ///   "CharacterId": "98092347523",
    ///   "ItemInstanceId": "701231299999"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/moveitemtouserfromcharacter">Microsoft Documentation</see>
    /// </summary>
    Task<MoveItemToUserFromCharacterResult> MoveItemToUserFromCharacterAsync(MoveItemToUserFromCharacterRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Informs the PlayFab match-making service that the user specified has left the Game Server Instance
    /// <example><br/>Example:<code>
    /// var response = await serverApi.NotifyMatchmakerPlayerLeftAsync({
    ///   "LobbyId": "29439584",
    ///   "PlayFabId": "204883457"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/notifymatchmakerplayerleft">Microsoft Documentation</see>
    /// </summary>
    Task<NotifyMatchmakerPlayerLeftResult> NotifyMatchmakerPlayerLeftAsync(NotifyMatchmakerPlayerLeftRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Adds the virtual goods associated with the coupon to the user's inventory. Coupons can be generated via the
    /// Economy-&gt;Catalogs tab in the PlayFab Game Manager.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RedeemCouponAsync({
    ///   "CouponCode": "123-1234-123",
    ///   "CatalogVersion": "5"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/redeemcoupon">Microsoft Documentation</see>
    /// </summary>
    Task<RedeemCouponResult> RedeemCouponAsync(RedeemCouponRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Validates a Game Server session ticket and returns details about the user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RedeemMatchmakerTicketAsync({
    ///   "Ticket": "2398349939a03499bc",
    ///   "LobbyId": "2353"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/redeemmatchmakerticket">Microsoft Documentation</see>
    /// </summary>
    Task<RedeemMatchmakerTicketResult> RedeemMatchmakerTicketAsync(RedeemMatchmakerTicketRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Set the state of the indicated Game Server Instance. Also update the heartbeat for the instance.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RefreshGameServerInstanceHeartbeatAsync({
    ///   "LobbyId": "29439584"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/refreshgameserverinstanceheartbeat">Microsoft Documentation</see>
    /// </summary>
    Task<RefreshGameServerInstanceHeartbeatResult> RefreshGameServerInstanceHeartbeatAsync(RefreshGameServerInstanceHeartbeatRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Inform the matchmaker that a new Game Server Instance is added.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RegisterGameAsync({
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
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/registergame">Microsoft Documentation</see>
    /// </summary>
    Task<RegisterGameResponse> RegisterGameAsync(RegisterGameRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes the specified friend from the the user's friend list
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RemoveFriendAsync({
    ///   "FriendPlayFabId": "29837799",
    ///   "PlayFabId": "1a46086aed40f142"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/friend-list-management/removefriend">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> RemoveFriendAsync(RemoveFriendRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes the specified generic service identifier from the player's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RemoveGenericIDAsync({
    ///   "GenericId": {
    ///     "ServiceName": "BigBizSocial",
    ///     "UserId": "1234567890"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/removegenericid">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> RemoveGenericIDAsync(RemoveGenericIDRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Remove a given tag from a player profile. The tag's namespace is automatically generated based on the source of the tag.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RemovePlayerTagAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "TagName": "MostKilled"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/playstream/removeplayertag">Microsoft Documentation</see>
    /// </summary>
    Task<RemovePlayerTagResult> RemovePlayerTagAsync(RemovePlayerTagRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes users from the set of those able to update the shared data and the set of users in the group. Only users in the
    /// group can remove members. If as a result of the call, zero users remain with access, the group and its associated data
    /// will be deleted. Shared Groups are designed for sharing data between a very small number of players, please see our
    /// guide: https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RemoveSharedGroupMembersAsync({
    ///   "SharedGroupId": "Clan Data",
    ///   "PlayFabIds": [
    ///     "D984A64B832",
    ///     "F74A523E1562"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/removesharedgroupmembers">Microsoft Documentation</see>
    /// </summary>
    Task<RemoveSharedGroupMembersResult> RemoveSharedGroupMembersAsync(RemoveSharedGroupMembersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Submit a report about a player (due to bad bahavior, etc.) on behalf of another player, so that customer service
    /// representatives for the title can take action concerning potentially toxic players.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.ReportPlayerAsync({
    ///   "ReporterId": "9ddafe27d6d445da",
    ///   "ReporteeId": "1a46086aed40f142",
    ///   "Comment": "cheating"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/reportplayer">Microsoft Documentation</see>
    /// </summary>
    Task<ReportPlayerServerResult> ReportPlayerAsync(ReportPlayerServerRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Revoke all active bans for a user.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RevokeAllBansForUserAsync({
    ///   "PlayFabId": "1679AF5CD04BD838"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/revokeallbansforuser">Microsoft Documentation</see>
    /// </summary>
    Task<RevokeAllBansForUserResult> RevokeAllBansForUserAsync(RevokeAllBansForUserRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Revoke all active bans specified with BanId.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RevokeBansAsync({
    ///   "BanIds": [
    ///     "E0B5FF89542D413C",
    ///     "EF43FF89542G1546"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/revokebans">Microsoft Documentation</see>
    /// </summary>
    Task<RevokeBansResult> RevokeBansAsync(RevokeBansRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Revokes access to an item in a user's inventory
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RevokeInventoryItemAsync({
    ///   "PlayFabId": "203945882",
    ///   "ItemInstanceId": "2048583045"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/revokeinventoryitem">Microsoft Documentation</see>
    /// </summary>
    Task<RevokeInventoryResult> RevokeInventoryItemAsync(RevokeInventoryItemRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Revokes access for up to 25 items across multiple users and characters.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.RevokeInventoryItemsAsync({
    ///   "Items": [
    ///     {
    ///       "PlayFabId": "203945882",
    ///       "ItemInstanceId": "2048583045"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/revokeinventoryitems">Microsoft Documentation</see>
    /// </summary>
    Task<RevokeInventoryItemsResult> RevokeInventoryItemsAsync(RevokeInventoryItemsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Saves push notification template for title
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SavePushNotificationTemplateAsync({
    ///   "Id": "6bc7dbf0-075a-46e9-8e84-35737a22c6a4",
    ///   "Name": "F8763A987E",
    ///   "AndroidPayload": "{       notification:      {          body: \"Some Message\",          title: \"Subject\",          body_loc_key: \"someLocKey\"     } }",
    ///   "IOSPayload": "{       aps:      {          alert:          {          body: \"Some Message\",          title: \"Subject\",          \"loc-key\": \"someLocKey\"         }      } }",
    ///   "LocalizedPushNotificationTemplates": {
    ///     "en": {
    ///       "Subject": "Recent Attack",
    ///       "Message": "You have been attacked! Go defend your base!"
    ///     },
    ///     "fr": {
    ///       "Subject": "Attaque récente",
    ///       "Message": "Vous avez été attaqué! Va défendre ta base!"
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/savepushnotificationtemplate">Microsoft Documentation</see>
    /// </summary>
    Task<SavePushNotificationTemplateResult> SavePushNotificationTemplateAsync(SavePushNotificationTemplateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Forces an email to be sent to the registered contact email address for the user's account based on an account recovery
    /// email template
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SendCustomAccountRecoveryEmailAsync({
    ///   "EmailTemplateId": "D53AB15D8F12E330",
    ///   "Email": "Me@here.com"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/sendcustomaccountrecoveryemail">Microsoft Documentation</see>
    /// </summary>
    Task<SendCustomAccountRecoveryEmailResult> SendCustomAccountRecoveryEmailAsync(SendCustomAccountRecoveryEmailRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends an email based on an email template to a player's contact email
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SendEmailFromTemplateAsync({
    ///   "EmailTemplateId": "B53CA15D92D2E331",
    ///   "PlayFabId": "A01DC15D8E12E230"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/sendemailfromtemplate">Microsoft Documentation</see>
    /// </summary>
    Task<SendEmailFromTemplateResult> SendEmailFromTemplateAsync(SendEmailFromTemplateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends an iOS/Android Push Notification to a specific user, if that user's device has been configured for Push
    /// Notifications in PlayFab. If a user has linked both Android and iOS devices, both will be notified.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SendPushNotificationAsync({
    ///   "Recipient": "F8763A987E",
    ///   "Message": "You have been attacked! Go defend your base!"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/sendpushnotification">Microsoft Documentation</see>
    /// </summary>
    Task<SendPushNotificationResult> SendPushNotificationAsync(SendPushNotificationRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sends an iOS/Android Push Notification template to a specific user, if that user's device has been configured for Push
    /// Notifications in PlayFab. If a user has linked both Android and iOS devices, both will be notified.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SendPushNotificationFromTemplateAsync({
    ///   "Recipient": "F8763A987E",
    ///   "PushNotificationTemplateId": "6bc7dbf0-075a-46e9-8e84-35737a22c6a4"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/sendpushnotificationfromtemplate">Microsoft Documentation</see>
    /// </summary>
    Task<SendPushNotificationResult> SendPushNotificationFromTemplateAsync(SendPushNotificationFromTemplateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the tag list for a specified user in the friend list of another user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetFriendTagsAsync({
    ///   "PlayFabId": "ABCDEF123456",
    ///   "FriendPlayFabId": "298ABC37799",
    ///   "Tags": [
    ///     "sniper",
    ///     "melee"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/friend-list-management/setfriendtags">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> SetFriendTagsAsync(SetFriendTagsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sets the custom data of the indicated Game Server Instance
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetGameServerInstanceDataAsync({
    ///   "LobbyId": "29439584",
    ///   "GameServerData": "\"DataA\":\"123\",\"DataB\":\"321\""
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/setgameserverinstancedata">Microsoft Documentation</see>
    /// </summary>
    Task<SetGameServerInstanceDataResult> SetGameServerInstanceDataAsync(SetGameServerInstanceDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Set the state of the indicated Game Server Instance.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetGameServerInstanceStateAsync({
    ///   "LobbyId": "29439584",
    ///   "State": "Closed"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/setgameserverinstancestate">Microsoft Documentation</see>
    /// </summary>
    Task<SetGameServerInstanceStateResult> SetGameServerInstanceStateAsync(SetGameServerInstanceStateRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Set custom tags for the specified Game Server Instance
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetGameServerInstanceTagsAsync({
    ///   "LobbyId": "29439584",
    ///   "Tags": {
    ///     "TagA": "123",
    ///     "TagB": "321"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/matchmaking/setgameserverinstancetags">Microsoft Documentation</see>
    /// </summary>
    Task<SetGameServerInstanceTagsResult> SetGameServerInstanceTagsAsync(SetGameServerInstanceTagsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sets the player's secret if it is not already set. Player secrets are used to sign API requests. To reset a player's
    /// secret use the Admin or Server API method SetPlayerSecret.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetPlayerSecretAsync({
    ///   "PlayerSecret": "ExampleSecret",
    ///   "PlayFabId": "ABCD1234"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/authentication/setplayersecret">Microsoft Documentation</see>
    /// </summary>
    Task<SetPlayerSecretResult> SetPlayerSecretAsync(SetPlayerSecretRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the key-value store of custom publisher settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetPublisherDataAsync({
    ///   "Key": "Running Speed",
    ///   "Value": "1.03"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/setpublisherdata">Microsoft Documentation</see>
    /// </summary>
    Task<SetPublisherDataResult> SetPublisherDataAsync(SetPublisherDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the key-value store of custom title settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetTitleDataAsync({
    ///   "Key": "Running Speed",
    ///   "Value": "1.03"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/settitledata">Microsoft Documentation</see>
    /// </summary>
    Task<SetTitleDataResult> SetTitleDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the key-value store of custom title settings
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SetTitleInternalDataAsync({
    ///   "Key": "Running Speed",
    ///   "Value": "1.03"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/title-wide-data-management/settitleinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<SetTitleDataResult> SetTitleInternalDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Decrements the character's balance of the specified virtual currency by the stated amount. It is possible
    /// to make a VC balance negative with this API.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SubtractCharacterVirtualCurrencyAsync({
    ///   "PlayFabId": "20394883",
    ///   "CharacterId": "23424524523",
    ///   "VirtualCurrency": "GC",
    ///   "Amount": 100
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/subtractcharactervirtualcurrency">Microsoft Documentation</see>
    /// </summary>
    Task<ModifyCharacterVirtualCurrencyResult> SubtractCharacterVirtualCurrencyAsync(SubtractCharacterVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Decrements the user's balance of the specified virtual currency by the stated amount. It is possible to
    /// make a VC balance negative with this API.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.SubtractUserVirtualCurrencyAsync({
    ///   "PlayFabId": "20394883",
    ///   "VirtualCurrency": "GC",
    ///   "Amount": 100
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/subtractuservirtualcurrency">Microsoft Documentation</see>
    /// </summary>
    Task<ModifyUserVirtualCurrencyResult> SubtractUserVirtualCurrencyAsync(SubtractUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Apple account from the specified user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkAppleAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkapple">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkAppleResult> UnlinkAppleAsync(UnlinkAppleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Battle.net account from the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkBattleNetAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkbattlenetaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UnlinkBattleNetAccountAsync(UnlinkBattleNetAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Facebook account from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkFacebookAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkfacebookaccount">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkFacebookAccountResult> UnlinkFacebookAccountAsync(UnlinkFacebookAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Facebook Instant Games identifier from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkFacebookInstantGamesIdAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "FacebookInstantGamesId": "123456789012345"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkfacebookinstantgamesid">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkFacebookInstantGamesIdResult> UnlinkFacebookInstantGamesIdAsync(UnlinkFacebookInstantGamesIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Game Center account from the specified user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkGameCenterAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkgamecenteraccount">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkGameCenterAccountResult> UnlinkGameCenterAccountAsync(UnlinkGameCenterAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Nintendo account from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkNintendoServiceAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinknintendoserviceaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UnlinkNintendoServiceAccountAsync(UnlinkNintendoServiceAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related NintendoSwitchDeviceId from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkNintendoSwitchDeviceIdAsync({
    ///   "PlayFabId": "1234FA342",
    ///   "NintendoSwitchDeviceId": "526f79204261747479"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinknintendoswitchdeviceid">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkNintendoSwitchDeviceIdResult> UnlinkNintendoSwitchDeviceIdAsync(UnlinkNintendoSwitchDeviceIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related PlayStation :tm: Network account from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkPSNAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkpsnaccount">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkPSNAccountResult> UnlinkPSNAccountAsync(UnlinkPSNAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the custom server identifier from the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkServerCustomIdAsync({
    ///   "PlayFabId": "123412341234",
    ///   "ServerCustomId": "67AB-5397-CC54-EA31"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkservercustomid">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkServerCustomIdResult> UnlinkServerCustomIdAsync(UnlinkServerCustomIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the Steam account associated with the provided Steam ID to the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkSteamIdAsync({
    ///   "PlayFabId": "5a446c83645201"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinksteamid">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkSteamIdResult> UnlinkSteamIdAsync(UnlinkSteamIdRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Twitch account from the user's PlayFab account.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkTwitchAccountAsync({
    ///   "PlayFabId": "1234FA342"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinktwitchaccount">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> UnlinkTwitchAccountAsync(UnlinkTwitchAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks the related Xbox Live account from the user's PlayFab account
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlinkXboxAccountAsync({
    ///   "PlayFabId": "5a446c83645201"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/unlinkxboxaccount">Microsoft Documentation</see>
    /// </summary>
    Task<UnlinkXboxAccountResult> UnlinkXboxAccountAsync(UnlinkXboxAccountRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Opens a specific container (ContainerItemInstanceId), with a specific key (KeyItemInstanceId, when
    /// required), and returns the contents of the opened container. If the container (and key when relevant) are consumable
    /// (RemainingUses &gt; 0), their RemainingUses will be decremented, consistent with the operation of ConsumeItem.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlockContainerInstanceAsync({
    ///   "PlayFabId": "20394883",
    ///   "ContainerItemInstanceId": "123456788",
    ///   "KeyItemInstanceId": "123456789"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/unlockcontainerinstance">Microsoft Documentation</see>
    /// </summary>
    Task<UnlockContainerItemResult> UnlockContainerInstanceAsync(UnlockContainerInstanceRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Searches Player or Character inventory for any ItemInstance matching the given CatalogItemId, if necessary
    /// unlocks it using any appropriate key, and returns the contents of the opened container. If the container (and key when
    /// relevant) are consumable (RemainingUses &gt; 0), their RemainingUses will be decremented, consistent with the operation of
    /// ConsumeItem.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UnlockContainerItemAsync({
    ///   "PlayFabId": "20394883",
    ///   "ContainerItemId": "crate block 1"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/unlockcontaineritem">Microsoft Documentation</see>
    /// </summary>
    Task<UnlockContainerItemResult> UnlockContainerItemAsync(UnlockContainerItemRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Update the avatar URL of the specified player
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateAvatarUrlAsync({
    ///   "PlayFabId": "22ca65837b158fab",
    ///   "ImageUrl": "https://www.gravatar.com/avatar/205e460b479e2e5b48aec07710c08d50"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/updateavatarurl">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UpdateAvatarUrlAsync(UpdateAvatarUrlRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates information of a list of existing bans specified with Ban Ids.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateBansAsync({
    ///   "Bans": [
    ///     {
    ///       "BanId": "E0B5FF89542D413C",
    ///       "Permanent": true,
    ///       "Active": true
    ///     },
    ///     {
    ///       "BanId": "EF43FF89542G1546",
    ///       "Reason": "Royal pardon",
    ///       "Expires": "2016-07-04T00:00:00Z"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/account-management/updatebans">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateBansResult> UpdateBansAsync(UpdateBansRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user's character which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateCharacterDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/updatecharacterdata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateCharacterDataResult> UpdateCharacterDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user's character which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateCharacterInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/updatecharacterinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateCharacterDataResult> UpdateCharacterInternalDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user's character which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateCharacterReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "CharacterId": "98342357",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/character-data/updatecharacterreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateCharacterDataResult> UpdateCharacterReadOnlyDataAsync(UpdateCharacterDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the values of the specified title-specific statistics for the specific character
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateCharacterStatisticsAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "CharacterId": "98765432",
    ///   "CharacterStatistics": {
    ///     "Headshots": 18,
    ///     "Kills": 47
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/characters/updatecharacterstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateCharacterStatisticsResult> UpdateCharacterStatisticsAsync(UpdateCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom property values for a player
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdatePlayerCustomPropertiesAsync({
    ///   "PlayFabId": "2039475",
    ///   "Properties": [
    ///     {
    ///       "Name": "level",
    ///       "Value": 5
    ///     },
    ///     {
    ///       "Name": "created",
    ///       "Value": false
    ///     }
    ///   ],
    ///   "ExpectedPropertiesVersion": 12
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateplayercustomproperties">Microsoft Documentation</see>
    /// </summary>
    Task<UpdatePlayerCustomPropertiesResult> UpdatePlayerCustomPropertiesAsync(UpdatePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the values of the specified title-specific statistics for the user
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdatePlayerStatisticsAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "Statistics": [
    ///     {
    ///       "StatisticName": "Points",
    ///       "Version": 1,
    ///       "Value": 600
    ///     },
    ///     {
    ///       "StatisticName": "Wins",
    ///       "Version": 2,
    ///       "Value": 16
    ///     },
    ///     {
    ///       "StatisticName": "Stars",
    ///       "Value": 7
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateplayerstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<UpdatePlayerStatisticsResult> UpdatePlayerStatisticsAsync(UpdatePlayerStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds, updates, and removes data keys for a shared group object. If the permission is set to Public, all fields updated
    /// or added in this call will be readable by users not in the group. By default, data permissions are set to Private.
    /// Regardless of the permission setting, only members of the group (and the server) can update the data. Shared Groups are
    /// designed for sharing data between a very small number of players, please see our guide:
    /// https://docs.microsoft.com/gaming/playfab/features/social/groups/using-shared-group-data
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateSharedGroupDataAsync({
    ///   "SharedGroupId": "Clan Data",
    ///   "Data": {
    ///     "ClanKills": "34",
    ///     "LastClanUpdate": "2014-10-03T09:21:14Z"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/shared-group-data/updatesharedgroupdata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateSharedGroupDataResult> UpdateSharedGroupDataAsync(UpdateSharedGroupDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserdata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// _NOTE: This is a Legacy Economy API, and is in bugfix-only mode. All new Economy features are being developed only for
    /// version 2._ Updates the key-value pair data tagged to the specified item, which is read-only from the client.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserInventoryItemCustomDataAsync({
    ///   "PlayFabId": "204883457",
    ///   "CharacterId": "9890723423",
    ///   "ItemInstanceId": "88331144",
    ///   "Data": {
    ///     "Equipped": "True",
    ///     "Slot": "Head"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-item-management/updateuserinventoryitemcustomdata">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UpdateUserInventoryItemCustomDataAsync(UpdateUserInventoryItemDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the publisher-specific custom data for the user which is readable and writable by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserPublisherDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserpublisherdata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserPublisherDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the publisher-specific custom data for the user which cannot be accessed by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserPublisherInternalDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserpublisherinternaldata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserPublisherInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the publisher-specific custom data for the user which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserPublisherReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserpublisherreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserPublisherReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the title-specific custom data for the user which can only be read by the client
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserReadOnlyDataAsync({
    ///   "PlayFabId": "2039475",
    ///   "Data": {
    ///     "Class": "Fighter",
    ///     "Gender": "Female",
    ///     "Icon": "Guard 3",
    ///     "Theme": "Colorful"
    ///   },
    ///   "Permission": "Public"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserreadonlydata">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserDataResult> UpdateUserReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates the values of the specified title-specific statistics for the user. By default, clients are not permitted to
    /// update statistics. Developers may override this setting in the Game Manager &gt; Settings &gt; API Features.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.UpdateUserStatisticsAsync({
    ///   "PlayFabId": "10931252888739651331",
    ///   "UserStatistics": {
    ///     "Headshots": 18,
    ///     "Kills": 47
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/player-data-management/updateuserstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateUserStatisticsResult> UpdateUserStatisticsAsync(UpdateUserStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Writes a character-based event into PlayStream.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.WriteCharacterEventAsync({
    ///   "PlayFabId": "3947655299CB786",
    ///   "CharacterId": "E161CB4B7F6C34B",
    ///   "EventName": "character_defeated_enemy",
    ///   "Timestamp": "2016-03-07T00:00:00Z",
    ///   "Body": {
    ///     "Enemy": "guardian",
    ///     "Damage": 5,
    ///     "Coordinates": {
    ///       "X": 123.4,
    ///       "Y": 543.2
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/analytics/writecharacterevent">Microsoft Documentation</see>
    /// </summary>
    Task<WriteEventResponse> WriteCharacterEventAsync(WriteServerCharacterEventRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Writes a player-based event into PlayStream.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.WritePlayerEventAsync({
    ///   "PlayFabId": "3947655299CB786",
    ///   "EventName": "player_defeated_enemy",
    ///   "Timestamp": "2016-03-07T00:00:00Z",
    ///   "Body": {
    ///     "Enemy": "guardian",
    ///     "Damage": 5,
    ///     "Coordinates": {
    ///       "X": 123.4,
    ///       "Y": 543.2
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/analytics/writeplayerevent">Microsoft Documentation</see>
    /// </summary>
    Task<WriteEventResponse> WritePlayerEventAsync(WriteServerPlayerEventRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Writes a title-based event into PlayStream.
    /// <example><br/>Example:<code>
    /// var response = await serverApi.WriteTitleEventAsync({
    ///   "EventName": "client_update_submitted",
    ///   "Timestamp": "2016-03-07T00:00:00Z",
    ///   "Body": {
    ///     "Version": "1.4.50"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/server/analytics/writetitleevent">Microsoft Documentation</see>
    /// </summary>
    Task<WriteEventResponse> WriteTitleEventAsync(WriteTitleEventRequest? request = null, CancellationToken cancellationToken = default);
}
