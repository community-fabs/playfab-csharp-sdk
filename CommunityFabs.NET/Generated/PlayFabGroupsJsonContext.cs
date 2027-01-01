using System.Text.Json.Serialization;

// Registering a model means naming it, and a fair number of PlayFab's models are marked
// obsolete but still reachable from a live endpoint. Naming one here is not the caller
// opting into it, so the warning that is right everywhere else is wrong on this list.
#pragma warning disable CS0618

namespace CommunityFabs.NET;

/// <summary>
/// JSON metadata for the Groups area's models, generated so that serializing them never has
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
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.AcceptGroupApplicationRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_AcceptGroupApplicationRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.AcceptGroupInvitationRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_AcceptGroupInvitationRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.AddMembersRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_AddMembersRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ApplyToGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ApplyToGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ApplyToGroupResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ApplyToGroupResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.BlockEntityRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_BlockEntityRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ChangeMemberRoleRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ChangeMemberRoleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.CreateGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_CreateGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.CreateGroupResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_CreateGroupResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.CreateGroupRoleRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_CreateGroupRoleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.CreateGroupRoleResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_CreateGroupRoleResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.DeleteGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_DeleteGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.DeleteRoleRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_DeleteRoleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.EmptyResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_EmptyResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.EntityKey), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_EntityKey")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.EntityMemberRole), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_EntityMemberRole")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.EntityWithLineage), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_EntityWithLineage")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GetGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GetGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GetGroupResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GetGroupResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GroupApplication), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GroupApplication")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GroupBlock), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GroupBlock")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GroupInvitation), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GroupInvitation")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GroupRole), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GroupRole")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.GroupWithRoles), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_GroupWithRoles")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.InviteToGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_InviteToGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.InviteToGroupResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_InviteToGroupResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.IsMemberRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_IsMemberRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.IsMemberResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_IsMemberResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupApplicationsRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupApplicationsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupApplicationsResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupApplicationsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupBlocksRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupBlocksRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupBlocksResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupBlocksResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupInvitationsRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupInvitationsRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupInvitationsResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupInvitationsResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupMembersRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupMembersRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListGroupMembersResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListGroupMembersResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListMembershipOpportunitiesRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListMembershipOpportunitiesRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListMembershipOpportunitiesResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListMembershipOpportunitiesResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListMembershipRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListMembershipRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.ListMembershipResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_ListMembershipResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.OperationTypes), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_OperationTypes")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.RemoveGroupApplicationRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_RemoveGroupApplicationRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.RemoveGroupInvitationRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_RemoveGroupInvitationRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.RemoveMembersRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_RemoveMembersRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.UnblockEntityRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_UnblockEntityRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.UpdateGroupRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_UpdateGroupRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.UpdateGroupResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_UpdateGroupResponse")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.UpdateGroupRoleRequest), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_UpdateGroupRoleRequest")]
[JsonSerializable(typeof(CommunityFabs.NET.Common.Models.Groups.UpdateGroupRoleResponse), TypeInfoPropertyName = "Groups_CommunityFabs_NET_Common_Models_Groups_UpdateGroupRoleResponse")]
[JsonSerializable(typeof(Dictionary<string, CommunityFabs.NET.Common.Models.Groups.EntityKey>), TypeInfoPropertyName = "Groups_Dictionary_string__CommunityFabs_NET_Common_Models_Groups_EntityKey_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.EntityKey>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_EntityKey_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.EntityMemberRole>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_EntityMemberRole_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.EntityWithLineage>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_EntityWithLineage_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.GroupApplication>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_GroupApplication_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.GroupBlock>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_GroupBlock_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.GroupInvitation>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_GroupInvitation_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.GroupRole>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_GroupRole_")]
[JsonSerializable(typeof(List<CommunityFabs.NET.Common.Models.Groups.GroupWithRoles>), TypeInfoPropertyName = "Groups_List_CommunityFabs_NET_Common_Models_Groups_GroupWithRoles_")]
[JsonSerializable(typeof(Nullable<CommunityFabs.NET.Common.Models.Groups.OperationTypes>), TypeInfoPropertyName = "Groups_Nullable_CommunityFabs_NET_Common_Models_Groups_OperationTypes_")]
internal partial class PlayFabGroupsJsonContext : JsonSerializerContext
{
}
