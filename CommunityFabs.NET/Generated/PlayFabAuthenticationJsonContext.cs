using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Authentication area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.AuthenticateCustomIdRequest), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_AuthenticateCustomIdRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.AuthenticateCustomIdResult), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_AuthenticateCustomIdResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.DeleteRequest), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_DeleteRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.EmptyResponse), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_EmptyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.EntityKey), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.EntityLineage), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_EntityLineage")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.EntityTokenResponse), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_EntityTokenResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.GetEntityTokenRequest), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_GetEntityTokenRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.GetEntityTokenResponse), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_GetEntityTokenResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.IdentifiedDeviceType), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_IdentifiedDeviceType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.LoginIdentityProvider), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_LoginIdentityProvider")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.ValidateEntityTokenRequest), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_ValidateEntityTokenRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Authentication.ValidateEntityTokenResponse), TypeInfoPropertyName = "Authentication_CommunityFabs_NET_Common_Models_Authentication_ValidateEntityTokenResponse")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Authentication.IdentifiedDeviceType>), TypeInfoPropertyName = "Authentication_Nullable_CommunityFabs_NET_Common_Models_Authentication_IdentifiedDeviceType_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Authentication.LoginIdentityProvider>), TypeInfoPropertyName = "Authentication_Nullable_CommunityFabs_NET_Common_Models_Authentication_LoginIdentityProvider_")]
internal partial class PlayFabAuthenticationJsonContext : JsonSerializerContext
{
}
