using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the CloudScript area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.AdCampaignAttributionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_AdCampaignAttributionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.CloudScriptRevisionOption), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_CloudScriptRevisionOption")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ContactEmailInfoModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ContactEmailInfoModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ContinentCode), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ContinentCode")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.CountryCode), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_CountryCode")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.EmailVerificationStatus), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_EmailVerificationStatus")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.EmptyResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_EmptyResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.EntityKey), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.EventHubFunctionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_EventHubFunctionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ExecuteCloudScriptResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ExecuteCloudScriptResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ExecuteEntityCloudScriptRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ExecuteEntityCloudScriptRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ExecuteFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ExecuteFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ExecuteFunctionResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ExecuteFunctionResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.FunctionExecutionError), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_FunctionExecutionError")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.FunctionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_FunctionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.GetFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_GetFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.GetFunctionResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_GetFunctionResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.HttpFunctionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_HttpFunctionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.LinkedPlatformAccountModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_LinkedPlatformAccountModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ListEventHubFunctionsResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ListEventHubFunctionsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ListFunctionsRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ListFunctionsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ListFunctionsResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ListFunctionsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ListHttpFunctionsResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ListHttpFunctionsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ListQueuedFunctionsResult), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ListQueuedFunctionsResult")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.LocationModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_LocationModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.LogStatement), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_LogStatement")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.LoginIdentityProvider), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_LoginIdentityProvider")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.MembershipModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_MembershipModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.NameIdentifier), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_NameIdentifier")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PlayStreamEventEnvelopeModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PlayStreamEventEnvelopeModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PlayerProfileModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PlayerProfileModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PostFunctionResultForEntityTriggeredActionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PostFunctionResultForEntityTriggeredActionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PostFunctionResultForFunctionExecutionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PostFunctionResultForFunctionExecutionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PostFunctionResultForPlayerTriggeredActionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PostFunctionResultForPlayerTriggeredActionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PostFunctionResultForScheduledTaskRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PostFunctionResultForScheduledTaskRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PushNotificationPlatform), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PushNotificationPlatform")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.PushNotificationRegistrationModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_PushNotificationRegistrationModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.QueuedFunctionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_QueuedFunctionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.RegisterEventHubFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_RegisterEventHubFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.RegisterHttpFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_RegisterHttpFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.RegisterQueuedFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_RegisterQueuedFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ScriptExecutionError), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ScriptExecutionError")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.StatisticModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_StatisticModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.SubscriptionModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_SubscriptionModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.SubscriptionProviderStatus), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_SubscriptionProviderStatus")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.TagModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_TagModel")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.TriggerType), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_TriggerType")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.UnregisterFunctionRequest), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_UnregisterFunctionRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.CloudScript.ValueToDateModel), TypeInfoPropertyName = "CloudScript_CommunityFabs_NET_Common_Models_CloudScript_ValueToDateModel")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.AdCampaignAttributionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_AdCampaignAttributionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.ContactEmailInfoModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_ContactEmailInfoModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.EventHubFunctionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_EventHubFunctionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.FunctionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_FunctionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.HttpFunctionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_HttpFunctionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.LinkedPlatformAccountModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_LinkedPlatformAccountModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.LocationModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_LocationModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.LogStatement>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_LogStatement_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.MembershipModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_MembershipModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.PushNotificationRegistrationModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_PushNotificationRegistrationModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.QueuedFunctionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_QueuedFunctionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.StatisticModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_StatisticModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.SubscriptionModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_SubscriptionModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.TagModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_TagModel_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.CloudScript.ValueToDateModel>), TypeInfoPropertyName = "CloudScript_List_CommunityFabs_NET_Common_Models_CloudScript_ValueToDateModel_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.CloudScriptRevisionOption>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_CloudScriptRevisionOption_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.ContinentCode>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_ContinentCode_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.CountryCode>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_CountryCode_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.EmailVerificationStatus>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_EmailVerificationStatus_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.LoginIdentityProvider>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_LoginIdentityProvider_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.PushNotificationPlatform>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_PushNotificationPlatform_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.CloudScript.SubscriptionProviderStatus>), TypeInfoPropertyName = "CloudScript_Nullable_CommunityFabs_NET_Common_Models_CloudScript_SubscriptionProviderStatus_")]
internal partial class PlayFabCloudScriptJsonContext : JsonSerializerContext
{
}
