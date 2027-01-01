using CommunityFabs.NET.Common.Models.Groups;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabGroupsApi : PlayFabAreaApi, IPlayFabGroupsApi {

    [SetsRequiredMembers]
    public PlayFabGroupsApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabGroupsJsonContext.Default;

    /// <inheritdoc />
    public Task<EmptyResponse> AcceptGroupApplicationAsync(AcceptGroupApplicationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/AcceptGroupApplication", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> AcceptGroupInvitationAsync(AcceptGroupInvitationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/AcceptGroupInvitation", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> AddMembersAsync(AddMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/AddMembers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ApplyToGroupResponse> ApplyToGroupAsync(ApplyToGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ApplyToGroupResponse>(new PlayFabApiCall("/Group/ApplyToGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> BlockEntityAsync(BlockEntityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/BlockEntity", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> ChangeMemberRoleAsync(ChangeMemberRoleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/ChangeMemberRole", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateGroupResponse> CreateGroupAsync(CreateGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateGroupResponse>(new PlayFabApiCall("/Group/CreateGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateGroupRoleResponse> CreateRoleAsync(CreateGroupRoleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateGroupRoleResponse>(new PlayFabApiCall("/Group/CreateRole", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteGroupAsync(DeleteGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/DeleteGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteRoleAsync(DeleteRoleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/DeleteRole", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetGroupResponse> GetGroupAsync(GetGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetGroupResponse>(new PlayFabApiCall("/Group/GetGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InviteToGroupResponse> InviteToGroupAsync(InviteToGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InviteToGroupResponse>(new PlayFabApiCall("/Group/InviteToGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<IsMemberResponse> IsMemberAsync(IsMemberRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<IsMemberResponse>(new PlayFabApiCall("/Group/IsMember", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListGroupApplicationsResponse> ListGroupApplicationsAsync(ListGroupApplicationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListGroupApplicationsResponse>(new PlayFabApiCall("/Group/ListGroupApplications", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListGroupBlocksResponse> ListGroupBlocksAsync(ListGroupBlocksRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListGroupBlocksResponse>(new PlayFabApiCall("/Group/ListGroupBlocks", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListGroupInvitationsResponse> ListGroupInvitationsAsync(ListGroupInvitationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListGroupInvitationsResponse>(new PlayFabApiCall("/Group/ListGroupInvitations", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListGroupMembersResponse> ListGroupMembersAsync(ListGroupMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListGroupMembersResponse>(new PlayFabApiCall("/Group/ListGroupMembers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMembershipResponse> ListMembershipAsync(ListMembershipRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMembershipResponse>(new PlayFabApiCall("/Group/ListMembership", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListMembershipOpportunitiesResponse> ListMembershipOpportunitiesAsync(ListMembershipOpportunitiesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListMembershipOpportunitiesResponse>(new PlayFabApiCall("/Group/ListMembershipOpportunities", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> RemoveGroupApplicationAsync(RemoveGroupApplicationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/RemoveGroupApplication", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> RemoveGroupInvitationAsync(RemoveGroupInvitationRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/RemoveGroupInvitation", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> RemoveMembersAsync(RemoveMembersRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/RemoveMembers", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UnblockEntityAsync(UnblockEntityRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Group/UnblockEntity", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateGroupResponse> UpdateGroupAsync(UpdateGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateGroupResponse>(new PlayFabApiCall("/Group/UpdateGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<UpdateGroupRoleResponse> UpdateRoleAsync(UpdateGroupRoleRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<UpdateGroupRoleResponse>(new PlayFabApiCall("/Group/UpdateRole", PlayFabAuthType.EntityToken, request), cancellationToken);

}
