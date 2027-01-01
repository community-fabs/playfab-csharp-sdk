using CommunityFabs.NET.Common.Models.CloudScript;

namespace CommunityFabs.NET;

/// <summary>
/// The CloudScript area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabCloudScriptApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabCloudScriptApi {
    /// <summary>
    /// Cloud Script is one of PlayFab's most versatile features. It allows client code to request execution of any kind of
    /// custom server-side functionality you can implement, and it can be used in conjunction with virtually anything.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ExecuteEntityCloudScriptAsync({
    ///   "FunctionName": "levelCompleted",
    ///   "FunctionParameter": {
    ///     "level": 3,
    ///     "points": 400
    ///   },
    ///   "RevisionSelection": "Live",
    ///   "GeneratePlayStreamEvent": true,
    ///   "Entity": {
    ///     "Id": "aaa",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/executeentitycloudscript">Microsoft Documentation</see>
    /// </summary>
    Task<ExecuteCloudScriptResult> ExecuteEntityCloudScriptAsync(ExecuteEntityCloudScriptRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Cloud Script is one of PlayFab's most versatile features. It allows client code to request execution of any kind of
    /// custom server-side functionality you can implement, and it can be used in conjunction with virtually anything.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ExecuteFunctionAsync({
    ///   "FunctionName": "LevelCompleted",
    ///   "FunctionParameter": {
    ///     "level": 3,
    ///     "points": 400
    ///   },
    ///   "GeneratePlayStreamEvent": true,
    ///   "Entity": {
    ///     "Id": "aaa",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/executefunction">Microsoft Documentation</see>
    /// </summary>
    Task<ExecuteFunctionResult> ExecuteFunctionAsync(ExecuteFunctionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets registered Azure Functions for a given title id and function name.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.GetFunctionAsync({
    ///   "FunctionName": "LevelCompleted"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/getfunction">Microsoft Documentation</see>
    /// </summary>
    Task<GetFunctionResult> GetFunctionAsync(GetFunctionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all currently registered Event Hub triggered Azure Functions for a given title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ListEventHubFunctionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/listeventhubfunctions">Microsoft Documentation</see>
    /// </summary>
    Task<ListEventHubFunctionsResult> ListEventHubFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all currently registered Azure Functions for a given title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ListFunctionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/listfunctions">Microsoft Documentation</see>
    /// </summary>
    Task<ListFunctionsResult> ListFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all currently registered HTTP triggered Azure Functions for a given title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ListHttpFunctionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/listhttpfunctions">Microsoft Documentation</see>
    /// </summary>
    Task<ListHttpFunctionsResult> ListHttpFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all currently registered Queue triggered Azure Functions for a given title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.ListQueuedFunctionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/listqueuedfunctions">Microsoft Documentation</see>
    /// </summary>
    Task<ListQueuedFunctionsResult> ListQueuedFunctionsAsync(ListFunctionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Generate an entity PlayStream event for the provided function result.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.PostFunctionResultForEntityTriggeredActionAsync({
    ///   "FunctionResult": {
    ///     "ExecutionTimeMilliseconds": 367,
    ///     "FunctionName": "LevelCompleted",
    ///     "FunctionResult": {
    ///       "newScore": 25,
    ///       "isWinner": false
    ///     },
    ///     "FunctionResultSize": 43
    ///   },
    ///   "Entity": {
    ///     "Id": "ID",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/postfunctionresultforentitytriggeredaction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> PostFunctionResultForEntityTriggeredActionAsync(PostFunctionResultForEntityTriggeredActionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Generate an entity PlayStream event for the provided function result.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.PostFunctionResultForFunctionExecutionAsync({
    ///   "FunctionResult": {
    ///     "ExecutionTimeMilliseconds": 367,
    ///     "FunctionName": "LevelCompleted",
    ///     "FunctionResult": {
    ///       "newScore": 25,
    ///       "isWinner": false
    ///     },
    ///     "FunctionResultSize": 43
    ///   },
    ///   "Entity": {
    ///     "Id": "ID",
    ///     "Type": "title_player_account",
    ///     "TypeString": "title_player_account"
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/postfunctionresultforfunctionexecution">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> PostFunctionResultForFunctionExecutionAsync(PostFunctionResultForFunctionExecutionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Generate a player PlayStream event for the provided function result.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.PostFunctionResultForPlayerTriggeredActionAsync({
    ///   "PlayStreamEventEnvelope": {
    ///     "EntityId": "1234ABCD",
    ///     "EntityType": "title_player_account",
    ///     "EventName": "player_logged_in",
    ///     "EventNamespace": "com.playfab",
    ///     "EventData": "someeventdata",
    ///     "EventSettings": "someeventsettings",
    ///     "EventToBeDropped": false
    ///   },
    ///   "PlayerProfile": {
    ///     "TitleId": "FFFF",
    ///     "PlayerId": "1234ABCD",
    ///     "Created": "2019-02-11T20:23:05Z",
    ///     "LastLogin": "2020-02-11T20:23:05Z",
    ///     "DisplayName": "Gudge"
    ///   },
    ///   "FunctionResult": {
    ///     "ExecutionTimeMilliseconds": 367,
    ///     "FunctionName": "LevelCompleted",
    ///     "FunctionResult": {
    ///       "newScore": 25,
    ///       "isWinner": false
    ///     },
    ///     "FunctionResultSize": 43
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/postfunctionresultforplayertriggeredaction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> PostFunctionResultForPlayerTriggeredActionAsync(PostFunctionResultForPlayerTriggeredActionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Generate a PlayStream event for the provided function result.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.PostFunctionResultForScheduledTaskAsync({
    ///   "ScheduledTaskId": {
    ///     "Name": "MyTask",
    ///     "Id": "d739e188-22f6-4d13-a4d5-df2e93d4d2f7"
    ///   },
    ///   "FunctionResult": {
    ///     "ExecutionTimeMilliseconds": 367,
    ///     "FunctionName": "LevelCompleted",
    ///     "FunctionResult": {
    ///       "newScore": 25,
    ///       "isWinner": false
    ///     },
    ///     "FunctionResultSize": 43
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/postfunctionresultforscheduledtask">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> PostFunctionResultForScheduledTaskAsync(PostFunctionResultForScheduledTaskRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Registers an event hub triggered Azure Function with a title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.RegisterEventHubFunctionAsync({
    ///   "EventHubName": "fn-eventhub",
    ///   "ConnectionString": "SampleConnectionString",
    ///   "FunctionName": "functionName"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/registereventhubfunction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> RegisterEventHubFunctionAsync(RegisterEventHubFunctionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Registers an HTTP triggered Azure function with a title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.RegisterHttpFunctionAsync({
    ///   "FunctionUrl": "http://function.url",
    ///   "FunctionName": "functionName"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/registerhttpfunction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> RegisterHttpFunctionAsync(RegisterHttpFunctionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Registers a queue triggered Azure Function with a title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.RegisterQueuedFunctionAsync({
    ///   "QueueName": "fn-queue",
    ///   "ConnectionString": "SampleConnectionString",
    ///   "FunctionName": "functionName"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/registerqueuedfunction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> RegisterQueuedFunctionAsync(RegisterQueuedFunctionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Unregisters an Azure Function with a title.
    /// <example><br/>Example:<code>
    /// var response = await cloudScriptApi.UnregisterFunctionAsync({
    ///   "FunctionName": "functionName"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/cloudscript/server-side-cloud-script/unregisterfunction">Microsoft Documentation</see>
    /// </summary>
    Task<EmptyResult> UnregisterFunctionAsync(UnregisterFunctionRequest? request = null, CancellationToken cancellationToken = default);
}
