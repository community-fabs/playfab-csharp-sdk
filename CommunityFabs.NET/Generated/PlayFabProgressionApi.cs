using CommunityFabs.NET.Common.Models.Progression;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabProgressionApi : PlayFabAreaApi, IPlayFabProgressionApi {

    [SetsRequiredMembers]
    public PlayFabProgressionApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabProgressionJsonContext.Default;

    /// <inheritdoc />
    public Task<EmptyResponse> CreateLeaderboardDefinitionAsync(CreateLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/CreateLeaderboardDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> CreateStatisticDefinitionAsync(CreateStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Statistic/CreateStatisticDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteLeaderboardDefinitionAsync(DeleteLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/DeleteLeaderboardDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteLeaderboardEntriesAsync(DeleteLeaderboardEntriesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/DeleteLeaderboardEntries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteStatisticDefinitionAsync(DeleteStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Statistic/DeleteStatisticDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteStatisticsResponse> DeleteStatisticsAsync(DeleteStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteStatisticsResponse>(new PlayFabApiCall("/Statistic/DeleteStatistics", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityLeaderboardResponse> GetFriendLeaderboardForEntityAsync(GetFriendLeaderboardForEntityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityLeaderboardResponse>(new PlayFabApiCall("/Leaderboard/GetFriendLeaderboardForEntity", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityLeaderboardResponse> GetLeaderboardAsync(GetEntityLeaderboardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityLeaderboardResponse>(new PlayFabApiCall("/Leaderboard/GetLeaderboard", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityLeaderboardResponse> GetLeaderboardAroundEntityAsync(GetLeaderboardAroundEntityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityLeaderboardResponse>(new PlayFabApiCall("/Leaderboard/GetLeaderboardAroundEntity", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLeaderboardDefinitionResponse> GetLeaderboardDefinitionAsync(GetLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLeaderboardDefinitionResponse>(new PlayFabApiCall("/Leaderboard/GetLeaderboardDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEntityLeaderboardResponse> GetLeaderboardForEntitiesAsync(GetLeaderboardForEntitiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEntityLeaderboardResponse>(new PlayFabApiCall("/Leaderboard/GetLeaderboardForEntities", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStatisticDefinitionResponse> GetStatisticDefinitionAsync(GetStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStatisticDefinitionResponse>(new PlayFabApiCall("/Statistic/GetStatisticDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStatisticDefinitionsResponse> GetStatisticDefinitionsAsync(GetStatisticDefinitionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStatisticDefinitionsResponse>(new PlayFabApiCall("/Statistic/GetStatisticDefinitions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStatisticsResponse> GetStatisticsAsync(GetStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStatisticsResponse>(new PlayFabApiCall("/Statistic/GetStatistics", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStatisticsForEntitiesResponse> GetStatisticsForEntitiesAsync(GetStatisticsForEntitiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStatisticsForEntitiesResponse>(new PlayFabApiCall("/Statistic/GetStatisticsForEntities", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<IncrementLeaderboardVersionResponse> IncrementLeaderboardVersionAsync(IncrementLeaderboardVersionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IncrementLeaderboardVersionResponse>(new PlayFabApiCall("/Leaderboard/IncrementLeaderboardVersion", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<IncrementStatisticVersionResponse> IncrementStatisticVersionAsync(IncrementStatisticVersionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IncrementStatisticVersionResponse>(new PlayFabApiCall("/Statistic/IncrementStatisticVersion", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListLeaderboardDefinitionsResponse> ListLeaderboardDefinitionsAsync(ListLeaderboardDefinitionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListLeaderboardDefinitionsResponse>(new PlayFabApiCall("/Leaderboard/ListLeaderboardDefinitions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListStatisticDefinitionsResponse> ListStatisticDefinitionsAsync(ListStatisticDefinitionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListStatisticDefinitionsResponse>(new PlayFabApiCall("/Statistic/ListStatisticDefinitions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkAggregationSourceFromStatisticAsync(UnlinkAggregationSourceFromStatisticRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Statistic/UnlinkAggregationSourceFromStatistic", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnlinkLeaderboardFromStatisticAsync(UnlinkLeaderboardFromStatisticRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/UnlinkLeaderboardFromStatistic", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateLeaderboardDefinitionAsync(UpdateLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/UpdateLeaderboardDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateLeaderboardEntriesAsync(UpdateLeaderboardEntriesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Leaderboard/UpdateLeaderboardEntries", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateStatisticDefinitionAsync(UpdateStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Statistic/UpdateStatisticDefinition", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateStatisticsResponse> UpdateStatisticsAsync(UpdateStatisticsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateStatisticsResponse>(new PlayFabApiCall("/Statistic/UpdateStatistics", PlayFabAuthType.EntityToken, request), cancellationToken);

}
