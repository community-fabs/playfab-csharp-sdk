using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Profiles area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EffectType), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EffectType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityDataObject), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityDataObject")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityKey), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityLineage), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityLineage")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityPermissionStatement), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityPermissionStatement")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityProfileBody), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityProfileBody")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityProfileFileMetadata), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityProfileFileMetadata")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.EntityStatisticValue), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_EntityStatisticValue")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetEntityProfileRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetEntityProfileRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetEntityProfileResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetEntityProfileResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetEntityProfilesRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetEntityProfilesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetEntityProfilesResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetEntityProfilesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetGlobalPolicyRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetGlobalPolicyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetGlobalPolicyResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetGlobalPolicyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetTitlePlayersFromMasterPlayerAccountIdsRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetTitlePlayersFromMasterPlayerAccountIdsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetTitlePlayersFromMasterPlayerAccountIdsResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetTitlePlayersFromMasterPlayerAccountIdsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetTitlePlayersFromProviderIDsResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetTitlePlayersFromProviderIDsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.GetTitlePlayersFromXboxLiveIDsRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_GetTitlePlayersFromXboxLiveIDsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.OperationTypes), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_OperationTypes")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetAvatarUrlRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetAvatarUrlRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetAvatarUrlResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetAvatarUrlResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetDisplayNameRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetDisplayNameRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetDisplayNameResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetDisplayNameResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetEntityProfilePolicyRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetEntityProfilePolicyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetEntityProfilePolicyResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetEntityProfilePolicyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetGlobalPolicyRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetGlobalPolicyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetGlobalPolicyResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetGlobalPolicyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetProfileLanguageRequest), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetProfileLanguageRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.SetProfileLanguageResponse), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_SetProfileLanguageResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.StatisticAggregationMethod), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_StatisticAggregationMethod")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.StatisticColumn), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_StatisticColumn")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Profiles.StatisticColumnCollection), TypeInfoPropertyName = "Profiles_CommunityFabs_NET_Common_Models_Profiles_StatisticColumnCollection")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.EntityDataObject>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_EntityDataObject_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.EntityKey>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_EntityKey_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.EntityLineage>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_EntityLineage_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.EntityProfileFileMetadata>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_EntityProfileFileMetadata_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.EntityStatisticValue>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_EntityStatisticValue_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Profiles.StatisticColumnCollection>), TypeInfoPropertyName = "Profiles_Dictionary_string__CommunityFabs_NET_Common_Models_Profiles_StatisticColumnCollection_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Profiles.EntityKey>), TypeInfoPropertyName = "Profiles_List_CommunityFabs_NET_Common_Models_Profiles_EntityKey_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Profiles.EntityPermissionStatement>), TypeInfoPropertyName = "Profiles_List_CommunityFabs_NET_Common_Models_Profiles_EntityPermissionStatement_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Profiles.EntityProfileBody>), TypeInfoPropertyName = "Profiles_List_CommunityFabs_NET_Common_Models_Profiles_EntityProfileBody_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Profiles.StatisticColumn>), TypeInfoPropertyName = "Profiles_List_CommunityFabs_NET_Common_Models_Profiles_StatisticColumn_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Profiles.OperationTypes>), TypeInfoPropertyName = "Profiles_Nullable_CommunityFabs_NET_Common_Models_Profiles_OperationTypes_")]
internal partial class PlayFabProfilesJsonContext : JsonSerializerContext
{
}
