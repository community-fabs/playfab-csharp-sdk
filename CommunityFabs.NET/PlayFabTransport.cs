using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CommunityFabs.NET.Common;

namespace CommunityFabs.NET;

/// <summary>
/// Sends the request and turns the response into either a result or an exception.
/// </summary>
/// <remarks>
/// Two details are deliberate. Credentials go on the request message rather than the content headers,
/// which is where HTTP puts them and where PlayFab also accepts them. And the payload
/// is read as a <see cref="JsonDocument"/> so the result model can be deserialized by
/// <see cref="Type"/> without instantiating a generic envelope per call — the pipeline
/// only knows the result type at runtime.
/// </remarks>
internal static class PlayFabTransport
{
    private static readonly HttpMethod PostMethod = HttpMethod.Post;

    internal static async Task<PlayFabResponse> SendAsync(
        PlayFabRequestContext context,
        HttpClient httpClient,
        CancellationToken cancellationToken)
    {
        var body = context.Request is null
            ? "{}"
            : JsonSerializer.Serialize(context.Request, ResolveTypeInfo(context.SerializerOptions, context.Request.GetType()));

        using var request = new HttpRequestMessage(PostMethod, context.Url);
        // ByteArrayContent with an explicit Content-Type rather than StringContent, so the
        // header carries no charset parameter. That is what the shipped transport sends,
        // and it is what PlayFab is known to accept.
        request.Content = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
        request.Content.Headers.TryAddWithoutValidation("Content-Type", "application/json");

        foreach (var header in context.Headers)
        {
            request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        HttpResponseMessage response;
        string payload;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (context.Options.Timeout is { } timeoutSpan && timeoutSpan > TimeSpan.Zero)
        {
            // HttpClient.Timeout is per-client, so a per-call budget has to come from the
            // linked source instead. That lets one client serve calls with different
            // timeouts and leaves a caller-supplied HttpClient's own timeout alone.
            timeout.CancelAfter(timeoutSpan);
        }

        try
        {
            response = await httpClient.SendAsync(request, timeout.Token).ConfigureAwait(false);
            payload = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // The caller asked for this. Relabelling a cancel as a connection failure is
            // how a library teaches its users to stop trusting it.
            throw;
        }
        catch (OperationCanceledException e)
        {
            throw new PlayFabTransportException("The request timed out.", e, context.Call.Path);
        }
        catch (HttpRequestException e)
        {
            throw new PlayFabTransportException(e.InnerException?.Message ?? e.Message, e, context.Call.Path);
        }
        catch (Exception e)
        {
            throw new PlayFabTransportException(e.Message, e, context.Call.Path);
        }

        using (response)
        {
            var requestId = ReadRequestId(response);

            if (!response.IsSuccessStatusCode)
            {
                throw BuildError(context, response, payload, requestId);
            }

            // PlayFab answers a killed request with a bare 200 and no body, which the
            // older SDK reported as "Internal server error"; it is not a usable result.
            if (string.IsNullOrEmpty(payload))
            {
                throw new PlayFabApiException(
                    PlayFabErrorCode.Unknown,
                    "The service returned success with no payload.",
                    (int)response.StatusCode,
                    response.ReasonPhrase,
                    requestId,
                    apiPath: context.Call.Path);
            }

            return ReadSuccess(context, response, payload, requestId);
        }
    }

    /// <summary>
    /// Reads the envelope's <c>data</c> member ignoring casing. PlayFab sends the envelope
    /// in lower case, but JsonElement's own lookup is ordinal-only and the framing keys
    /// should not be stricter than the model fields inside them.
    /// </summary>
    private static bool TryGetData(JsonElement root, out JsonElement data)
    {
        foreach (var property in root.EnumerateObject())
        {
            if (property.NameEquals("data") || property.Name.Equals("data", StringComparison.OrdinalIgnoreCase))
            {
                data = property.Value;
                return true;
            }
        }

        data = default;
        return false;
    }

    private static PlayFabResponse ReadSuccess(
        PlayFabRequestContext context,
        HttpResponseMessage response,
        string payload,
        string? requestId)
    {
        using var document = JsonDocument.Parse(payload);

        if (!TryGetData(document.RootElement, out var data) || data.ValueKind == JsonValueKind.Null)
        {
            throw new PlayFabApiException(
                PlayFabErrorCode.JsonParseError,
                "The response did not contain a data payload.",
                (int)response.StatusCode,
                response.ReasonPhrase,
                requestId,
                apiPath: context.Call.Path);
        }

        var result = data.Deserialize(ResolveTypeInfo(context.SerializerOptions, context.ResultType));

        return new PlayFabResponse(result, (int)response.StatusCode, requestId);
    }

    private static PlayFabApiException BuildError(
        PlayFabRequestContext context,
        HttpResponseMessage response,
        string payload,
        string? requestId)
    {
        var apiPath = context.Call.Path;
        var status = (int)response.StatusCode;
        var reason = response.ReasonPhrase;

        if (string.IsNullOrEmpty(payload))
        {
            return new PlayFabApiException(
                PlayFabErrorCode.Unknown,
                reason ?? "The request failed.",
                status,
                reason,
                requestId,
                apiPath: apiPath);
        }

        ErrorPayload? error;
        try
        {
            error = JsonSerializer.Deserialize(payload, PlayFabErrorJsonContext.Default.ErrorPayload);
        }
        catch (JsonException e)
        {
            // A body that is not JSON at all usually means something between the caller
            // and PlayFab answered, so keep the first part of it visible.
            return new PlayFabApiException(
                PlayFabErrorCode.JsonParseError,
                $"{e.Message}: {Truncate(payload)}",
                status,
                reason,
                requestId,
                apiPath: apiPath);
        }

        return new PlayFabApiException(
            ErrorCode(error),
            ErrorMessage(error, reason),
            // The HTTP status stays the HTTP status. PlayFab repeats its error code in the
            // body as "code", which the older SDK stored as HttpCode; conflating the two
            // makes every error code above 500 look like a server failure worth retrying.
            status,
            reason,
            requestId,
            error?.ErrorDetails,
            error?.RetryAfterSeconds,
            apiPath);
    }

    private static PlayFabErrorCode ErrorCode(ErrorPayload? error)
    {
        if (error?.ErrorCode is { } code)
        {
            return (PlayFabErrorCode)code;
        }

        // A body with "code" but no "errorCode" is PlayFab's own error code when the status
        // is not a plain HTTP code; otherwise it is the HTTP status and says nothing new.
        if (error?.Code is { } bodyCode && (bodyCode < 100 || bodyCode > 599))
        {
            return (PlayFabErrorCode)bodyCode;
        }

        return PlayFabErrorCode.Unknown;
    }

    /// <summary>
    /// Prefers the human-readable message, falls back to PlayFab's error name, and only
    /// then to the reason phrase. The old transport parsed all three and used one.
    /// </summary>
    private static string ErrorMessage(ErrorPayload? error, string? reason)
    {
        if (error?.ErrorMessage is { Length: > 0 } message)
        {
            return message;
        }

        if (error?.Error is { Length: > 0 } name)
        {
            return name;
        }

        return reason ?? "The request failed.";
    }

    private static string? ReadRequestId(HttpResponseMessage response)
    {
        if (response.Headers.TryGetValues("X-RequestId", out var values))
        {
            foreach (var value in values)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }
        }

        return null;
    }

