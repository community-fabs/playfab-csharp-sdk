using CommunityFabs.NET.Common.Models.State;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabStateApi : PlayFabAreaApi, IPlayFabStateApi {

    [SetsRequiredMembers]
    public PlayFabStateApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabStateJsonContext.Default;

    /// <inheritdoc />
    public Task<CreateLinkResponse> CreateLinkForStateAsync(CreateLinkRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateLinkResponse>(new PlayFabApiCall("/StateShare/CreateLinkForState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateStateResponse> CreateStateAsync(CreateStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateStateResponse>(new PlayFabApiCall("/StateShare/CreateState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteLinkForStateAsync(DeleteLinkRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/StateShare/DeleteLinkForState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteStateAsync(DeleteStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/StateShare/DeleteState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLinkMetadataResponse> GetLinkMetadataAsync(GetLinkMetadataRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLinkMetadataResponse>(new PlayFabApiCall("/StateShare/GetLinkMetadata", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetStateResponse> GetStateAsync(GetStateRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetStateResponse>(new PlayFabApiCall("/StateShare/GetState", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListStateIdsResponse> ListStateIdsAsync(ListStateIdsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListStateIdsResponse>(new PlayFabApiCall("/StateShare/ListStateIds", PlayFabAuthType.EntityToken, request), cancellationToken);

}
