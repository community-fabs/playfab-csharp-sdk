using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the State area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.CreateLinkRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_CreateLinkRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.CreateLinkResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_CreateLinkResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.CreateStateRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_CreateStateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.CreateStateResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_CreateStateResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.DeleteLinkRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_DeleteLinkRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.DeleteStateRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_DeleteStateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.EmptyResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_EmptyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.ExpirySetting), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_ExpirySetting")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.GetLinkMetadataRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_GetLinkMetadataRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.GetLinkMetadataResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_GetLinkMetadataResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.GetStateRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_GetStateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.GetStateResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_GetStateResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.IEnumerable_String), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_IEnumerable_String")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.LinkService), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_LinkService")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.LinkSetting), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_LinkSetting")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.ListStateIdsRequest), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_ListStateIdsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.ListStateIdsResponse), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_ListStateIdsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.State.StateVisibility), TypeInfoPropertyName = "State_CommunityFabs_NET_Common_Models_State_StateVisibility")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.State.StateVisibility>), TypeInfoPropertyName = "State_Nullable_CommunityFabs_NET_Common_Models_State_StateVisibility_")]
internal partial class PlayFabStateJsonContext : JsonSerializerContext
{
}
