using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Experimentation area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.AnalysisTaskState), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_AnalysisTaskState")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.CreateExclusionGroupRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_CreateExclusionGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.CreateExclusionGroupResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_CreateExclusionGroupResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.CreateExperimentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_CreateExperimentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.CreateExperimentResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_CreateExperimentResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.DeleteExclusionGroupRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_DeleteExclusionGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.DeleteExperimentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_DeleteExperimentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.EmptyResponse), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_EmptyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.EntityKey), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.ExclusionGroupTrafficAllocation), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_ExclusionGroupTrafficAllocation")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.Experiment), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_Experiment")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.ExperimentExclusionGroup), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_ExperimentExclusionGroup")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.ExperimentState), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_ExperimentState")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.ExperimentType), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_ExperimentType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExclusionGroupTrafficRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExclusionGroupTrafficRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExclusionGroupTrafficResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExclusionGroupTrafficResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExclusionGroupsRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExclusionGroupsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExclusionGroupsResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExclusionGroupsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExperimentsRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExperimentsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetExperimentsResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetExperimentsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetLatestScorecardRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetLatestScorecardRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetLatestScorecardResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetLatestScorecardResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetTreatmentAssignmentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetTreatmentAssignmentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.GetTreatmentAssignmentResult), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_GetTreatmentAssignmentResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.MetricData), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_MetricData")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.Scorecard), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_Scorecard")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.ScorecardDataRow), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_ScorecardDataRow")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.StartExperimentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_StartExperimentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.StopExperimentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_StopExperimentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.TreatmentAssignment), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_TreatmentAssignment")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.UpdateExclusionGroupRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_UpdateExclusionGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.UpdateExperimentRequest), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_UpdateExperimentRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.Variable), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_Variable")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Experimentation.Variant), TypeInfoPropertyName = "Experimentation_CommunityFabs_NET_Common_Models_Experimentation_Variant")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Experimentation.MetricData>), TypeInfoPropertyName = "Experimentation_Dictionary_string__CommunityFabs_NET_Common_Models_Experimentation_MetricData_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.ExclusionGroupTrafficAllocation>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_ExclusionGroupTrafficAllocation_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.Experiment>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_Experiment_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.ExperimentExclusionGroup>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_ExperimentExclusionGroup_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.ScorecardDataRow>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_ScorecardDataRow_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.Variable>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_Variable_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Experimentation.Variant>), TypeInfoPropertyName = "Experimentation_List_CommunityFabs_NET_Common_Models_Experimentation_Variant_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Experimentation.AnalysisTaskState>), TypeInfoPropertyName = "Experimentation_Nullable_CommunityFabs_NET_Common_Models_Experimentation_AnalysisTaskState_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Experimentation.ExperimentState>), TypeInfoPropertyName = "Experimentation_Nullable_CommunityFabs_NET_Common_Models_Experimentation_ExperimentState_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Experimentation.ExperimentType>), TypeInfoPropertyName = "Experimentation_Nullable_CommunityFabs_NET_Common_Models_Experimentation_ExperimentType_")]
internal partial class PlayFabExperimentationJsonContext : JsonSerializerContext
{
}
