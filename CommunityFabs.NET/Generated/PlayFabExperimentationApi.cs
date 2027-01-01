using CommunityFabs.NET.Common.Models.Experimentation;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabExperimentationApi : PlayFabAreaApi, IPlayFabExperimentationApi {

    [SetsRequiredMembers]
    public PlayFabExperimentationApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabExperimentationJsonContext.Default;

    /// <inheritdoc />
    public Task<CreateExclusionGroupResult> CreateExclusionGroupAsync(CreateExclusionGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateExclusionGroupResult>(new PlayFabApiCall("/Experimentation/CreateExclusionGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<CreateExperimentResult> CreateExperimentAsync(CreateExperimentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<CreateExperimentResult>(new PlayFabApiCall("/Experimentation/CreateExperiment", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteExclusionGroupAsync(DeleteExclusionGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/DeleteExclusionGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> DeleteExperimentAsync(DeleteExperimentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/DeleteExperiment", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetExclusionGroupsResult> GetExclusionGroupsAsync(GetExclusionGroupsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetExclusionGroupsResult>(new PlayFabApiCall("/Experimentation/GetExclusionGroups", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetExclusionGroupTrafficResult> GetExclusionGroupTrafficAsync(GetExclusionGroupTrafficRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetExclusionGroupTrafficResult>(new PlayFabApiCall("/Experimentation/GetExclusionGroupTraffic", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetExperimentsResult> GetExperimentsAsync(GetExperimentsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetExperimentsResult>(new PlayFabApiCall("/Experimentation/GetExperiments", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetLatestScorecardResult> GetLatestScorecardAsync(GetLatestScorecardRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetLatestScorecardResult>(new PlayFabApiCall("/Experimentation/GetLatestScorecard", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetTreatmentAssignmentResult> GetTreatmentAssignmentAsync(GetTreatmentAssignmentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetTreatmentAssignmentResult>(new PlayFabApiCall("/Experimentation/GetTreatmentAssignment", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> StartExperimentAsync(StartExperimentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/StartExperiment", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> StopExperimentAsync(StopExperimentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/StopExperiment", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateExclusionGroupAsync(UpdateExclusionGroupRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/UpdateExclusionGroup", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResponse> UpdateExperimentAsync(UpdateExperimentRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResponse>(new PlayFabApiCall("/Experimentation/UpdateExperiment", PlayFabAuthType.EntityToken, request), cancellationToken);

}
