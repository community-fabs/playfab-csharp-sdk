using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Events area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.CreateTelemetryKeyRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_CreateTelemetryKeyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.CreateTelemetryKeyResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_CreateTelemetryKeyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionAzureBlobSettings), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionAzureBlobSettings")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionAzureDataExplorerSettings), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionAzureDataExplorerSettings")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionDetails), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionDetails")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionErrorState), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionErrorState")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionFabricKQLSettings), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionFabricKQLSettings")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionSettings), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionSettings")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionStatusDetails), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionStatusDetails")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DataConnectionType), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DataConnectionType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteDataConnectionRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteDataConnectionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteDataConnectionResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteDataConnectionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteEventSamplingRatioRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteEventSamplingRatioRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteEventSamplingRatioResult), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteEventSamplingRatioResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteTelemetryKeyRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteTelemetryKeyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.DeleteTelemetryKeyResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_DeleteTelemetryKeyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.EntityKey), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.EventContents), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_EventContents")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.EventSamplingRatio), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_EventSamplingRatio")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetDataConnectionRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetDataConnectionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetDataConnectionResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetDataConnectionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetEventSamplingRatioRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetEventSamplingRatioRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetEventSamplingRatioResult), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetEventSamplingRatioResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetEventSamplingRatiosRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetEventSamplingRatiosRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetEventSamplingRatiosResult), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetEventSamplingRatiosResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetTelemetryKeyRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetTelemetryKeyRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.GetTelemetryKeyResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_GetTelemetryKeyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.ListDataConnectionsRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_ListDataConnectionsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.ListDataConnectionsResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_ListDataConnectionsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.ListTelemetryKeysRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_ListTelemetryKeysRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.ListTelemetryKeysResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_ListTelemetryKeysResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetDataConnectionActiveRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetDataConnectionActiveRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetDataConnectionActiveResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetDataConnectionActiveResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetDataConnectionRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetDataConnectionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetDataConnectionResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetDataConnectionResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetEventSamplingRatioRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetEventSamplingRatioRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetEventSamplingRatioResult), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetEventSamplingRatioResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetTelemetryKeyActiveRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetTelemetryKeyActiveRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.SetTelemetryKeyActiveResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_SetTelemetryKeyActiveResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.TelemetryKeyDetails), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_TelemetryKeyDetails")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.WriteEventsRequest), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_WriteEventsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Events.WriteEventsResponse), TypeInfoPropertyName = "Events_CommunityFabs_NET_Common_Models_Events_WriteEventsResponse")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Events.DataConnectionDetails>), TypeInfoPropertyName = "Events_List_CommunityFabs_NET_Common_Models_Events_DataConnectionDetails_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Events.EventContents>), TypeInfoPropertyName = "Events_List_CommunityFabs_NET_Common_Models_Events_EventContents_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Events.EventSamplingRatio>), TypeInfoPropertyName = "Events_List_CommunityFabs_NET_Common_Models_Events_EventSamplingRatio_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Events.TelemetryKeyDetails>), TypeInfoPropertyName = "Events_List_CommunityFabs_NET_Common_Models_Events_TelemetryKeyDetails_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Events.DataConnectionErrorState>), TypeInfoPropertyName = "Events_Nullable_CommunityFabs_NET_Common_Models_Events_DataConnectionErrorState_")]
internal partial class PlayFabEventsJsonContext : JsonSerializerContext
{
}
