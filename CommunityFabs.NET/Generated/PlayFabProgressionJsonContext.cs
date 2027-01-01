using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Progression area's models, generated so that serializing them never has
/// to reflect. One context per area keeps an application from carrying the metadata of areas
/// it never calls: a context is a class, and an unreferenced class is what a linker removes.
/// </summary>
/// <remarks>
/// Every registration carries an explicit name, because PlayFab declares the same type name
/// in several areas and the generator's own naming would leave all but the first of them
/// without metadata. The area class hands this context to the pipeline; a caller never names
/// it. A caller who supplies their own <see cref="System.Text.Json.JsonSerializerOptions"/>
/// keeps their resolvers, which are consulted after this one.
/// </remarks>
[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.CreateLeaderboardDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_CreateLeaderboardDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.CreateStatisticDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_CreateStatisticDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.DeleteLeaderboardDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_DeleteLeaderboardDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.DeleteLeaderboardEntriesRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_DeleteLeaderboardEntriesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.DeleteStatisticDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_DeleteStatisticDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.DeleteStatisticsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_DeleteStatisticsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.DeleteStatisticsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_DeleteStatisticsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EmptyResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EmptyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EntityKey), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EntityLeaderboardEntry), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EntityLeaderboardEntry")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EntityStatisticValue), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EntityStatisticValue")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EntityStatistics), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EntityStatistics")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.EventType), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_EventType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ExternalFriendSources), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ExternalFriendSources")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetEntityLeaderboardRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetEntityLeaderboardRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetEntityLeaderboardResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetEntityLeaderboardResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetFriendLeaderboardForEntityRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetFriendLeaderboardForEntityRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetLeaderboardAroundEntityRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetLeaderboardAroundEntityRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetLeaderboardDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetLeaderboardDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetLeaderboardDefinitionResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetLeaderboardDefinitionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetLeaderboardForEntitiesRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetLeaderboardForEntitiesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticDefinitionResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticDefinitionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticDefinitionsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticDefinitionsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticDefinitionsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticDefinitionsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticsForEntitiesRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticsForEntitiesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticsForEntitiesResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticsForEntitiesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.GetStatisticsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_GetStatisticsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.IncrementLeaderboardVersionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_IncrementLeaderboardVersionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.IncrementLeaderboardVersionResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_IncrementLeaderboardVersionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.IncrementStatisticVersionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_IncrementStatisticVersionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.IncrementStatisticVersionResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_IncrementStatisticVersionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardColumn), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardColumn")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardDefinition), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardDefinition")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardEntityRankOnVersionEndConfig), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardEntityRankOnVersionEndConfig")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardEntryUpdate), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardEntryUpdate")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardEventEmissionConfig), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardEventEmissionConfig")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardSortDirection), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardSortDirection")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LeaderboardVersionEndConfig), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LeaderboardVersionEndConfig")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.LinkedStatisticColumn), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_LinkedStatisticColumn")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ListLeaderboardDefinitionsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ListLeaderboardDefinitionsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ListLeaderboardDefinitionsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ListLeaderboardDefinitionsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ListStatisticDefinitionsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ListStatisticDefinitionsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ListStatisticDefinitionsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ListStatisticDefinitionsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.ResetInterval), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_ResetInterval")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticAggregationMethod), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticAggregationMethod")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticColumn), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticColumn")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticColumnCollection), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticColumnCollection")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticDefinition), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticDefinition")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticDelete), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticDelete")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticUpdate), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticUpdate")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticsEventEmissionConfig), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticsEventEmissionConfig")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.StatisticsUpdateEventConfig), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_StatisticsUpdateEventConfig")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UnlinkAggregationSourceFromStatisticRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UnlinkAggregationSourceFromStatisticRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UnlinkLeaderboardFromStatisticRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UnlinkLeaderboardFromStatisticRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UpdateLeaderboardDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UpdateLeaderboardDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UpdateLeaderboardEntriesRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UpdateLeaderboardEntriesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UpdateStatisticDefinitionRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UpdateStatisticDefinitionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UpdateStatisticsRequest), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UpdateStatisticsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.UpdateStatisticsResponse), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_UpdateStatisticsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Progression.VersionConfiguration), TypeInfoPropertyName = "Progression_CommunityFabs_NET_Common_Models_Progression_VersionConfiguration")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Progression.EntityStatisticValue>), TypeInfoPropertyName = "Progression_Dictionary_string__CommunityFabs_NET_Common_Models_Progression_EntityStatisticValue_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Progression.StatisticColumnCollection>), TypeInfoPropertyName = "Progression_Dictionary_string__CommunityFabs_NET_Common_Models_Progression_StatisticColumnCollection_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.EntityKey>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_EntityKey_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.EntityLeaderboardEntry>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_EntityLeaderboardEntry_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.EntityStatisticValue>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_EntityStatisticValue_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.EntityStatistics>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_EntityStatistics_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.LeaderboardColumn>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_LeaderboardColumn_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.LeaderboardDefinition>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_LeaderboardDefinition_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.LeaderboardEntryUpdate>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_LeaderboardEntryUpdate_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.StatisticColumn>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_StatisticColumn_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.StatisticDefinition>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_StatisticDefinition_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.StatisticDelete>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_StatisticDelete_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Progression.StatisticUpdate>), TypeInfoPropertyName = "Progression_List_CommunityFabs_NET_Common_Models_Progression_StatisticUpdate_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Progression.ExternalFriendSources>), TypeInfoPropertyName = "Progression_Nullable_CommunityFabs_NET_Common_Models_Progression_ExternalFriendSources_")]
internal partial class PlayFabProgressionJsonContext : JsonSerializerContext
{
}
