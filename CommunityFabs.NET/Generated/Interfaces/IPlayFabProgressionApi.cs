using CommunityFabs.NET.Common.Models.Progression;

namespace CommunityFabs.NET;

/// <summary>
/// The Progression area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabProgressionApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabProgressionApi {
    /// <summary>
    /// Creates a new leaderboard definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.CreateLeaderboardDefinitionAsync({
    ///   "Name": "HighestScoresByLevel",
    ///   "EntityType": "title_player_account",
    ///   "VersionConfiguration": {
    ///     "ResetInterval": "Manual",
    ///     "MaxQueryableVersions": 1
    ///   },
    ///   "Columns": [
    ///     {
    ///       "Name": "Hits",
    ///       "SortDirection": "Descending"
    ///     }
    ///   ],
    ///   "SizeLimit": 1000,
    ///   "EventEmissionConfig": {
    ///     "VersionEndConfig": {
    ///       "EventType": "None"
    ///     },
    ///     "EntityRankOnVersionEndConfig": {
    ///       "EventType": "None",
    ///       "RankLimit": 1
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/createleaderboarddefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> CreateLeaderboardDefinitionAsync(CreateLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Create a new entity statistic definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.CreateStatisticDefinitionAsync({
    ///   "Name": "HighestScoresByLevel",
    ///   "AggregationMethod": "Last",
    ///   "Columns": [
    ///     {
    ///       "AggregationMethod": "Min"
    ///     }
    ///   ],
    ///   "EventEmissionConfig": {
    ///     "UpdateEventConfig": {
    ///       "EventType": "None"
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/createstatisticdefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> CreateStatisticDefinitionAsync(CreateStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a leaderboard definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.DeleteLeaderboardDefinitionAsync({
    ///   "Name": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/deleteleaderboarddefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteLeaderboardDefinitionAsync(DeleteLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the specified entries from the given leaderboard.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.DeleteLeaderboardEntriesAsync({
    ///   "Name": "Points",
    ///   "EntityIds": [
    ///     "12802710371",
    ///     "01849174301"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/deleteleaderboardentries">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteLeaderboardEntriesAsync(DeleteLeaderboardEntriesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Delete an entity statistic definition. Will delete all statistics on entity profiles and leaderboards.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.DeleteStatisticDefinitionAsync({
    ///   "Name": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/deletestatisticdefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteStatisticDefinitionAsync(DeleteStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Delete statistics on an entity profile. This will remove all rankings from associated leaderboards.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.DeleteStatisticsAsync({
    ///   "Statistics": [
    ///     {
    ///       "Name": "TotalCarTime"
    ///     },
    ///     {
    ///       "Name": "FastestTimesByMap",
    ///       "Version": 15
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/deletestatistics">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteStatisticsResponse> DeleteStatisticsAsync(DeleteStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get the friend leaderboard for the specified entity. A maximum of 25 friend entries are listed in the leaderboard.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetFriendLeaderboardForEntityAsync({
    ///   "LeaderboardName": "Points"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/getfriendleaderboardforentity">Microsoft Documentation</see>
    /// </summary>
    Task<GetEntityLeaderboardResponse> GetFriendLeaderboardForEntityAsync(GetFriendLeaderboardForEntityRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get the leaderboard for a specific entity type and statistic.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetLeaderboardAsync({
    ///   "LeaderboardName": "Points",
    ///   "Version": 2,
    ///   "StartingPosition": 100,
    ///   "PageSize": 20
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/getleaderboard">Microsoft Documentation</see>
    /// </summary>
    Task<GetEntityLeaderboardResponse> GetLeaderboardAsync(GetEntityLeaderboardRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get the leaderboard around a specific entity.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetLeaderboardAroundEntityAsync({
    ///   "LeaderboardName": "Points",
    ///   "Version": 2,
    ///   "MaxSurroundingEntries": 0,
    ///   "Entity": {
    ///     "Id": "819478109412",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/getleaderboardaroundentity">Microsoft Documentation</see>
    /// </summary>
    Task<GetEntityLeaderboardResponse> GetLeaderboardAroundEntityAsync(GetLeaderboardAroundEntityRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets the specified leaderboard definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetLeaderboardDefinitionAsync({
    ///   "Name": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/getleaderboarddefinition">Microsoft Documentation</see>
    /// </summary>
    Task<GetLeaderboardDefinitionResponse> GetLeaderboardDefinitionAsync(GetLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get the leaderboard limited to a set of entities.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetLeaderboardForEntitiesAsync({
    ///   "LeaderboardName": "Points",
    ///   "Version": 2,
    ///   "EntityIds": [
    ///     "12802710371",
    ///     "01849174301"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/getleaderboardforentities">Microsoft Documentation</see>
    /// </summary>
    Task<GetEntityLeaderboardResponse> GetLeaderboardForEntitiesAsync(GetLeaderboardForEntitiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get current statistic definition information
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetStatisticDefinitionAsync({
    ///   "Name": "Points"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/getstatisticdefinition">Microsoft Documentation</see>
    /// </summary>
    Task<GetStatisticDefinitionResponse> GetStatisticDefinitionAsync(GetStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get all current statistic definitions information
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetStatisticDefinitionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/getstatisticdefinitions">Microsoft Documentation</see>
    /// </summary>
    Task<GetStatisticDefinitionsResponse> GetStatisticDefinitionsAsync(GetStatisticDefinitionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets statistics for the specified entity.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetStatisticsAsync({
    ///   "StatisticNames": [
    ///     "SpeedRuns",
    ///     "Boosts"
    ///   ],
    ///   "Entity": {
    ///     "Id": "A197412JDA",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/getstatistics">Microsoft Documentation</see>
    /// </summary>
    Task<GetStatisticsResponse> GetStatisticsAsync(GetStatisticsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets statistics for the specified collection of entities.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.GetStatisticsForEntitiesAsync({
    ///   "Entities": [
    ///     {
    ///       "Id": "A197412JDA",
    ///       "Type": "title_player_account",
    ///       "TypeString": "title_player_account"
    ///     },
    ///     {
    ///       "Id": "B197412JDB",
    ///       "Type": "title_player_account",
    ///       "TypeString": "title_player_account"
    ///     }
    ///   ],
    ///   "StatisticNames": [
    ///     "SpeedRuns",
    ///     "Boosts"
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/getstatisticsforentities">Microsoft Documentation</see>
    /// </summary>
    Task<GetStatisticsForEntitiesResponse> GetStatisticsForEntitiesAsync(GetStatisticsForEntitiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Increment a leaderboard version.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.IncrementLeaderboardVersionAsync({
    ///   "Name": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/incrementleaderboardversion">Microsoft Documentation</see>
    /// </summary>
    Task<IncrementLeaderboardVersionResponse> IncrementLeaderboardVersionAsync(IncrementLeaderboardVersionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Increment an entity statistic definition version.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.IncrementStatisticVersionAsync({
    ///   "Name": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/incrementstatisticversion">Microsoft Documentation</see>
    /// </summary>
    Task<IncrementStatisticVersionResponse> IncrementStatisticVersionAsync(IncrementStatisticVersionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists the leaderboard definitions defined for the Title.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.ListLeaderboardDefinitionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/listleaderboarddefinitions">Microsoft Documentation</see>
    /// </summary>
    Task<ListLeaderboardDefinitionsResponse> ListLeaderboardDefinitionsAsync(ListLeaderboardDefinitionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Get all current statistic definitions information
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.ListStatisticDefinitionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/liststatisticdefinitions">Microsoft Documentation</see>
    /// </summary>
    Task<ListStatisticDefinitionsResponse> ListStatisticDefinitionsAsync(ListStatisticDefinitionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks an aggregation source from a statistic definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UnlinkAggregationSourceFromStatisticAsync({
    ///   "Name": "TotalKills",
    ///   "SourceStatisticName": "KillsPerPlayer"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/unlinkaggregationsourcefromstatistic">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UnlinkAggregationSourceFromStatisticAsync(UnlinkAggregationSourceFromStatisticRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unlinks a leaderboard definition from it's linked statistic definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UnlinkLeaderboardFromStatisticAsync({
    ///   "Name": "HighestScoresByLevel",
    ///   "StatisticName": "HighestScoresByLevel"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/unlinkleaderboardfromstatistic">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UnlinkLeaderboardFromStatisticAsync(UnlinkLeaderboardFromStatisticRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates a leaderboard definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UpdateLeaderboardDefinitionAsync({
    ///   "Name": "HighestScoresByLevel",
    ///   "VersionConfiguration": {
    ///     "ResetInterval": "Manual",
    ///     "MaxQueryableVersions": 1
    ///   },
    ///   "SizeLimit": 1000,
    ///   "EventEmissionConfig": {
    ///     "VersionEndConfig": {
    ///       "EventType": "None"
    ///     },
    ///     "EntityRankOnVersionEndConfig": {
    ///       "EventType": "None",
    ///       "RankLimit": 1
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/updateleaderboarddefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UpdateLeaderboardDefinitionAsync(UpdateLeaderboardDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds or updates entries on the specified leaderboard.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UpdateLeaderboardEntriesAsync({
    ///   "LeaderboardName": "Points",
    ///   "Entries": [
    ///     {
    ///       "Scores": [
    ///         "100",
    ///         "200"
    ///       ],
    ///       "EntityId": "12802710371"
    ///     },
    ///     {
    ///       "Scores": [
    ///         "120",
    ///         "200"
    ///       ],
    ///       "EntityId": "01849174301"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/leaderboard/leaderboards/updateleaderboardentries">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UpdateLeaderboardEntriesAsync(UpdateLeaderboardEntriesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Update an existing entity statistic definition.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UpdateStatisticDefinitionAsync({
    ///   "Name": "HighestScoresByLevel",
    ///   "VersionConfiguration": {
    ///     "ResetInterval": "Manual",
    ///     "MaxQueryableVersions": 2
    ///   },
    ///   "EventEmissionConfig": {
    ///     "UpdateEventConfig": {
    ///       "EventType": "PlayStream"
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/updatestatisticdefinition">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UpdateStatisticDefinitionAsync(UpdateStatisticDefinitionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Update statistics on an entity profile. Depending on the statistic definition, this may result in entity being ranked
    /// on various leaderboards.
    /// <example><br/>Example:<code>
    /// var response = await progressionApi.UpdateStatisticsAsync({
    ///   "Statistics": [
    ///     {
    ///       "Name": "RoundsWon",
    ///       "Value": 0,
    ///       "Metadata": "BestRun:34.13,Car:13452",
    ///       "Scores": [
    ///         "100",
    ///         "200"
    ///       ]
    ///     },
    ///     {
    ///       "Name": "FastestTimesByMap",
    ///       "Value": 0,
    ///       "Metadata": "Car:13452",
    ///       "Scores": [
    ///         "200",
    ///         "300"
    ///       ]
    ///     },
    ///     {
    ///       "Name": "TotalCarTime",
    ///       "Value": 0,
    ///       "Scores": [
    ///         "300",
    ///         "400"
    ///       ]
    ///     }
    ///   ],
    ///   "Entity": {
    ///     "Id": "A197412JDA",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/statistic/statistics/updatestatistics">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateStatisticsResponse> UpdateStatisticsAsync(UpdateStatisticsRequest? request = null, CancellationToken cancellationToken = default);
}
