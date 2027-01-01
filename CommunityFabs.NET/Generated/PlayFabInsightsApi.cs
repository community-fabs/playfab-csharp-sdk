using CommunityFabs.NET.Common.Models.Insights;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabInsightsApi : PlayFabAreaApi, IPlayFabInsightsApi {

    [SetsRequiredMembers]
    public PlayFabInsightsApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabInsightsJsonContext.Default;

    /// <inheritdoc />
    public Task<InsightsGetDetailsResponse> GetDetailsAsync(InsightsEmptyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsGetDetailsResponse>(new PlayFabApiCall("/Insights/GetDetails", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InsightsGetLimitsResponse> GetLimitsAsync(InsightsEmptyRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsGetLimitsResponse>(new PlayFabApiCall("/Insights/GetLimits", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InsightsGetOperationStatusResponse> GetOperationStatusAsync(InsightsGetOperationStatusRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsGetOperationStatusResponse>(new PlayFabApiCall("/Insights/GetOperationStatus", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InsightsGetPendingOperationsResponse> GetPendingOperationsAsync(InsightsGetPendingOperationsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsGetPendingOperationsResponse>(new PlayFabApiCall("/Insights/GetPendingOperations", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InsightsOperationResponse> SetPerformanceAsync(InsightsSetPerformanceRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsOperationResponse>(new PlayFabApiCall("/Insights/SetPerformance", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<InsightsOperationResponse> SetStorageRetentionAsync(InsightsSetStorageRetentionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<InsightsOperationResponse>(new PlayFabApiCall("/Insights/SetStorageRetention", PlayFabAuthType.EntityToken, request), cancellationToken);

}
