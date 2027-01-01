using CommunityFabs.NET.Common.Models.Events;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabEventsApi : PlayFabAreaApi, IPlayFabEventsApi {

    [SetsRequiredMembers]
    public PlayFabEventsApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabEventsJsonContext.Default;

    /// <inheritdoc />
    public Task<CreateTelemetryKeyResponse> CreateTelemetryKeyAsync(CreateTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateTelemetryKeyResponse>(new PlayFabApiCall("/Event/CreateTelemetryKey", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteDataConnectionResponse> DeleteDataConnectionAsync(DeleteDataConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteDataConnectionResponse>(new PlayFabApiCall("/Event/DeleteDataConnection", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteEventSamplingRatioResult> DeleteEventSamplingRatioAsync(DeleteEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteEventSamplingRatioResult>(new PlayFabApiCall("/Event/DeleteEventSamplingRatio", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<DeleteTelemetryKeyResponse> DeleteTelemetryKeyAsync(DeleteTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<DeleteTelemetryKeyResponse>(new PlayFabApiCall("/Event/DeleteTelemetryKey", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetDataConnectionResponse> GetDataConnectionAsync(GetDataConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetDataConnectionResponse>(new PlayFabApiCall("/Event/GetDataConnection", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEventSamplingRatioResult> GetEventSamplingRatioAsync(GetEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEventSamplingRatioResult>(new PlayFabApiCall("/Event/GetEventSamplingRatio", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetEventSamplingRatiosResult> GetEventSamplingRatiosAsync(GetEventSamplingRatiosRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetEventSamplingRatiosResult>(new PlayFabApiCall("/Event/GetEventSamplingRatios", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTelemetryKeyResponse> GetTelemetryKeyAsync(GetTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTelemetryKeyResponse>(new PlayFabApiCall("/Event/GetTelemetryKey", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListDataConnectionsResponse> ListDataConnectionsAsync(ListDataConnectionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListDataConnectionsResponse>(new PlayFabApiCall("/Event/ListDataConnections", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListTelemetryKeysResponse> ListTelemetryKeysAsync(ListTelemetryKeysRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListTelemetryKeysResponse>(new PlayFabApiCall("/Event/ListTelemetryKeys", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetDataConnectionResponse> SetDataConnectionAsync(SetDataConnectionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetDataConnectionResponse>(new PlayFabApiCall("/Event/SetDataConnection", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetDataConnectionActiveResponse> SetDataConnectionActiveAsync(SetDataConnectionActiveRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetDataConnectionActiveResponse>(new PlayFabApiCall("/Event/SetDataConnectionActive", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetEventSamplingRatioResult> SetEventSamplingRatioAsync(SetEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetEventSamplingRatioResult>(new PlayFabApiCall("/Event/SetEventSamplingRatio", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<SetTelemetryKeyActiveResponse> SetTelemetryKeyActiveAsync(SetTelemetryKeyActiveRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<SetTelemetryKeyActiveResponse>(new PlayFabApiCall("/Event/SetTelemetryKeyActive", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventsResponse> WriteEventsAsync(WriteEventsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventsResponse>(new PlayFabApiCall("/Event/WriteEvents", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<WriteEventsResponse> WriteTelemetryEventsAsync(WriteEventsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<WriteEventsResponse>(new PlayFabApiCall("/Event/WriteTelemetryEvents", PlayFabAuthType.EntityToken, request), cancellationToken);

}
