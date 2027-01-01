using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Matchmaker area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.AuthUserRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_AuthUserRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.AuthUserResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_AuthUserResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.DeregisterGameRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_DeregisterGameRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.DeregisterGameResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_DeregisterGameResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.ItemInstance), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_ItemInstance")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.PlayerJoinedRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_PlayerJoinedRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.PlayerJoinedResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_PlayerJoinedResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.PlayerLeftRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_PlayerLeftRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.PlayerLeftResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_PlayerLeftResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.Region), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_Region")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.RegisterGameRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_RegisterGameRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.RegisterGameResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_RegisterGameResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.StartGameRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_StartGameRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.StartGameResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_StartGameResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.UserInfoRequest), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_UserInfoRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.UserInfoResponse), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_UserInfoResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Matchmaker.VirtualCurrencyRechargeTime), TypeInfoPropertyName = "Matchmaker_CommunityFabs_NET_Common_Models_Matchmaker_VirtualCurrencyRechargeTime")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Matchmaker.VirtualCurrencyRechargeTime>), TypeInfoPropertyName = "Matchmaker_Dictionary_string__CommunityFabs_NET_Common_Models_Matchmaker_VirtualCurrencyRechargeTime_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Matchmaker.ItemInstance>), TypeInfoPropertyName = "Matchmaker_List_CommunityFabs_NET_Common_Models_Matchmaker_ItemInstance_")]
internal partial class PlayFabMatchmakerJsonContext : JsonSerializerContext
{
}
