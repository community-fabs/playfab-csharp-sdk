using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Addon area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.ConfigurePSNEventStreamsRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_ConfigurePSNEventStreamsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.ConfigurePSNEventStreamsResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_ConfigurePSNEventStreamsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateAppleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateAppleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateAppleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateAppleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateFacebookInstantGamesRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateFacebookInstantGamesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateFacebookInstantGamesResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateFacebookInstantGamesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateFacebookRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateFacebookRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateFacebookResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateFacebookResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateGoogleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateGoogleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateGoogleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateGoogleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateKongregateRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateKongregateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateKongregateResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateKongregateResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateNintendoRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateNintendoRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateNintendoResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateNintendoResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdatePSNRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdatePSNRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdatePSNResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdatePSNResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateSteamRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateSteamRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateSteamResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateSteamResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateToxModRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateToxModRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateToxModResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateToxModResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateTwitchRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateTwitchRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.CreateOrUpdateTwitchResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_CreateOrUpdateTwitchResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteAppleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteAppleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteAppleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteAppleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteFacebookInstantGamesRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteFacebookInstantGamesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteFacebookInstantGamesResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteFacebookInstantGamesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteFacebookRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteFacebookRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteFacebookResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteFacebookResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteGoogleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteGoogleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteGoogleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteGoogleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteKongregateRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteKongregateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteKongregateResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteKongregateResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteNintendoRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteNintendoRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteNintendoResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteNintendoResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeletePSNRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeletePSNRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeletePSNResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeletePSNResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteSteamRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteSteamRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteSteamResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteSteamResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteToxModRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteToxModRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteToxModResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteToxModResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteTwitchRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteTwitchRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.DeleteTwitchResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_DeleteTwitchResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.EntityKey), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetAppleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetAppleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetAppleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetAppleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetFacebookInstantGamesRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetFacebookInstantGamesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetFacebookInstantGamesResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetFacebookInstantGamesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetFacebookRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetFacebookRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetFacebookResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetFacebookResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetGoogleRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetGoogleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetGoogleResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetGoogleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetKongregateRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetKongregateRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetKongregateResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetKongregateResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetNintendoRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetNintendoRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetNintendoResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetNintendoResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetPSNRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetPSNRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetPSNResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetPSNResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetSteamRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetSteamRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetSteamResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetSteamResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetToxModRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetToxModRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetToxModResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetToxModResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetTwitchRequest), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetTwitchRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.GetTwitchResponse), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_GetTwitchResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Addon.NintendoEnvironment), TypeInfoPropertyName = "Addon_CommunityFabs_NET_Common_Models_Addon_NintendoEnvironment")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Addon.NintendoEnvironment>), TypeInfoPropertyName = "Addon_List_CommunityFabs_NET_Common_Models_Addon_NintendoEnvironment_")]
internal partial class PlayFabAddonJsonContext : JsonSerializerContext
{
}
