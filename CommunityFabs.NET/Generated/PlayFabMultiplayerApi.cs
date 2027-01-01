using CommunityFabs.NET.Common.Models.Multiplayer;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabMultiplayerApi : PlayFabAreaApi, IPlayFabMultiplayerApi {

    [SetsRequiredMembers]
    public PlayFabMultiplayerApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabMultiplayerJsonContext.Default;

    /// <inheritdoc />
    public Task<CancelAllMatchmakingTicketsForPlayerResult> CancelAllMatchmakingTicketsForPlayerAsync(CancelAllMatchmakingTicketsForPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelAllMatchmakingTicketsForPlayerResult>(new PlayFabApiCall("/Match/CancelAllMatchmakingTicketsForPlayer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CancelAllServerBackfillTicketsForPlayerResult> CancelAllServerBackfillTicketsForPlayerAsync(CancelAllServerBackfillTicketsForPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelAllServerBackfillTicketsForPlayerResult>(new PlayFabApiCall("/Match/CancelAllServerBackfillTicketsForPlayer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CancelMatchmakingTicketResult> CancelMatchmakingTicketAsync(CancelMatchmakingTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelMatchmakingTicketResult>(new PlayFabApiCall("/Match/CancelMatchmakingTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CancelModelResponse> CancelModelAsync(CancelModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelModelResponse>(new PlayFabApiCall("/TrueSkill/CancelModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CancelServerBackfillTicketResult> CancelServerBackfillTicketAsync(CancelServerBackfillTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CancelServerBackfillTicketResult>(new PlayFabApiCall("/Match/CancelServerBackfillTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateBaseModelResponse> CreateBaseModelAsync(CreateBaseModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateBaseModelResponse>(new PlayFabApiCall("/TrueSkill/CreateBaseModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateBatchModelResponse> CreateBatchModelAsync(CreateBatchModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateBatchModelResponse>(new PlayFabApiCall("/TrueSkill/CreateBatchModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<BuildAliasDetailsResponse> CreateBuildAliasAsync(CreateBuildAliasRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BuildAliasDetailsResponse>(new PlayFabApiCall("/MultiplayerServer/CreateBuildAlias", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateBuildWithCustomContainerResponse> CreateBuildWithCustomContainerAsync(CreateBuildWithCustomContainerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateBuildWithCustomContainerResponse>(new PlayFabApiCall("/MultiplayerServer/CreateBuildWithCustomContainer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateBuildWithManagedContainerResponse> CreateBuildWithManagedContainerAsync(CreateBuildWithManagedContainerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateBuildWithManagedContainerResponse>(new PlayFabApiCall("/MultiplayerServer/CreateBuildWithManagedContainer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateBuildWithProcessBasedServerResponse> CreateBuildWithProcessBasedServerAsync(CreateBuildWithProcessBasedServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateBuildWithProcessBasedServerResponse>(new PlayFabApiCall("/MultiplayerServer/CreateBuildWithProcessBasedServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateLobbyResult> CreateLobbyAsync(CreateLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateLobbyResult>(new PlayFabApiCall("/Lobby/CreateLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateMatchmakingTicketResult> CreateMatchmakingTicketAsync(CreateMatchmakingTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateMatchmakingTicketResult>(new PlayFabApiCall("/Match/CreateMatchmakingTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateRemoteUserResponse> CreateRemoteUserAsync(CreateRemoteUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateRemoteUserResponse>(new PlayFabApiCall("/MultiplayerServer/CreateRemoteUser", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateScenarioResponse> CreateScenarioAsync(CreateScenarioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateScenarioResponse>(new PlayFabApiCall("/TrueSkill/CreateScenario", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateServerBackfillTicketResult> CreateServerBackfillTicketAsync(CreateServerBackfillTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateServerBackfillTicketResult>(new PlayFabApiCall("/Match/CreateServerBackfillTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateMatchmakingTicketResult> CreateServerMatchmakingTicketAsync(CreateServerMatchmakingTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateMatchmakingTicketResult>(new PlayFabApiCall("/Match/CreateServerMatchmakingTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateTitleMultiplayerServersQuotaChangeResponse> CreateTitleMultiplayerServersQuotaChangeAsync(CreateTitleMultiplayerServersQuotaChangeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTitleMultiplayerServersQuotaChangeResponse>(new PlayFabApiCall("/MultiplayerServer/CreateTitleMultiplayerServersQuotaChange", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeactivateModelResponse> DeactivateModelAsync(DeactivateModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeactivateModelResponse>(new PlayFabApiCall("/TrueSkill/DeactivateModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteAssetAsync(DeleteAssetRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteAsset", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteBuildAsync(DeleteBuildRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteBuild", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteBuildAliasAsync(DeleteBuildAliasRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteBuildAlias", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteBuildRegionAsync(DeleteBuildRegionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteBuildRegion", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteCertificateAsync(DeleteCertificateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteCertificate", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteContainerImageRepositoryAsync(DeleteContainerImageRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteContainerImageRepository", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> DeleteLobbyAsync(DeleteLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/DeleteLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteModelResponse> DeleteModelAsync(DeleteModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteModelResponse>(new PlayFabApiCall("/TrueSkill/DeleteModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteRemoteUserAsync(DeleteRemoteUserRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteRemoteUser", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteScenarioResponse> DeleteScenarioAsync(DeleteScenarioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteScenarioResponse>(new PlayFabApiCall("/TrueSkill/DeleteScenario", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteSecretAsync(DeleteSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/DeleteSecret", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EnableMultiplayerServersForTitleResponse> EnableMultiplayerServersForTitleAsync(EnableMultiplayerServersForTitleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EnableMultiplayerServersForTitleResponse>(new PlayFabApiCall("/MultiplayerServer/EnableMultiplayerServersForTitle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> EnablePartiesForTitleAsync(EnablePartiesForTitleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Party/EnablePartiesForTitle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<FindFriendLobbiesResult> FindFriendLobbiesAsync(FindFriendLobbiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<FindFriendLobbiesResult>(new PlayFabApiCall("/Lobby/FindFriendLobbies", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<FindLobbiesResult> FindLobbiesAsync(FindLobbiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<FindLobbiesResult>(new PlayFabApiCall("/Lobby/FindLobbies", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAssetDownloadUrlResponse> GetAssetDownloadUrlAsync(GetAssetDownloadUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAssetDownloadUrlResponse>(new PlayFabApiCall("/MultiplayerServer/GetAssetDownloadUrl", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetAssetUploadUrlResponse> GetAssetUploadUrlAsync(GetAssetUploadUrlRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetAssetUploadUrlResponse>(new PlayFabApiCall("/MultiplayerServer/GetAssetUploadUrl", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetBuildResponse> GetBuildAsync(GetBuildRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetBuildResponse>(new PlayFabApiCall("/MultiplayerServer/GetBuild", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<BuildAliasDetailsResponse> GetBuildAliasAsync(GetBuildAliasRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BuildAliasDetailsResponse>(new PlayFabApiCall("/MultiplayerServer/GetBuildAlias", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCognitiveServicesLocalesResponse> GetCognitiveServicesLocalesAsync(GetCognitiveServicesLocalesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCognitiveServicesLocalesResponse>(new PlayFabApiCall("/MultiplayerServer/GetCognitiveServicesLocales", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetCognitiveServicesTokenResponse> GetCognitiveServicesTokenAsync(GetCognitiveServicesTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetCognitiveServicesTokenResponse>(new PlayFabApiCall("/MultiplayerServer/GetCognitiveServicesToken", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetContainerRegistryCredentialsResponse> GetContainerRegistryCredentialsAsync(GetContainerRegistryCredentialsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetContainerRegistryCredentialsResponse>(new PlayFabApiCall("/MultiplayerServer/GetContainerRegistryCredentials", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLobbyResult> GetLobbyAsync(GetLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLobbyResult>(new PlayFabApiCall("/Lobby/GetLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMatchResult> GetMatchAsync(GetMatchRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMatchResult>(new PlayFabApiCall("/Match/GetMatch", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMatchmakingQueueResult> GetMatchmakingQueueAsync(GetMatchmakingQueueRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMatchmakingQueueResult>(new PlayFabApiCall("/Match/GetMatchmakingQueue", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMatchmakingTicketResult> GetMatchmakingTicketAsync(GetMatchmakingTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMatchmakingTicketResult>(new PlayFabApiCall("/Match/GetMatchmakingTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetModelDetailsResponse> GetModelDetailsAsync(GetModelDetailsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetModelDetailsResponse>(new PlayFabApiCall("/TrueSkill/GetModelDetails", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetModelsByScenarioResponse> GetModelsByScenarioAsync(GetModelsByScenarioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetModelsByScenarioResponse>(new PlayFabApiCall("/TrueSkill/GetModelsByScenario", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMultiplayerServerAndTokenResponse> GetMultiplayerServerAndTokenAsync(GetMultiplayerServerAndTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMultiplayerServerAndTokenResponse>(new PlayFabApiCall("/MultiplayerServer/GetMultiplayerServerAndToken", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMultiplayerServerDetailsResponse> GetMultiplayerServerDetailsAsync(GetMultiplayerServerDetailsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMultiplayerServerDetailsResponse>(new PlayFabApiCall("/MultiplayerServer/GetMultiplayerServerDetails", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMultiplayerServerLogsResponse> GetMultiplayerServerLogsAsync(GetMultiplayerServerLogsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMultiplayerServerLogsResponse>(new PlayFabApiCall("/MultiplayerServer/GetMultiplayerServerLogs", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetMultiplayerServerLogsResponse> GetMultiplayerSessionLogsBySessionIdAsync(GetMultiplayerSessionLogsBySessionIdRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetMultiplayerServerLogsResponse>(new PlayFabApiCall("/MultiplayerServer/GetMultiplayerSessionLogsBySessionId", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSkillResponse> GetPlayerSkillAsync(GetPlayerSkillRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSkillResponse>(new PlayFabApiCall("/TrueSkill/GetPlayerSkill", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSkillForConditionsResponse> GetPlayerSkillForConditionsAsync(GetPlayerSkillForConditionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSkillForConditionsResponse>(new PlayFabApiCall("/TrueSkill/GetPlayerSkillForConditions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSkillForConditionsFromModelResponse> GetPlayerSkillForConditionsFromModelAsync(GetPlayerSkillForConditionsFromModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSkillForConditionsFromModelResponse>(new PlayFabApiCall("/TrueSkill/GetPlayerSkillForConditionsFromModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetPlayerSkillFromModelResponse> GetPlayerSkillFromModelAsync(GetPlayerSkillFromModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetPlayerSkillFromModelResponse>(new PlayFabApiCall("/TrueSkill/GetPlayerSkillFromModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetQueueStatisticsResult> GetQueueStatisticsAsync(GetQueueStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetQueueStatisticsResult>(new PlayFabApiCall("/Match/GetQueueStatistics", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetRemoteLoginEndpointResponse> GetRemoteLoginEndpointAsync(GetRemoteLoginEndpointRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetRemoteLoginEndpointResponse>(new PlayFabApiCall("/MultiplayerServer/GetRemoteLoginEndpoint", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetScenarioConfigurationResponse> GetScenarioConfigurationAsync(GetScenarioConfigurationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetScenarioConfigurationResponse>(new PlayFabApiCall("/TrueSkill/GetScenarioConfiguration", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetScenarioConfigurationsResponse> GetScenarioConfigurationsAsync(GetScenarioConfigurationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetScenarioConfigurationsResponse>(new PlayFabApiCall("/TrueSkill/GetScenarioConfigurations", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetServerBackfillTicketResult> GetServerBackfillTicketAsync(GetServerBackfillTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetServerBackfillTicketResult>(new PlayFabApiCall("/Match/GetServerBackfillTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleEnabledForMultiplayerServersStatusResponse> GetTitleEnabledForMultiplayerServersStatusAsync(GetTitleEnabledForMultiplayerServersStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleEnabledForMultiplayerServersStatusResponse>(new PlayFabApiCall("/MultiplayerServer/GetTitleEnabledForMultiplayerServersStatus", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleMultiplayerServersQuotaChangeResponse> GetTitleMultiplayerServersQuotaChangeAsync(GetTitleMultiplayerServersQuotaChangeRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleMultiplayerServersQuotaChangeResponse>(new PlayFabApiCall("/MultiplayerServer/GetTitleMultiplayerServersQuotaChange", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTitleMultiplayerServersQuotasResponse> GetTitleMultiplayerServersQuotasAsync(GetTitleMultiplayerServersQuotasRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTitleMultiplayerServersQuotasResponse>(new PlayFabApiCall("/MultiplayerServer/GetTitleMultiplayerServersQuotas", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> InviteToLobbyAsync(InviteToLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/InviteToLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<JoinLobbyResult> JoinArrangedLobbyAsync(JoinArrangedLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<JoinLobbyResult>(new PlayFabApiCall("/Lobby/JoinArrangedLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<JoinLobbyResult> JoinLobbyAsync(JoinLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<JoinLobbyResult>(new PlayFabApiCall("/Lobby/JoinLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<JoinLobbyAsServerResult> JoinLobbyAsServerAsync(JoinLobbyAsServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<JoinLobbyAsServerResult>(new PlayFabApiCall("/Lobby/JoinLobbyAsServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<JoinMatchmakingTicketResult> JoinMatchmakingTicketAsync(JoinMatchmakingTicketRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<JoinMatchmakingTicketResult>(new PlayFabApiCall("/Match/JoinMatchmakingTicket", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> LeaveLobbyAsync(LeaveLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/LeaveLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> LeaveLobbyAsServerAsync(LeaveLobbyAsServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/LeaveLobbyAsServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMultiplayerServersResponse> ListArchivedMultiplayerServersAsync(ListMultiplayerServersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMultiplayerServersResponse>(new PlayFabApiCall("/MultiplayerServer/ListArchivedMultiplayerServers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListAssetSummariesResponse> ListAssetSummariesAsync(ListAssetSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListAssetSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListAssetSummaries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListBuildAliasesResponse> ListBuildAliasesAsync(ListBuildAliasesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListBuildAliasesResponse>(new PlayFabApiCall("/MultiplayerServer/ListBuildAliases", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListBuildSummariesResponse> ListBuildSummariesAsync(ListBuildSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListBuildSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListBuildSummaries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListBuildSummariesResponse> ListBuildSummariesV2Async(ListBuildSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListBuildSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListBuildSummariesV2", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListCertificateSummariesResponse> ListCertificateSummariesAsync(ListCertificateSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListCertificateSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListCertificateSummaries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListContainerImagesResponse> ListContainerImagesAsync(ListContainerImagesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListContainerImagesResponse>(new PlayFabApiCall("/MultiplayerServer/ListContainerImages", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListContainerImageTagsResponse> ListContainerImageTagsAsync(ListContainerImageTagsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListContainerImageTagsResponse>(new PlayFabApiCall("/MultiplayerServer/ListContainerImageTags", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMatchmakingQueuesResult> ListMatchmakingQueuesAsync(ListMatchmakingQueuesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMatchmakingQueuesResult>(new PlayFabApiCall("/Match/ListMatchmakingQueues", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMatchmakingTicketsForPlayerResult> ListMatchmakingTicketsForPlayerAsync(ListMatchmakingTicketsForPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMatchmakingTicketsForPlayerResult>(new PlayFabApiCall("/Match/ListMatchmakingTicketsForPlayer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMultiplayerServersResponse> ListMultiplayerServersAsync(ListMultiplayerServersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMultiplayerServersResponse>(new PlayFabApiCall("/MultiplayerServer/ListMultiplayerServers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListPartyQosServersResponse> ListPartyQosServersAsync(ListPartyQosServersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListPartyQosServersResponse>(new PlayFabApiCall("/MultiplayerServer/ListPartyQosServers", PlayFabAuthType.None, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListQosServersResponse> ListQosServersAsync(ListQosServersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListQosServersResponse>(new PlayFabApiCall("/MultiplayerServer/ListQosServers", PlayFabAuthType.None, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListQosServersForTitleResponse> ListQosServersForTitleAsync(ListQosServersForTitleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListQosServersForTitleResponse>(new PlayFabApiCall("/MultiplayerServer/ListQosServersForTitle", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListSecretSummariesResponse> ListSecretSummariesAsync(ListSecretSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListSecretSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListSecretSummaries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListServerBackfillTicketsForPlayerResult> ListServerBackfillTicketsForPlayerAsync(ListServerBackfillTicketsForPlayerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListServerBackfillTicketsForPlayerResult>(new PlayFabApiCall("/Match/ListServerBackfillTicketsForPlayer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListTitleMultiplayerServersQuotaChangesResponse> ListTitleMultiplayerServersQuotaChangesAsync(ListTitleMultiplayerServersQuotaChangesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListTitleMultiplayerServersQuotaChangesResponse>(new PlayFabApiCall("/MultiplayerServer/ListTitleMultiplayerServersQuotaChanges", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListVirtualMachineSummariesResponse> ListVirtualMachineSummariesAsync(ListVirtualMachineSummariesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListVirtualMachineSummariesResponse>(new PlayFabApiCall("/MultiplayerServer/ListVirtualMachineSummaries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RemoveMatchmakingQueueResult> RemoveMatchmakingQueueAsync(RemoveMatchmakingQueueRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RemoveMatchmakingQueueResult>(new PlayFabApiCall("/Match/RemoveMatchmakingQueue", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> RemoveMemberAsync(RemoveMemberFromLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/RemoveMember", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RequestMultiplayerServerResponse> RequestMultiplayerServerAsync(RequestMultiplayerServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RequestMultiplayerServerResponse>(new PlayFabApiCall("/MultiplayerServer/RequestMultiplayerServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RequestMultiplayerServerAndTokenResponse> RequestMultiplayerServerAndTokenAsync(RequestMultiplayerServerAndTokenRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RequestMultiplayerServerAndTokenResponse>(new PlayFabApiCall("/MultiplayerServer/RequestMultiplayerServerAndToken", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RequestPartyResponse> RequestPartyAsync(RequestPartyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RequestPartyResponse>(new PlayFabApiCall("/Party/RequestParty", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RequestPartyServiceResponse> RequestPartyServiceAsync(RequestPartyServiceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RequestPartyServiceResponse>(new PlayFabApiCall("/Party/RequestPartyService", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<RolloverContainerRegistryCredentialsResponse> RolloverContainerRegistryCredentialsAsync(RolloverContainerRegistryCredentialsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<RolloverContainerRegistryCredentialsResponse>(new PlayFabApiCall("/MultiplayerServer/RolloverContainerRegistryCredentials", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetMatchmakingQueueResult> SetMatchmakingQueueAsync(SetMatchmakingQueueRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetMatchmakingQueueResult>(new PlayFabApiCall("/Match/SetMatchmakingQueue", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> ShutdownMultiplayerServerAsync(ShutdownMultiplayerServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/ShutdownMultiplayerServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SubscribeToLobbyResourceResult> SubscribeToLobbyResourceAsync(SubscribeToLobbyResourceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SubscribeToLobbyResourceResult>(new PlayFabApiCall("/Lobby/SubscribeToLobbyResource", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SubscribeToMatchResourceResult> SubscribeToMatchmakingResourceAsync(SubscribeToMatchResourceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SubscribeToMatchResourceResult>(new PlayFabApiCall("/Match/SubscribeToMatchmakingResource", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> UnsubscribeFromLobbyResourceAsync(UnsubscribeFromLobbyResourceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/UnsubscribeFromLobbyResource", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UnsubscribeFromMatchResourceResult> UnsubscribeFromMatchmakingResourceAsync(UnsubscribeFromMatchResourceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UnsubscribeFromMatchResourceResult>(new PlayFabApiCall("/Match/UnsubscribeFromMatchmakingResource", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UntagContainerImageAsync(UntagContainerImageRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UntagContainerImage", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<BuildAliasDetailsResponse> UpdateBuildAliasAsync(UpdateBuildAliasRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<BuildAliasDetailsResponse>(new PlayFabApiCall("/MultiplayerServer/UpdateBuildAlias", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateBuildNameAsync(UpdateBuildNameRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UpdateBuildName", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateBuildRegionAsync(UpdateBuildRegionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UpdateBuildRegion", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateBuildRegionsAsync(UpdateBuildRegionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UpdateBuildRegions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> UpdateLobbyAsync(UpdateLobbyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/UpdateLobby", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<LobbyEmptyResult> UpdateLobbyAsServerAsync(UpdateLobbyAsServerRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<LobbyEmptyResult>(new PlayFabApiCall("/Lobby/UpdateLobbyAsServer", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateModelResponse> UpdateModelAsync(UpdateModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateModelResponse>(new PlayFabApiCall("/TrueSkill/UpdateModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdatePrimaryModelResponse> UpdatePrimaryModelAsync(UpdatePrimaryModelRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdatePrimaryModelResponse>(new PlayFabApiCall("/TrueSkill/UpdatePrimaryModel", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateScenarioConfigurationResponse> UpdateScenarioConfigurationAsync(UpdateScenarioConfigurationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateScenarioConfigurationResponse>(new PlayFabApiCall("/TrueSkill/UpdateScenarioConfiguration", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UploadCertificateAsync(UploadCertificateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UploadCertificate", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UploadMatchResultResponse> UploadMatchResultAsync(UploadMatchResultRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UploadMatchResultResponse>(new PlayFabApiCall("/TrueSkill/UploadMatchResult", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UploadSecretAsync(UploadSecretRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/MultiplayerServer/UploadSecret", PlayFabAuthType.EntityToken, request), cancellationToken);

}
