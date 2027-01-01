using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Insights area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsEmptyRequest), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsEmptyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetDetailsResponse), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetDetailsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetLimitsResponse), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetLimitsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetOperationStatusRequest), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetOperationStatusRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetOperationStatusResponse), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetOperationStatusResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetPendingOperationsRequest), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetPendingOperationsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsGetPendingOperationsResponse), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsGetPendingOperationsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsOperationResponse), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsOperationResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsPerformanceLevel), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsPerformanceLevel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsSetPerformanceRequest), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsSetPerformanceRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Insights.InsightsSetStorageRetentionRequest), TypeInfoPropertyName = "Insights_CommunityFabs_NET_Common_Models_Insights_InsightsSetStorageRetentionRequest")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Insights.InsightsGetOperationStatusResponse>), TypeInfoPropertyName = "Insights_List_CommunityFabs_NET_Common_Models_Insights_InsightsGetOperationStatusResponse_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Insights.InsightsPerformanceLevel>), TypeInfoPropertyName = "Insights_List_CommunityFabs_NET_Common_Models_Insights_InsightsPerformanceLevel_")]
internal partial class PlayFabInsightsJsonContext : JsonSerializerContext
{
}
