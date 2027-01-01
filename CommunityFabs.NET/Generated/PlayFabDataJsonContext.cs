using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Data area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.AbortFileUploadsRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_AbortFileUploadsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.AbortFileUploadsResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_AbortFileUploadsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.DeleteFilesRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_DeleteFilesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.DeleteFilesResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_DeleteFilesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.EntityKey), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.FinalizeFileUploadsRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_FinalizeFileUploadsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.FinalizeFileUploadsResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_FinalizeFileUploadsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.GetFileMetadata), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_GetFileMetadata")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.GetFilesRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_GetFilesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.GetFilesResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_GetFilesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.GetObjectsRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_GetObjectsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.GetObjectsResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_GetObjectsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.InitiateFileUploadMetadata), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_InitiateFileUploadMetadata")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.InitiateFileUploadsRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_InitiateFileUploadsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.InitiateFileUploadsResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_InitiateFileUploadsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.ObjectResult), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_ObjectResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.OperationTypes), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_OperationTypes")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.SetObject), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_SetObject")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.SetObjectInfo), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_SetObjectInfo")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.SetObjectsRequest), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_SetObjectsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Data.SetObjectsResponse), TypeInfoPropertyName = "Data_CommunityFabs_NET_Common_Models_Data_SetObjectsResponse")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Data.GetFileMetadata>), TypeInfoPropertyName = "Data_Dictionary_string__CommunityFabs_NET_Common_Models_Data_GetFileMetadata_")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Data.ObjectResult>), TypeInfoPropertyName = "Data_Dictionary_string__CommunityFabs_NET_Common_Models_Data_ObjectResult_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Data.InitiateFileUploadMetadata>), TypeInfoPropertyName = "Data_List_CommunityFabs_NET_Common_Models_Data_InitiateFileUploadMetadata_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Data.SetObject>), TypeInfoPropertyName = "Data_List_CommunityFabs_NET_Common_Models_Data_SetObject_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Data.SetObjectInfo>), TypeInfoPropertyName = "Data_List_CommunityFabs_NET_Common_Models_Data_SetObjectInfo_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Data.OperationTypes>), TypeInfoPropertyName = "Data_Nullable_CommunityFabs_NET_Common_Models_Data_OperationTypes_")]
internal partial class PlayFabDataJsonContext : JsonSerializerContext
{
}
