using CommunityFabs.NET.Common.Models.Admin;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabAdminApi : PlayFabAreaApi, IPlayFabAdminApi {

    [SetsRequiredMembers]
    public PlayFabAdminApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabAdminJsonContext.Default;

    /// <inheritdoc />
    public Task<EmptyResponse> AbortTaskInstanceAsync(AbortTaskInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/AbortTaskInstance", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddLocalizedNewsResult> AddLocalizedNewsAsync(AddLocalizedNewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddLocalizedNewsResult>(new PlayFabApiCall("/Admin/AddLocalizedNews", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddNewsResult> AddNewsAsync(AddNewsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddNewsResult>(new PlayFabApiCall("/Admin/AddNews", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddPlayerTagResult> AddPlayerTagAsync(AddPlayerTagRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddPlayerTagResult>(new PlayFabApiCall("/Admin/AddPlayerTag", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<AddServerBuildResult> AddServerBuildAsync(AddServerBuildRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AddServerBuildResult>(new PlayFabApiCall("/Admin/AddServerBuild", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> AddUserVirtualCurrencyAsync(AddUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Admin/AddUserVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BlankResult> AddVirtualCurrencyTypesAsync(AddVirtualCurrencyTypesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BlankResult>(new PlayFabApiCall("/Admin/AddVirtualCurrencyTypes", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BanUsersResult> BanUsersAsync(BanUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BanUsersResult>(new PlayFabApiCall("/Admin/BanUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CheckLimitedEditionItemAvailabilityResult> CheckLimitedEditionItemAvailabilityAsync(CheckLimitedEditionItemAvailabilityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CheckLimitedEditionItemAvailabilityResult>(new PlayFabApiCall("/Admin/CheckLimitedEditionItemAvailability", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateTaskResult> CreateActionsOnPlayersInSegmentTaskAsync(CreateActionsOnPlayerSegmentTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTaskResult>(new PlayFabApiCall("/Admin/CreateActionsOnPlayersInSegmentTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateTaskResult> CreateCloudScriptAzureFunctionsTaskAsync(CreateCloudScriptAzureFunctionsTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTaskResult>(new PlayFabApiCall("/Admin/CreateCloudScriptAzureFunctionsTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateTaskResult> CreateCloudScriptTaskAsync(CreateCloudScriptTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTaskResult>(new PlayFabApiCall("/Admin/CreateCloudScriptTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateTaskResult> CreateInsightsScheduledScalingTaskAsync(CreateInsightsScheduledScalingTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTaskResult>(new PlayFabApiCall("/Admin/CreateInsightsScheduledScalingTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateIPBanResult> CreateIPBanAsync(CreateIPBanRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateIPBanResult>(new PlayFabApiCall("/Admin/CreateIPBan", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> CreateOpenIdConnectionAsync(CreateOpenIdConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/CreateOpenIdConnection", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreatePlayerSharedSecretResult> CreatePlayerSharedSecretAsync(CreatePlayerSharedSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreatePlayerSharedSecretResult>(new PlayFabApiCall("/Admin/CreatePlayerSharedSecret", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreatePlayerStatisticDefinitionResult> CreatePlayerStatisticDefinitionAsync(CreatePlayerStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreatePlayerStatisticDefinitionResult>(new PlayFabApiCall("/Admin/CreatePlayerStatisticDefinition", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateSegmentResponse> CreateSegmentAsync(CreateSegmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateSegmentResponse>(new PlayFabApiCall("/Admin/CreateSegment", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BlankResult> DeleteContentAsync(DeleteContentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BlankResult>(new PlayFabApiCall("/Admin/DeleteContent", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteEventSinkResult> DeleteEventSinkAsync(DeleteEventSinkRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteEventSinkResult>(new PlayFabApiCall("/Admin/DeleteEventSink", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteMasterPlayerAccountResult> DeleteMasterPlayerAccountAsync(DeleteMasterPlayerAccountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteMasterPlayerAccountResult>(new PlayFabApiCall("/Admin/DeleteMasterPlayerAccount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteMasterPlayerEventDataResult> DeleteMasterPlayerEventDataAsync(DeleteMasterPlayerEventDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteMasterPlayerEventDataResult>(new PlayFabApiCall("/Admin/DeleteMasterPlayerEventData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteMembershipSubscriptionResult> DeleteMembershipSubscriptionAsync(DeleteMembershipSubscriptionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteMembershipSubscriptionResult>(new PlayFabApiCall("/Admin/DeleteMembershipSubscription", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteOpenIdConnectionAsync(DeleteOpenIdConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/DeleteOpenIdConnection", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerResult> DeletePlayerAsync(DeletePlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerResult>(new PlayFabApiCall("/Admin/DeletePlayer", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerCustomPropertiesResult> DeletePlayerCustomPropertiesAsync(DeletePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerCustomPropertiesResult>(new PlayFabApiCall("/Admin/DeletePlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeletePlayerSharedSecretResult> DeletePlayerSharedSecretAsync(DeletePlayerSharedSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeletePlayerSharedSecretResult>(new PlayFabApiCall("/Admin/DeletePlayerSharedSecret", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteSegmentsResponse> DeleteSegmentAsync(DeleteSegmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteSegmentsResponse>(new PlayFabApiCall("/Admin/DeleteSegment", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteStoreResult> DeleteStoreAsync(DeleteStoreRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteStoreResult>(new PlayFabApiCall("/Admin/DeleteStore", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteTaskAsync(DeleteTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/DeleteTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteTitleResult> DeleteTitleAsync(DeleteTitleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteTitleResult>(new PlayFabApiCall("/Admin/DeleteTitle", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteTitleDataOverrideResult> DeleteTitleDataOverrideAsync(DeleteTitleDataOverrideRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteTitleDataOverrideResult>(new PlayFabApiCall("/Admin/DeleteTitleDataOverride", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteUsersResult> DeleteUsersAsync(DeleteUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteUsersResult>(new PlayFabApiCall("/Admin/DeleteUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExportMasterPlayerDataResult> ExportMasterPlayerDataAsync(ExportMasterPlayerDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExportMasterPlayerDataResult>(new PlayFabApiCall("/Admin/ExportMasterPlayerData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExportPlayersInSegmentResult> ExportPlayersInSegmentAsync(ExportPlayersInSegmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExportPlayersInSegmentResult>(new PlayFabApiCall("/Admin/ExportPlayersInSegment", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetActionsOnPlayersInSegmentTaskInstanceResult> GetActionsOnPlayersInSegmentTaskInstanceAsync(GetTaskInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetActionsOnPlayersInSegmentTaskInstanceResult>(new PlayFabApiCall("/Admin/GetActionsOnPlayersInSegmentTaskInstance", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAllActionGroupsResult> GetAllActionGroupsAsync(GetAllActionGroupsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAllActionGroupsResult>(new PlayFabApiCall("/Admin/GetAllActionGroups", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAllSegmentsResult> GetAllSegmentsAsync(GetAllSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAllSegmentsResult>(new PlayFabApiCall("/Admin/GetAllSegments", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCatalogItemsResult> GetCatalogItemsAsync(GetCatalogItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCatalogItemsResult>(new PlayFabApiCall("/Admin/GetCatalogItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCloudScriptAzureFunctionsTaskInstanceResult> GetCloudScriptAzureFunctionsTaskInstanceAsync(GetTaskInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCloudScriptAzureFunctionsTaskInstanceResult>(new PlayFabApiCall("/Admin/GetCloudScriptAzureFunctionsTaskInstance", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCloudScriptRevisionResult> GetCloudScriptRevisionAsync(GetCloudScriptRevisionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCloudScriptRevisionResult>(new PlayFabApiCall("/Admin/GetCloudScriptRevision", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCloudScriptTaskInstanceResult> GetCloudScriptTaskInstanceAsync(GetTaskInstanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCloudScriptTaskInstanceResult>(new PlayFabApiCall("/Admin/GetCloudScriptTaskInstance", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCloudScriptVersionsResult> GetCloudScriptVersionsAsync(GetCloudScriptVersionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCloudScriptVersionsResult>(new PlayFabApiCall("/Admin/GetCloudScriptVersions", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetContentListResult> GetContentListAsync(GetContentListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetContentListResult>(new PlayFabApiCall("/Admin/GetContentList", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetContentUploadUrlResult> GetContentUploadUrlAsync(GetContentUploadUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetContentUploadUrlResult>(new PlayFabApiCall("/Admin/GetContentUploadUrl", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetDataReportResult> GetDataReportAsync(GetDataReportRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetDataReportResult>(new PlayFabApiCall("/Admin/GetDataReport", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEventSinksResult> GetEventSinksAsync(GetEventSinksRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEventSinksResult>(new PlayFabApiCall("/Admin/GetEventSinks", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetIPBanResult> GetIPBansForIPAsync(GetIPBanRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetIPBanResult>(new PlayFabApiCall("/Admin/GetIPBansForIP", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAllIPBansResult> GetIPBansForTitleAsync(GetAllIPBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAllIPBansResult>(new PlayFabApiCall("/Admin/GetIPBansForTitle", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMatchmakerGameInfoResult> GetMatchmakerGameInfoAsync(GetMatchmakerGameInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMatchmakerGameInfoResult>(new PlayFabApiCall("/Admin/GetMatchmakerGameInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMatchmakerGameModesResult> GetMatchmakerGameModesAsync(GetMatchmakerGameModesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMatchmakerGameModesResult>(new PlayFabApiCall("/Admin/GetMatchmakerGameModes", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayedTitleListResult> GetPlayedTitleListAsync(GetPlayedTitleListRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayedTitleListResult>(new PlayFabApiCall("/Admin/GetPlayedTitleList", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerCustomPropertyResult> GetPlayerCustomPropertyAsync(GetPlayerCustomPropertyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerCustomPropertyResult>(new PlayFabApiCall("/Admin/GetPlayerCustomProperty", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerIdFromAuthTokenResult> GetPlayerIdFromAuthTokenAsync(GetPlayerIdFromAuthTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerIdFromAuthTokenResult>(new PlayFabApiCall("/Admin/GetPlayerIdFromAuthToken", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerProfileResult> GetPlayerProfileAsync(GetPlayerProfileRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerProfileResult>(new PlayFabApiCall("/Admin/GetPlayerProfile", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSegmentsResult> GetPlayerSegmentsAsync(GetPlayersSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSegmentsResult>(new PlayFabApiCall("/Admin/GetPlayerSegments", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSharedSecretsResult> GetPlayerSharedSecretsAsync(GetPlayerSharedSecretsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSharedSecretsResult>(new PlayFabApiCall("/Admin/GetPlayerSharedSecrets", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticDefinitionsResult> GetPlayerStatisticDefinitionsAsync(GetPlayerStatisticDefinitionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticDefinitionsResult>(new PlayFabApiCall("/Admin/GetPlayerStatisticDefinitions", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerStatisticVersionsResult> GetPlayerStatisticVersionsAsync(GetPlayerStatisticVersionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerStatisticVersionsResult>(new PlayFabApiCall("/Admin/GetPlayerStatisticVersions", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerTagsResult> GetPlayerTagsAsync(GetPlayerTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerTagsResult>(new PlayFabApiCall("/Admin/GetPlayerTags", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPolicyResponse> GetPolicyAsync(GetPolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPolicyResponse>(new PlayFabApiCall("/Admin/GetPolicy", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPublisherDataResult> GetPublisherDataAsync(GetPublisherDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPublisherDataResult>(new PlayFabApiCall("/Admin/GetPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetRandomResultTablesResult> GetRandomResultTablesAsync(GetRandomResultTablesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetRandomResultTablesResult>(new PlayFabApiCall("/Admin/GetRandomResultTables", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayersInSegmentExportResponse> GetSegmentExportAsync(GetPlayersInSegmentExportRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayersInSegmentExportResponse>(new PlayFabApiCall("/Admin/GetSegmentExport", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSegmentPlayerCountResult> GetSegmentPlayerCountAsync(GetSegmentPlayerCountRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSegmentPlayerCountResult>(new PlayFabApiCall("/Admin/GetSegmentPlayerCount", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetSegmentsResponse> GetSegmentsAsync(GetSegmentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetSegmentsResponse>(new PlayFabApiCall("/Admin/GetSegments", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetServerBuildInfoResult> GetServerBuildInfoAsync(GetServerBuildInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetServerBuildInfoResult>(new PlayFabApiCall("/Admin/GetServerBuildInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStoreItemsResult> GetStoreItemsAsync(GetStoreItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStoreItemsResult>(new PlayFabApiCall("/Admin/GetStoreItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<StoreMetricsResponse> GetStoreMetricsAsync(StoreMetricsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<StoreMetricsResponse>(new PlayFabApiCall("/Admin/GetStoreMetrics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTaskInstancesResult> GetTaskInstancesAsync(GetTaskInstancesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTaskInstancesResult>(new PlayFabApiCall("/Admin/GetTaskInstances", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTasksResult> GetTasksAsync(GetTasksRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTasksResult>(new PlayFabApiCall("/Admin/GetTasks", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleDataResult> GetTitleDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleDataResult>(new PlayFabApiCall("/Admin/GetTitleData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleDataResult> GetTitleInternalDataAsync(GetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleDataResult>(new PlayFabApiCall("/Admin/GetTitleInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<LookupUserAccountInfoResult> GetUserAccountInfoAsync(LookupUserAccountInfoRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LookupUserAccountInfoResult>(new PlayFabApiCall("/Admin/GetUserAccountInfo", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserBansResult> GetUserBansAsync(GetUserBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserBansResult>(new PlayFabApiCall("/Admin/GetUserBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserInventoryResult> GetUserInventoryAsync(GetUserInventoryRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserInventoryResult>(new PlayFabApiCall("/Admin/GetUserInventory", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherInternalDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserPublisherInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserPublisherReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserPublisherReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetUserDataResult> GetUserReadOnlyDataAsync(GetUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetUserDataResult>(new PlayFabApiCall("/Admin/GetUserReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<GrantItemsToUsersResult> GrantItemsToUsersAsync(GrantItemsToUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GrantItemsToUsersResult>(new PlayFabApiCall("/Admin/GrantItemsToUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<IncrementLimitedEditionItemAvailabilityResult> IncrementLimitedEditionItemAvailabilityAsync(IncrementLimitedEditionItemAvailabilityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IncrementLimitedEditionItemAvailabilityResult>(new PlayFabApiCall("/Admin/IncrementLimitedEditionItemAvailability", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<IncrementPlayerStatisticVersionResult> IncrementPlayerStatisticVersionAsync(IncrementPlayerStatisticVersionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IncrementPlayerStatisticVersionResult>(new PlayFabApiCall("/Admin/IncrementPlayerStatisticVersion", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListOpenIdConnectionResponse> ListOpenIdConnectionAsync(ListOpenIdConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListOpenIdConnectionResponse>(new PlayFabApiCall("/Admin/ListOpenIdConnection", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListPlayerCustomPropertiesResult> ListPlayerCustomPropertiesAsync(ListPlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListPlayerCustomPropertiesResult>(new PlayFabApiCall("/Admin/ListPlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListBuildsResult> ListServerBuildsAsync(ListBuildsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListBuildsResult>(new PlayFabApiCall("/Admin/ListServerBuilds", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListVirtualCurrencyTypesResult> ListVirtualCurrencyTypesAsync(ListVirtualCurrencyTypesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListVirtualCurrencyTypesResult>(new PlayFabApiCall("/Admin/ListVirtualCurrencyTypes", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyMatchmakerGameModesResult> ModifyMatchmakerGameModesAsync(ModifyMatchmakerGameModesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyMatchmakerGameModesResult>(new PlayFabApiCall("/Admin/ModifyMatchmakerGameModes", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyServerBuildResult> ModifyServerBuildAsync(ModifyServerBuildRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyServerBuildResult>(new PlayFabApiCall("/Admin/ModifyServerBuild", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RefundPurchaseResponse> RefundPurchaseAsync(RefundPurchaseRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RefundPurchaseResponse>(new PlayFabApiCall("/Admin/RefundPurchase", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemovePlayerTagResult> RemovePlayerTagAsync(RemovePlayerTagRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemovePlayerTagResult>(new PlayFabApiCall("/Admin/RemovePlayerTag", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveServerBuildResult> RemoveServerBuildAsync(RemoveServerBuildRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveServerBuildResult>(new PlayFabApiCall("/Admin/RemoveServerBuild", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BlankResult> RemoveVirtualCurrencyTypesAsync(RemoveVirtualCurrencyTypesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BlankResult>(new PlayFabApiCall("/Admin/RemoveVirtualCurrencyTypes", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ResetCharacterStatisticsResult> ResetCharacterStatisticsAsync(ResetCharacterStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ResetCharacterStatisticsResult>(new PlayFabApiCall("/Admin/ResetCharacterStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ResetPasswordResult> ResetPasswordAsync(ResetPasswordRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ResetPasswordResult>(new PlayFabApiCall("/Admin/ResetPassword", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<BlankResult> ResetUsersAsync(ResetUsersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BlankResult>(new PlayFabApiCall("/Admin/ResetUsers", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ResetUserStatisticsResult> ResetUserStatisticsAsync(ResetUserStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ResetUserStatisticsResult>(new PlayFabApiCall("/Admin/ResetUserStatistics", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ResolvePurchaseDisputeResponse> ResolvePurchaseDisputeAsync(ResolvePurchaseDisputeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ResolvePurchaseDisputeResponse>(new PlayFabApiCall("/Admin/ResolvePurchaseDispute", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeAllBansForUserResult> RevokeAllBansForUserAsync(RevokeAllBansForUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeAllBansForUserResult>(new PlayFabApiCall("/Admin/RevokeAllBansForUser", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeBansResult> RevokeBansAsync(RevokeBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeBansResult>(new PlayFabApiCall("/Admin/RevokeBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeInventoryResult> RevokeInventoryItemAsync(RevokeInventoryItemRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeInventoryResult>(new PlayFabApiCall("/Admin/RevokeInventoryItem", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeInventoryItemsResult> RevokeInventoryItemsAsync(RevokeInventoryItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeInventoryItemsResult>(new PlayFabApiCall("/Admin/RevokeInventoryItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RevokeIPBanResult> RevokeIPBanAsync(RevokeIPBanRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RevokeIPBanResult>(new PlayFabApiCall("/Admin/RevokeIPBan", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<RunTaskResult> RunTaskAsync(RunTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RunTaskResult>(new PlayFabApiCall("/Admin/RunTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SendAccountRecoveryEmailResult> SendAccountRecoveryEmailAsync(SendAccountRecoveryEmailRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SendAccountRecoveryEmailResult>(new PlayFabApiCall("/Admin/SendAccountRecoveryEmail", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCatalogItemsResult> SetCatalogItemsAsync(UpdateCatalogItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCatalogItemsResult>(new PlayFabApiCall("/Admin/SetCatalogItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetEventSinkResult> SetEventSinkAsync(SetEventSinkRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetEventSinkResult>(new PlayFabApiCall("/Admin/SetEventSink", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetMembershipOverrideResult> SetMembershipOverrideAsync(SetMembershipOverrideRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetMembershipOverrideResult>(new PlayFabApiCall("/Admin/SetMembershipOverride", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPlayerSecretResult> SetPlayerSecretAsync(SetPlayerSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPlayerSecretResult>(new PlayFabApiCall("/Admin/SetPlayerSecret", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPublishedRevisionResult> SetPublishedRevisionAsync(SetPublishedRevisionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPublishedRevisionResult>(new PlayFabApiCall("/Admin/SetPublishedRevision", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetPublisherDataResult> SetPublisherDataAsync(SetPublisherDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetPublisherDataResult>(new PlayFabApiCall("/Admin/SetPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateStoreItemsResult> SetStoreItemsAsync(UpdateStoreItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateStoreItemsResult>(new PlayFabApiCall("/Admin/SetStoreItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTitleDataResult> SetTitleDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTitleDataResult>(new PlayFabApiCall("/Admin/SetTitleData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTitleDataAndOverridesResult> SetTitleDataAndOverridesAsync(SetTitleDataAndOverridesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTitleDataAndOverridesResult>(new PlayFabApiCall("/Admin/SetTitleDataAndOverrides", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTitleDataResult> SetTitleInternalDataAsync(SetTitleDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTitleDataResult>(new PlayFabApiCall("/Admin/SetTitleInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetupPushNotificationResult> SetupPushNotificationAsync(SetupPushNotificationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetupPushNotificationResult>(new PlayFabApiCall("/Admin/SetupPushNotification", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ModifyUserVirtualCurrencyResult> SubtractUserVirtualCurrencyAsync(SubtractUserVirtualCurrencyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ModifyUserVirtualCurrencyResult>(new PlayFabApiCall("/Admin/SubtractUserVirtualCurrency", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateBansResult> UpdateBansAsync(UpdateBansRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateBansResult>(new PlayFabApiCall("/Admin/UpdateBans", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCatalogItemsResult> UpdateCatalogItemsAsync(UpdateCatalogItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCatalogItemsResult>(new PlayFabApiCall("/Admin/UpdateCatalogItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateCloudScriptResult> UpdateCloudScriptAsync(UpdateCloudScriptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateCloudScriptResult>(new PlayFabApiCall("/Admin/UpdateCloudScript", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateIPBanResult> UpdateIPBanAsync(UpdateIPBanRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateIPBanResult>(new PlayFabApiCall("/Admin/UpdateIPBan", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateOpenIdConnectionAsync(UpdateOpenIdConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/UpdateOpenIdConnection", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerCustomPropertiesResult> UpdatePlayerCustomPropertiesAsync(UpdatePlayerCustomPropertiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerCustomPropertiesResult>(new PlayFabApiCall("/Admin/UpdatePlayerCustomProperties", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerSharedSecretResult> UpdatePlayerSharedSecretAsync(UpdatePlayerSharedSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerSharedSecretResult>(new PlayFabApiCall("/Admin/UpdatePlayerSharedSecret", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePlayerStatisticDefinitionResult> UpdatePlayerStatisticDefinitionAsync(UpdatePlayerStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePlayerStatisticDefinitionResult>(new PlayFabApiCall("/Admin/UpdatePlayerStatisticDefinition", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePolicyResponse> UpdatePolicyAsync(UpdatePolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePolicyResponse>(new PlayFabApiCall("/Admin/UpdatePolicy", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateRandomResultTablesResult> UpdateRandomResultTablesAsync(UpdateRandomResultTablesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateRandomResultTablesResult>(new PlayFabApiCall("/Admin/UpdateRandomResultTables", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateSegmentResponse> UpdateSegmentAsync(UpdateSegmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateSegmentResponse>(new PlayFabApiCall("/Admin/UpdateSegment", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateStoreItemsResult> UpdateStoreItemsAsync(UpdateStoreItemsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateStoreItemsResult>(new PlayFabApiCall("/Admin/UpdateStoreItems", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateTaskAsync(UpdateTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Admin/UpdateTask", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserPublisherData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherInternalDataAsync(UpdateUserInternalDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserPublisherInternalData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserPublisherReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserPublisherReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserDataResult> UpdateUserReadOnlyDataAsync(UpdateUserDataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserDataResult>(new PlayFabApiCall("/Admin/UpdateUserReadOnlyData", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateUserTitleDisplayNameResult> UpdateUserTitleDisplayNameAsync(UpdateUserTitleDisplayNameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateUserTitleDisplayNameResult>(new PlayFabApiCall("/Admin/UpdateUserTitleDisplayName", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

    /// <inheritdoc />
    public Task<ValidateApiPolicyResponse> ValidateApiPolicyAsync(ValidateApiPolicyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ValidateApiPolicyResponse>(new PlayFabApiCall("/Admin/ValidateApiPolicy", PlayFabAuthType.DeveloperSecretKey, request), cancellationToken);

}
