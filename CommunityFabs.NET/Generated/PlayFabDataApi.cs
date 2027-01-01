using CommunityFabs.NET.Common.Models.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabDataApi : PlayFabAreaApi, IPlayFabDataApi {

    [SetsRequiredMembers]
    public PlayFabDataApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabDataJsonContext.Default;

    /// <inheritdoc />
    public Task<AbortFileUploadsResponse> AbortFileUploadsAsync(AbortFileUploadsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<AbortFileUploadsResponse>(new PlayFabApiCall("/File/AbortFileUploads", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteFilesResponse> DeleteFilesAsync(DeleteFilesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteFilesResponse>(new PlayFabApiCall("/File/DeleteFiles", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<FinalizeFileUploadsResponse> FinalizeFileUploadsAsync(FinalizeFileUploadsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<FinalizeFileUploadsResponse>(new PlayFabApiCall("/File/FinalizeFileUploads", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFilesResponse> GetFilesAsync(GetFilesRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFilesResponse>(new PlayFabApiCall("/File/GetFiles", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetObjectsResponse> GetObjectsAsync(GetObjectsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetObjectsResponse>(new PlayFabApiCall("/Object/GetObjects", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InitiateFileUploadsResponse> InitiateFileUploadsAsync(InitiateFileUploadsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InitiateFileUploadsResponse>(new PlayFabApiCall("/File/InitiateFileUploads", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetObjectsResponse> SetObjectsAsync(SetObjectsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetObjectsResponse>(new PlayFabApiCall("/Object/SetObjects", PlayFabAuthType.EntityToken, request), cancellationToken);

}
