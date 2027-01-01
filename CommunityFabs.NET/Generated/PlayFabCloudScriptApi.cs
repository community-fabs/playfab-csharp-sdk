using CommunityFabs.NET.Common.Models.CloudScript;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace CommunityFabs.NET;

/// <inheritdoc />
public sealed class PlayFabCloudScriptApi : PlayFabAreaApi, IPlayFabCloudScriptApi {

    [SetsRequiredMembers]
    public PlayFabCloudScriptApi() {
        Client = null!;
    }

    protected override JsonSerializerContext? JsonContext => PlayFabCloudScriptJsonContext.Default;

    /// <inheritdoc />
    public Task<ExecuteCloudScriptResult> ExecuteEntityCloudScriptAsync(ExecuteEntityCloudScriptRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteCloudScriptResult>(new PlayFabApiCall("/CloudScript/ExecuteEntityCloudScript", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ExecuteFunctionResult> ExecuteFunctionAsync(ExecuteFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ExecuteFunctionResult>(new PlayFabApiCall("/CloudScript/ExecuteFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<GetFunctionResult> GetFunctionAsync(GetFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<GetFunctionResult>(new PlayFabApiCall("/CloudScript/GetFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListEventHubFunctionsResult> ListEventHubFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListEventHubFunctionsResult>(new PlayFabApiCall("/CloudScript/ListEventHubFunctions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListFunctionsResult> ListFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListFunctionsResult>(new PlayFabApiCall("/CloudScript/ListFunctions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListHttpFunctionsResult> ListHttpFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListHttpFunctionsResult>(new PlayFabApiCall("/CloudScript/ListHttpFunctions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<ListQueuedFunctionsResult> ListQueuedFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<ListQueuedFunctionsResult>(new PlayFabApiCall("/CloudScript/ListQueuedFunctions", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> PostFunctionResultForEntityTriggeredActionAsync(PostFunctionResultForEntityTriggeredActionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/PostFunctionResultForEntityTriggeredAction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> PostFunctionResultForFunctionExecutionAsync(PostFunctionResultForFunctionExecutionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/PostFunctionResultForFunctionExecution", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> PostFunctionResultForPlayerTriggeredActionAsync(PostFunctionResultForPlayerTriggeredActionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/PostFunctionResultForPlayerTriggeredAction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> PostFunctionResultForScheduledTaskAsync(PostFunctionResultForScheduledTaskRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/PostFunctionResultForScheduledTask", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> RegisterEventHubFunctionAsync(RegisterEventHubFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/RegisterEventHubFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> RegisterHttpFunctionAsync(RegisterHttpFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/RegisterHttpFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> RegisterQueuedFunctionAsync(RegisterQueuedFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/RegisterQueuedFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

    /// <inheritdoc />
    public Task<EmptyResult> UnregisterFunctionAsync(UnregisterFunctionRequest? request = null, CancellationToken cancellationToken = default)
        => SendAsync<EmptyResult>(new PlayFabApiCall("/CloudScript/UnregisterFunction", PlayFabAuthType.EntityToken, request), cancellationToken);

}
