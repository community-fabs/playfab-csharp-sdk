using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Sweepstakes area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Sweepstakes.CreateSweepstakeRequest), TypeInfoPropertyName = "Sweepstakes_CommunityFabs_NET_Common_Models_Sweepstakes_CreateSweepstakeRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Sweepstakes.CreateSweepstakeResponse), TypeInfoPropertyName = "Sweepstakes_CommunityFabs_NET_Common_Models_Sweepstakes_CreateSweepstakeResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Sweepstakes.GetSweepstakeRequest), TypeInfoPropertyName = "Sweepstakes_CommunityFabs_NET_Common_Models_Sweepstakes_GetSweepstakeRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Sweepstakes.GetSweepstakeResponse), TypeInfoPropertyName = "Sweepstakes_CommunityFabs_NET_Common_Models_Sweepstakes_GetSweepstakeResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Sweepstakes.Sweepstake), TypeInfoPropertyName = "Sweepstakes_CommunityFabs_NET_Common_Models_Sweepstakes_Sweepstake")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Sweepstakes.Sweepstake>), TypeInfoPropertyName = "Sweepstakes_List_CommunityFabs_NET_Common_Models_Sweepstakes_Sweepstake_")]
internal partial class PlayFabSweepstakesJsonContext : JsonSerializerContext
{
}
