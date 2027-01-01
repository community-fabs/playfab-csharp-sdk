using CommunityFabs.NET.Common.Models.Events;

namespace CommunityFabs.NET;

/// <summary>
/// The Events area of the PlayFab API. Implementations come from
/// <see cref="PlayFabApiClient.BuildClient{TClient}"/>, or from constructing
/// <c>PlayFabEventsApi</c> with its <c>Client</c> set.
/// </summary>
public interface IPlayFabEventsApi {
    /// <summary>
    /// Creates a new telemetry key for the title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.CreateTelemetryKeyAsync({
    ///   "KeyName": "MyTelemetryKey"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/createtelemetrykey">Microsoft Documentation</see>
    /// </summary>
    Task<CreateTelemetryKeyResponse> CreateTelemetryKeyAsync(CreateTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a Data Connection from a title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.DeleteDataConnectionAsync({
    ///   "Name": "MyDataConnection"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/deletedataconnection">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteDataConnectionResponse> DeleteDataConnectionAsync(DeleteDataConnectionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes the sampling ratio for an event.
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream/deleteeventsamplingratio">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteEventSamplingRatioResult> DeleteEventSamplingRatioAsync(DeleteEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Deletes a telemetry key configured for the title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.DeleteTelemetryKeyAsync({
    ///   "KeyName": "MyTelemetryKey"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/deletetelemetrykey">Microsoft Documentation</see>
    /// </summary>
    Task<DeleteTelemetryKeyResponse> DeleteTelemetryKeyAsync(DeleteTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves a single Data Connection associated with a title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.GetDataConnectionAsync({
    ///   "Name": "MyDataConnection"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/getdataconnection">Microsoft Documentation</see>
    /// </summary>
    Task<GetDataConnectionResponse> GetDataConnectionAsync(GetDataConnectionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets the sampling ratio for an event.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.GetEventSamplingRatioAsync({
    ///   "EventNamespace": "com.playfab",
    ///   "EventName": "player_executed_cloudscript"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream/geteventsamplingratio">Microsoft Documentation</see>
    /// </summary>
    Task<GetEventSamplingRatioResult> GetEventSamplingRatioAsync(GetEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets the event sampling ratios for a title.
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream/geteventsamplingratios">Microsoft Documentation</see>
    /// </summary>
    Task<GetEventSamplingRatiosResult> GetEventSamplingRatiosAsync(GetEventSamplingRatiosRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Gets information about a telemetry key configured for the title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.GetTelemetryKeyAsync({
    ///   "KeyName": "MyTelemetryKey"
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/gettelemetrykey">Microsoft Documentation</see>
    /// </summary>
    Task<GetTelemetryKeyResponse> GetTelemetryKeyAsync(GetTelemetryKeyRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Retrieves the list of Data Connections associated with a title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.ListDataConnectionsAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/listdataconnections">Microsoft Documentation</see>
    /// </summary>
    Task<ListDataConnectionsResponse> ListDataConnectionsAsync(ListDataConnectionsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Lists all telemetry keys configured for the title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.ListTelemetryKeysAsync({});
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/listtelemetrykeys">Microsoft Documentation</see>
    /// </summary>
    Task<ListTelemetryKeysResponse> ListTelemetryKeysAsync(ListTelemetryKeysRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Creates or updates a Data Connection on a title.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.SetDataConnectionAsync({
    ///   "Name": "MyDataConnection",
    ///   "Type": "AzureDataExplorer",
    ///   "IsActive": true,
    ///   "ConnectionSettings": {
    ///     "AzureDataExplorerSettings": {
    ///       "ClusterUri": "https://myadxcluster.kusto.windows.net",
    ///       "Database": "MyDatabase",
    ///       "Table": "MyTable"
    ///     }
    ///   }
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/setdataconnection">Microsoft Documentation</see>
    /// </summary>
    Task<SetDataConnectionResponse> SetDataConnectionAsync(SetDataConnectionRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sets a Data Connection for the title to either the active or deactivated state.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.SetDataConnectionActiveAsync({
    ///   "Name": "MyDataConnection",
    ///   "Active": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/setdataconnectionactive">Microsoft Documentation</see>
    /// </summary>
    Task<SetDataConnectionActiveResponse> SetDataConnectionActiveAsync(SetDataConnectionActiveRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sets the sampling ratio for an event.
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream/seteventsamplingratio">Microsoft Documentation</see>
    /// </summary>
    Task<SetEventSamplingRatioResult> SetEventSamplingRatioAsync(SetEventSamplingRatioRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Sets a telemetry key to the active or deactivated state.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.SetTelemetryKeyActiveAsync({
    ///   "KeyName": "MyTelemetryKey",
    ///   "Active": false
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/settelemetrykeyactive">Microsoft Documentation</see>
    /// </summary>
    Task<SetTelemetryKeyActiveResponse> SetTelemetryKeyActiveAsync(SetTelemetryKeyActiveRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Write batches of entity based events to PlayStream. The namespace of the Event must be 'custom' or start with 'custom.'.
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.WriteEventsAsync({
    ///   "Events": [
    ///     {
    ///       "Entity": {
    ///         "Id": "A8140AB9109712B",
    ///         "Type": "title",
    ///         "TypeString": "title"
    ///       },
    ///       "EventNamespace": "com.playfab.events.example",
    ///       "Name": "something_happened",
    ///       "Payload": {
    ///         "Foo": "Bar",
    ///         "Nums": [
    ///           1,
    ///           2,
    ///           3
    ///         ]
    ///       }
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/writeevents">Microsoft Documentation</see>
    /// </summary>
    Task<WriteEventsResponse> WriteEventsAsync(WriteEventsRequest? request = null, CancellationToken cancellationToken = default);
    /// <summary>
    /// Write batches of entity based events to as Telemetry events (bypass PlayStream). The namespace must be 'custom' or
    /// start with 'custom.'
    /// <example><br/>Example:<code>
    /// var response = await eventsApi.WriteTelemetryEventsAsync({
    ///   "Events": [
    ///     {
    ///       "Entity": {
    ///         "Id": "A8140AB9109712B",
    ///         "Type": "title",
    ///         "TypeString": "title"
    ///       },
    ///       "EventNamespace": "com.playfab.events.example",
    ///       "Name": "something_happened",
    ///       "Payload": {
    ///         "Foo": "Bar",
    ///         "Nums": [
    ///           1,
    ///           2,
    ///           3
    ///         ]
    ///       }
    ///     }
    ///   ]
    /// });
    /// </code></example>
    /// <br/><see href="https://docs.microsoft.com/rest/api/playfab/event/playstream-events/writetelemetryevents">Microsoft Documentation</see>
    /// </summary>
    Task<WriteEventsResponse> WriteTelemetryEventsAsync(WriteEventsRequest? request = null, CancellationToken cancellationToken = default);
}
