using CommunityFabs.NET.Common.Models.Groups;

namespace CommunityFabs.NET;

/// <summary>
/// The Groups area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabGroupsApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabGroupsApi {
    /// <summary>
    /// Accepts an outstanding invitation to to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.AcceptGroupApplicationAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/acceptgroupapplication">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> AcceptGroupApplicationAsync(AcceptGroupApplicationRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Accepts an invitation to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.AcceptGroupInvitationAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/acceptgroupinvitation">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> AcceptGroupInvitationAsync(AcceptGroupInvitationRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Adds members to a group or role.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.AddMembersAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Members": [
    ///     {
    ///       "Id": "90901000",
    ///       "Type": "title_player_account",
    ///       "TypeString": "title_player_account"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/addmembers">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> AddMembersAsync(AddMembersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Applies to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ApplyToGroupAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/applytogroup">Microsoft Documentation</see>
    /// </summary>
    Task<ApplyToGroupResponse> ApplyToGroupAsync(ApplyToGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Blocks a list of entities from joining a group.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.BlockEntityAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/blockentity">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> BlockEntityAsync(BlockEntityRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Changes the role membership of a list of entities from one role to another.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ChangeMemberRoleAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "OriginRoleId": "awesomepeople",
    ///   "DestinationRoleId": "members",
    ///   "Members": [
    ///     {
    ///       "Id": "90901000",
    ///       "Type": "title_player_account",
    ///       "TypeString": "title_player_account"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/changememberrole">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> ChangeMemberRoleAsync(ChangeMemberRoleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates a new group.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.CreateGroupAsync({
    ///   "GroupName": "Example Group"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/creategroup">Microsoft Documentation</see>
    /// </summary>
    Task<CreateGroupResponse> CreateGroupAsync(CreateGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates a new group role.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.CreateRoleAsync({
    ///   "RoleId": "example",
    ///   "RoleName": "Example Role",
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/createrole">Microsoft Documentation</see>
    /// </summary>
    Task<CreateGroupRoleResponse> CreateRoleAsync(CreateGroupRoleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a group and all roles, invitations, join requests, and blocks associated with it.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.DeleteGroupAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/deletegroup">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteGroupAsync(DeleteGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes an existing role in a group.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.DeleteRoleAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "RoleId": "ABC1234DEF"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/deleterole">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> DeleteRoleAsync(DeleteRoleRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information about a group and its roles
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.GetGroupAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/getgroup">Microsoft Documentation</see>
    /// </summary>
    Task<GetGroupResponse> GetGroupAsync(GetGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Invites a player to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.InviteToGroupAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "RoleId": "awesomepeople",
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/invitetogroup">Microsoft Documentation</see>
    /// </summary>
    Task<InviteToGroupResponse> InviteToGroupAsync(InviteToGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Checks to see if an entity is a member of a group or role within the group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.IsMemberAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "RoleId": "ABC1234DEF",
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/ismember">Microsoft Documentation</see>
    /// </summary>
    Task<IsMemberResponse> IsMemberAsync(IsMemberRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all outstanding requests to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListGroupApplicationsAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listgroupapplications">Microsoft Documentation</see>
    /// </summary>
    Task<ListGroupApplicationsResponse> ListGroupApplicationsAsync(ListGroupApplicationsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all entities blocked from joining a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListGroupBlocksAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listgroupblocks">Microsoft Documentation</see>
    /// </summary>
    Task<ListGroupBlocksResponse> ListGroupBlocksAsync(ListGroupBlocksRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all outstanding invitations for a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListGroupInvitationsAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listgroupinvitations">Microsoft Documentation</see>
    /// </summary>
    Task<ListGroupInvitationsResponse> ListGroupInvitationsAsync(ListGroupInvitationsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all members for a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListGroupMembersAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listgroupmembers">Microsoft Documentation</see>
    /// </summary>
    Task<ListGroupMembersResponse> ListGroupMembersAsync(ListGroupMembersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all groups and roles for an entity
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListMembershipAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listmembership">Microsoft Documentation</see>
    /// </summary>
    Task<ListMembershipResponse> ListMembershipAsync(ListMembershipRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all outstanding invitations and group applications for an entity
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.ListMembershipOpportunitiesAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/listmembershipopportunities">Microsoft Documentation</see>
    /// </summary>
    Task<ListMembershipOpportunitiesResponse> ListMembershipOpportunitiesAsync(ListMembershipOpportunitiesRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes an application to join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.RemoveGroupApplicationAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/removegroupapplication">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> RemoveGroupApplicationAsync(RemoveGroupApplicationRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes an invitation join a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.RemoveGroupInvitationAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/removegroupinvitation">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> RemoveGroupInvitationAsync(RemoveGroupInvitationRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Removes members from a group.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.RemoveMembersAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "RoleId": "ABC1234DEF",
    ///   "Members": [
    ///     {
    ///       "Id": "90901000",
    ///       "Type": "title_player_account",
    ///       "TypeString": "title_player_account"
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/removemembers">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> RemoveMembersAsync(RemoveMembersRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unblocks a list of entities from joining a group
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.UnblockEntityAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "Entity": {
    ///     "Id": "90901000",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/unblockentity">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResponse> UnblockEntityAsync(UnblockEntityRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates non-membership data about a group.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.UpdateGroupAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "GroupName": "My New Group Name",
    ///   "ExpectedProfileVersion": 17
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/updategroup">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateGroupResponse> UpdateGroupAsync(UpdateGroupRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Updates metadata about a role.
    /// <example><br/>Example:<code>
    /// var response = await groupsApi.UpdateRoleAsync({
    ///   "Group": {
    ///     "Id": "ABC1234ABC"
    ///   },
    ///   "RoleId": "ABC1234DEF",
    ///   "RoleName": "My New Role Name",
    ///   "ExpectedProfileVersion": 17
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/group/groups/updaterole">Microsoft Documentation</see>
    /// </summary>
    Task<UpdateGroupRoleResponse> UpdateRoleAsync(UpdateGroupRoleRequest? request = null, CancellationToken cancellationToken = default);
}