    private static string Truncate(string payload) =>
        payload.Length <= 512 ? payload : payload.Substring(0, 512) + "…";

    /// <summary>
    /// The JSON metadata to serialize with. The chain behind this resolver was assembled per
    /// area by <see cref="PlayFabApiClient"/>, so it holds that area's generated metadata, then
    /// whatever the caller configured, then reflection.
    /// </summary>
    private static JsonTypeInfo ResolveTypeInfo(JsonSerializerOptions options, Type type)
        => options.TypeInfoResolver?.GetTypeInfo(type, options)
           ?? throw new InvalidOperationException(
               $"No JSON metadata for {type.FullName}, and no resolver answered for it. If this "
               + "is a type of your own, register it with a source-generated context or a resolver "
               + "on PlayFabClientOptions.SerializerOptions.");

    /// <summary>
    /// PlayFab's error body. Registered on <see cref="PlayFabErrorJsonContext"/>, so it is
    /// serialized from generated metadata like every model. It is internal rather than
    /// private for that reason: a context can only name a type it can reach.
    /// </summary>
    internal sealed class ErrorPayload
    {
        [JsonPropertyName("code")]
        public int? Code { get; set; }

        [JsonPropertyName("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// PlayFab's short error name. Some responses carry this and no
        /// <c>errorMessage</c>, and it is the only description the caller then gets.
        /// </summary>
        [JsonPropertyName("error")]
        public string? Error { get; set; }

        [JsonPropertyName("errorDetails")]
        public Dictionary<string, string[]>? ErrorDetails { get; set; }

        [JsonPropertyName("retryAfterSeconds")]
        public uint? RetryAfterSeconds { get; set; }
    }
}
